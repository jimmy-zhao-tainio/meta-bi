using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.SqlServer;

public enum CheckRunStatus { Completed, CompletedWithErrors, Failed }

public sealed record CheckRunSummary(long RunId, CheckRunStatus Status, int Finished, int Errors, int TimedOut, int Skipped,
    int CriticalAlarms, int Warnings, int TablesCounted, int TablesUnavailable)
{
    public int Succeeded => Finished - Errors - TimedOut;
}

public readonly record struct CheckRunProgress(int Completed, int Total, int Active);

/// <summary>Executes registered checks in a SQL Server check store, one source per run.</summary>
public sealed class SqlCheckRunner
{
    // CancelAfter accepts at most 2^32 - 2 milliseconds.
    public const int MaxTimeoutSeconds = (int)((uint.MaxValue - 1) / 1000);
    private readonly string connectionString;

    public SqlCheckRunner(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        var settings = new SqlConnectionStringBuilder(connectionString)
        {
            // A cancelled session must be discarded before recording its timeout.
            Pooling = false,
            ConnectRetryCount = 0
        };
        if (string.IsNullOrWhiteSpace(settings.InitialCatalog))
            settings.InitialCatalog = "MetaDQ";
        this.connectionString = settings.ConnectionString;
    }

    public async Task<IReadOnlyList<string>> RegisteredSourcesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT SourceDatabaseName FROM dbo.CheckSource ORDER BY SourceDatabaseName", connection);
        var sources = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            sources.Add(reader.GetString(0));
        return sources;
    }

    /// <summary>Runs a whole-source plan. The timeout applies to each check after its worker starts.</summary>
    public async Task<CheckRunSummary> RunAsync(string source, int parallelism, int timeoutSeconds,
        CancellationToken cancellationToken = default, Action<CheckRunProgress>? reportProgress = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, 128, nameof(source));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(parallelism);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(timeoutSeconds);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(timeoutSeconds, MaxTimeoutSeconds);

        var (runId, candidates) = await StartAsync(source, cancellationToken);
        var interrupted = true;
        CheckRunSummary summary;
        try
        {
            // The plan already excludes skipped checks. Only FinishCheckRun classifies the saved outcomes.
            var sync = new object();
            var completed = 0;
            var active = 0;
            void Report() => reportProgress?.Invoke(new CheckRunProgress(completed, candidates.Count, active));

            Report();
            var options = new ParallelOptions { MaxDegreeOfParallelism = parallelism, CancellationToken = cancellationToken };
            await Parallel.ForEachAsync(candidates, options, async (candidate, token) =>
            {
                var finished = false;
                try
                {
                    lock (sync)
                    {
                        active++;
                        Report();
                    }
                    await ExecuteAsync(runId, candidate, timeoutSeconds, token);
                    finished = true;
                }
                finally
                {
                    lock (sync)
                    {
                        active--;
                        if (finished)
                            completed++;
                        Report();
                    }
                }
            });
            interrupted = false;
        }
        finally
        {
            // Parallel.ForEachAsync has drained all workers. Finalization must survive Ctrl+C.
            summary = await FinishAsync(runId, interrupted);
        }
        return summary;
    }

    private async Task<(long RunId, List<string> Candidates)> StartAsync(string source, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("dbo.StartCheckRun", connection) { CommandType = CommandType.StoredProcedure, CommandTimeout = 0 };
        command.Parameters.Add("@SourceDatabaseName", SqlDbType.NVarChar, 128).Value = source;
        var runId = command.Parameters.Add("@RunId", SqlDbType.BigInt);
        runId.Direction = ParameterDirection.Output;

        // Once planning starts, collect the output id so the run can always be closed.
        var candidates = new List<string>();
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
                candidates.Add(reader.GetString(0));
        }
        return ((long)runId.Value, candidates);
    }

    private async ValueTask ExecuteAsync(long runId, string candidate, int timeoutSeconds, CancellationToken cancellationToken)
    {
        await using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand("dbo.ExecuteCheck", connection) { CommandType = CommandType.StoredProcedure, CommandTimeout = 0 };
            command.Parameters.Add("@RunId", SqlDbType.BigInt).Value = runId;
            command.Parameters.Add("@CandidateId", SqlDbType.NVarChar, 256).Value = candidate;
            // Time only the running check. SqlClient's command timeout measures network reads.
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            deadline.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
            try
            {
                await command.ExecuteNonQueryAsync(deadline.Token);
                return;
            }
            catch (Exception ex) when (ex is OperationCanceledException or SqlException &&
                                       deadline.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
            {
                // SQL attention can surface as either exception, depending on when the command was cancelled.
            }
        }

        await using var recorder = new SqlConnection(connectionString);
        await recorder.OpenAsync();
        await using var timeout = new SqlCommand("dbo.RecordCheckTimeout", recorder) { CommandType = CommandType.StoredProcedure };
        timeout.Parameters.Add("@RunId", SqlDbType.BigInt).Value = runId;
        timeout.Parameters.Add("@CandidateId", SqlDbType.NVarChar, 256).Value = candidate;
        timeout.Parameters.Add("@TimeoutSeconds", SqlDbType.Int).Value = timeoutSeconds;
        await timeout.ExecuteNonQueryAsync();
    }

    private async Task<CheckRunSummary> FinishAsync(long runId, bool interrupted)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("dbo.FinishCheckRun", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@RunId", SqlDbType.BigInt).Value = runId;
        command.Parameters.Add("@Interrupted", SqlDbType.Bit).Value = interrupted;
        await using var result = await command.ExecuteReaderAsync();
        if (!await result.ReadAsync())
            throw new InvalidOperationException($"Missing summary for run {runId}.");
        var status = result.GetString("Status") switch
        {
            "Completed" => CheckRunStatus.Completed,
            "CompletedWithErrors" => CheckRunStatus.CompletedWithErrors,
            "Failed" => CheckRunStatus.Failed,
            var value => throw new InvalidOperationException($"Unexpected status '{value}' for run {runId}.")
        };
        return new CheckRunSummary(runId, status, result.GetInt32("Finished"),
            result.GetInt32("Errors"), result.GetInt32("TimedOut"), result.GetInt32("Skipped"),
            result.GetInt32("CriticalAlarms"), result.GetInt32("Warnings"),
            result.GetInt32("TablesCounted"), result.GetInt32("TablesUnavailable"));
    }
}
