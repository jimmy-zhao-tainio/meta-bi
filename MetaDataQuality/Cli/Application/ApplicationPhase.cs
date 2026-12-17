using MetaDataQuality.SqlServer;
using MetaDataQuality.Core.Application;

namespace MetaDataQuality.Cli.Application;

internal sealed class ApplicationPhase(string root, ApplicationSettings settings, Action<string> info, bool verbose = false)
{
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

        var report = ApplicationReport.Start(root, phase);
        var tools = new ApplicationTools(root, report.DirectoryPath, info, verbose);
        var passed = false;
        try
        {
            switch (phase)
            {
                case "sync":
                    using (var reading = new CommandProgress(info))
                    {
                        reading.Report(new("Reading definitions", 0, 0, null));
                        var count = await SqlModuleExport.SyncAsync(root, settings, token);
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
            report.Finish(passed);
            if (verbose || !passed)
                info($"Report: {report.DirectoryPath}");
        }
    }

    private void RequireCleanImport()
    {
        var latest = ApplicationReport.LatestTransformImport(root)
            ?? throw new InvalidOperationException("Run meta-data-quality import before generating checks.");
        if (!latest.IsCleanTransformImport())
            throw new InvalidOperationException($"The latest transform import did not complete cleanly. See {latest.DirectoryPath}.");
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
        var status = ApplicationStatus.Read(root, settings);
        var missing = status.MissingCheckFiles;
        var sources = settings.Systems.Where(system => system.ImportTransforms).ToArray();
        var configured = sources.Count(system => system.TargetMappings.Count != 0);
        info("Databases:");
        foreach (var system in settings.Systems)
        {
            var note = system switch
            {
                { ImportTransforms: false } => " (reference only)",
                { GenerateDataQuality: false } => " (import only)",
                _ when missing.Count < targets.Length && missing.Contains(system.Key) => " (checks not generated)",
                _ => ""
            };
            if (configured > 0 && system.ImportTransforms && system.TargetMappings.Count == 0)
                note += " (no destination mappings)";
            info($"  {system.ExpectedDatabase ?? system.SystemName}{note}");
        }

        var reimport = status.BindingState == BindingReportState.ReimportRequired;
        if (sources.Length > 0)
        {
            info("");
            ShowBinding(sources, configured, status);
        }
        info("");
        if (targets.Length == 0)
            info("No databases selected for checks.");
        else if (missing.Count == targets.Length)
            info("No checks have been generated.");
        else if (reimport)
            info("Checks need to be regenerated.");
        else if (missing.Count == 0)
            info("Checks have been generated.");
        else
            info($"Checks generated for {targets.Length - missing.Count} of {targets.Length} databases.");

        if (verbose) ShowConfiguration();
        var next = ShowLatestOperation(status.LatestOperation, missing.Count == 0 && !reimport);
        if (targets.Length == 0 && !reimport) return;
        info("");
        info($"Next: {next}");
    }

    private void ShowBinding(QualitySystem[] sources, int configured, ApplicationStatus status)
    {
        static string Count(int count, string noun) => $"{count} {noun}{(count == 1 ? "" : "s")}";

        var reports = status.BindingState == BindingReportState.Available ? status.BindingBySystem.Values : null;
        if (reports != null)
        {
            var transforms = reports.Sum(r => r.Transforms);
            info(transforms == 0 ? "Source binding: no transforms" :
                $"Source binding: {reports.Sum(r => r.SourceBound)} of {Count(transforms, "transform")} bound");
        }
        else
        {
            var state = status.BindingState switch
            {
                BindingReportState.ReimportRequired => "reimport required",
                BindingReportState.Unavailable => "results unavailable",
                _ => "not run"
            };
            info($"Source binding: {state}");
        }

        if (configured == 0)
        {
            info("Destination mapping: none configured");
            info("Destination validation: inactive");
        }
        else if (reports == null)
        {
            info(sources.Length == 1
                ? $"Destination mapping: {Count(sources[0].TargetMappings.Count, "rule")} configured"
                : $"Destination mapping: configured for {configured} of {sources.Length} databases");
            info(status.BindingState == BindingReportState.Unavailable ? "Destination validation: results unavailable" : "Destination validation: pending import");
        }
        else
        {
            var views = reports.Sum(r => r.Views);
            var mapped = reports.Sum(r => r.MappedViews);
            info(views == 0 ? "Destination mapping: no views" :
                $"Destination mapping: {mapped} of {Count(views, "view")} mapped");
            info(mapped == 0 ? "Destination validation: inactive (no mapped views)" :
                $"Destination validation: {reports.Sum(r => r.ValidatedViews)} of {Count(mapped, "mapped view")} passed");
        }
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
            if (system.ImportTransforms)
                DestinationEditor.Describe(system, info);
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

    private string ShowLatestOperation(ApplicationReport? latest, bool generated)
    {
        const string import = "meta-data-quality import";
        if (latest is null) return import;

        var step = latest.Operation;
        var passed = latest.Outcome == OperationOutcome.Passed;
        var action = step switch
        {
            "generate" => "Check generation",
            "deploy" or "verify-targets" => "Deployment",
            "run" => "Check run",
            "inspect" => "Inspection",
            _ => "Import"
        };
        if (!passed)
            info(latest.Outcome == OperationOutcome.Failed ? $"{action} failed." : $"{action} incomplete.");
        else if (step is "deploy" or "run")
            info($"{action} completed.");
        if (!passed || verbose) info($"Report: {latest.DirectoryPath}");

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

    private string Pack(QualitySystem system) => ApplicationWorkspaces.DeploymentPath(root, system.Key);

    private async Task ExecuteStoreOperationAsync(string phase, ApplicationTools tools, CancellationToken token)
    {
        var targets = settings.Systems.Where(s => s.GenerateDataQuality).ToArray();
        if (targets.Length == 0)
        {
            info("No databases selected for checks.");
            return;
        }

        SqlCheckSource Source(QualitySystem system)
        {
            if (!File.Exists(Pack(system)))
                throw new InvalidOperationException($"Checks have not been generated for {system.SystemName}. Run meta-data-quality import.");
            return new SqlCheckSource(system.Key, ApplicationTools.Connection(system), system.ExpectedDatabase);
        }

        var store = await SqlCheckStore.ResolveAsync(targets.Select(Source), token);
        if (phase == "verify-targets")
            return;

        var connectionString = store.GetConnectionString();
        if (phase == "run")
        {
            await CheckRunCommand.ExecuteAsync(new SqlCheckRunner(connectionString),
                store.Sources.Select(source => source.Database), settings.DqParallelism, settings.DqCheckTimeoutSeconds,
                info, token, tools);
            info("Next: EXEC MetaDQ.dbo.Dashboard;");
            return;
        }

        // Validate every pack before the first deployment write.
        foreach (var source in store.Sources)
            SqlCheckStore.ValidateDeploymentSql(ApplicationWorkspaces.DeploymentPath(root, source.Key), source.Database);
        await store.EnsureDatabaseAsync(token);
        var environment = new Dictionary<string, string> { ["META_DQ_STORE"] = connectionString };
        var failed = false;
        foreach (var source in store.Sources)
        {
            info($"Deploying checks for {source.Database}");
            var path = ApplicationWorkspaces.DeploymentPath(root, source.Key);
            var code = await tools.DoAsync("meta-sql", ["execute", "--file", path, "--connection-env", "META_DQ_STORE",
                "--timeout-seconds", settings.DqDeployTimeoutSeconds.ToString(), "--quiet"], token, environment, activity: "Deploying checks");
            token.ThrowIfCancellationRequested();
            if (code == 130)
                throw new OperationCanceledException();
            failed |= code != 0;
        }
        if (failed)
            throw new InvalidOperationException($"Operation {phase} reported failures. See {tools.ReportDirectory}.");
    }
}
