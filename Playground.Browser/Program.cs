using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]

namespace Playground.Browser;

internal sealed partial class Program
{
    /// <summary>
    /// Path the app is hosted under, passed by main.js from document.baseURI.
    /// Empty when hosted at the site root.
    /// </summary>
    internal static string BasePath { get; private set; } = "";

    private static Task Main(string[] args)
    {
        if (args.Length > 0 && args[0].StartsWith('/'))
            BasePath = args[0].TrimEnd('/');

        return BuildAvaloniaApp()
            .WithInterFont()
            .StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}
