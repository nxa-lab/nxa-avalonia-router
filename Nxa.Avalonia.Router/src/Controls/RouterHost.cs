
using Avalonia.Controls;
using Avalonia.LogicalTree;

namespace Nxa.Avalonia.Router;

public class RouterHost : ContentControl
{
    private Router? _router;
    private RouterHost? _childHost;
    private Router? _childRouter;
    private RouterOutlet? _childOutlet;
    private bool _isAttached;
    private RouteMatch? _currentMatch;

    public Router Router
    {
        get => _router!;
        set
        {
            if (_router == value)
                return;

            if (_router != null)
                _router.NavigationChanged -= OnNavigationChanged;

            _router = value ?? throw new ArgumentNullException(nameof(value));
            _router.NavigationChanged += OnNavigationChanged;

            if (_router.CurrentRoute is { } currentRoute)
            {
                // The router navigated before it was assigned
                // (for example a deep link handled during startup).
                if (_router.MatchRoute(currentRoute) is { } match)
                    OnNavigationChanged(match);
            }
            else if (_isAttached)
            {
                _router.NavigateTo(_router.InitialRoute);
            }
        }
    }

    private static bool SameContext(
        Route.Context a,
        Route.Context b)
    {
        if (!Equals(a.Data, b.Data))
            return false;

        if (a.Parameters.Count != b.Parameters.Count)
            return false;

        if (a.Query.Count != b.Query.Count)
            return false;

        if (!string.Equals(a.Fragment, b.Fragment, StringComparison.Ordinal))
            return false;

        return a.Parameters.All(x =>
                   b.Parameters.TryGetValue(x.Key, out var value) &&
                   Equals(x.Value, value)) &&
               a.Query.All(x =>
                   b.Query.TryGetValue(x.Key, out var value) &&
                   Equals(x.Value, value));
    }

    private void OnNavigationChanged(RouteMatch match)
    {
        // Reuse the current page and child router when
        // the matched parent route and its context are unchanged.
        if (_currentMatch != null &&
            ReferenceEquals(_currentMatch.Route, match.Route) &&
            SameContext(_currentMatch.Context, match.Context))
        {
            if (_childRouter != null)
            {
                _childRouter.NavigateTo(match.RemainingPath);
                return;
            }

            if (match.Route.Children.Count == 0)
                return;
        }

        // Parent route changed: replace its child hierarchy.
        DisposeChildRouter();

        var page = match.Route.PageFactory(match.Context);

        _currentMatch = match;

        if (match.Route.Children.Count == 0)
        {
            Content = page;
            return;
        }

        var outlet = FindOutlet(page);

        if (outlet == null)
            throw new InvalidOperationException(
                $"Route '{match.Route.Path}' has children but its page has no RouterOutlet.");

        _childOutlet = outlet;

        var basePath = RouterUrl.Combine(
            _router!.BasePath,
            GetRelativeBasePath(match.Context.FullPath, match.RemainingPath));

        _childRouter = new Router
        {
            Routes = match.Route.Children,
            InitialRoute = match.RemainingPath,
            BasePath = basePath,
            Parent = _router
        };

        _router.ActiveChild = _childRouter;

        _childHost = new RouterHost
        {
            Router = _childRouter
        };

        outlet.AttachRouter(_childRouter);
        outlet.Content = _childHost;

        Content = page;

        if (_isAttached)
            _childRouter.NavigateTo(match.RemainingPath);
    }

    private static RouterOutlet? FindOutlet(Control control)
    {
        if (control is RouterOutlet outlet)
            return outlet;

        foreach (var child in control.GetLogicalChildren())
        {
            if (child is Control childControl)
            {
                var result = FindOutlet(childControl);

                if (result != null)
                    return result;
            }
        }

        return null;
    }

    private void DisposeChildRouter()
    {
        _childOutlet?.AttachRouter(null);
        _childOutlet?.Content = null;

        if (_router is { } router && router.ActiveChild == _childRouter)
            router.ActiveChild = null;

        if (_childRouter != null)
            _childRouter.Parent = null;

        _childOutlet = null;
        _childHost = null;
        _childRouter = null;
    }

    private static string GetRelativeBasePath(
        string fullPath,
        string remainingPath)
    {
        var full = RouterUrl.ToPath(fullPath);
        var remaining = RouterUrl.ToPath(remainingPath);

        if (remaining == "/")
            return full == "/" ? "" : full.TrimEnd('/');

        if (!full.EndsWith(remaining, StringComparison.OrdinalIgnoreCase))
            return "";

        return full[..^remaining.Length].TrimEnd('/');
    }

    protected override void OnAttachedToLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        _isAttached = true;
        base.OnAttachedToLogicalTree(e);

        // The router can be assigned after the host is attached
        // (for example when the host is declared in XAML).
        if (_router is { } router && router.CurrentRoute == null)
            router.NavigateTo(router.InitialRoute);
    }

    protected override void OnDetachedFromLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        base.OnDetachedFromLogicalTree(e);
    }
}
