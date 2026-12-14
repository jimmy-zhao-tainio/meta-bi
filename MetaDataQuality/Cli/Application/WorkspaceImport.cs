namespace MetaDataQuality.Cli.Application;

internal sealed class WorkspaceImport(string root, ApplicationTools tools)
{
    internal sealed record Input(QualitySystem System, SqlModule Module, string? Target)
    {
        public string TargetName(bool corpus) => Target is null ? "" : corpus ? $"{System.SystemName}.{Target}" : Target;
    }

    public async Task ImportAsync(IEnumerable<QualitySystem> systems, CancellationToken token)
    {
        using var skipped = new StreamWriter(Path.Combine(tools.ReportDirectory, "import-skipped.tsv"));
        using var successes = new StreamWriter(Path.Combine(tools.ReportDirectory, "import-successes.tsv"));
        using var failures = new StreamWriter(Path.Combine(tools.ReportDirectory, "import-failures.tsv"));
        skipped.WriteLine("Timestamp\tPhase\tDatabase\tObjectKind\tPath\tReason");
        successes.WriteLine("Timestamp\tPhase\tDatabase\tObjectKind\tPath\tTarget\tWorkspace\tLogFile");
        failures.WriteLine("Timestamp\tPhase\tDatabase\tObjectKind\tPath\tTarget\tWorkspace\tExitCode\tFailureKind\tErrorSummary\tLine\tColumn\tLogFile");

        var imports = new List<Input>();
        foreach (var system in systems)
        {
            token.ThrowIfCancellationRequested();
            var modules = SqlModules.ReadManifest(root, system);
            foreach (var file in modules.Where(m => !m.IsTransform))
                skipped.WriteLine($"{DateTime.Now:s}\tFunctionSkip\t{system.Key}\t{file.Kind}\t{file.FilePath}\tOnly views and inline table-valued functions are imported.");
            var inputs = Prepare(system, modules);
            if (inputs.Count == 0)
            {
                if (!system.AllowEmptyTransforms)
                    throw new InvalidOperationException($"No views or inline table-valued functions were found for {system.Key}.");
                if (!SqlModules.IsSchemaOnly(root, system, modules))
                    throw new InvalidOperationException($"Cannot confirm an empty import for {system.Key}. Check the split manifest and unmatched SQL batches.");
                tools.Info($"{system.SystemName} has no views or inline table-valued functions to import.");
            }
            imports.AddRange(inputs);
        }

        ApplicationTools.RemoveOutput(root, "TransformWS");
        if (imports.Count == 0)
            return;

        var rejected = 0;
        var groups = imports.GroupBy(i => i.System.Key).ToList();
        foreach (var group in groups)
        {
            var files = group.OrderByDescending(i => i.Module.Kind, StringComparer.Ordinal)
                .ThenBy(i => i.Module.FilePath, StringComparer.OrdinalIgnoreCase);
            rejected += await ImportBatchAsync(group.Key, files.ToList(), groups.Count > 1, successes, failures, token);
        }

        var corpus = imports.OrderBy(i => i.System.Key, StringComparer.OrdinalIgnoreCase)
            .ThenBy(i => i.Module.Kind, StringComparer.Ordinal)
            .ThenBy(i => i.Module.FilePath, StringComparer.OrdinalIgnoreCase);
        rejected += await ImportBatchAsync("Corpus", corpus.ToList(), groups.Count > 1, successes, failures, token);
        if (rejected > 0)
            throw new InvalidOperationException($"Import had {rejected} failed entries. See {Path.Combine(tools.ReportDirectory, "import-failures.tsv")}.");
    }

    internal static IReadOnlyList<Input> Prepare(QualitySystem system, IEnumerable<SqlModule> modules)
    {
        var mappings = system.TargetMappings.Select(m => (Regex: m.CreateRegex(), m.Replacement)).ToArray();
        var inputs = new List<Input>();
        foreach (var module in modules.Where(m => m.IsTransform))
        {
            string? target = null;
            if (module.Kind == "View")
            {
                foreach (var mapping in mappings)
                {
                    if (!mapping.Regex.IsMatch(module.BaseName))
                        continue;
                    target = mapping.Regex.Replace(module.BaseName, mapping.Replacement, 1);
                    if (string.IsNullOrWhiteSpace(target))
                        throw new InvalidOperationException($"The target mapping for {system.Key} produced an empty target for {module.BaseName}.");
                    break;
                }
            }
            inputs.Add(new Input(system, module, target));
        }
        return inputs;
    }

