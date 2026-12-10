namespace CDS.ImageDisplay.WinForms.Demo.DemoForms
{
    partial class FormGreyscalePalette
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _saturationBitmap?.Dispose();
                _rampBitmap?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            _layout = new System.Windows.Forms.TableLayoutPanel();
            _panel = new CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayPanel();
            _colourBar = new System.Windows.Forms.PictureBox();
            _controls = new System.Windows.Forms.FlowLayoutPanel();
            _labelMode = new System.Windows.Forms.Label();
            _comboMode = new System.Windows.Forms.ComboBox();
            _labelImage = new System.Windows.Forms.Label();
            _comboImage = new System.Windows.Forms.ComboBox();
            _labelThreshold = new System.Windows.Forms.Label();
            _trackThreshold = new System.Windows.Forms.TrackBar();
            _labelThresholdValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)_colourBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_trackThreshold).BeginInit();
            _layout.SuspendLayout();
            _controls.SuspendLayout();
            SuspendLayout();
            //
            // _layout
            //
            _layout.ColumnCount = 1;
            _layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
            _layout.RowCount = 3;
            _layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
            _layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44f));
            _layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48f));
            _layout.Controls.Add(_panel, 0, 0);
            _layout.Controls.Add(_colourBar, 0, 1);
            _layout.Controls.Add(_controls, 0, 2);
            _layout.Dock = System.Windows.Forms.DockStyle.Fill;
            _layout.Name = "_layout";
            //
            // _panel
            //
            _panel.DisplayMode = CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayMode.FitToWindowCentred;
            _panel.Dock = System.Windows.Forms.DockStyle.Fill;
            _panel.Name = "_panel";
            _panel.TabIndex = 0;
            //
            // _colourBar
            //
            _colourBar.Dock = System.Windows.Forms.DockStyle.Fill;
            _colourBar.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            _colourBar.Name = "_colourBar";
            _colourBar.TabStop = false;
            _colourBar.Paint += ColourBar_Paint;
            //
            // _controls
            //
            _controls.Controls.Add(_labelMode);
            _controls.Controls.Add(_comboMode);
            _controls.Controls.Add(_labelImage);
            _controls.Controls.Add(_comboImage);
            _controls.Controls.Add(_labelThreshold);
            _controls.Controls.Add(_trackThreshold);
            _controls.Controls.Add(_labelThresholdValue);
            _controls.Dock = System.Windows.Forms.DockStyle.Fill;
            _controls.Name = "_controls";
            _controls.WrapContents = false;
            //
            // _labelMode
            //
            _labelMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _labelMode.AutoSize = true;
            _labelMode.Name = "_labelMode";
            _labelMode.Text = "Palette:";
            //
            // _comboMode
            //
            _comboMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _comboMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            _comboMode.Name = "_comboMode";
            _comboMode.Size = new System.Drawing.Size(150, 23);
            _comboMode.TabIndex = 1;
            _comboMode.SelectedIndexChanged += ComboMode_SelectedIndexChanged;
            //
            // _labelImage
            //
            _labelImage.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _labelImage.AutoSize = true;
            _labelImage.Margin = new System.Windows.Forms.Padding(16, 0, 3, 0);
            _labelImage.Name = "_labelImage";
            _labelImage.Text = "Image:";
            //
            // _comboImage
            //
            _comboImage.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _comboImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            _comboImage.Name = "_comboImage";
            _comboImage.Size = new System.Drawing.Size(150, 23);
            _comboImage.TabIndex = 2;
            _comboImage.SelectedIndexChanged += ComboImage_SelectedIndexChanged;
            //
            // _labelThreshold
            //
            _labelThreshold.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _labelThreshold.AutoSize = true;
            _labelThreshold.Enabled = false;
            _labelThreshold.Margin = new System.Windows.Forms.Padding(16, 0, 3, 0);
            _labelThreshold.Name = "_labelThreshold";
            _labelThreshold.Text = "Custom orange band:";
            //
            // _trackThreshold
            //
            _trackThreshold.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _trackThreshold.AutoSize = false;
            _trackThreshold.Enabled = false;
            _trackThreshold.LargeChange = 16;
            _trackThreshold.Maximum = 254;
            _trackThreshold.Minimum = 2;
            _trackThreshold.Name = "_trackThreshold";
            _trackThreshold.Size = new System.Drawing.Size(180, 32);
            _trackThreshold.TabIndex = 3;
            _trackThreshold.TickFrequency = 32;
            _trackThreshold.Value = 200;
            _trackThreshold.ValueChanged += TrackThreshold_ValueChanged;
            //
            // _labelThresholdValue
            //
            _labelThresholdValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _labelThresholdValue.AutoSize = true;
            _labelThresholdValue.Enabled = false;
            _labelThresholdValue.Name = "_labelThresholdValue";
            _labelThresholdValue.Text = ">= 200";
            //
            // FormGreyscalePalette
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 560);
            MinimumSize = new System.Drawing.Size(880, 400);
            Controls.Add(_layout);
            Name = "FormGreyscalePalette";
            Text = "Greyscale palette modes";
            ((System.ComponentModel.ISupportInitialize)_colourBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)_trackThreshold).EndInit();
            _controls.ResumeLayout(false);
            _controls.PerformLayout();
            _layout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _layout;
        private CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayPanel _panel;
        private System.Windows.Forms.PictureBox _colourBar;
        private System.Windows.Forms.FlowLayoutPanel _controls;
        private System.Windows.Forms.Label _labelMode;
        private System.Windows.Forms.ComboBox _comboMode;
        private System.Windows.Forms.Label _labelImage;
        private System.Windows.Forms.ComboBox _comboImage;
        private System.Windows.Forms.Label _labelThreshold;
        private System.Windows.Forms.TrackBar _trackThreshold;
        private System.Windows.Forms.Label _labelThresholdValue;
    }
}
