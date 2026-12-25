// Dependency-free tests. Run from the repository root: dotnet run --project tests/ModShelf.Tests
using System.Text.Json;
using System.Text.RegularExpressions;
using ModShelf.Core;

var failed = 0;
void Check(bool ok, string name)
{
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}");
    if (!ok) failed++;
}

var json = File.ReadAllText("catalog/apps.json");
var raw = JsonSerializer.Deserialize<JsonElement>(json).GetArrayLength();
var apps = Catalog.Parse(json);
Check(apps.Count == raw, $"all {raw} catalog entries are valid and unique");

Check(!Catalog.IsSafeLink("http://example.com"), "http is rejected");
Check(!Catalog.IsSafeLink("file:///C:/x.exe"), "file links are rejected");
Check(!Catalog.IsSafeLink("https://user@example.com"), "links with user names are rejected");
Check(Catalog.Parse("""[{"id":"x","name":"X","description":null}]""").Count == 0, "broken entries are skipped");

Check(Catalog.Filter(apps, "TASKBAR", null, null, "en").Any(a => a.Id == "translucenttb"), "search ignores case");
Check(Catalog.Filter(apps, "", "files", null, "en").All(a => a.Category == "files"), "category filter");
Check(Catalog.Filter(apps, "", null, "wallpaper", "en").Single().Id == "lively", "tag filter");
Check(apps[0].Describe("fr") == apps[0].Description["en"], "unknown language falls back to English");

var bad = AppSettings.FromJson("""{"Theme":null,"Accent":"red","GlassOpacity":9,"Scale":0,"Language":"../x","Saved":null}""");
Check(bad.Theme == "FluentGlass" && bad.Accent == "#4C8DFF" && bad.GlassOpacity == 1 && bad.Scale == 0.8
      && bad.Language == "en" && bad.Saved.Count == 0, "invalid settings are repaired");
Check(!AppSettings.IsColor("#12345G") && !AppSettings.IsColor("#123456\n"), "invalid colors are rejected");

var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
new AppSettings { Theme = "Amoled", Saved = ["files"] }.Save(path);
var loaded = AppSettings.Load(path);
Check(loaded.Theme == "Amoled" && loaded.Saved.Contains("files"), "settings survive save and load");
File.WriteAllText(path, "{ broken");
Check(AppSettings.Load(path).Theme == "FluentGlass", "corrupt settings file gives defaults");
File.Delete(path);

Dictionary<string, string> Lang(string file) => JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file))!;
var en = Lang("src/ModShelf.App/Lang/en.json");
foreach (var file in Directory.GetFiles("src/ModShelf.App/Lang", "*.json"))
    Check(Lang(file).Keys.ToHashSet().SetEquals(en.Keys), $"{Path.GetFileName(file)} has all keys");

// Every translation key used in the code must exist.
var keys = Directory.GetFiles("src/ModShelf.App", "*.cs")
    .SelectMany(f => Regex.Matches(File.ReadAllText(f), "\"((?:Nav|Home|Common|Collections|Themes|Downloads|Custom|Market|Settings|Error)\\.[A-Za-z.]+)\"").Select(m => m.Groups[1].Value))
    .Where(k => !k.EndsWith('.')).Distinct().ToList();
var missing = keys.Where(k => !en.ContainsKey(k)).ToList();
Check(missing.Count == 0, $"{keys.Count} keys used in code exist {string.Join(", ", missing)}");
Check(apps.All(a => en.ContainsKey("Category." + a.Category)), "every category has a name");

Console.WriteLine(failed == 0 ? "All tests passed." : $"{failed} test(s) failed.");
return failed == 0 ? 0 : 1;
