using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal enum RoleUse { Associated, Independent, Unresolved }

internal sealed record RoleChoice(string Role, string Domain, RoleUse Use, IReadOnlyList<RoleRoute> Routes)
{
    internal bool Independent => Use == RoleUse.Independent;
    internal bool Unresolved => Use == RoleUse.Unresolved;
}

internal sealed record RoleRoute(string Table, string Column, object? UnknownMember);

// A missing map denotes a reusable analysis. Once applied, every role has
// exactly one disposition and every route has exactly one reference policy.
internal static class RoleApplications
{
    internal static void Bind(MetaAnalyticsModel source, MetaAnalyticsModel rows, IReadOnlyList<RoleChoice> choices)
    {
        if (choices.Count == 0) return;
        var program = rows.AnalysisProgramList.Single();
        var map = new AnalysisRoleMap { Id = program.Id + ":map", AnalysisProgram = program };
        rows.AnalysisRoleMapList.Add(map);
        var roles = rows.AnalysisRoleList.ToDictionary(r => r.AnalysisSymbol.Name, StringComparer.Ordinal);
        foreach (var choice in choices)
        {
            if (!roles.Remove(choice.Role, out var role))
                throw new InvalidOperationException($"Unknown or repeated application role '{choice.Role}'.");
            var domain = rows.AnalysisRoleDomainList.SingleOrDefault(r => r.AnalysisRole == role)?.Table
                ?? throw new InvalidOperationException($"Role '{choice.Role}' needs a declared domain '{role.Domain.Name}'.");
            var key = source.AttributeList.SingleOrDefault(a => a.Table == domain && a.IsKey == "true");
            if (key == null || key.IsNullable == "true")
                throw new InvalidOperationException($"Expected one non-null key for '{domain.Name}'.");
            // Existing measure relationships are part of the model. Never
            // let an extension silently substitute one for the saved route.
            if (!choice.Unresolved)
                foreach (var link in source.RelationshipList.Where(l => l.ToTable == domain && l.ExplicitFilterPath == null))
                    if (!ScriptRelationships.IsDirect(source, link) || !choice.Routes.Any(r =>
                        r.Table == link.FromTable.Name && r.Column == link.FromAttribute.Name && r.UnknownMember == null))
                        throw new InvalidOperationException($"Active path from '{link.FromTable.Name}' conflicts with the application of '{choice.Role}'.");
            if (choice.Independent)
                rows.AnalysisIndependentRoleList.Add(new() { Id = role.Id + ":independent", AnalysisRoleMap = map, AnalysisRole = role });
            else if (choice.Unresolved)
                rows.AnalysisUnresolvedRoleList.Add(new() { Id = role.Id + ":unresolved", AnalysisRoleMap = map, AnalysisRole = role });
            else
            {
                var visited = new HashSet<Table>();
                foreach (var route in choice.Routes)
                {
                    var column = source.AttributeList.SingleOrDefault(a => a.Table.AnalyticsModel == program.AnalyticsModel &&
                        a.Table.Name == route.Table && a.Name == route.Column);
                    if (column == null || !(source.FactTableList.Any(f => f.TableKind == column.Table.TableKind)
                            || source.InputTableList.Any(t => t.TableKind == column.Table.TableKind)) ||
                        column.IsNullable == "true" && route.UnknownMember == null ||
                        !ScriptRelationships.CompatibleKeys(column.DataTypeId, key.DataTypeId))
                        throw new InvalidOperationException($"Expected a non-null source key '{route.Table}.{route.Column}' compatible with '{domain.Name}'.");
                    if (!visited.Add(column.Table))
                        throw new InvalidOperationException($"Role '{choice.Role}' has multiple paths from '{route.Table}'.");
                    var link = new AnalysisRoleRoute
                    {
                        Id = role.Id + ":via:" + column.Id, AnalysisRoleMap = map, AnalysisRole = role, Attribute = column
                    };
                    rows.AnalysisRoleRouteList.Add(link);
                    switch (route.UnknownMember)
                    {
                        case null:
                            rows.AnalysisStrictReferenceList.Add(new() { Id = link.Id + ":strict", AnalysisRoleRoute = link });
                            break;
                        case string text when key.DataTypeId == "meta:type:String":
                            rows.AnalysisUnknownTextKeyList.Add(new() { Id = link.Id + ":text", AnalysisRoleRoute = link, KeyValue = text });
                            break;
                        case long n when key.DataTypeId == "meta:type:Int64" ||
                                         key.DataTypeId == "meta:type:Int32" && n is >= int.MinValue and <= int.MaxValue:
                            rows.AnalysisUnknownIntegerKeyList.Add(new() { Id = link.Id + ":integer", AnalysisRoleRoute = link,
                                KeyValue = n.ToString(CultureInfo.InvariantCulture) });
                            break;
                        default:
                            throw new InvalidOperationException($"Unknown member must be a key of '{domain.Name}'.");
                    }
                }
            }
        }
        if (roles.Count > 0) throw new InvalidOperationException($"Specify how to apply role '{roles.Keys.First()}', or mark it unresolved.");
    }

