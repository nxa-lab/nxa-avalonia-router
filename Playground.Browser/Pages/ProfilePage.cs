using Avalonia;
using Avalonia.Controls;

namespace Playground.Browser;

public class ProfilePage : UserControl
{
    public ProfilePage()
    {
        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 10,
            Children =
            {
                Ui.Heading("Profile"),
                Ui.Body("Nested route: /dashboard/profile")
            }
        };
    }
}
