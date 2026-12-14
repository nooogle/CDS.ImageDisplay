using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace UnitTests.BitmapDisplay;

/// <summary>
/// Tests that <see cref="ImageWrapper"/> copies sources whose stride differs from the bitmap's.
/// </summary>
[TestClass]
[TestCategory("ImageWrapper")]
public sealed class ImageWrapperCopyTests
{
    [TestMethod]
    public void SetNewImage_UnpaddedGreyscaleStride_CopiesEveryRow()
    {
        const int width = 5;
        const int height = 3;
        byte[] buffer = CreatePattern(width * height);

        using var source = new BufferImageSource(buffer, offset: 0, width, height, stride: width, PixelFormat.Format8bppIndexed);
        using var wrapper = new ImageWrapper();

        wrapper.SetNewImage(source);

        ReadPixels(wrapper.Image!, rowBytes: width).Should().Equal(buffer);
    }


    [TestMethod]
    public void SetNewImage_UnpaddedColourStride_CopiesEveryRow()
    {
        const int width = 5;
        const int height = 4;
        const int rowBytes = width * 3;
        byte[] buffer = CreatePattern(rowBytes * height);

        using var source = new BufferImageSource(buffer, offset: 0, width, height, stride: rowBytes, PixelFormat.Format24bppRgb);
        using var wrapper = new ImageWrapper();

        wrapper.SetNewImage(source);

        ReadPixels(wrapper.Image!, rowBytes).Should().Equal(buffer);
    }


    [TestMethod]
    public void SetNewImage_ViewIntoWiderBuffer_CopiesOnlyTheView()
    {
        const int parentWidth = 10;
        const int parentHeight = 6;
        const int x = 3;
        const int y = 2;
        const int width = 4;
        const int height = 3;
        byte[] parent = CreatePattern(parentWidth * parentHeight);

        using var source = new BufferImageSource(parent, offset: (y * parentWidth) + x, width, height, stride: parentWidth, PixelFormat.Format8bppIndexed);
        using var wrapper = new ImageWrapper();

        wrapper.SetNewImage(source);

        byte[] expected = [.. Enumerable.Range(0, height).SelectMany(row => parent.Skip(((y + row) * parentWidth) + x).Take(width))];
        ReadPixels(wrapper.Image!, width).Should().Equal(expected);
    }


    [TestMethod]
    public void SetNewImage_ViewWhoseStrideMatchesTheBitmaps_CopiesOnlyTheView()
    {
        // A 5-pixel 8bpp row pads to 8 bytes in the bitmap, so a parent stride of 8 takes the
        // single-block path, which must still stop at the view's last pixel.
        const int parentStride = 8;
        const int x = 3;
        const int width = 5;
        const int height = 3;
        byte[] parent = CreatePattern((parentStride * (height - 1)) + x + width);

        using var source = new BufferImageSource(parent, offset: x, width, height, stride: parentStride, PixelFormat.Format8bppIndexed);
        using var wrapper = new ImageWrapper();

        wrapper.SetNewImage(source);

        byte[] expected = [.. Enumerable.Range(0, height).SelectMany(row => parent.Skip((row * parentStride) + x).Take(width))];
        ReadPixels(wrapper.Image!, width).Should().Equal(expected);
    }


    [TestMethod]
    public void SetNewImage_NegativeStride_CopiesRowsBottomUp()
    {
        const int width = 4;
        const int height = 3;
        byte[] buffer = CreatePattern(width * height);

        using var source = new BufferImageSource(buffer, offset: width * (height - 1), width, height, stride: -width, PixelFormat.Format8bppIndexed);
        using var wrapper = new ImageWrapper();

        wrapper.SetNewImage(source);

        byte[] expected = [.. Enumerable.Range(0, height).Reverse().SelectMany(row => buffer.Skip(row * width).Take(width))];
        ReadPixels(wrapper.Image!, width).Should().Equal(expected);
    }


    [TestMethod]
    public void SetNewImage_SecondFrameWithDifferentStride_ReusesTheBitmap()
    {
        const int width = 5;
        const int height = 2;
        byte[] first = CreatePattern(8 * height);
        byte[] second = CreatePattern(width * height, seed: 100);

        using var firstSource = new BufferImageSource(first, offset: 0, width, height, stride: 8, PixelFormat.Format8bppIndexed);
        using var secondSource = new BufferImageSource(second, offset: 0, width, height, stride: width, PixelFormat.Format8bppIndexed);
        using var wrapper = new ImageWrapper();

        wrapper.SetNewImage(firstSource);
        Bitmap bitmap = wrapper.Image!;
        wrapper.SetNewImage(secondSource);

        wrapper.Image.Should().BeSameAs(bitmap);
        ReadPixels(wrapper.Image!, width).Should().Equal(second);
    }


    [TestMethod]
    public void SetNewImage_StrideShorterThanARow_Throws()
    {
        byte[] buffer = new byte[64];

        using var source = new BufferImageSource(buffer, offset: 0, width: 5, height: 2, stride: 12, PixelFormat.Format24bppRgb);
        using var wrapper = new ImageWrapper();

        Action act = () => wrapper.SetNewImage(source);

        act.Should().Throw<ArgumentException>();
        wrapper.Image.Should().BeNull();
    }


    private static byte[] CreatePattern(int length, int seed = 1) =>
        [.. Enumerable.Range(0, length).Select(i => (byte)((i * 7) + seed))];


    private static byte[] ReadPixels(Bitmap bitmap, int rowBytes)
    {
        BitmapData data = bitmap.LockBits(new Rectangle(Point.Empty, bitmap.Size), ImageLockMode.ReadOnly, bitmap.PixelFormat);

        try
        {
            var pixels = new byte[rowBytes * bitmap.Height];

            for (int row = 0; row < bitmap.Height; row++)
            {
                Marshal.Copy(data.Scan0 + (row * data.Stride), pixels, row * rowBytes, rowBytes);
            }

            return pixels;
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }


    private sealed class BufferImageSource : IImageSource, IDisposable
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
}
