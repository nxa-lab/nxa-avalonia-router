
using System;
using System.Collections.Generic;
using System.Linq;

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

    private IBackNavigationStrategy _backNavigationStrategy =
        new HistoryBackStrategy();

    public IBackNavigationStrategy BackNavigationStrategy
    {
        get => _backNavigationStrategy;
        set => _backNavigationStrategy = value
            ?? throw new ArgumentNullException(nameof(value));
    }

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

    public RouteMatch? FindParent(RouteMatch current)
    {
        ArgumentNullException.ThrowIfNull(current);

        var segments = PathToSegments(current.Context.FullPath);

        return FindParentRecursive(
            this,
            Routes,
            null,
            segments,
            current.Context.FullPath,
            current.Context.Data);
    }

    private static RouteMatch? FindParentRecursive(
        Router router,
        IEnumerable<Route> routes,
        RouteMatch? parent,
        string[] destination,
        string fullPath,
        object? data)
    {
        foreach (var route in routes)
        {
            var pattern = PathToSegments(route.Path);

            if (pattern.Length > destination.Length)
                continue;

            var parameters = new Dictionary<string, string>();
            var matches = true;

            for (int i = 0; i < pattern.Length; i++)
            {
                var segment = pattern[i];
                var target = destination[i];

                if (segment.StartsWith('{') && segment.EndsWith('}'))
                {
                    var name = segment[1..^1];

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        matches = false;
                        break;
                    }

                    parameters[name] = Uri.UnescapeDataString(target);
                }
                else if (!string.Equals(
                    segment,
                    target,
                    StringComparison.OrdinalIgnoreCase))
                {
                    matches = false;
                    break;
                }
            }

            if (!matches)
                continue;

            var remaining = destination.Skip(pattern.Length).ToArray();

            var match = new RouteMatch
            {
                Route = route,
                RemainingPath = remaining.Length == 0
                    ? "/"
                    : "/" + string.Join("/", remaining),

                Context = new Route.Context
                {
                    Router = router,
                    Parameters = parameters,
                    Data = data,
                    FullPath = fullPath
                }
            };

            if (remaining.Length == 0)
                return parent;

            var childMatch = FindParentRecursive(
                router,
                route.Children,
                match,
                remaining,
                fullPath,
                data);

            if (childMatch != null)
                return childMatch;

            return match;
        }

        return null;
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

                if (!string.Equals(
                    current,
                    target,
                    StringComparison.OrdinalIgnoreCase))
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
                    Router = this,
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

        BackNavigationStrategy.OnNavigate(match);

        NavigationChanged?.Invoke(match);

        return true;
    }

    public bool GoBack()
    {
        var current = CurrentRoute is null
            ? null
            : MatchRoute(CurrentRoute);

        if (current is null)
            return false;

        var previous = BackNavigationStrategy.GetBackRoute(current);

        if (previous is null)
            return false;

        return NavigateTo(
            previous.Context.FullPath,
            previous.Context.Data);
    }
}
