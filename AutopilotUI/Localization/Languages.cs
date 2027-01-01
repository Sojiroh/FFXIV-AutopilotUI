namespace AutopilotUI;

public enum PluralKind : byte
{
    // One form for exactly 1, the other for everything else.
    EnglishLike,

    // 0 takes the singular too.
    French,
}

public sealed class LanguageInfo(string code, string nativeName, string cultureName, PluralKind pluralKind, ushort[]? extraGlyphRanges)
{
    // Also the name of the language file, "de" for de.json.
    public string Code { get; } = code;

    public string NativeName { get; } = nativeName;

    public string CultureName { get; } = cultureName;

    public PluralKind PluralKind { get; } = pluralKind;

    // Punctuation and letters the script uses beyond what a language file happens to contain.
    internal ushort[]? ExtraGlyphRanges { get; } = extraGlyphRanges;
}

public static class Languages
{
    private static readonly ushort[] JapaneseGlyphRanges =
    [
        0x3000, 0x303F,
        0x3040, 0x309F,
        0x30A0, 0x30FF,
        0x31F0, 0x31FF,
        0xFF00, 0xFFEF,
    ];

    private static readonly ushort[] ChineseGlyphRanges =
    [
        0x3000, 0x303F,
        0xFF00, 0xFFEF,
    ];

    private static readonly ushort[] CyrillicGlyphRanges =
    [
        0x0400, 0x04FF,
    ];

    public static readonly LanguageInfo English = new("en", "English", "en-US", PluralKind.EnglishLike, null);
    public static readonly LanguageInfo French = new("fr", "Français", "fr-FR", PluralKind.French, null);
    public static readonly LanguageInfo German = new("de", "Deutsch", "de-DE", PluralKind.EnglishLike, null);
    public static readonly LanguageInfo Turkish = new("tr", "Türkçe", "tr-TR", PluralKind.EnglishLike, null);
    public static readonly LanguageInfo Spanish = new("es", "Español", "es-ES", PluralKind.EnglishLike, null);
    public static readonly LanguageInfo Portuguese = new("pt", "Português (Brasil)", "pt-BR", PluralKind.EnglishLike, null);
    public static readonly LanguageInfo Russian = new("ru", "Русский", "ru-RU", PluralKind.EnglishLike, CyrillicGlyphRanges);
    public static readonly LanguageInfo Japanese = new("ja", "日本語", "ja-JP", PluralKind.EnglishLike, JapaneseGlyphRanges);
    public static readonly LanguageInfo Chinese = new("zh", "中文", "zh-CN", PluralKind.EnglishLike, ChineseGlyphRanges);

    // In the order the language picker lists them.
    public static readonly LanguageInfo[] All =
    [
        English, French, German, Turkish, Spanish, Portuguese, Russian, Japanese, Chinese,
    ];

    // English for a code no language file exists for.
    public static LanguageInfo Resolve(string? code) => Find(code) ?? English;

    public static bool IsKnown(string? code) => Find(code) is not null;

    private static LanguageInfo? Find(string? code)
    {
        if (string.IsNullOrEmpty(code))
        {
            return null;
        }

        foreach (var language in All)
        {
            if (string.Equals(language.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                return language;
            }
        }

        return null;
    }
}
