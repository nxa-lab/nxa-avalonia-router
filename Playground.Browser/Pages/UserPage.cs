using Avalonia;
using Avalonia.Controls;

namespace Playground.Browser;

public class UserPage : UserControl
{
    public UserPage(string id, string tab)
    {
        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 10,
            Children =
            {
                Ui.Heading($"User {id}"),
                Ui.Body($"Path parameter id = {id}"),
                Ui.Body($"Query parameter tab = {(string.IsNullOrEmpty(tab) ? "(none)" : tab)}")
            }
        };
    }
}
