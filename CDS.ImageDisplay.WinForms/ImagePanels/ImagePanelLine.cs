using System;
using System.Drawing;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.LineSelection;
using CDS.ImageDisplay.WinForms.Overlays;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// The single line selection on an <see cref="ImagePanel"/>. Access via
/// <see cref="ImagePanel.Line"/>. The user can draw and adjust it while
/// <see cref="ImagePanel.MouseMode"/> is <see cref="ImageMouseMode.Line"/>; code can read or set it
/// at any time.
/// </summary>
/// <remarks>
/// <para>
/// Holds the line itself rather than delegating to the underlying
/// <see cref="SingleLineSelectionManager"/>, for the same reasons as
/// <see cref="ImagePanelSingleRoi"/>: the line survives a change of mouse mode, and survives being
/// set before an image has been displayed. Endpoints are clamped to the image.
/// </para>
/// <para>
/// Safe to call from any thread, on the same terms as <see cref="ImagePanelSingleRoi"/>: a set is
/// recorded at once and applied on the UI thread shortly after, the drawing specs are changed on
/// the UI thread, and events are raised on the UI thread.
/// </para>
/// </remarks>
public sealed class ImagePanelLine
{
    private readonly BitmapDisplayPanel _display;
    private readonly Action<Action> _runOnUiThread;
    private readonly SingleLineSelectionManager _manager;
    private readonly object _gate = new();

    /// <summary>The line in image coordinates, null for none. Guarded by <see cref="_gate"/>.</summary>
    private (Point Start, Point End)? _endpoints;

    private volatile bool _locked;
    private volatile bool _visible = true;
    private volatile int _dragBorder = 10;

    /// <summary>UI thread only.</summary>
    private bool _active;

    /// <summary>True while pushing our own value in, so the echo is not mistaken for a user edit. UI thread only.</summary>
    private bool _applying;

    internal ImagePanelLine(BitmapDisplayPanel display, Action<Action> runOnUiThread)
    {
        _display = display;
        _runOnUiThread = runOnUiThread;

        _manager = new SingleLineSelectionManager
        {
            DragBorder = _dragBorder,
            Visible = _visible,
        };

        ApplyLocked();
        _manager.CommittedLineChanged += OnCommittedLineChanged;
        _manager.DraggingLineChanged += OnDraggingLineChanged;
    }

    /// <summary>
    /// Raised when the <em>user</em> finishes drawing or repositioning the line — on mouse-up. Not
    /// raised for changes made from code, so a handler that sets the line cannot loop.
    /// </summary>
    public event EventHandler<ImagePanelLineChangedEventArgs>? LineChanged;

    /// <summary>
    /// Raised continuously while the user drags the line, with the line as it currently stands.
    /// <see cref="LineChanged"/> follows when the drag ends.
    /// </summary>
    public event EventHandler<ImagePanelLineChangedEventArgs>? DraggingLineChanged;

    /// <summary>True when a line is set.</summary>
    public bool HasLine
    {
        get { lock (_gate) { return _endpoints is not null; } }
    }

    /// <summary>
    /// The line's endpoints in image coordinates. Null when there is no line, and setting null
    /// clears it.
    /// </summary>
    public (Point Start, Point End)? Endpoints
    {
        get { lock (_gate) { return _endpoints; } }
        set => SetEndpoints(value);
    }

    /// <summary>
    /// True to show a line the user can no longer change: it is drawn as usual, but the mouse
    /// neither moves it nor draws a new one, and the left button goes back to panning. Defaults to
    /// false.
    /// </summary>
    public bool Locked
    {
        get => _locked;
        set
        {
            _locked = value;
            _runOnUiThread(ApplyLocked);
        }
    }

    /// <summary>
    /// True to draw the line while <see cref="ImagePanel.MouseMode"/> selects it. Defaults to true.
    /// Nothing is drawn in any other mode, whatever this is set to.
    /// </summary>
    public bool Visible
    {
        get => _visible;
        set
        {
            _visible = value;
            _runOnUiThread(() => _manager.Visible = _visible);
        }
    }

