using System;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// Reports the value of a pixel of the image an <see cref="ImagePanel"/> is displaying, for its
/// status bar. Supply one with
/// <see cref="ImagePanel.SetImage(BitmapDisplay.IImageSource?, string, IPixelValueFormatter?)"/>
/// to show values in the image's own terms — e.g. 16-bit or floating-point values the display has
/// converted to 8 bits for painting.
/// </summary>
/// <remarks>
/// <para>
/// An implementation must hold its own copy of the pixels: the caller is free to overwrite its
/// image as soon as <c>SetImage</c> returns.
/// </para>
/// <para>
/// The panel owns the instance from the moment it is passed in, and disposes it when the image is
/// replaced or cleared, when the status bar is hidden, and when the panel is disposed.
/// </para>
/// </remarks>
public interface IPixelValueFormatter : IDisposable
{
    /// <summary>
    /// Formats the value of one pixel, e.g. <c>value=128</c> or <c>B=12 G=200 R=33</c>. Called on
    /// the UI thread as the pointer moves.
    /// </summary>
    /// <param name="x">The pixel's column. Not guaranteed to be inside this image: for a moment
    /// after <c>SetImage</c> the display can still be showing the previous, larger image.</param>
    /// <param name="y">The pixel's row, with the same caveat as <paramref name="x"/>.</param>
    /// <returns>The formatted value, or an empty string when the point is outside the image.</returns>
    string Format(int x, int y);
}