    internal static IReadOnlyList<RoleChoice> Read(MetaAnalyticsModel m)
    {
        static InvalidOperationException Invalid() => new("Incomplete or inconsistent stored role application.");
        var routes = m.AnalysisRoleRouteList;
        var independent = m.AnalysisIndependentRoleList;
        var unresolved = m.AnalysisUnresolvedRoleList;
        var policies = new Dictionary<AnalysisRoleRoute, object?>();
        foreach (var p in m.AnalysisStrictReferenceList)
            if (!policies.TryAdd(p.AnalysisRoleRoute, null)) throw Invalid();
        foreach (var p in m.AnalysisUnknownIntegerKeyList)
            if (!long.TryParse(p.KeyValue, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var key) ||
                key.ToString(CultureInfo.InvariantCulture) != p.KeyValue || !policies.TryAdd(p.AnalysisRoleRoute, key)) throw Invalid();
        foreach (var p in m.AnalysisUnknownTextKeyList)
            if (p.KeyValue == null || !policies.TryAdd(p.AnalysisRoleRoute, p.KeyValue)) throw Invalid();

        if (m.AnalysisRoleMapList.Count == 0 && routes.Count + independent.Count + unresolved.Count + policies.Count == 0)
            return [];
        var map = m.AnalysisRoleMapList.SingleOrDefault();
        if (map == null || m.AnalysisProgramList.SingleOrDefault() != map.AnalysisProgram || m.AnalysisRoleList.Count == 0 ||
            routes.Any(r => r.AnalysisRoleMap != map || !m.AnalysisRoleList.Contains(r.AnalysisRole) || !m.AttributeList.Contains(r.Attribute)) ||
            independent.Any(r => r.AnalysisRoleMap != map || !m.AnalysisRoleList.Contains(r.AnalysisRole)) ||
            unresolved.Any(r => r.AnalysisRoleMap != map || !m.AnalysisRoleList.Contains(r.AnalysisRole))) throw Invalid();

        var choices = new List<RoleChoice>();
        foreach (var role in m.AnalysisRoleList)
        {
            var paths = new List<RoleRoute>();
            foreach (var r in routes.Where(r => r.AnalysisRole == role))
            {
                if (!policies.Remove(r, out var fallback)) throw Invalid();
                paths.Add(new(r.Attribute.Table.Name, r.Attribute.Name, fallback));
            }
            int free = independent.Count(r => r.AnalysisRole == role);
            int pending = unresolved.Count(r => r.AnalysisRole == role);
            if (free + pending + Math.Min(paths.Count, 1) != 1) throw Invalid();
            var use = free == 1 ? RoleUse.Independent : pending == 1 ? RoleUse.Unresolved : RoleUse.Associated;
            choices.Add(new(role.AnalysisSymbol.Name, role.Domain.Name, use, paths));
        }
        if (policies.Count != 0) throw Invalid();
        return choices;
    }
}
