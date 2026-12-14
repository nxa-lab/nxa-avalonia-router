using Avalonia.Controls;
using Nxa.Avalonia.Router;

public partial class HostView : ViewBase
{
    private readonly Router router = new()
    {
        InitialRoute = "/A/B/C",
        Routes =
        [
            new Route
            {
                Path = "/Home",
                PageFactory = _ => new HomePage()
            },
            new Route
            {
                Path = "/A",
                PageFactory = _ => CreateLayout("Layout A"),
                Children =
                [
                    new Route
                    {
                        Path = "/B",
                        PageFactory = _ => CreateLayout("Layout B"),
                        Children =
                        [
                            new Route
                            {
                                Path = "/C",
                                PageFactory = _ => CreatePage("Page C")
                            },
                            new Route
                            {
                                Path = "/D",
                                PageFactory = _ => CreatePage("Page D")
                            },
                            new Route
                            {
                                Path = "/Item/{id}",
                                PageFactory = (ctx) => CreatePage($"Page {ctx.Parameters["id"]}")
                            }
                        ]
                    }
                ]
            }
        ]
    };

    protected override object Build()
    {
        return new DrawerPage()
            .Drawer(
                new StackPanel().Children([
                    new Button()
                        .Content("Go Back")
                        .OnClick(_ => router.GoBack()),
                    new Button()
                        .Content("Home")
                        .OnClick(_ => router.NavigateTo("/Home")),

                    new Button()
                        .Content("Page C")
                        .OnClick(_ => router.NavigateTo("/A/B/C")),

                    new Button()
                        .Content("Page D")
                        .OnClick(_ => router.NavigateTo("/A/B/D")),

                    new Button()
                        .Content("Item 42")
                        .OnClick(_ => router.NavigateTo("/A/B/Item/42"))
                ])
            )
            .Content(
                new StackPanel().Children([
                    new TextBlock().Text("Router Test"),
                    new RouterHost { Router = router }
                ])
            );
    }
    private static Control CreateLayout(string title)
    {
        return new StackPanel().OnAttachedToLogicalTree(_ => Console.WriteLine($"Layout {title} Attached")).Children([
            new TextBlock().Text(title),
        new RouterOutlet()
        ]);
    }

    private static Control CreatePage(string title)
    {
        return new StackPanel().OnAttachedToLogicalTree(_ => Console.WriteLine($"Page {title} Attached")).Children([
            new TextBlock().Text(title)
        ]);
    }
}