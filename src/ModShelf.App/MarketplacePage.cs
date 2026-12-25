using System.Windows;
using System.Windows.Controls;
using ModShelf.Core;

namespace ModShelf.App;

/// <summary>Search and filters on the left, details on the right.</summary>
public sealed class MarketplacePage : Grid
{
    private readonly TextBox _search = new() { Margin = new Thickness(0, 0, 0, 8) };
    private readonly ComboBox _category = new() { Margin = new Thickness(0, 0, 0, 8), DisplayMemberPath = "Label" };
    private readonly ComboBox _tag = new() { Margin = new Thickness(0, 0, 0, 8), DisplayMemberPath = "Label" };
    private readonly ListBox _list = new();
    private readonly ContentControl _details = new() { Focusable = false };

    private sealed record Option(string Value, string Label);

    public MarketplacePage(CatalogApp? selected = null)
    {
        Margin = new Thickness(20);
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
        ColumnDefinitions.Add(new ColumnDefinition());

        var left = new DockPanel();
        foreach (var control in new UIElement[]
        {
            Ui.Title("Nav.Marketplace"), Ui.Text(Loc.T("Market.Search"), muted: true), _search, _category, _tag,
        })
        {
            DockPanel.SetDock(control, Dock.Top);
            left.Children.Add(control);
        }
        left.Children.Add(_list);
        Children.Add(left);
        SetColumn(_details, 1);
        Children.Add(_details);

        _category.ItemsSource = new[] { new Option("", Loc.T("Market.AllCategories")) }
            .Concat(App.Apps.Select(a => a.Category).Distinct().Select(c => new Option(c, Loc.T("Category." + c))))
            .ToList();
        _tag.ItemsSource = new[] { new Option("", Loc.T("Market.AllTags")) }
            .Concat(App.Apps.SelectMany(a => a.Tags).Distinct().Order().Select(t => new Option(t, t)))
            .ToList();
        _category.SelectedIndex = 0;
        _tag.SelectedIndex = 0;

        _search.TextChanged += (_, _) => Refresh();
        _category.SelectionChanged += (_, _) => Refresh();
        _tag.SelectionChanged += (_, _) => Refresh();
        _list.SelectionChanged += (_, _) => ShowDetails();

        Refresh();
        if (selected is not null)
            _list.SelectedItem = _list.Items.Cast<ListBoxItem>().FirstOrDefault(i => ((CatalogApp)i.Tag).Id == selected.Id);
    }

    private void Refresh()
    {
        var found = Catalog.Filter(App.Apps, _search.Text,
            (_category.SelectedItem as Option)?.Value, (_tag.SelectedItem as Option)?.Value, Loc.Language);
        _list.Items.Clear();
        foreach (var app in found)
        {
            var item = new ListBoxItem { Content = app.Name, Tag = app, Padding = new Thickness(10, 8, 10, 8) };
            item.SetResourceReference(Control.ForegroundProperty, "TextBrush");
            _list.Items.Add(item);
        }
        ShowDetails();
    }

    private void ShowDetails()
    {
        if ((_list.SelectedItem as ListBoxItem)?.Tag is not CatalogApp app)
        {
            _details.Content = Ui.Page(Ui.Text(Loc.T(_list.Items.Count == 0 ? "Market.NoResults" : "Market.Select"), muted: true));
            return;
        }

        var links = new WrapPanel();
        links.Children.Add(Ui.Button(Loc.T("Market.Releases"), () => Ui.OpenLink(app.Releases)));
        links.Children.Add(Ui.Button(Loc.T("Market.Source"), () => Ui.OpenLink(app.Repository)));
        if (app.Website.Length > 0)
            links.Children.Add(Ui.Button(Loc.T("Market.Website"), () => Ui.OpenLink(app.Website)));

        var isSaved = App.Settings.Saved.Contains(app.Id);
        links.Children.Add(Ui.Button(Loc.T(isSaved ? "Market.Unsave" : "Market.Save"), () =>
        {
            if (!App.Settings.Saved.Remove(app.Id)) App.Settings.Saved.Add(app.Id);
            App.SaveSettings();
            ShowDetails();
        }));

        _details.Content = Ui.Page(
            Ui.Text(app.Name, 26, bold: true),
            Ui.Text(app.Describe(Loc.Language)),
            links,
            Ui.Card(
                Field("Market.Publisher", app.Publisher),
                Field("Market.License", app.License),
                Field("Market.Category", Loc.T("Category." + app.Category)),
                Field("Market.Windows", app.Windows.Length > 0 ? app.Windows : Loc.T("Market.SeeProject")),
                Field("Market.Tags", string.Join(", ", app.Tags)),
                Field("Market.Source", app.Repository)),
            Ui.Text(Loc.T("Market.Safety"), 12, muted: true));
    }

    private static TextBlock Field(string key, string value) => Ui.Text($"{Loc.T(key)}: {value}");
}
