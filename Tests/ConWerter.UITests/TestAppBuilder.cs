using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(ConWerter.UITests.TestAppBuilder))]

namespace ConWerter.UITests;

/// <summary>
/// Boots the real ConWerter application on Avalonia's headless platform so tests
/// exercise the actual XAML, bindings and view models without opening a window.
/// </summary>
public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<ConWerter.App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions
            {
                UseHeadlessDrawing = true,
            });
}
