using MetaTransformScript;
using MetaTransformScript.Sql.Parsing;

namespace MetaDataQuality.Core.Rules;

public sealed record ViolationQuery(string Id, string Name, string RelativePath,
    Threshold? Warning = null, Threshold? Critical = null) : BusinessRule(Id, Name, Warning, Critical)
{
    internal void Validate()
    {
        if (Warning is Percentage || Critical is Percentage)
            throw new InvalidOperationException("A violation query returns only exceptions. Use a row count for its alarm.");
        if (!RelativePath.EndsWith(".sql", StringComparison.OrdinalIgnoreCase) || RelativePath.Length > 500 ||
            RelativePath.Any(char.IsControl) || RelativePath.Contains(':') || RelativePath.Contains('\\') ||
            RelativePath.Split('/').Any(part => part is "." or ".." || string.IsNullOrWhiteSpace(part) || part != part.Trim()))
            throw new InvalidOperationException("Choose a .sql file under the application's Rules folder.");
    }

    // Each database workspace and its authored SQL files share the application's Rules directory.
    public MetaTransformScriptModel ReadSelect(string workspacePath)
    {
        Validate();
        var root = new DirectoryInfo(workspacePath).Parent?.FullName
            ?? throw new InvalidOperationException("The database workspace must be inside the Rules folder.");
        var path = Path.Combine(root, RelativePath);
        try
        {
            return new MetaTransformScriptSqlParser().ParseSelect(File.ReadAllText(path), Name);
        }
        catch (Exception ex) when (ex is MetaTransformScriptSqlParserException or IOException or UnauthorizedAccessException
                                   or InvalidOperationException or ArgumentException)
        {
            throw new InvalidOperationException($"Cannot load rule '{Name}' from {path}. {ex.Message}", ex);
        }
    }
}
