using Nxa.Avalonia.Router;

public partial class HostView() : ViewBase()
{
    private Router router = new Router()
    {
        Routes =
        [
            new()
            {
                Path = "/",
                PageFactory = ctx => new HomePage(),
            },
            new()
            {
                Path = "/Home",
                PageFactory = ctx => new HomePage(),
            },
            new Route()
            {
                Path = "/Wrapper/{id}",
                PageFactory = ctx => new WrapperPage(ctx.Parameters["id"])
            }
        ]
    };

    protected override object Build()
    {
        return new DrawerPage()
            .Drawer(
                new StackPanel().Children([
                    new Button()
                        .Content("Home Page")
                        .OnClick(_ => router.NavigateTo("/Home")),

                    new Button()
                        .Content("Nested-page-1")
                        .OnClick(_ => router.NavigateTo("/Wrapper/1")),

                    new Button()
                        .Content("Nested-page-2")
                        .OnClick(_ => router.NavigateTo("/Wrapper/2")),
                ])
            )
            .Content(
                new StackPanel().Children([
                    new TextBlock().Text("Host View"),

                    new RouterHost()
                    {
                        Router = router
                    }
                ])
            );
    }
}