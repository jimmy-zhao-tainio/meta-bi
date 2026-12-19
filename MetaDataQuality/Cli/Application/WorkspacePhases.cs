using MetaDataQuality.Core;
using MetaDataQuality.Core.Application;
using MetaDataQuality.SqlServer;

namespace MetaDataQuality.Cli.Application;

internal sealed class WorkspacePhases(string root, ApplicationSettings settings, ApplicationTools tools)
{
    private IEnumerable<QualitySystem> TransformSystems => settings.Systems.Where(s => s.ImportTransforms);
    private IEnumerable<ApplicationWorkspaces> CheckSystems => settings.Systems
        .Where(s => s.GenerateDataQuality).Select(s => new ApplicationWorkspaces(root, s));

    public Task ExecuteAsync(string phase, CancellationToken token) => phase switch
    {
        "import-transforms" => new WorkspaceImport(root, tools).ImportAsync(TransformSystems, token),
        "extract-schemas" => ExtractAsync(token),
        "bind" => BindAsync(token),
        "generate" => GenerateAsync(token),
        "inspect" => InspectAsync(token),
        _ => throw new InvalidOperationException($"Unknown workspace operation '{phase}'.")
    };

    private async Task ExtractAsync(CancellationToken token)
    {
        // Check the entire configuration before replacing an existing set of schemas.
        var inputs = settings.Systems.Select(system => (system, connection: SqlCheckSource.FromSystem(system).GetConnectionString())).ToArray();

        token.ThrowIfCancellationRequested();
        DataQualityApplication.RemoveOutput(root, "SchemaWS");
        var failures = new List<string>();
        const string variable = "META_DQ_SQL_SOURCE";
        foreach (var (system, connection) in inputs)
        {
            if (tools.Verbose || inputs.Length > 1) tools.Info(system.SystemName);
            var arguments = new List<string>
            {
                "extract", "sqlserver", "--output-xml", new ApplicationWorkspaces(root, system).Schema,
                "--connection-env", variable, "--system", system.SystemName, "--all-schemas", "--all-tables"
            };
            if (system.GenerateDataQuality && system.AllowEmptyTransforms)
                arguments.Add("--allow-empty-database");
            var result = await tools.DoAsync("meta-schema", arguments,
                token, new Dictionary<string, string> { [variable] = connection }, diagnosticsOnly: true, activity: "Reading schema");
            if (result != 0)
                failures.Add(system.Key);
        }
        RequireSuccess("Schema extraction", failures);
    }

    private async Task BindAsync(CancellationToken token)
    {
        var systems = TransformSystems.Select(system => new ApplicationWorkspaces(root, system))
            .Where(workspaces => workspaces.RequiresBinding()).ToList();
        foreach (var workspace in systems)
            workspace.ValidateBindingInputs();
        token.ThrowIfCancellationRequested();
        DataQualityApplication.RemoveOutput(root, "BindingWS");
        var failures = new List<string>();
        foreach (var workspace in systems)
        {
            var system = workspace.Database;
            if (tools.Verbose || systems.Count > 1) tools.Info(system.SystemName);
            var result = await tools.DoAsync("meta-transform-binding", BindingArguments(root, tools.ReportDirectory, system),
                token, activity: "Loading workspaces");
            if (result != 0)
                failures.Add(system.Key);
        }
        RequireSuccess("Binding", failures);
    }

    internal static IEnumerable<string> BindingArguments(string root, string reportDirectory, QualitySystem system)
    {
        var workspaces = new ApplicationWorkspaces(root, system);
        var arguments = new List<string> { "bind", "--transform-workspace", workspaces.Transforms };
        foreach (var source in system.SourceSystems)
            arguments.AddRange(["--source-schema", Path.Combine(root, "SchemaWS", source)]);
        arguments.AddRange(["--target-schema", workspaces.Schema,
            "--execute-system", system.SystemName, "--output-xml", workspaces.Binding]);
        if (system.IgnoreTargetColumnsIfPresent.Count != 0)
            arguments.AddRange(["--ignore-target-columns-if-present", string.Join(",", system.IgnoreTargetColumnsIfPresent)]);
        arguments.AddRange(["--allow-partial", "--partial-report", Path.Combine(reportDirectory, $"binding-{system.Key}-partial.tsv")]);
        if (!string.IsNullOrWhiteSpace(system.DefaultSchema))
            arguments.AddRange(["--execute-system-default-schema-name", system.DefaultSchema]);
        return arguments;
    }

