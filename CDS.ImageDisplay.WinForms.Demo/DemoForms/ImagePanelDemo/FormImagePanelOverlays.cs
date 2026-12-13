using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.ImagePanels;
using CDS.ImageDisplay.WinForms.Overlays;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo;

/// <summary>
/// ImagePanel overlays: every shape type, text, the text panel, and switching overlays on and off.
/// Shapes are given in image coordinates, so they stay attached to the image as it is panned and
/// zoomed.
/// </summary>
internal sealed partial class FormImagePanelOverlays : Form
{
    private readonly Random _random = new();
    private Size _imageSize;

    public FormImagePanelOverlays()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        using Bitmap image = Properties.Resources.Thailand;
        _imageSize = image.Size;
        imagePanel.SetImage(image);

        AddShapeGallery();
        AddTextPanel();
    }

    /// <summary>
    /// One of each shape, laid out in a 4×2 grid of cells over the image.
    /// </summary>
    private void AddShapeGallery()
    {
        float cellWidth = _imageSize.Width / 4f;
        float cellHeight = _imageSize.Height / 2f;
        float size = Math.Min(cellWidth, cellHeight) * 0.35f;

        PointF Centre(int column, int row) => new((column + 0.5f) * cellWidth, (row + 0.5f) * cellHeight);

        PointF c = Centre(0, 0);
        imagePanel.Overlays.AddRectangle(
            new RectangleF(c.X - size, c.Y - (size / 2), size * 2, size),
            lineColor: Color.Lime,
            lineWidth: 3f);

        imagePanel.Overlays.AddCircle(
            Centre(1, 0),
            radius: size,
            lineColor: Color.Cyan,
            lineWidth: 2f,
            fillColor: Color.FromArgb(64, Color.Cyan));

        imagePanel.Overlays.AddEllipse(
            Centre(2, 0),
            majorAxis: size * 2,
            minorAxis: size,
            angleDegrees: 30f,
            lineColor: Color.Magenta,
            lineWidth: 2f,
            lineStyle: DashStyle.Dash);

        imagePanel.Overlays.AddRotatedRectangle(
            Centre(3, 0),
            width: size * 2,
            height: size,
            angleDegrees: -20f,
            lineColor: Color.Orange,
            lineWidth: 2f);

        imagePanel.Overlays.AddDonut(
            Centre(0, 1),
            semiMajorAxis: size,
            semiMinorAxis: size * 0.7f,
            thickness: size * 0.3f,
            startAngle: 0f,
            sweepAngle: 270f,
            lineColor: Color.Yellow,
            fillColor: Color.FromArgb(96, Color.Yellow));

        PointF lineCentre = Centre(1, 1);
        imagePanel.Overlays.AddLine(
            new PointF(lineCentre.X - size, lineCentre.Y + size),
            new PointF(lineCentre.X + size, lineCentre.Y - size),
            lineColor: Color.Red,
            lineWidth: 4f,
            lineStyle: DashStyle.DashDot);

        PointF p = Centre(2, 1);
        imagePanel.Overlays.AddPolygon(
            [
                new PointF(p.X, p.Y - size),
                new PointF(p.X + size, p.Y + size),
                new PointF(p.X - size, p.Y + size),
            ],
            lineColor: Color.DeepSkyBlue,
            lineWidth: 2f,
            fillColor: Color.FromArgb(64, Color.DeepSkyBlue));

        imagePanel.Overlays.AddCrosshair(
            Centre(3, 1),
            length: size,
            centreGap: size / 4,
            lineColor: Color.White,
            lineWidth: 2f);

        // Text is anchored by its top-left corner, in image coordinates like the shapes.
        imagePanel.Overlays.AddText("AddRectangle", new PointF(c.X - size, c.Y + size), Color.Lime);
        imagePanel.Overlays.AddText("AddCrosshair", new PointF(Centre(3, 1).X - size, Centre(3, 1).Y + size), Color.White, fontSize: 14, fontStyle: FontStyle.Bold);
    }

    /// <summary>
    /// The text panel is a block of lines pinned to the corner of the display, not to the image —
    /// for results, timings and other ad hoc readouts. Each line's style comes from its message type.
    /// </summary>
    private void AddTextPanel()
    {
        ImagePanelTextPanel textPanel = imagePanel.Overlays.TextPanel;
        textPanel.Clear();
        textPanel.AddText("Overlay demo", TextPanelStdMsgTypes.Title);
        textPanel.AddBlankLine();
        textPanel.AddText($"Image: {_imageSize.Width} × {_imageSize.Height}");
        textPanel.AddText("Result: PASS", TextPanelStdMsgTypes.Success);
        textPanel.AddText("Warning: nothing is wrong", TextPanelStdMsgTypes.Warning);
        textPanel.AddPaddedMessage(TextPanelStdMsgTypes.Info, "Padded:", 10, "aligned value");
    }

    private void CheckBoxEnabled_CheckedChanged(object sender, EventArgs e) =>
        imagePanel.Overlays.Enabled = checkBoxEnabled.Checked;

    private void CheckBoxTextPanel_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxTextPanel.Checked)
        {
            AddTextPanel();
        }
        else
        {
            imagePanel.Overlays.TextPanel.Clear();
        }
    }

    // Shapes accumulate until cleared.
    private void ButtonRandomCircles_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < 20; i++)
        {
            var centre = new PointF(_random.Next(_imageSize.Width), _random.Next(_imageSize.Height));
            Color colour = Color.FromArgb(_random.Next(128, 256), _random.Next(128, 256), _random.Next(128, 256));
            imagePanel.Overlays.AddCircle(centre, radius: _random.Next(5, 40), lineColor: colour, lineWidth: 2f);
        }
    }

    private void ButtonClearShapes_Click(object sender, EventArgs e) => imagePanel.Overlays.ClearShapes();

    private void ButtonClearAll_Click(object sender, EventArgs e)
    {
        imagePanel.Overlays.Clear();
        checkBoxTextPanel.Checked = false;
    }

    private void ButtonGallery_Click(object sender, EventArgs e)
    {
        using (imagePanel.Overlays.BeginUpdate())
        {
            imagePanel.Overlays.ClearShapes();
            AddShapeGallery();
        }
    }
}
