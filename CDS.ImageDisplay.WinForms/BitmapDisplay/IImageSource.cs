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
    /// Bytes from the start of one row to the start of the next: row N starts at
    /// <see cref="Scan0"/> + N × <see cref="Stride"/>. It need not be a multiple of 4, and is
    /// negative for a bottom-up image. Its magnitude must cover one row of pixels, otherwise
    /// <see cref="BitmapDisplayPanel.SetImage(IImageSource)"/> throws
    /// <see cref="ArgumentException"/>. Nothing past the last pixel of the last row is read, so
    /// <see cref="Scan0"/> may point into a larger buffer, such as a region of interest within
    /// a bigger image.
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
    /// Address of the first pixel of the top displayed row. For a bottom-up image (negative
    /// <see cref="Stride"/>) that is the last row in memory, not the start of the buffer.
    /// </summary>
    IntPtr Scan0 { get; }


    /// <summary>
    /// Image format
    /// </summary>
    PixelFormat PixelFormat { get; }
}
