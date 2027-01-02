# Display panel

`BitmapDisplayPanel` is the central control. Drop it on a form (designer or code), set a display mode, and call `SetImage`.

```csharp
bitmapDisplayPanel.DisplayMode = BitmapDisplayMode.FitToWindowCentred;

using var bitmap = new Bitmap("photo.jpg");
bitmapDisplayPanel.SetImage(bitmap);   // safe to call from any thread
```

## Display modes

| Mode | Behaviour |
|---|---|
| `FitToWindowCentred` | Scales to fill the control, maintaining aspect ratio |
| `ActualSizeCentred` | 1:1 zoom, centred |
| `Free` | User-controlled pan and zoom |

Set via the `DisplayMode` property (also available in the WinForms designer under the **CDS** category).

## Background

With no settings at all, a faint pastel checkerboard fills the panel while there is no image, and surrounds the image once there is one. To use something else, set `BackColor` or `BackgroundImage`. Either one replaces the pattern in both places.

## Zoom and pan

Zoom and pan are available in `Free` mode.

**Mouse and keyboard interactions:**

| Action | Effect |
|---|---|
| Scroll wheel | Zoom in/out, anchored to the cursor position |
| Left drag | Pan |
| Arrow keys | Pan (control must have keyboard focus) |
| Spacebar + left drag | Pan while another interaction (e.g. an annotation) is active |

**Programmatic control:**

```csharp
panel.ZoomIn();
panel.ZoomOut();
panel.ResetZoom();           // back to 1:1
panel.CentreImage();         // re-centre without changing zoom
panel.FitToWindowCentred();  // fit and centre
```

**Synchronise two panels** (e.g. for side-by-side comparison):

```csharp
panel2.SyncPaintRectFromOther(panel1);
```

`ZoomManager` snaps exactly to 1.0× within a small tolerance so a single step never produces 0.999× or 1.001×.

## Thread-safe image updates

`SetImage` accepts either a `Bitmap` or an `IImageSource`. When called from a background thread it queues the image for the UI thread and returns immediately. Rapid producers coalesce to one pending update so the message loop cannot accumulate a backlog.

The panel captures its UI thread and `SynchronizationContext` when it is constructed, so this also works before the control is shown (the image appears once the message loop runs). Frames set after the panel is disposed, for example while a form is closing, are ignored rather than throwing. `ClearImage()` is thread-safe in the same way.

```csharp
// In a camera capture loop on a worker thread:
bitmapDisplayPanel.SetImage(frame);
```

## Coordinate mapping

Three coordinate spaces exist:

| Space | Description |
|---|---|
| *image* | Pixels in the source bitmap |
| *display* | Pixels in the control's client area |
| *paint-rect* | The sub-rectangle of the client area where the image is actually rendered |

Mapping methods:

```csharp
// Image pixel under the mouse:
PointF imagePoint = panel.MapDisplayToImage(e.Location);

// Screen rectangle for an image region:
Rectangle screenRect = panel.MapImageToDisplay(
    new RectangleF(x, y, w, h),
    DisplayPixelAlign.TopLeft);
```

`PaintRect` gives you the current paint-rect, and `SizeOfHalfDisplayPixel` is useful when you need pixel-perfect alignment in custom drawing.

### Overlay scale factor

When overlays are generated at a different resolution than the image being displayed, set `MapImageToDisplayScaleFactor` so that the mapping functions compensate automatically.

```csharp
// Overlays were produced against a full-resolution image,
// but we are displaying a half-resolution thumbnail:
panel.MapImageToDisplayScaleFactor = 0.5f;

// Now overlay coords map correctly to display coords:
Rectangle screenRect = panel.MapImageToDisplay(
    new RectangleF(overlayX, overlayY, overlayW, overlayH),
    DisplayPixelAlign.TopLeft);
```

The factor is clamped to [0.01, 100.0] and defaults to 1.0. It affects only the coordinate-mapping functions — image rendering is unchanged.

`MapDisplayToImage` applies the inverse, so ROI coordinates returned from the panel are in the same overlay space. When you need the raw image-pixel coordinate (e.g. for internal hit-testing), use `MapDisplayToImageIgnoringScaleFactor`.

## Greyscale palette

For 8-bit indexed (greyscale) images, the `GreyscalePaletteMode` property controls how pixel values are mapped to colours. It has no effect on 24/32-bit images. A palette only changes the bitmap's colour table, and is applied when it changes rather than on every frame, so it costs nothing per frame. Set the palette properties on the UI thread: unlike `SetImage`, they are not marshalled.

| Mode | Behaviour |
|---|---|
| `Standard` | 0 → black, 255 → white (default) |
| `Inverted` | 0 → white, 255 → black |
| `HighlightSaturated` | Standard greyscale, but saturated pixels (255) are red |
| `HighlightClipped` | Standard greyscale, but saturated pixels (255) are red and zero-level pixels (0) are blue |
| `Fire` | ImageJ's "Fire": black → blue → red → orange → white |
| `Hot` | black → red → yellow → white |
| `Jet` | blue → cyan → yellow → red. High contrast, but not perceptually uniform |
| `Viridis` | dark blue → green → yellow. Perceptually uniform and colour-blind friendly |
| `Inferno` | black → purple → orange → pale yellow. Perceptually uniform |
| `Custom` | `CustomGreyscalePalette`, or `Standard` while that is null |

```csharp
// Flag blown-out and fully dark pixels while setting exposure:
panel.GreyscalePaletteMode = GreyscalePaletteMode.HighlightClipped;

// Bring out faint intensity differences:
panel.GreyscalePaletteMode = GreyscalePaletteMode.Viridis;
```

Changing the mode triggers an immediate repaint.

