using System.Globalization;
using System.Text;
using MetaAnalytics.Script.Analysis;

namespace MetaAnalytics.Script;

// One contract describes the supplied relations. A reference is stored using
// the ordinary analytical role, its domain and the exact attribute it follows.
internal static class TableModel
{
    internal static string Qualified(string table, string column) =>
        PlanWriter.Subject(table) + "." + PlanWriter.Name(column);

    internal static Dictionary<(string Table, string Column), string> References(Plan plan)
    {
        var result = new Dictionary<(string, string), string>();
        foreach (var choice in plan.Choices)
            if (choice.Routes is [{ UnknownMember: null } route] &&
                choice.Role == Qualified(route.Table, route.Column))
                result.Add((route.Table, route.Column), choice.Role);
        return result;
    }

    internal static string Export(MetaAnalyticsModel m)
    {
        var owner = m.AnalyticsModelList.Single();
        var input = m.InputTableList.Single();
        if (m.TableList.Count == 0 || m.TableList.Any(t => t.TableKind != input.TableKind || t.AnalyticsModel != owner)
            || m.MeasureList.Count != 0 || m.RelationshipList.Count != 0 || m.HierarchyList.Count != 0)
            throw new InvalidOperationException("Expected a single input model with its analytical declarations.");
        var plan = m.AnalysisProgramList.Count == 0 ? null : AnalysisReader.Read(m);
        var domains = new Dictionary<Attribute, string>();
        var symbols = new HashSet<AnalysisSymbol>();
        if (plan == null) RoleApplications.Read(m);
        else
        {
            var references = References(plan);
            var catalogues = m.AnalysisRoleDomainList.ToDictionary(d => d.AnalysisRole, d => d.Table);
            foreach (var route in m.AnalysisRoleRouteList)
            {
                var column = route.Attribute;
                var role = route.AnalysisRole;
                if (references.GetValueOrDefault((column.Table.Name, column.Name)) != role.AnalysisSymbol.Name) continue;
                domains.Add(column, PlanWriter.Name(catalogues[role].Name));
                symbols.Add(role.AnalysisSymbol);
            }
        }
        var result = new StringBuilder("model ").AppendLine(PlanWriter.Name(owner.Name)).AppendLine();
        foreach (var table in m.TableList.OrderBy(t => t.Name, StringComparer.Ordinal))
        {
            var fields = m.AttributeList.Where(a => a.Table == table)
                .OrderBy(a => int.Parse(a.Ordinal!, CultureInfo.InvariantCulture))
                .Select(a => ScriptEmitter.FormatField(a, domains.GetValueOrDefault(a), tableSyntax: true));
            result.Append("table ").Append(PlanWriter.Name(table.Name))
                .Append('(').AppendJoin(", ", fields).AppendLine(")");
        }
        if (plan != null) result.Append(PlanWriter.TableBody(plan, symbols));
        return result.ToString();
    }

    // Only the private projection copy acquires engine table kinds. A catalogue
    // can itself have observations. ProjectRoutes gives each use its own axis.
    internal static void Prepare(MetaAnalyticsModel m)
    {
        if (m.InputTableList.Count == 0) return;
        var input = m.InputTableList.Single();
        var catalogues = m.AnalysisRoleDomainList.Select(d => d.Table).ToHashSet();
        var observed = m.AnalysisRoleRouteList.Select(r => r.Attribute.Table).ToHashSet();
        var uses = m.AnalysisReferenceList.Select(r => r.AnalysisSymbol).ToHashSet();
        observed.UnionWith(m.AnalysisSourceList.Where(s => uses.Contains(s.AnalysisSymbol)).Select(s => s.Table));
        foreach (var group in m.TableList.Where(t => t.TableKind == input.TableKind)
            .GroupBy(t => catalogues.Contains(t) && !observed.Contains(t)))
        {
            var kind = new TableKind { Id = input.Id + (group.Key ? ":catalogue" : ":observations") };
            m.TableKindList.Add(kind);
            if (group.Key) m.DimensionTableList.Add(new() { Id = kind.Id + ":type", TableKind = kind });
            else m.FactTableList.Add(new() { Id = kind.Id + ":type", TableKind = kind });
            foreach (var table in group) table.TableKind = kind;
        }
        m.InputTableList.Remove(input);
        m.TableKindList.Remove(input.TableKind);
    }
}