    private async Task<int> ImportBatchAsync(string key, IReadOnlyList<Input> inputs, bool multipleSources,
        TextWriter successes, TextWriter failures, CancellationToken token)
    {
        var workspace = Path.Combine(root, "TransformWS", key);
        var corpus = key == "Corpus";
        var source = corpus ? "Combined workspace" : inputs[0].System.SystemName;
        var phase = corpus ? "CorpusImport" : "DatabaseImport";

        async Task<(int ExitCode, string Report)> RunAsync(IReadOnlyList<Input> files, string name)
        {
            var manifest = Path.Combine(tools.ReportDirectory, $"{name}.manifest.tsv");
            var report = Path.Combine(tools.ReportDirectory, $"{name}.report.tsv");
            using (var writer = new StreamWriter(manifest))
            {
                writer.WriteLine("Path\tTarget\tDatabase\tObjectKind");
                foreach (var file in files)
                {
                    var target = file.TargetName(corpus);
                    if (target.IndexOfAny(['\t', '\r', '\n']) >= 0 || file.Module.FilePath.IndexOfAny(['\t', '\r', '\n']) >= 0)
                        throw new InvalidOperationException($"A path or target in {key} cannot be represented in the tab-separated import manifest.");
                    writer.WriteLine($"{file.Module.FilePath}\t{target}\t{file.System.Key}\t{file.Module.Kind}");
                }
            }
            var arguments = new List<string> { "from", "sql-files", "--manifest", manifest, "--report", report, "--output-xml", workspace };
            if (tools.Verbose)
                arguments.Add("--verbose");
            if (name != key)
                tools.Info($"Saving {files.Count} successful imports for diagnosis");
            else if (multipleSources || tools.Verbose)
                tools.Info(source);
            var code = await tools.DoAsync("meta-transform-script", arguments, token, diagnosticsOnly: true,
                activity: "Loading SQL files");
            return (code, report);
        }

        var (exitCode, report) = await RunAsync(inputs, key);
        var log = tools.LastLogFile;
        if (!File.Exists(report))
        {
            foreach (var file in inputs)
                failures.WriteLine($"{DateTime.Now:s}\t{phase}\t{file.System.Key}\t{file.Module.Kind}\t{file.Module.FilePath}\t{file.TargetName(corpus)}\t{workspace}\t{exitCode}\tCommandFailed\tMissing import report\t\t\t{log}");
            throw new InvalidOperationException($"The import for {key} produced no report. See {log}.");
        }

        var accepted = new List<Input>();
        foreach (var row in ReadReport(report, inputs))
        {
            var file = row.File;
            var prefix = $"{DateTime.Now:s}\t{phase}\t{file.System.Key}\t{file.Module.Kind}\t{file.Module.FilePath}\t{file.TargetName(corpus)}\t{workspace}";
            if (row.Success)
            {
                accepted.Add(file);
                successes.WriteLine($"{prefix}\t{log}");
            }
            else
                failures.WriteLine($"{prefix}\t{exitCode}\t{row.FailureKind}\t{row.Error}\t{row.Line}\t{row.Column}\t{log}");
        }

        var rejected = inputs.Count - accepted.Count;
        if ((exitCode == 0) != (rejected == 0))
            throw new InvalidOperationException($"Import exit code {exitCode} disagrees with {report}. See {log}.");

        // The importer only saves on complete success. Retain the original failures
        // and save the successful subset once for diagnosis. Generation stays blocked.
        if (rejected > 0 && accepted.Count > 0)
        {
            if (Directory.Exists(workspace))
                throw new InvalidOperationException($"Unexpected partial workspace at {workspace}. See {log}.");
            var retry = await RunAsync(accepted, $"{key}.successful");
            if (retry.ExitCode != 0 || ReadReport(retry.Report, accepted).Any(r => !r.Success))
                throw new InvalidOperationException($"Cannot save the successful subset for {key}. See {tools.LastLogFile}.");
        }
        if (accepted.Count > 0 && !File.Exists(Path.Combine(workspace, "workspace.meta")))
            throw new InvalidOperationException($"Import reported success without creating {workspace}.");
        if (rejected > 0 || tools.Verbose)
            tools.Info($"  {accepted.Count} imported, {rejected} failed.");
        return rejected;
    }

    internal sealed record ReportRow(Input File, bool Success, string FailureKind, string Error, string Line, string Column);

    internal static IEnumerable<ReportRow> ReadReport(string path, IReadOnlyList<Input> inputs)
    {
        var pending = inputs.ToDictionary(i => i.Module.FilePath, StringComparer.OrdinalIgnoreCase);
        using var reader = File.OpenText(path);
        var headers = reader.ReadLine()?.Split('\t') ?? [];
        int Column(string name)
        {
            var index = Array.IndexOf(headers, name);
            return index >= 0 ? index : throw new InvalidOperationException($"Missing column '{name}' in {path}.");
        }
        var status = Column("Status");
        var source = Column("Path");
        var kind = Column("FailureKind");
        var error = Column("ErrorSummary");
        var line = Column("Line");
        var column = Column("Column");
        while (reader.ReadLine() is { } text)
        {
            var cells = text.Split('\t');
            if (cells.Length != headers.Length || cells[status] is not ("Success" or "Failure") ||
                !pending.Remove(cells[source], out var file))
                throw new InvalidOperationException($"Invalid or unexpected import result in {path}.");
            yield return new ReportRow(file, cells[status] == "Success", cells[kind], cells[error], cells[line], cells[column]);
        }
        if (pending.Count != 0)
            throw new InvalidOperationException($"The import report {path} is missing {pending.Count} results.");
    }
}
