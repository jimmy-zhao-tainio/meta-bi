namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private static ItemShape? CommonShape(ItemShape? a, ItemShape? b)
    {
        if (a == b) return a;
        if (a?.Fields is { } left && b?.Fields is { } right)
            return new ItemShape(Fields: left.Keys.Intersect(right.Keys).ToDictionary(k => k,
                k => CommonShape(left[k], right[k])));
        if ((a?.Domain ?? b?.Domain) is not { } domain) return null;
        if (a?.Domain == null || b?.Domain == null)
            throw Fail($"Cannot combine members of '{domain}' with non-members.");
        Compatible(a.Domain, b.Domain);
        return new ItemShape(a.Axis == b.Axis ? a.Axis : null, domain);
    }
}
