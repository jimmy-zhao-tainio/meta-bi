using System.Diagnostics;
using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using MetaCli.Core;
using MetaDataQuality;
using MetaDataQuality.Core;
using MetaDataQuality.Cli.Application;

internal sealed partial class MetaDataQualityCommandHandlers
{
    private readonly ConsolePresenter presenter;
    private readonly MetaDataQualityWorkspaceService workspaceService;
    private readonly MetaDataQualityInspectionService inspectionService;

    public MetaDataQualityCommandHandlers(
        ConsolePresenter presenter,
        MetaDataQualityWorkspaceService workspaceService,
        MetaDataQualityInspectionService inspectionService)
    {
        this.presenter = presenter;
        this.workspaceService = workspaceService;
        this.inspectionService = inspectionService;
    }

    public async Task RunFromTransformWorkspaceAsync(
        MetaCliInvocation invocation,
        MetaCliWorkspaces workspaces)
    {
        var transformWorkspacePathValue = invocation.Required("transform-workspace");
        var bindingWorkspacePathValue = invocation.Optional("binding-workspace");
        var output = MetaCliWorkspace.OutputLocation(
            invocation,
            "output-xml",
            "output-csharp",
            "output-sql");

        try
        {
            var result = workspaceService.CreateFromTransformWorkspace(
                transformWorkspacePathValue,
                bindingWorkspacePathValue,
                invocation.Values("candidate-kind"));
            CliProgress.Report("Saving checks", 0, 0);
            if (invocation.IsPresent("output-xml") || invocation.IsPresent("output-csharp"))
                foreach (var source in result.Model.BindingAssessmentSourceList)
                    source.Workspace = Path.GetRelativePath(Path.GetFullPath(output), source.Workspace);
            await workspaces.CreateAsync("output", result.Model, global::MetaDataQuality.Core.MetaDataQualityModels.LoadContract(), new global::MetaDataQuality.MetaDataQualityWorkspaceBinding()).ConfigureAwait(false);

            if (CliProgress.IsForwarded)
            {
                presenter.WriteInfo($"{result.CheckCount} discovered {(result.CheckCount == 1 ? "check" : "checks")}");
                if (result.NonExecutableCount > 0) presenter.WriteInfo($"{result.NonExecutableCount} skipped. See Diagnostics.");
                if (result.BindingSkippedTransformScriptCount > 0)
                    presenter.WriteInfo($"Transforms excluded from check discovery: {result.BindingSkippedTransformScriptCount}");
                return;
            }
            presenter.WriteInfo($"Workspace: {output}");
            presenter.WriteInfo($"Checks ready for SQL: {result.CheckCount}");
            if (result.NonExecutableCount > 0) presenter.WriteInfo($"Checks skipped: {result.NonExecutableCount}. Run inspect for reasons.");
            presenter.WriteInfo($"Relationships captured: {result.JoinPatternOccurrenceCount}");
            if (result.BindingWorkspaceProvided)
            {
                presenter.WriteInfo($"Transform scripts scanned: {result.AnalyzedTransformScriptCount}/{result.TransformScriptCount}");
                if (result.BindingSkippedTransformScriptCount > 0)
                    presenter.WriteInfo($"Transforms excluded from check discovery: {result.BindingSkippedTransformScriptCount}");
            }
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(
                "Cannot create data-quality workspace.",
                "check the transform workspace and retry.",
                4,
                new[]
                {
                    $"  TransformWorkspace: {Path.GetFullPath(transformWorkspacePathValue)}",
                    $"  BindingWorkspace: {(string.IsNullOrWhiteSpace(bindingWorkspacePathValue) ? "<none>" : Path.GetFullPath(bindingWorkspacePathValue))}",
                    $"  {ex.Message}",
                });
        }
    }

    public void SetupApplication(MetaCliInvocation invocation)
    {
        try
        {
            var directory = ApplicationSetup.Create(invocation, message => presenter.WriteInfo(message));
            if (directory is null)
            {
                presenter.WriteInfo("Setup cancelled. No files created.");
                return;
            }
            presenter.WriteOk();
            presenter.WriteNext($"meta-data-quality import --application '{directory.Replace("'", "''")}'");
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, "meta-data-quality help setup");
        }
    }

