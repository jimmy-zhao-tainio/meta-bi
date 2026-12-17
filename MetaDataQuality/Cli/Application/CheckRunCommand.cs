using MetaCli.Core;
using MetaDataQuality.SqlServer;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

// Direct execution and the Mesh run step share the same progress and summaries.
internal static class CheckRunCommand
{
    public static async Task ExecuteAsync(SqlCheckRunner runner, IEnumerable<string> sources,
        int parallelism, int timeoutSeconds, Action<string> info, CancellationToken token,
        ApplicationTools? reports = null)
    {
        var failed = false;
        var missingCounts = false;
        foreach (var source in sources)
        {
            token.ThrowIfCancellationRequested();
            using var log = reports?.OpenLog("meta-data-quality");
            void Write(string line)
            {
                log?.WriteLine(line);
                info(line);
            }

            Write($"{source}:");
            CheckRunSummary result;
            try
            {
                using var progress = new CommandProgress(reports?.Verbose == true ? Write : info);
                progress.Report(new("Planning checks", 0, 0, null));
                result = await runner.RunAsync(source, parallelism, timeoutSeconds, token,
                    p => progress.Report(new("Checks", p.Completed, p.Total, p.Active > 0 ? $"{p.Active} running" : null)));
            }
            catch (Exception ex) when (reports is not null && !token.IsCancellationRequested &&
                                       ex is SqlException or InvalidOperationException)
            {
                // A failed source must not prevent the rest of the application from refreshing.
                Write($"  Cannot run registered checks. {ex.Message}");
                failed = true;
                continue;
            }

            var tables = result.TablesCounted + result.TablesUnavailable;
            if (result.Finished + result.Skipped > 0 || tables == 0)
            {
                var counts = new List<string> { $"{result.Succeeded} succeeded" };
                if (result.Errors > 0) counts.Add(result.Errors == 1 ? "1 error" : $"{result.Errors} errors");
                if (result.TimedOut > 0) counts.Add($"{result.TimedOut} timed out");
                if (result.Skipped > 0) counts.Add($"{result.Skipped} skipped");
                Write($"  Run {result.RunId}: {string.Join(", ", counts)}");
            }
            if (tables > 0)
                Write($"  Table counts: {result.TablesCounted}/{tables} recorded");
            if (result.TablesUnavailable > 0)
            {
                missingCounts = true;
                Write($"  Unavailable: {result.TablesUnavailable}");
                Write($"  SELECT SchemaName, TableName FROM MetaDQ.dbo.TableCountHistory WHERE RunId = {result.RunId} AND EstimatedRows IS NULL;");
            }
            if (result.CriticalAlarms > 0) Write($"  Critical alarms: {result.CriticalAlarms}");
            if (result.Warnings > 0) Write($"  Warnings: {result.Warnings}");
            if (result.TimedOut > 0 || result.Skipped > 0)
                Write("  Timed-out checks are skipped until a manual retry succeeds.");
            failed |= result.Errors > 0 || result.TimedOut > 0 || result.Status == CheckRunStatus.Failed;
        }
        if (failed)
            throw new MetaCliExitException(4, "Review unsuccessful checks with EXEC MetaDQ.dbo.Diagnostics;");
        if (missingCounts)
            throw new MetaCliExitException(4, "Some table counts are unavailable. Check table access and refresh the schema.");
    }
}
