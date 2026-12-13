using System.ComponentModel;
using System.Drawing.Drawing2D;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.Utils;

namespace CDS.ImageDisplay.WinForms.Overlays;

/// <summary>
/// A list of shapes and a caption box painted on top of a <see cref="BitmapDisplay.BitmapDisplayPanel"/>'s
/// image. Drop one on a form and set <see cref="BitmapDisplayPanel"/>, then add shapes in image
/// coordinates; there is no paint handler or drawing spec to manage. Shapes are drawn in the order they
/// are added and kept until cleared. The <see cref="TextPanel"/> is drawn on top of them.
/// </summary>
/// <remarks>
/// <para>
/// Every member except <see cref="BitmapDisplayPanel"/> may be called from any thread and never waits
/// for the UI thread: the repaint is posted to it, and many changes made before it runs cost one repaint. Set
/// <see cref="BitmapDisplayPanel"/> on the UI thread.
/// </para>
/// <para>
/// To replace one frame's results with the next without the panel ever painting a half-built set,
/// wrap the changes in <see cref="BeginUpdate"/>:
/// <code>
/// using (overlays.BeginUpdate())
/// {
///     overlays.Clear();
///     overlays.AddCircle(centre, 10f);
///     overlays.TextPanel.AddText("Found 1");
/// }
/// </code>
/// </para>
/// <para>
/// Several managers may share a panel, as independent layers. They paint in the order they were
/// attached, along with any other <see cref="BitmapDisplay.BitmapDisplayPanel.PaintOver"/> handlers
/// such as a ROI manager's.
/// </para>
/// </remarks>
public sealed class OverlayManager : Component
{
    private const string CategoryCds = "CDS";

    private readonly List<Action<BitmapDisplayPanel, Graphics>> _shapes = [];
    private readonly UIDispatcher _dispatcher = new();
    private volatile bool _enabled = true;
    private volatile bool _isDisposed;
    private int _repaintPending;

    /// <summary>UI thread only.</summary>
    private BitmapDisplayPanel? _display;

    /// <summary>Guarded by <see cref="Gate"/>. Set while an update is open, so paint sees the previous frame.</summary>
    private Action<BitmapDisplayPanel, Graphics>[]? _frozenShapes;

