using System.Drawing;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace UnitTests.BitmapDisplay;

/// <summary>
/// Tests for keeping one <see cref="BitmapDisplayPanel"/> in step with another.
/// </summary>
[TestClass]
[TestCategory("BitmapDisplayPanel")]
public sealed class BitmapDisplayPanelSyncTests
{
    [TestMethod]
    public void SyncPaintRectFromOther_OtherHasAnImage_CopiesItsView() => OnSyncedPanels((master, follower) =>
    {
        RectangleF before = follower.PaintRect;

        master.ZoomIn();

        follower.PaintRect.Should().Be(master.PaintRect).And.NotBe(before);
    });


    [TestMethod]
    public void SyncPaintRectFromOther_OtherIsCleared_KeepsItsOwnView() => OnSyncedPanels((master, follower) =>
    {
        master.ZoomIn();
        RectangleF before = follower.PaintRect;

        master.ClearImage();

        follower.PaintRect.Should().Be(before);
    });


    [TestMethod]
    public void SyncPaintRectFromOther_OtherHasNoImage_StillCopiesItsZoom() => OnSyncedPanels((master, follower) =>
    {
        master.ClearImage();
        master.Zoom = 4;

        follower.SyncPaintRectFromOther(master);

        follower.Zoom.Should().Be(4);
        follower.TargetImageCentre.Should().Be(new PointF(25, 25));
    });


    private static void OnSyncedPanels(Action<BitmapDisplayPanel, BitmapDisplayPanel> test) =>
        UIThreadHarness.Run(new QueuedSynchronizationContext(), () =>
        {
            using var image = new Bitmap(50, 50);
            using BitmapDisplayPanel master = CreatePanel(image);
            using BitmapDisplayPanel follower = CreatePanel(image);
            master.PaintRectChanged += (_, _) => follower.SyncPaintRectFromOther(master);

            test(master, follower);
        });


    private static BitmapDisplayPanel CreatePanel(Bitmap image)
    {
        var panel = new BitmapDisplayPanel { Size = new Size(200, 200), DisplayMode = BitmapDisplayMode.Free };
        panel.SetImage(image);
        return panel;
    }
}
