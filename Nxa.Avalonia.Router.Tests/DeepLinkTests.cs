using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Xunit;

namespace Nxa.Avalonia.Router.Tests;

public class DeepLinkTests
{
    [AvaloniaFact]
    public void Router_CanBeAssignedAfterHostIsAttached()
    {
        var host = new RouterHost();
        var window = new Window { Content = host };

        // XAML declares the host first and the router is assigned in code behind.
        window.Show();

        var router = new Router
        {
            InitialRoute = "/home",
            Routes =
            [
                new Route
                {
                    Path = "/home",
                    PageFactory = _ => new TextBlock { Text = "home" }
                }
            ]
        };

        host.Router = router;

        var page = Assert.IsType<TextBlock>(host.Content);
        Assert.Equal("home", page.Text);
    }

    [AvaloniaFact]
    public void Router_PreNavigatedBeforeAssign_RendersPage()
    {
        var router = new Router
        {
            Routes =
            [
                new Route
                {
                    Path = "/home",
                    PageFactory = _ => new TextBlock { Text = "home" }
                }
            ]
        };

        // Deep link handled before the host exists (for example in App startup).
        router.NavigateToUrl("nxa://home");

        var host = new RouterHost { Router = router };
        var window = new Window { Content = host };
        window.Show();

        var page = Assert.IsType<TextBlock>(host.Content);
        Assert.Equal("home", page.Text);
    }

    [AvaloniaFact]
    public void NavigateToUrl_ShowsMatchingPage()
    {
        var router = new Router
        {
            InitialRoute = "/home",
            Routes =
            [
                new Route
                {
                    Path = "/home",
                    PageFactory = _ => new TextBlock { Text = "home" }
                },
                new Route
                {
                    Path = "/settings",
                    PageFactory = _ => new TextBlock { Text = "settings" }
                }
            ]
        };

        var host = new RouterHost { Router = router };
        var window = new Window { Content = host };

        // Same order as the playground: URL first, window shown afterwards.
        router.NavigateToUrl("nxa://settings");
        window.Show();

        var page = Assert.IsType<TextBlock>(host.Content);
        Assert.Equal("settings", page.Text);
    }

    [AvaloniaFact]
    public void NavigateToUrl_ShowsNestedPage()
    {
        var outlet = new RouterOutlet();

        var router = new Router
        {
            Routes =
            [
                new Route
                {
                    Path = "/dashboard",
                    PageFactory = _ => new StackPanel { Children = { outlet } },
                    Children =
                    [
                        new Route
                        {
                            Path = "/profile",
                            PageFactory = _ => new TextBlock { Text = "profile" }
                        }
                    ]
                }
            ]
        };

        var host = new RouterHost { Router = router };
        var window = new Window { Content = host };

        router.NavigateToUrl("nxa://dashboard/profile");
        window.Show();

        var childHost = Assert.IsType<RouterHost>(outlet.Content);
        var page = Assert.IsType<TextBlock>(childHost.Content);

        Assert.Equal("profile", page.Text);
        Assert.Equal("/dashboard/profile", router.CurrentFullPath);
    }

    [AvaloniaFact]
    public void NavigateToUrl_AfterShow_UpdatesPage()
    {
        var router = new Router
        {
            Routes =
            [
                new Route
                {
                    Path = "/home",
                    PageFactory = _ => new TextBlock { Text = "home" }
                },
                new Route
                {
                    Path = "/settings",
                    PageFactory = _ => new TextBlock { Text = "settings" }
                }
            ]
        };

        var host = new RouterHost { Router = router };
        var window = new Window { Content = host };

        window.Show();

        router.NavigateToUrl("nxa://settings");

        var page = Assert.IsType<TextBlock>(host.Content);
        Assert.Equal("settings", page.Text);
    }
}
