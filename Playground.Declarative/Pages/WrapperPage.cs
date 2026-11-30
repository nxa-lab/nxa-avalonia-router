
using Nxa.Avalonia.Router;

public partial class WrapperPage() : ViewBase()
{
    private Router nestedRoute = new()
    {
        Routes =
        {
            new Route("/path-1",()=>new DrawerPage()),
            new Route("/path-2",()=>new TabbedPage())
        },
    };
    protected override object Build()
    {
        return new RouterHost(nestedRoute);
    }
}