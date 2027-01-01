using System.Text;
using MetaAnalytics.Script.Analysis;

namespace MetaAnalytics.Script;

public sealed class AnalyticsScriptService
{
    private static readonly UTF8Encoding Utf8 = new(false, true);

    public void ImportFile(MetaAnalyticsModel model, string path) =>
        ImportCode(model, File.ReadAllText(ScriptPath(path), Utf8));

    public void ImportCode(MetaAnalyticsModel model, string code)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Import(model, PlanParser.ParseDocument(code));
    }

    // Bind two independently authored files atomically, before publishing any rows.
    public void ImportApplication(MetaAnalyticsModel model, string storedCode, string reportCode)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentException.ThrowIfNullOrWhiteSpace(storedCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(reportCode);
        var data = PlanParser.ParseDocument(storedCode);
        var report = PlanParser.ParseDocument(reportCode);
        if (data.Stored == null || data.HasBody || report.Stored != null || report.Tables != null)
            throw new InvalidOperationException("Expected stored declarations in the first file and report declarations in the second.");
        if (data.Body.Name != report.Body.Name)
            throw new InvalidOperationException($"Model '{report.Body.Name}' does not match '{data.Body.Name}'.");
        Import(model, report with { Stored = data.Stored });
    }

    private static void Import(MetaAnalyticsModel model, PlanParser.Document document)
    {
        var analysis = document.Body;
        if (document.Tables is { } tables)
        {
            new ScriptModelBuilder(model, tables).ApplyTables(analysis);
            return;
        }
        if (document.Stored is not { } definition)
        {
            AnalysisBinder.Attach(model, analysis);
            return;
        }
        var builder = new ScriptModelBuilder(model, definition);
        if (model.InputTableList.Count > 0)
            throw new InvalidOperationException("Stored declarations cannot amend a table model.");
        if (definition.Definitions.Count == 0 && definition.Populations.Count == 0 && definition.Orders.Count == 0 &&
            !(document.HasBody && definition.Sources.Count > 0))
            throw definition.Name.Error("Expected at least one measure definition.");
        if (!document.HasBody)
        {
            var existing = model.AnalysisProgramList.Count == 0 ? null : AnalysisReader.Read(model);
            builder.Apply(existing == null ? null :
                () => AnalysisBinder.Attach(model, existing, replace: true));
            return;
        }
        if (model.AnalysisProgramList.Count != 0)
            throw new InvalidOperationException("Amend the existing model and analysis separately.");
        var domains = analysis.Declarations.Where(d => d.Kind == Kind.Role && analysis.Choices.Any(c => c.Role == d.Name))
            .Select(d => ((Symbol)d.Body).Name).ToHashSet(StringComparer.Ordinal);
        builder.Apply(() => AnalysisBinder.Attach(model, analysis), domains);
    }

    public string ExportCode(MetaAnalyticsModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.InputTableList.Count > 0) return TableModel.Export(model);
        if (model.AnalysisProgramList.Count == 0)
        {
            RoleApplications.Read(model);
            return new ScriptEmitter(model).Emit();
        }
        var plan = AnalysisReader.Read(model);
        if (model.TableList.Count == 0 && model.MeasureList.Count == 0) return PlanWriter.Write(plan);
        return new ScriptEmitter(model).Emit() + Environment.NewLine + PlanWriter.Body(plan);
    }

    public void ExportFile(MetaAnalyticsModel model, string path)
    {
        var fullPath = ScriptPath(path);
        var bytes = Utf8.GetBytes(ExportCode(model));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        using var file = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        file.Write(bytes);
    }

    private static string ScriptPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (!string.Equals(Path.GetExtension(path), ".mas", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Expected a .mas file, received '{path}'.");
        return Path.GetFullPath(path);
    }
}
