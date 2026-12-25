using System.Text.Json;
using System.Text.RegularExpressions;

namespace ModShelf.Core;

/// <summary>Colors of one visual style. Format: #RRGGBB.</summary>
public sealed record Palette(string Background, string Surface, string Text, bool IsDark, bool Glass);

public sealed partial class AppSettings
{
    public string Language { get; set; } = "en";
    public string Theme { get; set; } = "FluentGlass";
    public string Accent { get; set; } = "#4C8DFF";
    public double GlassOpacity { get; set; } = 0.35;
    public double CornerRadius { get; set; } = 8;
    public double Scale { get; set; } = 1.0;
    public bool Compact { get; set; }
    public string CustomBackground { get; set; } = "#1B1B2F";
    public string CustomSurface { get; set; } = "#2A2A45";
    public string CustomText { get; set; } = "#F2F2F7";
    public List<string> Saved { get; set; } = [];

    public static readonly IReadOnlyDictionary<string, Palette> Presets = new Dictionary<string, Palette>
    {
        ["FluentGlass"] = new("#1C1C22", "#2D2D36", "#F5F5F7", true, true),
        ["Midnight"] = new("#0D1017", "#171C26", "#E6E9F0", true, false),
        ["Minimal"] = new("#202020", "#2B2B2B", "#F0F0F0", true, false),
        ["Light"] = new("#F3F3F3", "#FFFFFF", "#1A1A1A", false, false),
        ["Amoled"] = new("#000000", "#0E0E0E", "#EDEDED", true, false),
    };

    public const string CustomTheme = "Custom";

    public Palette CurrentPalette() =>
        Theme == CustomTheme
            ? new Palette(CustomBackground, CustomSurface, CustomText, IsDarkColor(CustomBackground), false)
            : Presets.GetValueOrDefault(Theme) ?? Presets["FluentGlass"];

    public static bool IsColor(string? value) => value is not null && HexColor().IsMatch(value);

    public static bool IsDarkColor(string hex)
    {
        if (!IsColor(hex)) return true;
        var r = Convert.ToInt32(hex.Substring(1, 2), 16);
        var g = Convert.ToInt32(hex.Substring(3, 2), 16);
        var b = Convert.ToInt32(hex.Substring(5, 2), 16);
        return 0.299 * r + 0.587 * g + 0.114 * b < 140;
    }

    /// <summary>Replaces invalid values (for example from an imported file) with safe defaults.</summary>
    public AppSettings Sanitize()
    {
        var d = new AppSettings();
        if (Theme is null || (Theme != CustomTheme && !Presets.ContainsKey(Theme))) Theme = d.Theme;
        if (!IsColor(Accent)) Accent = d.Accent;
        if (!IsColor(CustomBackground)) CustomBackground = d.CustomBackground;
        if (!IsColor(CustomSurface)) CustomSurface = d.CustomSurface;
        if (!IsColor(CustomText)) CustomText = d.CustomText;
        if (Language is null || !LanguageCode().IsMatch(Language)) Language = d.Language;
        GlassOpacity = Math.Clamp(GlassOpacity, 0.05, 1.0);
        CornerRadius = Math.Clamp(CornerRadius, 0, 16);
        Scale = Math.Clamp(Scale, 0.8, 1.5);
        Saved ??= [];
        Saved = Saved.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
        return this;
    }

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public string ToJson() => JsonSerializer.Serialize(this, Options);

    public static AppSettings FromJson(string json) =>
        (JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings()).Sanitize();

    public static AppSettings Load(string path)
    {
        try
        {
            return File.Exists(path) ? FromJson(File.ReadAllText(path)) : new AppSettings();
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, ToJson());
    }

    [GeneratedRegex(@"\A#[0-9A-Fa-f]{6}\z")]
    private static partial Regex HexColor();

    [GeneratedRegex(@"\A[a-z]{2}(-[A-Z]{2})?\z")]
    private static partial Regex LanguageCode();
}
