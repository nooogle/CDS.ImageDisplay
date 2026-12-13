using System;
using System.Drawing;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.Overlays;
using CDS.ImageDisplay.WinForms.RegionOfInterest;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// The single rectangular region of interest on an <see cref="ImagePanel"/>. Access via
/// <see cref="ImagePanel.SingleRoi"/>. The user can draw and adjust it while
/// <see cref="ImagePanel.MouseMode"/> is <see cref="ImageMouseMode.SingleRoi"/>; code can read or
/// set it at any time.
/// </summary>
/// <remarks>
/// <para>
/// This holds the region itself, not just the underlying <see cref="SingleROIManager"/>: the region
/// survives switching to another mouse mode and back, and survives being set before an image has
/// been displayed — the manager alone silently discards a region set while it does not know the
/// image size. Here the value is kept and applied as soon as an image arrives.
/// </para>
/// <para>
/// The region is clamped to the image, so reading it back after a set may return something smaller
/// than what was asked for, and a region entirely outside the image comes back as none at all.
/// </para>
/// <para>
/// Safe to call from any thread: a set is recorded at once and applied on the UI thread shortly
/// after, so a read straight after a set returns the value asked for until the clamp has been
/// applied. The drawing specs are the exception — they are configuration, so change them on the
/// UI thread. Events are raised on the UI thread.
/// </para>
/// </remarks>
public sealed class ImagePanelSingleRoi
{
    private readonly BitmapDisplayPanel _display;
    private readonly Action<Action> _runOnUiThread;
    private readonly SingleROIManager _manager;
    private readonly object _gate = new();

    /// <summary>The region in image coordinates, empty for none. Guarded by <see cref="_gate"/>.</summary>
    private Rectangle _roi;

    private volatile bool _locked;
    private volatile bool _visible = true;
    private volatile bool _drawCommittedWhenFullSize;
    private volatile int _dragBorder = 10;

    /// <summary>UI thread only.</summary>
    private bool _active;

    /// <summary>
    /// True while this class is pushing its own value into the manager, so the resulting change
    /// event is recognised as an echo rather than a user edit. UI thread only.
    /// </summary>
    private bool _applying;

    internal ImagePanelSingleRoi(BitmapDisplayPanel display, Action<Action> runOnUiThread)
    {
        _display = display;
        _runOnUiThread = runOnUiThread;

        _manager = new SingleROIManager
        {
            DragBorder = _dragBorder,
            Visible = _visible,
        };

        ApplyLocked();
        _manager.CommittedROIChanged += OnCommittedRoiChanged;
        _manager.DraggingROIChanged += OnDraggingRoiChanged;
    }

    /// <summary>
    /// Raised when the <em>user</em> finishes drawing, moving or resizing the region — on mouse-up
    /// or a nudge from the arrow keys. Not raised for changes made from code, so a handler that
    /// sets the region cannot loop.
    /// </summary>
    public event EventHandler<ImagePanelRoiChangedEventArgs>? RoiChanged;

    /// <summary>
    /// Raised continuously while the user drags the region, with the region as it currently stands.
    /// <see cref="RoiChanged"/> follows when the drag ends.
    /// </summary>
    public event EventHandler<ImagePanelRoiChangedEventArgs>? DraggingRoiChanged;

    /// <summary>True when a region is set.</summary>
    public bool HasRoi
    {
        get { lock (_gate) { return !_roi.IsEmpty; } }
    }

    /// <summary>
    /// The region in image coordinates. Null when there is none, and setting null clears it.
    /// </summary>
    public Rectangle? Rectangle
    {
        get { lock (_gate) { return _roi.IsEmpty ? null : _roi; } }
        set => SetRoi(value ?? default);
    }

