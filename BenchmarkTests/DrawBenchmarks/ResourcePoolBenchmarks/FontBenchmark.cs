using System.Drawing;
using BenchmarkDotNet.Attributes;
using CDS.ImageDisplay.WinForms.Overlays;

namespace BenchmarkTests.DrawBenchmarks.ResourcePoolBenchmarks;

/// <summary>
/// Benchmarks for comparing direct <see cref="Font"/> creation/disposal
/// against retrieval from <see cref="DrawingToolsPool"/>.
/// </summary>
[MemoryDiagnoser]
public class FontBenchmark
{
    private readonly FontSpec _fontSpec = new()
    {
        FontName = "Arial",
        FontSize = 12,
    };

    /// <summary>
    /// Satisfies <see cref="DrawingToolsPool.EnsureOnUIThread"/>; global setup runs on the benchmark thread.
    /// </summary>
    [GlobalSetup]
    public void InstallUISynchronizationContext() =>
        SynchronizationContext.SetSynchronizationContext(new System.Windows.Forms.WindowsFormsSynchronizationContext());

    /// <summary>
    /// Baseline: creates a new <see cref="Font"/> and immediately disposes it.
    /// </summary>
    [Benchmark(Baseline = true)]
    public void CreateAndDisposeFont()
    {
        using var font = new Font(_fontSpec.FontName, _fontSpec.FontSize);
    }

    /// <summary>
    /// Retrieves a pooled <see cref="Font"/> from <see cref="DrawingToolsPool"/>.
    /// </summary>
    [Benchmark]
    public void AccessFontFromResourcePool()
    {
        Font font = DrawingToolsPool.GetFont(_fontSpec);
    }
}
