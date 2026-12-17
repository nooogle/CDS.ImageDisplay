using System;
using System.Windows.Forms;

namespace CDS.ImageDisplay.WinForms.Demo;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    /// <param name="args">
    /// <c>--dpi-mode &lt;HighDpiMode&gt;</c> overrides the default <c>SystemAware</c> on .NET 5+,
    /// e.g. <c>--dpi-mode PerMonitorV2</c>. Ignored on .NET Framework.
    /// </param>
    [STAThread]
    private static void Main(string[] args)
    {
#if NET5_0_OR_GREATER
        Application.SetHighDpiMode(ParseHighDpiMode(args));
#endif
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var form = new FormTestLauncher();
        Application.Run(form);
    }

#if NET5_0_OR_GREATER
    private static HighDpiMode ParseHighDpiMode(string[] args)
    {
        int index = Array.FindIndex(args, arg => string.Equals(arg, "--dpi-mode", StringComparison.OrdinalIgnoreCase));

        return index >= 0
            && index + 1 < args.Length
            && Enum.TryParse(args[index + 1], ignoreCase: true, out HighDpiMode mode)
            ? mode
            : HighDpiMode.SystemAware;
    }
#endif
}
