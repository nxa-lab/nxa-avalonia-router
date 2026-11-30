using Avalonia.Controls;
using Avalonia.Interactivity;
using Nxa.Avalonia.Router;
using Playground.Xaml;
namespace Playground.Xaml;
public partial class MainWindow : Window
{
    private readonly Router _router = new()
    {
        Routes =
        [
            new("/home", () => new HomePage()),
            new("/settings", () => new SettingsPage())
        ]
    };

    public MainWindow()
    {
        InitializeComponent();

        MainRouter.Router=_router;
    }

    private void OnHomeClick(object? sender, RoutedEventArgs e)
        => _router.NavigateTo("/home");

    private void OnSettingsClick(object? sender, RoutedEventArgs e)
        => _router.NavigateTo("/settings");
}