using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace UnitTests.BitmapDisplay;

/// <summary>
/// An <see cref="IImageSource"/> over a pinned managed buffer, starting at an offset and with any stride.
/// </summary>
internal sealed class BufferImageSource : IImageSource, IDisposable
{
    private readonly GCHandle _handle;
    private readonly int _offset;

    public BufferImageSource(byte[] buffer, int offset, int width, int height, int stride, PixelFormat pixelFormat)
    {
        _handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        _offset = offset;
        Width = width;
        Height = height;
        Stride = stride;
        PixelFormat = pixelFormat;
    }

    public bool IsImageAvailable => true;

    public int Stride { get; }

    public int Width { get; }

    public int Height { get; }

    public Size Size => new(Width, Height);

    public IntPtr Scan0 => _handle.AddrOfPinnedObject() + _offset;

    public PixelFormat PixelFormat { get; }

    public void Dispose() => _handle.Free();
}
