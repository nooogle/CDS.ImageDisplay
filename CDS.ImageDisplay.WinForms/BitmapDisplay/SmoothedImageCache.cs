using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace CDS.ImageDisplay.WinForms.BitmapDisplay;

/// <summary>
/// Holds one high-quality render of the visible part of a zoomed-out image, so repaints that don't move
/// the image (overlay updates, ROI drags) copy it 1:1 instead of filtering the source again.
/// </summary>
internal sealed class SmoothedImageCache : IDisposable
{
    private Bitmap? _bitmap;
    private Rectangle _area;
    private RectangleF _paintRect;
    private Rectangle _clientRectangle;
    private int _imageVersion = -1;

    internal bool TryDraw(Graphics graphics, RectangleF paintRect, Rectangle clientRectangle, int imageVersion)
    {
        if (_bitmap is null
            || paintRect != _paintRect
            || clientRectangle != _clientRectangle
            || imageVersion != _imageVersion)
        {
            return false;
        }

        GraphicsState graphicsState = graphics.Save();
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(_bitmap, _area, 0, 0, _area.Width, _area.Height, GraphicsUnit.Pixel);
        graphics.Restore(graphicsState);
        return true;
    }

    internal void RenderAndDraw(Graphics graphics, Image image, RectangleF paintRect, Rectangle clientRectangle, int imageVersion)
    {
        Rectangle area = Rectangle.Intersect(
            Rectangle.FromLTRB(
                (int)Math.Floor(paintRect.Left),
                (int)Math.Floor(paintRect.Top),
                (int)Math.Ceiling(paintRect.Right),
                (int)Math.Ceiling(paintRect.Bottom)),
            clientRectangle);

        if (area.IsEmpty)
        {
            return;
        }

        if (_bitmap is null || _bitmap.Size != area.Size)
        {
            _bitmap?.Dispose();
            _bitmap = new Bitmap(area.Width, area.Height, PixelFormat.Format32bppPArgb);
        }

        using (Graphics cacheGraphics = Graphics.FromImage(_bitmap))
        {
            cacheGraphics.Clear(Color.Transparent);
            var paintRectInCache = new RectangleF(paintRect.X - area.X, paintRect.Y - area.Y, paintRect.Width, paintRect.Height);
            ImagePainter.Draw(cacheGraphics, image, paintRectInCache, InterpolationMode.HighQualityBilinear);
        }

        _area = area;
        _paintRect = paintRect;
        _clientRectangle = clientRectangle;
        _imageVersion = imageVersion;

        TryDraw(graphics, paintRect, clientRectangle, imageVersion);
    }

    /// <summary>Releases the render; the next <see cref="TryDraw"/> misses.</summary>
    internal void Clear()
    {
        _bitmap?.Dispose();
        _bitmap = null;
    }

    public void Dispose() => Clear();
}
