using A = MetaAnalytics;
using M = MetaAnalyticsMdx;

namespace MetaConvert.AnalyticsToMultiDimensional;

/// <summary>Constructs published cube calculations from the projected Analytics
/// workspace. The correspondence owns admission, output identities and metadata.</summary>
public sealed partial class MeasureMdx
{
    private readonly A.MetaAnalyticsModel source;
    private readonly Dictionary<string, Definition> calculations = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SetDefinition> sets = new(StringComparer.Ordinal);
    private sealed record SetDefinition(string Name, Expr Value);
    private sealed record Definition(string Name, Expr Formula, string? Format, bool Hidden);

    public MeasureMdx(A.MetaAnalyticsModel source)
    {
        ArgumentNullException.ThrowIfNull(source);
        this.source = source;
        DefineScalars();
        DefineCalendars();
        DefineKeyedMeasures();
        DefineRoles();
        DefinePopulations();
    }

    public M.MetaAnalyticsMdxModel Calculation(string id)
        => BuildCalculation(id).Model;

    private Graph BuildCalculation(string id)
    {
        if (!calculations.TryGetValue(id, out var item))
            throw new InvalidOperationException($"No MDX calculation corresponds to '{id}'.");
        var graph = new Graph();
        graph.Member(item.Name, item.Formula, item.Format, item.Hidden);
        return graph;
    }

    public M.MetaAnalyticsMdxModel NamedSet(string id)
        => BuildSet(id).Model;

    private Graph BuildSet(string id)
    {
        if (!sets.TryGetValue(id, out var set))
            throw new InvalidOperationException($"No MDX named set corresponds to '{id}'.");
        var graph = new Graph();
        graph.Expression(set.Value);
        return graph;
    }

    private void Publish(A.Measure measure, Expr formula) =>
        calculations.Add(measure.Id, new(measure.Name, formula, measure.FormatString, Flag(measure.IsHidden)));

    private static bool Flag(string? text) => string.Equals(text, "true", StringComparison.OrdinalIgnoreCase);

    // CubeMeasureBinding changes hidden physical names, never calculated member names.
    private static Expr Read(A.Measure measure) =>
        Member(measure.SourceAttribute != null && Flag(measure.IsHidden)
            ? measure.Name.Replace('(', '_').Replace(')', '_') : measure.Name);

    private static Expr Hierarchy(A.Relationship r) => Column(r.ToTable.Name, r.ToAttribute.Name);
    private static Expr KeyLevel(A.Relationship r) => Property(Hierarchy(r), r.ToAttribute.Name, true);
    private static Expr Current(A.Relationship r) => Property(Hierarchy(r), "CurrentMember");
    private static Expr NonEmpty(Expr set, Expr measure) => Call("NonEmpty", set, Set(measure));
}
