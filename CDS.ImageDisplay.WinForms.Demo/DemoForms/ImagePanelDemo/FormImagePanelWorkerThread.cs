using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CDS.ImageDisplay.WinForms.ImagePanels;
using CDS.ImageDisplay.WinForms.Overlays;

namespace CDS.ImageDisplay.WinForms.Demo.DemoForms.ImagePanelDemo;

/// <summary>
/// Driving an ImagePanel from a worker thread: a simulated camera produces frames, a "detector"
/// finds a bright target in each one, and the frame, overlays, text panel and status bar are all
/// updated from the worker. No Invoke or BeginInvoke is needed in the calling code.
/// </summary>
/// <remarks>
/// Stop and close wait for the worker by blocking the UI thread. That is safe because no panel
/// member blocks on the UI thread — including <see cref="ImagePanel.FitToWindow"/>, which the
/// worker calls on request.
/// </remarks>
internal sealed partial class FormImagePanelWorkerThread : Form
{
    private CancellationTokenSource? _cancellation;
    private Task? _worker;
    private volatile bool _fitRequested;

    public FormImagePanelWorkerThread()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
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

        _cancellation.Dispose();
        _cancellation = null;
        _worker = null;
        buttonStartStop.Text = "Start";
    }

    private void ButtonStartStop_Click(object sender, EventArgs e)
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

    private void ButtonFitFromWorker_Click(object sender, EventArgs e) => _fitRequested = true;

    private void FormImagePanelWorkerThread_FormClosing(object? sender, FormClosingEventArgs e) => Stop();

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

            // Display. SetImage copies the pixels, so the frame is safe to overwrite on the next pass.
            imagePanel.SetImage(frame);

            // One update per frame: the panel never paints a half-replaced set of results.
            using (imagePanel.Overlays.BeginUpdate())
            {
                imagePanel.Overlays.Clear();
                imagePanel.Overlays.AddCircle(found, radius: 25f, lineColor: Color.Lime, lineWidth: 2f);
                imagePanel.Overlays.AddCrosshair(found, length: 40f, centreGap: 28f, lineColor: Color.Lime, lineWidth: 2f);

                ImagePanelTextPanel text = imagePanel.Overlays.TextPanel;
                text.AddText($"Frame {frameNumber}", TextPanelStdMsgTypes.Title);
                text.AddText($"{1000.0 / Math.Max(frameMs, 1):0} fps");
                text.AddText($"Processing {processMs:0.0} ms");
                text.AddText($"Target at {found.X:0}, {found.Y:0}", TextPanelStdMsgTypes.Success);
            }

            imagePanel.StatusBar.SetField("Frame", frameNumber.ToString());

            if (_fitRequested)
            {
                _fitRequested = false;
                imagePanel.FitToWindow();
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
