using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.ImageBrowsing;

namespace UnitTests.ImageBrowsing;

/// <summary>
/// Tests for the conversion of <see cref="ImageListPanel.ThumbnailHeight"/> from logical to
/// physical pixels.
/// </summary>
[TestClass]
public sealed class ImageListPanelDpiTests
{
    /// <summary>
    /// Verifies the logical size is scaled by the DPI relative to 96 and rounded to the nearest pixel.
    /// </summary>
    [TestMethod]
    [TestCategory("ImageListPanel")]
    [DataRow(48, 96, 48)]
    [DataRow(48, 120, 60)]
    [DataRow(48, 144, 72)]
    [DataRow(48, 192, 96)]
    [DataRow(16, 168, 28)]
    [DataRow(50, 144, 75)]
    public void ScaleThumbnailSize_GivenDpi_ScalesRelativeTo96(int logicalSize, int dpi, int expected)
    {
        ImageListPanel.ScaleThumbnailSize(logicalSize, dpi).Should().Be(expected);
    }

    /// <summary>
    /// Verifies the scaled size never exceeds 256, the largest edge an <see cref="System.Windows.Forms.ImageList"/>
    /// accepts.
    /// </summary>
    [TestMethod]
    [TestCategory("ImageListPanel")]
    [DataRow(128, 288)]
    [DataRow(256, 192)]
    [DataRow(1000, 96)]
    [DataRow(20_000_000, 192)]
    public void ScaleThumbnailSize_ResultAbove256_CappedAt256(int logicalSize, int dpi)
    {
        ImageListPanel.ScaleThumbnailSize(logicalSize, dpi).Should().Be(256);
    }
}
