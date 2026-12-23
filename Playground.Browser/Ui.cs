using System;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Playground.Browser;

internal static class Ui
{
    public static TextBlock Heading(string text) => new()
    {
        Text = text,
        FontSize = 26,
        FontWeight = FontWeight.Bold
    };

    public static TextBlock Body(string text) => new()
    {
        Text = text,
        TextWrapping = TextWrapping.Wrap
    };

    public static Button Button(string text, Action action)
    {
        var button = new Button
        {
            Content = text,
            HorizontalAlignment = HorizontalAlignment.Left
        };

        button.Click += (_, _) => action();

        return button;
    }
}
