using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisAssociationTests
{
    private static MetaAnalyticsModel Model()
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(m, """
            analysis Cinema
            role movie: Movie
            role baseline: Movie
            input screenings: Screenings
            input sold: Number
            show sold by baseline across movie
            """);
        return m;
    }

    private static AnalysisData Data() => new AnalysisData()
        .Table("movies", "id", [1], [2], [3]).Role("movie", "movies")
        .Sum("sold", "screenings");

    private static void SameCells(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Cinema"), actual.Mdx("Cinema"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(4)]
    public void UnmatchedObservationsCannotContributeEvenWhenTheSelectionHidesThem(int? selected)
    {
        var data = Data().Table("screenings", "id movie sold", [1, 1, 98], [2, 2, 34], [5, 4, 10]);
        if (selected is int id) data.Selected("movie", id);
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(Model(), data, "sold", "sum(sold by selected movie)", "count(selected movie)"));
        Assert.Contains("screenings.movie", error.Message);
        Assert.Contains("4", error.Message);
        Assert.Contains("movies", error.Message);
    }

    [Fact]
    public void AnExplicitUnknownBelongsToOneRouteAndDoesNotRewriteRawData()
    {
        static AnalysisData Input(object? foreign) => new AnalysisData()
            .Table("movies","id", [0],[1],[2]).Role("movie","movies")
            .Table("screenings","id movie alternate sold",[1,1,1,98],[2,foreign,4,10],[3,foreign,1,7])
            .Sum("sold","screenings").Link("screenings","movie","movie",unknownMember: 0);
        var m = Model();
        foreach (var missing in new object?[]{4, null})
        {
            AnalysisQuery Read(AnalysisData d) => AnalysisQuery.Select(m, d, "sold",
                "sum(sold by selected movie)", "count(selected movie)");
            SameCells(Read(Input(0)),Read(Input(missing)));
            SameCells(Read(Input(0).At("movie",0)),Read(Input(missing).At("movie",0)));
            SameCells(Read(Input(0).Selected("movie",0)),Read(Input(missing).Selected("movie",0)));
            Assert.Contains("screenings.alternate", Assert.Throws<InvalidOperationException>(() =>
                AnalysisQuery.Select(m,Input(missing),"sold[movie via screenings.alternate]")).Message);
        }
        Assert.NotEqual(AnalysisQuery.Select(m,Input(0),"sum(screenings.movie)").Dax(),
            AnalysisQuery.Select(m,Input(4),"sum(screenings.movie)").Dax());
    }

    [Fact]
    public void AnUnknownMustAlreadyBeACatalogueMemberEvenBeforeItIsNeeded()
    {
        var data = Data().Table("screenings","id movie sold",[1,1,10])
            .Link("screenings","movie","movie",unknownMember: 0);
        Assert.Contains("unknown member", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(Model(),data,"sold")).Message);
    }

    [Fact]
    public void ExplicitReferencesAreCheckedEvenWhenTheSourceIsEmpty()
    {
        var data = Data().Table("screenings", "id movie sold").Link("screenings", "movie", "missing");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), data, "sold"));
        Assert.Contains("screenings.missing", error.Message);
    }

    [Fact]
    public void ASelectionMustResolveEvenWhenOnlyTheTotalIsRequested()
    {
        var data = Data().Table("screenings", "id movie sold", [1, 1, 98])
            .Selected("baseline", 1);
        Assert.Contains("baseline", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(Model(), data, "sold")).Message);
    }

    [Fact]
    public void ACaptionNamedAfterTheRoleIsNotASelfReference()
    {
        var data = new AnalysisData().Table("movies", "id movie", [1, "The Last Train"])
            .Role("movie", "movies").Table("screenings", "id movie sold", [1, 1, 98])
            .Sum("sold", "screenings");
        var m = Model();
        SameCells(AnalysisQuery.Select(m, data, "\"The Last Train\""),
            AnalysisQuery.Select(m, data.At("movie", 1), "movie.movie"));
    }

    [Fact]
    public void ADeclaredRelationshipReplacesTheConventionAndViaChecksItsOwnKeys()
    {
        var data = Data().Table("screenings", "id movie booked sold", [5, 4, 1, 10])
            .Link("screenings", "movie", "booked").At("movie", 1);
        var m = Model();
        var expected = Data().Table("screenings", "id movie sold", [5, 1, 10]).At("movie", 1);
        SameCells(AnalysisQuery.Select(m, expected, "sold"), AnalysisQuery.Select(m, data, "sold"));
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(m, data, "sold[movie via screenings.movie]"));
        Assert.Contains("screenings.movie", error.Message);
    }

    [Fact]
    public void ASelectionCanOnlySupplyKeysThatExistInTheCatalogue()
    {
        static AnalysisData Input() => Data().Table("screenings", "id movie sold", [1, 1, 98], [2, 2, 34]);
        var m = Model();
        AnalysisQuery Read(params object[] keys) => AnalysisQuery.Select(m, Input().Selected("movie", keys),
            "sold", "sum(sold by selected movie)", "count(selected movie)");
        SameCells(Read(1), Read(1, 4));
        SameCells(Read(), Read(4));
    }

    [Fact]
    public void AnIndependentCoordinateStaysIndependentWhenColumnsAreAdded()
    {
        var m = Model();
        AnalysisData Input() => Data().Independent("baseline", "movies");
        var original = Input().Table("screenings", "id movie sold", [1, 1, 98], [2, 2, 34]);
        var expanded = Input().Table("screenings", "id movie sold baseline Movie MovieID",
            [1, 1, 98, 2, 42, 42], [2, 2, 34, 1, 43, 43]);
        SameCells(AnalysisQuery.Report(m, original), AnalysisQuery.Report(m, expanded));
        SameCells(AnalysisQuery.Select(m, original, "false", "true", "sold"),
            AnalysisQuery.Select(m, expanded.At("baseline", 1),
                "filtered(screenings)", "filtered(baseline)", "sold"));
    }

    [Fact]
    public void MissingAndContradictoryAssociationsAreNotIndependent()
    {
        var m = Model();
        var data = Data().Table("screenings", "id movie sold", [5, 1, 10]);
        Assert.Contains("baseline", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(m, data)).Message);
        data.Independent("baseline", "movies");
        Assert.Contains("baseline", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(m, data, "sold[baseline via screenings.movie]")).Message);
        data.Link("screenings", "baseline", "movie");
        Assert.Contains("baseline", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(m, data, "sold")).Message);
    }

    [Fact]
    public void AReferenceCannotBeNullEvenWhenZeroIsAValidKey()
    {
        var data = new AnalysisData().Table("movies", "id", [0]).Role("movie", "movies")
            .Table("screenings", "id movie sold", [5, null, 10]).Sum("sold", "screenings");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), data, "sold"));
        Assert.Contains("screenings.movie", error.Message);
        Assert.Contains("null", error.Message);
    }
}
