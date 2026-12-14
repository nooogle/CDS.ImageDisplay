using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace CDS.ImageDisplay.WinForms.BitmapDisplay;

/// <summary>
/// Manages a .Net Bitmap. New images will be copied into the image when
/// the specification is the same; otherwise a new image is created and
/// a clone taken of the new image.
/// </summary>
internal sealed class ImageWrapper : IDisposable
{
    private GreyscalePalette _greyscalePalette = GreyscalePalette.ForMode(GreyscalePaletteMode.Standard);


    /// <summary>
    /// The image
    /// </summary>
    public Bitmap? Image { get; private set; }


    /// <summary>
    /// The size of the image, or Size.Empty if there isn't an image
    /// </summary>
    public Size ImageSize => (Image == null) ? Size.Empty : Image.Size;


    /// <summary>
    /// Palette applied to 8bpp indexed images. Changing this re-applies
    /// the palette to the current bitmap immediately.
    /// </summary>
    public GreyscalePalette GreyscalePalette
    {
        get => _greyscalePalette;

        set
        {
            if (!ReferenceEquals(_greyscalePalette, value))
            {
                _greyscalePalette = value ?? throw new ArgumentNullException(nameof(value));
                ApplyGreyscalePaletteIf8bpp();
            }
        }
    }


    /// <summary>
    /// Clean up managed resources
    /// </summary>
    public void Dispose()
    {
        Image?.Dispose();
        Image = null;
    }


    /// <summary>
    /// Sets a new image, reusing the existing <see cref="Image"/> if it
    /// exists and is the same specification as the new image, otherwise
    /// creating a clone of the new image.
    /// </summary>
    public void SetNewImage(IImageSource? imageSource)
    {
        if ((imageSource == null) || !HasPixels(imageSource))
        {
            DropImage();
            return;
        }

        if (Image == null)
        {
            CreateImageFromOther(imageSource);
        }
        else
        {
            bool sameSpecification =
                (Image.PixelFormat == imageSource.PixelFormat) &&
                (Image.Size == imageSource.Size);

            if (sameSpecification)
            {
                // No palette work: copying pixels leaves the colour table alone, and a palette
                // change is applied to both buffers when it is made.
                CopyImageBitsIntoExisting(imageSource);
            }
            else
            {
                DropImage();
                CreateImageFromOther(imageSource);
            }
        }
    }


    /// <summary>
    /// Creates the display image from a full clone of another image
    /// and reconfigures the display
    /// </summary>
    private void CreateImageFromOther(IImageSource imageSource)
    {
        Image = new Bitmap(imageSource.Width, imageSource.Height, imageSource.PixelFormat);

        if (imageSource.PixelFormat == PixelFormat.Format8bppIndexed)
        {
            ApplyGreyscalePaletteIf8bpp();
        }

        CopyImageBitsIntoExisting(imageSource);
    }


    /// <summary>
    /// Copy pixels from one image directly into another; the images
    /// must have the same specification (checked by the caller!)
    /// </summary>
    /// <remarks>
    /// Nothing past the last pixel of the last row is read, so the source may be a view into
    /// a larger buffer that ends where the view does. When the strides match, the gaps between
    /// rows are copied along with the pixels; they lie inside the source buffer either way.
    /// </remarks>
    private void CopyImageBitsIntoExisting(IImageSource imageSource)
    {
        if (Image == null)
        { return; }

        var roi = new Rectangle(0, 0, Image.Width, Image.Height);
        BitmapData destBits = Image.LockBits(roi, ImageLockMode.WriteOnly, Image.PixelFormat);

        try
        {
            int rowBytes = GetRowBytes(imageSource);
            int height = destBits.Height;
            int sourceStride = imageSource.Stride;
            int destStride = destBits.Stride;
            long destBytesAvailable = (long)destStride * height;

            unsafe
            {
                byte* source = (byte*)imageSource.Scan0;
                byte* dest = (byte*)destBits.Scan0;

                if (sourceStride == destStride)
                {
                    long bytesToCopy = ((long)destStride * (height - 1)) + rowBytes;
                    Buffer.MemoryCopy(source, dest, destBytesAvailable, bytesToCopy);
                }
                else
                {
                    for (int row = 0; row < height; row++)
                    {
                        Buffer.MemoryCopy(
                            source + ((long)row * sourceStride),
                            dest + ((long)row * destStride),
                            destStride,
                            rowBytes);
                    }
                }
            }
        }
        finally
        {
            Image.UnlockBits(destBits);
        }
    }


    /// <summary>
    /// True if the source has at least one pixel; anything else is displayed as no image.
    /// </summary>
    internal static bool HasPixels(IImageSource imageSource) =>
        (imageSource.Width > 0) && (imageSource.Height > 0);


    /// <summary>
    /// Throws if the source's stride is too short to hold a row of its pixels.
    /// </summary>
    internal static void ValidateStride(IImageSource imageSource)
    {
        int rowBytes = GetRowBytes(imageSource);

        if (Math.Abs((long)imageSource.Stride) < rowBytes)
        {
            throw new ArgumentException(
                $"The image source's stride ({imageSource.Stride}) is shorter than one row of pixels ({rowBytes} bytes).",
                nameof(imageSource));
        }
    }


    private static int GetRowBytes(IImageSource imageSource) =>
        (int)((((long)imageSource.Width * System.Drawing.Image.GetPixelFormatSize(imageSource.PixelFormat)) + 7) / 8);


    /// <summary>
    /// Disposes the image. Callers must ensure it isn't being painted (the display
    /// image is only touched on the UI thread; the pending image under a lock).
    /// </summary>
    private void DropImage()
    {
        Image?.Dispose();
        Image = null;
    }


    /// <summary>
    /// Applies the current <see cref="GreyscalePalette"/> to <see cref="Image"/>
    /// if it is an 8bpp indexed bitmap. No-op otherwise.
    /// </summary>
    private void ApplyGreyscalePaletteIf8bpp()
    {
        if (Image == null || Image.PixelFormat != PixelFormat.Format8bppIndexed)
        {
            return;
        }

        // Bitmap.Palette returns a copy, so it has to be assigned back to take effect.
        ColorPalette palette = Image.Palette;
        _greyscalePalette.CopyTo(palette);
        Image.Palette = palette;
    }
}
