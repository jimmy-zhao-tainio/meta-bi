using Meta.Operations.Domain;
using MetaAnalytics.Script;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class ScriptOrderTests
{
    private readonly AnalyticsScriptService script = new();
    private const string Inputs = """
        model P
        stored {
            domain R(key x: Int64)
            role r: R
            source facts(x: R, key id: Int64, amount: Decimal) by r = x
            population selected by r = hits
            hits = count(facts.id)
            value = sum(facts.amount)

        """;

    [Fact]
    public void ASharedOrderSurvivesForwardReferencesAndIndependentAuthors()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(source, Inputs + """
            pos = position(route)
            order route = selected(selected) by score desc
            score = value / hits
            """ + "\n}");
        script.ImportCode(source, "model P\nstored {\norder `local route` = selected by value\n}");
        script.ImportCode(source, """
            model P
            stored {
                rank = place(route)
                prior = value[route - 1]
                next = value[route + 2]
                current = value[route + 0]
                first = value[at(route, 1)]
                local = value[at(`local route`, 2)]
                repeated = sum(known(value by selected))
            }
            """);
        var route = Assert.Single(source.PopulationOrderList, o => o.Name == "route");
        Assert.Same(Assert.Single(source.PopulationList), route.Population);
        Assert.Same(Assert.Single(source.RatioMeasureList).Measure, route.SortMeasure);
        Assert.Same(route, Assert.Single(source.DescendingPopulationOrderList).PopulationOrder);
        Assert.Same(route, Assert.Single(source.SelectedPopulationOrderList).PopulationOrder);
        Assert.Same(route, Assert.Single(source.PopulationPositionList).PopulationOrder);
        Assert.Same(route, Assert.Single(source.PopulationRankList).PopulationOrder);
        var offsets = source.PopulationOffsetList.ToDictionary(o => o.Measure.Name, o => o.Offset);
        Assert.Equal("-1", offsets["prior"]);
        Assert.Equal("2", offsets["next"]);
        Assert.Equal("0", offsets["current"]);
        Assert.Equal("1", Assert.Single(source.PopulationItemList, i => i.PopulationOrder == route).Position);
        var code = script.ExportCode(source);
        Assert.Contains("order route = selected(selected) by score desc", code);
        Assert.Contains("order `local route` = selected by value asc", code);
        var restored = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(restored, code);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(source), State(restored)));
        Assert.Equal(code, script.ExportCode(restored));
    }

    [Theory]
    [InlineData("order q = selected by value\norder q = selected by hits")]
    [InlineData("order q = selected by v\nv = position(q)")]
    [InlineData("order q = selected by value\nv = v[q + 1]")]
    [InlineData("order q = selected by value\nv = value[at(q, 0)]")]
    [InlineData("order q = selected by value\nv = value[q + 2147483648]")]
    [InlineData("source other(a: Int64)\nv = sum(other.a)\norder q = selected by v")]
    [InlineData("source other(a: Int64)\nv = sum(other.a)\norder q = selected by hits\na = v[q - 1]")]
    public void InvalidOrdersAndReadingsAreAtomic(string declarations)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, Inputs + declarations + "\n}"));
        Assert.Empty(model.PopulationOrderList);
        Assert.Empty(model.MeasureList);
    }

    [Fact]
    public void ExportRejectsInvalidNavigationAndDuplicateMarkers()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(source, Inputs + """
            order q = selected by value desc
            boundary = value[q - 2147483648]
            last = value[at(q, 2147483647)]
            """ + "\n}");
        var code = script.ExportCode(source);
        Assert.Contains("boundary = value[q - 2147483648]", code);
        Assert.Contains("last = value[at(q, 2147483647)]", code);
        var item = Assert.Single(source.PopulationItemList);
        item.Position = "0";
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(source));
        item.Position = "1";
        source.DescendingPopulationOrderList.Add(new() { Id = "ambiguous", PopulationOrder = item.PopulationOrder });
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(source));
    }

    private static InMemoryWorkspace State(MetaAnalyticsModel model) =>
        new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
}
