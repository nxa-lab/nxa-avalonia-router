using Xunit;

namespace Nxa.Avalonia.Router.Tests;

public class RouterTests
{
    [Fact]
    public void MatchRoute_ExposesParametersQueryAndFragment()
    {
        var router = new Router
        {
            Routes =
            [
                new Route { Path = "/users/{id}" }
            ]
        };

        var match = router.MatchRoute("/users/42?tab=1#top");

        Assert.NotNull(match);
        Assert.Equal("42", match.Context.Parameters["id"]);
        Assert.Equal("1", match.Context.Query["tab"]);
        Assert.Equal("top", match.Context.Fragment);
    }

    [Fact]
    public void MatchRoute_PrefersMostSpecificRoute()
    {
        var router = new Router
        {
            Routes =
            [
                new Route { Path = "/" },
                new Route { Path = "/home" }
            ]
        };

        var match = router.MatchRoute("/home");

        Assert.NotNull(match);
        Assert.Equal("/home", match.Route.Path);
    }

    [Fact]
    public void MatchRoute_KeepsQueryInRemainingPath()
    {
        var router = new Router
        {
            Routes =
            [
                new Route
                {
                    Path = "/dashboard",
                    Children = [new Route { Path = "/profile" }]
                }
            ]
        };

        var match = router.MatchRoute("/dashboard/profile?tab=1");

        Assert.NotNull(match);
        Assert.Equal("/profile?tab=1", match.RemainingPath);
    }

    [Fact]
    public void NavigateToUrl_RoutesCustomScheme()
    {
        var router = new Router
        {
            Routes =
            [
                new Route { Path = "/home" },
                new Route { Path = "/home/settings" }
            ]
        };

        var navigated = router.NavigateToUrl("nxa://home/settings?tab=1");

        Assert.True(navigated);
        Assert.Equal("/home/settings?tab=1", router.CurrentRoute);
    }

    [Fact]
    public void CurrentFullPath_ComposesNestedRouters()
    {
        var root = new Router();
        var child = new Router { BasePath = "/dashboard", Parent = root };
        var grandChild = new Router { BasePath = "/dashboard/profile", Parent = child };

        root.ActiveChild = child;
        child.ActiveChild = grandChild;

        grandChild.Routes = [new Route { Path = "/details" }];
        grandChild.NavigateTo("/details?x=1");

        Assert.Equal("/dashboard/profile/details?x=1", root.CurrentFullPath);
    }

    [Fact]
    public void UrlChanged_BubblesToRoot()
    {
        var root = new Router();
        var child = new Router
        {
            BasePath = "/dashboard",
            Parent = root,
            Routes = [new Route { Path = "/profile" }]
        };

        root.ActiveChild = child;

        string? changed = null;
        root.UrlChanged += path => changed = path;

        child.NavigateTo("/profile");

        Assert.Equal("/dashboard/profile", changed);
    }
}
