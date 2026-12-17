using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.BitmapDisplay;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.DisplayOptions;

/// <summary>
/// Applies the <see cref="BitmapDisplayPanel"/> display options to every panel in every open demo, so each
/// demo can be compared with an option on and off without restarting. Forms opened later pick up the
/// current choices within half a second.
/// </summary>
/// <remarks>
/// Runs on its own UI thread: the launcher opens every demo with <c>ShowDialog</c>, which disables all
/// other windows on its thread, so a window on that thread could not be clicked while a demo is open.
/// </remarks>
internal sealed class FormDisplayOptions : Form
{
    private static FormDisplayOptions? s_instance;

    private readonly CheckBox _overlayAntiAliasing = Option("OverlayAntiAliasing: anti-alias ROIs, lines and overlays");
    private readonly CheckBox _scaleHandles = Option("ScaleOverlayHandlesWithDpi: grapples, handles and drag margins follow DPI");
    private readonly CheckBox _scalePens = Option("ScaleOverlayPensWithDpi: overlay pen widths follow DPI");
    private readonly CheckBox _smoothWhenIdle = Option("ZoomedOutRendering = SmoothWhenIdle: smooth below 1:1 once the view is still");
    private readonly Label _dpiLabel = new() { AutoSize = true };
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 500 };

    /// <summary>
    /// Shows the single options window on its own STA thread, or brings it to the front if already open.
    /// </summary>
    public static void ShowOnOwnThread()
    {
        if (s_instance is { IsDisposed: false } existing)
        {
            existing.BeginInvoke(new Action(existing.Activate));
            return;
        }

        var thread = new Thread(() =>
        {
            using var form = new FormDisplayOptions();
            s_instance = form;
            Application.Run(form);
        })
        {
            IsBackground = true,
            Name = "Display options",
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    private FormDisplayOptions()
    {
        Text = "Display options (all open demos)";
        TopMost = true;
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        StartPosition = FormStartPosition.Manual;
        Location = new System.Drawing.Point(40, 40);

        var layout = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8),
        };

        foreach (CheckBox option in new[] { _overlayAntiAliasing, _scaleHandles, _scalePens, _smoothWhenIdle })
        {
            option.CheckedChanged += (_, _) => ApplyToAllPanels();
            layout.Controls.Add(option);
        }

        layout.Controls.Add(_dpiLabel);
        Controls.Add(layout);

        _refreshTimer.Tick += (_, _) => RefreshAll();
        _refreshTimer.Start();
        RefreshDpiReport();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _refreshTimer.Dispose();
        }

        base.Dispose(disposing);
    }

    private static CheckBox Option(string text) => new() { Text = text, AutoSize = true };

    private void RefreshAll()
    {
        ApplyToAllPanels();
        RefreshDpiReport();
    }

    private void ApplyToAllPanels()
    {
        bool overlayAntiAliasing = _overlayAntiAliasing.Checked;
        bool scaleHandles = _scaleHandles.Checked;
        bool scalePens = _scalePens.Checked;
        ZoomedOutRendering zoomedOutRendering =
            _smoothWhenIdle.Checked ? ZoomedOutRendering.SmoothWhenIdle : ZoomedOutRendering.NearestNeighbour;

        foreach (Form form in DemoForms())
        {
            OnFormThread(form, () =>
            {
                foreach (BitmapDisplayPanel panel in PanelsIn(form))
                {
                    panel.OverlayAntiAliasing = overlayAntiAliasing;
                    panel.ScaleOverlayHandlesWithDpi = scaleHandles;
                    panel.ScaleOverlayPensWithDpi = scalePens;
                    panel.ZoomedOutRendering = zoomedOutRendering;
                }
                return true;
            });
        }
    }

    private void RefreshDpiReport()
    {
#if NET5_0_OR_GREATER
        string awareness = $"Process DPI mode: {Application.HighDpiMode}";
#else
        string awareness = "Process DPI mode: .NET Framework (no manifest or app.config entry, so DPI-unaware)";
#endif
        string forms = string.Join(
            Environment.NewLine,
            DemoForms()
                .Select(form => OnFormThread(form, () => $"  {form.DeviceDpi} dpi ({form.DeviceDpi * 100 / 96}%)  {form.Text}"))
                .Where(line => line is not null));

        string report = awareness + Environment.NewLine + "Open forms:" + Environment.NewLine + forms;
        if (_dpiLabel.Text != report)
        {
            _dpiLabel.Text = report;
        }
    }

    private static IEnumerable<BitmapDisplayPanel> PanelsIn(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            if (child is BitmapDisplayPanel panel)
            {
                yield return panel;
            }

            foreach (BitmapDisplayPanel nested in PanelsIn(child))
            {
                yield return nested;
            }
        }
    }

    private static Form[] DemoForms()
    {
        // OpenForms belongs to the main UI thread; enumerating it from here can race a form opening or closing.
        try
        {
            return Application.OpenForms.Cast<Form>()
                .Where(form => form is not FormDisplayOptions && form.IsHandleCreated && !form.IsDisposed)
                .ToArray();
        }
        catch (InvalidOperationException)
        {
            return [];
        }
    }

    private static T? OnFormThread<T>(Form form, Func<T> func)
    {
        try
        {
            return (T)form.Invoke(func);
        }
        catch (Exception exception) when (exception is ObjectDisposedException or InvalidOperationException)
        {
            return default;
        }
    }
}
