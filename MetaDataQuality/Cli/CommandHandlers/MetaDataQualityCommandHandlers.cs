using System.Diagnostics;
using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using MetaCli.Core;
using MetaDataQuality;
using MetaDataQuality.Core;
using MetaDataQuality.Core.Application;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.SqlServer;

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
                invocation.Values("candidate-kind"),
                outputDirectory: invocation.IsPresent("output-xml") || invocation.IsPresent("output-csharp") ? output : null);
            CliProgress.Report("Saving checks", 0, 0);
            await workspaces.CreateAsync("output", result.Model, global::MetaDataQuality.Core.MetaDataQualityModels.LoadContract(), new global::MetaDataQuality.MetaDataQualityWorkspaceBinding()).ConfigureAwait(false);

            CheckWorkspaceOutput.Discovery(result, output, CliProgress.IsForwarded, line => presenter.WriteInfo(line));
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
        if (!File.Exists(Path.Combine(root, DataQualityApplication.Mesh, "workspace.meta")) ||
            !File.Exists(Path.Combine(root, DataQualityApplication.Configuration, "workspace.meta")))
            Fail($"Missing a DataQuality application workspace in {root}.",
                "run from the application folder or use meta-data-quality setup to create a new application.");
        return root;
    }

    public void ShowConfiguration(MetaCliInvocation invocation)
    {
        var root = ApplicationRoot(invocation.Optional("application"));
        try
        {
            var settings = DataQualityApplication.LoadSettings(root);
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
        var mesh = Path.Combine(root, DataQualityApplication.Mesh);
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
            return DataQualityApplication.Lock(root);
        }
        catch (InvalidOperationException ex)
        {
            Fail(ex.Message, "wait for it to finish and retry.", 4);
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
            var settings = DataQualityApplication.LoadSettings(root);
            bool.TryParse(Environment.GetEnvironmentVariable("META_MESH_VERBOSE"), out var verbose);
            var indent = !verbose && phase is not ("status" or "inspect" or "run") ? "  " : "";
            var operation = new ApplicationPhase(root, settings, message => presenter.WriteInfo(indent + message), verbose);
            await operation.ExecuteAsync(phase, stop.Token);
        }
        catch (Exception ex) when (ex is OperationCanceledException || stop.IsCancellationRequested)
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
        if (timeoutSeconds > SqlCheckRunner.MaxTimeoutSeconds)
            Fail("The check timeout is too large.", $"set --timeout-seconds to at most {SqlCheckRunner.MaxTimeoutSeconds}.");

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
            IReadOnlyList<string> sources = source is null ? await runner.RegisteredSourcesAsync(stop.Token) : [source];
            if (sources.Count == 0)
                Fail("No sources are registered.", "deploy checks to the selected store first.", 4);

            await CheckRunCommand.ExecuteAsync(runner, sources, parallelism, timeoutSeconds,
                message => presenter.WriteInfo(message), stop.Token);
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
            CheckWorkspaceOutput.Inspection(result, line => presenter.WriteInfo(line), showCases, topCases, showCandidateIds);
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
}
