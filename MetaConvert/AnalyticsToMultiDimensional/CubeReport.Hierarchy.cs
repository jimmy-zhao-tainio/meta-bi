using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string Relatives(FamilyReading family, Func<string,string> hierarchy, Func<string,string> members,
        Func<string,string> current, IReadOnlyDictionary<string,string> measures, Func<string,string,string> define)
    {
        var key = hierarchy(family.KeyId);
        var all = members(family.KeyId);
        var id = current(family.KeyId);
        var parent = current(family.ParentId);
        var marker = family.RootMarker.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var first = define("__ByParent", $"IIF({parent} = {marker}, NULL, {parent})");
        var link = $"StrToMember(\"{key.Replace("\"","\"\"")}.&[\" + CStr({first}) + \"]\", CONSTRAINED)";
        var chain = new List<string> { first };
        // One extra step witnesses overflow, including a cycle. The server
        // resolves the parent key again after every refresh.
        for (int i = 0; i < family.MaxDepth; i++)
            chain.Add(define("__ByParent", $"IIF(IsEmpty({first}), NULL, ({chain[^1]}, {link}) HINT STRICT)"));
        var missing = $"Count(Filter({all} AS __ByChild, {parent} <> {marker} AND " +
            $"Count(Filter({all}, {id} = ({first}, __ByChild.Current.Item(0)))) = 0))";
        var invalid = define("__ByInvalid", $"IIF({missing} > 0, 1, " +
            $"Count(Filter({all}, {id} = {marker} OR NOT IsEmpty({chain[^1]}))) HINT STRICT)");
        var anchor = "__ByAnchor.Current.Item(0)";
        var origin = anchor + ".Properties(\"KEY0\", TYPED)";
        var path = chain.Take(family.MaxDepth);
        var condition = family.Relation switch
        {
            Kin.Descendants => string.Join(" OR ", path.Select(p => $"(NOT IsEmpty({p}) AND {p} = {origin})")),
            Kin.Ancestors => string.Join(" OR ", path.Select(p => $"(NOT IsEmpty(({p}, {anchor})) AND ({p}, {anchor}) = {id})")),
            Kin.Siblings => $"NOT IsEmpty({first}) AND {id} <> {origin} AND {first} = ({first}, {anchor})",
            _ => throw new InvalidOperationException("Unsupported hierarchy navigation.")
        };
        var selected = $"Filter({all}, {condition})";
        var value = family.MeasureId == null ? $"Count({selected})" : $"Sum({selected}, {measures[family.MeasureId]})";
        return $"IIF({invalid} > 0, Error(\"Invalid parent hierarchy\"), Sum({{{key}.CurrentMember}} AS __ByAnchor, {value}) HINT STRICT)";
    }
}
