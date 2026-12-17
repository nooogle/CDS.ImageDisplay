using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace BenchmarkTests.DrawBenchmarks.ImagePaintBenchmarks;

/// <summary>
/// Cost of one image paint through <see cref="ImagePainter"/>, the path <see cref="BitmapDisplayPanel"/> uses,
/// for an 8000×6000 source drawn zoomed out and centred into a 1920×1080 32bppPArgb target (the format of
/// the WinForms double buffer). At both zooms the scaled image overflows the target, so the work is
/// clipped exactly as it is in a full-screen panel.
/// </summary>
public class ImagePaintBenchmark : IDisposable
{
    private const int SourceWidth = 8000;
    private const int SourceHeight = 6000;
    private const int TargetWidth = 1920;
    private const int TargetHeight = 1080;

    private Bitmap? _source;
    private Bitmap? _target;
    private Graphics? _graphics;
    private RectangleF _paintRect;

    [Params(0.25f, 0.5f)]
    public float Zoom { get; set; }

    [Params(InterpolationMode.NearestNeighbor, InterpolationMode.Bilinear, InterpolationMode.HighQualityBilinear)]
    public InterpolationMode Interpolation { get; set; }

    [Params(PixelFormat.Format8bppIndexed, PixelFormat.Format24bppRgb)]
    public PixelFormat SourceFormat { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _source = CreateSource(SourceFormat);
        _target = new Bitmap(TargetWidth, TargetHeight, PixelFormat.Format32bppPArgb);
        _graphics = Graphics.FromImage(_target);

        float width = SourceWidth * Zoom;
        float height = SourceHeight * Zoom;
        _paintRect = new RectangleF((TargetWidth - width) / 2f, (TargetHeight - height) / 2f, width, height);
    }

    [GlobalCleanup]
    public void Dispose()
    {
        _graphics?.Dispose();
        _target?.Dispose();
        _source?.Dispose();
        GC.SuppressFinalize(this);
    }

    [Benchmark]
    public void Paint() => ImagePainter.Draw(_graphics!, _source!, _paintRect, Interpolation);

    private static Bitmap CreateSource(PixelFormat format)
    {
        var bitmap = new Bitmap(SourceWidth, SourceHeight, format);

        if (format == PixelFormat.Format8bppIndexed)
        {
            ColorPalette palette = bitmap.Palette;
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i);
            }
            bitmap.Palette = palette;
        }

        BitmapData data = bitmap.LockBits(new Rectangle(0, 0, SourceWidth, SourceHeight), ImageLockMode.WriteOnly, format);
        try
        {
            var row = new byte[data.Stride];
            var random = new Random(1);
            for (int y = 0; y < SourceHeight; y++)
            {
                random.NextBytes(row);
                Marshal.Copy(row, 0, data.Scan0 + (y * data.Stride), data.Stride);
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }

        return bitmap;
    }
}
