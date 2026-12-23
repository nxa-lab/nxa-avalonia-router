using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Nxa.Avalonia.Router;

namespace Playground.Browser;

public class MainView : UserControl
{
    private readonly Router _router;
    private readonly BrowserRouteUrlHistory _history;
    private readonly RouterUrlSync _sync;

    public MainView(string? basePath = null)
    {
        _router = CreateRouter();
        _history = new BrowserRouteUrlHistory(basePath);
        _sync = new RouterUrlSync(_router, _history);

        var address = new TextBlock
        {
            Text = _router.CurrentFullPath,
            FontFamily = new FontFamily("monospace"),
            TextWrapping = TextWrapping.Wrap
        };

        _router.UrlChanged += path => address.Text = path;

        var nav = new StackPanel
        {
            Spacing = 6,
            Margin = new Thickness(12),
            Children =
            {
                new TextBlock
                {
                    Text = "Router",
                    FontSize = 20,
                    FontWeight = FontWeight.Bold
                },
                new TextBlock
                {
                    Text = "Address",
                    FontWeight = FontWeight.Bold
                },
                address,
                Ui.Button("Home", () => _router.NavigateTo("/")),
                Ui.Button("Dashboard", () => _router.NavigateTo("/dashboard")),
                Ui.Button("Profile", () => _router.NavigateTo("/dashboard/profile")),
                Ui.Button("Dashboard settings", () => _router.NavigateTo("/dashboard/settings")),
                Ui.Button("User 42", () => _router.NavigateTo("/users/42?tab=info"))
            }
        };

        var host = new RouterHost { Router = _router };
        Grid.SetColumn(host, 1);

        Content = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("240,*"),
            Children = { nav, host }
        };

        // Apply the URL the page was opened with (deep link or back/forward).
        _sync.Pull("/");
    }

    private Router CreateRouter() => new()
    {
        InitialRoute = "/",
        Routes =
        [
            new()
            {
                Path = "/",
                PageFactory = _ => new HomePage(_router)
            },
            new()
            {
                Path = "/dashboard",
                PageFactory = _ => new DashboardPage(_router),
                Children =
                [
                    new()
                    {
                        Path = "/",
                        PageFactory = _ => new ProfilePage()
                    },
                    new()
                    {
                        Path = "/profile",
                        PageFactory = _ => new ProfilePage()
                    },
                    new()
                    {
                        Path = "/settings",
                        PageFactory = _ => new DashboardSettingsPage()
                    }
                ]
            },
            new()
            {
                Path = "/users/{id}",
                PageFactory = context => new UserPage(
                    context.Parameters["id"],
                    context.Query.TryGetValue("tab", out var tab) ? tab : "")
            }
        ]
    };
}
