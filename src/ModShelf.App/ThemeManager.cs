using System.Windows;
using System.Windows.Media;
using ModShelf.Core;

namespace ModShelf.App;

/// <summary>Turns the settings into colors and sizes. Changes apply instantly.</summary>
public static class ThemeManager
{
    public static void Apply(AppSettings s)
    {
        var app = Application.Current;
        var p = s.CurrentPalette();

        // Built-in Windows 11 Fluent styles of .NET (provides the Mica backdrop and control styles).
#pragma warning disable WPF0001
        app.ThemeMode = p.IsDark ? ThemeMode.Dark : ThemeMode.Light;
#pragma warning restore WPF0001

        var glass = p.Glass ? s.GlassOpacity : 1.0;
        app.Resources["BackgroundBrush"] = Brush(p.Background, glass);
        app.Resources["SurfaceBrush"] = Brush(p.Surface, p.Glass ? Math.Min(1.0, glass + 0.1) : 1.0);
        app.Resources["TextBrush"] = Brush(p.Text);
        app.Resources["MutedBrush"] = Brush(p.Text, 0.65);
        app.Resources["BorderLineBrush"] = Brush(p.Text, 0.12);
        app.Resources["AccentBrush"] = Brush(s.Accent);
        app.Resources["Radius"] = new CornerRadius(s.CornerRadius);
    }

    public static SolidColorBrush Brush(string hex, double opacity = 1.0)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)) { Opacity = opacity };
        brush.Freeze();
        return brush;
    }
}
