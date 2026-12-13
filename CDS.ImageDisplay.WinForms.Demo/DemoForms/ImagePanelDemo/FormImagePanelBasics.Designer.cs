namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo
{
    partial class FormImagePanelBasics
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
            buttonFitToWindow = new System.Windows.Forms.Button();
            buttonActualSize = new System.Windows.Forms.Button();
            checkBoxShowImageFormat = new System.Windows.Forms.CheckBox();
            checkBoxStatusBar = new System.Windows.Forms.CheckBox();
            checkBoxSync = new System.Windows.Forms.CheckBox();
            splitContainer = new System.Windows.Forms.SplitContainer();
            imagePanelColour = new CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel();
            imagePanelGrey = new CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel();
            formStatePersister1 = new CDS.ImageDisplay.WinForms.Utils.FormStatePersister(components);
            flowLayoutToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();
            //
            // labelSummary
            //
            labelSummary.AutoSize = true;
            labelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            labelSummary.Location = new System.Drawing.Point(0, 0);
            labelSummary.Name = "labelSummary";
            labelSummary.Padding = new System.Windows.Forms.Padding(6);
            labelSummary.Size = new System.Drawing.Size(812, 42);
            labelSummary.TabIndex = 0;
            labelSummary.Text = "Two ImagePanels: the right one follows the left one's pan and zoom (SyncPanAndZoomFrom). The status bar shows the image format, pointer position and pixel value.\r\nLeft-click to add a \"Clicked\" field to that panel's status bar; right-click removes it. The greyscale panel also carries a \"Mean\" field set from code.";
            //
            // flowLayoutToolbar
            //
            flowLayoutToolbar.AutoSize = true;
            flowLayoutToolbar.Controls.Add(buttonFitToWindow);
            flowLayoutToolbar.Controls.Add(buttonActualSize);
            flowLayoutToolbar.Controls.Add(checkBoxShowImageFormat);
            flowLayoutToolbar.Controls.Add(checkBoxStatusBar);
            flowLayoutToolbar.Controls.Add(checkBoxSync);
            flowLayoutToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutToolbar.Location = new System.Drawing.Point(0, 42);
            flowLayoutToolbar.Name = "flowLayoutToolbar";
            flowLayoutToolbar.Size = new System.Drawing.Size(1200, 35);
            flowLayoutToolbar.TabIndex = 1;
            //
            // buttonFitToWindow
            //
            buttonFitToWindow.AutoSize = true;
            buttonFitToWindow.Name = "buttonFitToWindow";
            buttonFitToWindow.TabIndex = 0;
            buttonFitToWindow.Text = "Fit to window";
            buttonFitToWindow.UseVisualStyleBackColor = true;
            buttonFitToWindow.Click += ButtonFitToWindow_Click;
            //
            // buttonActualSize
            //
            buttonActualSize.AutoSize = true;
            buttonActualSize.Name = "buttonActualSize";
            buttonActualSize.TabIndex = 1;
            buttonActualSize.Text = "Actual size";
            buttonActualSize.UseVisualStyleBackColor = true;
            buttonActualSize.Click += ButtonActualSize_Click;
            //
            // checkBoxShowImageFormat
            //
            checkBoxShowImageFormat.AutoSize = true;
            checkBoxShowImageFormat.Checked = true;
            checkBoxShowImageFormat.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxShowImageFormat.Margin = new System.Windows.Forms.Padding(12, 6, 3, 3);
            checkBoxShowImageFormat.Name = "checkBoxShowImageFormat";
            checkBoxShowImageFormat.TabIndex = 2;
            checkBoxShowImageFormat.Text = "Show image format";
            checkBoxShowImageFormat.UseVisualStyleBackColor = true;
            checkBoxShowImageFormat.CheckedChanged += CheckBoxShowImageFormat_CheckedChanged;
            //
            // checkBoxStatusBar
            //
            checkBoxStatusBar.AutoSize = true;
            checkBoxStatusBar.Checked = true;
            checkBoxStatusBar.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxStatusBar.Margin = new System.Windows.Forms.Padding(12, 6, 3, 3);
            checkBoxStatusBar.Name = "checkBoxStatusBar";
            checkBoxStatusBar.TabIndex = 3;
            checkBoxStatusBar.Text = "Status bar";
            checkBoxStatusBar.UseVisualStyleBackColor = true;
            checkBoxStatusBar.CheckedChanged += CheckBoxStatusBar_CheckedChanged;
            //
            // checkBoxSync
            //
            checkBoxSync.AutoSize = true;
            checkBoxSync.Checked = true;
            checkBoxSync.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSync.Margin = new System.Windows.Forms.Padding(12, 6, 3, 3);
            checkBoxSync.Name = "checkBoxSync";
            checkBoxSync.TabIndex = 4;
            checkBoxSync.Text = "Sync pan/zoom";
            checkBoxSync.UseVisualStyleBackColor = true;
            checkBoxSync.CheckedChanged += CheckBoxSync_CheckedChanged;
            //
            // splitContainer
            //
            splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer.Location = new System.Drawing.Point(0, 77);
            splitContainer.Name = "splitContainer";
            splitContainer.Panel1.Controls.Add(imagePanelColour);
            splitContainer.Panel2.Controls.Add(imagePanelGrey);
            splitContainer.Size = new System.Drawing.Size(1200, 623);
            splitContainer.SplitterDistance = 598;
            splitContainer.TabIndex = 2;
            //
            // imagePanelColour
            //
            imagePanelColour.Dock = System.Windows.Forms.DockStyle.Fill;
            imagePanelColour.Name = "imagePanelColour";
            imagePanelColour.TabIndex = 0;
            imagePanelColour.ImageMouseDown += ImagePanel_ImageMouseDown;
            //
            // imagePanelGrey
            //
            imagePanelGrey.Dock = System.Windows.Forms.DockStyle.Fill;
            imagePanelGrey.Name = "imagePanelGrey";
            imagePanelGrey.TabIndex = 0;
            imagePanelGrey.ImageMouseDown += ImagePanel_ImageMouseDown;
            //
            // formStatePersister1
            //
            formStatePersister1.Form = this;
            //
            // FormImagePanelBasics
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 700);
            Controls.Add(splitContainer);
            Controls.Add(flowLayoutToolbar);
            Controls.Add(labelSummary);
            Name = "FormImagePanelBasics";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "ImagePanel basics";
            flowLayoutToolbar.ResumeLayout(false);
            flowLayoutToolbar.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelSummary;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutToolbar;
        private System.Windows.Forms.Button buttonFitToWindow;
        private System.Windows.Forms.Button buttonActualSize;
        private System.Windows.Forms.CheckBox checkBoxShowImageFormat;
        private System.Windows.Forms.CheckBox checkBoxStatusBar;
        private System.Windows.Forms.CheckBox checkBoxSync;
        private System.Windows.Forms.SplitContainer splitContainer;
        private CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel imagePanelColour;
        private CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel imagePanelGrey;
        private WinForms.Utils.FormStatePersister formStatePersister1;
    }
}
