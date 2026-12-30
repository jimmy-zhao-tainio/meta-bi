using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string Reachable(DependencyGraph graph, Func<string, string> hierarchy,
        Func<string, string> members, Func<string, string> current, string count, Func<string, string> named)
    {
        var keys = members(graph.KeyId);
        var roots = named($"Filter({members(graph.ConsumerKeyId)}, {current(graph.RootFlagId)} = TRUE)");
        var consumer = hierarchy(graph.ConsumerKeyId);
        var mirror = $"LinkMember({hierarchy(graph.KeyId)}.CurrentMember, {consumer})";
        string Targets(string sources) => named($"Filter({keys}, Sum({sources}, {count}) > 0)");

        // Each named generation retains the report roots. Filtering target
        // members gives one copy per key even with cycles and converging paths.
        var reached = Targets(roots);
        for (int step = 1; step < graph.Capacity; step++)
            reached = Targets(named($"Union({roots}, Generate({reached}, {{{mirror}}}))"));
        var overflow = FormattableString.Invariant($"Count({keys}) > {graph.Capacity}");
        return $"Head({reached}, IIF({overflow}, Error(\"Dependency graph capacity exceeded\"), Count({reached})))";
    }

    private static string DirectNames(DependencyGraph graph, Func<string, string> hierarchy,
        Func<string, string> members, Func<string, string> current, string count)
    {
        var key = hierarchy(graph.KeyId);
        var source = $"LinkMember({key}.CurrentMember, {hierarchy(graph.ConsumerKeyId)})";
        var keys = members(graph.KeyId);
        var overflow = FormattableString.Invariant($"Count({keys}) > {graph.Capacity}");
        // Capture the source on the consumer dimension before traversing all
        // target measures, including those outside the displayed unit.
        var linked = $"Order(Filter({keys}, {count} > 0), {current(graph.PositionId)}, BASC)";
        var names = $"Generate({{{source}}}, Generate({linked}, CStr({current(graph.NameId)}), \", \"))";
        return $"IIF({overflow}, Error(\"Dependency graph capacity exceeded\"), " +
            $"IIF(({count}, {key}.DefaultMember, {source}) > 0, {names} HINT STRICT, NULL))";
    }
}
