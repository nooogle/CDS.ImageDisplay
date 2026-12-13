namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo
{
    partial class FormImagePanelWorkerThread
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
            buttonStartStop = new System.Windows.Forms.Button();
            buttonFitFromWorker = new System.Windows.Forms.Button();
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
            labelSummary.Text = "A simulated camera runs on a worker thread. Each frame, the worker finds the bright target and calls SetImage, the overlays (inside one BeginUpdate), the text panel and the status bar directly; the panel posts to the UI thread itself.\r\nPan and zoom stay responsive and survive a resize. Stop and close block the UI thread while the worker finishes, which is safe because no panel call waits for the UI thread.";
            //
            // flowLayoutToolbar
            //
            flowLayoutToolbar.AutoSize = true;
            flowLayoutToolbar.Controls.Add(buttonStartStop);
            flowLayoutToolbar.Controls.Add(buttonFitFromWorker);
            flowLayoutToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutToolbar.Name = "flowLayoutToolbar";
            flowLayoutToolbar.TabIndex = 1;
            //
            // buttonStartStop
            //
            buttonStartStop.AutoSize = true;
            buttonStartStop.Name = "buttonStartStop";
            buttonStartStop.TabIndex = 0;
            buttonStartStop.Text = "Start";
            buttonStartStop.UseVisualStyleBackColor = true;
            buttonStartStop.Click += ButtonStartStop_Click;
            //
            // buttonFitFromWorker
            //
            buttonFitFromWorker.AutoSize = true;
            buttonFitFromWorker.Name = "buttonFitFromWorker";
            buttonFitFromWorker.TabIndex = 1;
            buttonFitFromWorker.Text = "Fit to window (from worker)";
            buttonFitFromWorker.UseVisualStyleBackColor = true;
            buttonFitFromWorker.Click += ButtonFitFromWorker_Click;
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
            // FormImagePanelWorkerThread
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 750);
            Controls.Add(imagePanel);
            Controls.Add(flowLayoutToolbar);
            Controls.Add(labelSummary);
            Name = "FormImagePanelWorkerThread";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "ImagePanel from a worker thread";
            FormClosing += FormImagePanelWorkerThread_FormClosing;
            flowLayoutToolbar.ResumeLayout(false);
            flowLayoutToolbar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelSummary;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutToolbar;
        private System.Windows.Forms.Button buttonStartStop;
        private System.Windows.Forms.Button buttonFitFromWorker;
        private CDS.ImageDisplay.WinForms.ImagePanels.ImagePanel imagePanel;
        private WinForms.Utils.FormStatePersister formStatePersister1;
    }
}
