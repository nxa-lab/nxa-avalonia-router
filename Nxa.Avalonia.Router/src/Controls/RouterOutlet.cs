using Avalonia.Controls;

namespace Nxa.Avalonia.Router;

public class RouterOutlet : ContentControl
{
    internal Router? Router { get; private set; }

    internal void AttachRouter(Router? router)
    {
        Router = router;
    }
}