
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

    /// <summary>
    /// Raised at the root router whenever the active path of the router
    /// hierarchy changes. The value is the full path from the root.
    /// </summary>
    public event Action<string>? UrlChanged;

    internal Router? Parent { get; set; }

    internal Router? ActiveChild { get; set; }

    /// <summary>
    /// The absolute path prefix of this router inside its parent hierarchy.
    /// The root router has an empty base path.
    /// </summary>
    internal string BasePath { get; set; } = "";

    /// <summary>
    /// The full path of the deepest active router in the hierarchy.
    /// </summary>
    public string CurrentFullPath
    {
        get
        {
            var router = this;

            while (router.ActiveChild is { } child)
                router = child;

            return RouterUrl.Combine(
                router.BasePath,
                router.CurrentRoute ?? router.InitialRoute);
        }
    }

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
        var clean = RouterUrl.ToPath(path);

        if (clean == "/")
            return [];

        return clean.Trim('/')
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
                RemainingPath = BuildRemainingPath(remaining, fullPath),

                Context = CreateContext(router, parameters, data, fullPath)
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
        var bestPatternLength = -1;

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

            // Prefer the most specific route regardless of registration order.
            if (pattern.Length <= bestPatternLength)
                continue;

            bestPatternLength = pattern.Length;

            var remaining = destination.Skip(pattern.Length).ToArray();

            bestMatch = new RouteMatch
            {
                Route = route,
                RemainingPath = BuildRemainingPath(remaining, path),

                Context = CreateContext(this, parameters, data, path)
            };
        }

        return bestMatch;
    }

    public bool NavigateTo(string url, object? data = null)
    {
        var match = MatchRoute(url, data);

        // A leaf route only matches the whole path.
        // Routes with children consume the remainder through a RouterOutlet.
        if (match == null ||
            (match.Route.Children.Count == 0 && match.RemainingPath != "/"))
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

        RaiseUrlChanged();

        return true;
    }

    /// <summary>
    /// Navigates to an application or web URL.
    /// <c>nxa://home/settings?tab=1</c> is routed as <c>/home/settings?tab=1</c>.
    /// </summary>
    public bool NavigateToUrl(string url, object? data = null)
        => NavigateTo(RouterUrl.ToPathAndQuery(url), data);

    private void RaiseUrlChanged()
    {
        var root = this;

        while (root.Parent is { } parent)
            root = parent;

        root.UrlChanged?.Invoke(root.CurrentFullPath);
    }

    private static string BuildRemainingPath(string[] remaining, string fullPath)
    {
        if (remaining.Length == 0)
            return "/";

        var path = "/" + string.Join("/", remaining);
        var parts = RouterUrl.Parse(fullPath);

        if (!string.IsNullOrEmpty(parts.Query))
            path += "?" + parts.Query;

        if (!string.IsNullOrEmpty(parts.Fragment))
            path += "#" + parts.Fragment;

        return path;
    }

    private static Route.Context CreateContext(
        Router router,
        Dictionary<string, string> parameters,
        object? data,
        string fullPath)
    {
        var parts = RouterUrl.Parse(fullPath);

        return new Route.Context
        {
            Router = router,
            Parameters = parameters,
            Query = RouterUrl.ParseQuery(parts.Query),
            Fragment = parts.Fragment,
            Data = data,
            FullPath = fullPath
        };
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
