using System.Globalization;
using System.Resources;

namespace Paddock.Core.Localization;

public static class UiText
{
    private static readonly ResourceManager Strings = new("Paddock.Core.Localization.Strings", typeof(UiText).Assembly);

    public static string Language { get; private set; } = ResolveLanguage(null);

    public static bool IsSupported(string? language) => language is "en" or "ru";

    public static string ResolveLanguage(string? language)
        => IsSupported(language) ? language! : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru" ? "ru" : "en";

    // Set once at startup, before creating windows, tray items or view models.
    public static void Initialize(string? preference) => Language = ResolveLanguage(preference);

    public static string Get(string key) => Get(key, Language);

    public static string Get(string key, string language)
        => Strings.GetString(key, CultureInfo.GetCultureInfo(language)) ?? key;

    public static string Format(string key, params object?[] arguments)
        => string.Format(CultureInfo.CurrentCulture, Get(key), arguments);
}
