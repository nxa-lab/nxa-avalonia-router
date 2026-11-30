using Avalonia.Controls;
using Avalonia.LogicalTree;
using Nxa.Avalonia.Provider;
using Nxa.Avalonia.Router;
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
            _router.NavigationChanged += OnNavigationChanged;
        }
    }

    public RouterHost()
    {
    }

    protected override void OnAttachedToLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);

        _parent = this.TryFetchProvidedValue<Router>();
        _parent?.RegisterChild(Router);
    }

    protected override void OnDetachedFromLogicalTree(
        LogicalTreeAttachmentEventArgs e)
    {
        _parent?.UnregisterChildRoute(Router);
        _parent = null;

        base.OnDetachedFromLogicalTree(e);
    }

    private void OnNavigationChanged(Control control)
    {
        Content = control;
    }
}