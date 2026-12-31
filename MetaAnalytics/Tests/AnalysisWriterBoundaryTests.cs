using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisWriterBoundaryTests
{
    private static MetaAnalyticsModel RoundTrip(string source)
    {
        var service = new AnalyticsScriptService();
        var binding = new MetaAnalyticsWorkspaceBinding();
        var model = MetaAnalyticsModel.CreateEmpty();
        service.ImportCode(model, source);
        var original = binding.Write(model, AnalyticsModels.LoadContract());
        var text = service.ExportCode(binding.Read(original));
        var copy = MetaAnalyticsModel.CreateEmpty();
        service.ImportCode(copy, text);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, binding.Write(copy, original.Model)));
        Assert.Equal(text, service.ExportCode(copy));
        return copy;
    }

    [Theory]
    [InlineData("solve")]
    [InlineData("hierarchy")]
    public void QuotedReferencesCannotConsumeTheFollowingDeclaration(string name)
    {
        var model = RoundTrip($"""
            analysis Trial
            input {name}: Number
            x = `{name}`
            y = 1
            """);
        var input = Assert.Single(model.AnalysisInputList);
        Assert.Equal(2, model.AnalysisDefinitionList.Count);
        Assert.Same(input.AnalysisSymbol, Assert.Single(model.AnalysisReferenceList).AnalysisSymbol);
    }

    [Theory]
    [InlineData("show (SHIFT), x by day", "values")]
    [InlineData("show x by (SHIFT), day", "tuple")]
    [InlineData("show choosePeriod((SHIFT), x) by day", "choosePeriod")]
    [InlineData("show choosePeriod((if x > 0 then elapsed else (SHIFT)), x) by day", "choosePeriod")]
    public void MatchingPropertiesCannotConsumeTheNextListItem(string report, string container)
    {
        const string shift = "elapsed shifted -1 fiscal.Year matching week, weekday";
        var model = RoundTrip($"""
            analysis Trial
            input elapsed: Periods
            input fiscal: Calendar
            input week: Week
            input weekday: Weekday
            input x: Number
            role day: Day
            choosePeriod(set period, value amount) = amount
            {report.Replace("SHIFT", shift)}
            """);
        int Arguments(string name)
        {
            var application = Assert.Single(model.AnalysisApplicationList, a => a.Function.Name == name);
            return model.AnalysisArgumentList.Count(a => a.AnalysisApplication == application);
        }
        Assert.Equal(5, Arguments("shifted"));
        Assert.Equal(2, Arguments(container));
    }
}
