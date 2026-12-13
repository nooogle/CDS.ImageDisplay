namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo
{
    partial class FormImagePanelOverlays
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelSummary = new System.Windows.Forms.Label();
            flowLayoutToolbar = new System.Windows.Forms.FlowLayoutPanel();
            checkBoxEnabled = new System.Windows.Forms.CheckBox();
            checkBoxTextPanel = new System.Windows.Forms.CheckBox();
            buttonGallery = new System.Windows.Forms.Button();
            buttonRandomCircles = new System.Windows.Forms.Button();
            buttonClearShapes = new System.Windows.Forms.Button();
            buttonClearAll = new System.Windows.Forms.Button();
            imagePanel = new CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel();
            formStatePersister1 = new CDS.ImageDisplay.WinForms.Utils.FormStatePersister(components);
            flowLayoutToolbar.SuspendLayout();
            SuspendLayout();
            //
            // labelSummary
            //
            labelSummary.AutoSize = true;
            labelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            labelSummary.Name = "labelSummary";
            labelSummary.Padding = new System.Windows.Forms.Padding(6);
            labelSummary.TabIndex = 0;
            labelSummary.Text = "One of each overlay shape, drawn in image coordinates so it pans and zooms with the image. The text panel in the corner stays put.\r\nShapes accumulate until cleared: ClearShapes removes the shapes, Clear removes the text panel lines as well.";
            //
            // flowLayoutToolbar
            //
            flowLayoutToolbar.AutoSize = true;
            flowLayoutToolbar.Controls.Add(checkBoxEnabled);
            flowLayoutToolbar.Controls.Add(checkBoxTextPanel);
            flowLayoutToolbar.Controls.Add(buttonGallery);
            flowLayoutToolbar.Controls.Add(buttonRandomCircles);
            flowLayoutToolbar.Controls.Add(buttonClearShapes);
            flowLayoutToolbar.Controls.Add(buttonClearAll);
            flowLayoutToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutToolbar.Name = "flowLayoutToolbar";
            flowLayoutToolbar.TabIndex = 1;
            //
            // checkBoxEnabled
            //
            checkBoxEnabled.AutoSize = true;
            checkBoxEnabled.Checked = true;
            checkBoxEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxEnabled.Margin = new System.Windows.Forms.Padding(6, 6, 3, 3);
            checkBoxEnabled.Name = "checkBoxEnabled";
            checkBoxEnabled.TabIndex = 0;
            checkBoxEnabled.Text = "Overlays enabled";
            checkBoxEnabled.UseVisualStyleBackColor = true;
            checkBoxEnabled.CheckedChanged += CheckBoxEnabled_CheckedChanged;
            //
            // checkBoxTextPanel
            //
            checkBoxTextPanel.AutoSize = true;
            checkBoxTextPanel.Checked = true;
            checkBoxTextPanel.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxTextPanel.Margin = new System.Windows.Forms.Padding(6, 6, 3, 3);
            checkBoxTextPanel.Name = "checkBoxTextPanel";
            checkBoxTextPanel.TabIndex = 1;
            checkBoxTextPanel.Text = "Text panel";
            checkBoxTextPanel.UseVisualStyleBackColor = true;
            checkBoxTextPanel.CheckedChanged += CheckBoxTextPanel_CheckedChanged;
            //
            // buttonGallery
            //
            buttonGallery.AutoSize = true;
            buttonGallery.Margin = new System.Windows.Forms.Padding(18, 3, 3, 3);
            buttonGallery.Name = "buttonGallery";
            buttonGallery.TabIndex = 2;
            buttonGallery.Text = "Shape gallery";
            buttonGallery.UseVisualStyleBackColor = true;
            buttonGallery.Click += ButtonGallery_Click;
            //
            // buttonRandomCircles
            //
            buttonRandomCircles.AutoSize = true;
            buttonRandomCircles.Name = "buttonRandomCircles";
            buttonRandomCircles.TabIndex = 3;
            buttonRandomCircles.Text = "Add 20 random circles";
            buttonRandomCircles.UseVisualStyleBackColor = true;
            buttonRandomCircles.Click += ButtonRandomCircles_Click;
            //
            // buttonClearShapes
            //
            buttonClearShapes.AutoSize = true;
            buttonClearShapes.Name = "buttonClearShapes";
            buttonClearShapes.TabIndex = 4;
            buttonClearShapes.Text = "ClearShapes()";
            buttonClearShapes.UseVisualStyleBackColor = true;
            buttonClearShapes.Click += ButtonClearShapes_Click;
            //
            // buttonClearAll
            //
            buttonClearAll.AutoSize = true;
            buttonClearAll.Name = "buttonClearAll";
            buttonClearAll.TabIndex = 5;
            buttonClearAll.Text = "Clear()";
            buttonClearAll.UseVisualStyleBackColor = true;
            buttonClearAll.Click += ButtonClearAll_Click;
            //
            // imagePanel
            //
            imagePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            imagePanel.Name = "imagePanel";
            imagePanel.TabIndex = 2;
            //
            // formStatePersister1
            //
            formStatePersister1.Form = this;
            //
            // FormImagePanelOverlays
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 750);
            Controls.Add(imagePanel);
            Controls.Add(flowLayoutToolbar);
            Controls.Add(labelSummary);
            Name = "FormImagePanelOverlays";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "ImagePanel overlays";
            flowLayoutToolbar.ResumeLayout(false);
            flowLayoutToolbar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelSummary;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutToolbar;
        private System.Windows.Forms.CheckBox checkBoxEnabled;
        private System.Windows.Forms.CheckBox checkBoxTextPanel;
        private System.Windows.Forms.Button buttonGallery;
        private System.Windows.Forms.Button buttonRandomCircles;
        private System.Windows.Forms.Button buttonClearShapes;
        private System.Windows.Forms.Button buttonClearAll;
        private CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel imagePanel;
        private WinForms.Utils.FormStatePersister formStatePersister1;
    }
}