### Custom palettes

`GreyscalePalette` is an immutable 256-entry palette. Make one from colour stops, which are blended linearly, or from exactly 256 colours, then select it with the `Custom` mode. Every entry is made fully opaque, so alpha in the colours you supply is ignored:

```csharp
// Greyscale, with everything from 200 up banded in orange:
panel.CustomGreyscalePalette = GreyscalePalette.FromStops(
    [0, 199, 200, 255],
    [Color.Black, Color.FromArgb(199, 199, 199), Color.DarkOrange, Color.DarkOrange]);
panel.GreyscalePaletteMode = GreyscalePaletteMode.Custom;

// Or one colour per grey level:
panel.CustomGreyscalePalette = GreyscalePalette.FromColors(myColours); // 256 colours
```

Setting `CustomGreyscalePalette` does not change the mode. `GreyscalePalette.ForMode(mode)` returns the built-in palettes, for example to draw a colour bar, and `EffectiveGreyscalePalette` is the one the panel is currently showing.

## Custom image sources

Implement `IImageSource` to feed a native pixel buffer without creating an intermediate `Bitmap`. This is useful for OpenCV `Mat` or other image types that expose a pointer to their data:

```csharp
public class MatImageSource : IImageSource
{
    private readonly Mat _mat;
    public MatImageSource(Mat mat) => _mat = mat;
    public bool IsImageAvailable => true;
    public int Width  => _mat.Width;
    public int Height => _mat.Height;
    public int Stride => (int)_mat.Step();
    public Size Size  => new(_mat.Width, _mat.Height);
    public IntPtr Scan0 => _mat.Data;
    public PixelFormat PixelFormat => PixelFormat.Format24bppRgb;
}

bitmapDisplayPanel.SetImage(new MatImageSource(mat));
```

`Stride` need not be a multiple of 4, and `Scan0` may point into a larger buffer — a sub-Mat (ROI) can be passed as it is, with its parent's step as the stride. Row N starts at `Scan0 + N × Stride`, so for a bottom-up image the stride is negative and `Scan0` points at the last row in memory. The panel never reads past the last pixel of the last row, and copies the pixels into its own bitmap once, so the source can be released as soon as `SetImage` returns. A stride shorter than one row of pixels makes `SetImage` throw `ArgumentException`, leaving the display unchanged; a source with zero width or height clears it.

## Paint hooks

Subscribe to `PaintOver` or `PaintUnder` for flicker-free custom drawing. Both events receive a `Graphics` object tied to the double-buffered paint cycle.

```csharp
bitmapDisplayPanel.PaintOver += (sender, e) =>
{
    e.Graphics.DrawLine(Pens.Red, 0, 0, 100, 100);
};
```

`PaintUnder` fires before the image is composited; `PaintOver` fires after. Both pass a `PaintOverEventArgs` with `Sender` (the panel), `Graphics`, and `PaintRect`.

`PaintRectChanged` fires whenever the region occupied by the image changes (e.g. on zoom, pan, or resize), which is useful for synchronising external overlays.

## Rendering quality options

Four panel properties trade speed for appearance. All are off by default, which is the fastest behaviour and the one earlier versions had, so turn on only what an application needs.

| Property | Default | When on |
|---|---|---|
| `OverlayAntiAliasing` | `false` | `PaintOver` handlers start with `SmoothingMode.AntiAlias` and `PixelOffsetMode.Half`, so ROIs, line selections, overlays and your own drawing are anti-aliased. The half-pixel offset keeps 1-pixel lines on whole coordinates crisp. The image and `PaintUnder` are unaffected. |
| `ScaleOverlayHandlesWithDpi` | `false` | ROI grapples, line selection handles, annotation handles and the `DragBorder` hit-test margins are treated as logical (96 dpi) pixels and scaled to the panel's DPI, for drawing and hit-testing. At 200% a 6-pixel grapple is 12 pixels across and as easy to grab as at 100%. |
| `ScaleOverlayPensWithDpi` | `false` | Pens taken from `DrawingToolsPool` while `PaintOver` is raised are scaled to the panel's DPI. Leave it off where measurement lines must stay exactly one device pixel wide. Pens you create yourself are not changed. |
| `ZoomedOutRendering` | `NearestNeighbour` | `SmoothWhenIdle`: below 1:1 the image is drawn nearest-neighbour while it is panned, zoomed or updated, then rendered once with high-quality filtering after it has been still for a quarter of a second. Later repaints, such as dragging an ROI, reuse that render. |

```csharp
// Crisp-looking overlays that keep their physical size on high-DPI monitors:
panel.OverlayAntiAliasing = true;
panel.ScaleOverlayHandlesWithDpi = true;
panel.ScaleOverlayPensWithDpi = true;

// No shimmer or moiré on large images viewed zoomed out:
panel.ZoomedOutRendering = ZoomedOutRendering.SmoothWhenIdle;
```

At 1:1 and above the image is always drawn nearest-neighbour, whatever `ZoomedOutRendering` is set to, so every image pixel stays a sharp block.

The smooth render costs time in proportion to the source pixels it covers: on an 8000×6000 image it takes roughly 85–150 ms, against 30–65 ms for a nearest-neighbour paint (the `ImagePaintBenchmark` in `BenchmarkTests`). It runs once per settle rather than on every paint, but a drag that starts at that moment waits for it to finish. While new frames keep arriving, as with live video, the panel never settles and stays nearest-neighbour. The render is held in a bitmap the size of the visible image area, so expect up to about 8 MB per panel at 1920×1080.

The DPI options take effect when the application is DPI-aware — `PerMonitorV2` to follow each monitor. A DPI-unaware application always sees 96 dpi, so they change nothing.
