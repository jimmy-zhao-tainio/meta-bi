using System.Data;
using MetaCli.Core;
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
                    info($"{eligible} {(eligible == 1 ? "transform" : "transforms")} to import");
                    if (eligible < modules.Count)
                        info($"Other functions skipped: {modules.Count - eligible}");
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

    private void ShowStatus()
    {
        info("MetaDataQuality");
        info(root);
        info("");
        if (settings.Systems.All(system => system.LocalWindowsAuthentication))
        {
            info("Local SQL Server (.) with Windows authentication");
            info("");
        }

        var targets = settings.Systems.Where(system => system.GenerateDataQuality).ToArray();
        var missing = targets.Where(system => !File.Exists(Pack(system))).ToHashSet();
        info("Databases:");
        foreach (var system in settings.Systems)
        {
            var note = system switch
            {
                { ImportTransforms: false } => " (reference only)",
                { GenerateDataQuality: false } => " (import only)",
                _ when missing.Count < targets.Length && missing.Contains(system) => " (checks not generated)",
                _ => ""
            };
            info($"  {system.ExpectedDatabase ?? system.SystemName}{note}");
        }

        info("");
        if (targets.Length == 0)
            info("No databases selected for checks.");
        else if (missing.Count == targets.Length)
            info("No checks have been generated.");
        else if (missing.Count == 0)
            info("Checks have been generated.");
        else
            info($"Checks generated for {targets.Length - missing.Count} of {targets.Length} databases.");

        if (verbose) ShowConfiguration();
        var next = ShowLatestOperation(missing.Count == 0);
        if (targets.Length == 0) return;
        info("");
        info($"Next: {next}");
    }

    public void ShowConfiguration()
    {
        static string Timeout(int seconds) => seconds switch
        {
            0 => "Disabled",
            _ when seconds % 60 == 0 => $"{seconds / 60} min",
            _ => $"{seconds} s"
        };

        info("Configuration:");
        info($"  Concurrency: {settings.DqParallelism}");
        info($"  Check timeout: {Timeout(settings.DqCheckTimeoutSeconds)}");
        info($"  Deployment timeout: {Timeout(settings.DqDeployTimeoutSeconds)}");
        info("");

        foreach (var system in settings.Systems)
        {
            var role = system.GenerateDataQuality ? "Database" : system.ImportTransforms ? "Import only" : "Reference";
            var name = system.LocalWindowsAuthentication ? system.ExpectedDatabase : $"{system.Key} ({system.SystemName})";
            info($"{role}: {name}");
            if (!system.LocalWindowsAuthentication && system.SourceSystems.Count > 1)
                info($"  Sources: {string.Join(", ", system.SourceSystems)}");
            if (!verbose) continue;
            foreach (var family in new[] { "Rules", "TransformWS", "SchemaWS", "BindingWS", "DataQualityWS" })
            {
                var directory = Path.Combine(root, family, system.Key);
                if (File.Exists(Path.Combine(directory, "workspace.meta")))
                    info($"    {directory}");
            }
            if (File.Exists(Pack(system))) info($"    {Pack(system)}");
        }
    }

    private string ShowLatestOperation(bool generated)
    {
        const string import = "meta-data-quality import";
        if (LatestReport("*_*") is not { } latest) return import;

        var step = Path.GetFileName(latest).Split('_', 2)[1];
        var summary = Path.Combine(latest, "import-summary.txt");
        var status = File.Exists(summary) ? File.ReadAllText(summary).TrimEnd() : null;
        var passed = status == $"Final status: {step} PASSED";
        var action = step switch
        {
            "deploy" or "verify-targets" => "Deployment",
            "run" => "Check run",
            "inspect" => "Inspection",
            _ => "Import"
        };
        if (!passed)
            info(status == $"Final status: {step} FAILED" ? $"{action} failed." : $"{action} incomplete.");
        else if (step is "deploy" or "run")
            info($"{action} completed.");
        if (!passed || verbose) info($"Report: {latest}");

        if (!generated) return import;
        return step switch
        {
            "generate" or "inspect" when passed => "meta-data-quality deploy",
            "deploy" when passed => "meta-data-quality run",
            "verify-targets" or "deploy" => "meta-data-quality deploy",
            "run" => "EXEC MetaDQ.dbo.Dashboard;",
            _ => import
        };
    }

    private string Pack(QualitySystem system) => Path.Combine(root, $"DataQualityViews-{system.Key}.sql");

    private async Task ExecuteStoreOperationAsync(string phase, ApplicationTools tools, CancellationToken token)
    {
        var targets = settings.Systems.Where(s => s.GenerateDataQuality).ToArray();
        if (targets.Length == 0)
        {
            info("No databases selected for checks.");
            return;
        }

        // Resolve every source before any deployment write. The check store is
        // shared by sources on one SQL Server and uses the first connection.
        SqlConnectionStringBuilder? store = null;
        string? server = null;
        var targetKeys = new Dictionary<int, string>();
        var eligible = new List<(string Source, string Pack)>();
        foreach (var system in targets)
        {
            var pack = Pack(system);
            if (!File.Exists(pack))
                throw new InvalidOperationException($"Checks have not been generated for {system.SystemName}. Run meta-data-quality import.");
            var builder = new SqlConnectionStringBuilder(ApplicationTools.Connection(system));
            var source = system.ExpectedDatabase ?? builder.InitialCatalog;
            await using var connection = new SqlConnection(builder.ConnectionString);
            await connection.OpenAsync(token);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')), CONVERT(int, DB_ID())
                WHERE DB_ID()>4 AND DB_ID()<>ISNULL(DB_ID(N'MetaDQ'),0) AND DB_ID(@expected)=DB_ID();
                """;
            command.Parameters.Add("@expected", SqlDbType.NVarChar, 128).Value = source;
            await using var reader = await command.ExecuteReaderAsync(token);
            if (!await reader.ReadAsync(token) || reader.IsDBNull(0))
                throw new InvalidOperationException($"Check the configured source database for {system.Key}.");
            var instance = reader.GetString(0);
            if (server is not null && !string.Equals(server, instance, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Check sources must be on the same SQL Server instance.");
            server = instance;
            var databaseId = reader.GetInt32(1);
            if (!targetKeys.TryAdd(databaseId, system.Key))
                throw new InvalidOperationException($"{targetKeys[databaseId]} and {system.Key} both target {source}. Enable check generation for only one of them.");
            store ??= builder;
            if (phase == "deploy")
                ValidatePack(pack, source);
            eligible.Add((source, pack));
        }
        if (phase == "verify-targets")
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
        if (failed)
        {
            // The child command has already shown its diagnostics. Keep the
            // failed-step report without adding a second configuration error.
            if (phase == "run")
                throw new MetaCliExitException(4);
            throw new InvalidOperationException($"Operation {phase} reported failures. See {tools.ReportDirectory}.");
        }
        if (phase == "run")
            info("Next: EXEC MetaDQ.dbo.Dashboard;");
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
