using System.Diagnostics;
using System.Text.RegularExpressions;
using MetaBi.Tests.Common;
using MetaDataQuality.SqlServer;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

[Trait("Category", "Integration")]
public sealed class ParallelRunTests
{
    [Fact]
    public async Task ParallelRunSavesOtherResultsAndSkipsTimeoutUntilExplicitRetry()
    {
        var database = "DqParallel_" + Guid.NewGuid().ToString("N");
        var settings = new SqlConnectionStringBuilder("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync();
        await Execute($"CREATE DATABASE [{database}]");
        try
        {
            connection.ChangeDatabase(database);
            settings.InitialCatalog = database;
            foreach (var file in new[] { "MetaDQ.Operational.sql", "MetaDQ.Explain.sql", "MetaDQ.Reporting.sql" })
            {
                var sql = (await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, file)))
                    .Replace("[MetaDQ]", $"[{database}]", StringComparison.Ordinal)
                    .Replace("N'MetaDQ'", $"N'{database}'", StringComparison.Ordinal);
                foreach (var batch in Regex.Split(sql, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b)))
                    await Execute(batch);
            }

            await Execute($"""
                INSERT dbo.Assessment(SourceDatabaseName, PackHash) VALUES (N'{database}', 0x01);
                INSERT dbo.CheckSource(SourceDatabaseName,AssessmentId) VALUES (N'{database}', 1);
                CREATE TABLE dbo.Delay (Enabled bit);
                INSERT dbo.Delay VALUES (1);
                SELECT TOP (0) * INTO dbo.TestMeasurement FROM dbo.FindingLog;
                INSERT dbo.CheckCatalog(SourceDatabaseName, CandidateId, CheckName, SummaryView, WithClause,
                                        SummaryBody, DetailSql, PerInputRow, ReviewDefinitionHash)
                SELECT N'{database}', id, id, N'r',
                    CASE WHEN id=N'a-slow' THEN N'IF EXISTS (SELECT 1 FROM dbo.Delay) WAITFOR DELAY ''00:00:15'';'
                         ELSE N'WAITFOR DELAY ''00:00:00.250'';' END,
                    N'SELECT * FROM dbo.TestMeasurement', N'SELECT TotalSuspectCount FROM dbo.TestMeasurement', 0, 0x01
                FROM (VALUES (N'a-slow'),(N'b-fast'),(N'c-fast')) AS checks(id);
                INSERT dbo.CheckTransform SELECT SourceDatabaseName, CandidateId, N't1', N'Orders' FROM dbo.CheckCatalog;
                INSERT dbo.TestMeasurement(RunId, CandidateId, CandidateKind, FindingGroupCount, TotalSuspectCount, OutputMode,
                    DQView, Issue, Relationship, TransformViews, GeneratedView, RecommendedAction, FindingTitle, CapturedAtUtc)
                SELECT 1, CandidateId, N'JoinOrphan', 1, 5, N'RuntimeCheck', N'r', N'issue', N'join', N'Orders', N'r',
                    N'review', N'Missing references', SYSUTCDATETIME() FROM dbo.CheckCatalog;
                """);

            var first = await Run($"--source-database {database} --parallelism 2 --timeout-seconds 2");
            Assert.True(first.ExitCode == 4, first.Output);
            Assert.Contains("Checks  1/3", first.Output);
            Assert.Contains("Checks  3/3", first.Output);
            Assert.DoesNotContain("\u001b", first.Output, StringComparison.Ordinal);
            Assert.Contains("2 succeeded", first.Output);
            Assert.Contains("1 timed out", first.Output);
            Assert.Equal("Timed out", await Scalar("SELECT Outcome FROM dbo.CheckReview WHERE RunId=1 AND CandidateId=N'a-slow'"));
            Assert.Equal(2, await Scalar("SELECT TimeoutSeconds FROM dbo.RunCheck WHERE RunId=1 AND CandidateId=N'a-slow'"));
            Assert.Equal(2, await Scalar("SELECT COUNT(*) FROM dbo.CheckReview WHERE RunId=1 AND Outcome=N'Suspect rows found' AND SuspectRows=5"));
            // Count overlapping persisted intervals instead of relying on the process startup or elapsed time.
            Assert.Equal(2, await Scalar("""
                SELECT MAX(active.n) FROM dbo.RunCheck c CROSS APPLY (
                    SELECT COUNT(*) AS n FROM dbo.RunCheck r
                    WHERE r.RunId=c.RunId AND r.StartedAtUtc<=c.StartedAtUtc AND r.CompletedAtUtc>c.StartedAtUtc
                ) active WHERE c.RunId=1
                """));

