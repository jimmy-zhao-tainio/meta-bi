using System.Globalization;
using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static (string Tree, string Invalid, List<string> Path) ParentPaths(ParentChain reading,
        Func<string, string> column, Func<string, string> population)
    {
        var key = column(reading.KeyId);
        var parent = column(reading.ParentId);
        var root = reading.RootMarker.ToString(CultureInfo.InvariantCulture);

        // One link beyond the deepest permitted ancestor must be the root
        // marker. Preserve a missing lookup as BLANK, distinct from marker 0.
        var steps = new List<string>();
        var fields = new List<string>();
        var path = new List<string> { parent };
        var link = parent;
        for (int i = 1; i <= reading.MaxDepth; i++)
        {
            var next = $"__ByUp{i}";
            steps.Add($"VAR {next} = IF(ISBLANK({link}) || {link} == {root}, {link}, LOOKUPVALUE({parent}, {key}, {link}))");
            if (i < reading.MaxDepth)
            {
                fields.Add($"\"@ByUp{i}\", {next}");
                path.Add($"[@ByUp{i}]");
            }
            link = next;
        }
        fields.Add($"\"@ByValid\", NOT ISBLANK({key}) && NOT ({key} == {root}) && {link} == {root}");
        var build = steps.Count == 0 ? "" : string.Join(" ", steps) + " RETURN ";
        var tree = population($"GENERATE(ALL({key}, {parent}), {build}ROW({string.Join(", ", fields)}))");
        var invalid = population($"FILTER({tree}, NOT [@ByValid])");
        return (tree, invalid, path);
    }

    private static (string Rows, string Order) Outline(HierarchyRows layout, string label, string? expanded,
        Func<string, string> column, Func<string, string> population)
    {
        var (tree, invalid, path) = ParentPaths(layout.Chain, column, population);
        var key = column(layout.KeyId);
        var root = layout.Chain.RootMarker.ToString(CultureInfo.InvariantCulture);
        var visible = expanded == null ? "TRUE()" : string.Join(" && ",
            path.Select(p => $"({p} == {root} || {p} IN {expanded})"));
        var displayed = $"FILTER({tree}, IF(ISEMPTY({invalid}), {visible}, ERROR(\"Invalid hierarchy\")))";
        var rows = $"FILTER(ALL({key}), {key} IN SELECTCOLUMNS({displayed}, \"@ByKey\", {key}))";

        // Transpose the chain to root-first keys. Keep each level numeric,
        // with a separate presence test so the parent precedes a negative key.
        var depth = string.Join(" + ", path.Select(p => $"INT(NOT ({p} == {root}))"));
        var levels = new List<string>();
        var order = new List<string>();
        var up = path.Prepend(key).ToArray();
        for (int i = 0; i < up.Length; ++i)
        {
            var choices = string.Join(", ", up.Take(up.Length - i).Select((p, j) => $"{j + i}, {p}"));
            levels.Add($"\"@ByLevel{i}\", SWITCH(__ByDepth, {choices})");
        }
        var keys = population($"GENERATE({tree}, VAR __ByDepth = {depth} RETURN ROW({string.Join(", ", levels)}))");
        for (int i = 0; i < up.Length; ++i)
        {
            var level = $"(VAR __ByRow = {label} RETURN MAXX(FILTER({keys}, {key} == __ByRow), [@ByLevel{i}]))";
            if (i > 0) order.Add($"ISBLANK({level}) DESC");
            order.Add($"{level} ASC");
        }
        return (rows, string.Join(", ", order));
    }

    private static string ReadFamily(FamilyReading reading, Func<string, string> column,
        Func<string, string> measure, Func<string, string> population)
    {
        var (tree, invalid, path) = ParentPaths(reading.Chain, column, population);
        var key = column(reading.KeyId);
        var parent = column(reading.ParentId);
        var root = reading.RootMarker.ToString(CultureInfo.InvariantCulture);

        var vars = $"VAR __ByHere = {key} ";
        // Validate the entire chain even when only one generation is requested.
        if (reading.Generation is int distance)
            path = path.Skip(distance - 1).Take(1).ToList();
        string match;
        switch (reading.Relation)
        {
            case Kin.Descendants or Kin.Ancestors when path.Count == 0:
                match = "FALSE()";
                break;
            case Kin.Descendants:
                match = $"__ByHere IN {{{string.Join(", ", path)}}}";
                break;
            case Kin.Ancestors:
                vars += $"VAR __BySelf = FILTER({tree}, {key} == __ByHere) ";
                var parents = path.Select(p => $"MAXX(__BySelf, {p})");
                vars += $"VAR __ByAncestors = {{{string.Join(", ", parents)}}} ";
                match = $"{key} IN __ByAncestors";
                break;
            case Kin.Siblings:
                vars += $"VAR __ByParent = LOOKUPVALUE({parent}, {key}, __ByHere) ";
                match = $"__ByParent <> {root} && {parent} == __ByParent";
                break;
            default:
                throw new InvalidOperationException("Unsupported hierarchy relation.");
        }
        vars += $"VAR __ByFamily = FILTER({tree}, {key} <> __ByHere && ({match})) ";
        var result = (reading.Operation, reading.MeasureId) switch
        {
            (SetOperation.One, null) => $"IF(COUNTROWS(__ByFamily) = 1, MAXX(__ByFamily, {key}))",
            (SetOperation.Count, null) => "COUNTROWS(__ByFamily) + 0",
            (SetOperation.Sum, { } id) =>
                $"CALCULATE({measure(id)}, TREATAS(SELECTCOLUMNS(__ByFamily, \"@ByKey\", {key}), {key}))",
            _ => throw new InvalidOperationException("Unsupported hierarchy reduction.")
        };
        return $"({vars}RETURN IF(ISEMPTY({invalid}), {result}, " +
            "ERROR(\"Invalid hierarchy: missing parent, circular link, root marker collision or depth limit exceeded.\")))";
    }
}
