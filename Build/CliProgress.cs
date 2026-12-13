using System.Diagnostics;

// Private to a single parent/child invocation. Only the host renders progress.
// The token distinguishes count updates from normal output, including SQL diagnostics.
internal readonly record struct CliProgress(string Label, int Completed, int Total, string? Detail)
{
    private const string Variable = "META_CLI_PROGRESS_TOKEN";
    private static readonly string? Parent = Environment.GetEnvironmentVariable(Variable);

    public static bool IsForwarded => !string.IsNullOrEmpty(Parent);

    public static string Enable(ProcessStartInfo start)
    {
        var token = Guid.NewGuid().ToString("N");
        start.Environment[Variable] = token;
        return token;
    }

    public static void Report(string label, int completed, int total, string? detail = null)
    {
        if (IsForwarded)
            Console.Out.WriteLine(FormattableString.Invariant($"{Parent}\t{label}\t{completed}\t{total}\t{detail}"));
    }

    public static bool TryRead(string line, string token, out CliProgress progress)
    {
        progress = default;
        if (!line.StartsWith(token, StringComparison.Ordinal) ||
            line.Split('\t') is not [var id, var label, var current, var count, var detail] ||
            id != token || !int.TryParse(current, out var completed) || !int.TryParse(count, out var total) ||
            completed < 0 || completed > total)
            return false;
        progress = new(label, completed, total, detail.Length == 0 ? null : detail);
        return true;
    }
}
