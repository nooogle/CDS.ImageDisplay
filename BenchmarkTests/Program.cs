using BenchmarkDotNet.Running;
using CDS.ImageDisplay.WinForms.Utils;

namespace BenchmarkTests;


internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(SystemInfo.Get());

        Console.Write("Press any key to start > ");
        Console.ReadKey();
        Console.WriteLine();

        // Run all benchmarks in the assembly
        var switcher = new BenchmarkSwitcher(
        [
            typeof(DrawBenchmarks.ResourcePoolBenchmarks.PenBenchmark),
            typeof(DrawBenchmarks.ResourcePoolBenchmarks.BrushBenchmark),
            typeof(DrawBenchmarks.ResourcePoolBenchmarks.FontBenchmark),
            typeof(DrawBenchmarks.ImagePaintBenchmarks.ImagePaintBenchmark)
        ]);
        switcher.Run(args);
    }
}
