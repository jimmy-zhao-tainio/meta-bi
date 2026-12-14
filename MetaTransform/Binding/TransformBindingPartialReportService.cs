using System.Globalization;
using System.Text;
using MetaTransformBinding;

namespace MetaTransform.Binding;

public sealed class TransformBindingPartialReportService
{
    private const string SummaryHeader = "Transforms\tSourceBound\tViews\tMappedViews\tValidatedViews\tAccepted";

    public static IReadOnlyList<BindWorkspaceObjectIssue> GetIssues(MetaTransformBindingModel model)
    {
        var bindingLimitations = model.BindingLimitationList.Select(row => row.AssessmentObservation.Id)
            .ToHashSet(StringComparer.Ordinal);
        return model.AssessmentObservationList.OrderBy(row => row.TransformAssessment.Id, StringComparer.Ordinal)
            .ThenBy(row => row.Id, StringComparer.Ordinal)
            .Select(row => new BindWorkspaceObjectIssue(row.TransformAssessment.MetaTransformScriptTransformScriptId,
                row.TransformAssessment.TransformScriptName, bindingLimitations.Contains(row.Id) ? "Binding" : "Validation",
                row.DiagnosticCode, row.Explanation)).ToArray();
    }

    public string? Write(string partialReportPath, BindToWorkspaceResult result)
    {
        if (string.IsNullOrWhiteSpace(partialReportPath))
        {
            return null;
        }

        var reportFullPath = Path.GetFullPath(partialReportPath);
        var directory = Path.GetDirectoryName(reportFullPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        WriteIssues(reportFullPath, result.ObjectIssues ?? []);
        var counts = result.Summary;
        using var summary = new StreamWriter(Path.ChangeExtension(reportFullPath, "summary.tsv"));
        summary.WriteLine(SummaryHeader);
        summary.WriteLine(FormattableString.Invariant(
            $"{counts.Transforms}\t{counts.SourceBound}\t{counts.Views}\t{counts.MappedViews}\t{counts.ValidatedViews}\t{counts.Accepted}"));
        return reportFullPath;
    }

    public static TransformBindingSummary? ReadSummary(string partialReportPath)
    {
        var path = Path.ChangeExtension(partialReportPath, "summary.tsv");
        if (!File.Exists(path))
            return null;

        using var reader = File.OpenText(path);
        if (reader.ReadLine() != SummaryHeader || reader.ReadLine()?.Split('\t') is not { Length: 6 } fields)
            return null;

        Span<int> values = stackalloc int[6];
        for (var i = 0; i < fields.Length; i++)
            if (!int.TryParse(fields[i], NumberStyles.None, CultureInfo.InvariantCulture, out values[i]))
                return null;

        var summary = new TransformBindingSummary(values[0], values[1], values[2], values[3], values[4], values[5]);
        if (summary.Views > summary.Transforms || summary.MappedViews > summary.Views ||
            summary.ValidatedViews > summary.MappedViews || summary.ValidatedViews > summary.Accepted ||
            summary.Accepted > summary.SourceBound || summary.SourceBound > summary.Transforms)
            return null;
        return summary;
    }

    private static void WriteIssues(string reportFullPath, IReadOnlyList<BindWorkspaceObjectIssue> objectIssues)
    {
        using var writer = new StreamWriter(
            reportFullPath,
            append: false,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        writer.WriteLine("TransformScriptId\tTransformScriptName\tStage\tCode\tMessage");
        foreach (var issue in objectIssues)
        {
            writer.Write(Tsv(issue.TransformScriptId));
            writer.Write('\t');
            writer.Write(Tsv(issue.TransformScriptName));
            writer.Write('\t');
            writer.Write(Tsv(issue.Stage));
            writer.Write('\t');
            writer.Write(Tsv(issue.Code));
            writer.Write('\t');
            writer.WriteLine(Tsv(issue.Message));
        }
    }

    private static string Tsv(string value) =>
        (value ?? string.Empty)
            .Replace('\t', ' ')
            .Replace('\r', ' ')
            .Replace('\n', ' ');
}