    /// <summary>
    /// How close to an endpoint or to the line itself, in display pixels, the pointer must get
    /// before it grabs it rather than starting a new line. Defaults to 10.
    /// </summary>
    public int DragBorder
    {
        get => _dragBorder;
        set
        {
            _dragBorder = value;
            _runOnUiThread(() => _manager.DragBorder = _dragBorder);
        }
    }

    /// <summary>
    /// How the line is drawn when it is not being dragged. Change on the UI thread; the change
    /// shows at the next repaint.
    /// </summary>
    public DrawingSpec CommittedDrawingSpec => _manager.CommittedLineDrawingSpec;

    /// <summary>
    /// How the line is drawn while the user drags it. Change on the UI thread.
    /// </summary>
    public DrawingSpec LiveDraggingDrawingSpec => _manager.LiveDraggingLineDrawingSpec;

    /// <summary>Clears the line.</summary>
    public void Clear() => SetEndpoints(null);

    /// <summary>
    /// Sets the line from two endpoints in image coordinates.
    /// </summary>
    /// <param name="start">The start point.</param>
    /// <param name="end">The end point.</param>
    public void SetLine(Point start, Point end) => SetEndpoints((start, end));

    /// <summary>
    /// Attaches or detaches the manager as the panel's mouse mode changes. UI thread.
    /// </summary>
    internal void SetActive(bool active)
    {
        if (active == _active)
        {
            return;
        }

        _active = active;

        if (active)
        {
            _manager.BitmapDisplayPanel = _display;

            // The manager discards a line set while it does not know the image size; re-apply once
            // an image arrives.
            _display.ImageSizeChanged += OnImageSizeChanged;
            ApplyLineToManager();
            return;
        }

        _display.ImageSizeChanged -= OnImageSizeChanged;
        _manager.BitmapDisplayPanel = null;
    }

    /// <summary>Releases the manager. Called when the panel is disposed.</summary>
    internal void Dispose()
    {
        _display.ImageSizeChanged -= OnImageSizeChanged;
        _manager.CommittedLineChanged -= OnCommittedLineChanged;
        _manager.DraggingLineChanged -= OnDraggingLineChanged;
        _manager.BitmapDisplayPanel = null;
        _manager.Dispose();
    }

    private void ApplyLocked()
    {
        _manager.CanEditCommitted = !_locked;
        _manager.CanCreateNew = !_locked;
    }

    private void SetEndpoints((Point Start, Point End)? endpoints)
    {
        lock (_gate) { _endpoints = endpoints; }
        _runOnUiThread(ApplyLineToManager);
    }

    private void ApplyLineToManager()
    {
        if (!_active)
        {
            return;
        }

        (Point Start, Point End)? desired;
        lock (_gate) { desired = _endpoints; }

        _applying = true;
        try
        {
            _manager.CommittedLine = desired;
        }
        finally
        {
            _applying = false;
        }

        // The manager clamps endpoints to the image, so its answer is the truth from here on — but
        // only once there is an image.
        if (_display.ImageSize.IsEmpty)
        {
            return;
        }

        lock (_gate) { _endpoints = _manager.CommittedLine; }
    }

    private void OnImageSizeChanged(object? sender, ImageSizeChangedEventArgs e) => ApplyLineToManager();

    private void OnCommittedLineChanged(object? sender, CommittedLineChangedEventArgs e)
    {
        lock (_gate) { _endpoints = e.Line; }

        if (_applying)
        {
            return;
        }

        LineChanged?.Invoke(this, new ImagePanelLineChangedEventArgs(e.Line));
    }

    private void OnDraggingLineChanged(object? sender, DraggingLineChangedEventArgs e)
    {
        if (_applying)
        {
            return;
        }

        DraggingLineChanged?.Invoke(this, new ImagePanelLineChangedEventArgs(e.Line));
    }
}
