using System.Drawing;
using System.Drawing.Imaging;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace UnitTests.BitmapDisplay;

/// <summary>
/// Tests for the greyscale palette properties of <see cref="BitmapDisplayPanel"/>.
/// </summary>
[TestClass]
[TestCategory("Palette")]
public sealed class BitmapDisplayPanelPaletteTests
{
    private static readonly GreyscalePalette s_allGreen = GreyscalePalette.FromColors(Enumerable.Repeat(Color.Lime, 256));


    [TestMethod]
    public void GreyscalePaletteMode_ColourMap_AppliesItToTheDisplayedImage()
    {
        RunWithIndexedImage(panel =>
        {
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Viridis;

            panel.DisplayImage!.Palette.Entries[255].ToArgb()
                .Should().Be(GreyscalePalette.ForMode(GreyscalePaletteMode.Viridis)[255].ToArgb());
        });
    }


    [TestMethod]
    public void GreyscalePaletteMode_CustomWithPalette_AppliesTheCustomPalette()
    {
        RunWithIndexedImage(panel =>
        {
            panel.CustomGreyscalePalette = s_allGreen;
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Custom;

            panel.DisplayImage!.Palette.Entries[0].ToArgb().Should().Be(Color.Lime.ToArgb());
            panel.EffectiveGreyscalePalette.Should().BeSameAs(s_allGreen);
        });
    }


    [TestMethod]
    public void GreyscalePaletteMode_CustomWithoutPalette_ShowsStandardGreyscale()
    {
        RunWithIndexedImage(panel =>
        {
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Inverted;
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Custom;

            panel.DisplayImage!.Palette.Entries[0].ToArgb().Should().Be(Color.Black.ToArgb());
        });
    }


    [TestMethod]
    public void CustomGreyscalePalette_SetWhileCustomSelected_AppliesImmediately()
    {
        RunWithIndexedImage(panel =>
        {
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Custom;

            panel.CustomGreyscalePalette = s_allGreen;

            panel.DisplayImage!.Palette.Entries[0].ToArgb().Should().Be(Color.Lime.ToArgb());
        });
    }


    [TestMethod]
    public void CustomGreyscalePalette_SetWhileAnotherModeSelected_LeavesThatMode()
    {
        RunWithIndexedImage(panel =>
        {
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Inverted;

            panel.CustomGreyscalePalette = s_allGreen;

            panel.GreyscalePaletteMode.Should().Be(GreyscalePaletteMode.Inverted);
            panel.DisplayImage!.Palette.Entries[0].ToArgb().Should().Be(Color.White.ToArgb());
        });
    }


    [TestMethod]
    public void GreyscalePaletteMode_UndefinedValue_ThrowsAndKeepsTheCurrentMode()
    {
        RunWithIndexedImage(panel =>
        {
            panel.GreyscalePaletteMode = GreyscalePaletteMode.Hot;

            var act = () => panel.GreyscalePaletteMode = (GreyscalePaletteMode)999;

            act.Should().Throw<ArgumentOutOfRangeException>();
            panel.GreyscalePaletteMode.Should().Be(GreyscalePaletteMode.Hot);
        });
    }


    [TestMethod]
    public void SetImage_SameSizeFramesAfterAPaletteChange_KeepTheNewPalette()
    {
        RunWithIndexedImage(panel =>
        {
            panel.GreyscalePaletteMode = GreyscalePaletteMode.HighlightClipped;

            // Same size and format, so the existing bitmap is reused and no palette is reapplied.
            for (int i = 0; i < 3; i++)
            {
                using var bitmap = new Bitmap(8, 8, PixelFormat.Format8bppIndexed);
                panel.SetImage(bitmap);
            }

            panel.DisplayImage!.Palette.Entries[0].ToArgb().Should().Be(Color.Blue.ToArgb());
            panel.DisplayImage.Palette.Entries[255].ToArgb().Should().Be(Color.Red.ToArgb());
        });
    }


    [TestMethod]
    public void GreyscalePaletteMode_SetBeforeImage_AppliesToTheFirstImage()
    {
        UIThreadHarness.Run(new QueuedSynchronizationContext(), () =>
        {
            using var panel = new BitmapDisplayPanel();
            _ = panel.Handle;
            panel.GreyscalePaletteMode = GreyscalePaletteMode.HighlightClipped;

            using var bitmap = new Bitmap(8, 8, PixelFormat.Format8bppIndexed);
            panel.SetImage(bitmap);

            panel.DisplayImage!.Palette.Entries[0].ToArgb().Should().Be(Color.Blue.ToArgb());
        });
    }


    private static void RunWithIndexedImage(Action<BitmapDisplayPanel> test)
    {
        UIThreadHarness.Run(new QueuedSynchronizationContext(), () =>
        {
            using var panel = new BitmapDisplayPanel();
            _ = panel.Handle;
            using var bitmap = new Bitmap(8, 8, PixelFormat.Format8bppIndexed);
            panel.SetImage(bitmap);
            panel.DisplayImage.Should().NotBeNull();

            test(panel);
        });
    }
}
