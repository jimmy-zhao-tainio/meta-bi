using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string SampleRows(SampledMembers sample, Func<string, string> column,
        Func<string, string> population)
    {
        var key = column(sample.KeyId);
        var position = column(sample.PositionId);
        var feed = $"CALCULATE(SELECTEDVALUE({position}))";
        var all = population($"ALL({key})");
        var checks = new List<string>();
        var draws = new List<string>();
        string? groups = null;
        if (sample.StratumId is { } id)
        {
            groups = population($"ADDCOLUMNS(ALL({column(id)}), \"@ByFirst\", CALCULATE(MIN({position})))");
            checks.Add($"COUNTROWS({groups}) = {sample.Groups.Count}");
        }
        for (int i = 0; i < sample.Groups.Count; i++)
        {
            var group = sample.Groups[i];
            var rows = all;
            if (groups != null)
            {
                var stratum = column(sample.StratumId!);
                var one = $"TOPN(1, TOPN({i + 1}, {groups}, [@ByFirst], ASC), [@ByFirst], DESC)";
                var at = population($"MAXX({one}, {stratum})");
                rows = population($"FILTER({all}, CALCULATE(SELECTEDVALUE({stratum})) == {at})");
            }
            checks.Add($"COUNTROWS({rows}) = {group.Size}");
            var picks = group.Positions.Select(p =>
                $"TOPN(1, TOPN({p + 1}, {rows}, {feed}, ASC), {feed}, DESC)").ToArray();
            var listed = picks.Length == 0 ? $"FILTER({rows}, FALSE())" : Union(picks);
            draws.Add(group.Exclude ? $"EXCEPT({rows}, {listed})" : listed);
        }
        static string Union(IReadOnlyList<string> sets) => sets.Count == 1 ? sets[0] : $"UNION({string.Join(", ", sets)})";
        var valid = population(string.Join(" && ", checks));
        var result = population(Union(draws));
        // Check the whole frame once, before the set is used by a consumer.
        return population($"TOPN(IF({valid}, COUNTROWS({result}) + 0, ERROR(\"Sampling frame changed\")), {result}, {key}, ASC)");
    }
}
