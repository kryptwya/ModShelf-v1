using System.Windows;
using System.Windows.Controls;
using ModShelf.Core;

namespace ModShelf.App;

public static class Pages
{
    public static UIElement Home(Action<CatalogApp> open)
    {
        var parts = new List<UIElement> { Ui.Title("Nav.Home"), Ui.Text(Loc.T("Home.Intro"), muted: true), Ui.Heading("Home.Featured") };
        parts.AddRange(App.Apps.Where(a => a.Featured).Select(a => Summary(a, open)));
        return Ui.Page([.. parts]);
    }

    public static UIElement Collections(Action<CatalogApp> open)
    {
        var parts = new List<UIElement> { Ui.Title("Nav.Collections") };
        var saved = App.Apps.Where(a => App.Settings.Saved.Contains(a.Id)).ToList();
        if (saved.Count == 0) parts.Add(Ui.Text(Loc.T("Collections.Empty"), muted: true));
        parts.AddRange(saved.Select(a => Summary(a, open)));
        return Ui.Page([.. parts]);
    }

    private static Border Summary(CatalogApp app, Action<CatalogApp> open)
    {
        var card = Ui.Card(
            Ui.Text(app.Name, 16, bold: true),
            Ui.Text(app.Describe(Loc.Language), muted: true),
            Ui.Button(Loc.T("Common.Details"), () => open(app)));
        Effects.Hover(card, 1.012);
        return card;
    }

    public static UIElement Customization()
    {
        UIElement Row(string key, string page) =>
            Ui.Card(Ui.Heading(key), Ui.Text(Loc.T(key + ".Info"), muted: true),
                Ui.Button(Loc.T("Custom.Open"), () => Ui.OpenWindowsSettings(page)));

        return Ui.Page(
            Ui.Title("Nav.Customization"),
            Ui.Text(Loc.T("Custom.Intro"), muted: true),
            Row("Custom.Colors", "colors"),
            Row("Custom.Wallpaper", "personalization-background"),
            Row("Custom.Themes", "themes"),
            Row("Custom.Taskbar", "taskbar"));
    }

    public static UIElement Planned(string titleKey, string textKey) =>
        Ui.Page(Ui.Title(titleKey), Ui.Card(Ui.Text(Loc.T(textKey)), Ui.Text(Loc.T("Common.NotYet"), muted: true)));
}
