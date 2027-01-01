namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private static ItemShape? CommonShape(ItemShape? a, ItemShape? b)
    {
        if (a == b) return a;
        // Retaining only common field names would turn the other coordinates
        // into raw column lookups when the set is used to restrict a fact.
        static IEnumerable<string> RoleFields(ItemShape? item) =>
            item?.Fields?.Where(p => p.Value?.Domain != null).Select(p => p.Key) ?? [];
        if (!RoleFields(a).SequenceEqual(RoleFields(b)))
            throw Fail("Both sides of a tuple operation require the same roles in the same order.");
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
