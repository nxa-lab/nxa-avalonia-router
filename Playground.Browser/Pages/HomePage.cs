using Avalonia;
using Avalonia.Controls;
using Nxa.Avalonia.Router;

namespace Playground.Browser;

public class HomePage : UserControl
{
    public HomePage(Router router)
    {
        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 10,
            Children =
            {
                Ui.Heading("Home"),
                Ui.Body("The router path is mirrored in the browser address bar. " +
                        "Use the browser back and forward buttons to see the URL drive navigation."),
                Ui.Button("Open user 42", () => router.NavigateTo("/users/42?tab=info")),
                Ui.Button("Open nested route", () => router.NavigateTo("/dashboard/profile"))
            }
        };
    }
}
