using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(Nxa.Avalonia.Router.Tests.TestAppBuilder))]

namespace Nxa.Avalonia.Router.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<Application>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions
            {
                UseHeadlessDrawing = true
            });
}
