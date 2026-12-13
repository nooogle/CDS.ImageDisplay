using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.Overlays;
using UnitTests.BitmapDisplay;

namespace UnitTests.Overlays;

/// <summary>
/// Tests for <see cref="OverlayManager"/>: repaint posting from workers, <see cref="OverlayManager.BeginUpdate"/>,
/// and attaching to and detaching from a panel.
/// </summary>
/// <remarks>
/// The posting tests run with a <see cref="QueuedSynchronizationContext"/> standing in for the WinForms
/// one, so the test counts the posted repaints and chooses when they run. The drawing tests need the real
/// WinForms context, because <see cref="DrawingToolsPool"/> refuses any other.
/// </remarks>
[TestClass]
[TestCategory("Threading")]
public sealed class OverlayManagerTests
{
    private const int ImageSide = 100;

    [TestMethod]
    public void AddShapes_FromWorker_PostOneRepaint()
    {
        var context = new QueuedSynchronizationContext();

        UIThreadHarness.Run(context, () =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            Func<int> invalidations = CountInvalidations(panel);

            UIThreadHarness.RunOnWorker(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    overlays.AddCircle(new PointF(i, i), 5f);
                }

                overlays.TextPanel.AddText("done");
            });

            context.PendingCount.Should().Be(1, "requests made before the posted repaint runs are absorbed by it");

            context.RunAll();

