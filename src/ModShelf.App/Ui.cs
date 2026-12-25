using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using ModShelf.Core;

namespace ModShelf.App;

/// <summary>Small building blocks shared by all pages.</summary>
public static class Ui
{
    public static TextBlock Text(string text, double size = 14, bool muted = false, bool bold = false)
    {
        var block = new TextBlock
        {
            Text = text,
            FontSize = size,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 8),
            FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
        };
        block.SetResourceReference(TextBlock.ForegroundProperty, muted ? "MutedBrush" : "TextBrush");
        return block;
    }

    public static TextBlock Title(string key) => Text(Loc.T(key), 28, bold: true);
    public static TextBlock Heading(string key) => Text(Loc.T(key), 17, bold: true);

    public static Button Button(string label, Action onClick)
    {
        var button = new Button { Content = label, HorizontalAlignment = HorizontalAlignment.Left };
        button.SetResourceReference(FrameworkElement.StyleProperty, "FlatButton");
        button.Click += (_, _) => onClick();
        Effects.Hover(button, 1.04);
        return button;
    }

    public static Border Card(params UIElement[] children)
    {
        var stack = new StackPanel();
        foreach (var child in children) stack.Children.Add(child);
        var card = new Border
        {
            Child = stack,
            Padding = new Thickness(App.Settings.Compact ? 10 : 18),
            Margin = new Thickness(0, 0, 0, App.Settings.Compact ? 6 : 12),
            BorderThickness = new Thickness(1),
        };
        card.SetResourceReference(Border.BackgroundProperty, "SurfaceBrush");
        card.SetResourceReference(Border.BorderBrushProperty, "BorderLineBrush");
        card.SetResourceReference(Border.CornerRadiusProperty, "Radius");
        return card;
    }

    public static ScrollViewer Page(params UIElement[] children)
    {
        var stack = new StackPanel { Margin = new Thickness(28, 20, 28, 20), MaxWidth = 900, HorizontalAlignment = HorizontalAlignment.Left };
        foreach (var child in children) stack.Children.Add(child);
        return new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    /// <summary>Opens a link in the default browser, only after a click and only for https.</summary>
    public static void OpenLink(string url)
    {
        if (Catalog.IsSafeLink(url)) Shell(url);
    }

    /// <summary>Opens a documented page of the Windows Settings app.</summary>
    public static void OpenWindowsSettings(string page) => Shell("ms-settings:" + page);

    private static void Shell(string target)
    {
        try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception ex)
        {
            App.Log(ex);
            MessageBox.Show(Loc.T("Error.Open"), "ModShelf");
        }
    }
}
