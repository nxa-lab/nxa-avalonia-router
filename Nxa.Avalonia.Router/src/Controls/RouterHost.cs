using Avalonia.Controls;
using Avalonia.LogicalTree;
using Nxa.Avalonia.Provider;

namespace Nxa.Avalonia.Router;

public class RouterHost : ContentControl
{
    private Router? _parent;
    private Router? _router;

    public Router Router
    {
        get => _router!;
        set
        {
            if (_router == value)
                return;

            if (_router != null)
                _router.NavigationChanged -= OnNavigationChanged;

            _router = value;

            if (_router != null)
            {
                _router.NavigationChanged += OnNavigationChanged;
            }
        }
    }

    public RouterHost()
    {
    }

    private void OnNavigationChanged(RouteMatch match)
    {
        Content = match.Route.PageFactory(match.Context);
    }

    protected override void OnAttachedToLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);

        _parent = this.TryFetchProvidedValue<Router>();

        _parent?.RegisterChild(Router);

        if (_parent == null && Router.CurrentRoute == null)
            Router.NavigateTo(Router.InitialRoute);
    }

    protected override void OnDetachedFromLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        _parent?.UnregisterChildRoute(Router);
        _parent = null;

        base.OnDetachedFromLogicalTree(e);
    }
}