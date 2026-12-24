using System.Text;
using System.Text.Json;

namespace GreetingMailStudio.Services;

public sealed class LocalizationService
{
    public static readonly IReadOnlyList<(string Code, string Name, bool RightToLeft)> SupportedLanguages =
    [
        ("en", "English", false),
        ("zh", "中文 (Mandarin)", false),
        ("hi", "हिन्दी (Hindi)", false),
        ("es", "Español", false),
        ("fr", "Français", false),
        ("ar", "العربية", true),
        ("bn", "বাংলা", false),
        ("pt", "Português", false),
        ("ru", "Русский", false),
        ("de", "Deutsch", false),
        ("tr", "Türkçe", false)
    ];

    private Dictionary<string, string> _strings = new(StringComparer.OrdinalIgnoreCase);
    public string CurrentLanguage { get; private set; } = "en";
    public bool IsRightToLeft { get; private set; }

    public LocalizationService(string? langCode = null)
    {
        Load(langCode ?? "en");
    }

    public void Load(string langCode)
    {
        string code = SupportedLanguages.Any(x => x.Code.Equals(langCode, StringComparison.OrdinalIgnoreCase))
            ? langCode.ToLowerInvariant()
            : "en";

        CurrentLanguage = code;
        IsRightToLeft = SupportedLanguages.First(x => x.Code == code).RightToLeft;

        string path = Path.Combine(AppContext.BaseDirectory, "Localization", $"{code}.json");
        if (!File.Exists(path))
        {
            path = Path.Combine(Directory.GetCurrentDirectory(), "Localization", $"{code}.json");
        }

        if (File.Exists(path))
        {
            var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path, Encoding.UTF8));
            if (loaded is not null)
            {
                _strings = loaded;
                return;
            }
        }

        _strings = new Dictionary<string, string>();
    }

    public string T(string key, string? fallback = null)
        => _strings.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val)
            ? val
            : (fallback ?? key);
}
