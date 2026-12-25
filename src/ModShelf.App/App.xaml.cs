using System.IO;
using System.Windows;
using System.Windows.Threading;
using ModShelf.Core;

namespace ModShelf.App;

public partial class App : Application
{
    public static string DataFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ModShelf");

    public static string SettingsPath => Path.Combine(DataFolder, "settings.json");

    public static AppSettings Settings { get; set; } = new();
    public static IReadOnlyList<CatalogApp> Apps { get; private set; } = [];

    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnError;
        Settings = AppSettings.Load(SettingsPath);
        Loc.Load(Settings.Language);
        try
        {
            Apps = Catalog.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "catalog", "apps.json")));
        }
        catch (Exception ex) when (ex is IOException or System.Text.Json.JsonException or UnauthorizedAccessException)
        {
            Log(ex);
            MessageBox.Show(Loc.T("Error.Catalog"), "ModShelf");
        }
        ThemeManager.Apply(Settings);
        base.OnStartup(e);
    }

    public static void SaveSettings()
    {
        try { Settings.Save(SettingsPath); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log(ex); }
    }

    /// <summary>Local error log only. Nothing is ever sent anywhere.</summary>
    public static void Log(Exception ex)
    {
        try
        {
            Directory.CreateDirectory(DataFolder);
            File.AppendAllText(Path.Combine(DataFolder, "error.log"), $"{DateTime.Now:s} {ex}{Environment.NewLine}");
        }
        catch (Exception io) when (io is IOException or UnauthorizedAccessException) { }
    }

    private void OnError(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log(e.Exception);
        MessageBox.Show(Loc.T("Error.General") + "\n\n" + e.Exception.Message, "ModShelf");
        e.Handled = true;
    }
}
