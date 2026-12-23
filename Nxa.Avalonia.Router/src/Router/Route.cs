using Avalonia.Controls;

namespace Nxa.Avalonia.Router;

public sealed class Route
{
    public string Path { get; set; } = "/";

    public Func<Context, Control> PageFactory { get; set; }
        = _ => new ContentControl();

    public Func<string?>? NavigationGuard { get; set; }

    public List<Route> Children { get; set; } = [];

    public sealed class Context
    {
        public Router Router { get; set; }
        public Dictionary<string, string> Parameters { get; set; } = [];

        public Dictionary<string, string> Query { get; set; } = [];

        public string Fragment { get; set; } = "";

        public object? Data { get; set; }

        public string FullPath { get; set; } = "/";
    }
}