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
            model Cinema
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

    private static AnalysisData Linked() => Data().Link("screenings", "movie", "movie");

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ARestrictionRequiresTheDeclaredDomainEvenWithNoMembers(bool empty)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, """
            model Cinema
            role movie: Movie
            input pool: Movies
            input sold: Number
            show sold by movie in pool
            """);
        object[] keys = empty ? [] : [1];
        AnalysisData Supply() => Linked().Table("screenings","id movie sold", [1,1,7]);
        var valid = AnalysisQuery.Report(model, Supply().Members("pool","Movie",keys));
        Assert.NotEmpty(valid.Dax());
        Assert.NotEmpty(valid.Mdx("Cinema"));
        var other = Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(model, Supply().Members("pool","Night",keys)));
        Assert.Contains("Incompatible member domains", other.Message);
        var rows = Supply().Table("pool","id",keys.Select(k => new object?[]{k}).ToArray());
        Assert.Contains("Expected members", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(model, rows)).Message);
    }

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
        var data = Linked().Table("screenings", "id movie sold", [1, 1, 98], [2, 2, 34], [5, 4, 10]);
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
        var data = Linked().Table("screenings", "id movie sold", [1, 1, 98])
            .Selected("baseline", 1);
        Assert.Contains("baseline", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(Model(), data, "sold")).Message);
    }

    [Fact]
    public void ACaptionNamedAfterTheRoleIsNotASelfReference()
    {
        var data = new AnalysisData().Table("movies", "id movie", [1, "The Last Train"])
            .Role("movie", "movies").Table("screenings", "id movie sold", [1, 1, 98])
            .Link("screenings", "movie", "movie")
            .Sum("sold", "screenings");
        var m = Model();
        SameCells(AnalysisQuery.Select(m, data, "\"The Last Train\""),
            AnalysisQuery.Select(m, data.At("movie", 1), "movie.movie"));
    }

    [Fact]
    public void AColumnNamedAfterARoleCannotCreateAPath()
    {
        var m = Model();
        static AnalysisData Input(string column) => Data()
            .Table("screenings", $"id {column} sold", [1, 1, 98], [2, 2, 34])
            .At("movie", 1).Selected("movie", 1);
        AnalysisQuery Read(AnalysisData data) => AnalysisQuery.Select(m, data,
            "sold", "filtered(screenings)", "sum(sold by selected movie)");
        SameCells(Read(Input("code")), Read(Input("movie")));
        SameCells(AnalysisQuery.Select(m, Input("movie").Link("screenings", "movie", "movie"), "sold"),
            AnalysisQuery.Select(m, Input("movie"), "sold[movie via screenings.movie]"));
    }

    [Fact]
    public void APathToOneSourceDoesNotValidateOrFilterAnotherSource()
    {
        var m = Model();
        static AnalysisData Input(string column) => Data().Table("sales", "id movie", [1, 1])
            .Link("sales", "movie", "movie")
            .Table("screenings", $"id {column} sold", [2, 77, 34]).Selected("movie", 1);
        SameCells(AnalysisQuery.Select(m, Input("code"), "sold", "false"),
            AnalysisQuery.Select(m, Input("movie"), "sold", "filtered(screenings)"));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ObservedPairsAndTheirReadingsUseEachSourcesOwnRoutes(bool renameVisits, bool renameScreenings)
    {
        var m = Model();
        AnalysisQuery Read(bool visits, bool screenings)
        {
            string feature = visits ? "featured" : "movie";
            string trailer = screenings ? "advertised" : "baseline";
            var data = Data().Role("baseline", "movies")
                .Table("visits", $"id {feature} baseline", [1, 1, 2], [2, 2, 1])
                .Link("visits", "movie", feature).Link("visits", "baseline", "baseline")
                .Table("screenings", $"id movie {trailer} sold", [1, 1, 2, 98], [2, 1, 1, 34])
                .Link("screenings", "movie", "movie").Link("screenings", "baseline", trailer)
                .Formula("pairs", "distinct (movie, baseline) in visits");
            return AnalysisQuery.Select(m, data, "count(pairs)", "sold[pairs]");
        }
        SameCells(Read(false, false), Read(renameVisits, renameScreenings));
    }

    [Theory]
    [InlineData("count(pairs)", false)]
    [InlineData("count(pairs)", true)]
    [InlineData("sold[combinations]", true)]
    public void EmptySourcesCannotSupplyARolePairByColumnName(string expression, bool supplyBaseline)
    {
        var data = Data().Table("screenings", "id movie baseline sold")
            .Link("screenings", "movie", "movie")
            .Formula("pairs", "distinct (movie, baseline) in screenings")
            .Formula("combinations", "movie cross baseline");
        if (supplyBaseline) data.Role("baseline", "movies");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), data, expression));
        Assert.Contains("screenings", error.Message);
        Assert.Contains("baseline", error.Message);
    }

    [Theory]
    [InlineData("movie cross other")]
    [InlineData("baseline cross movie")]
    public void CombiningDifferentPairAxesCannotTurnARoleIntoARawColumn(string other)
    {
        var data = Linked().Role("baseline", "movies").Role("other", "movies")
            .Table("screenings", "id movie baseline other sold", [1, 1, 2, 3, 98])
            .Formula("mixed", $"(movie cross baseline) union ({other})");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), data, "sold[mixed]"));
        Assert.Contains("same roles in the same order", error.Message);
    }

    [Fact]
    public void EachSideOfAPairReadingAppliesItsOwnUnknownMember()
    {
        var m = Model();
        AnalysisQuery Read(int advertised, int featured)
        {
            var data = Data().Role("baseline", "movies")
                .Table("visits", "id movie advertised", [1, 3, advertised])
                .Link("visits", "movie", "movie").Link("visits", "baseline", "advertised", 2)
                .Table("screenings", "id featured baseline sold", [1, featured, 2, 98])
                .Link("screenings", "movie", "featured", 3).Link("screenings", "baseline", "baseline")
                .Formula("pairs", "distinct (movie, baseline) in (visits where true)");
            return AnalysisQuery.Select(m, data, "sold[pairs]");
        }
        SameCells(Read(2, 3), Read(77, 88));
    }

    [Fact]
    public void ADeclaredRelationshipAndViaCheckTheirOwnKeys()
    {
        var data = Data().Table("screenings", "id movie booked sold", [5, 4, 1, 10])
            .Link("screenings", "movie", "booked").At("movie", 1);
        var m = Model();
        var expected = Linked().Table("screenings", "id movie sold", [5, 1, 10]).At("movie", 1);
        SameCells(AnalysisQuery.Select(m, expected, "sold"), AnalysisQuery.Select(m, data, "sold"));
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(m, data, "sold[movie via screenings.movie]"));
        Assert.Contains("screenings.movie", error.Message);
    }

    [Fact]
    public void ASelectionCanOnlySupplyKeysThatExistInTheCatalogue()
    {
        static AnalysisData Input() => Linked().Table("screenings", "id movie sold", [1, 1, 98], [2, 2, 34]);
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
        AnalysisData Input() => Linked().Independent("baseline", "movies");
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
        var data = Linked().Table("screenings", "id movie sold", [5, 1, 10]);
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
            .Link("screenings", "movie", "movie")
            .Table("screenings", "id movie sold", [5, null, 10]).Sum("sold", "screenings");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(Model(), data, "sold"));
        Assert.Contains("screenings.movie", error.Message);
        Assert.Contains("null", error.Message);
    }
}
