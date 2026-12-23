using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Nxa.Avalonia.Router;

namespace Playground.Xaml;

public partial class MainWindow : Window
{
    private readonly Router _router = new()
    {
        InitialRoute = "/home",
        Routes =
        [
            new()
            {
                Path = "/home",
                PageFactory = _ => new HomePage()
            },
            new()
            {
                Path = "/settings",
                PageFactory = _ => new SettingsPage()
            }
        ]
    };

    private readonly IDisposable? _activation;

    public MainWindow()
    {
        InitializeComponent();

        MainRouter.Router = _router;

        _router.UrlChanged += OnUrlChanged;

        if (Application.Current is { } application)
        {
            _activation = RouterUrlActivation.Attach(
                application,
                url => _router.NavigateToUrl(url));
        }

        var args = (Application.Current?.ApplicationLifetime
            as IClassicDesktopStyleApplicationLifetime)?.Args;

        var launchUrl = RouterUrlActivation.FromArgs(args);

        if (launchUrl != null)
            _router.NavigateToUrl(launchUrl);
    }

    private void OnUrlChanged(string path) => UrlBox.Text = path;

    private void OnHomeClick(object? sender, RoutedEventArgs e)
        => _router.NavigateTo("/home");

    private void OnSettingsClick(object? sender, RoutedEventArgs e)
        => _router.NavigateTo("/settings");

    private void OnGoClick(object? sender, RoutedEventArgs e)
        => NavigateToBoxUrl();

    private void OnUrlKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            NavigateToBoxUrl();
    }

    private void NavigateToBoxUrl()
    {
        var url = UrlBox.Text;

        if (string.IsNullOrWhiteSpace(url))
            return;

        if (!_router.NavigateToUrl(url))
            UrlBox.Text = _router.CurrentFullPath;
    }

    protected override void OnClosed(EventArgs e)
    {
        _activation?.Dispose();
        base.OnClosed(e);
    }
}
