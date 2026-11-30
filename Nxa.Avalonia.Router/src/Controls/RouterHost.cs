using Avalonia.Controls;
using Nxa.Avalonia.Router;
using Nxa.Avalonia.Provider;
using Avalonia.LogicalTree;
public class RouterHost : ContentControl
{
    public Router Router { get; set; }

    public RouterHost(Router router)
    {
        this.Router = router;
        this.Router.NavigationChanged += (Control ctrl) => this.Content = ctrl;
    }
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        _parent = this.TryFetchProvidedValue<Router>();
        if (_parent != null)
        {
            _parent.RegisterChild(this.Router);
        }
    }
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        if (_parent != null)
        {
            _parent.UnregisterChildRoute(Router);
        }
    }
    private Router? _parent;
}