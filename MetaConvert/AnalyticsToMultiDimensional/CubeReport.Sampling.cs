using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string SampleRows(SampledMembers sample, Func<string, string> hierarchy,
        Func<string, string> members, Func<string, string> current, Func<string, string> named)
    {
        var keys = members(sample.KeyId);
        var feed = current(sample.PositionId);
        var checks = new List<string>();
        var draws = new List<string>();
        string? groups = null;
        if (sample.StratumId is { } id)
        {
            // Generate drops duplicates, retaining the first feed occurrence.
            groups = named($"Generate(Order({keys}, {feed}, BASC), {{{hierarchy(id)}.CurrentMember}})");
            checks.Add($"Count({groups}) = {sample.Groups.Count}");
        }
        for (int i = 0; i < sample.Groups.Count; i++)
        {
            var group = sample.Groups[i];
            var rows = groups == null ? keys : $"Exists({keys}, Subset({groups}, {i}, 1))";
            var ordered = named($"Order({rows}, {feed}, BASC)");
            checks.Add($"Count({ordered}) = {group.Size}");
            var picks = group.Positions.Select(p => $"Subset({ordered}, {p}, 1)");
            var listed = group.Positions.Count == 0 ? $"Head({ordered}, 0)" : $"{{{string.Join(", ", picks)}}}";
            draws.Add(group.Exclude ? $"Except({ordered}, {listed})" : listed);
        }
        var result = named($"{{{string.Join(", ", draws)}}}");
        return named($"Head({result}, IIF({string.Join(" AND ", checks)}, Count({result}), Error(\"Sampling frame changed\")))");
    }
}
