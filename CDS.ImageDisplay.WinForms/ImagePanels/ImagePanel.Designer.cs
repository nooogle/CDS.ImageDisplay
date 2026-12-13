using System.Drawing;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.ImagePanels;

public sealed partial class ImagePanel
{
    private BitmapDisplayPanel _display = null!;
    private Label _statusLabel = null!;

    private void InitializeComponent()
    {
        _display = new BitmapDisplayPanel();
        _statusLabel = new Label();
        SuspendLayout();
        //
        // _display
        //
        _display.DisplayMode = BitmapDisplayMode.Free;
        _display.Dock = DockStyle.Fill;
        _display.Location = new Point(0, 0);
        _display.Name = "_display";
        _display.Size = new Size(148, 128);
        _display.TabIndex = 0;
        //
        // _statusLabel
        //
        _statusLabel.BackColor = SystemColors.Control;
        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Font = new Font("Consolas", 8.25F);
        _statusLabel.ForeColor = SystemColors.ControlText;
        _statusLabel.Location = new Point(0, 128);
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Padding = new Padding(6, 0, 0, 0);
        _statusLabel.Size = new Size(148, 20);
        _statusLabel.TabIndex = 2;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // ImagePanel
        //
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(_display);
        Controls.Add(_statusLabel);
        Name = "ImagePanel";
        Size = new Size(148, 148);
        ResumeLayout(false);
    }
}
