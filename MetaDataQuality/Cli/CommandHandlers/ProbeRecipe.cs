using System.Text.RegularExpressions;
using Meta.Operations.Domain;
using MetaTransformScript.Sql;

internal sealed record ProbeDatabase(string Name, string Environment)
{
    public string ConnectionArgument => "{env:" + Environment + "}";
}
internal sealed record ViewTargetRule(string Source, string Target);

internal static class ProbeRecipe
{
    public static List<ViewTargetRule> StandardRules() =>
    [
        new("dbo.Summary{name}_LoadView", "dbo.Summary{name}"),
        new("{schema}.{name}_LoadView", "{schema}.{name}_Live")
    ];

    public static void Configure(GenericInstance site, GenericInstance run, string meshId,
        IReadOnlyList<ProbeDatabase> databases, string viewSchema, string defaultSchema, IReadOnlyList<ViewTargetRule> rules)
    {
        var target = databases[0];
        var import = Operation(site, meshId, "import", "Collect views and schemas into a new dated snapshot.");
        import.Step("new-snapshot", "meta-data-quality", "import-snapshot");
        var collect = Operation(run, meshId, "collect", "Extract views and schemas, bind, discover checks, and generate the deployment SQL.");
        var sourceArgs = new List<string>();
        for (var i = 0; i < databases.Count; i++)
        {
            var db = databases[i];
            var location = $"Schema-{i + 1}";
            CheckConnection(collect, db, $"verify-database-{i + 1}");
            collect.Step($"extract-schema-{i + 1}", "meta-schema",
                $"extract sqlserver --all-tables --all-schemas --system {Quote(db.Name)} --connection-env {db.ConnectionArgument} --output-xml {location}");
            sourceArgs.Add($"--source-schema {location}");
            AddWorkspace(run, meshId, location, "MetaSchema", db.Name);
        }
        collect.Step("extract-views", "meta-sql",
            $"extract sqlserver --include-views --schema {Quote(viewSchema)} --connection-env {target.ConnectionArgument} --output-xml Sql");
        collect.Step("convert-views", "meta-convert", "sql-to-transform-script --workspace Sql --include-views --output-xml Transforms");
        for (var i = 0; i < rules.Count; i++)
        {
            var rule = rules[i];
            MetaTransformScriptSqlService.ValidateTargetIdentifierPatterns(rule.Source, rule.Target);
            collect.Step($"map-targets-{i + 1}", "meta-transform-script",
                $"target-identifiers from-pattern --workspace Transforms --only-missing --allow-empty --source-pattern {Quote(rule.Source)} --target-pattern {Quote(rule.Target)}");
        }
        collect.Step("bind", "meta-transform-binding",
            $"bind --transform-workspace Transforms {string.Join(" ", sourceArgs)} --target-schema Schema-1 --execute-system {Quote(target.Name)} --execute-system-default-schema-name {Quote(defaultSchema)} --allow-partial --partial-report binding-partial.tsv --output-xml Binding");
        collect.Step("discover", "meta-data-quality", "from-transform-workspace --transform-workspace Transforms --binding-workspace Binding --output-xml Checks");
        collect.Step("promote", "meta-data-quality", "promote --workspace Checks --all");
        collect.Step("generate-sql", "meta-convert", "data-quality-to-sql --workspace Checks --out Deploy.sql");
        AddWorkspace(run, meshId, "Sql", "MetaSql", "Extracted SQL Server views");
        AddWorkspace(run, meshId, "Transforms", "MetaTransformScript", "Parsed views");
        AddWorkspace(run, meshId, "Binding", "MetaTransformBinding", "Schema binding and validation");
        AddWorkspace(run, meshId, "Checks", "MetaDataQuality", "Discovered checks and binding assessment");

        Operation(run, meshId, "inspect", "Review the checks and assessment in this snapshot.")
            .Step("inspect", "meta-data-quality", "inspect --workspace Checks --show-cases");
        var deploy = Operation(run, meshId, "deploy", "Install this snapshot's generated SQL and the MetaDQ review store.");
        CheckConnection(deploy, target, "verify-database");
        deploy.Step("deploy", "meta-sql", $"execute --connection-env {target.ConnectionArgument} --file Deploy.sql --timeout-seconds 120");
        var execute = Operation(site, meshId, "run", "Measure the currently deployed checks and save their results in MetaDQ.");
        CheckConnection(execute, target, "verify-database");
        execute.Step("measure", "meta-sql", $"execute --connection-env {target.ConnectionArgument} --query \"EXEC dq.Run @All = 1;\" --timeout-seconds 0");
    }

    private static void CheckConnection(Steps steps, ProbeDatabase db, string name)
    {
        var sql = $"IF ISNULL(DB_ID(N'{db.Name.Replace("'", "''")}'), -1) <> DB_ID() THROW 50000, 'Connection variable selects the wrong probe database.', 1;";
        steps.Step(name, "meta-sql", $"execute --connection-env {db.ConnectionArgument} --query {Quote(sql)}");
    }

    // Mesh passes a command line to a native process; quote literal input before Mesh expands its own tokens.
    private static string Quote(string value)
    {
        if (value.Any(char.IsControl) || Regex.IsMatch(value, @"\{(?:mesh\.(?:root|workspace)\}|env:|workspace:)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            throw new ArgumentException("Control characters and reserved Mesh substitution tokens cannot be used in a probe argument.");
        return "\"" + Regex.Replace(value, @"(\\*)(""|$)", m =>
            new string('\\', m.Groups[1].Length * 2) + (m.Groups[2].Length == 0 ? "" : "\\\"")) + "\"";
    }

    private static Steps Operation(GenericInstance instance, string meshId, string name, string description)
    {
        var record = new GenericRecord
        {
            Id = "operation:" + name, Values = { ["Name"] = name, ["Description"] = description },
            RelationshipIds = { ["MeshId"] = meshId }
        };
        instance.GetOrCreateEntityRecords("Operation").Add(record);
        return new Steps(instance, record.Id);
    }

    private sealed class Steps(GenericInstance instance, string operationId)
    {
        private string? previous;

        public void Step(string name, string executable, string arguments)
        {
            var step = new GenericRecord
            {
                Id = $"{operationId}:{name}", Values = { ["Name"] = name, ["Executable"] = executable, ["Arguments"] = arguments },
                RelationshipIds = { ["OperationId"] = operationId }
            };
            if (previous != null) step.RelationshipIds["PreviousStepId"] = previous;
            instance.GetOrCreateEntityRecords("OperationStep").Add(step);
            previous = step.Id;
        }
    }

    private static void AddWorkspace(GenericInstance run, string meshId, string location, string model, string description)
    {
        var workspace = new GenericRecord
        {
            Id = $"workspace:{location}", Values = { ["Name"] = location, ["ModelName"] = model, ["Description"] = description },
            RelationshipIds = { ["MeshId"] = meshId }
        };
        run.GetOrCreateEntityRecords("Workspace").Add(workspace);
        run.GetOrCreateEntityRecords("XmlWorkspace").Add(new GenericRecord
        {
            Id = $"xml:{location}", Values = { ["Path"] = location }, RelationshipIds = { ["WorkspaceId"] = workspace.Id }
        });
    }
}
