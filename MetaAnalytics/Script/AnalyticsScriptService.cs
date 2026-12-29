using System.Text;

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
        var module = new ScriptParser(code).Parse();
        new ScriptModelBuilder(model, module).Apply();
    }

    public string ExportCode(MetaAnalyticsModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        return new ScriptEmitter(model).Emit();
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
