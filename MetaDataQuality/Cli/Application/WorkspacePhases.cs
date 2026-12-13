using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal sealed class WorkspacePhases(string root, ApplicationSettings settings, ApplicationTools tools)
{
    private IEnumerable<QualitySystem> TransformSystems => settings.Systems.Where(s => s.ImportTransforms);
    private IEnumerable<QualitySystem> CheckSystems => settings.Systems.Where(s => s.GenerateDataQuality);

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
        var inputs = settings.Systems.Select(system => (system, connection: ApplicationTools.Connection(system))).ToArray();

        ApplicationTools.RemoveOutput(root, "SchemaWS");
        var failures = new List<string>();
        const string variable = "META_DQ_SQL_SOURCE";
        foreach (var (system, connection) in inputs)
        {
            tools.Info(system.SystemName);
            var result = await tools.DoAsync("meta-schema",
                ["extract", "sqlserver", "--output-xml", Workspace("SchemaWS", system),
                    "--connection-env", variable, "--system", system.SystemName, "--all-schemas", "--all-tables"],
                token, new Dictionary<string, string> { [variable] = connection }, diagnosticsOnly: true, activity: "Reading schema");
            if (result != 0)
                failures.Add(system.Key);
        }
        RequireSuccess("Schema extraction", failures);
    }

    private async Task BindAsync(CancellationToken token)
    {
        var systems = WithInputs(TransformSystems, "TransformWS").ToList();
        ApplicationTools.RemoveOutput(root, "BindingWS");
        var failures = new List<string>();
        foreach (var system in systems)
        {
            tools.Info(system.SystemName);
            var result = await tools.DoAsync("meta-transform-binding", BindingArguments(root, tools.ReportDirectory, system),
                token, activity: "Loading workspaces");
            if (result != 0)
                failures.Add(system.Key);
        }
        RequireSuccess("Binding", failures);
    }

    internal static IEnumerable<string> BindingArguments(string root, string reportDirectory, QualitySystem system)
    {
        var arguments = new List<string> { "bind", "--transform-workspace", Path.Combine(root, "TransformWS", system.Key) };
        foreach (var source in system.SourceSystems)
            arguments.AddRange(["--source-schema", Path.Combine(root, "SchemaWS", source)]);
        arguments.AddRange(["--target-schema", Path.Combine(root, "SchemaWS", system.Key),
            "--execute-system", system.SystemName, "--output-xml", Path.Combine(root, "BindingWS", system.Key)]);
        if (system.IgnoreTargetColumnsIfPresent.Count != 0)
            arguments.AddRange(["--ignore-target-columns-if-present", string.Join(",", system.IgnoreTargetColumnsIfPresent)]);
        arguments.AddRange(["--allow-partial", "--partial-report", Path.Combine(reportDirectory, $"binding-{system.Key}-partial.tsv")]);
        if (!string.IsNullOrWhiteSpace(system.DefaultSchema))
            arguments.AddRange(["--execute-system-default-schema-name", system.DefaultSchema]);
        return arguments;
    }

    private async Task GenerateAsync(CancellationToken token)
    {
        if (!CheckSystems.Any())
        {
            tools.Info("No systems have GenerateDataQuality enabled.");
            return;
        }

        var systems = WithInputs(CheckSystems, "TransformWS", "BindingWS").ToList();
        ApplicationTools.RemoveOutput(root, "DataQualityWS");
        foreach (var system in CheckSystems)
            File.Delete(PackPath(system));

        var failures = new List<string>();
        foreach (var system in systems)
        {
            tools.Info(system.SystemName);
            var quality = Workspace("DataQualityWS", system);
            var convert = new List<string> { "data-quality-to-sql", "--workspace", quality, "--out", PackPath(system) };
            if (SourceDatabase(system) is { Length: > 0 } source)
                convert.AddRange(["--source-database", source]);

            if (await tools.DoAsync("meta-data-quality",
                    ["from-transform-workspace", "--transform-workspace", Workspace("TransformWS", system),
                        "--binding-workspace", Workspace("BindingWS", system), "--output-xml", quality], token, activity: "Generating checks") != 0 ||
                await tools.DoAsync("meta-data-quality", ["inspect", "--workspace", quality], token, diagnosticsOnly: true, activity: "Inspecting checks") != 0 ||
                await tools.DoAsync("meta-convert", convert, token, diagnosticsOnly: true, activity: "Writing SQL") != 0)
                failures.Add(system.Key);
            else
                tools.Info($"Created {Path.GetFileName(PackPath(system))}");
        }
        RequireSuccess("Check generation", failures);
    }

    private static string? SourceDatabase(QualitySystem system)
    {
        if (system.ExpectedDatabase is { Length: > 0 })
            return system.ExpectedDatabase;
        if (system.ConnectionEnv is { Length: > 0 } variable &&
            Environment.GetEnvironmentVariable(variable) is { Length: > 0 })
            return new SqlConnectionStringBuilder(ApplicationTools.Connection(system)).InitialCatalog;
        return null;
    }

    private async Task InspectAsync(CancellationToken token)
    {
        foreach (var system in WithInputs(CheckSystems, "DataQualityWS"))
        {
            var quality = Workspace("DataQualityWS", system);
            if (await tools.DoAsync("meta-data-quality", ["inspect", "--workspace", quality, "--show-cases"], token) != 0)
                throw new InvalidOperationException($"Inspection failed for {system.Key}. See {tools.LastLogFile}.");
        }
    }

    private IEnumerable<QualitySystem> WithInputs(IEnumerable<QualitySystem> systems, params string[] folders)
    {
        foreach (var system in systems)
        {
            var missing = folders.Select(folder => Workspace(folder, system))
                .FirstOrDefault(path => !File.Exists(Path.Combine(path, "workspace.meta")));
            if (missing is null)
                yield return system;
            else if (!SqlModules.IsSchemaOnly(root, system))
                throw new InvalidOperationException($"Missing workspace for {system.Key}. Expected {missing}.");
        }
    }

    private string Workspace(string folder, QualitySystem system) => Path.Combine(root, folder, system.Key);
    private string PackPath(QualitySystem system) => Path.Combine(root, $"DataQualityViews-{system.Key}.sql");

    private void RequireSuccess(string operation, List<string> failures)
    {
        if (failures.Count > 0)
            throw new InvalidOperationException($"{operation} failed for {string.Join(", ", failures)}. See {tools.ReportDirectory}.");
    }
}
