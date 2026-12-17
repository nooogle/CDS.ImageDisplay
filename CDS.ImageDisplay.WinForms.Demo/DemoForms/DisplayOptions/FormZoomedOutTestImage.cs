using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.DisplayOptions;

/// <summary>
/// An 8000×6000 8-bit zone plate with a fine grid, the worst case for nearest-neighbour downscaling. Shows the
/// zoom and the last foreground paint time, so the effect and cost of <see cref="ZoomedOutRendering"/> are visible live.
/// </summary>
internal sealed class FormZoomedOutTestImage : Form
{
    private const int ImageWidth = 8000;
    private const int ImageHeight = 6000;

    private readonly BitmapDisplayPanel _panel = new() { Dock = DockStyle.Fill, DisplayMode = BitmapDisplayMode.Free };
    private readonly Label _status = new() { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(4) };
    private readonly Timer _statusTimer = new() { Interval = 250 };
    private Bitmap? _image;

    public FormZoomedOutTestImage()
    {
        Text = "Zoom-out test image (8000×6000, 8bpp)";
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        ClientSize = new Size(1200, 800);

        Controls.Add(_panel);
        Controls.Add(_status);

        _statusTimer.Tick += (_, _) => _status.Text =
            $"Zoom {_panel.Zoom:0.###}   last foreground paint {_panel.TimingMetrics.ForegroundPaint.TotalMilliseconds:0.0} ms   " +
            "(wheel to zoom, drag to pan; compare ZoomedOutRendering in Display options)";
        _statusTimer.Start();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _image = CreateZonePlate();
        _panel.SetImage(_image);
        _panel.Zoom = 0.25f;
        _panel.CentreImage();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _statusTimer.Dispose();
            _image?.Dispose();
        }

        base.Dispose(disposing);
    }

    private static Bitmap CreateZonePlate()
    {
        var bitmap = new Bitmap(ImageWidth, ImageHeight, PixelFormat.Format8bppIndexed);

        ColorPalette palette = bitmap.Palette;
        for (int i = 0; i < 256; i++)
        {
            palette.Entries[i] = Color.FromArgb(i, i, i);
        }
        bitmap.Palette = palette;

        BitmapData data = bitmap.LockBits(new Rectangle(0, 0, ImageWidth, ImageHeight), ImageLockMode.WriteOnly, bitmap.PixelFormat);
        try
        {
            var row = new byte[data.Stride];
            const double centreX = ImageWidth / 2.0;
            const double centreY = ImageHeight / 2.0;
            double frequency = Math.PI / (2.0 * ImageWidth);

            for (int y = 0; y < ImageHeight; y++)
            {
                double dy = y - centreY;
                bool gridRow = y % 16 == 0;
                for (int x = 0; x < ImageWidth; x++)
                {
                    double dx = x - centreX;
                    row[x] = gridRow || x % 16 == 0
                        ? (byte)255
                        : (byte)(127.5 + (127.5 * Math.Cos(frequency * ((dx * dx) + (dy * dy)))));
                }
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
