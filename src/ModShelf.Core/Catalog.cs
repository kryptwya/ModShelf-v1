using System.Text.Json;

namespace ModShelf.Core;

public sealed record CatalogApp
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Publisher { get; init; } = "";
    public string Category { get; init; } = "";
    public string[] Tags { get; init; } = [];
    public string License { get; init; } = "";
    public string Repository { get; init; } = "";
    public string Website { get; init; } = "";
    public string Releases { get; init; } = "";
    public string Windows { get; init; } = "";
    public bool Featured { get; init; }
    public Dictionary<string, string> Description { get; init; } = [];

    /// <summary>Description in the requested language, English as fallback.</summary>
    public string Describe(string language) =>
        Description.TryGetValue(language, out var text) ? text : Description.GetValueOrDefault("en", "");
}

public static class Catalog
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Parses the catalog. Entries that are incomplete or unsafe are skipped.</summary>
    public static IReadOnlyList<CatalogApp> Parse(string json)
    {
        var apps = JsonSerializer.Deserialize<List<CatalogApp>>(json, Options) ?? [];
        return apps.Where(IsValid).DistinctBy(a => a.Id).OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static bool IsValid(CatalogApp? a) =>
        a is not null
        && !string.IsNullOrWhiteSpace(a.Id)
        && !string.IsNullOrWhiteSpace(a.Name)
        && !string.IsNullOrWhiteSpace(a.Category)
        && !string.IsNullOrWhiteSpace(a.License)
        && a.Tags is not null
        && a.Description is not null && a.Description.ContainsKey("en")
        && IsSafeLink(a.Repository)
        && IsSafeLink(a.Releases)
        && (string.IsNullOrEmpty(a.Website) || IsSafeLink(a.Website));

    /// <summary>Only absolute https links are ever opened.</summary>
    public static bool IsSafeLink(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0;

    public static IEnumerable<CatalogApp> Filter(IEnumerable<CatalogApp> apps, string? search, string? category, string? tag, string language)
    {
        var term = search?.Trim() ?? "";
        return apps.Where(a =>
            (string.IsNullOrEmpty(category) || a.Category == category)
            && (string.IsNullOrEmpty(tag) || a.Tags.Contains(tag))
            && (term.Length == 0
                || a.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                || a.Publisher.Contains(term, StringComparison.OrdinalIgnoreCase)
                || a.Describe(language).Contains(term, StringComparison.OrdinalIgnoreCase)
                || a.Tags.Any(t => t.Contains(term, StringComparison.OrdinalIgnoreCase))));
    }
}
