using System.Text.RegularExpressions;
using MetaTransformScript;

namespace MetaDataQuality.Core.Application;

public sealed class DestinationMapper(IReadOnlyList<TargetMapping> mappings)
{
    private readonly (Regex Regex, string Replacement)[] rules =
        mappings.Select(mapping => (mapping.CreateRegex(), mapping.Replacement)).ToArray();

    public string? Resolve(string view) => Resolve(view, out _);

    public string? Resolve(string view, out int? mappingIndex)
    {
        for (var index = 0; index < rules.Length; index++)
        {
            var (regex, replacement) = rules[index];
            if (!regex.IsMatch(view))
                continue;
            var target = regex.Replace(view, replacement, 1);
            if (string.IsNullOrWhiteSpace(target))
                throw new InvalidOperationException($"The destination mapping for {view} produced an empty table name.");
            mappingIndex = index;
            return target;
        }
        mappingIndex = null;
        return null;
    }
}

public sealed record DestinationMatch(string View, string? Target, bool Found, int? MappingIndex);

public sealed record DestinationPreview(IReadOnlyList<DestinationMatch> Matches)
{
    public int Views => Matches.Count;
    public int Matched => Matches.Count(match => match.Target is not null);
    public int Found => Matches.Count(match => match.Found);
    public int Missing => Matched - Found;
    public int Unmapped => Views - Matched;
}

public sealed record DestinationCatalog(IReadOnlyList<string> Views, IReadOnlyList<string> Tables)
{
    public DestinationPreview Preview(IReadOnlyList<TargetMapping> mappings)
    {
        var mapper = new DestinationMapper(mappings);
        var names = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        // Binding resolves unqualified names only when unique across tables and views.
        void Register(string name, bool table)
        {
            if (!names.TryAdd(name, table))
                names[name] = false;
        }

        void Index(string name, bool table)
        {
            if (!TransformScriptSqlIdentifier.TryParseParts(name, out var parts))
                return;
            Register(TransformScriptSqlIdentifier.FormatParts(parts), table);
            if (parts.Count > 1)
                Register(TransformScriptSqlIdentifier.FormatParts([parts[^1]]), table);
        }

        foreach (var name in Tables)
            Index(name, true);
        foreach (var name in Views)
            Index(name, false);

        var matches = new List<DestinationMatch>(Views.Count);
        foreach (var view in Views)
        {
            var target = mapper.Resolve(view, out var mappingIndex);
            var found = TransformScriptSqlIdentifier.TryParseParts(target, out var parts)
                && names.GetValueOrDefault(TransformScriptSqlIdentifier.FormatParts(parts));
            matches.Add(new DestinationMatch(view, target, found, mappingIndex));
        }
        return new DestinationPreview(matches);
    }
}
