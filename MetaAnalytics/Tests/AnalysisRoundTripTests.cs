using Meta.Operations.Domain;
using Meta.Surfaces.CSharp;
using Meta.Surfaces.Xml;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisRoundTripTests
{
    private readonly AnalyticsScriptService script = new();
    private readonly MetaAnalyticsWorkspaceBinding binding = new();
    private static readonly string Examples = Path.Combine(AppContext.BaseDirectory, "Examples", "Analysis");

    public static IEnumerable<object[]> Cases() =>
        Directory.GetFiles(Examples, "*.mas").Order().Select(f => new object[] { Path.GetFileName(f) });

    [Theory, MemberData(nameof(Cases))]
    public void ReadWriteThroughBothWorkspaceSurfaces(string file)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportFile(model, Path.Combine(Examples, file));
        var text = script.ExportCode(model);
        var contract = AnalyticsModels.LoadContract();
        var original = binding.Write(model, contract);
        var directory = Path.Combine(Path.GetTempPath(), "analysis-" + Guid.NewGuid().ToString("N"));
        try
        {
            TypedWorkspaceXmlSerializer.Save(model, directory, contract, binding);
            var xml = TypedWorkspaceXmlSerializer.Load<MetaAnalyticsModel>(directory, binding, searchUpward: false);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, binding.Write(xml, contract)));
            Assert.Equal(text, script.ExportCode(xml));
            var cs = MetaCSharpReader.Read(MetaCSharpWriter.Write(original));
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, cs));
            var roundTrip = MetaAnalyticsModel.CreateEmpty();
            script.ImportCode(roundTrip, script.ExportCode(binding.Read(cs)));
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, binding.Write(roundTrip, contract)));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void AnotherAuthorCanExtendAnAnalysisWithoutRenumberingEarlierExpressions()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportFile(model, Path.Combine(Examples, "Change.mas"));
        var old = model.AnalysisReferenceList.Select(r => (r.Id, r.AnalysisSymbol.Id, r.AnalysisExpression.Id)).ToArray();
        script.ImportCode(model, "model Change\ndelta = marginChange - incrementalMargin");
        Assert.Equal(old, model.AnalysisReferenceList.Take(old.Length)
            .Select(r => (r.Id, r.AnalysisSymbol.Id, r.AnalysisExpression.Id)));
        var before = script.ExportCode(model);
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, "model Change\nx = missingName"));
        Assert.Equal(before, script.ExportCode(model));
    }

    [Fact]
    public void StoredSourcesCanSupplyACompleteReport()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            model Trial
            stored {
                source data(key k: Int64, v: Decimal)
            }
            sales = sum(data.v)
            """);
        var next = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(next, script.ExportCode(model));
        var original = binding.Write(model, AnalyticsModels.LoadContract());
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, binding.Write(next, original.Model)));
        var measures = binding.Read(AnalysisConversion.ForConversion(original));
        Assert.Equal("v", Assert.Single(measures.MeasureList).SourceAttribute!.Name);
        Assert.Empty(measures.AnalysisProgramList);
    }

    [Fact]
    public void ReassigningAPositionalParameterCannotSurviveExport()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            model Trial
            diff(measure x, measure y) = x - y
            result = diff(10, 4)
            """);
        model.AnalysisParameterBindingList[0].AnalysisParameter = model.AnalysisParameterBindingList[1].AnalysisParameter;
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
    }

    [Fact]
    public void AnUnboundReportOrPublicationCannotSilentlyDisappearIntoAMeasureTarget()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportFile(model, Path.Combine(Examples, "Expansion.mas"));
        Assert.Same(Assert.Single(model.AnalysisScenarioList).AnalysisSymbol,
            Assert.Single(model.AnalysisPublicationList).Scenario);
        Assert.Single(model.AnalysisReportList);
        Assert.Equal(2, model.AnalysisAssignmentList.Count);
        var input = binding.Write(model, AnalyticsModels.LoadContract());
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisConversion.ForConversion(input));
        Assert.Contains("Publication", error.Message);
        Assert.Contains("Report", error.Message);
    }

    [Fact]
    public void SolutionColumnSurvivesItsDefinitionAndShadowsAnOuterRateOnlyInTheFilter()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            model Rates
            input rate: Number
            positive = one(roots where rate > 0)
            roots = solve rate where rate * rate = 4
            delta = positive - rate
            """);
        var variable = Assert.Single(model.AnalysisVariableList).AnalysisSymbol;
        var external = Assert.Single(model.AnalysisInputList).AnalysisSymbol;
        Assert.Equal(4, model.AnalysisReferenceList.Count(r => r.AnalysisSymbol == variable));
        Assert.Single(model.AnalysisReferenceList, r => r.AnalysisSymbol == external);
        Assert.Contains("roots where rate > 0", script.ExportCode(model));
    }

    [Fact]
    public void RolesShareDomainButKeepSeparateIdentities()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportFile(model, Path.Combine(Examples, "Airports.mas"));
        var roles = model.AnalysisRoleList;
        Assert.Equal(2, roles.Count);
        Assert.Same(roles[0].Domain, roles[1].Domain);
        Assert.NotSame(roles[0].AnalysisSymbol, roles[1].AnalysisSymbol);
        foreach (var role in roles)
            Assert.Contains(model.AnalysisReferenceList, r => r.AnalysisSymbol == role.AnalysisSymbol);
        model.AnalysisStatementList[1].PreviousStatement = null;
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
    }

    [Theory]
    [InlineData("bad = noSuchName")]
    [InlineData("input year: Period\nnext = sales[year: previous(year)]")]
    [InlineData("q = percentile(sales, 105%)")]
    [InlineData("q = confidence(sales, -1%)")]
    [InlineData("p = sample 2.5 sales")]
    [InlineData("q = round(sales, typo: 3)")]
    [InlineData("role a: A\nrole b: B\nq = sales[a: b]")]
    [InlineData("f(measure x) = { value: x }\nq = f(sales).other")]
    [InlineData("f(measure x) = x\nq = f")]
    [InlineData("a = b\nb = a")]
    [InlineData("sum(measure x) = x")]
    [InlineData("f(measure x) = x\na = f(y: 1)")]
    [InlineData("a = { b: 1, b: 2 }")]
    [InlineData("a = { b: 1 }\nc = a.d")]
    [InlineData("publish sales as sales")]
    public void FailureLeavesNoPartialModel(string body)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var before = binding.Write(model, AnalyticsModels.LoadContract());
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model,
            $$"""
            model Trial
            stored {
                source data(key k: Int64, v: Decimal)
                sales = sum(data.v)
            }
            {{body}}
            """));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, binding.Write(model, before.Model)));
    }
}
