using System.Globalization;
using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string ReadFamily(FamilyReading reading, Func<string, string> column,
        Func<string, string> measure, Func<string, string> population)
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

        var vars = $"VAR __ByHere = {key} ";
        string match;
        switch (reading.Relation)
        {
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
        var result = reading.MeasureId is { } id
            ? $"CALCULATE({measure(id)}, TREATAS(SELECTCOLUMNS(__ByFamily, \"@ByKey\", {key}), {key}))"
            : "COUNTROWS(__ByFamily) + 0";
        return $"({vars}RETURN IF(ISEMPTY({invalid}), {result}, " +
            "ERROR(\"Invalid hierarchy: missing parent, circular link, root marker collision or depth limit exceeded.\")))";
    }
}
