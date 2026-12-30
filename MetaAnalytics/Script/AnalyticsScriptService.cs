using System.Text;
using System.Text.RegularExpressions;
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
        // A module may supply the model and an analysis in one file. Preserve
        // the original module grammar, including a measure called "analysis".
        var header = Regex.Match(code, @"(?m)^[ \t]*analysis[ \t]+(?:[\p{L}_][\p{L}\p{Nd}_]*|`(?:[^`\r\n]|``)+`)[ \t]*(?:--[^\r\n]*)?\r?$");
        if (!header.Success)
        {
            var module = new ScriptParser(code).Parse();
            var existing = model.AnalysisProgramList.Count == 0 ? null : AnalysisReader.Read(model);
            new ScriptModelBuilder(model, module).Apply(existing == null ? null :
                () => AnalysisBinder.Attach(model, existing, replace: true));
            return;
        }
        var analysis = PlanParser.Parse(code[header.Index..]);
        var prefix = code[..header.Index];
        if (prefix.ReplaceLineEndings("\n").Split('\n').All(s =>
                string.IsNullOrWhiteSpace(s) || s.TrimStart().StartsWith("--", StringComparison.Ordinal)))
            AnalysisBinder.Attach(model, analysis);
        else
        {
            if (model.AnalysisProgramList.Count != 0)
                throw new InvalidOperationException("Amend the existing module and analysis separately.");
            new ScriptModelBuilder(model, new ScriptParser(prefix).Parse(suppliesAnalysis: true))
                .Apply(() => AnalysisBinder.Attach(model, analysis));
        }
    }

    public string ExportCode(MetaAnalyticsModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.AnalysisProgramList.Count == 0) return new ScriptEmitter(model).Emit();
        var plan = PlanWriter.Write(AnalysisReader.Read(model));
        if (model.TableList.Count == 0 && model.MeasureList.Count == 0) return plan;
        return new ScriptEmitter(model).Emit() + Environment.NewLine + plan;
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