            // Change the data only. The same definition would now succeed if the next run retried it.
            await Execute("DELETE dbo.Delay;");
            var second = await Run("");
            Assert.True(second.ExitCode == 0, second.Output);
            Assert.Contains("1 skipped", second.Output);
            Assert.Contains("Checks  2/2", second.Output);
            Assert.DoesNotContain("3/3", second.Output);
            Assert.Equal(0, await Scalar("SELECT COUNT(*) FROM dbo.RunCheck WHERE RunId=2 AND CandidateId=N'a-slow'"));
            Assert.Equal(2, await Scalar("SELECT COUNT(*) FROM dbo.CheckReview WHERE RunId=2 AND Outcome=N'Suspect rows found'"));
            await Execute($"EXEC dbo.[Check] @SourceDatabaseName=N'{database}', @CandidateId=N'a-slow';");
            Assert.Equal(2, await Scalar("SELECT COUNT(*) FROM dbo.RunLog"));
            await Execute($"EXEC dbo.[Check] @SourceDatabaseName=N'{database}', @CandidateId=N'a-slow', @Run=1;");
            Assert.Equal("Suspect rows found", await Scalar("SELECT Outcome FROM dbo.CheckReview WHERE RunId=3 AND CandidateId=N'a-slow'"));

            var resumed = await Run("");
            Assert.True(resumed.ExitCode == 0, resumed.Output);
            Assert.Contains("Run 4: 3 succeeded", resumed.Output);
            Assert.DoesNotContain("skipped", resumed.Output);
            Assert.Equal(3, await Scalar("SELECT COUNT(*) FROM dbo.CheckReview WHERE RunId=4 AND Outcome=N'Suspect rows found'"));

            // A saved SQL error is a completed attempt. No worker may publish a stale count.
            await Execute("DELETE dbo.TestMeasurement WHERE CandidateId=N'b-fast';");
            var runner = new SqlCheckRunner(settings.ConnectionString);
            Assert.Equal(database, Assert.Single(await runner.RegisteredSourcesAsync()));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => runner.RunAsync(database, 0, 10));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => runner.RunAsync(database, 2, SqlCheckRunner.MaxTimeoutSeconds + 1));
            Assert.Equal(4, await Scalar("SELECT COUNT(*) FROM dbo.RunLog"));
            var updates = new List<CheckRunProgress>();
            var summary = await runner.RunAsync(database, 2, 10, CancellationToken.None, updates.Add);
            Assert.Equal(CheckRunStatus.CompletedWithErrors, summary.Status);
            Assert.Equal(2, summary.Succeeded);
            Assert.Equal(1, summary.Errors);
            Assert.Equal(3, summary.Finished);
            Assert.Equal(new CheckRunProgress(0, 3, 0), updates[0]);
            Assert.Equal(new CheckRunProgress(3, 3, 0), updates[^1]);
            Assert.Equal(7, updates.Count);
            for (var i = 1; i < updates.Count; ++i)
            {
                var previous = updates[i - 1];
                var current = updates[i];
                Assert.Equal(3, current.Total);
                Assert.InRange(current.Active, 0, Math.Min(2, current.Total - current.Completed));
                Assert.True((current.Completed - previous.Completed, current.Active - previous.Active) is (0, 1) or (1, -1));
            }

            // Interrupt before the worker opens its connection. It must leave the active count
            // without claiming a completed check, and the original cancellation must propagate.
            updates.Clear();
            using var stop = new CancellationTokenSource();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => runner.RunAsync(database, 1, 10, stop.Token, progress =>
            {
                updates.Add(progress);
                if (progress.Active == 1)
                    stop.Cancel();
            }));
            Assert.Equal(new CheckRunProgress(0, 3, 1), updates[1]);
            Assert.Equal(new CheckRunProgress(0, 3, 0), updates[^1]);
            Assert.Equal("Failed", await Scalar("SELECT Status FROM dbo.RunLog WHERE RunId=6"));
            Assert.Equal(4L, await Scalar("SELECT PublishedRunId FROM dbo.CheckSource"));
        }
        finally
        {
            connection.ChangeDatabase("master");
            await Execute($"DROP DATABASE IF EXISTS [{database}]");
        }

        async Task Execute(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        async Task<object?> Scalar(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            return await command.ExecuteScalarAsync();
        }

        async Task<(int ExitCode, string Output)> Run(string options)
        {
            var info = CliTestRunner.CreateManagedCliStartInfo("meta-data-quality", $"run --connection-env DQ_TEST_STORE {options}");
            info.Environment["DQ_TEST_STORE"] = settings.ConnectionString;
            using var process = Process.Start(info)!;
            var output = process.StandardOutput.ReadToEndAsync();
            var errors = process.StandardError.ReadToEndAsync();
            try
            {
                await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(45));
                return (process.ExitCode, await output + await errors);
            }
            finally
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                    await process.WaitForExitAsync();
                }
            }
        }
    }
}
