namespace CDS.ImageDisplay.WinForms.Demo.DemoForms
{
    partial class FormGreyscalePalette
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _demoBitmap?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            _layout = new System.Windows.Forms.TableLayoutPanel();
            _panel = new CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayPanel();
            _labelMode = new System.Windows.Forms.Label();
            _comboMode = new System.Windows.Forms.ComboBox();
            _layout.SuspendLayout();
            SuspendLayout();
            //
            // _layout
            //
            _layout.ColumnCount = 2;
            _layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            _layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
            _layout.RowCount = 2;
            _layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
            _layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36f));
            _layout.Controls.Add(_panel, 0, 0);
            _layout.Controls.Add(_labelMode, 0, 1);
            _layout.Controls.Add(_comboMode, 1, 1);
            _layout.SetColumnSpan(_panel, 2);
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
            // _labelMode
            //
            _labelMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _labelMode.AutoSize = true;
            _labelMode.Name = "_labelMode";
            _labelMode.TabIndex = 1;
            _labelMode.Text = "Palette mode:";
            //
            // _comboMode
            //
            _comboMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            _comboMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            _comboMode.Name = "_comboMode";
            _comboMode.Size = new System.Drawing.Size(200, 23);
            _comboMode.TabIndex = 2;
            _comboMode.SelectedIndexChanged += ComboMode_SelectedIndexChanged;
            //
            // FormGreyscalePalette
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 440);
            Controls.Add(_layout);
            Name = "FormGreyscalePalette";
            Text = "Greyscale palette modes";
            _layout.ResumeLayout(false);
            _layout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _layout;
        private CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayPanel _panel;
        private System.Windows.Forms.Label _labelMode;
        private System.Windows.Forms.ComboBox _comboMode;
    }
}
