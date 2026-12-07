using Nxa.Avalonia.Router;

public partial class WrapperPage(string id) : ViewBase()
{
    private Router nestedRoute = new()
    {
        Routes =
        [
            new Route()
            {
                Path = "/path-1",
                PageFactory = ctx => new DrawerPage()
            },
            new Route()
            {
                Path = "/path-2",
                PageFactory = ctx => new TabbedPage()
            }
        ]
    };

    protected override object Build()
    {
        return new StackPanel().Children([
            new TextBlock().Text($"Wrapper ID: {id}"),

            new StackPanel().Children([
                new Button()
                    .Content("Path 1")
                    .OnClick(_ => nestedRoute.NavigateTo("/path-1")),

                new Button()
                    .Content("Path 2")
                    .OnClick(_ => nestedRoute.NavigateTo("/path-2"))
            ]),

            new RouterHost()
            {
                Router = nestedRoute
            }
        ]);
    }
}