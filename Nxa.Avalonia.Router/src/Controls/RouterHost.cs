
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

            if (_isAttached && _router.CurrentRoute == null)
                _router.NavigateTo(_router.InitialRoute);
        }
    }

    private void OnNavigationChanged(RouteMatch match)
    {
        DisposeChildRouter();

        var page = match.Route.PageFactory(match.Context);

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

        _childRouter = new Router
        {
            Routes = match.Route.Children,
            InitialRoute = match.RemainingPath
        };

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

        _childOutlet = null;
        _childHost = null;
        _childRouter = null;
    }

    protected override void OnAttachedToLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {

        _isAttached = true;
        base.OnAttachedToLogicalTree(e);

        if (Router.CurrentRoute == null)
            Router.NavigateTo(Router.InitialRoute);
    }

    protected override void OnDetachedFromLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        DisposeChildRouter();

        base.OnDetachedFromLogicalTree(e);
    }
}
