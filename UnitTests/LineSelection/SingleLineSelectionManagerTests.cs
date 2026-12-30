using System.Drawing;
using System.Drawing.Imaging;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.LineSelection;
using UnitTests.BitmapDisplay;

namespace UnitTests.LineSelection;

[TestClass]
public sealed class SingleLineSelectionManagerTests
{
    [TestMethod]
    public void CommittedLine_SmallerImage_ClampsSilentlyAndStillReportsEdits()
    {
        UIThreadHarness.Run(new QueuedSynchronizationContext(), () =>
        {
            using var panel = new BitmapDisplayPanel();
            using var original = new Bitmap(100, 80, PixelFormat.Format24bppRgb);
            using var smaller = new Bitmap(50, 40, PixelFormat.Format24bppRgb);
            panel.SetImage(original);
            using var manager = new SingleLineSelectionManager { BitmapDisplayPanel = panel };
            manager.CommittedLine = (new Point(5, 6), new Point(90, 70));
            var changes = new List<(Point Start, Point End)>();
            manager.CommittedLineChanged += (_, e) => changes.Add(e.Line);

            panel.SetImage(smaller);

            manager.CommittedLine.Should().Be((new Point(5, 6), new Point(49, 39)));
            changes.Should().BeEmpty();

            var edit = (new Point(3, 4), new Point(20, 30));
            manager.CommittedLine = edit;
            changes.Should().ContainSingle().Which.Should().Be(edit);

            panel.ClearImage();
            manager.HasCommittedLine.Should().BeFalse();
            changes.Should().ContainSingle();
        });
    }
}
