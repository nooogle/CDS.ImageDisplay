using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.Overlays;

namespace UnitTests.BitmapDisplay;

/// <summary>
/// Tests for the <see cref="BitmapDisplayPanel"/> display options: overlay anti-aliasing, DPI-scaled overlay
/// handles and pens, and zoomed-out rendering.
/// </summary>
[TestClass]
[TestCategory("DisplayOptions")]
public sealed class BitmapDisplayPanelDisplayOptionsTests
{
    [TestMethod]
    public void NewPanel_DisplayOptions_DefaultToFastestBehaviour()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel();

            panel.OverlayAntiAliasing.Should().BeFalse();
            panel.ScaleOverlayHandlesWithDpi.Should().BeFalse();
            panel.ScaleOverlayPensWithDpi.Should().BeFalse();
            panel.ZoomedOutRendering.Should().Be(ZoomedOutRendering.NearestNeighbour);
        });
    }

    [TestMethod]
    [DataRow(6, 96, 6)]
    [DataRow(6, 144, 9)]
    [DataRow(6, 192, 12)]
    [DataRow(8, 120, 10)]
    [DataRow(10, 144, 15)]
    [DataRow(0, 192, 0)]
    public void ScaleToDpi_GivenDpi_ScalesRelativeTo96(int logicalPixels, int deviceDpi, int expected)
    {
        BitmapDisplayPanel.ScaleToDpi(logicalPixels, deviceDpi).Should().Be(expected);
    }

    [TestMethod]
    public void ScaleOverlayHandle_ScalingOff_ReturnsLogicalValue()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel();

            panel.ScaleOverlayHandle(10).Should().Be(10);
        });
    }

    [TestMethod]
    public void ScaleOverlayHandle_ScalingOn_ScalesToPanelDpi()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel { ScaleOverlayHandlesWithDpi = true };

            panel.ScaleOverlayHandle(10).Should().Be(BitmapDisplayPanel.ScaleToDpi(10, panel.DeviceDpi));
        });
    }

    [TestMethod]
    public void ZoomedOutRendering_UndefinedValue_ThrowsAndKeepsCurrentValue()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel();

            Action act = () => panel.ZoomedOutRendering = (ZoomedOutRendering)99;

            act.Should().Throw<ArgumentOutOfRangeException>();
            panel.ZoomedOutRendering.Should().Be(ZoomedOutRendering.NearestNeighbour);
        });
    }

    [TestMethod]
    public void RaisePaintOver_AntiAliasingOff_HandlersGetUnchangedGraphicsModes()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel();
            using var canvas = new Bitmap(8, 8);
            using Graphics graphics = Graphics.FromImage(canvas);
            SmoothingMode smoothingBefore = graphics.SmoothingMode;
            PixelOffsetMode offsetBefore = graphics.PixelOffsetMode;

            (SmoothingMode Smoothing, PixelOffsetMode Offset)? seen = null;
            panel.PaintOver += (_, e) => seen = (e.Graphics.SmoothingMode, e.Graphics.PixelOffsetMode);

            panel.RaisePaintOver(graphics);

            seen.Should().Be((smoothingBefore, offsetBefore));
        });
    }

    [TestMethod]
    public void RaisePaintOver_AntiAliasingOn_HandlersGetAntiAliasAndHalfPixelOffset()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel { OverlayAntiAliasing = true };
            using var canvas = new Bitmap(8, 8);
            using Graphics graphics = Graphics.FromImage(canvas);

            (SmoothingMode Smoothing, PixelOffsetMode Offset)? seen = null;
            panel.PaintOver += (_, e) => seen = (e.Graphics.SmoothingMode, e.Graphics.PixelOffsetMode);

            panel.RaisePaintOver(graphics);

            seen.Should().Be((SmoothingMode.AntiAlias, PixelOffsetMode.Half));
        });
    }

    [TestMethod]
    public void RaisePaintOver_ScalePensOn_PoolPensScaledOnlyInsideHandlers()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel { ScaleOverlayPensWithDpi = true };
            using var canvas = new Bitmap(8, 8);
            using Graphics graphics = Graphics.FromImage(canvas);
            var spec = new PenSpec { Color = Color.Red, Width = 2f };

            float? widthInHandler = null;
            panel.PaintOver += (_, _) => widthInHandler = DrawingToolsPool.GetPen(spec).Width;

            panel.RaisePaintOver(graphics);

            widthInHandler.Should().BeApproximately(2f * panel.DeviceDpi / 96f, 0.001f);
            DrawingToolsPool.GetPen(spec).Width.Should().Be(2f, "the scale applies only while PaintOver is raised");
        });
    }

    [TestMethod]
    public void RaisePaintOver_ScalePensOff_PoolPensKeepTheirWidth()
    {
        RunWithWinFormsContext(() =>
        {
            using var panel = new BitmapDisplayPanel();
            using var canvas = new Bitmap(8, 8);
            using Graphics graphics = Graphics.FromImage(canvas);
            var spec = new PenSpec { Color = Color.Green, Width = 2f };

            float? widthInHandler = null;
            panel.PaintOver += (_, _) => widthInHandler = DrawingToolsPool.GetPen(spec).Width;

            panel.RaisePaintOver(graphics);

            widthInHandler.Should().Be(2f);
        });
    }

    [TestMethod]
    public void GetPen_WithPenWidthScale_ReturnsOneCachedScaledPenPerSpecAndScale()
    {
        RunWithWinFormsContext(() =>
        {
            using var control = new Control();
            var spec = new PenSpec { Color = Color.Blue, Width = 3f };

            Pen unscaled = DrawingToolsPool.GetPen(spec);
            DrawingToolsPool.PenWidthScale = 2f;
            try
            {
                Pen first = DrawingToolsPool.GetPen(spec);
                Pen second = DrawingToolsPool.GetPen(spec);

                first.Width.Should().Be(6f);
                second.Should().BeSameAs(first);
                first.Should().NotBeSameAs(unscaled);
            }
            finally
            {
                DrawingToolsPool.PenWidthScale = 1f;
            }

            unscaled.Width.Should().Be(3f);
        });
    }

    [TestMethod]
    public void SmoothedImageCache_BeforeRender_Misses()
    {
        using var cache = new SmoothedImageCache();
        using var target = new Bitmap(100, 100);
        using Graphics graphics = Graphics.FromImage(target);

        cache.TryDraw(graphics, new RectangleF(0, 0, 50, 50), new Rectangle(0, 0, 100, 100), 1).Should().BeFalse();
    }

    [TestMethod]
    public void SmoothedImageCache_AfterRender_HitsOnlyWhileEveryKeyIsUnchanged()
    {
        var paintRect = new RectangleF(10, 10, 50, 40);
        var client = new Rectangle(0, 0, 100, 100);
        const int version = 1;

        using var cache = new SmoothedImageCache();
        using var image = new Bitmap(200, 160, PixelFormat.Format24bppRgb);
        using var target = new Bitmap(100, 100);
        using Graphics graphics = Graphics.FromImage(target);

        cache.RenderAndDraw(graphics, image, paintRect, client, version);

        cache.TryDraw(graphics, paintRect, client, version).Should().BeTrue();
        cache.TryDraw(graphics, new RectangleF(11, 10, 50, 40), client, version).Should().BeFalse("the image moved");
        cache.TryDraw(graphics, paintRect, new Rectangle(0, 0, 120, 100), version).Should().BeFalse("the panel resized");
        cache.TryDraw(graphics, paintRect, client, version + 1).Should().BeFalse("the image or palette changed");

        cache.Clear();

        cache.TryDraw(graphics, paintRect, client, version).Should().BeFalse("the render was released");
    }

    [TestMethod]
    public void SmoothedImageCache_RenderAndDraw_FillsTheVisiblePartOfThePaintRect()
    {
        using var cache = new SmoothedImageCache();
        using var image = new Bitmap(200, 200, PixelFormat.Format24bppRgb);
        using (Graphics imageGraphics = Graphics.FromImage(image))
        {
            imageGraphics.Clear(Color.Red);
        }

        using var target = new Bitmap(100, 100, PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(target))
        {
            graphics.Clear(Color.Black);
            cache.RenderAndDraw(graphics, image, new RectangleF(20, 20, 100, 100), new Rectangle(0, 0, 100, 100), 1);
        }

        target.GetPixel(60, 60).ToArgb().Should().Be(Color.Red.ToArgb());
        target.GetPixel(99, 99).ToArgb().Should().Be(Color.Red.ToArgb(), "the paint rect is clipped to the client area");
        target.GetPixel(5, 5).ToArgb().Should().Be(Color.Black.ToArgb(), "nothing is drawn outside the paint rect");
    }

    /// <summary>
    /// Runs <paramref name="test"/> on an STA thread with no context of its own, so WinForms installs
    /// its <see cref="WindowsFormsSynchronizationContext"/> when the first control is created.
    /// </summary>
    private static void RunWithWinFormsContext(Action test)
    {
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try { test(); }
            catch (Exception ex) { failure = ex; }
        })
        { IsBackground = true };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join(TimeSpan.FromSeconds(30)).Should().BeTrue("the UI thread test should complete");

        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }
}
