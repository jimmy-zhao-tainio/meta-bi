using Meta.Integration;
using MetaBi.Tests.Common;
using MetaAnalyticsDax;
using MetaAnalyticsMdx;

namespace MetaAnalytics.SyntaxTests;

public sealed class SyntaxCliTests : IDisposable
{
    private readonly string directory = Directory.CreateTempSubdirectory("meta syntax ").FullName;

    [Theory]
    [InlineData("mdx", "xml", "script", "CALCULATE; SCOPE([Measures].[Sold]); THIS = THIS * 2; END SCOPE;")]
    [InlineData("mdx", "csharp", "query", "SELECT {[Measures].[Såld]} ON COLUMNS FROM [Film]")]
    [InlineData("dax", "xml", "query", "EVALUATE ROW(\"Å\", 2 * 3, \"Empty\", \"\")")]
    [InlineData("dax", "csharp", "expression", "DIVIDE(SUM('Sales'[Sold]), SUM('Sales'[Seats]))")]
    public async Task FromAndToUseTheSelectedWorkspace(string lang, string surface, string kind, string input)
    {
        var path = Path.Combine(directory, "input." + lang);
        await File.WriteAllTextAsync(path, input);
        var target = Path.Combine(directory, "model");
        var output = Path.Combine(directory, "export." + lang);
        var import = Run(lang, $"from {kind} --path \"{path}\" --{surface} \"{target}\"");
        Assert.True(import.ExitCode == 0, import.Output);
        File.Delete(path);
        var saved = await TypedWorkspaceModelMapper.LoadStateAsync(target);
        string expected = lang == "mdx"
            ? MdxSyntax.Write(new MetaAnalyticsMdxWorkspaceBinding().Read(saved))
            : DaxSyntax.Write(new MetaAnalyticsDaxWorkspaceBinding().Read(saved));
        var export = Run(lang, $"to file --workspace \"{target}\" --out \"{output}\"");
        Assert.True(export.ExitCode == 0, export.Output);
        Assert.Equal(expected, await File.ReadAllTextAsync(output));
        Assert.Contains(kind == "expression" ? "DIVIDE" : kind == "script" ? "SCOPE" :
            lang == "mdx" ? "Såld" : "\"Å\"", expected);
    }

    [Fact]
    public void InvalidScriptsProduceNoWorkspaceAndDoNotExecute()
    {
        var path = Path.Combine(directory, "bad.mdx");
        File.WriteAllText(path, "CALCULATE;\nSCOPE ([x]); THIS = ; END SCOPE;");
        var target = Path.Combine(directory, "model");
        var import = Run("mdx", $"from script --path \"{path}\" --xml \"{target}\"");
        Assert.NotEqual(0, import.ExitCode);
        Assert.Contains("Line 2, column", import.Output);
        Assert.False(File.Exists(Path.Combine(target, "workspace.meta")));
    }

    [Fact]
    public void CodeWritesOnlyTheExpressionAndFileRefusesToOverwrite()
    {
        var path = Path.Combine(directory, "expr.dax");
        File.WriteAllText(path, "[a]+[b]");
        var target = Path.Combine(directory, "target");
        var result = Run("dax", $"from expression --path \"{path}\" --xml \"{target}\"");
        Assert.True(result.ExitCode == 0, result.Output);
        var code = Run("dax", $"to code --workspace \"{target}\"");
        Assert.Equal(0, code.ExitCode);
        Assert.Equal("[a] + [b]", code.Output.TrimEnd('\r', '\n'));
        Assert.NotEqual(0, Run("dax", $"to file --workspace \"{target}\" --out \"{path}\"").ExitCode);
        Assert.Equal("[a]+[b]", File.ReadAllText(path));
    }

    private static (int ExitCode, string Output) Run(string lang, string arguments) =>
        CliTestRunner.RunStandardCli("meta-analytics-" + lang, arguments);

    public void Dispose() => Directory.Delete(directory, recursive: true);
}
