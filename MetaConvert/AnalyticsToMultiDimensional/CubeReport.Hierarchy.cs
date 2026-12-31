using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static (List<string> Chain, string Invalid) ParentPaths(ParentChain family, Func<string,string> hierarchy,
        Func<string,string> members, Func<string,string> current, Func<string,string,string> define)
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
        return (chain, invalid);
    }

    private static string Outline(HierarchyRows layout, string? expanded, Func<string,string> hierarchy,
        Func<string,string> members, Func<string,string> current, Func<string,string,string> define)
    {
        var (chain, invalid) = ParentPaths(layout.Chain, hierarchy, members, current, define);
        var id = current(layout.KeyId);
        var parents = chain.Take(layout.Chain.MaxDepth).ToArray();
        var visible = expanded == null ? "1 = 1" : string.Join(" AND ", parents.Select(p =>
            $"(IsEmpty({p}) OR Count(Filter({expanded}, {id} = ({p}, __ByNode.Current.Item(0)))) > 0)"));
        var rows = $"Filter({members(layout.KeyId)} AS __ByNode, " +
            $"IIF({invalid} > 0, Error(\"Invalid parent hierarchy\"), {visible}))";

        var depth = define("__ByDepth", string.Join(" + ", parents.Select(p => $"IIF(IsEmpty({p}), 0, 1)")));
        var up = parents.Prepend(id).ToArray();
        // Stable sorts from the last component to the first. Distinguish an
        // absent level from a zero or negative sibling key.
        for (int i = up.Length - 1; i >= 0; --i)
        {
            var choices = string.Join(" ", up.Take(up.Length - i).Select((p, j) => $"WHEN {depth} = {j + i} THEN {p}"));
            var level = define("__ByLevel", $"CASE {choices} ELSE NULL END");
            rows = $"Order({rows}, {level}, BASC)";
            if (i > 0) rows = $"Order({rows}, IIF(IsEmpty({level}), 0, 1), BASC)";
        }
        return rows;
    }

    private static string Relatives(FamilyReading family, Func<string,string> hierarchy, Func<string,string> members,
        Func<string,string> current, IReadOnlyDictionary<string,string> measures, Func<string,string,string> define)
    {
        var (chain, invalid) = ParentPaths(family.Chain, hierarchy, members, current, define);
        var key = hierarchy(family.KeyId);
        var all = members(family.KeyId);
        var id = current(family.KeyId);
        var first = chain[0];
        var anchor = "__ByAnchor.Current.Item(0)";
        var origin = anchor + ".Properties(\"KEY0\", TYPED)";
        var path = chain.Take(family.MaxDepth);
        if (family.Generation is int distance)
            path = path.Skip(distance - 1).Take(1);
        var condition = family.Relation switch
        {
            Kin.Descendants or Kin.Ancestors when !path.Any() => "1 = 0",
            Kin.Descendants => string.Join(" OR ", path.Select(p => $"(NOT IsEmpty({p}) AND {p} = {origin})")),
            Kin.Ancestors => string.Join(" OR ", path.Select(p => $"(NOT IsEmpty(({p}, {anchor})) AND ({p}, {anchor}) = {id})")),
            Kin.Siblings => $"NOT IsEmpty({first}) AND {id} <> {origin} AND {first} = ({first}, {anchor})",
            _ => throw new InvalidOperationException("Unsupported hierarchy navigation.")
        };
        var selected = $"Filter({all}, {condition})";
        var value = (family.Operation, family.MeasureId) switch
        {
            (SetOperation.One, null) => $"IIF(Count({selected}) = 1, ({selected}).Item(0).Item(0).Properties(\"KEY0\", TYPED) HINT STRICT, NULL)",
            (SetOperation.Count, null) => $"Count({selected})",
            (SetOperation.Sum, { } measure) => $"Sum({selected}, {measures[measure]})",
            _ => throw new InvalidOperationException("Unsupported hierarchy reduction.")
        };
        return $"IIF({invalid} > 0, Error(\"Invalid parent hierarchy\"), Sum({{{key}.CurrentMember}} AS __ByAnchor, {value}) HINT STRICT)";
    }
}
