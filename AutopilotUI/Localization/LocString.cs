using System.Globalization;

namespace AutopilotUI;

// A translatable string: its key in the language files, and the English text it falls back to.
public readonly struct LocString(string key, string source)
{
    public readonly string Key = key;
    public readonly string Source = source;
}

// The one-and-many forms of a counted string; {0} is the count.
public readonly struct LocPlural(string keyBase, string oneSource, string otherSource)
{
    public readonly string KeyBase = keyBase;
    public readonly string OneSource = oneSource;
    public readonly string OtherSource = otherSource;
}

// A string together with the value it carries: shown in the chosen language, and logged in English
// so that a bug report reads the same whatever language the reporter plays in.
public readonly struct LocText
{
    private readonly LocString entry;
    private readonly object? arg;

    public LocText(LocString entry) => this.entry = entry;

    public LocText(LocString entry, object arg)
    {
        this.entry = entry;
        this.arg = arg;
    }

    public string Shown => arg is null ? Loc.T(entry) : Loc.T(entry, arg);

    public string English => arg is null ? entry.Source : string.Format(CultureInfo.InvariantCulture, entry.Source, arg);

    public static implicit operator LocText(LocString entry) => new(entry);
}
