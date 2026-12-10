using System;
using System.Drawing;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms;

/// <summary>
/// Demonstrates <see cref="BitmapDisplayPanel.GreyscalePaletteMode"/> and
/// <see cref="BitmapDisplayPanel.CustomGreyscalePalette"/> on 8bpp indexed images.
/// </summary>
internal sealed partial class FormGreyscalePalette : Form
{
    private readonly Bitmap _saturationBitmap;
    private readonly Bitmap _rampBitmap;

    public FormGreyscalePalette()
    {
        _saturationBitmap = BitmapGenerator.Make8bppSaturationDemo();
        _rampBitmap = BitmapGenerator.Make8bppRamp();
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        _comboMode.DataSource = Enum.GetValues(typeof(GreyscalePaletteMode));
        _comboImage.Items.AddRange(["Saturation demo", "Grey ramp (0-255)"]);

        UpdateCustomPalette();
        _comboImage.SelectedIndex = 0;
        _comboMode.SelectedItem = GreyscalePaletteMode.Standard;
    }

    private void ComboMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_comboMode.SelectedItem is not GreyscalePaletteMode mode)
        {
            return;
        }

        _panel.GreyscalePaletteMode = mode;
        bool isCustom = mode == GreyscalePaletteMode.Custom;
        _labelThreshold.Enabled = isCustom;
        _trackThreshold.Enabled = isCustom;
        _labelThresholdValue.Enabled = isCustom;
        _colourBar.Invalidate();
    }

    private void ComboImage_SelectedIndexChanged(object? sender, EventArgs e) =>
        _panel.SetImage(_comboImage.SelectedIndex == 1 ? _rampBitmap : _saturationBitmap);

    private void TrackThreshold_ValueChanged(object? sender, EventArgs e)
    {
        UpdateCustomPalette();
        _colourBar.Invalidate();
    }

    private void UpdateCustomPalette()
    {
        int threshold = _trackThreshold.Value;
        _labelThresholdValue.Text = $">= {threshold}";

        // Everything from the threshold up is banded in orange, so a "nearly saturated"
        // region stands out before it actually clips.
        _panel.CustomGreyscalePalette = GreyscalePalette.FromStops(
            [0, threshold - 1, threshold, 255],
            [Color.Black, Color.FromArgb(threshold - 1, threshold - 1, threshold - 1), Color.DarkOrange, Color.DarkOrange]);
    }

    private void ColourBar_Paint(object? sender, PaintEventArgs e)
    {
        GreyscalePalette palette = _panel.EffectiveGreyscalePalette;
        Rectangle bar = new(0, 0, _colourBar.ClientSize.Width, _colourBar.ClientSize.Height - Font.Height - 2);

        using var brush = new SolidBrush(ForeColor);
        for (int i = 0; i < GreyscalePalette.EntryCount; i++)
        {
            int left = i * bar.Width / GreyscalePalette.EntryCount;
            int right = (i + 1) * bar.Width / GreyscalePalette.EntryCount;
            brush.Color = palette[i];
            e.Graphics.FillRectangle(brush, left, 0, right - left, bar.Height);
        }

        brush.Color = ForeColor;
        e.Graphics.DrawString("0", Font, brush, 0, bar.Height);
        using var far = new StringFormat { Alignment = StringAlignment.Far };
        e.Graphics.DrawString("255", Font, brush, bar.Width, bar.Height, far);
    }
}
