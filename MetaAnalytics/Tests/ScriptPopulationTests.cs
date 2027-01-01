using Meta.Operations.Domain;
using MetaAnalytics.Script;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class ScriptPopulationTests
{
    private readonly AnalyticsScriptService script = new();

    private const string Sources = """
        domain R(key x: Int64)
        domain S(key y: Int64)
        role r: R
        role s: S
        source facts(x: R, y: S, key id: Int64, v: Decimal?) by r = x, s = y
        value = sum(known(facts.v))
        hits = count(facts.id)

        """;
    private const string Inputs = "model P\nstored {\n" + Sources;

    [Fact]
    public void JointSelectionAndRepeatedVisitsShareOneDeclarationAcrossAuthors()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            model P
            stored {
                once = value[eligible]
                population eligible by s, r = hits
            """ + "\n" + Sources + "}");
        script.ImportCode(model, """
            model P
            stored {
                repeated = sum(known(value by eligible))
            }
            """);

        var eligible = Assert.Single(model.PopulationList);
        Assert.Same(Assert.Single(model.MeasureList, m => m.Name == "hits"), eligible.Occurrences);
        Assert.Equal(2, model.PopulationRoleList.Count);
        Assert.All(model.PopulationRoleList, role => Assert.Same(eligible, role.Population));
        Assert.All(model.RelationshipList, r => Assert.Single(model.PopulationRoleList, role => role.Relationship == r));
        var once = Assert.Single(model.PopulationTotalList);
        var repeated = Assert.Single(model.PopulationSumList);
        Assert.Same(eligible, once.Population);
        Assert.Same(eligible, repeated.Population);
        Assert.Same(once.SourceMeasure, repeated.SourceMeasure);
        Assert.Equal("value", once.SourceMeasure.Name);
        Assert.Equal("once", once.Measure.Name);
        Assert.Equal("repeated", repeated.Measure.Name);

        var code = script.ExportCode(model);
        Assert.Contains("population eligible by r, s = hits", code);
        Assert.Contains("once = value[eligible]", code);
        Assert.Contains("repeated = sum(known(value by eligible))", code);
        var restored = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(restored, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(model), State(restored)));
        Assert.Equal(code, script.ExportCode(restored));
    }

    [Fact]
    public void OuterSelectionBelongsToTheConsumerAcrossAuthorsAndRoundTrip()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Inputs + """
            outerOnce = value[selected(selected)]
            localOnce = value[selected]
            population selected by r, s = hits
            """ + "\n}");
        script.ImportCode(model, """
            model P
            stored {
                localSum = sum(known(value by selected))
                outerSum = sum(known(value by selected(selected)))
            }
            """);

        var population = Assert.Single(model.PopulationList);
        Assert.All(model.PopulationTotalList, t => Assert.Same(population, t.Population));
        Assert.All(model.PopulationSumList, s => Assert.Same(population, s.Population));
        Assert.Equal(2, model.SelectedPopulationReadingList.Count);
        var outerOnce = Assert.Single(model.PopulationTotalList, t => t.Measure.Name == "outerOnce");
        var outerSum = Assert.Single(model.PopulationSumList, s => s.Measure.Name == "outerSum");
        Assert.Single(model.SelectedPopulationReadingList, r => r.Measure == outerOnce.Measure);
        Assert.Single(model.SelectedPopulationReadingList, r => r.Measure == outerSum.Measure);
        var code = script.ExportCode(model);
        Assert.Contains("outerOnce = value[selected(selected)]", code);
        Assert.Contains("localOnce = value[selected]", code);
        Assert.Contains("outerSum = sum(known(value by selected(selected)))", code);
        Assert.Contains("localSum = sum(known(value by selected))", code);
        var rebuilt = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(rebuilt, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(model), State(rebuilt)));
    }

    [Fact]
    public void SelectionSyntaxDistinguishesAQuotedRoleFromThePopulationCall()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Inputs.Replace("role r:", "role `(`:").Replace("by r =", "by `(` =") + """
            score by `(` = if count(facts) = 0 then 0 else value
            peers = sum(known(score by selected `(`))
            population `)` by `(` = hits
            visits = sum(known(value by selected(`)`)))
            """ + "\n}");
        Assert.Single(model.KeyedMeasureSumList);
        Assert.Same(Assert.Single(model.PopulationSumList).Measure, Assert.Single(model.SelectedPopulationReadingList).Measure);
        var rebuilt = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(rebuilt, script.ExportCode(model));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(model), State(rebuilt)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExportRejectsDuplicateOrUnattachedSelection(bool duplicate)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Inputs + (duplicate ? "population p by r = hits\nanswer = value[selected(p)]" : "") + "\n}");
        model.SelectedPopulationReadingList.Add(new()
        {
            Id = "extra", Measure = duplicate ? Assert.Single(model.PopulationTotalList).Measure :
                Assert.Single(model.MeasureList, m => m.Name == "value")
        });
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
    }

    [Theory]
    [InlineData("if value > 0 then 1 else missing")]
    [InlineData("if value > 0 then 2 * hits + 1 else count(distinct(facts.id))")]
    public void CountPoliciesCanChooseByAnUnrestrictedComparison(string policy)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Inputs + $"population p by r = allow\nallow = {policy}\nanswer = value[p]\n}}");
        var rebuilt = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(rebuilt, script.ExportCode(model));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(model), State(rebuilt)));
    }

    [Theory]
    [InlineData("population p by r = value", "integer")]
    [InlineData("population p by r = n\nn = hits / hits", "integer")]
    [InlineData("population p by r = n\nn = if value > 0 then 1 else -1", "integer")]
    [InlineData("population p by r = n\nn = hits * value", "integer")]
    [InlineData("population p by r, r = hits", "duplicate")]
    [InlineData("population p by r = hits\npopulation p by s = hits", "already defined")]
    [InlineData("population p by r = v\nv = value[p]", "cycle")]
    [InlineData("population p by r = v\nv = sum(known(value by p))", "cycle")]
    [InlineData("bad = value[absent]", "population")]
    [InlineData("source other(col: Int64)\npopulation p by r = hits\nbad = amount[p]\namount = sum(other.col)", "fact table")]
    [InlineData("source other(col: Int64)\npopulation p by r = elsewhere\nelsewhere = count(other.col)", "active regular key")]
    public void InvalidBindingsLeaveNoPartialDefinitions(string declarations, string diagnostic)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var ex = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, Inputs + declarations + "\n}"));
        Assert.Contains(diagnostic, ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(model.MeasureList);
        Assert.Empty(model.PopulationList);
    }

    [Fact]
    public void ReusingASavedDefinitionStillRequiresAnOccurrenceCount()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Inputs + "ratio = value / hits\n}");
        var error = Assert.Throws<InvalidOperationException>(() =>
            script.ImportCode(model, "model P\nstored {\nrole q: R\npopulation bad by q = ratio\n}"));
        Assert.Contains("integer", error.Message);
        Assert.Empty(model.PopulationList);
        Assert.Empty(model.PopulationRoleList);
    }

    [Fact]
    public void AnIndependentDeclarationCanBePublishedBeforeItsFirstConsumer()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Inputs + "}");
        script.ImportCode(model, "model P\nstored {\nrole q: R\npopulation selected by q = hits\n}");
        Assert.Contains("population selected by r = hits", script.ExportCode(model));
        script.ImportCode(model, "model P\nstored {\nweighted = sum(known(value by selected))\n}");
        Assert.Same(Assert.Single(model.PopulationList), Assert.Single(model.PopulationSumList).Population);

        model.PopulationRoleList.Clear();
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, "model P\nstored {\nreused = value[selected]\n}"));
    }

    private static InMemoryWorkspace State(MetaAnalyticsModel model) =>
        new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
}
