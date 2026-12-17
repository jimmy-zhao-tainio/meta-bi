using MetaTransform.Binding;

namespace MetaDataQuality.Core.Application;

public enum OperationOutcome { Incomplete, Passed, Failed }

public sealed class ApplicationReport
{
    public string Operation { get; }
    public string DirectoryPath { get; }
    public OperationOutcome Outcome { get; private set; }

    private ApplicationReport(string operation, string directoryPath, OperationOutcome outcome)
    {
        Operation = operation;
        DirectoryPath = directoryPath;
        Outcome = outcome;
    }

    public static ApplicationReport Start(string root, string operation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operation);
        if (operation.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Expected a single operation name.", nameof(operation));
        var directory = Directory.CreateDirectory(Path.Combine(root, "TestRuns", $"{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}_{operation}"));
        return new(operation, directory.FullName, OperationOutcome.Incomplete);
    }

    internal static ApplicationReport Read(string path)
    {
        var operation = Path.GetFileName(path).Split('_', 2)[1];
        var summary = Path.Combine(path, "import-summary.txt");
        var text = File.Exists(summary) ? File.ReadAllText(summary).TrimEnd() : null;
        var outcome = text == $"Final status: {operation} PASSED" ? OperationOutcome.Passed
            : text == $"Final status: {operation} FAILED" ? OperationOutcome.Failed
            : OperationOutcome.Incomplete;
        return new(operation, path, outcome);
    }

    public void Finish(bool passed)
    {
        File.WriteAllText(Path.Combine(DirectoryPath, "import-summary.txt"),
            $"Final status: {Operation} {(passed ? "PASSED" : "FAILED")}{Environment.NewLine}");
        Outcome = passed ? OperationOutcome.Passed : OperationOutcome.Failed;
    }

    public static ApplicationReport? LatestTransformImport(string root)
    {
        var reports = Path.Combine(root, "TestRuns");
        return Directory.Exists(reports) && Directory.EnumerateDirectories(reports, "*_import-transforms")
            .Max(StringComparer.Ordinal) is { } path ? Read(path) : null;
    }

    public bool IsCleanTransformImport()
    {
        var failures = Path.Combine(DirectoryPath, "import-failures.tsv");
        return Operation == "import-transforms" && Outcome == OperationOutcome.Passed &&
            File.Exists(failures) && File.ReadLines(failures).Take(2).Count() == 1;
    }
}

public enum BindingReportState { NotRun, ReimportRequired, Unavailable, Available }

public sealed record ApplicationStatus(
    ApplicationSettings Settings,
    ApplicationReport? LatestOperation,
    IReadOnlySet<string> MissingCheckFiles,
    BindingReportState BindingState,
    IReadOnlyDictionary<string, TransformBindingSummary> BindingBySystem)
{
    public static ApplicationStatus Read(string root, ApplicationSettings? settings = null)
    {
        settings ??= DataQualityApplication.LoadSettings(root);
        var directory = Path.Combine(root, "TestRuns");
        var reports = Directory.Exists(directory)
            ? Directory.EnumerateDirectories(directory, "*_*").OrderDescending(StringComparer.Ordinal).ToArray()
            : [];
        string? Latest(string operation) => reports.FirstOrDefault(p => p.EndsWith("_" + operation, StringComparison.Ordinal));

        var missing = settings.Systems.Where(s => s.GenerateDataQuality &&
            !File.Exists(ApplicationWorkspaces.DeploymentPath(root, s.Key))).Select(s => s.Key).ToHashSet(StringComparer.Ordinal);
        var latest = reports.Length == 0 ? null : ApplicationReport.Read(reports[0]);
        var imported = Latest("import-transforms");
        var binding = Latest("bind");
        ApplicationStatus Status(BindingReportState state) => new(settings, latest, missing, state,
            new Dictionary<string, TransformBindingSummary>());

        if (string.CompareOrdinal(Latest("mapping"), imported) > 0 ||
            (imported != null && ApplicationReport.Read(imported).Outcome != OperationOutcome.Passed))
            return Status(BindingReportState.ReimportRequired);
        if (binding is null || string.CompareOrdinal(binding, imported) <= 0)
            return Status(BindingReportState.NotRun);
        if (ApplicationReport.Read(binding).Outcome != OperationOutcome.Passed)
            return Status(BindingReportState.Unavailable);

        var summaries = new Dictionary<string, TransformBindingSummary>(StringComparer.Ordinal);
        foreach (var system in settings.Systems.Where(s => s.ImportTransforms))
        {
            var report = Path.Combine(binding, $"binding-{system.Key}-partial.tsv");
            if (TransformBindingPartialReportService.ReadSummary(report) is { } counts)
                summaries.Add(system.Key, counts);
            else if (File.Exists(report) || Directory.Exists(new ApplicationWorkspaces(root, system).Transforms) ||
                     !SqlModules.IsSchemaOnly(root, system))
                return Status(BindingReportState.Unavailable);
        }
        return new(settings, latest, missing, BindingReportState.Available, summaries);
    }
}
