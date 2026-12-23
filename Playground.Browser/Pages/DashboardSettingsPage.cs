using Avalonia;
using Avalonia.Controls;

namespace Playground.Browser;

public class DashboardSettingsPage : UserControl
{
    public DashboardSettingsPage()
    {
        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 10,
            Children =
            {
                Ui.Heading("Dashboard settings"),
                Ui.Body("Nested route: /dashboard/settings")
            }
        };
    }
}
