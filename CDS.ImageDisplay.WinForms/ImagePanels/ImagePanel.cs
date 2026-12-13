using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.Utils;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// A ready-made image view: a <see cref="BitmapDisplayPanel"/> with pan and zoom, plus a status bar,
/// overlays kept until cleared, a single region of interest or line selection, and mouse events in
/// image coordinates.
/// </summary>
/// <remarks>
/// <para>
/// <b>Threading.</b> Every member may be called from any thread, and none of them blocks. A call
/// from a worker thread records its change at once — so reading a property straight back returns
/// the value just set — and the panel applies it on the UI thread shortly after, in the order the
/// calls were made. Argument errors are still thrown to the caller. Events are raised on the UI
/// thread. The drawing specs exposed by <see cref="SingleRoi"/>, <see cref="Line"/> and
/// <c>Overlays.TextPanel</c> are configuration rather than state: change those on the UI thread.
/// </para>
/// <para>
/// <b>View.</b> The image is fitted to the panel when the first image arrives and whenever the
/// image size changes. While the view is fitted, resizing the panel refits it; once the user has
/// zoomed or panned, or <see cref="ShowActualSize"/> has been called, a resize keeps the view as it
/// is until <see cref="FitToWindow"/> is called.
/// </para>
/// </remarks>
public sealed partial class ImagePanel : UserControl
{
    private const string CategoryCds = "CDS";

    private readonly UIDispatcher _dispatcher = new();
    private readonly ImagePanelOverlays _overlays;
    private readonly ImagePanelStatusBar _statusBar;
    private readonly ImagePanelSingleRoi _singleRoi;
    private readonly ImagePanelLine _line;
    private readonly CoalescedUiAction _repaint;
    private readonly CoalescedUiAction _statusBarRefresh;

    /// <summary>Guards <see cref="_pixelValues"/> and the transition to disposed.</summary>
    private readonly object _sampleGate = new();

    private IPixelValueFormatter? _pixelValues;
    private volatile bool _isDisposed;
    private volatile ImageMouseMode _mouseMode = ImageMouseMode.None;
    private volatile bool _showImageFormat = true;

    /// <summary>The displayed image's size and format, kept so <see cref="ShowImageFormat"/> can bring it back.</summary>
    private volatile string _imageFormat = string.Empty;

    // UI thread only from here.

    /// <summary>
    /// True between a <see cref="ImageMouseMode.Custom"/> mouse-down that took the left button off
    /// the panner and the mouse-up that gives it back. Tracked rather than inferred from the mode,
    /// so that changing mode mid-drag cannot leave the display's suppression counter raised.
    /// </summary>
    private bool _customDragSuppressed;

    private ImagePanel? _syncSource;

    /// <summary>True while the view is fitted to the panel, so that a resize should refit it.</summary>
    private bool _viewIsFitted = true;

    /// <summary>True while the panel itself is fitting the view, so the paint-rect change is not taken for a user pan.</summary>
    private bool _fitting;

    /// <summary>The display's size at the last paint-rect change, to tell a resize from a pan or zoom.</summary>
    private Size _lastDisplaySize;

    /// <summary>
    /// Initialises a new instance. Create it on the UI thread.
    /// </summary>
    public ImagePanel()
    {
        InitializeComponent();
        _dispatcher.Capture();

        _repaint = new CoalescedUiAction(this, () => _display.Invalidate());
        _statusBarRefresh = new CoalescedUiAction(this, RefreshStatusBar);

        _overlays = new ImagePanelOverlays(_repaint.Request);
        _statusBar = new ImagePanelStatusBar(_statusBarRefresh.Request);
        _singleRoi = new ImagePanelSingleRoi(_display, RunOnUiThread);
        _line = new ImagePanelLine(_display, RunOnUiThread);

        _display.BackgroundImage = CheckerboardTile.Shared;
        _lastDisplaySize = _display.ClientSize;

        _display.ImageSizeChanged += (_, _) => FitView();
        _display.PaintRectChanged += OnDisplayPaintRectChanged;

        // Called after the image itself has been painted, so overlays never flicker under it.
        _display.PaintOver += (_, e) => _overlays.Draw(_display, e.Graphics);

        _display.MouseMove += OnDisplayMouseMove;
        _display.MouseLeave += (_, _) => _statusBar.SetPositionAndValue(string.Empty, string.Empty);
        _display.MouseDown += OnDisplayMouseDown;
        _display.MouseUp += OnDisplayMouseUp;
    }

