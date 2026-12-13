namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.OverlayManagerDemo;

partial class FormOverlayManagerWorkerThread
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        bitmapDisplayPanel = new CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayPanel();
        annotationOverlays = new CDS.ImageDisplay.WinForms.Overlays.OverlayManager(components);
        resultOverlays = new CDS.ImageDisplay.WinForms.Overlays.OverlayManager(components);
        flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
        buttonStartStop = new System.Windows.Forms.Button();
        checkBoxAnnotations = new System.Windows.Forms.CheckBox();
        checkBoxResults = new System.Windows.Forms.CheckBox();
        flowLayoutPanel.SuspendLayout();
        SuspendLayout();
        //
        // bitmapDisplayPanel
        //
        bitmapDisplayPanel.DisplayMode = BitmapDisplay.BitmapDisplayMode.FitToWindowCentred;
        bitmapDisplayPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        bitmapDisplayPanel.Location = new System.Drawing.Point(0, 35);
        bitmapDisplayPanel.Name = "bitmapDisplayPanel";
        bitmapDisplayPanel.Size = new System.Drawing.Size(984, 626);
        bitmapDisplayPanel.TabIndex = 1;
        //
        // annotationOverlays
        //
        annotationOverlays.BitmapDisplayPanel = bitmapDisplayPanel;
        //
        // resultOverlays
        //
        resultOverlays.BitmapDisplayPanel = bitmapDisplayPanel;
        //
        // flowLayoutPanel
        //
        flowLayoutPanel.AutoSize = true;
        flowLayoutPanel.Controls.Add(buttonStartStop);
        flowLayoutPanel.Controls.Add(checkBoxAnnotations);
        flowLayoutPanel.Controls.Add(checkBoxResults);
        flowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
        flowLayoutPanel.Location = new System.Drawing.Point(0, 0);
        flowLayoutPanel.Name = "flowLayoutPanel";
        flowLayoutPanel.Padding = new System.Windows.Forms.Padding(3);
        flowLayoutPanel.Size = new System.Drawing.Size(984, 35);
        flowLayoutPanel.TabIndex = 0;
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
        // checkBoxAnnotations
        //
        checkBoxAnnotations.AutoSize = true;
        checkBoxAnnotations.Checked = true;
        checkBoxAnnotations.CheckState = System.Windows.Forms.CheckState.Checked;
        checkBoxAnnotations.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        checkBoxAnnotations.Name = "checkBoxAnnotations";
        checkBoxAnnotations.TabIndex = 1;
        checkBoxAnnotations.Text = "Search region layer";
        checkBoxAnnotations.UseVisualStyleBackColor = true;
        checkBoxAnnotations.CheckedChanged += CheckBoxAnnotations_CheckedChanged;
        //
        // checkBoxResults
        //
        checkBoxResults.AutoSize = true;
        checkBoxResults.Checked = true;
        checkBoxResults.CheckState = System.Windows.Forms.CheckState.Checked;
        checkBoxResults.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        checkBoxResults.Name = "checkBoxResults";
        checkBoxResults.TabIndex = 2;
        checkBoxResults.Text = "Results layer";
        checkBoxResults.UseVisualStyleBackColor = true;
        checkBoxResults.CheckedChanged += CheckBoxResults_CheckedChanged;
        //
        // FormOverlayManagerWorkerThread
        //
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(984, 661);
        Controls.Add(bitmapDisplayPanel);
        Controls.Add(flowLayoutPanel);
        Name = "FormOverlayManagerWorkerThread";
        Text = "Overlay manager: worker thread and layers";
        FormClosing += FormOverlayManagerWorkerThread_FormClosing;
        flowLayoutPanel.ResumeLayout(false);
        flowLayoutPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private BitmapDisplay.BitmapDisplayPanel bitmapDisplayPanel;
    private Overlays.OverlayManager annotationOverlays;
    private Overlays.OverlayManager resultOverlays;
    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
    private System.Windows.Forms.Button buttonStartStop;
    private System.Windows.Forms.CheckBox checkBoxAnnotations;
    private System.Windows.Forms.CheckBox checkBoxResults;
}
