using System;
using System.Drawing;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms;

internal sealed partial class FormGreyscalePalette : Form
{
    private readonly Bitmap _demoBitmap;

    public FormGreyscalePalette()
    {
        _demoBitmap = BitmapGenerator.Make8bppSaturationDemo();
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // An example custom palette: greyscale, with everything from 200 up banded in orange
        // so a "nearly saturated" region stands out before it actually clips.
        _panel.CustomGreyscalePalette = GreyscalePalette.FromStops(
            [0, 199, 200, 254, 255],
            [Color.Black, Color.FromArgb(199, 199, 199), Color.DarkOrange, Color.Gold, Color.Red]);

        _comboMode.DataSource = Enum.GetValues(typeof(GreyscalePaletteMode));
        _comboMode.SelectedItem = GreyscalePaletteMode.Standard;
        _panel.SetImage(_demoBitmap);
    }

    private void ComboMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_comboMode.SelectedItem is GreyscalePaletteMode mode)
        {
            _panel.GreyscalePaletteMode = mode;
        }
    }
}
