using Meta.Operations.Domain;
using Meta.Surfaces.CSharp;
using Meta.Surfaces.Xml;
using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisTableTests
{
    private const string Movies = "table Movie(key MovieID: Int32, Title: String)";
    private const string Screenings = "table Screening(key ScreeningID: Int32, Feature: Movie, Trailer: Movie, Tickets: Int64)";
    private const string Sales = """
        sold = sum(Screening.Tickets)
        share = sold / sold[Screening.Trailer: all]
        show sold by Screening.Feature
        show sold by Screening.Trailer
        show sold by Screening.Feature across Screening.Trailer
        show share by Screening.Feature across Screening.Trailer
        """;
    private const string Festival = "model Festival\n" + Movies + "\n" + Screenings + "\n" + Sales;
    private readonly AnalyticsScriptService script = new();
    private readonly MetaAnalyticsWorkspaceBinding binding = new();

    private MetaAnalyticsModel Parse(string text)
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(m, text);
        return m;
    }

    private MetaAnalyticsModel Reload(string text)
    {
        var original = Parse(text);
        var contract = AnalyticsModels.LoadContract();
        var expected = binding.Write(original, contract);
        var directory = Path.Combine(Path.GetTempPath(), "by-tables-" + Guid.NewGuid().ToString("N"));
        try
        {
            TypedWorkspaceXmlSerializer.Save(original, directory, contract, binding);
            var xml = TypedWorkspaceXmlSerializer.Load<MetaAnalyticsModel>(directory, binding, searchUpward: false);
            var saved = binding.Write(xml, contract);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, saved));
            var cs = MetaCSharpReader.Read(MetaCSharpWriter.Write(saved));
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, cs));
            var exported = script.ExportCode(binding.Read(cs));
            Assert.StartsWith("model ", exported);
            var fresh = Parse(exported);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, binding.Write(fresh, contract)));
            Assert.Equal(exported, script.ExportCode(fresh));
            return fresh;
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    private static AnalysisData Data() => new AnalysisData()
        .Table("Movie","MovieID Title",[1,"North by Northwest"],[2,"Rear Window"],[3,"Vertigo"])
        .Table("Screening","ScreeningID Feature Trailer Tickets",[1,1,2,80],[2,2,3,4],[3,1,3,18],[4,2,1,30]);

    private static void SameCells(AnalysisQuery a, AnalysisQuery b)
    {
        Assert.Equal(a.Dax(), b.Dax());
        Assert.Equal(a.Mdx("Festival"), b.Mdx("Festival"));
    }

    private static void AssertSum(MetaAnalyticsModel model, string name, Table table, string field)
    {
        var definition = Assert.Single(model.AnalysisDefinitionList, d => d.AnalysisSymbol.Name == name);
        var sum = Assert.Single(model.AnalysisApplicationList, a => a.AnalysisExpression == definition.Body);
        Assert.Equal("sum", sum.Function.Name);
        var arg = Assert.Single(model.AnalysisArgumentList, a => a.AnalysisApplication == sum);
        var column = Assert.Single(model.AnalysisColumnList, c => c.AnalysisProperty.AnalysisExpression == arg.Value);
        Assert.Same(table, column.Attribute.Table);
        Assert.Equal(field, column.Attribute.Name);
    }

    [Fact]
    public void AQualifiedFieldAndItsSimilarlyNamedReadingStaySeparate()
    {
        var model = Reload("""
            model Travel
            table Airport(key AirportID: Int32)
            table Flight(key FlightID: Int32, Origin: Airport, Passengers: Int64)
            passengers = sum(Flight.Passengers)
            show passengers by Flight.Origin
            """);
        AssertSum(model,"passengers",model.TableList.Single(t => t.Name == "Flight"),"Passengers");
        Assert.Contains("passengers = sum(Flight.Passengers)", script.ExportCode(model));
        var input = new AnalysisData().Table("Airport","AirportID",[1],[2])
            .Table("Flight","FlightID Origin Passengers",[1,1,10],[2,2,7],[3,1,4]);
        SameCells(AnalysisQuery.Select(model,input,"sum(Flight.Passengers)"),
            AnalysisQuery.Select(model,input,"passengers"));
    }

    [Fact]
    public void TwoUsesOfOneCatalogueRetainDistinctRoutesAndAQualifiedReset()
    {
        var model = Reload(Festival);
        var text = script.ExportCode(model);
        Assert.Contains("table Movie(", text);
        Assert.Contains("table Screening(", text);
        Assert.Contains("Feature: Movie", text);
        Assert.Contains("Trailer: Movie", text);
        Assert.Contains("show sold by Screening.Feature across Screening.Trailer", text);
        Assert.Contains("sold[Screening.Trailer: all]", text);
        var movie = model.TableList.Single(t => t.Name == "Movie");
        var screenings = model.TableList.Single(t => t.Name == "Screening");
        Assert.Equal(2, model.AnalysisRoleRouteList.Count);
        foreach (var field in new[]{ "Feature", "Trailer" })
        {
            var route = model.AnalysisRoleRouteList.Single(r => r.Attribute.Name == field);
            Assert.Same(screenings, route.Attribute.Table);
            Assert.Same(movie, model.AnalysisRoleDomainList.Single(d => d.AnalysisRole == route.AnalysisRole).Table);
            Assert.Single(model.AnalysisStrictReferenceList, p => p.AnalysisRoleRoute == route);
        }

        var reversed = Parse("model Festival\n" + Screenings + "\n" + Movies + "\n" + Sales);
        var data = Data();
        for (int i = 0; i < 4; i++)
            SameCells(AnalysisQuery.Report(model,data,i), AnalysisQuery.Report(reversed,data,i));
        Assert.NotEqual(AnalysisQuery.Report(model,data,0).Dax(), AnalysisQuery.Report(model,data,1).Dax());
    }

    [Fact]
    public void QueryExpressionsAndPersistedReadingsUseTheSameReferences()
    {
        var m = Parse(Festival + """

            number = count(selected Screening.Feature)
            groupedHere = grouped(Screening.Trailer)
            total = sum(sold by Screening.Feature in selected Screening.Trailer)
            """);
        var data = Data().Selected("Screening.Trailer", 3);
        SameCells(AnalysisQuery.Select(m, data, "number", "groupedHere", "total"),
            AnalysisQuery.Select(m, data, "count(selected Screening.Feature)", "grouped(Screening.Trailer)",
                "sum(sold by Screening.Feature in selected Screening.Trailer)"));
    }

    [Fact]
    public void MovieIdentityPassesThroughAFunctionAndKeepsTheChosenReference()
    {
        const string model = "model Festival\n" + Movies + "\n" + Screenings + "\nsold = sum(Screening.Tickets)\n";
        const string calculated = """
            films = selected Screening.Feature
            same(Movie film) = film
            copy = same(m) for m in films
            total = sum(sold by copy)
            """;
        var saved = Reload(model + calculated + "\nshow total by copy");
        var direct = Parse(model + "total = sum(sold by selected Screening.Feature)");
        var trailer = Parse(model + "total = sum(sold by selected Screening.Trailer)");
        var data = Data().Selected("Screening.Feature", 1, 2).Selected("Screening.Trailer", 3);
        SameCells(AnalysisQuery.Select(direct, data, "total"), AnalysisQuery.Select(saved, data, "total"));
        var contract = AnalyticsModels.LoadContract();
        var report = AnalysisConversion.Project(binding.Write(saved, contract));
        var feature = AnalysisConversion.ForConversion(binding.Write(direct, contract));
        var other = AnalysisConversion.ForConversion(binding.Write(trailer, contract));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(feature, report.Measures));
        Assert.NotNull(InMemoryWorkspaceComparer.FindDifference(other, report.Measures));
        Assert.Equal(Assert.Single(report.Reports).KeyAttributeId, Assert.IsType<SetReading>(
            Assert.IsType<ExpressionColumn>(Assert.Single(report.Reports[0].Columns)).Expression).Source.KeyId);
    }

    [Theory]
    [InlineData("sum(sold by keys)")]
    [InlineData("sum(sold by Screening.Feature in keys)")]
    public void AListOfMovieIdsDoesNotCarryAMovieReference(string expression)
    {
        var model = Parse(Festival + "\nkeys = m.MovieID for m in selected Screening.Feature");
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(model, Data(), expression));
        Assert.Contains("member", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TheTableContractCanStandAlone()
    {
        var m = Reload("model Cinema\ntable Movie(Title: String, key MovieID: Int32)");
        Assert.Empty(m.AnalysisProgramList);
        Assert.Empty(m.AnalysisRoleList);
        var source = binding.Write(m, AnalyticsModels.LoadContract());
        var derived = binding.Read(AnalysisConversion.Project(source).Measures);
        Assert.Empty(derived.InputTableList);
        Assert.Single(derived.FactTableList);
        Assert.Single(binding.Read(source).InputTableList);
        var withReference = Reload("model Cinema\n" + Movies + "\n" + Screenings);
        Assert.Equal(2, withReference.AnalysisRoleList.Count);
    }

    [Fact]
    public void AQuotedTableAndReferenceRetainTheirOwnNames()
    {
        var m = Reload("""
            model `Local cinema`
            table `Feature Film`(key id: Int32)
            table `if`(key id: Int32, `Movie.Id`: `Feature Film`, Tickets: Int64)
            sold = sum(`if`.Tickets)
            total = sold[`if`.`Movie.Id`: all]
            show sold, total by `if`.`Movie.Id`
            """);
        var text = script.ExportCode(m);
        Assert.Contains("sold[`if`.`Movie.Id`: all]", text);
        Assert.Contains("by `if`.`Movie.Id`", text);
    }

    [Fact]
    public void AnObservationTableCanAlsoSupplyIdentitiesToAnotherTable()
    {
        const string refunds = "table Refund(key RefundID: Int32, Original: Screening, Returned: Int64)";
        var model = Reload($$"""
            model Festival
            {{refunds}}
            {{Screenings}}
            {{Movies}}
            sold = sum(Screening.Tickets)
            refunded = sum(Refund.Returned)
            show sold by Screening.Feature
            show refunded by Refund.Original
            """);
        var screenings = Assert.Single(model.TableList, t => t.Name == "Screening");
        var route = model.AnalysisRoleRouteList.Single(r => r.Attribute.Name == "Original");
        Assert.Same(screenings, model.AnalysisRoleDomainList.Single(d => d.AnalysisRole == route.AnalysisRole).Table);
        AssertSum(model,"sold",screenings,"Tickets");
        var data = Data().Table("Refund","RefundID Original Returned",[1,1,5],[2,2,2]);
        SameCells(AnalysisQuery.Report(Parse(Festival),Data()), AnalysisQuery.Report(model,data));
        SameCells(AnalysisQuery.Select(model,data,"sum(Refund.Returned)"),
            AnalysisQuery.Select(model,data,"refunded"));
    }

    [Theory]
    [InlineData(9,2,"Feature")]
    [InlineData(1,9,"Trailer")]
    [InlineData(null,2,"Feature")]
    [InlineData(1,null,"Trailer")]
    public void AnUnmatchedKeyIsRejectedBeforeSelectionOrGrouping(int? feature, int? trailer, string column)
    {
        var model = Parse(Festival);
        var data = new AnalysisData().Table("Movie","MovieID Title",[1,"Vertigo"],[2,"Rear Window"])
            .Table("Screening","ScreeningID Feature Trailer Tickets",[1,feature,trailer,80])
            .Selected("Screening.Feature",2);
        var error = Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Report(model,data));
        Assert.Contains("Screening." + column, error.Message);
    }

    [Fact]
    public void KeysAndRoutesCannotBeReassignedByTheFiniteInput()
    {
        var model = Parse(Festival);
        var wrongKey = new AnalysisData().Table("Movie","Title MovieID",["Vertigo",1])
            .Table("Screening","ScreeningID Feature Trailer Tickets",[1,1,1,1]);
        Assert.Contains("MovieID", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(model,wrongKey)).Message);
        Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(model,Data().Link("Screening","Screening.Feature","Trailer")));
        Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(model,Data().Sum("sold","Screening","Trailer")));
    }

    [Theory]
    [InlineData("Screening")]
    [InlineData("Screening.Feature")]
    [InlineData("Screening.Tickets")]
    public void TheHostCannotShadowTableNamesReferencesOrFields(string name)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(Parse(Festival), Data().Constant(name, 0)));
        Assert.Contains(name, exception.Message);
    }

    [Theory]
    [InlineData("Feature: Movie", "Feature: UnknownCatalogue")]
    [InlineData("Trailer: Movie", "Feature: Movie")]
    [InlineData("by Screening.Feature", "by Screening.Misspelled")]
    [InlineData("Screening.Trailer: all", "Screening.Misspelled: all")]
    public void InvalidBindingsLeaveNoPartialModel(string oldText, string replacement)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model,Festival.Replace(oldText,replacement)));
        Assert.Empty(model.TableList);
        Assert.Empty(model.AnalysisProgramList);
        Assert.Empty(model.AnalysisRoleRouteList);
    }
}
