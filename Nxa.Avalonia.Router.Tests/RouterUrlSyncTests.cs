using Xunit;

namespace Nxa.Avalonia.Router.Tests;

public class RouterUrlSyncTests
{
    private sealed class FakeHistory : IRouteUrlHistory
    {
        public string Current { get; private set; } = "/";

        public List<string> Pushed { get; } = [];

        public List<string> Replaced { get; } = [];

        public event EventHandler<string>? PathChanged;

        public string GetCurrentPath() => Current;

        public void Push(string path)
        {
            Pushed.Add(path);
            Current = path;
        }

        public void Replace(string path)
        {
            Replaced.Add(path);
            Current = path;
        }

        public void MoveTo(string path)
        {
            Current = path;
            PathChanged?.Invoke(this, path);
        }
    }

    private static Router CreateRouter() => new()
    {
        Routes =
        [
            new Route { Path = "/" },
            new Route { Path = "/home" },
            new Route { Path = "/settings" }
        ]
    };

    [Fact]
    public void Pull_NavigatesToCurrentHistoryPath()
    {
        var router = CreateRouter();
        var history = new FakeHistory();

        history.MoveTo("/home");

        using var sync = new RouterUrlSync(router, history);

        sync.Pull();

        Assert.Equal("/home", router.CurrentRoute);
        Assert.Equal("/home", history.Current);
        Assert.Empty(history.Pushed);
    }

    [Fact]
    public void Pull_AtRoot_UsesDefaultPath()
    {
        var router = CreateRouter();
        var history = new FakeHistory();

        using var sync = new RouterUrlSync(router, history);

        sync.Pull("/home");

        Assert.Equal("/home", router.CurrentRoute);
        Assert.Equal("/home", history.Current);
    }

    [Fact]
    public void RouterNavigation_PushesHistory()
    {
        var router = CreateRouter();
        var history = new FakeHistory();

        using var sync = new RouterUrlSync(router, history);

        router.NavigateTo("/settings");

        Assert.Equal("/settings", history.Current);
        Assert.Equal(["/settings"], history.Pushed);
    }

    [Fact]
    public void HistoryChange_NavigatesRouterWithoutPushing()
    {
        var router = CreateRouter();
        var history = new FakeHistory();

        using var sync = new RouterUrlSync(router, history);

        router.NavigateTo("/settings");
        var pushes = history.Pushed.Count;

        history.MoveTo("/home");

        Assert.Equal("/home", router.CurrentRoute);
        Assert.Equal(pushes, history.Pushed.Count);
    }

    [Fact]
    public void Pull_UnknownPath_FallsBackToRootAndReplacesHistory()
    {
        var router = CreateRouter();
        var history = new FakeHistory();

        history.MoveTo("/missing");

        using var sync = new RouterUrlSync(router, history);

        sync.Pull();

        Assert.Equal("/", router.CurrentRoute);
        Assert.Equal("/", history.Current);
    }

    [Fact]
    public void Dispose_StopsSyncing()
    {
        var router = CreateRouter();
        var history = new FakeHistory();
        var sync = new RouterUrlSync(router, history);

        sync.Dispose();

        router.NavigateTo("/home");

        Assert.Empty(history.Pushed);
    }
}
