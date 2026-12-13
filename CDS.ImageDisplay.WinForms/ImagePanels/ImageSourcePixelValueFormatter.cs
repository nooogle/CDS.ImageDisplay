using System;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

/// <summary>
/// The panel's own <see cref="IPixelValueFormatter"/> for the GDI pixel formats a
/// <see cref="BitmapDisplayPanel"/> displays. Keeps a copy of the pixels, because the caller may
/// overwrite its image as soon as <c>SetImage</c> returns.
/// </summary>
internal sealed class ImageSourcePixelValueFormatter : IPixelValueFormatter
{
    private readonly byte[] _pixels;
    private readonly int _stride;
    private readonly int _width;
    private readonly int _height;
    private readonly PixelFormat _pixelFormat;

    private ImageSourcePixelValueFormatter(byte[] pixels, int stride, int width, int height, PixelFormat pixelFormat)
    {
        _pixels = pixels;
        _stride = stride;
        _width = width;
        _height = height;
        _pixelFormat = pixelFormat;
    }

    /// <summary>
    /// Copies the source's pixels, or returns null when there is no image or its format is not
    /// one this decodes.
    /// </summary>
    internal static ImageSourcePixelValueFormatter? TryCreate(IImageSource? source)
    {
        if (source is null || !source.IsImageAvailable || !IsSupported(source.PixelFormat))
        {
            return null;
        }

        int stride = Math.Abs(source.Stride);
        var pixels = new byte[stride * source.Height];

        for (int row = 0; row < source.Height; row++)
        {
            IntPtr rowStart = IntPtr.Add(source.Scan0, row * source.Stride);
            Marshal.Copy(rowStart, pixels, row * stride, stride);
        }

        return new ImageSourcePixelValueFormatter(pixels, stride, source.Width, source.Height, source.PixelFormat);
    }

    public string Format(int x, int y)
    {
        if (x < 0 || y < 0 || x >= _width || y >= _height)
        {
            return string.Empty;
        }

        int row = y * _stride;

        // GDI stores colour pixels as B, G, R(, A) in memory.
        switch (_pixelFormat)
        {
            case PixelFormat.Format8bppIndexed:
                return $"value={_pixels[row + x]}";

            case PixelFormat.Format16bppGrayScale:
                return $"value={BitConverter.ToUInt16(_pixels, row + (x * 2))}";

            case PixelFormat.Format24bppRgb:
            {
                int i = row + (x * 3);
                return $"R={_pixels[i + 2]} G={_pixels[i + 1]} B={_pixels[i]}";
            }

            case PixelFormat.Format32bppRgb:
            {
                int i = row + (x * 4);
                return $"R={_pixels[i + 2]} G={_pixels[i + 1]} B={_pixels[i]}";
            }

            case PixelFormat.Format32bppArgb:
            case PixelFormat.Format32bppPArgb:
            {
                int i = row + (x * 4);
                return $"R={_pixels[i + 2]} G={_pixels[i + 1]} B={_pixels[i]} A={_pixels[i + 3]}";
            }

            default:
                return string.Empty;
        }
    }

    public void Dispose()
    {
    }

    private static bool IsSupported(PixelFormat pixelFormat) => pixelFormat
        is PixelFormat.Format8bppIndexed
        or PixelFormat.Format16bppGrayScale
        or PixelFormat.Format24bppRgb
        or PixelFormat.Format32bppRgb
        or PixelFormat.Format32bppArgb
        or PixelFormat.Format32bppPArgb;
}
