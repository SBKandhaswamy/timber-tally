using Avalonia;
using Avalonia.ReactiveUI;

namespace WoodCalculator;

internal static class Program
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}