    public async Task SetupScheduleAsync(MetaCliInvocation invocation)
    {
        try
        {
            var root = ApplicationRoot(invocation.Optional("application"));
            await ApplicationSchedule.SetupAsync(root, invocation.Required("at"), invocation.Flag("preview"),
                message => presenter.WriteInfo(message));
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, "meta-data-quality help setup-schedule", 4);
        }
    }

    private string ApplicationRoot(string? folder)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder ?? Directory.GetCurrentDirectory()));
        if (!File.Exists(Path.Combine(root, ApplicationSetup.Mesh, "workspace.meta")) ||
            !File.Exists(Path.Combine(root, ApplicationSetup.Configuration, "workspace.meta")))
            Fail($"Missing a DataQuality application workspace in {root}.",
                "run from the application folder or use meta-data-quality setup to create a new application.");
        return root;
    }

    public void ShowConfiguration(MetaCliInvocation invocation)
    {
        var root = ApplicationRoot(invocation.Optional("application"));
        try
        {
            var settings = ApplicationSettings.Load(Path.Combine(root, ApplicationSetup.Configuration));
            new ApplicationPhase(root, settings, message => presenter.WriteInfo(message)).ShowConfiguration();
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, "check the application configuration.", 4);
        }
    }

    public async Task RunApplicationAsync(MetaCliInvocation invocation)
    {
        var root = ApplicationRoot(invocation.Optional("application"));
        var mesh = Path.Combine(root, ApplicationSetup.Mesh);
        using var operationLock = invocation.Command.Name == "status" ? null : LockApplication(root);
        var command = ApplicationTools.Command(root, "meta-mesh",
            ["run", "--workspace", mesh, "--operation", invocation.Command.Name]);
        // Run as a nested operation. Mesh still streams step progress and diagnostics.
        command.Environment.TryAdd("META_MESH_VERBOSE", bool.FalseString);
        try
        {
            using var process = Process.Start(command) ?? throw new InvalidOperationException("Cannot start meta-mesh.");
            await process.WaitForExitAsync();
            if (process.ExitCode != 0)
                throw new MetaCliExitException(process.ExitCode);
            var next = invocation.Command.Name switch
            {
                "import" or "generate" => "deploy",
                "deploy" => "run",
                _ => null
            };
            if (next is not null)
            {
                var location = invocation.IsPresent("application") ? $" --application '{root.Replace("'", "''")}'" : "";
                presenter.WriteNext($"meta-data-quality {next}{location}");
            }
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            Fail("Cannot start meta-mesh.", "install Meta and make meta-mesh available on PATH.", 4, [ex.Message]);
        }
    }

    private FileStream LockApplication(string root)
    {
        var reports = Path.Combine(root, "TestRuns");
        try
        {
            Directory.CreateDirectory(reports);
            return new FileStream(Path.Combine(reports, "application.lock"), FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
        }
        catch (IOException ex) when ((ex.HResult & 0xffff) == 32) // Windows sharing violation
        {
            Fail($"Another DataQuality operation is running in {root}.", "wait for it to finish and retry.", 4);
            throw;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Fail($"Cannot lock the application in {root}.", $"check write access to {reports}.", 4, [ex.Message]);
            throw;
        }
    }

    public async Task RunPhaseAsync(MetaCliInvocation invocation)
    {
        var root = Directory.GetCurrentDirectory();
        var phase = invocation.Required("name");
        using var stop = new CancellationTokenSource();
        void Cancel(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            stop.Cancel();
        }

        Console.CancelKeyPress += Cancel;
        try
        {
            var settings = ApplicationSettings.Load(Path.Combine(root, ApplicationSetup.Configuration));
            bool.TryParse(Environment.GetEnvironmentVariable("META_MESH_VERBOSE"), out var verbose);
            var indent = !verbose && phase is not ("status" or "inspect" or "run") ? "  " : "";
            var operation = new ApplicationPhase(root, settings, message => presenter.WriteInfo(indent + message), verbose);
            await operation.ExecuteAsync(phase, stop.Token);
        }
        catch (OperationCanceledException)
        {
            Fail($"Operation {phase} interrupted.", "review the application reports before resuming.", 130);
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, $"check the application configuration and the {phase} inputs.", 4);
        }
        finally
        {
            Console.CancelKeyPress -= Cancel;
        }
    }

    public async Task RunChecksAsync(MetaCliInvocation invocation)
    {
        if (!invocation.IsPresent("connection-env"))
        {
            if (invocation.IsPresent("parallelism") || invocation.IsPresent("timeout-seconds") || invocation.IsPresent("source-database"))
                Fail("Direct execution options require --connection-env.", "provide the connection variable or run without options to use application settings.");
            await RunApplicationAsync(invocation);
            return;
        }
        if (invocation.IsPresent("application"))
            Fail("Choose either --application or --connection-env.", "use --application to run the deployed checks in your application.");
        var variable = invocation.Required("connection-env");
        if (variable.Contains('='))
            Fail("--connection-env requires an environment variable name.", "store the connection string in an environment variable and supply its name.");
        var connectionString = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(connectionString))
            Fail($"The environment variable {variable} is empty or missing.", "set it to the check store connection string.");
        var source = invocation.Optional("source-database");
        if (source is { Length: > 128 } || (source is not null && string.IsNullOrWhiteSpace(source)))
            Fail("Invalid source database name.", "supply a name of 1 to 128 characters.");
        var parallelism = ReadPositiveInt(invocation.Required("parallelism"), "--parallelism", "run");
        var timeoutSeconds = ReadPositiveInt(invocation.Required("timeout-seconds"), "--timeout-seconds", "run");
        // CancellationTokenSource.CancelAfter accepts a delay of at most 2^32 - 2 milliseconds.
        if (timeoutSeconds > (uint.MaxValue - 1) / 1000)
            Fail("The check timeout is too large.", "set --timeout-seconds to at most 4294967.");

        using var stop = new CancellationTokenSource();
        void Cancel(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            stop.Cancel();
        }

        Console.CancelKeyPress += Cancel;
        try
        {
            var runner = new SqlCheckRunner(connectionString!);
            List<string> sources = source is null ? await runner.RegisteredSourcesAsync(stop.Token) : [source];
            if (sources.Count == 0)
                Fail("No sources are registered.", "deploy checks to the selected store first.", 4);

            var failed = false;
            var missingCounts = false;
            foreach (var database in sources)
            {
                presenter.WriteInfo($"{database}:");
                CheckRunSummary result;
                using (var progress = new CommandProgress(message => presenter.WriteInfo(message)))
                {
                    progress.Report(new("Planning checks", 0, 0, null));
                    result = await runner.RunAsync(database, parallelism, timeoutSeconds, stop.Token,
                        p => progress.Report(new("Checks", p.Completed, p.Total, p.Active > 0 ? $"{p.Active} running" : null)));
                }
                var successful = result.Finished - result.Errors - result.TimedOut;
                var tables = result.TablesCounted + result.TablesUnavailable;
                if (result.Finished + result.Skipped > 0 || tables == 0)
                {
                    var counts = new List<string> { $"{successful} succeeded" };
                    if (result.Errors > 0) counts.Add(result.Errors == 1 ? "1 error" : $"{result.Errors} errors");
                    if (result.TimedOut > 0) counts.Add($"{result.TimedOut} timed out");
                    if (result.Skipped > 0) counts.Add($"{result.Skipped} skipped");
                    presenter.WriteInfo($"  Run {result.RunId}: {string.Join(", ", counts)}");
                }
                if (tables > 0)
                    presenter.WriteInfo($"  Table counts: {result.TablesCounted}/{tables} recorded");
                if (result.TablesUnavailable > 0)
                {
                    missingCounts = true;
                    presenter.WriteInfo($"  Unavailable: {result.TablesUnavailable}");
                    presenter.WriteInfo($"  SELECT SchemaName, TableName FROM MetaDQ.dbo.TableCountHistory WHERE RunId = {result.RunId} AND EstimatedRows IS NULL;");
                }
                if (result.CriticalAlarms > 0) presenter.WriteInfo($"  Critical alarms: {result.CriticalAlarms}");
                if (result.Warnings > 0) presenter.WriteInfo($"  Warnings: {result.Warnings}");
                if (result.TimedOut > 0 || result.Skipped > 0)
                    presenter.WriteInfo("  Timed-out checks are skipped until a manual retry succeeds.");
                failed |= result.Errors > 0 || result.TimedOut > 0 || result.Status == "Failed";
            }
            if (failed)
                throw new MetaCliExitException(4, "Review unsuccessful checks with EXEC MetaDQ.dbo.Diagnostics;");
            if (missingCounts)
                throw new MetaCliExitException(4, "Some table counts are unavailable. Check table access and refresh the schema.");
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            if (stop.IsCancellationRequested)
                Fail("Check run interrupted.", "review the interrupted run with EXEC MetaDQ.dbo.Diagnostics;", 130);
            if (ex is ArgumentException or FormatException)
                Fail("Invalid check store connection string.", $"check the value of {variable}.");
            Fail("Cannot run registered checks.", "check the store connection and deployment.", 4, [ex.Message]);
        }
        finally
        {
            Console.CancelKeyPress -= Cancel;
        }
    }

    public void RunInspect(MetaCliInvocation invocation, MetaDataQualityModel model)
    {
        var workspacePath = ResolveWorkspacePath(invocation);
        var topCases = ReadPositiveInt(invocation.Required("top-cases"), "--top-cases");
        var showCases = invocation.Flag("show-cases")
                        || invocation.IsPresent("top-cases")
                        || invocation.Flag("show-candidate-ids");
        var showCandidateIds = invocation.Flag("show-candidate-ids");

        try
        {
            var result = inspectionService.Inspect(model, workspacePath);
            presenter.WriteInfo($"Checks ready for SQL: {result.CheckCount}");
            if (result.BindingAssessment is { } assessment)
            {
                presenter.WriteInfo($"Transforms assessed: {assessment.Attempted} (validated: {assessment.Validated})");
                presenter.WriteInfo($"Target contract violations: {assessment.Violations.Count}");
                presenter.WriteInfo($"Assessment limitations: {assessment.Limitations.Count}");
                if (showCases)
                {
                    var observations = assessment.Violations.Select(v => v.AssessmentObservation).Concat(assessment.Limitations).ToArray();
                    foreach (var item in observations.Take(topCases))
                        presenter.WriteInfo($"  {item.TransformAssessment.TransformScriptName} [{item.DiagnosticCode}] {item.MetaSchemaFieldId ?? item.MetaSchemaSchemaObjectId ?? item.SiteId}: {item.Explanation}");
                    if (observations.Length > topCases)
                        presenter.WriteInfo($"  Showing {topCases} of {observations.Length} observations. Increase with --top-cases.");
                }
            }
            else
                presenter.WriteInfo("Binding assessment evidence unavailable.");
            foreach (var group in result.NonExecutableFindings)
            {
                presenter.WriteInfo($"Checks skipped ({group.CandidateIds.Count}): {group.Reason}");
                if (showCandidateIds)
                    presenter.WriteInfo($"  Check ids: {string.Join(", ", group.CandidateIds)}");
            }
            foreach (var group in result.UnsupportedJoinPatterns.GroupBy(pattern => pattern.Reason, StringComparer.Ordinal)
                         .OrderBy(group => group.Key, StringComparer.Ordinal))
            {
                presenter.WriteInfo($"Joins without a generated comparison ({group.Count()}): {group.Key}");
                if (showCases)
                    presenter.WriteInfo($"  Join pattern ids: {string.Join(", ", group.Take(topCases).Select(pattern => pattern.JoinPatternId))}");
            }

            if (result.CheckFamilies.Count > 0)
            {
                presenter.WriteInfo(string.Empty);
                presenter.WriteInfo("Checks:");
                foreach (var family in result.CheckFamilies)
                {
                    presenter.WriteInfo($"  {family.Label}: {family.Count}");
                }
            }

            if (result.RelationshipSituationCount > 0)
            {
                presenter.WriteInfo(string.Empty);
                presenter.WriteInfo($"Relationships captured: {result.RelationshipSituationCount}");
            }

            if (result.CorpusInference.RelationshipCount > 0)
            {
                presenter.WriteInfo(string.Empty);
                presenter.WriteInfo("Corpus Inference:");
                presenter.WriteInfo($"  Relationships observed: {result.CorpusInference.RelationshipCount}");
                presenter.WriteInfo($"  Dominant relationship patterns: {result.CorpusInference.DominantRelationshipPatternCount}");
                presenter.WriteInfo($"  Column equivalence edges: {result.CorpusInference.ColumnEquivalenceEdgeCount}");
                presenter.WriteInfo($"  Minority join-pattern checks: {FormatCheckSummary(result.CorpusInference.MinorityJoinPattern)}");
                presenter.WriteInfo($"  Incomplete-composite checks: {FormatCheckSummary(result.CorpusInference.IncompleteComposite)}");
                presenter.WriteInfo($"  Suspicious-extra-predicate checks: {FormatCheckSummary(result.CorpusInference.SuspiciousExtraPredicate)}");
                presenter.WriteInfo($"  Missing-common-filter checks: {FormatCheckSummary(result.CorpusInference.MissingCommonFilter)}");
                presenter.WriteInfo($"  Minority column-equivalence checks: {FormatCheckSummary(result.CorpusInference.MinorityColumnEquivalence)}");
                presenter.WriteInfo($"  Optionality-drift (inner vs usually optional): {FormatCheckSummary(result.CorpusInference.InnerAgainstUsuallyOptional)}");
                presenter.WriteInfo($"  Optionality-drift (left vs usually mandatory): {FormatCheckSummary(result.CorpusInference.LeftAgainstUsuallyMandatory)}");
                presenter.WriteInfo($"  Implied fanout-risk checks: {FormatCheckSummary(result.CorpusInference.ImpliedJoinFanout)}");
                presenter.WriteInfo($"  Implied output-duplicate-risk checks: {FormatCheckSummary(result.CorpusInference.ImpliedOutputDuplicate)}");
            }

            if (result.OutsideScopeCount > 0)
            {
                presenter.WriteInfo(string.Empty);
                presenter.WriteInfo($"Outside generation scope: {result.OutsideScopeCount}");
            }

            if (showCases && result.CheckSituations.Count > 0)
            {
                presenter.WriteInfo(string.Empty);
                presenter.WriteInfo("Relationship Cases:");
                var visible = result.CheckSituations.Take(topCases).ToArray();
                for (var i = 0; i < visible.Length; i++)
                {
                    var situation = visible[i];
                    presenter.WriteInfo($"  {i + 1}. {situation.JoinDescription}");
                    presenter.WriteInfo($"     Keys: {situation.JoinCondition}");
                    presenter.WriteInfo($"     SQL join: {situation.JoinType}");
                    presenter.WriteInfo($"     Checks: {string.Join(", ", situation.ViewLabels)}");
                    if (showCandidateIds)
                    {
                        presenter.WriteInfo($"     Check ids: {string.Join(", ", situation.CandidateIds)}");
                    }
                }

                if (result.CheckSituations.Count > visible.Length)
                {
                    presenter.WriteInfo($"  Showing {visible.Length} of {result.CheckSituations.Count} relationships. Increase with --top-cases.");
                }
            }
            if (showCases && result.RowReductions.Count > 0)
            {
                presenter.WriteInfo($"Row reductions ({result.RowReductions.Count}):");
                foreach (var item in result.RowReductions.Take(topCases))
                {
                    presenter.WriteInfo($"  {item.Transform}: {item.Operation} over {item.Input} ({item.CandidateIds.Count} checks)");
                    if (showCandidateIds) presenter.WriteInfo($"    Check ids: {string.Join(", ", item.CandidateIds)}");
                }
            }
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(
                "Cannot inspect data-quality workspace.",
                "check the workspace path and retry.",
                4,
                new[]
                {
                    $"  Workspace: {workspacePath}",
                    $"  {ex.Message}",
                });
        }
    }

    private static string ResolveWorkspacePath(MetaCliInvocation invocation) =>
        Path.GetFullPath(invocation.Optional("workspace") ?? Directory.GetCurrentDirectory());

    private void Fail(string message, string next, int exitCode = 1, IEnumerable<string>? details = null)
    {
        var renderedDetails = new List<string>();
        if (details != null)
        {
            renderedDetails.AddRange(details.Where(static item => !string.IsNullOrWhiteSpace(item)));
        }

        renderedDetails.Add($"Next: {next}");
        presenter.WriteFailure(message, renderedDetails);
        throw new MetaCliExitException(exitCode);
    }

    private int ReadPositiveInt(string value, string parameterName, string command = "inspect")
    {
        if (int.TryParse(value, out var result) && result > 0)
        {
            return result;
        }

        Fail($"{parameterName} must be a positive integer.", $"run meta-data-quality help {command} and retry.");
        throw new MetaCliExitException(2);
    }

    private static string FormatCheckSummary(MetaDataQualityCheckSummary summary)
    {
        if (summary.Total == 0)
        {
            return "0";
        }

        var nonExecutable = summary.NonExecutable > 0 ? $", skipped {summary.NonExecutable}" : string.Empty;
        var excluded = summary.OutsideScope > 0 ? $", outside scope {summary.OutsideScope}" : string.Empty;
        return $"{summary.CheckCount}{excluded}{nonExecutable}";
    }
}