    /// <summary>
    /// True to show a region the user can no longer change: it is drawn as usual, but neither the
    /// mouse nor the keyboard moves it, no new one can be drawn, and the left button goes back to
    /// panning. Defaults to false.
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
    /// True to draw the region while <see cref="ImagePanel.MouseMode"/> selects it. Defaults to
    /// true. Nothing is drawn in any other mode, whatever this is set to.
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
    /// How close to an edge or corner, in display pixels, the pointer must get before it grabs that
    /// edge rather than the whole region. Defaults to 10.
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
    /// True to draw the region even when it covers the whole image. Defaults to false.
    /// </summary>
    public bool DrawCommittedWhenFullSize
    {
        get => _drawCommittedWhenFullSize;
        set
        {
            _drawCommittedWhenFullSize = value;
            _runOnUiThread(() =>
            {
                _manager.DrawCommittedROIWhenFullSize = _drawCommittedWhenFullSize;
                _display.Invalidate();
            });
        }
    }

    /// <summary>
    /// How the region is drawn when it is not being dragged. Change on the UI thread; the change
    /// shows at the next repaint.
    /// </summary>
    public DrawingSpec CommittedDrawingSpec => _manager.CommittedROIDrawingSpec;

    /// <summary>
    /// How the region is drawn while the user drags it. Change on the UI thread.
    /// </summary>
    public DrawingSpec LiveDraggingDrawingSpec => _manager.LiveDraggingROIDrawingSpec;

    /// <summary>Clears the region.</summary>
    public void Clear() => SetRoi(default);

    /// <summary>
    /// Attaches or detaches the manager as the panel's mouse mode changes. Detached rather than
    /// made read-only, because an attached manager still draws and still answers the arrow keys.
    /// UI thread.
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

            // The manager discards a region set while it does not know the image size, and does not
            // re-apply one when an image later arrives — so this class re-applies for it.
            _display.ImageSizeChanged += OnImageSizeChanged;
            ApplyRoiToManager();
            return;
        }

        _display.ImageSizeChanged -= OnImageSizeChanged;
        _manager.BitmapDisplayPanel = null;
    }

    /// <summary>Releases the manager. Called when the panel is disposed.</summary>
    internal void Dispose()
    {
        _display.ImageSizeChanged -= OnImageSizeChanged;
        _manager.CommittedROIChanged -= OnCommittedRoiChanged;
        _manager.DraggingROIChanged -= OnDraggingRoiChanged;
        _manager.BitmapDisplayPanel = null;
        _manager.Dispose();
    }

    private void ApplyLocked()
    {
        // Both flags: locked means the user cannot replace the region by dragging out a new one
        // either. With both off the manager never claims a drag, so the pan gets the left button.
        _manager.CanEditCommitted = !_locked;
        _manager.CanCreateNew = !_locked;
    }

    private void SetRoi(Rectangle roi)
    {
        lock (_gate) { _roi = roi; }
        _runOnUiThread(ApplyRoiToManager);
    }

    private void ApplyRoiToManager()
    {
        if (!_active)
        {
            return;
        }

        Rectangle desired;
        lock (_gate) { desired = _roi; }

        _applying = true;
        try
        {
            _manager.CommittedROI = desired;
        }
        finally
        {
            _applying = false;
        }

        // The manager clamps to the image, so its answer is the truth from here on — but only once
        // there is an image. Without one it reports an empty region whatever it was handed, and
        // reading that back would lose the value this class exists to hold on to.
        if (_display.ImageSize.IsEmpty)
        {
            return;
        }

        lock (_gate) { _roi = _manager.CommittedROI; }
    }

    private void OnImageSizeChanged(object? sender, ImageSizeChangedEventArgs e) => ApplyRoiToManager();

    private void OnCommittedRoiChanged(object? sender, CommittedROIChangedEventArgs e)
    {
        lock (_gate) { _roi = e.ROI; }

        if (_applying)
        {
            return;
        }

        RoiChanged?.Invoke(this, new ImagePanelRoiChangedEventArgs(e.ROI.IsEmpty ? null : e.ROI));
    }

    private void OnDraggingRoiChanged(object? sender, DraggingROIChangedEventArgs e)
    {
        if (_applying)
        {
            return;
        }

        DraggingRoiChanged?.Invoke(this, new ImagePanelRoiChangedEventArgs(e.ROI.IsEmpty ? null : e.ROI));
    }
}
