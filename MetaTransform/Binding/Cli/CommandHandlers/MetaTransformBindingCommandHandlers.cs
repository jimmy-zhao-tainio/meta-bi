using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using MetaCli.Core;
using MetaTransform.Binding;
using MetaTransformBinding;

internal sealed class MetaTransformBindingCommandHandlers
{
    private readonly ConsolePresenter presenter;
    private readonly TransformBindingWorkspaceService service;
    private readonly TransformBindingPartialReportService partialReportService;
    private readonly string appName;

    public MetaTransformBindingCommandHandlers(
        ConsolePresenter presenter,
        TransformBindingWorkspaceService service,
        TransformBindingPartialReportService partialReportService,
        string appName)
    {
        this.presenter = presenter;
        this.service = service;
        this.partialReportService = partialReportService;
        this.appName = appName;
    }

    public async Task RunBindAsync(
        MetaCliInvocation invocation,
        MetaCliWorkspaces workspaces)
    {
        var parse = ReadBindArgs(invocation);
        var dataTypeWorkspacePath = invocation.Optional("data-type-workspace");
        if (!parse.Ok)
        {
            Fail(parse.ErrorMessage, HelpCommand("bind"));
        }

        try
        {
            var options = TransformBindingValidationOptions.Create(
                parse.IgnoredTargetColumns,
                parse.IgnoredTargetColumnsIfPresent,
                parse.ExecuteSystemName,
                parse.ExecuteSystemDefaultSchemaName);

            var forwardProgress = CliProgress.IsForwarded;
            using var activity = forwardProgress ? null : CliActivityLine.Start("Binding");
            var result = service.BindValidated(
                parse.TransformWorkspacePath,
                parse.SourceSchemaWorkspacePaths,
                parse.TargetSchemaWorkspacePath,
                parse.ExecuteSystemName,
                parse.ExecuteSystemDefaultSchemaName,
                validationOptions: options,
                allowPartial: parse.AllowPartial,
                dataTypeWorkspacePath: dataTypeWorkspacePath,
                progress: forwardProgress ? ReportProgress : null);
            CliProgress.Report("Saving bindings", 0, 0);
            if ((invocation.Optional("output-xml") ?? invocation.Optional("output-csharp")) is { } output)
                TransformBindingModels.MakeInputPathsRelative(result.Model, output);
            await workspaces.CreateAsync("output", result.Model, TransformBindingModels.LoadContract(), new MetaTransformBindingWorkspaceBinding()).ConfigureAwait(false);

            var partialReportFullPath = partialReportService.Write(parse.PartialReportPath, result);

            activity?.Succeed(result.SkippedTransformScriptCount == 0 ? "Ok" : "Partial");

            if (parse.AllowPartial)
            {
                WriteCoverage(result.Summary);
                if (result.SkippedTransformScriptCount == 0)
                    return;
                WritePartialBindingSummary(result);
                if (!string.IsNullOrWhiteSpace(partialReportFullPath))
                {
                    presenter.WriteInfo($"Partial report: {partialReportFullPath}");
                }
            }
        }
        catch (TransformBindingValidationException ex)
        {
            Fail(
                "Cannot validate binding.",
                "fix the schema or transform contract mismatch and retry.",
                5,
                new[]
                {
                    $"  TransformWorkspace: {Path.GetFullPath(parse.TransformWorkspacePath)}",
                    $"  SourceSchemas: {string.Join(", ", parse.SourceSchemaWorkspacePaths.Select(Path.GetFullPath))}",
                    $"  TargetSchema: {Path.GetFullPath(parse.TargetSchemaWorkspacePath)}",
                    $"  DataTypeWorkspace: {(string.IsNullOrWhiteSpace(dataTypeWorkspacePath) ? "<packaged workspace>" : Path.GetFullPath(dataTypeWorkspacePath))}",
                    $"  ExecuteSystem: {parse.ExecuteSystemName}",
                    $"  ExecuteSystemDefaultSchemaName: {(string.IsNullOrWhiteSpace(parse.ExecuteSystemDefaultSchemaName) ? "<none>" : parse.ExecuteSystemDefaultSchemaName)}",
                    $"  Code: {ex.Code}",
                    $"  {ex.Message}",
                });
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(
                "Cannot create binding workspace.",
                "check transform/source-schema/target-schema inputs and retry.",
                4,
                new[]
                {
                    $"  TransformWorkspace: {Path.GetFullPath(parse.TransformWorkspacePath)}",
                    $"  SourceSchemas: {string.Join(", ", parse.SourceSchemaWorkspacePaths.Select(Path.GetFullPath))}",
                    $"  TargetSchema: {Path.GetFullPath(parse.TargetSchemaWorkspacePath)}",
                    $"  DataTypeWorkspace: {(string.IsNullOrWhiteSpace(dataTypeWorkspacePath) ? "<packaged workspace>" : Path.GetFullPath(dataTypeWorkspacePath))}",
                    $"  ExecuteSystem: {parse.ExecuteSystemName}",
                    $"  ExecuteSystemDefaultSchemaName: {(string.IsNullOrWhiteSpace(parse.ExecuteSystemDefaultSchemaName) ? "<none>" : parse.ExecuteSystemDefaultSchemaName)}",
                    $"  {ex.Message}",
                });
        }
    }

    private static void ReportProgress(TransformBindingProgress item)
    {
        var label = item.Stage switch
        {
            TransformBindingStage.ReadingSources => "Reading sources",
            TransformBindingStage.Binding => "Binding transforms",
            TransformBindingStage.Validation => "Validating transforms",
            _ => throw new ArgumentOutOfRangeException(nameof(item))
        };
        CliProgress.Report(label, item.Completed, item.Total, item.Skipped > 0 ? $"{item.Skipped} skipped" : null);
    }

