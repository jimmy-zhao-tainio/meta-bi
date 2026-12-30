using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string GraphKeys(DependencyGraph graph, string key, Func<string, string> population)
    {
        var all = population($"ALL({key})");
        var overflow = FormattableString.Invariant($"COUNTROWS({all}) > {graph.Capacity}");
        return population($"FILTER({all}, IF({overflow}, ERROR(\"Dependency graph capacity exceeded\"), TRUE()))");
    }

    private static string Reachable(DependencyGraph graph, Func<string, string> column,
        Func<string, string> measure, Func<string, string> population)
    {
        var keys = GraphKeys(graph, column(graph.KeyId), population);
        var consumer = column(graph.ConsumerKeyId);
        var roots = population($"FILTER(ALL({consumer}), CALCULATE(SELECTEDVALUE({column(graph.RootFlagId)})))");
        var count = measure(graph.CountId);
        string Targets(string sources) =>
            population($"FILTER({keys}, CALCULATE({count}, TREATAS({sources}, {consumer})) > 0)");

        // Retaining the reports as sources preserves shorter paths at each step.
        // Any reachable target has a simple path of at most the domain size.
        var reached = Targets(roots);
        for (int step = 1; step < graph.Capacity; step++)
            reached = Targets($"UNION({roots}, {reached})");
        return reached;
    }

    private static string DirectNames(DependencyGraph graph, Func<string, string> column,
        Func<string, string> measure, Func<string, string> population)
    {
        var key = column(graph.KeyId);
        var keys = GraphKeys(graph, key, population);
        // Only the source is selected by the report. Targets span every unit.
        var targets = population($"ADDCOLUMNS({keys}, \"@ByName\", CALCULATE(SELECTEDVALUE({column(graph.NameId)})), " +
            $"\"@ByPosition\", CALCULATE(SELECTEDVALUE({column(graph.PositionId)})))");
        return $"VAR __BySource = {key} VAR __ByTargets = FILTER({targets}, VAR __ByTarget = {key} " +
            $"RETURN CALCULATE({measure(graph.CountId)}, {column(graph.ConsumerKeyId)} = __BySource, {key} = __ByTarget) > 0) " +
            "RETURN IF(ISEMPTY(__ByTargets), BLANK(), CONCATENATEX(__ByTargets, [@ByName], \", \", [@ByPosition], ASC))";
    }
}
