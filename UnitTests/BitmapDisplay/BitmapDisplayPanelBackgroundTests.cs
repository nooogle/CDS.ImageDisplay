using System.Drawing;
using System.Windows.Forms;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace UnitTests.BitmapDisplay;

/// <summary>
/// Tests for what <see cref="BitmapDisplayPanel"/> shows round its image, and when it has none.
/// </summary>
[TestClass]
[TestCategory("BitmapDisplayPanel")]
public sealed class BitmapDisplayPanelBackgroundTests
{
    private const int PanelWidth = 100;
    private const int PanelHeight = 200;


    [TestMethod]
    public void NoImage_ShowsTheDefaultPattern() => OnUIThread(() =>
    {
        using BitmapDisplayPanel panel = CreatePanel();

        CountPixelsOffThePattern(panel, _ => true).Should().Be(0);
    });


    [TestMethod]
    public void Image_IsSurroundedByTheDefaultPattern() => OnUIThread(() =>
    {
        using BitmapDisplayPanel panel = CreatePanel();
        SetRedImage(panel);

        CountPixelsOffThePattern(panel, y => y is < 49 or > 150).Should().Be(0);
        using Bitmap canvas = Render(panel);
        canvas.GetPixel(PanelWidth / 2, PanelHeight / 2).ToArgb().Should().Be(Color.Red.ToArgb());
    });


    [TestMethod]
    public void ParentBackColorSet_StillShowsTheDefaultPattern() => OnUIThread(() =>
    {
        using var parent = new Panel { BackColor = Color.Lime };
        BitmapDisplayPanel panel = CreatePanel();
        parent.Controls.Add(panel);

        CountPixelsOffThePattern(panel, _ => true).Should().Be(0);
    });


    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void BackColorSet_ReplacesTheDefaultPattern(bool hasImage) => OnUIThread(() =>
    {
        using BitmapDisplayPanel panel = CreatePanel();
        panel.BackColor = Color.Black;
        if (hasImage) { SetRedImage(panel); }

        using Bitmap canvas = Render(panel);

        canvas.GetPixel(4, 4).ToArgb().Should().Be(Color.Black.ToArgb());
    });


    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void BackgroundImageSet_ReplacesTheDefaultPattern(bool hasImage) => OnUIThread(() =>
    {
        using var background = new Bitmap(16, 16);
        using (Graphics graphics = Graphics.FromImage(background)) { graphics.Clear(Color.Blue); }

        using BitmapDisplayPanel panel = CreatePanel();
        panel.BackgroundImage = background;
        if (hasImage) { SetRedImage(panel); }

        using Bitmap canvas = Render(panel);

        canvas.GetPixel(4, 4).ToArgb().Should().Be(Color.Blue.ToArgb());
    });


    [TestMethod]
    [DataRow(BitmapDisplayMode.FitToWindowCentred)]
    [DataRow(BitmapDisplayMode.Free)]
    public void ClearImage_ImageFilledThePanel_ShowsTheDefaultPattern(BitmapDisplayMode mode) => OnUIThread(() =>
    {
        using BitmapDisplayPanel panel = CreatePanel();
        panel.Size = new Size(PanelWidth, PanelWidth);
        SetRedImage(panel);
        panel.DisplayMode = mode;
        panel.PaintRect.Size.Should().Be(new SizeF(PanelWidth, PanelWidth));

        panel.ClearImage();

        panel.PaintRect.IsEmpty.Should().BeTrue();
        CountPixelsOffThePattern(panel, y => y < PanelWidth).Should().Be(0);
    });


    [TestMethod]
    public void BackColor_SetToTheInheritedColourThenReset_RepaintsBothTimes() => OnUIThread(() =>
    {
        using BitmapDisplayPanel panel = CreatePanel();
        _ = panel.Handle;
        int repaints = 0;
        panel.Invalidated += (_, _) => repaints++;

        panel.BackColor = panel.BackColor;
        repaints.Should().BeGreaterThan(0);

        repaints = 0;
        panel.ResetBackColor();
        repaints.Should().BeGreaterThan(0);
        CountPixelsOffThePattern(panel, _ => true).Should().Be(0);
    });


    private static void OnUIThread(Action test) => UIThreadHarness.Run(new QueuedSynchronizationContext(), test);


    private static BitmapDisplayPanel CreatePanel() => new()
    {
        Size = new Size(PanelWidth, PanelHeight),
        DisplayMode = BitmapDisplayMode.FitToWindowCentred,
    };


    private static void SetRedImage(BitmapDisplayPanel panel)
    {
        using var image = new Bitmap(50, 50);
        using (Graphics graphics = Graphics.FromImage(image)) { graphics.Clear(Color.Red); }

        panel.SetImage(image);
    }


    private static Bitmap Render(BitmapDisplayPanel panel)
    {
        var canvas = new Bitmap(PanelWidth, PanelHeight);
        panel.DrawToBitmap(canvas, new Rectangle(Point.Empty, panel.Size));
        return canvas;
    }


    private static int CountPixelsOffThePattern(BitmapDisplayPanel panel, Func<int, bool> isRowChecked)
    {
        int squareSize = BitmapDisplayPanel.ScaleToDpi(SoftCheckerBackground.LogicalSquareSize, panel.DeviceDpi);
        using Bitmap canvas = Render(panel);
        int wrong = 0;

        for (int y = 0; y < PanelHeight; y++)
        {
            if (!isRowChecked(y)) { continue; }

            for (int x = 0; x < PanelWidth; x++)
            {
                Color expected = SoftCheckerBackground.GetSquareColour(x / squareSize, y / squareSize);
                if (canvas.GetPixel(x, y).ToArgb() != expected.ToArgb()) { wrong++; }
            }
        }

        return wrong;
    }
}
