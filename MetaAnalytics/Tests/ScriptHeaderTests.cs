using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class ScriptHeaderTests
{
    private readonly AnalyticsScriptService scripts = new();

    [Theory]
    [InlineData("module Sales\nsource Lines(n: Int64)\ntotal = sum(Lines.n)")]
    [InlineData("module Sales\nsource Lines(n: Int64)\nanalysis Sales\nshow sum(Lines.n)")]
    [InlineData("analysis Sales\ninput total: Number\nshow total")]
    [InlineData("model Sales\ntable Lines(n: Int64)\nanalysis Sales\nshow sum(Lines.n)")]
    [InlineData("model Sales\nstored {\nsource Lines(n: Int64)\n}\nanalysis Sales\nshow sum(Lines.n)")]
    [InlineData("model \"Sales\"\ntable Lines(n: Int64)\ntotal = sum(Lines.n)")]
    [InlineData("model\nSales\ntable Lines(n: Int64)")]
    [InlineData("model Sales\nstored {\nsource \"Lines\"(n: Int64)\ntotal = sum(Lines.n)\n}")]
    [InlineData("model Sales\nstored {\nsource Lines(n: Int64)\n\"total\" = sum(Lines.n)\n}")]
    [InlineData("model Sales\nstored {\ntotal = sum(Lines.n)\n}")]
    [InlineData("model Sales\nstored {\nsource Lines(n: Int64)\ntotal = sum(Lines.n)")]
    [InlineData("model Sales\nsource Lines(n: Int64)\ntotal = sum(Lines.n)")]
    public void InvalidModelSyntaxDoesNotCreateAWorkspace(string text)
    {
        var workspace = MetaAnalyticsModel.CreateEmpty();
        Assert.Throws<InvalidOperationException>(() => scripts.ImportCode(workspace, text));
        Assert.Empty(workspace.AnalyticsModelList);
        Assert.Empty(workspace.TableList);
        Assert.Empty(workspace.MeasureList);
    }

    [Theory]
    [InlineData("table `Line items`(`paid``seats`: Int64)\nanalysis = sum(`Line items`.`paid``seats`)")]
    [InlineData("stored {\nsource `Line items`(`paid``seats`: Int64)\nanalysis = sum(`Line items`.`paid``seats`)\n}")]
    public void OneHeaderAndOneQuotingRuleAcrossDeclarations(string declarations)
    {
        var workspace = MetaAnalyticsModel.CreateEmpty();
        scripts.ImportCode(workspace, $"-- analysis Ignored\nmodel `Ticket sales`\n{declarations}\nshow analysis");
        var text = scripts.ExportCode(workspace);
        Assert.StartsWith("model `Ticket sales`", text);
        Assert.Contains("`paid``seats`", text);
        var copy = MetaAnalyticsModel.CreateEmpty();
        scripts.ImportCode(copy, text);
        Assert.Equal(text, scripts.ExportCode(copy));
        Assert.Single(copy.AnalysisProgramList);
    }

    [Fact]
    public void SeparatelySuppliedDeclarationsProduceOneSelfContainedModel()
    {
        const string data = "model Sales\nstored {\nsource Lines(n: Int64)\nunits = sum(Lines.n)\n}";
        const string report = "model Sales\ninput units: Number\nshow units";
        var target = MetaAnalyticsModel.CreateEmpty();
        Assert.Throws<InvalidOperationException>(() =>
            scripts.ImportApplication(target, data, report.Replace("Sales", "Other")));
        Assert.Empty(target.AnalyticsModelList);
        Assert.Empty(target.MeasureList);
        scripts.ImportApplication(target, data, report);
        var text = scripts.ExportCode(target);
        Assert.Equal(1, text.Split("model Sales").Length - 1);
        Assert.Contains("stored {", text);
        Assert.Contains("show units", text);
        var copy = MetaAnalyticsModel.CreateEmpty();
        scripts.ImportCode(copy, text);
        Assert.Equal(text, scripts.ExportCode(copy));
        Assert.Single(copy.AnalysisProgramList);
        Assert.Single(copy.MeasureList);
    }
}