    /// <summary>
    /// Raised when a mouse button goes down over the image, with the pointer already mapped into
    /// image coordinates. Raised in every <see cref="MouseMode"/>; only
    /// <see cref="ImageMouseMode.Custom"/> also takes the left button off the panner for the drag.
    /// </summary>
    /// <remarks>
    /// Distinct from the inherited <see cref="Control.MouseDown"/>, which reports client
    /// coordinates for the panel itself.
    /// </remarks>
    [Category(CategoryCds)]
    [Description("Raised when a mouse button goes down over the image, with the pointer mapped into image coordinates.")]
    public event EventHandler<ImagePanelMouseEventArgs>? ImageMouseDown;

    /// <summary>
    /// Raised as the pointer moves over the image, with the pointer already mapped into image
    /// coordinates.
    /// </summary>
    [Category(CategoryCds)]
    [Description("Raised as the pointer moves over the image, with the pointer mapped into image coordinates.")]
    public event EventHandler<ImagePanelMouseEventArgs>? ImageMouseMove;

    /// <summary>
    /// Raised when a mouse button is released over the image, with the pointer already mapped into
    /// image coordinates.
    /// </summary>
    [Category(CategoryCds)]
    [Description("Raised when a mouse button is released over the image, with the pointer mapped into image coordinates.")]
    public event EventHandler<ImagePanelMouseEventArgs>? ImageMouseUp;

