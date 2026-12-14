using MetaTransformScript;

namespace MetaDataQuality.Cli.Application;

internal sealed record SuffixSuggestion(string Suffix, string Replacement, int Found);

internal static class DestinationSuggestions
{
    public static IReadOnlyList<SuffixSuggestion> Propose(DestinationCatalog catalog)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;
        // SQL modules expose raw names, while the schema reader quotes table identifiers.
        var tables = catalog.Tables
            .Select(name => TransformScriptSqlIdentifier.TryParseParts(name, out var parts) ? string.Join(".", parts) : name)
            .SelectMany(Endings)
            .ToLookup(part => part.Stem, part => part.Suffix, comparer);

        // Keep the schema and the longest shared stem. A common prefix such as
        // Sales_ should not pair Sales_Orders_Load with Sales_Customers.
        var views = catalog.Views.SelectMany(view => Endings(view)
            .Where(part => !string.IsNullOrWhiteSpace(part.Suffix) && tables.Contains(part.Stem)).Take(1));
        var candidates = new List<(string Suffix, string Replacement, int Support)>();
        foreach (var group in views.GroupBy(part => part.Suffix, StringComparer.OrdinalIgnoreCase))
        {
            if (group.Count() < 2) continue;
            var stems = group.Select(part => part.Stem).Distinct(comparer);
            foreach (var replacement in stems.SelectMany(stem => tables[stem]).GroupBy(value => value, comparer))
            {
                if (replacement.Count() < 2 || comparer.Equals(group.Key, replacement.Key)) continue;
                candidates.Add((group.Key, replacement.Key, replacement.Count()));
            }
        }

        // Only replay the strongest conventions against the full catalog.
        return candidates.OrderByDescending(s => s.Support)
            .ThenBy(s => s.Suffix, StringComparer.Ordinal)
            .ThenBy(s => s.Replacement, StringComparer.Ordinal)
            .Take(3)
            .Select(s => new SuffixSuggestion(s.Suffix, s.Replacement,
                catalog.Preview([TargetMapping.ForSuffix(s.Suffix, s.Replacement)]).Found))
            .Where(s => s.Found >= 2)
            .OrderByDescending(s => s.Found)
            .ToArray();
    }

    private static IEnumerable<(string Stem, string Suffix)> Endings(string name)
    {
        yield return (name, "");
        var start = name.LastIndexOf('.') + 1;
        for (var i = name.Length - 1; i >= start + 2; i--)
        {
            if (!char.IsLetterOrDigit(name[i - 1])) continue;
            if (!char.IsLetterOrDigit(name[i]) || (char.IsLower(name[i - 1]) && char.IsUpper(name[i])))
                yield return (name[..i], name[i..]);
        }
    }
}
