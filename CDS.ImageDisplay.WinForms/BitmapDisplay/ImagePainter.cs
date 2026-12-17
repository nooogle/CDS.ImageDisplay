using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace CDS.ImageDisplay.WinForms.BitmapDisplay;

/// <summary>
/// Draws the displayed image. Shared by <see cref="BitmapDisplayPanel"/> and the image-paint benchmark
/// so the benchmark measures the shipped code path.
/// </summary>
internal static class ImagePainter
{
    // Filtering modes sample outside the source rectangle; without a mirrored wrap mode the edge pixels
    // blend with transparent black and the image gets a faint dark border.
    private static readonly ImageAttributes s_mirrorEdges = CreateMirrorEdges();

    internal static void Draw(Graphics graphics, Image image, RectangleF paintRect, InterpolationMode interpolationMode)
    {
        GraphicsState graphicsState = graphics.Save();

        graphics.InterpolationMode = interpolationMode;
        graphics.SmoothingMode = SmoothingMode.None;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;

        if (interpolationMode == InterpolationMode.NearestNeighbor)
        {
            graphics.DrawImage(image, paintRect);
        }
        else
        {
            PointF[] destinationPoints =
            [
                paintRect.Location,
                new PointF(paintRect.Right, paintRect.Top),
                new PointF(paintRect.Left, paintRect.Bottom),
            ];

            graphics.DrawImage(
                image,
                destinationPoints,
                new RectangleF(0, 0, image.Width, image.Height),
                GraphicsUnit.Pixel,
                s_mirrorEdges);
        }

        graphics.Restore(graphicsState);
    }

    private static ImageAttributes CreateMirrorEdges()
    {
        var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        return attributes;
    }
}