    /// <summary>
    /// What the left mouse button does on this panel. Defaults to <see cref="ImageMouseMode.None"/>
    /// — pan and zoom.
    /// </summary>
    /// <remarks>
    /// One tool at a time: selecting a mode detaches the previous one, so it stops drawing and stops
    /// answering the keyboard. The selection itself survives — switch away from
    /// <see cref="ImageMouseMode.SingleRoi"/> and back and the region is still there. Whatever the
    /// mode, the wheel still zooms and holding the spacebar still forces a pan drag.
    /// </remarks>
    [Category(CategoryCds)]
    [Description("What the left mouse button does on this panel.")]
    [DefaultValue(ImageMouseMode.None)]
    public ImageMouseMode MouseMode
    {
        get => _mouseMode;
        set
        {
            if (!Enum.IsDefined(typeof(ImageMouseMode), value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Not a mouse mode.");
            }

            _mouseMode = value;
            RunOnUiThread(ApplyMouseMode);
        }
    }

    /// <summary>
    /// The single rectangular region of interest. The user can only draw or adjust it while
    /// <see cref="MouseMode"/> is <see cref="ImageMouseMode.SingleRoi"/>.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ImagePanelSingleRoi SingleRoi => _singleRoi;

    /// <summary>
    /// The single line selection. The user can only draw or adjust it while
    /// <see cref="MouseMode"/> is <see cref="ImageMouseMode.Line"/>.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ImagePanelLine Line => _line;

    /// <summary>
    /// Shapes and text painted on top of the image, kept until cleared.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ImagePanelOverlays Overlays => _overlays;

    /// <summary>
    /// The strip along the bottom showing the image format, the pointer's position in image
    /// coordinates and the pixel value under it, plus any fields added with
    /// <see cref="ImagePanelStatusBar.SetField"/>.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ImagePanelStatusBar StatusBar => _statusBar;

    /// <summary>
    /// Whether the status bar shows the displayed image's size and format, e.g.
    /// <c>640 × 480 24bppRgb</c>. Defaults to <see langword="true"/>.
    /// </summary>
    [Category(CategoryCds)]
    [Description("Whether the status bar shows the displayed image's size and format.")]
    [DefaultValue(true)]
    public bool ShowImageFormat
    {
        get => _showImageFormat;
        set
        {
            _showImageFormat = value;
            _statusBar.SetImageFormat(value ? _imageFormat : string.Empty);
        }
    }

    /// <summary>
    /// Displays a copy of the given image. The status bar reports pixel values for 8-bit indexed,
    /// 16-bit greyscale, 24-bit and 32-bit images.
    /// </summary>
    /// <param name="image">The image to display, or null to clear the display.</param>
    public void SetImage(Bitmap? image)
    {
        using var source = new BitmapImageSource(image);
        SetImage(source);
    }

    /// <summary>
    /// Displays a copy of the given image. The status bar reports pixel values for 8-bit indexed,
    /// 16-bit greyscale, 24-bit and 32-bit images.
    /// </summary>
    /// <param name="source">The image to display, or null to clear the display.</param>
    public void SetImage(IImageSource? source)
    {
        IPixelValueFormatter? pixelValues = _statusBar.Visible
            ? ImageSourcePixelValueFormatter.TryCreate(source)
            : null;

        SetImageCore(source, Describe(source), pixelValues);
    }

    /// <summary>
    /// Displays a copy of the given image, with the caller's own description of its format and
    /// reader of its pixel values for the status bar — for images whose true format the display's
    /// GDI pixel format does not capture, such as 16-bit or floating-point data converted for
    /// display.
    /// </summary>
    /// <param name="source">The image to display, or null to clear the display.</param>
    /// <param name="formatText">The size and format shown in the status bar, e.g. <c>640 × 480 CV_16UC1</c>.</param>
    /// <param name="pixelValues">
    /// Reports pixel values for the status bar, or null for none. The panel takes ownership and
    /// disposes it when it is no longer needed. Skip creating one while
    /// <see cref="ImagePanelStatusBar.Visible"/> is false: it would be disposed unused.
    /// </param>
    public void SetImage(IImageSource? source, string formatText, IPixelValueFormatter? pixelValues)
    {
        if (formatText is null)
        {
            pixelValues?.Dispose();
            throw new ArgumentNullException(nameof(formatText));
        }

        SetImageCore(source, formatText, pixelValues);
    }

    /// <summary>
    /// Clears the displayed image.
    /// </summary>
    public void ClearImage() => SetImageCore(null, string.Empty, null);

    /// <summary>
    /// Zooms the image to fill the panel as far as it will go, centred, and keeps it fitted as the
    /// panel is resized.
    /// </summary>
    public void FitToWindow() => RunOnUiThread(FitView);

    /// <summary>
    /// Shows the image at its true pixel size — zoom 1 — centred in the panel, so a large image is
    /// cropped by the panel edges rather than scaled down.
    /// </summary>
    public void ShowActualSize() => RunOnUiThread(() =>
    {
        _display.CentreImageActualSize();
        _viewIsFitted = false;
    });

    /// <summary>
    /// Makes this panel's pan and zoom track <paramref name="master"/>'s: applied immediately, and
    /// re-applied whenever <paramref name="master"/>'s pan or zoom changes.
    /// </summary>
    /// <param name="master">The panel whose pan and zoom this panel should follow.</param>
    public void SyncPanAndZoomFrom(ImagePanel master)
    {
        if (master is null) { throw new ArgumentNullException(nameof(master)); }
        if (ReferenceEquals(master, this)) { throw new ArgumentException("A panel cannot follow itself.", nameof(master)); }

        RunOnUiThread(() =>
        {
            DetachSyncSource();
            _display.SyncPaintRectFromOther(master._display);
            _syncSource = master;
            master._display.PaintRectChanged += OnSyncSourcePaintRectChanged;
        });
    }

    /// <summary>
    /// Stops this panel following another panel's pan and zoom, leaving the view as it is. Does
    /// nothing if no master was nominated with <see cref="SyncPanAndZoomFrom"/>.
    /// </summary>
    public void ClearPanAndZoomSync() => RunOnUiThread(DetachSyncSource);

    /// <inheritdoc/>
    protected override void OnHandleCreated(EventArgs e)
    {
        _dispatcher.Capture();
        base.OnHandleCreated(e);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            IPixelValueFormatter? pixelValues;

            lock (_sampleGate)
            {
                _isDisposed = true;
                pixelValues = _pixelValues;
                _pixelValues = null;
            }

            pixelValues?.Dispose();
            DetachSyncSource();

            // Null-conditional: Dispose can run from a failed constructor.
            _singleRoi?.Dispose();
            _line?.Dispose();
        }

        base.Dispose(disposing);
    }

