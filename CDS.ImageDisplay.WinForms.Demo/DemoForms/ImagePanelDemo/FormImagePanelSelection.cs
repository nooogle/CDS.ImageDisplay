using System;
using System.Drawing;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.ImagePanels;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo;

/// <summary>
/// ImagePanel mouse modes: a single region of interest feeding a live crop, a single line, and
/// Custom mode where the host handles the mouse itself and draws through the overlays.
/// </summary>
internal sealed partial class FormImagePanelSelection : Form
{
    private Bitmap? _source;

    public FormImagePanelSelection()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Kept, unlike in the basics demo: the ROI handlers crop from it.
        _source = Properties.Resources.Thailand;
        imagePanelSource.SetImage(_source);

        imagePanelSource.SingleRoi.RoiChanged += SingleRoi_RoiChanged;
        imagePanelSource.SingleRoi.DraggingRoiChanged += SingleRoi_RoiChanged;
        imagePanelSource.Line.LineChanged += Line_LineChanged;
        imagePanelSource.Line.DraggingLineChanged += Line_LineChanged;

        radioSingleRoi.Checked = true;
        ButtonSetFromCode_Click(this, EventArgs.Empty);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _source?.Dispose();
        base.OnFormClosed(e);
    }

    private void RadioMouseMode_CheckedChanged(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } radio)
        {
            return;
        }

        imagePanelSource.MouseMode = radio == radioSingleRoi ? ImageMouseMode.SingleRoi
            : radio == radioLine ? ImageMouseMode.Line
            : radio == radioCustom ? ImageMouseMode.Custom
            : ImageMouseMode.None;
    }

    // Handles both the live drag and the mouse-up commit, so the crop follows the drag. Neither is
    // raised for changes made from code, which is why ButtonSetFromCode_Click calls ShowCrop itself.
    private void SingleRoi_RoiChanged(object? sender, ImagePanelRoiChangedEventArgs e) => ShowCrop(e.Rectangle);

    private void ShowCrop(Rectangle? roi)
    {
        if (_source is null || roi is null)
        {
            imagePanelResult.ClearImage();
            imagePanelSource.StatusBar.SetField("ROI", null);
            return;
        }

        // The region can be dragged partly off the image, so clip it before cropping.
        Rectangle clipped = Rectangle.Intersect(roi.Value, new Rectangle(Point.Empty, _source.Size));

        if (clipped.Width <= 0 || clipped.Height <= 0)
        {
            imagePanelResult.ClearImage();
            return;
        }

        using Bitmap crop = _source.Clone(clipped, _source.PixelFormat);
        imagePanelResult.SetImage(crop);
        imagePanelSource.StatusBar.SetField("ROI", $"{clipped.X},{clipped.Y} {clipped.Width}×{clipped.Height}");
    }

    private void Line_LineChanged(object? sender, ImagePanelLineChangedEventArgs e) => ShowLine(e.Endpoints);

    private void ShowLine((Point Start, Point End)? selected)
    {
        if (selected is not { } line)
        {
            imagePanelSource.StatusBar.SetField("Line", null);
            return;
        }

        int dx = line.End.X - line.Start.X;
        int dy = line.End.Y - line.Start.Y;
        double length = Math.Sqrt((dx * dx) + (dy * dy));
        imagePanelSource.StatusBar.SetField("Line", $"({line.Start.X},{line.Start.Y})→({line.End.X},{line.End.Y}) length={length:0.0}");
    }

    // Raised in every mouse mode, so filter on Custom: in that mode the panel stops the left button
    // from panning and leaves the drag to the host.
    private void ImagePanelSource_ImageMouseDown(object? sender, ImagePanelMouseEventArgs e)
    {
        if (imagePanelSource.MouseMode != ImageMouseMode.Custom
            || e.Button != MouseButtons.Left
            || e.PanKeyHeld
            || !e.IsOverImage)
        {
            return;
        }

        imagePanelSource.Overlays.AddCrosshair(e.ImagePoint, length: 20f, lineColor: Color.Yellow, lineWidth: 2f);
        imagePanelSource.Overlays.AddText(
            $"{e.ImagePixel.X},{e.ImagePixel.Y}",
            new PointF(e.ImagePoint.X + 12, e.ImagePoint.Y + 12),
            Color.Yellow);
    }

    private void CheckBoxLocked_CheckedChanged(object sender, EventArgs e)
    {
        imagePanelSource.SingleRoi.Locked = checkBoxLocked.Checked;
        imagePanelSource.Line.Locked = checkBoxLocked.Checked;
    }

    private void CheckBoxVisible_CheckedChanged(object sender, EventArgs e)
    {
        imagePanelSource.SingleRoi.Visible = checkBoxVisible.Checked;
        imagePanelSource.Line.Visible = checkBoxVisible.Checked;
    }

    private void ButtonSetFromCode_Click(object sender, EventArgs e)
    {
        if (_source is null)
        {
            return;
        }

        var roi = new Rectangle(_source.Width / 4, _source.Height / 4, _source.Width / 3, _source.Height / 3);
        imagePanelSource.SingleRoi.Rectangle = roi;
        ShowCrop(roi);

        var start = new Point(_source.Width / 8, _source.Height * 7 / 8);
        var end = new Point(_source.Width * 7 / 8, _source.Height / 8);
        imagePanelSource.Line.SetLine(start, end);
        ShowLine((start, end));
    }

    private void ButtonClear_Click(object sender, EventArgs e)
    {
        imagePanelSource.SingleRoi.Clear();
        imagePanelSource.Line.Clear();
        imagePanelSource.Overlays.Clear();
        ShowCrop(null);
        ShowLine(null);
    }
}
