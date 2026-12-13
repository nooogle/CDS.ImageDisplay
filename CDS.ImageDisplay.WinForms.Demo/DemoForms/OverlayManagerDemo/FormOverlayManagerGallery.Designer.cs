namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.OverlayManagerDemo;

partial class FormOverlayManagerGallery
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
        overlayManager = new CDS.ImageDisplay.WinForms.Overlays.OverlayManager(components);
        flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
        checkBoxEnabled = new System.Windows.Forms.CheckBox();
        checkBoxTextPanel = new System.Windows.Forms.CheckBox();
        buttonRandomCircles = new System.Windows.Forms.Button();
        buttonGallery = new System.Windows.Forms.Button();
        buttonClearShapes = new System.Windows.Forms.Button();
        buttonClearAll = new System.Windows.Forms.Button();
        flowLayoutPanel.SuspendLayout();
        SuspendLayout();
        //
        // bitmapDisplayPanel
        //
        bitmapDisplayPanel.DisplayMode = BitmapDisplay.BitmapDisplayMode.Free;
        bitmapDisplayPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        bitmapDisplayPanel.Location = new System.Drawing.Point(0, 35);
        bitmapDisplayPanel.Name = "bitmapDisplayPanel";
        bitmapDisplayPanel.Size = new System.Drawing.Size(984, 626);
        bitmapDisplayPanel.TabIndex = 1;
        //
        // overlayManager
        //
        overlayManager.BitmapDisplayPanel = bitmapDisplayPanel;
        //
        // flowLayoutPanel
        //
        flowLayoutPanel.AutoSize = true;
        flowLayoutPanel.Controls.Add(checkBoxEnabled);
        flowLayoutPanel.Controls.Add(checkBoxTextPanel);
        flowLayoutPanel.Controls.Add(buttonRandomCircles);
        flowLayoutPanel.Controls.Add(buttonGallery);
        flowLayoutPanel.Controls.Add(buttonClearShapes);
        flowLayoutPanel.Controls.Add(buttonClearAll);
        flowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
        flowLayoutPanel.Location = new System.Drawing.Point(0, 0);
        flowLayoutPanel.Name = "flowLayoutPanel";
        flowLayoutPanel.Padding = new System.Windows.Forms.Padding(3);
        flowLayoutPanel.Size = new System.Drawing.Size(984, 35);
        flowLayoutPanel.TabIndex = 0;
        //
        // checkBoxEnabled
        //
        checkBoxEnabled.AutoSize = true;
        checkBoxEnabled.Checked = true;
        checkBoxEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
        checkBoxEnabled.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        checkBoxEnabled.Name = "checkBoxEnabled";
        checkBoxEnabled.TabIndex = 0;
        checkBoxEnabled.Text = "Enabled";
        checkBoxEnabled.UseVisualStyleBackColor = true;
        checkBoxEnabled.CheckedChanged += CheckBoxEnabled_CheckedChanged;
        //
        // checkBoxTextPanel
        //
        checkBoxTextPanel.AutoSize = true;
        checkBoxTextPanel.Checked = true;
        checkBoxTextPanel.CheckState = System.Windows.Forms.CheckState.Checked;
        checkBoxTextPanel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        checkBoxTextPanel.Name = "checkBoxTextPanel";
        checkBoxTextPanel.TabIndex = 1;
        checkBoxTextPanel.Text = "Text panel";
        checkBoxTextPanel.UseVisualStyleBackColor = true;
        checkBoxTextPanel.CheckedChanged += CheckBoxTextPanel_CheckedChanged;
        //
        // buttonRandomCircles
        //
        buttonRandomCircles.AutoSize = true;
        buttonRandomCircles.Name = "buttonRandomCircles";
        buttonRandomCircles.TabIndex = 2;
        buttonRandomCircles.Text = "Add 20 circles";
        buttonRandomCircles.UseVisualStyleBackColor = true;
        buttonRandomCircles.Click += ButtonRandomCircles_Click;
        //
        // buttonGallery
        //
        buttonGallery.AutoSize = true;
        buttonGallery.Name = "buttonGallery";
        buttonGallery.TabIndex = 3;
        buttonGallery.Text = "Reset shapes";
        buttonGallery.UseVisualStyleBackColor = true;
        buttonGallery.Click += ButtonGallery_Click;
        //
        // buttonClearShapes
        //
        buttonClearShapes.AutoSize = true;
        buttonClearShapes.Name = "buttonClearShapes";
        buttonClearShapes.TabIndex = 4;
        buttonClearShapes.Text = "Clear shapes";
        buttonClearShapes.UseVisualStyleBackColor = true;
        buttonClearShapes.Click += ButtonClearShapes_Click;
        //
        // buttonClearAll
        //
        buttonClearAll.AutoSize = true;
        buttonClearAll.Name = "buttonClearAll";
        buttonClearAll.TabIndex = 5;
        buttonClearAll.Text = "Clear all";
        buttonClearAll.UseVisualStyleBackColor = true;
        buttonClearAll.Click += ButtonClearAll_Click;
        //
        // FormOverlayManagerGallery
        //
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(984, 661);
        Controls.Add(bitmapDisplayPanel);
        Controls.Add(flowLayoutPanel);
        Name = "FormOverlayManagerGallery";
        Text = "Overlay manager: shapes and text panel";
        flowLayoutPanel.ResumeLayout(false);
        flowLayoutPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private BitmapDisplay.BitmapDisplayPanel bitmapDisplayPanel;
    private Overlays.OverlayManager overlayManager;
    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
    private System.Windows.Forms.CheckBox checkBoxEnabled;
    private System.Windows.Forms.CheckBox checkBoxTextPanel;
    private System.Windows.Forms.Button buttonRandomCircles;
    private System.Windows.Forms.Button buttonGallery;
    private System.Windows.Forms.Button buttonClearShapes;
    private System.Windows.Forms.Button buttonClearAll;
}