    private static BindArgs ReadBindArgs(MetaCliInvocation invocation)
    {
        var allowPartial = invocation.Flag("allow-partial");
        var partialReportPath = invocation.Optional("partial-report") ?? string.Empty;
        if (!allowPartial && !string.IsNullOrWhiteSpace(partialReportPath))
        {
            return BindArgs.Fail("--partial-report requires --allow-partial.");
        }

        var ignoredTargetColumns = ReadColumnList(
            invocation.Values("ignore-target-columns"),
            "--ignore-target-columns",
            out var ignoredTargetColumnsError);
        if (!string.IsNullOrWhiteSpace(ignoredTargetColumnsError))
        {
            return BindArgs.Fail(ignoredTargetColumnsError);
        }

        var ignoredTargetColumnsIfPresent = ReadColumnList(
            invocation.Values("ignore-target-columns-if-present"),
            "--ignore-target-columns-if-present",
            out var ignoredTargetColumnsIfPresentError);
        if (!string.IsNullOrWhiteSpace(ignoredTargetColumnsIfPresentError))
        {
            return BindArgs.Fail(ignoredTargetColumnsIfPresentError);
        }

        return new BindArgs(
            true,
            invocation.Required("transform-workspace"),
            invocation.Values("source-schema").ToArray(),
            invocation.Required("target-schema"),
            invocation.Required("execute-system"),
            invocation.Optional("execute-system-default-schema-name") ?? string.Empty,
            ignoredTargetColumns,
            ignoredTargetColumnsIfPresent,
            allowPartial,
            partialReportPath,
            string.Empty);
    }

    private static string[] ReadColumnList(
        IReadOnlyList<string> rawValues,
        string optionName,
        out string errorMessage)
    {
        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rawValue in rawValues)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                errorMessage = $"value for {optionName} cannot be blank.";
                return [];
            }

            foreach (var column in rawValue.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                columns.Add(column);
            }

            if (columns.Count == 0)
            {
                errorMessage = $"value for {optionName} must include at least one column name.";
                return [];
            }
        }

        errorMessage = string.Empty;
        return columns.ToArray();
    }

    private void WriteCoverage(TransformBindingSummary summary)
    {
        presenter.WriteInfo($"Source binding: {summary.SourceBound} of {Count(summary.Transforms, "transform")} bound");
        presenter.WriteInfo(summary.Views == 0
            ? "Destination mapping: no views"
            : $"Destination mapping: {summary.MappedViews} of {Count(summary.Views, "view")} mapped");
        presenter.WriteInfo(summary.MappedViews == 0
            ? "Destination validation: inactive (no mapped views)"
            : $"Destination validation: {summary.ValidatedViews} of {Count(summary.MappedViews, "mapped view")} passed");
    }

    private static string Count(int count, string noun) => $"{count} {noun}{(count == 1 ? "" : "s")}";

    private void WritePartialBindingSummary(BindToWorkspaceResult result)
    {
        var issues = result.ObjectIssues ?? [];
        presenter.WriteInfo($"Accepted: {result.TransformBindingCount} of {Count(result.TransformScriptCount, "transform")}");
        foreach (var group in issues
                     .GroupBy(static issue => issue.Stage, StringComparer.OrdinalIgnoreCase)
                     .OrderBy(static group => GetStageOrder(group.Key))
                     .ThenBy(static group => group.Key, StringComparer.OrdinalIgnoreCase))
        {
            var scripts = group.Select(issue => issue.TransformScriptId).Distinct(StringComparer.Ordinal).Count();
            presenter.WriteInfo($"  {FormatStageFailureLabel(group.Key)}: {Count(scripts, "transform")}, {Count(group.Count(), "diagnostic")}");
        }
    }

    private static int GetStageOrder(string stage) =>
        string.Equals(stage, "Binding", StringComparison.OrdinalIgnoreCase) ? 0 :
        string.Equals(stage, "Validation", StringComparison.OrdinalIgnoreCase) ? 1 :
        2;

    private static string FormatStageFailureLabel(string stage) =>
        string.Equals(stage, "Binding", StringComparison.OrdinalIgnoreCase) ? "Binding failures" :
        string.Equals(stage, "Validation", StringComparison.OrdinalIgnoreCase) ? "Validation failures" :
        $"{stage} failures";

    private string HelpCommand(string commandName) => $"{appName} help {commandName}";

    private void Fail(string message, string next, int exitCode = 1, IEnumerable<string>? details = null)
    {
        var renderedDetails = new List<string>();
        if (details != null)
        {
            renderedDetails.AddRange(details.Where(static detail => !string.IsNullOrWhiteSpace(detail)));
        }

        renderedDetails.Add($"Next: {next}");
        presenter.WriteFailure(message, renderedDetails);
        throw new MetaCliExitException(exitCode);
    }

    private sealed record BindArgs(
        bool Ok,
        string TransformWorkspacePath,
        string[] SourceSchemaWorkspacePaths,
        string TargetSchemaWorkspacePath,
        string ExecuteSystemName,
        string ExecuteSystemDefaultSchemaName,
        string[] IgnoredTargetColumns,
        string[] IgnoredTargetColumnsIfPresent,
        bool AllowPartial,
        string PartialReportPath,
        string ErrorMessage)
    {
        public static BindArgs Fail(string message) =>
            new(
                false,
                string.Empty,
                [],
                string.Empty,
                string.Empty,
                string.Empty,
                [],
                [],
                false,
                string.Empty,
                message);
    }
}
