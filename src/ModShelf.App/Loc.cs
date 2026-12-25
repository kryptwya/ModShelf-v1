using System.IO;
using System.Text.Json;

namespace ModShelf.App;

/// <summary>Translations from Lang/xx.json. Adding a language = adding one file.</summary>
public static class Loc
{
    private static Dictionary<string, string> _english = [];
    private static Dictionary<string, string> _current = [];

    private static string Folder => Path.Combine(AppContext.BaseDirectory, "Lang");

    public static string Language { get; private set; } = "en";

    public static void Load(string language)
    {
        _english = Read("en");
        _current = Read(language);
        Language = language;
    }

    public static string T(string key) =>
        _current.GetValueOrDefault(key) ?? _english.GetValueOrDefault(key) ?? key;

    /// <summary>All available languages as (code, display name).</summary>
    public static IEnumerable<(string Code, string Name)> Available()
    {
        if (!Directory.Exists(Folder)) return [("en", "English")];
        return Directory.GetFiles(Folder, "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f))
            .Select(code => (code, Read(code).GetValueOrDefault("Language.Name") ?? code))
            .ToList();
    }

    private static Dictionary<string, string> Read(string code)
    {
        try
        {
            var path = Path.Combine(Folder, code + ".json");
            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path)) ?? [];
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return [];
        }
    }
}
