using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace CDS.ImageDisplay.WinForms.BitmapDisplay;

/// <summary>
/// Provides access to an image's properties and pixel data
/// </summary>
public interface IImageSource
{
    /// <summary>
    /// True if an image is available
    /// </summary>
    bool IsImageAvailable { get; }


    /// <summary>
    /// Bytes from the start of one row to the start of the next. It need not be a multiple of 4,
    /// and may be negative for a bottom-up image; its magnitude must cover one row of pixels.
    /// Only each row's pixels are read, so <see cref="Scan0"/> may point into a larger buffer,
    /// such as a region of interest within a bigger image.
    /// </summary>
    int Stride { get; }


    /// <summary>
    /// Width
    /// </summary>
    int Width { get; }


    /// <summary>
    /// Height
    /// </summary>
    int Height { get; }


    /// <summary>
    /// Size
    /// </summary>
    Size Size { get; }


    /// <summary>
    /// Point to first pixel
    /// </summary>
    IntPtr Scan0 { get; }


    /// <summary>
    /// Image format
    /// </summary>
    PixelFormat PixelFormat { get; }
}
