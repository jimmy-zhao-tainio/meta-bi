using Meta.Integration;
using Meta.Operations.Domain;
using MetaAnalytics;
using MetaAnalytics.Core;
using MetaTabular;
using MetaTabular.Core;
using MetaWeave.Core;
using MetaWeaveScript.Execution;

namespace MetaConvert.AnalyticsToTabular;

public static class AnalyticsToTabularConverter
{
    private static readonly Lazy<MetaWeaveScriptDirection> BindingDirection = new(
        static () => new MetaWeaveScriptDirectionLoader().Load(
            ResolveWeaveWorkspacePath(),
            "bind"));

    public static MetaTabularModel Convert(MetaAnalyticsModel source)
        => Convert(source, progress: null);

    public static MetaTabularModel Convert(
        MetaAnalyticsModel source,
        Action<MetaWeaveScriptExecutionProgress>? progress)
        => new MetaTabularWorkspaceBinding().Read(Convert(
            new MetaAnalyticsWorkspaceBinding().Write(source, AnalyticsModels.LoadContract()), progress));

    public static InMemoryWorkspace Convert(
        InMemoryWorkspace source,
        Action<MetaWeaveScriptExecutionProgress>? progress = null)
    {
        var result = ConvertWithDiagnostics(source, progress);

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(
                "The sanctioned Analytics-to-Tabular weave rejected the source workspace:" +
                Environment.NewLine +
                string.Join(
                    Environment.NewLine,
                    result.Issues.Select(static issue =>
                        $"{issue.Code}: {issue.Message}")));
        }

        return result.OutputWorkspace!;
    }

    public static MetaWeaveScriptApplicationResult ConvertWithDiagnostics(
        InMemoryWorkspace source,
        Action<MetaWeaveScriptExecutionProgress>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        var measures = MetaAnalytics.Script.AnalysisConversion.ForConversion(source);
        var result = new MetaWeaveScriptExecutionService().ExecuteDirection(
            BindingDirection.Value,
            measures,
            new InMemoryWorkspace(TabularModels.LoadContract(), new GenericInstance { ModelName = "MetaTabular" }),
            progress);
        if (!result.IsSuccess) return result;

        var input = new MetaAnalyticsWorkspaceBinding().Read(measures);
        var definitions = input.MeasureList.ToDictionary(m => m.Id, StringComparer.Ordinal);
        var dax = new MeasureDax(input);
        var binding = new MetaTabularWorkspaceBinding();
        var target = binding.Read(result.OutputWorkspace!);
        foreach (var measure in target.TabularMeasureList)
        {
            if (!definitions.Remove(measure.Id, out var definition))
                throw new InvalidOperationException($"Unexpected Tabular measure binding '{measure.Id}'.");
            measure.Expression = dax.Write(definition);
        }
        if (definitions.Count != 0)
            throw new InvalidOperationException($"Missing Tabular measure binding '{definitions.Keys.First()}'.");
        return result with { OutputWorkspace = binding.Write(target, result.OutputWorkspace!.Model) };
    }

    private static string ResolveWeaveWorkspacePath()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Weaves",
            "AnalyticsToTabular");
        if (!File.Exists(Path.Combine(path, "workspace.meta")))
        {
            throw new InvalidOperationException(
                $"The sanctioned Analytics-to-Tabular weave was not found at '{path}'.");
        }

        return path;
    }
}
