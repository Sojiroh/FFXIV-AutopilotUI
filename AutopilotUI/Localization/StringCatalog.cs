using System.IO;
using System.Text.Json;

namespace AutopilotUI;

// The strings of one language, read from its files and looked up by key.
internal sealed class StringCatalog
{
    public static readonly StringCatalog Empty = new(new Dictionary<string, string>(0, StringComparer.Ordinal), [0]);

    private readonly Dictionary<string, string> entries;

    private StringCatalog(Dictionary<string, string> entries, ushort[] glyphRanges)
    {
        this.entries = entries;
        GlyphRanges = glyphRanges;
    }

    // Every letter beyond ASCII the strings use, so the font atlas carries exactly those.
    public ushort[] GlyphRanges { get; }

    public bool TryGet(string key, out string value) => entries.TryGetValue(key, out value!);

    // A later file wins over an earlier one, so a plugin can reword one of the library's strings.
    // A file that is missing or broken is left out and named in the error; its strings stay English.
    public static StringCatalog Load(ReadOnlySpan<string> paths, out string? error)
    {
        error = null;
        var entries = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var path in paths)
        {
            try
            {
                Read(path, entries);
            }
            catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
            {
                error = $"Language file '{path}' could not be read: {exception.Message}";
            }
        }

        var present = new bool[AutopilotUI.GlyphRanges.CodepointCount];
        foreach (var value in entries.Values)
        {
            AutopilotUI.GlyphRanges.MarkText(present, value);
        }

        return new StringCatalog(entries, AutopilotUI.GlyphRanges.ToRanges(present));
    }

    // The file's nested objects flattened to dotted keys: { "log": { "title": … } } is "log.title".
    public static void Read(string path, Dictionary<string, string> target)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        Flatten(document.RootElement, null, target);
    }

    private static void Flatten(JsonElement node, string? prefix, Dictionary<string, string> target)
    {
        foreach (var property in node.EnumerateObject())
        {
            var key = prefix is null ? property.Name : string.Concat(prefix, ".", property.Name);
            if (property.Value.ValueKind == JsonValueKind.Object)
            {
                Flatten(property.Value, key, target);
            }
            else
            {
                target[key] = property.Value.GetString() ?? string.Empty;
            }
        }
    }
}
