using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.ImagePanels;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo;

/// <summary>
/// ImagePanel basics: displaying a bitmap, the built-in status bar and adding fields to it,
/// image-coordinate mouse events, fit/actual-size, and pan/zoom sync between two panels.
/// </summary>
internal sealed partial class FormImagePanelBasics : Form
{
    private const string ClickedField = "Clicked";

    public FormImagePanelBasics()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // SetImage copies the pixels, so both bitmaps can be disposed straight away.
        using Bitmap colour = Properties.Resources.Thailand;
        using Bitmap grey = ToGreyscale(colour, out double mean);

        imagePanelColour.SetImage(colour);
        imagePanelGrey.SetImage(grey);

        // A host field sits after the panel's own fields (format, position, pixel value).
        imagePanelGrey.StatusBar.SetField("Mean", $"{mean:0.0}");

        imagePanelGrey.SyncPanAndZoomFrom(imagePanelColour);
    }

    private void ImagePanel_ImageMouseDown(object? sender, ImagePanelMouseEventArgs e)
    {
        if (sender is not ImagePanel panel)
        {
            return;
        }

        // Right-click removes the field again: passing null to SetField deletes it.
        if (e.Button == MouseButtons.Right || !e.IsOverImage)
        {
            panel.StatusBar.SetField(ClickedField, null);
            return;
        }

        panel.StatusBar.SetField(ClickedField, $"x={e.ImagePixel.X} y={e.ImagePixel.Y}");
    }

    private void ButtonFitToWindow_Click(object sender, EventArgs e) => imagePanelColour.FitToWindow();

    private void ButtonActualSize_Click(object sender, EventArgs e) => imagePanelColour.ShowActualSize();

    private void CheckBoxShowImageFormat_CheckedChanged(object sender, EventArgs e)
    {
        imagePanelColour.ShowImageFormat = checkBoxShowImageFormat.Checked;
        imagePanelGrey.ShowImageFormat = checkBoxShowImageFormat.Checked;
    }

    private void CheckBoxStatusBar_CheckedChanged(object sender, EventArgs e)
    {
        imagePanelColour.StatusBar.Visible = checkBoxStatusBar.Checked;
        imagePanelGrey.StatusBar.Visible = checkBoxStatusBar.Checked;
    }

    private void CheckBoxSync_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxSync.Checked)
        {
            imagePanelGrey.SyncPanAndZoomFrom(imagePanelColour);
        }
        else
        {
            imagePanelGrey.ClearPanAndZoomSync();
        }
    }

    /// <summary>
    /// Converts to an 8-bit indexed greyscale bitmap, so the second panel shows single-channel
    /// pixel values in its status bar.
    /// </summary>
    private static Bitmap ToGreyscale(Bitmap source, out double mean)
    {
        int width = source.Width;
        int height = source.Height;
        var bounds = new Rectangle(0, 0, width, height);

        BitmapData sourceData = source.LockBits(bounds, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var sourceBytes = new byte[sourceData.Stride * height];
        Marshal.Copy(sourceData.Scan0, sourceBytes, 0, sourceBytes.Length);
        source.UnlockBits(sourceData);

        var grey = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
        ColorPalette palette = grey.Palette;
        for (int i = 0; i < 256; i++)
        {
            palette.Entries[i] = Color.FromArgb(i, i, i);
        }
        grey.Palette = palette;

        BitmapData greyData = grey.LockBits(bounds, ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
        var greyBytes = new byte[greyData.Stride * height];
        long total = 0;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * sourceData.Stride) + (x * 3);
                byte value = (byte)(((sourceBytes[i] * 29) + (sourceBytes[i + 1] * 150) + (sourceBytes[i + 2] * 77)) >> 8);
                greyBytes[(y * greyData.Stride) + x] = value;
                total += value;
            }
        }

        Marshal.Copy(greyBytes, 0, greyData.Scan0, greyBytes.Length);
        grey.UnlockBits(greyData);

        mean = (double)total / (width * height);
        return grey;
    }
}
