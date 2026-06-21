using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using WoodCalculator;

internal sealed partial class Program
{
    private static Task Main(string[] args) => BuildAvaloniaApp()
#if DEBUG
        .WithInterFont()
#else
        .WithInterFont()
#endif
        .StartBrowserAppAsync(
            "out",
            new BrowserPlatformOptions
            {
                PreferFileDialogPolyfill = true
            });

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}
