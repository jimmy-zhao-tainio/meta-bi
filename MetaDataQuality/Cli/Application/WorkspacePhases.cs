using MetaDataQuality.Core.Rules;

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
            if (tools.Verbose || inputs.Length > 1) tools.Info(system.SystemName);
            var arguments = new List<string>
            {
                "extract", "sqlserver", "--output-xml", Workspace("SchemaWS", system),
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
        var systems = WithInputs(TransformSystems, "TransformWS").ToList();
        ApplicationTools.RemoveOutput(root, "BindingWS");
        var failures = new List<string>();
        foreach (var system in systems)
        {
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
        var systems = CheckSystems.ToList();
        if (systems.Count == 0)
        {
            tools.Info("No databases selected for checks.");
            return;
        }

        var discovered = WithInputs(systems, "TransformWS", "BindingWS").ToHashSet();
        ApplicationTools.RemoveOutput(root, "DataQualityWS");
        foreach (var system in systems)
            File.Delete(PackPath(system));

        var failures = new List<string>();
        foreach (var system in systems)
        {
            var schema = Workspace("SchemaWS", system);
            if (!File.Exists(Path.Combine(schema, "workspace.meta")))
                throw new InvalidOperationException($"Missing schema for {system.Key}. Run meta-data-quality import to create {schema}.");
            var rules = Workspace("Rules", system);
            var hasRules = Directory.Exists(rules);
            if (tools.Verbose || systems.Count > 1) tools.Info(system.SystemName);
            var quality = Workspace("DataQualityWS", system);
            var convert = new List<string>
            {
                "data-quality-to-sql", "--out", PackPath(system),
                "--source-database", ApplicationTools.DatabaseName(system), "--monitor-schema", schema
            };
            if (hasRules)
                convert.AddRange(["--rules", rules]);
            if (discovered.Contains(system))
            {
                convert.AddRange(["--workspace", quality]);
                if (await tools.DoAsync("meta-data-quality",
                    ["from-transform-workspace", "--transform-workspace", Workspace("TransformWS", system),
                        "--binding-workspace", Workspace("BindingWS", system), "--output-xml", quality], token, activity: "Generating checks") != 0 ||
                    await tools.DoAsync("meta-data-quality", ["inspect", "--workspace", quality], token, diagnosticsOnly: true, activity: "Inspecting checks") != 0)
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
            if (hasRules)
            {
                var count = RuleSet.Load(rules).Rules.Count;
                tools.Info($"{count} business {(count == 1 ? "rule" : "rules")}");
            }
            tools.Info($"Created {Path.GetFileName(PackPath(system))}");
        }
        RequireSuccess("Check generation", failures);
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
