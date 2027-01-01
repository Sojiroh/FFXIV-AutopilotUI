using System.Globalization;
using System.IO;
using System.Text;

namespace AutopilotUI;

// Turns a LocString into text in the chosen language. Until Initialize is called, and for English,
// every string is its own source text.
public static class Loc
{
    public const string FolderName = "Localization";

    // Where the library's own language files land, inside the plugin's Localization folder.
    public const string LibraryFolderName = "AutopilotUI";

    private const string OneSuffix = ".one";
    private const string OtherSuffix = ".other";

    private static readonly Dictionary<string, string> UpperCache = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, CompositeFormat> FormatCache = new(StringComparer.Ordinal);

    private static string directory = string.Empty;
    private static LanguageInfo current = Languages.English;
    private static CultureInfo culture = CultureInfo.InvariantCulture;
    private static StringCatalog catalog = StringCatalog.Empty;

    public static LanguageInfo Current => current;

    public static CultureInfo Culture => culture;

    // Goes up with every language change, so text that was built once can tell it is stale.
    public static int Version { get; private set; }

    // Raised after the language has changed, for text held outside the window such as command help.
    public static event Action? Changed;

    internal static ushort[] CatalogGlyphRanges => catalog.GlyphRanges;

    // Why the last language could not be loaded in full, or null.
    internal static string? LoadError { get; private set; }

    // pluginDirectory: the folder the plugin's DLL is in.
    public static void Initialize(string code, string pluginDirectory)
    {
        directory = Path.Combine(pluginDirectory, FolderName);
        Apply(Languages.Resolve(code));
    }

    public static void SetLanguage(string code)
    {
        var target = Languages.Resolve(code);
        if (ReferenceEquals(target, current))
        {
            return;
        }

        Apply(target);
        Changed?.Invoke();
    }

    // Upper case by the language's own rules: Turkish has a dotted capital I that English does not.
    public static string Upper(string text)
    {
        if (UpperCache.TryGetValue(text, out var cached))
        {
            return cached;
        }

        var upper = culture.TextInfo.ToUpper(text);
        UpperCache[text] = upper;
        return upper;
    }

    public static string T(LocString entry) => catalog.TryGet(entry.Key, out var value) ? value : entry.Source;

    public static string T<T0>(LocString entry, T0 arg0) => string.Format(culture, FormatFor(T(entry)), arg0);

    public static string T<T0, T1>(LocString entry, T0 arg0, T1 arg1) => string.Format(culture, FormatFor(T(entry)), arg0, arg1);

    public static string T<T0, T1, T2>(LocString entry, T0 arg0, T1 arg1, T2 arg2) => string.Format(culture, FormatFor(T(entry)), arg0, arg1, arg2);

    public static string Plural(LocPlural entry, int count) => string.Format(culture, FormatFor(PluralTemplate(entry, count)), count);

    public static string Plural<T1>(LocPlural entry, int count, T1 arg1) => string.Format(culture, FormatFor(PluralTemplate(entry, count)), count, arg1);

    private static string PluralTemplate(LocPlural entry, int count)
        => IsOne(count)
            ? Resolve(string.Concat(entry.KeyBase, OneSuffix), entry.OneSource)
            : Resolve(string.Concat(entry.KeyBase, OtherSuffix), entry.OtherSource);

    private static CompositeFormat FormatFor(string template)
    {
        if (FormatCache.TryGetValue(template, out var cached))
        {
            return cached;
        }

        var parsed = CompositeFormat.Parse(template);
        FormatCache[template] = parsed;
        return parsed;
    }

    private static string Resolve(string key, string source) => catalog.TryGet(key, out var value) ? value : source;

    private static bool IsOne(int count)
    {
        var magnitude = Math.Abs(count);
        return current.PluralKind == PluralKind.French ? magnitude is 0 or 1 : magnitude == 1;
    }

    private static void Apply(LanguageInfo language)
    {
        current = language;
        culture = ResolveCulture(language.CultureName);
        UpperCache.Clear();
        FormatCache.Clear();
        LoadError = null;
        Version++;

        if (ReferenceEquals(language, Languages.English))
        {
            catalog = StringCatalog.Empty;
            return;
        }

        var file = string.Concat(language.Code, ".json");
        catalog = StringCatalog.Load([Path.Combine(directory, LibraryFolderName, file), Path.Combine(directory, file)], out var error);
        LoadError = error;
    }

    // The game can run on a system without the culture's data; its strings still load, only number
    // and date formats fall back.
    private static CultureInfo ResolveCulture(string name)
    {
        try
        {
            return CultureInfo.GetCultureInfo(name);
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.InvariantCulture;
        }
    }
}