            invalidations().Should().Be(1);
        });
    }

    [TestMethod]
    public void AddShape_AfterPostedRepaintRan_PostsAgain()
    {
        var context = new QueuedSynchronizationContext();

        UIThreadHarness.Run(context, () =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };

            UIThreadHarness.RunOnWorker(() => overlays.AddCircle(PointF.Empty, 5f));
            context.RunAll();
            UIThreadHarness.RunOnWorker(() => overlays.AddCircle(PointF.Empty, 5f));

            context.PendingCount.Should().Be(1);
        });
    }

    [TestMethod]
    public void AddShape_OnUIThread_InvalidatesWithoutPosting()
    {
        var context = new QueuedSynchronizationContext();

        UIThreadHarness.Run(context, () =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            Func<int> invalidations = CountInvalidations(panel);

            overlays.AddCircle(PointF.Empty, 5f);

            context.PendingCount.Should().Be(0);
            invalidations().Should().Be(1);
        });
    }

    [TestMethod]
    public void AddShape_FromWorkerWhenPostRefused_DoesNotThrowAndLaterPostsSucceed()
    {
        var context = new QueuedSynchronizationContext();

        UIThreadHarness.Run(context, () =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };

            context.RefusePosts = true;
            UIThreadHarness.RunOnWorker(() => overlays.AddCircle(PointF.Empty, 5f));

            context.RefusePosts = false;
            UIThreadHarness.RunOnWorker(() => overlays.AddCircle(PointF.Empty, 5f));

            context.PendingCount.Should().Be(1, "a refused post must not leave the repaint marked as pending");
        });
    }

    [TestMethod]
    public void BeginUpdate_PaintSeesPreviousFrameUntilOutermostScopeCloses()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            Func<int> invalidations = CountInvalidations(panel);

            overlays.AddRectangle(FullImage, fillColor: Color.Red);
            int before = invalidations();

            IDisposable outer = overlays.BeginUpdate();
            IDisposable inner = overlays.BeginUpdate();
            overlays.ClearShapes();
            overlays.AddRectangle(FullImage, fillColor: Color.Blue);

            RenderCentre(panel, overlays).Should().Be(Color.Red.ToArgb());

            inner.Dispose();
            RenderCentre(panel, overlays).Should().Be(Color.Red.ToArgb(), "the outer scope is still open");
            invalidations().Should().Be(before, "nothing repaints while an update is open");

            outer.Dispose();
            RenderCentre(panel, overlays).Should().Be(Color.Blue.ToArgb());
            invalidations().Should().Be(before + 1);
        });
    }

    [TestMethod]
    public void BeginUpdate_ScopeDisposedTwice_EndsOnlyOnce()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            overlays.AddRectangle(FullImage, fillColor: Color.Red);

            IDisposable outer = overlays.BeginUpdate();
            IDisposable inner = overlays.BeginUpdate();
            overlays.ClearShapes();

            inner.Dispose();
            inner.Dispose();

            RenderCentre(panel, overlays).Should().Be(Color.Red.ToArgb(), "a second dispose must not close the outer scope");

            outer.Dispose();
        });
    }

    [TestMethod]
    public void Enabled_False_DrawsNothingAndKeepsShapes()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            overlays.AddRectangle(FullImage, fillColor: Color.Red);

            overlays.Enabled = false;
            RenderCentre(panel, overlays).Should().Be(Color.Black.ToArgb());

            overlays.Enabled = true;
            RenderCentre(panel, overlays).Should().Be(Color.Red.ToArgb());
        });
    }

    [TestMethod]
    public void Clear_RemovesShapesAndTextPanelLines()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            overlays.AddRectangle(FullImage, fillColor: Color.Red);
            overlays.TextPanel.AddText("line");

            overlays.Clear();

            RenderCentre(panel, overlays).Should().Be(Color.Black.ToArgb());
        });
    }

    [TestMethod]
    public void ShapesAddedBeforeAttaching_AreDrawnOnceAttached()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager();
            overlays.AddRectangle(FullImage, fillColor: Color.Red);

            overlays.BitmapDisplayPanel = panel;

            RenderPanelCentre(panel).Should().Be(Color.Red.ToArgb());
        });
    }

    [TestMethod]
    public void BitmapDisplayPanel_SetToNull_StopsDrawingAndInvalidating()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
            overlays.AddRectangle(FullImage, fillColor: Color.Red);

            overlays.BitmapDisplayPanel = null;
            Func<int> invalidations = CountInvalidations(panel);
            overlays.AddCircle(PointF.Empty, 5f);

            invalidations().Should().Be(0);
            RenderPanelCentre(panel).Should().NotBe(Color.Red.ToArgb());
        });
    }

    [TestMethod]
    public void Dispose_DetachesFromPanel()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            var container = new Container();
            var overlays = new OverlayManager(container) { BitmapDisplayPanel = panel };
            overlays.AddRectangle(FullImage, fillColor: Color.Red);

            container.Dispose();

            overlays.BitmapDisplayPanel.Should().BeNull();
            RenderPanelCentre(panel).Should().NotBe(Color.Red.ToArgb());
        });
    }

    [TestMethod]
    public void TwoManagers_OnOnePanel_AreIndependentLayers()
    {
        RunWithWinFormsContext(() =>
        {
            using BitmapDisplayPanel panel = CreatePanel();
            using var lower = new OverlayManager { BitmapDisplayPanel = panel };
            using var upper = new OverlayManager { BitmapDisplayPanel = panel };
            lower.AddRectangle(FullImage, fillColor: Color.Red);
            upper.AddRectangle(FullImage, fillColor: Color.Blue);

            RenderPanelCentre(panel).Should().Be(Color.Blue.ToArgb(), "the later-attached layer paints on top");

            upper.Clear();

            RenderPanelCentre(panel).Should().Be(Color.Red.ToArgb());
        });
    }

    private static RectangleF FullImage => new(0, 0, ImageSide, ImageSide);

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

    /// <summary>
    /// A shown-size panel displaying a black image at 1:1, so image and display coordinates coincide.
    /// </summary>
    private static BitmapDisplayPanel CreatePanel()
    {
        var panel = new BitmapDisplayPanel
        {
            Size = new Size(ImageSide, ImageSide),
            DisplayMode = BitmapDisplayMode.FitToWindowCentred,
        };
        _ = panel.Handle;

        using var image = new Bitmap(ImageSide, ImageSide, PixelFormat.Format24bppRgb);
        panel.SetImage(image);

        return panel;
    }

    private static Func<int> CountInvalidations(BitmapDisplayPanel panel)
    {
        int count = 0;
        panel.Invalidated += (_, _) => count++;
        return () => count;
    }

    /// <summary>Draws only <paramref name="overlays"/> onto a black canvas and returns the centre pixel.</summary>
    private static int RenderCentre(BitmapDisplayPanel panel, OverlayManager overlays)
    {
        using var canvas = new Bitmap(ImageSide, ImageSide, PixelFormat.Format32bppArgb);

        using (Graphics graphics = Graphics.FromImage(canvas))
        {
            graphics.Clear(Color.Black);
            overlays.Draw(panel, graphics);
        }

        return canvas.GetPixel(ImageSide / 2, ImageSide / 2).ToArgb();
    }

    /// <summary>Paints the whole panel, including every attached manager, and returns the centre pixel.</summary>
    private static int RenderPanelCentre(BitmapDisplayPanel panel)
    {
        using var canvas = new Bitmap(ImageSide, ImageSide, PixelFormat.Format32bppArgb);
        panel.DrawToBitmap(canvas, new Rectangle(0, 0, ImageSide, ImageSide));
        return canvas.GetPixel(ImageSide / 2, ImageSide / 2).ToArgb();
    }
}
