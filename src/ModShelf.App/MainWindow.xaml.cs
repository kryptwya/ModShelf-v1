using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ModShelf.Core;

namespace ModShelf.App;

public partial class MainWindow : Window
{
    private static readonly (string Page, string Glyph)[] Entries =
    [
        ("Home", "\uE80F"), ("Marketplace", "\uE719"), ("Themes", "\uE790"), ("Customization", "\uE771"),
        ("Downloads", "\uE896"), ("Collections", "\uE734"), ("Settings", "\uE713"),
    ];

    private string _page = "Home";

    public MainWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) => RefreshBackdrop();
        Reload();
    }

    private void Reload()
    {
        Root.LayoutTransform = new ScaleTransform(App.Settings.Scale, App.Settings.Scale);
        Nav.Children.Clear();
        foreach (var (page, glyph) in Entries)
        {
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(new TextBlock
            {
                Text = glyph, Margin = new Thickness(0, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center,
                FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
            });
            content.Children.Add(new TextBlock { Text = Loc.T("Nav." + page) });

            var item = new RadioButton { Content = content, IsChecked = page == _page, GroupName = "nav" };
            item.SetResourceReference(StyleProperty, "NavItem");
            item.Checked += (_, _) => Navigate(page);
            Effects.Hover(item, 1.03);
            Nav.Children.Add(item);
        }
        Navigate(_page);
        RefreshBackdrop();
    }

    // Runs after the theme has been applied, so the theme does not overwrite the backdrop.
    private void RefreshBackdrop() =>
        Dispatcher.BeginInvoke(() => Effects.ApplyBackdrop(this, App.Settings.CurrentPalette().Glass),
            System.Windows.Threading.DispatcherPriority.ApplicationIdle);

    private void Navigate(string page)
    {
        _page = page;
        Host.Content = page switch
        {
            "Home" => Pages.Home(OpenDetails),
            "Marketplace" => new MarketplacePage(),
            "Themes" => Pages.Planned("Nav.Themes", "Themes.Planned"),
            "Customization" => Pages.Customization(),
            "Downloads" => Pages.Planned("Nav.Downloads", "Downloads.Planned"),
            "Collections" => Pages.Collections(OpenDetails),
            _ => SettingsPage.Create(Reload),
        };
        Effects.Enter(Host);
    }

    private void OpenDetails(CatalogApp app)
    {
        // Checking the nav item builds an empty marketplace first; then show the selected app.
        ((RadioButton)Nav.Children[1]).IsChecked = true;
        Host.Content = new MarketplacePage(app);
        Effects.Enter(Host);
    }
}
