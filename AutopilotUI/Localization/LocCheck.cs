using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AutopilotUI;

// Compares a class of LocString fields with a language file that is meant to translate it.
// For a plugin's tests: one call per language, and an empty list means the file is complete.
public static partial class LocCheck
{
    private const string OneSuffix = ".one";
    private const string OtherSuffix = ".other";

    [GeneratedRegex(@"(?<!\{)\{(\d+)(?:[,:][^}]*)?\}")]
    private static partial Regex Placeholder();

    // strings: the class whose nested classes hold the LocString, LocPlural and LocString[] fields.
    // directory: the folder with one <code>.json per language.
    public static List<string> Problems(Type strings, string directory, string code)
    {
        var problems = new List<string>();
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal);
        var path = Path.Combine(directory, string.Concat(code, ".json"));
        try
        {
            StringCatalog.Read(path, catalog);
        }
        catch (Exception exception) when (exception is IOException or JsonException)
        {
            problems.Add($"{path}: {exception.Message}");
            return problems;
        }

        var english = string.Equals(code, Languages.English.Code, StringComparison.Ordinal);
        var used = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in Fields(strings))
        {
            switch (field.GetValue(null))
            {
                case LocString text:
                    Check(text.Key, text.Source, Indices(text.Source), exact: true);
                    break;
                case LocString[] lines:
                    foreach (var line in lines)
                    {
                        Check(line.Key, line.Source, Indices(line.Source), exact: true);
                    }

                    break;
                case LocPlural plural:
                    // A language may spell the singular out ("one duty") and leave the count unused.
                    var either = Indices(plural.OneSource);
                    either.UnionWith(Indices(plural.OtherSource));
                    Check(string.Concat(plural.KeyBase, OneSuffix), plural.OneSource, either, exact: false);
                    Check(string.Concat(plural.KeyBase, OtherSuffix), plural.OtherSource, Indices(plural.OtherSource), exact: true);
                    break;
            }
        }

        foreach (var key in catalog.Keys)
        {
            if (!used.Contains(key))
            {
                problems.Add($"{key} is in the file but no string uses it");
            }
        }

        return problems;

        void Check(string key, string source, HashSet<int> expected, bool exact)
        {
            if (!used.Add(key))
            {
                problems.Add($"{key} is declared twice");
                return;
            }

            if (!catalog.TryGetValue(key, out var translated))
            {
                problems.Add($"{key} is missing");
                return;
            }

            if (string.IsNullOrWhiteSpace(translated))
            {
                problems.Add($"{key} is empty");
                return;
            }

            if (english && !string.Equals(translated, source, StringComparison.Ordinal))
            {
                problems.Add($"{key} differs from the source text");
                return;
            }

            var found = Indices(translated);
            if (!found.IsSubsetOf(expected) || (exact && !found.SetEquals(expected)))
            {
                problems.Add($"{key} uses {{{string.Join(",", found)}}}, the source has {{{string.Join(",", expected)}}}");
            }
        }
    }

    private static IEnumerable<FieldInfo> Fields(Type group)
    {
        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic;
        foreach (var field in group.GetFields(Any | BindingFlags.Static))
        {
            yield return field;
        }

        foreach (var nested in group.GetNestedTypes(Any))
        {
            foreach (var field in Fields(nested))
            {
                yield return field;
            }
        }
    }

    private static HashSet<int> Indices(string text)
    {
        var indices = new HashSet<int>();
        foreach (Match match in Placeholder().Matches(text))
        {
            indices.Add(int.Parse(match.Groups[1].Value));
        }

        return indices;
    }
}