    private async Task GenerateAsync(CancellationToken token)
    {
        var systems = CheckSystems.Select(workspace =>
        {
            token.ThrowIfCancellationRequested();
            var database = SqlCheckSource.DatabaseName(workspace.Database);
            var (discover, ruleCount) = workspace.PrepareGeneration(database);
            return (Workspace: workspace, Database: database, Discover: discover, RuleCount: ruleCount);
        }).ToList();
        if (systems.Count == 0)
        {
            tools.Info("No databases selected for checks.");
            return;
        }

        token.ThrowIfCancellationRequested();
        DataQualityApplication.RemoveOutput(root, "DataQualityWS");
        foreach (var input in systems)
            File.Delete(input.Workspace.DeploymentSql);

        var failures = new List<string>();
        foreach (var (workspace, database, discover, ruleCount) in systems)
        {
            token.ThrowIfCancellationRequested();
            var system = workspace.Database;
            if (tools.Verbose || systems.Count > 1) tools.Info(system.SystemName);
            var convert = new List<string>
            {
                "data-quality-to-sql", "--out", workspace.DeploymentSql,
                "--source-database", database, "--monitor-schema", workspace.Schema
            };
            if (ruleCount.HasValue)
                convert.AddRange(["--rules", workspace.Rules]);
            if (discover)
            {
                convert.AddRange(["--workspace", workspace.Checks]);
                if (!await DiscoverAsync(workspace, token) || !await InspectAsync(workspace, false, token))
                {
                    failures.Add(system.Key);
                    continue;
                }
            }
            if (await tools.DoAsync("meta-convert", convert, token, diagnosticsOnly: true, activity: "Writing SQL") != 0)
            {
                failures.Add(system.Key);
                continue;
            }
            if (ruleCount is int count)
                tools.Info($"{count} business {(count == 1 ? "rule" : "rules")}");
            tools.Info($"Created {Path.GetFileName(workspace.DeploymentSql)}");
        }
        RequireSuccess("Check generation", failures);
    }

    private async Task InspectAsync(CancellationToken token)
    {
        foreach (var workspace in CheckSystems.Where(ws => ws.RequiresInspection()))
            if (!await InspectAsync(workspace, true, token))
                throw new InvalidOperationException($"Inspection failed for {workspace.Database.Key}. See {tools.LastLogFile}.");
    }

    private Task<bool> DiscoverAsync(ApplicationWorkspaces workspace, CancellationToken token) =>
        RunLoggedAsync("Generating checks", workspace.Transforms, () => workspace.DiscoverAsync(token),
            (result, write) => CheckWorkspaceOutput.Discovery(result, workspace.Checks, !tools.Verbose, write),
            true, token);

    private Task<bool> InspectAsync(ApplicationWorkspaces workspace, bool showCases, CancellationToken token) =>
        RunLoggedAsync("Inspecting checks", workspace.Checks,
            () => new MetaDataQualityInspectionService().InspectWorkspaceAsync(workspace.Checks, token),
            (result, write) => CheckWorkspaceOutput.Inspection(result, write, showCases),
            showCases, token);

    private async Task<bool> RunLoggedAsync<T>(string activity, string input, Func<Task<T>> execute,
        Action<T, Action<string>> present, bool showOutput, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var log = tools.OpenLog("meta-data-quality");
        using var progress = new CommandProgress(tools.Info);
        if (!tools.Verbose)
            progress.Report(new(activity, 0, 0, null));

        void Write(string line)
        {
            log.WriteLine(line);
            if (showOutput || tools.Verbose)
                tools.Info(line);
        }

        T result;
        try
        {
            result = await execute();
            token.ThrowIfCancellationRequested();
        }
        catch (Exception ex) when (ex is not OperationCanceledException && !token.IsCancellationRequested)
        {
            progress.Clear();
            var diagnostic = $"{activity} failed for {input}. {ex.Message}";
            log.WriteLine(diagnostic);
            tools.Info(diagnostic);
            return false;
        }
        progress.Clear();
        present(result, Write);
        return true;
    }

    private void RequireSuccess(string operation, List<string> failures)
    {
        if (failures.Count > 0)
            throw new InvalidOperationException($"{operation} failed for {string.Join(", ", failures)}. See {tools.ReportDirectory}.");
    }
}