    private static string Describe(IImageSource? source)
    {
        if (source is null || !source.IsImageAvailable)
        {
            return string.Empty;
        }

        string format = source.PixelFormat.ToString();
        const string prefix = "Format";

        if (format.StartsWith(prefix, StringComparison.Ordinal))
        {
            format = format.Substring(prefix.Length);
        }

        return $"{source.Width} × {source.Height} {format}";
    }

    private void SetImageCore(IImageSource? source, string formatText, IPixelValueFormatter? pixelValues)
    {
        if (_isDisposed)
        {
            pixelValues?.Dispose();
            return;
        }

        _display.SetImage(source);

        bool hasImage = source is not null && source.IsImageAvailable;

        if (!hasImage)
        {
            pixelValues?.Dispose();
            pixelValues = null;
            formatText = string.Empty;
        }

        ReplacePixelValues(pixelValues);

        _imageFormat = formatText;

        if (_showImageFormat)
        {
            _statusBar.SetImageFormat(formatText);
        }
    }

    private void ReplacePixelValues(IPixelValueFormatter? next)
    {
        IPixelValueFormatter? previous;

        lock (_sampleGate)
        {
            if (_isDisposed)
            {
                previous = next;
            }
            else
            {
                previous = _pixelValues;
                _pixelValues = next;
            }
        }

        previous?.Dispose();
    }

    private void RunOnUiThread(Action action)
    {
        if (_dispatcher.IsOnUIThread)
        {
            if (!_isDisposed)
            {
                action();
            }

            return;
        }

        // FIFO through the captured context, so calls from one thread are applied in order. If the
        // message loop has gone the panel is being torn down, and the change is moot.
        _dispatcher.TryPost(() =>
        {
            if (!_isDisposed)
            {
                action();
            }
        });
    }

    private void ApplyMouseMode()
    {
        ImageMouseMode mode = _mouseMode;

        // Leaving Custom mid-drag would otherwise strand the display's suppression counter.
        ReleaseCustomDragSuppression();

        // Exactly one tool attached: the managers hook the display's mouse events with no
        // knowledge of each other.
        _singleRoi.SetActive(mode == ImageMouseMode.SingleRoi);
        _line.SetActive(mode == ImageMouseMode.Line);
    }

    private void FitView()
    {
        _fitting = true;
        try
        {
            _display.FitToWindowCentred();
        }
        finally
        {
            _fitting = false;
        }

        _viewIsFitted = true;
        _lastDisplaySize = _display.ClientSize;
    }

    private void OnDisplayPaintRectChanged(object? sender, PaintRectChangedEventArgs e)
    {
        if (_fitting)
        {
            return;
        }

        // The display recalculates its paint rect when it is resized; anything else is a pan, a
        // zoom or a sync, all of which mean the view is no longer the fitted one.
        Size displaySize = _display.ClientSize;

        if (displaySize != _lastDisplaySize)
        {
            _lastDisplaySize = displaySize;

            if (_viewIsFitted)
            {
                FitView();
            }

            return;
        }

        _viewIsFitted = false;
    }

    // Both panels are only invalidated, and Windows then paints them in sibling z-order, so a
    // follower ahead of its master in the layout would repaint first and look as if it were leading
    // the drag. Painting the master now puts it ahead of the follower.
    private void OnSyncSourcePaintRectChanged(object? sender, PaintRectChangedEventArgs e)
    {
        e.Sender.Update();
        _display.SyncPaintRectFromOther(e.Sender);
    }

    private void DetachSyncSource()
    {
        if (_syncSource is null)
        {
            return;
        }

        _syncSource._display.PaintRectChanged -= OnSyncSourcePaintRectChanged;
        _syncSource = null;
    }

    private void OnDisplayMouseMove(object? sender, MouseEventArgs e)
    {
        RaiseMouseEvent(ImageMouseMove, e);
        UpdateStatusBarFromMouse(e);
    }

