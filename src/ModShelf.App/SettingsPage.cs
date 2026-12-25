using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ModShelf.Core;

namespace ModShelf.App;

public static class SettingsPage
{
    private static readonly string[] Accents = ["#4C8DFF", "#8B5CF6", "#E5484D", "#F76B15", "#30A46C", "#12A594", "#E93D82"];

    /// <param name="reload">Rebuilds the window content after a change.</param>
    public static UIElement Create(Action reload)
    {
        var s = App.Settings;

        void Changed()
        {
            s.Sanitize();
            App.SaveSettings();
            ThemeManager.Apply(s);
            reload();
        }

        var themes = new WrapPanel();
        foreach (var name in AppSettings.Presets.Keys.Append(AppSettings.CustomTheme))
        {
            var label = (s.Theme == name ? "✓ " : "") + Loc.T("Theme." + name);
            themes.Children.Add(Ui.Button(label, () => { s.Theme = name; Changed(); }));
        }

        var accents = new WrapPanel();
        foreach (var color in Accents)
        {
            var swatch = Ui.Button(s.Accent == color ? "✓" : " ", () => { s.Accent = color; Changed(); });
            swatch.Background = ThemeManager.Brush(color);
            swatch.MinWidth = 40;
            swatch.ToolTip = color;
            accents.Children.Add(swatch);
        }

        var languages = new WrapPanel();
        foreach (var (code, name) in Loc.Available())
        {
            var label = (s.Language == code ? "✓ " : "") + name;
            languages.Children.Add(Ui.Button(label, () => { s.Language = code; Loc.Load(code); Changed(); }));
        }

        var compact = new CheckBox { Content = Loc.T("Settings.Compact"), IsChecked = s.Compact, Margin = new Thickness(0, 4, 0, 4) };
        compact.SetResourceReference(Control.ForegroundProperty, "TextBrush");
        compact.Click += (_, _) => { s.Compact = compact.IsChecked == true; Changed(); };

        var files = new WrapPanel();
        files.Children.Add(Ui.Button(Loc.T("Settings.Export"), Export));
        files.Children.Add(Ui.Button(Loc.T("Settings.Import"), () => { if (Import()) reload(); }));
        files.Children.Add(Ui.Button(Loc.T("Settings.Reset"), () =>
        {
            App.Settings = new AppSettings { Language = s.Language, Saved = s.Saved };
            App.SaveSettings();
            ThemeManager.Apply(App.Settings);
            reload();
        }));

        return Ui.Page(
            Ui.Title("Nav.Settings"),
            Ui.Card(Ui.Heading("Settings.Language"), languages),
            Ui.Card(Ui.Heading("Settings.Theme"), themes),
            Ui.Card(Ui.Heading("Settings.Accent"), accents,
                ColorBox("Settings.AccentHex", s.Accent, v => s.Accent = v, Changed)),
            Ui.Card(Ui.Heading("Settings.Custom"), Ui.Text(Loc.T("Settings.CustomInfo"), muted: true),
                ColorBox("Settings.Background", s.CustomBackground, v => { s.CustomBackground = v; s.Theme = AppSettings.CustomTheme; }, Changed),
                ColorBox("Settings.Surface", s.CustomSurface, v => { s.CustomSurface = v; s.Theme = AppSettings.CustomTheme; }, Changed),
                ColorBox("Settings.TextColor", s.CustomText, v => { s.CustomText = v; s.Theme = AppSettings.CustomTheme; }, Changed)),
            Ui.Card(Ui.Heading("Settings.Layout"),
                SliderRow("Settings.Glass", 0.05, 1.0, 0.05, s.GlassOpacity, v => s.GlassOpacity = v, Changed),
                SliderRow("Settings.Corners", 0, 16, 2, s.CornerRadius, v => s.CornerRadius = v, Changed),
                SliderRow("Settings.Scale", 0.8, 1.5, 0.1, s.Scale, v => s.Scale = v, Changed),
                compact),
            Ui.Card(Ui.Heading("Settings.Backup"), files));
    }

    private static UIElement ColorBox(string key, string value, Action<string> set, Action changed)
    {
        var box = new TextBox { Text = value, Width = 110, MaxLength = 7, Margin = new Thickness(0, 0, 8, 8) };
        var row = new WrapPanel();
        row.Children.Add(box);
        row.Children.Add(Ui.Button(Loc.T("Common.Apply"), () =>
        {
            if (!AppSettings.IsColor(box.Text))
            {
                MessageBox.Show(Loc.T("Error.Color"), "ModShelf");
                return;
            }
            set(box.Text);
            changed();
        }));
        var stack = new StackPanel();
        stack.Children.Add(Ui.Text(Loc.T(key)));
        stack.Children.Add(row);
        return stack;
    }

    private static UIElement SliderRow(string key, double min, double max, double step, double value, Action<double> set, Action changed)
    {
        var slider = new Slider
        {
            Minimum = min, Maximum = max, Value = value, TickFrequency = step, IsSnapToTickEnabled = true,
            Width = 260, HorizontalAlignment = HorizontalAlignment.Left,
        };
        var row = new WrapPanel();
        row.Children.Add(slider);
        // Apply with a button: rebuilding the page while dragging would interrupt the slider.
        var apply = Ui.Button(Loc.T("Common.Apply"), () => { set(slider.Value); changed(); });
        apply.Margin = new Thickness(12, 0, 0, 8);
        row.Children.Add(apply);
        var stack = new StackPanel();
        stack.Children.Add(Ui.Text(Loc.T(key)));
        stack.Children.Add(row);
        return stack;
    }

    private static void Export()
    {
        var dialog = new SaveFileDialog { Filter = "ModShelf (*.json)|*.json", FileName = "modshelf-style.json" };
        if (dialog.ShowDialog() != true) return;
        try { App.Settings.Save(dialog.FileName); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            App.Log(ex);
            MessageBox.Show(Loc.T("Error.General"), "ModShelf");
        }
    }

    private static bool Import()
    {
        var dialog = new OpenFileDialog { Filter = "ModShelf (*.json)|*.json" };
        if (dialog.ShowDialog() != true) return false;
        try
        {
            if (new FileInfo(dialog.FileName).Length > 100_000) throw new IOException("File too large.");
            var imported = AppSettings.FromJson(File.ReadAllText(dialog.FileName));
            // Only the look is imported. Language and saved apps stay.
            imported.Language = App.Settings.Language;
            imported.Saved = App.Settings.Saved;
            App.Settings = imported;
            App.SaveSettings();
            ThemeManager.Apply(imported);
            return true;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            App.Log(ex);
            MessageBox.Show(Loc.T("Error.Import"), "ModShelf");
            return false;
        }
    }
}