    /// <summary>Guarded by <see cref="Gate"/>.</summary>
    private int _updateDepth;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverlayManager"/> class. Create it on the UI thread.
    /// </summary>
    public OverlayManager()
    {
        _dispatcher.Capture();
        TextPanel = new OverlayTextPanel(this);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OverlayManager"/> class and adds it to a container.
    /// Create it on the UI thread.
    /// </summary>
    /// <param name="container">The container that disposes this component.</param>
    public OverlayManager(IContainer container)
        : this()
    {
        if (container is null) { throw new ArgumentNullException(nameof(container)); }

        container.Add(this);
    }

    /// <summary>
    /// The panel the overlays are drawn on, or null for none. Set this on the UI thread.
    /// </summary>
    [Category(CategoryCds)]
    [DefaultValue(null)]
    public BitmapDisplayPanel? BitmapDisplayPanel
    {
        get => _display;
        set
        {
            if (_display == value)
            {
                return;
            }

            if (_display is not null)
            {
                _display.PaintOver -= Display_PaintOver;
                _display.Invalidate();
            }

            _display = value;

            if (_display is not null)
            {
                _dispatcher.Capture();
                _display.PaintOver += Display_PaintOver;
                _display.Invalidate();
            }
        }
    }

    /// <summary>
    /// True to draw the overlays, false to skip them without clearing them. Defaults to true.
    /// </summary>
    [Category(CategoryCds)]
    [DefaultValue(true)]
    public bool Enabled
    {
        get => _enabled;
        set
        {
            _enabled = value;
            RequestRepaint();
        }
    }

    /// <summary>
    /// A caption box for results, timings and other ad hoc readouts, pinned to the top-left corner
    /// of the display rather than to the image.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public OverlayTextPanel TextPanel { get; }

    /// <summary>Guards the shape list, the text panel's lines and the update state.</summary>
    internal object Gate { get; } = new();

    /// <summary>
    /// Starts a batch of changes: until the returned scope is disposed, the panel keeps painting
    /// the overlays as they were, then swaps in the result and repaints once. Covers the shapes and
    /// the <see cref="TextPanel"/>. Scopes may nest; the swap happens when the outermost one closes.
    /// </summary>
    /// <returns>A scope that ends the batch when disposed.</returns>
    public IDisposable BeginUpdate()
    {
        lock (Gate)
        {
            if (_updateDepth++ == 0)
            {
                _frozenShapes = [.. _shapes];
                TextPanel.Freeze();
            }
        }

        return new UpdateScope(this);
    }

    /// <summary>
    /// Adds a rectangle.
    /// </summary>
    /// <param name="rect">The rectangle, in image coordinates.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public void AddRectangle(
        RectangleF rect,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new RectangleShape { Rect = rect };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a circle.
    /// </summary>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="radius">The radius, in image pixels.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public void AddCircle(
        PointF centre,
        float radius,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new CircleShape { Centre = centre, Radius = radius };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds an ellipse.
    /// </summary>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="majorAxis">The major axis length, in image pixels.</param>
    /// <param name="minorAxis">The minor axis length, in image pixels.</param>
    /// <param name="angleDegrees">The clockwise rotation of the major axis, in degrees.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public void AddEllipse(
        PointF centre,
        float majorAxis,
        float minorAxis,
        float angleDegrees = 0f,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new EllipseShape
        {
            Centre = centre,
            MajorAxis = majorAxis,
            MinorAxis = minorAxis,
            MajorAxisAngleDegrees = angleDegrees,
        };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a rotated rectangle, using the OpenCV <c>RotatedRect</c> convention.
    /// </summary>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="width">The width, in image pixels.</param>
    /// <param name="height">The height, in image pixels.</param>
    /// <param name="angleDegrees">The clockwise rotation, in degrees.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public void AddRotatedRectangle(
        PointF centre,
        float width,
        float height,
        float angleDegrees = 0f,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new RotatedRectangleShape { Centre = centre, Width = width, Height = height, Angle = angleDegrees };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a donut (or donut-slice, when <paramref name="sweepAngle"/> is less than 360).
    /// </summary>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="semiMajorAxis">The semi-major axis of the reference ellipse, in image pixels.</param>
    /// <param name="semiMinorAxis">The semi-minor axis of the reference ellipse, in image pixels.</param>
    /// <param name="thickness">The radial thickness of the ring, in image pixels. Defaults to 10.</param>
    /// <param name="startAngle">The angle the arc starts at, in degrees clockwise from the positive x-axis.</param>
    /// <param name="sweepAngle">The sweep of the arc, in degrees. Defaults to 360 (a full ring).</param>
    /// <param name="majorAxisAngleDegrees">The clockwise rotation of the major axis, in degrees.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public void AddDonut(
        PointF centre,
        float semiMajorAxis,
        float semiMinorAxis,
        float thickness = 10f,
        float startAngle = 0f,
        float sweepAngle = 360f,
        float majorAxisAngleDegrees = 0f,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new DonutShape
        {
            Centre = centre,
            SemiMajorAxis = semiMajorAxis,
            SemiMinorAxis = semiMinorAxis,
            Thickness = thickness,
            StartAngle = startAngle,
            SweepAngle = sweepAngle,
            MajorAxisAngleDegrees = majorAxisAngleDegrees,
        };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a straight line.
    /// </summary>
    /// <param name="start">The start point, in image coordinates.</param>
    /// <param name="end">The end point, in image coordinates.</param>
    /// <param name="lineColor">The line colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The line width, in image pixels. Defaults to 1.</param>
    /// <param name="lineStyle">The line dash style. Defaults to solid.</param>
    public void AddLine(
        PointF start,
        PointF end,
        Color? lineColor = null,
        float lineWidth = 1f,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new LineShape { Start = start, End = end };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor: null);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a polygon.
    /// </summary>
    /// <param name="points">The vertices, in image coordinates.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public void AddPolygon(
        IEnumerable<PointF> points,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        if (points is null) { throw new ArgumentNullException(nameof(points)); }

        var shape = new PolygonShape();
        shape.SetPoints(points.ToArray());
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a crosshair.
    /// </summary>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="length">The length of each arm, in image pixels. Defaults to 10.</param>
    /// <param name="centreGap">The gap between the centre and each arm, in image pixels. Defaults to 2.</param>
    /// <param name="lineColor">The line colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The line width, in image pixels. Defaults to 1.</param>
    /// <param name="lineStyle">The line dash style. Defaults to solid.</param>
    public void AddCrosshair(
        PointF centre,
        float length = 10f,
        float centreGap = 2f,
        Color? lineColor = null,
        float lineWidth = 1f,
        DashStyle lineStyle = DashStyle.Solid)
    {
        var shape = new CrosshairShape { Centre = centre, Length = length, CentreGap = centreGap };
        DrawingSpec spec = CreateSpec(lineColor, lineWidth, lineStyle, fillColor: null);
        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Adds a piece of text at a location on the image. For a caption box of readouts, use
    /// <see cref="TextPanel"/> instead.
    /// </summary>
    /// <param name="text">The text to display.</param>
    /// <param name="location">The top-left corner of the text, in image coordinates.</param>
    /// <param name="color">The text colour. Defaults to red if not specified.</param>
    /// <param name="fontSize">The font size. Defaults to 12.</param>
    /// <param name="fontName">The font name. Defaults to "Arial".</param>
    /// <param name="fontStyle">The font style. Defaults to <see cref="FontStyle.Regular"/>.</param>
    public void AddText(
        string text,
        PointF location,
        Color? color = null,
        int fontSize = 12,
        string fontName = "Arial",
        FontStyle fontStyle = FontStyle.Regular)
    {
        if (text is null) { throw new ArgumentNullException(nameof(text)); }
        if (fontName is null) { throw new ArgumentNullException(nameof(fontName)); }

        var shape = new TextShape { Text = text, Location = location };
        var spec = new DrawingSpec();
        spec.Fill.Color = color ?? Color.Red;
        spec.Font.FontSize = fontSize;
        spec.Font.FontName = fontName;
        spec.Font.FontStyle = fontStyle;

        AddShape((display, graphics) => shape.Draw(display, graphics, spec));
    }

    /// <summary>
    /// Removes everything drawn on top of the image: the shapes and the <see cref="TextPanel"/>'s
    /// lines. To discard only one of the two, use <see cref="ClearShapes"/> or
    /// <see cref="OverlayTextPanel.Clear"/>.
    /// </summary>
    public void Clear()
    {
        using (BeginUpdate())
        {
            ClearShapes();
            TextPanel.Clear();
        }
    }

    /// <summary>
    /// Removes the shapes, leaving the <see cref="TextPanel"/>'s lines in place.
    /// </summary>
    public void ClearShapes()
    {
        lock (Gate) { _shapes.Clear(); }
        NotifyChanged();
    }

    /// <summary>
    /// Repaints, unless an update is open — then the repaint waits for the update to close.
    /// </summary>
    internal void NotifyChanged()
    {
        lock (Gate)
        {
            if (_updateDepth > 0)
            {
                return;
            }
        }

        RequestRepaint();
    }

    /// <summary>
    /// Draws every shape, in the order added, followed by the text panel. UI thread.
    /// </summary>
    internal void Draw(BitmapDisplayPanel display, Graphics graphics)
    {
        if (!_enabled)
        {
            return;
        }

        Action<BitmapDisplayPanel, Graphics>[] shapes;
        lock (Gate) { shapes = _frozenShapes ?? [.. _shapes]; }

        foreach (Action<BitmapDisplayPanel, Graphics> shape in shapes)
        {
            shape(display, graphics);
        }

        TextPanel.Draw(display, graphics);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _isDisposed = true;
            BitmapDisplayPanel = null;
        }

        base.Dispose(disposing);
    }

    private void Display_PaintOver(object? sender, PaintOverEventArgs e)
    {
        if (sender is BitmapDisplayPanel display)
        {
            Draw(display, e.Graphics);
        }
    }

    /// <summary>
    /// Invalidates the panel on the UI thread. From another thread, requests made before the posted
    /// run starts are absorbed by it, so adding a thousand shapes in a loop posts one repaint.
    /// </summary>
    private void RequestRepaint()
    {
        if (_dispatcher.IsOnUIThread)
        {
            InvalidateDisplay();
            return;
        }

        if (Interlocked.Exchange(ref _repaintPending, 1) == 1)
        {
            return;
        }

        if (!_dispatcher.TryPost(RunPostedRepaint))
        {
            Volatile.Write(ref _repaintPending, 0);
        }
    }

    private void RunPostedRepaint()
    {
        // Cleared before running, so a request made while this runs posts again.
        Volatile.Write(ref _repaintPending, 0);
        InvalidateDisplay();
    }

    private void InvalidateDisplay()
    {
        if (!_isDisposed)
        {
            _display?.Invalidate();
        }
    }

    private void EndUpdate()
    {
        lock (Gate)
        {
            if (--_updateDepth > 0)
            {
                return;
            }

            _frozenShapes = null;
            TextPanel.Unfreeze();
        }

        RequestRepaint();
    }

    private void AddShape(Action<BitmapDisplayPanel, Graphics> draw)
    {
        lock (Gate) { _shapes.Add(draw); }
        NotifyChanged();
    }

    private static DrawingSpec CreateSpec(Color? lineColor, float lineWidth, DashStyle lineStyle, Color? fillColor)
    {
        var spec = new DrawingSpec();

        if (lineColor.HasValue) { spec.Lines.Color = lineColor.Value; }
        spec.Lines.Width = lineWidth;
        spec.Lines.DashStyle = lineStyle;

        if (fillColor.HasValue) { spec.Fill.Color = fillColor.Value; }

        return spec;
    }

    private sealed class UpdateScope(OverlayManager owner) : IDisposable
    {
        private OverlayManager? _owner = owner;

        public void Dispose() => Interlocked.Exchange(ref _owner, null)?.EndUpdate();
    }
}
