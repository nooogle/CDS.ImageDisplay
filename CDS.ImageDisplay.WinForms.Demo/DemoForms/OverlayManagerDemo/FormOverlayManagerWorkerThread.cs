using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.Overlays;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.OverlayManagerDemo;

/// <summary>
/// Two <see cref="OverlayManager"/> layers on one panel, driven from a worker thread. A simulated
/// camera produces frames and a "detector" finds a bright target in each one. The search region
/// layer is set once; the results layer is replaced every frame, from the worker, without touching
/// the other layer. No Invoke or BeginInvoke is needed in the calling code.
/// </summary>
/// <remarks>
/// Stop and close wait for the worker by blocking the UI thread. That is safe because neither
/// <see cref="BitmapDisplay.BitmapDisplayPanel.SetImage(Bitmap)"/> nor any overlay member blocks on
/// the UI thread.
/// </remarks>
internal sealed partial class FormOverlayManagerWorkerThread : Form
{
    private CancellationTokenSource? _cancellation;
    private Task? _worker;
    private RectangleF _searchRegion;

    public FormOverlayManagerWorkerThread()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        using Bitmap image = Properties.Resources.Thailand;
        _searchRegion = new RectangleF(
            image.Width * 0.05f,
            image.Height * 0.05f,
            image.Width * 0.9f,
            image.Height * 0.9f);

        annotationOverlays.AddRectangle(_searchRegion, lineColor: Color.Gold, lineWidth: 2f, lineStyle: DashStyle.Dash);
        annotationOverlays.AddText("Search region", new PointF(_searchRegion.X, _searchRegion.Y - 20), Color.Gold);

        Start();
    }

    private void Start()
    {
        _cancellation = new CancellationTokenSource();
        CancellationToken token = _cancellation.Token;
        _worker = Task.Run(() => RunCamera(token), token);
        buttonStartStop.Text = "Stop";
    }

    private void Stop()
    {
        if (_worker is null || _cancellation is null)
        {
            return;
        }

        _cancellation.Cancel();

        try
        {
            _worker.Wait();
        }
        catch (AggregateException ex) when (ex.InnerException is OperationCanceledException)
        {
        }
        catch (AggregateException ex)
        {
            MessageBox.Show(this, ex.InnerException?.Message ?? ex.Message, "Worker failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _cancellation.Dispose();
            _cancellation = null;
            _worker = null;
            buttonStartStop.Text = "Start";
        }
    }

    private void ButtonStartStop_Click(object? sender, EventArgs e)
    {
        if (_worker is null)
        {
            Start();
        }
        else
        {
            Stop();
        }
    }

    private void CheckBoxAnnotations_CheckedChanged(object? sender, EventArgs e) =>
        annotationOverlays.Enabled = checkBoxAnnotations.Checked;

    private void CheckBoxResults_CheckedChanged(object? sender, EventArgs e) =>
        resultOverlays.Enabled = checkBoxResults.Checked;

    private void FormOverlayManagerWorkerThread_FormClosing(object? sender, FormClosingEventArgs e) => Stop();

    private void RunCamera(CancellationToken token)
    {
        using Bitmap background = CreateBackground();
        using var frame = new Bitmap(background.Width, background.Height, PixelFormat.Format24bppRgb);

        var frameTimer = Stopwatch.StartNew();
        long frameNumber = 0;

        while (!token.IsCancellationRequested)
        {
            double frameMs = frameTimer.Elapsed.TotalMilliseconds;
            frameTimer.Restart();
            frameNumber++;

            // "Acquire": the background with a bright target moving along a Lissajous path.
            double t = frameNumber / 30.0;
            var target = new PointF(
                (float)((background.Width / 2.0) + (background.Width * 0.4 * Math.Sin(t * 1.3))),
                (float)((background.Height / 2.0) + (background.Height * 0.4 * Math.Sin(t * 2.1))));

            using (Graphics graphics = Graphics.FromImage(frame))
            {
                graphics.DrawImageUnscaled(background, 0, 0);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillEllipse(Brushes.White, target.X - 12, target.Y - 12, 24, 24);
            }

            // "Process": find the centre of the bright pixels.
            var processTimer = Stopwatch.StartNew();
            PointF found = FindBrightCentroid(frame);
            double processMs = processTimer.Elapsed.TotalMilliseconds;
            bool inRegion = _searchRegion.Contains(found);

            // SetImage copies the pixels, so the frame is safe to overwrite on the next pass.
            bitmapDisplayPanel.SetImage(frame);

            // One update per frame: the panel never paints a half-replaced set of results, and the
            // search region layer is untouched.
            using (resultOverlays.BeginUpdate())
            {
                resultOverlays.Clear();

                Color colour = inRegion ? Color.Lime : Color.Red;
                resultOverlays.AddCircle(found, radius: 25f, lineColor: colour, lineWidth: 2f);
                resultOverlays.AddCrosshair(found, length: 40f, centreGap: 28f, lineColor: colour, lineWidth: 2f);

                OverlayTextPanel text = resultOverlays.TextPanel;
                text.AddText($"Frame {frameNumber}", TextPanelStdMsgTypes.Title);
                text.AddText($"{1000.0 / Math.Max(frameMs, 1):0} fps");
                text.AddText($"Processing {processMs:0.0} ms");
                text.AddText(
                    $"Target at {found.X:0}, {found.Y:0}",
                    inRegion ? TextPanelStdMsgTypes.Success : TextPanelStdMsgTypes.Warning);
            }

            token.WaitHandle.WaitOne(33);
        }
    }

    private static PointF FindBrightCentroid(Bitmap frame)
    {
        var bounds = new Rectangle(Point.Empty, frame.Size);
        BitmapData data = frame.LockBits(bounds, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var bytes = new byte[data.Stride * frame.Height];
        Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
        frame.UnlockBits(data);

        long sumX = 0;
        long sumY = 0;
        long count = 0;

        for (int y = 0; y < frame.Height; y++)
        {
            for (int x = 0; x < frame.Width; x++)
            {
                int i = (y * data.Stride) + (x * 3);

                if (bytes[i] > 240 && bytes[i + 1] > 240 && bytes[i + 2] > 240)
                {
                    sumX += x;
                    sumY += y;
                    count++;
                }
            }
        }

        return count == 0 ? PointF.Empty : new PointF((float)sumX / count, (float)sumY / count);
    }

    private static Bitmap CreateBackground()
    {
        // Darkened so the target is reliably the brightest thing in the frame.
        using Bitmap colour = Properties.Resources.Thailand;
        var background = new Bitmap(colour.Width, colour.Height, PixelFormat.Format24bppRgb);

        using Graphics graphics = Graphics.FromImage(background);
        graphics.DrawImage(colour, new Rectangle(Point.Empty, colour.Size));
        using var shade = new SolidBrush(Color.FromArgb(128, Color.Black));
        graphics.FillRectangle(shade, 0, 0, colour.Width, colour.Height);

        return background;
    }
}
