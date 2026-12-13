using System.Data;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal sealed class ApplicationPhase(string root, ApplicationSettings settings, Action<string> info, bool verbose = false)
{
    private string Reports => Path.Combine(root, "TestRuns");

    public async Task ExecuteAsync(string phase, CancellationToken token)
    {
        if (phase == "status")
        {
            ShowStatus();
            return;
        }

        if (phase is not ("sync" or "split" or "import-transforms" or "extract-schemas" or "bind" or "generate" or
            "inspect" or "verify-targets" or "deploy" or "run"))
            throw new InvalidOperationException($"Unknown DataQuality operation '{phase}'.");

        var directory = Directory.CreateDirectory(Path.Combine(Reports, $"{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}_{phase}"));
        var tools = new ApplicationTools(root, directory.FullName, info, verbose);
        var summary = Path.Combine(directory.FullName, "import-summary.txt");
        var passed = false;
        try
        {
            switch (phase)
            {
                case "sync":
                    using (var reading = new CommandProgress(info))
                    {
                        reading.Report(new("Reading definitions", 0, 0, null));
                        var count = await SqlModules.SyncAsync(root, settings, token);
                        reading.Clear();
                        info($"{count} SQL {(count == 1 ? "definition" : "definitions")}");
                    }
                    break;
                case "split":
                    var modules = SqlModules.Split(root, settings);
                    var eligible = modules.Count(m => m.IsTransform);
                    info($"{eligible} {(eligible == 1 ? "transform" : "transforms")} to import" +
                         (eligible == modules.Count ? "" : $"  |  {modules.Count - eligible} other functions skipped"));
                    break;
                case "verify-targets":
                case "deploy":
                case "run":
                    await ExecuteStoreOperationAsync(phase, tools, token);
                    break;
                default:
                    if (phase == "generate" && settings.Systems.Any(s => s.GenerateDataQuality))
                        RequireCleanImport();
                    await new WorkspacePhases(root, settings, tools).ExecuteAsync(phase, token);
                    break;
            }
            passed = true;
        }
        finally
        {
            File.WriteAllText(summary, $"Final status: {phase} {(passed ? "PASSED" : "FAILED")}{Environment.NewLine}");
            if (verbose || !passed)
                info($"Report: {directory.FullName}");
        }
    }

    private string? LatestReport(string pattern) => Directory.Exists(Reports)
        ? Directory.EnumerateDirectories(Reports, pattern).OrderDescending(StringComparer.Ordinal).FirstOrDefault()
        : null;

    private void RequireCleanImport()
    {
        var latest = LatestReport("*_import-transforms")
            ?? throw new InvalidOperationException("Run import-transforms before generating checks.");
        var summary = Path.Combine(latest, "import-summary.txt");
        var failures = Path.Combine(latest, "import-failures.tsv");
        if (!File.Exists(summary) || File.ReadAllText(summary).TrimEnd() != "Final status: import-transforms PASSED" ||
            !File.Exists(failures) || File.ReadLines(failures).Take(2).Count() != 1)
            throw new InvalidOperationException($"The latest transform import did not complete cleanly. See {latest}.");
    }

    internal static string CheckLimits(int parallelism, int timeoutSeconds)
    {
        var timeout = timeoutSeconds % 60 == 0 ? $"{timeoutSeconds / 60} min" : $"{timeoutSeconds} s";
        var concurrency = parallelism == 1 ? "One check at a time" : $"Up to {parallelism} checks in parallel";
        return $"{concurrency}  |  {timeout} per check";
    }

    private void ShowStatus()
    {
        info($"Application: {root}");
        info(CheckLimits(settings.DqParallelism, settings.DqCheckTimeoutSeconds));
        foreach (var system in settings.Systems)
        {
            var pack = Pack(system);
            var role = system.GenerateDataQuality ? "check" : system.ImportTransforms ? "import" : "reference";
            if (system.LocalWindowsAuthentication)
            {
                if (system.GenerateDataQuality && system.AllowEmptyTransforms && !File.Exists(pack))
                    role = SqlModules.IsSchemaOnly(root, system) ? "schema only" : "no check pack yet";
                info($"{system.ExpectedDatabase}  {role}  (local SQL Server, Windows authentication)");
            }
            else
                info($"{system.Key} ({system.SystemName})  {role}  sources: {string.Join(", ", system.SourceSystems)}");
            foreach (var family in new[] { "TransformWS", "SchemaWS", "BindingWS", "DataQualityWS" })
            {
                var directory = Path.Combine(root, family, system.Key);
                if (File.Exists(Path.Combine(directory, "workspace.meta")))
                    info($"  {directory}");
            }
            if (File.Exists(pack))
                info($"  {pack}");
        }
        if (LatestReport("*") is not { } latest)
        {
            info("No phase reports yet.");
            return;
        }
        info($"Latest report: {latest}");
        var summary = Path.Combine(latest, "import-summary.txt");
        if (File.Exists(summary))
            info(File.ReadAllText(summary).TrimEnd());
    }

    private string Pack(QualitySystem system) => Path.Combine(root, $"DataQualityViews-{system.Key}.sql");

    private async Task ExecuteStoreOperationAsync(string phase, ApplicationTools tools, CancellationToken token)
    {
        var targets = settings.Systems.Where(s => s.GenerateDataQuality).ToArray();
        if (targets.Length == 0)
        {
            info("No systems have GenerateDataQuality enabled.");
            return;
        }

        // Resolve every source before any deployment write. The check store is
        // shared by sources on one SQL Server and uses the first connection.
        SqlConnectionStringBuilder? store = null;
        string? server = null;
        var eligible = new List<(string Source, string Pack)>();
        foreach (var system in targets)
        {
            var pack = Pack(system);
            if (system.AllowEmptyTransforms && !File.Exists(pack))
            {
                if (!SqlModules.IsSchemaOnly(root, system))
                    throw new InvalidOperationException($"Missing check pack for {system.SystemName}. Run meta-data-quality import.");
                info($"{system.SystemName} contributes its schema only.");
                continue;
            }
            var builder = new SqlConnectionStringBuilder(ApplicationTools.Connection(system));
            await using var connection = new SqlConnection(builder.ConnectionString);
            await connection.OpenAsync(token);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName'))
                WHERE DB_ID()>4 AND DB_ID()<>ISNULL(DB_ID(N'MetaDQ'),0) AND DB_ID(@expected)=DB_ID();
                """;
            command.Parameters.Add("@expected", SqlDbType.NVarChar, 128).Value = system.ExpectedDatabase ?? builder.InitialCatalog;
            if (await command.ExecuteScalarAsync(token) is not string instance)
                throw new InvalidOperationException($"Check the configured source database for {system.Key}.");
            if (server is not null && !string.Equals(server, instance, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Check sources must be on the same SQL Server instance.");
            server = instance;
            store ??= builder;
            var source = system.ExpectedDatabase ?? builder.InitialCatalog;
            if (phase == "deploy")
                ValidatePack(pack, source);
            eligible.Add((source, pack));
        }
        if (phase == "verify-targets" || eligible.Count == 0)
            return;

        if (phase == "deploy")
        {
            store!.InitialCatalog = "master";
            await using var master = new SqlConnection(store.ConnectionString);
            await master.OpenAsync(token);
            await using var bootstrap = master.CreateCommand();
            bootstrap.CommandText = "IF DB_ID(N'MetaDQ') IS NULL EXEC(N'CREATE DATABASE [MetaDQ]');";
            await bootstrap.ExecuteNonQueryAsync(token);
        }
        store!.InitialCatalog = "MetaDQ";
        var environment = new Dictionary<string, string> { ["META_DQ_STORE"] = store.ConnectionString };
        var failed = false;
        foreach (var (source, pack) in eligible)
        {
            if (phase == "deploy")
                info($"Deploying checks for {source}");
            var code = phase == "deploy"
                ? await tools.DoAsync("meta-sql", ["execute", "--file", pack, "--connection-env", "META_DQ_STORE",
                    "--timeout-seconds", settings.DqDeployTimeoutSeconds.ToString(), "--quiet"], token, environment, activity: "Deploying checks")
                : await tools.DoAsync("meta-data-quality", ["run", "--connection-env", "META_DQ_STORE", "--source-database",
                    source, "--parallelism", settings.DqParallelism.ToString(), "--timeout-seconds", settings.DqCheckTimeoutSeconds.ToString()],
                    token, environment, activity: "Planning checks");
            token.ThrowIfCancellationRequested();
            if (code == 130)
                throw new OperationCanceledException();
            failed |= code != 0;
        }
        if (phase == "run")
            info("Open saved results in SQL Server with EXEC MetaDQ.dbo.Dashboard;");
        if (failed)
            throw new InvalidOperationException($"Operation {phase} reported failures. See {tools.ReportDirectory}.");
    }

    internal static void ValidatePack(string path, string source)
    {
        if (!File.Exists(path))
            throw new InvalidOperationException($"Generate {path} before deploying.");
        using var lines = File.ReadLines(path).GetEnumerator();
        if (lines.MoveNext() && lines.Current == "/* MetaDQ central deployment v2 */")
        {
            var declaration = $"DECLARE @source sysname = DB_NAME(DB_ID(N'{source.Replace("'", "''")}'));";
            while (lines.MoveNext())
                if (lines.Current == declaration)
                    return;
        }
        throw new InvalidOperationException($"Regenerate {path} for the configured source {source} before deploying.");
    }
}
