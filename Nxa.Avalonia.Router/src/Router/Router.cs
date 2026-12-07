namespace Nxa.Avalonia.Router;

public sealed class Router
{
    public string InitialRoute { get; set; } = "/";

    public string? CurrentRoute { get; private set; }

    public List<Route> Routes { get; set; } = [];

    public event Action<RouteMatch>? NavigationChanged;

    private Router? Root { get; set; }

    private List<Router> Children { get; set; } = [];
    private RouterOutlet? _outlet;

    internal RouterOutlet? Outlet => _outlet;

    internal event Action<RouterOutlet?>? OutletChanged;


    public void Map(Route route)
    {
        Routes.Add(route);
    }

    internal void RegisterChild(Router child)
    {
        if (!Children.Contains(child))
            Children.Add(child);
    }

    internal void UnregisterChildRoute(Router child)
    {
        Children.Remove(child);
    }
    internal void RegisterOutlet(RouterOutlet outlet)
    {
        if (_outlet == outlet)
            return;

        if (_outlet != null)
            throw new InvalidOperationException(
                "A Router can only have one RouterOutlet.");

        _outlet = outlet;
        OutletChanged?.Invoke(outlet);
    }

    internal void UnregisterOutlet(RouterOutlet outlet)
    {
        if (_outlet != outlet)
            return;

        _outlet = null;
        OutletChanged?.Invoke(null);
    }
    private static string[] PathToSegments(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || path == "/")
            return [];

        return path.Trim('/')
            .Split('/', StringSplitOptions.RemoveEmptyEntries);
    }

    public RouteMatch? MatchRoute(string path, object? data = null)
    {
        var destination = PathToSegments(path);

        RouteMatch? bestMatch = null;

        foreach (var route in Routes)
        {
            var pattern = PathToSegments(route.Path);

            if (pattern.Length > destination.Length)
                continue;

            var parameters = new Dictionary<string, string>();
            var matches = true;

            for (int i = 0; i < pattern.Length; i++)
            {
                var current = pattern[i];
                var target = destination[i];

                if (current.StartsWith('{') && current.EndsWith('}'))
                {
                    var name = current[1..^1];

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        matches = false;
                        break;
                    }

                    parameters[name] = Uri.UnescapeDataString(target);
                    continue;
                }

                if (!string.Equals(current, target, StringComparison.OrdinalIgnoreCase))
                {
                    matches = false;
                    break;
                }
            }

            if (!matches)
                continue;

            if (bestMatch != null &&
                bestMatch.Context.FullPath.Length >= route.Path.Length)
                continue;

            var remaining = destination.Skip(pattern.Length).ToArray();

            bestMatch = new RouteMatch
            {
                Route = route,
                RemainingPath = remaining.Length == 0
                    ? "/"
                    : "/" + string.Join("/", remaining),

                Context = new Route.Context
                {
                    Parameters = parameters,
                    Data = data,
                    FullPath = path
                }
            };
        }

        return bestMatch;
    }

    public bool NavigateTo(string url, object? data = null)
    {
        var match = MatchRoute(url, data);

        if (match == null)
            return false;

        if (match.Route.NavigationGuard != null)
        {
            var redirect = match.Route.NavigationGuard();

            if (redirect != null)
                return NavigateTo(redirect, data);
        }

        CurrentRoute = url;

        NavigationChanged?.Invoke(match);

        return true;
    }
}