    private void OnDisplayMouseDown(object? sender, MouseEventArgs e)
    {
        // Claim the drag before the display's own panner sees it: BitmapDisplayPanel.OnMouseDown
        // raises the event first and only then asks whether dragging is allowed. Per drag rather
        // than for the whole mode, so that the spacebar still forces a plain pan in Custom mode.
        if (_mouseMode == ImageMouseMode.Custom
            && e.Button == MouseButtons.Left
            && !Win32Imports.IsSpacebarPressed())
        {
            _display.SuppressDragging();
            _customDragSuppressed = true;
        }

        RaiseMouseEvent(ImageMouseDown, e);
    }

    private void OnDisplayMouseUp(object? sender, MouseEventArgs e)
    {
        ReleaseCustomDragSuppression();
        RaiseMouseEvent(ImageMouseUp, e);
    }

    private void ReleaseCustomDragSuppression()
    {
        if (!_customDragSuppressed)
        {
            return;
        }

        _customDragSuppressed = false;
        _display.UnsuppressDragging();
    }

    private void RaiseMouseEvent(EventHandler<ImagePanelMouseEventArgs>? handler, MouseEventArgs e)
    {
        if (handler is null)
        {
            return;
        }

        Size imageSize = _display.ImageSize;
        PointF point = _display.MapDisplayToImage(e.Location);

        bool isOverImage =
            !imageSize.IsEmpty
            && point.X >= 0
            && point.Y >= 0
            && point.X < imageSize.Width
            && point.Y < imageSize.Height;

        handler(this, new ImagePanelMouseEventArgs(
            e.Button, e.Location, point, isOverImage, Win32Imports.IsSpacebarPressed()));
    }

    /// <summary>
    /// Reports the pointer's position in image coordinates, and the value of the pixel under it.
    /// Nothing is mapped or sampled while the status bar is hidden.
    /// </summary>
    private void UpdateStatusBarFromMouse(MouseEventArgs e)
    {
        if (!_statusBar.Visible)
        {
            return;
        }

        Size imageSize = _display.ImageSize;

        if (imageSize.IsEmpty)
        {
            _statusBar.SetPositionAndValue(string.Empty, string.Empty);
            return;
        }

        PointF point = _display.MapDisplayToImage(e.Location);

        // Floored, not rounded: a pixel covers the half-open range [n, n+1).
        int x = (int)Math.Floor(point.X);
        int y = (int)Math.Floor(point.Y);

        if (x < 0 || y < 0 || x >= imageSize.Width || y >= imageSize.Height)
        {
            _statusBar.SetPositionAndValue(string.Empty, string.Empty);
            return;
        }

        string value;
        lock (_sampleGate)
        {
            value = _pixelValues?.Format(x, y) ?? string.Empty;
        }

        _statusBar.SetPositionAndValue($"x={x} y={y}", value);
    }

    private void RefreshStatusBar()
    {
        bool visible = _statusBar.Visible;

        _statusLabel.Visible = visible;
        _statusLabel.Text = visible ? _statusBar.Render() : string.Empty;

        // Switched off: drop the pixel copy kept only for the value readout.
        if (!visible)
        {
            ReplacePixelValues(null);
        }
    }

    /// <summary>
    /// Runs an action on the UI thread, at most once per message: requests from a worker made
    /// before the posted run starts are absorbed by it. Adding a thousand shapes in a loop then
    /// posts one repaint, not a thousand.
    /// </summary>
    private sealed class CoalescedUiAction(ImagePanel owner, Action action)
    {
        private int _pending;

        public void Request()
        {
            if (owner._dispatcher.IsOnUIThread)
            {
                if (!owner._isDisposed)
                {
                    action();
                }

                return;
            }

            if (Interlocked.Exchange(ref _pending, 1) == 1)
            {
                return;
            }

            if (!owner._dispatcher.TryPost(Run))
            {
                Volatile.Write(ref _pending, 0);
            }
        }

        private void Run()
        {
            // Cleared before running, so a request made while this runs posts again.
            Volatile.Write(ref _pending, 0);

            if (!owner._isDisposed)
            {
                action();
            }
        }
    }
}
