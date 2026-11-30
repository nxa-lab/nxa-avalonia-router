using Avalonia.Controls;

namespace Nxa.Avalonia.Router;

public sealed class Router
{
    public string? CurrentRoute { get; private set; }
    public List<Route> Routes { get; set; } = new();
    public event Action<Control>? NavigationChanged;

    public void Map(
        string path,
        Func<Control> pageFactory,
        Func<bool>? canNavigate = null)
    {
        Routes.Add(new Route(path,pageFactory,canNavigate));
    }
    internal void RegisterChild(Router child)
    {
        this.Children.Add(child);
    }
    internal void UnregisterChildRoute(Router child)
    {
        this.Children.Remove(child);
    }
    public bool NavigateTo(string url)
    {
        var match = Routes
            .Where(x => url == x.Path ||
                        url.StartsWith(x.Path.TrimEnd('/') + "/"))
            .OrderByDescending(x => x.Path.Length)
            .FirstOrDefault();

        if (match == null)
            return false;

        if (match.CanNavigate?.Invoke() == false)
            return false;

        var remainingPath = url[match.Path.Length..].TrimStart('/');
        CurrentRoute = match.Path;
        NavigationChanged?.Invoke(match.PageFactory());

        return true;
    }
    private Router? Root {get;set;}
    private List<Router> Children { get; set; } = new();
}