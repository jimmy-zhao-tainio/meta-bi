using System.Globalization;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptEmitter
{
    private readonly Dictionary<Relationship, string> roles = [];
    private readonly Dictionary<Measure, string> scoreRoles = [];

    private void WriteSources(AnalyticsModel owner, HashSet<Table> facts, ILookup<Table, Attribute> attributes)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        Attribute[] Fields(Table table)
        {
            if (owner != table.AnalyticsModel || !attributes.Contains(table) || !names.Add(table.Name))
                throw new InvalidOperationException($"Expected a unique table with fields for '{table.Name}'.");
            var ordinals = new HashSet<int>();
            var fields = attributes[table].ToArray();
            foreach (var a in fields)
                if (!int.TryParse(a.Ordinal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) || !ordinals.Add(n))
                    throw new InvalidOperationException($"Invalid or ambiguous column ordinal on '{table.Name}'.");
            if (fields.DistinctBy(a => a.Name).Count() != fields.Length)
                throw new InvalidOperationException($"Ambiguous column name on '{table.Name}'.");
            return fields.OrderBy(a => int.Parse(a.Ordinal, CultureInfo.InvariantCulture)).ToArray();
        }

        // An omitted active path would change which facts contribute, even for an ordinary sum.
        var links = model.RelationshipList.Where(r => r.ExplicitFilterPath == null).ToArray();
        foreach (var link in links)
            if (!ScriptRelationships.IsDirect(model, link))
                throw new InvalidOperationException($"The script cannot express active relationship '{link.Id}' as a direct key binding.");
        var aliases = new HashSet<string>(StringComparer.Ordinal);
        var byDomain = links.ToLookup(r => r.ToTable);
        var domains = links.Select(r => r.ToTable).ToHashSet();
        if (model.AnalysisRoleMapList.Count > 0)
            domains.UnionWith(model.AnalysisRoleDomainList.Select(r => r.Table));
        foreach (var domain in domains.OrderBy(d => d.Name, StringComparer.Ordinal))
        {
            var group = byDomain[domain];
            var fields = Fields(domain);
            if (fields.Count(f => Flag(f.IsKey)) != 1 || group.Any(r => !fields.Contains(r.ToAttribute)))
                throw new InvalidOperationException($"Expected one key on domain '{domain.Name}'.");
            var name = Name(domain.Name);
            text.Append("domain ").Append(name).Append('(')
                .Append(string.Join(", ", fields.Select(f => FormatField(f)))).AppendLine(")");
            if (!group.Any() && !model.HierarchyList.Any(h => h.Table == domain)) continue;
            var alias = char.ToLowerInvariant(domain.Name[0]) + domain.Name[1..];
            while (!aliases.Add(alias)) alias += "_";
            var role = Name(alias);
            text.Append("role ").Append(role).Append(": ").AppendLine(name);
            WriteCalendars(domain, role, fields.Single(f => Flag(f.IsKey)));
            foreach (var r in group) roles.Add(r, role);
        }
        if (names.Count > 0) text.AppendLine();

        var bySource = links.ToLookup(r => r.FromTable);
        foreach (var table in facts.OrderBy(t => t.Name, StringComparer.Ordinal))
        {
            var fields = Fields(table);
            var bindings = new Dictionary<Attribute, Relationship>();
            var targets = new HashSet<Table>();
            foreach (var r in bySource[table])
                if (!targets.Add(r.ToTable) || !bindings.TryAdd(r.FromAttribute, r) || !fields.Contains(r.FromAttribute))
                    throw new InvalidOperationException($"Ambiguous domain binding on '{table.Name}'.");
            text.Append("source ").Append(Name(table.Name)).Append('(')
                .Append(string.Join(", ", fields.Select(f => FormatField(f,
                    bindings.TryGetValue(f, out var r) && f.DataTypeId == r.ToAttribute.DataTypeId
                        ? Name(r.ToTable.Name) : null)))).AppendLine(")");
            if (bindings.Count != 0)
                text.Append("    by ").AppendLine(string.Join(", ", fields.Where(bindings.ContainsKey)
                    .Select(f => $"{roles[bindings[f]]} = {Name(f.Name)}")));
        }
        text.AppendLine();
    }

    private void DefinePeers(Dictionary<Measure, Measure> counts)
    {
        foreach (var score in model.KeyedMeasureList)
        {
            var m = score.Measure;
            if (!ScriptRelationships.IsScore(model, score) || !roles.TryGetValue(score.Relationship, out var role))
                throw Unsupported(m, "expected a source sum or distinct count and an active regular dimension key");
            if (counts.TryGetValue(score.SourceMeasure, out var count))
                Define(m, Name(count.Name), count);
            else
                Define(m, $"if count({Name(m.Table.Name)}) = 0 then 0 else {Name(score.SourceMeasure.Name)}", score.SourceMeasure);
            scoreRoles.Add(m, role);
        }
        foreach (var a in model.KeyedMeasureAverageList) Peer(a.Measure, a.KeyedMeasure, "mean");
        foreach (var s in model.KeyedMeasureSumList) Peer(s.Measure, s.KeyedMeasure, "sum");
        foreach (var r in model.KeyedMeasureRankList) Peer(r.Measure, r.KeyedMeasure, "place");

        void Peer(Measure m, KeyedMeasure score, string function)
        {
            if (!model.KeyedMeasureList.Contains(score) || m.Table != score.Measure.Table)
                throw Unsupported(m, "expected a keyed score on the same fact source");
            var family = $"{Name(score.Measure.Name)} by selected {scoreRoles[score.Measure]}";
            var argument = function == "place" ? family : $"known({family})";
            Define(m, $"{function}({argument})", score.Measure);
        }
    }
}
