using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Nxa.Avalonia.Router;

namespace Playground.Browser;

public class DashboardPage : UserControl
{
    public DashboardPage(Router router)
    {
        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 10,
            Children =
            {
                Ui.Heading("Dashboard layout"),
                Ui.Body("This layout stays alive while the nested route changes."),
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    Children =
                    {
                        Ui.Button("Profile", () => router.NavigateTo("/dashboard/profile")),
                        Ui.Button("Settings", () => router.NavigateTo("/dashboard/settings"))
                    }
                },
                new Border
                {
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Gray,
                    Padding = new Thickness(16),
                    Child = new RouterOutlet()
                }
            }
        };
    }
}
