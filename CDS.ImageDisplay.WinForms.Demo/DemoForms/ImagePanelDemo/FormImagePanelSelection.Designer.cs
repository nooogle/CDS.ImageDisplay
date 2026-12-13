namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo
{
    partial class FormImagePanelSelection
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
            labelMouseMode = new System.Windows.Forms.Label();
            radioNone = new System.Windows.Forms.RadioButton();
            radioSingleRoi = new System.Windows.Forms.RadioButton();
            radioLine = new System.Windows.Forms.RadioButton();
            radioCustom = new System.Windows.Forms.RadioButton();
            checkBoxLocked = new System.Windows.Forms.CheckBox();
            checkBoxVisible = new System.Windows.Forms.CheckBox();
            buttonSetFromCode = new System.Windows.Forms.Button();
            buttonClear = new System.Windows.Forms.Button();
            splitContainer = new System.Windows.Forms.SplitContainer();
            imagePanelSource = new CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel();
            imagePanelResult = new CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel();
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
            labelSummary.Name = "labelSummary";
            labelSummary.Padding = new System.Windows.Forms.Padding(6);
            labelSummary.TabIndex = 0;
            labelSummary.Text = "SingleRoi: drag to draw, move or resize the region; the right panel shows the crop, live during the drag (DraggingRoiChanged) and on mouse-up (RoiChanged). Arrow keys nudge it, Shift+arrows resize it.\r\nLine: drag to draw or re-end a line; its length goes to the status bar. Custom: left-click drops a crosshair through the overlays.\r\nIn every mode the wheel zooms, and holding the spacebar forces a pan drag.";
            //
            // flowLayoutToolbar
            //
            flowLayoutToolbar.AutoSize = true;
            flowLayoutToolbar.Controls.Add(labelMouseMode);
            flowLayoutToolbar.Controls.Add(radioNone);
            flowLayoutToolbar.Controls.Add(radioSingleRoi);
            flowLayoutToolbar.Controls.Add(radioLine);
            flowLayoutToolbar.Controls.Add(radioCustom);
            flowLayoutToolbar.Controls.Add(checkBoxLocked);
            flowLayoutToolbar.Controls.Add(checkBoxVisible);
            flowLayoutToolbar.Controls.Add(buttonSetFromCode);
            flowLayoutToolbar.Controls.Add(buttonClear);
            flowLayoutToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutToolbar.Name = "flowLayoutToolbar";
            flowLayoutToolbar.TabIndex = 1;
            //
            // labelMouseMode
            //
            labelMouseMode.AutoSize = true;
            labelMouseMode.Margin = new System.Windows.Forms.Padding(6, 8, 3, 3);
            labelMouseMode.Name = "labelMouseMode";
            labelMouseMode.Text = "MouseMode:";
            //
            // radioNone
            //
            radioNone.AutoSize = true;
            radioNone.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            radioNone.Name = "radioNone";
            radioNone.TabIndex = 0;
            radioNone.Text = "None";
            radioNone.UseVisualStyleBackColor = true;
            radioNone.CheckedChanged += RadioMouseMode_CheckedChanged;
            //
            // radioSingleRoi
            //
            radioSingleRoi.AutoSize = true;
            radioSingleRoi.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            radioSingleRoi.Name = "radioSingleRoi";
            radioSingleRoi.TabIndex = 1;
            radioSingleRoi.Text = "SingleRoi";
            radioSingleRoi.UseVisualStyleBackColor = true;
            radioSingleRoi.CheckedChanged += RadioMouseMode_CheckedChanged;
            //
            // radioLine
            //
            radioLine.AutoSize = true;
            radioLine.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            radioLine.Name = "radioLine";
            radioLine.TabIndex = 2;
            radioLine.Text = "Line";
            radioLine.UseVisualStyleBackColor = true;
            radioLine.CheckedChanged += RadioMouseMode_CheckedChanged;
            //
            // radioCustom
            //
            radioCustom.AutoSize = true;
            radioCustom.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            radioCustom.Name = "radioCustom";
            radioCustom.TabIndex = 3;
            radioCustom.Text = "Custom";
            radioCustom.UseVisualStyleBackColor = true;
            radioCustom.CheckedChanged += RadioMouseMode_CheckedChanged;
            //
            // checkBoxLocked
            //
            checkBoxLocked.AutoSize = true;
            checkBoxLocked.Margin = new System.Windows.Forms.Padding(18, 6, 3, 3);
            checkBoxLocked.Name = "checkBoxLocked";
            checkBoxLocked.TabIndex = 4;
            checkBoxLocked.Text = "Locked";
            checkBoxLocked.UseVisualStyleBackColor = true;
            checkBoxLocked.CheckedChanged += CheckBoxLocked_CheckedChanged;
            //
            // checkBoxVisible
            //
            checkBoxVisible.AutoSize = true;
            checkBoxVisible.Checked = true;
            checkBoxVisible.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxVisible.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            checkBoxVisible.Name = "checkBoxVisible";
            checkBoxVisible.TabIndex = 5;
            checkBoxVisible.Text = "Visible";
            checkBoxVisible.UseVisualStyleBackColor = true;
            checkBoxVisible.CheckedChanged += CheckBoxVisible_CheckedChanged;
            //
            // buttonSetFromCode
            //
            buttonSetFromCode.AutoSize = true;
            buttonSetFromCode.Margin = new System.Windows.Forms.Padding(18, 3, 3, 3);
            buttonSetFromCode.Name = "buttonSetFromCode";
            buttonSetFromCode.TabIndex = 6;
            buttonSetFromCode.Text = "Set ROI and line from code";
            buttonSetFromCode.UseVisualStyleBackColor = true;
            buttonSetFromCode.Click += ButtonSetFromCode_Click;
            //
            // buttonClear
            //
            buttonClear.AutoSize = true;
            buttonClear.Name = "buttonClear";
            buttonClear.TabIndex = 7;
            buttonClear.Text = "Clear all";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += ButtonClear_Click;
            //
            // splitContainer
            //
            splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer.Name = "splitContainer";
            splitContainer.Panel1.Controls.Add(imagePanelSource);
            splitContainer.Panel2.Controls.Add(imagePanelResult);
            splitContainer.Size = new System.Drawing.Size(1200, 600);
            splitContainer.SplitterDistance = 750;
            splitContainer.TabIndex = 2;
            //
            // imagePanelSource
            //
            imagePanelSource.Dock = System.Windows.Forms.DockStyle.Fill;
            imagePanelSource.Name = "imagePanelSource";
            imagePanelSource.TabIndex = 0;
            imagePanelSource.ImageMouseDown += ImagePanelSource_ImageMouseDown;
            //
            // imagePanelResult
            //
            imagePanelResult.Dock = System.Windows.Forms.DockStyle.Fill;
            imagePanelResult.Name = "imagePanelResult";
            imagePanelResult.TabIndex = 0;
            //
            // formStatePersister1
            //
            formStatePersister1.Form = this;
            //
            // FormImagePanelSelection
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 700);
            Controls.Add(splitContainer);
            Controls.Add(flowLayoutToolbar);
            Controls.Add(labelSummary);
            Name = "FormImagePanelSelection";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "ImagePanel selection: ROI, line and custom mouse";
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
        private System.Windows.Forms.Label labelMouseMode;
        private System.Windows.Forms.RadioButton radioNone;
        private System.Windows.Forms.RadioButton radioSingleRoi;
        private System.Windows.Forms.RadioButton radioLine;
        private System.Windows.Forms.RadioButton radioCustom;
        private System.Windows.Forms.CheckBox checkBoxLocked;
        private System.Windows.Forms.CheckBox checkBoxVisible;
        private System.Windows.Forms.Button buttonSetFromCode;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.SplitContainer splitContainer;
        private CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel imagePanelSource;
        private CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel imagePanelResult;
        private WinForms.Utils.FormStatePersister formStatePersister1;
    }
}
