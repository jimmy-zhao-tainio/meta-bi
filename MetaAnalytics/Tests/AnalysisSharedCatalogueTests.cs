using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisSharedCatalogueTests
{
    private const string Festival = """
        model Festival
        stored {
            domain Movie(key MovieID: Int32, Title: String)
            source Screening(key ScreeningID: Int32, Feature: Int32, Trailer: Int32, Tickets: Int64)
            sold = sum(Screening.Tickets)
        }
        role screened: Movie
        role advertised: Movie
        show sold by screened across advertised
        apply screened via Screening.Feature
        apply advertised via Screening.Trailer
        """;

    private readonly MetaAnalyticsWorkspaceBinding binding = new();

    private InMemoryWorkspace Import(string text)
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(source, text);
        return binding.Write(source, AnalyticsModels.LoadContract());
    }

    [Fact]
    public void TwoCoordinatesHaveDistinctKeysOverOnePhysicalCatalogue()
    {
        var input = Import(Festival);
        var projection = AnalysisConversion.Project(input);
        var target = binding.Read(projection.Measures);
        var report = Assert.Single(projection.Reports);
        var feature = target.RelationshipList.Single(r => r.FromAttribute.Name == "Feature");
        var trailer = target.RelationshipList.Single(r => r.FromAttribute.Name == "Trailer");
        Assert.NotSame(feature.ToTable, trailer.ToTable);
        Assert.Equal(feature.ToAttribute.Id, report.Rows!.KeyAttributeId);
        Assert.Equal(trailer.ToAttribute.Id, report.Across!.KeyAttributeId);
        Assert.Single(target.MeasureList);
        var sql = AnalysisConversion.ProjectSqlServer(input);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(projection.Measures, sql.Projection.Measures));
        foreach (var role in new[] { feature, trailer })
        {
            Assert.Equal("Movie", projection.SourceTable(role.ToTable.Name));
            Assert.Equal("MovieID", role.ToAttribute.Name);
            Assert.Contains(target.AttributeList, a => a.Table == role.ToTable && a.Name == "Title" &&
                a.DataTypeId == "meta:type:String");
            Assert.Equal("SELECT f.[MovieID], f.[Title] FROM [dbo].[Movie] AS f",
                sql.Partition("dbo", role.ToTable.Name, ["MovieID","Title"]));
        }
        var query = sql.Partition("dbo", "Screening", ["Feature","Trailer","Tickets"]);
        Assert.Contains("FROM [dbo].[Movie] AS d WHERE d.[MovieID] = f.[Feature]", query);
        Assert.Contains("FROM [dbo].[Movie] AS d WHERE d.[MovieID] = f.[Trailer]", query);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(Import(Festival), input));
    }

    [Fact]
    public void SelfReferenceUsesOnePhysicalTableAsBothObservationSourceAndCatalogue()
    {
        var input = Import("""
            model Staff
            table Employee(key Id: Int32, Manager: Employee, Amount: Int64)
            pay = sum(Employee.Amount)
            show pay by Employee.Manager
            """);
        var sql = AnalysisConversion.ProjectSqlServer(input);
        var projection = sql.Projection;
        var target = binding.Read(projection.Measures);
        var route = Assert.Single(target.RelationshipList);
        Assert.NotSame(route.FromTable, route.ToTable);
        Assert.Equal("Employee", route.FromTable.Name);
        Assert.Equal("Employee", projection.SourceTable(route.ToTable.Name));
        Assert.Equal("Manager", route.FromAttribute.Name);
        Assert.Equal("Id", route.ToAttribute.Name);
        Assert.Contains(target.DimensionTableList, d => d.TableKind == route.ToTable.TableKind);
        Assert.Contains(target.FactTableList, f => f.TableKind == route.FromTable.TableKind);
        Assert.Same(route.FromTable, Assert.Single(target.MeasureList).Table);
        Assert.Equal(route.ToAttribute.Id, Assert.Single(projection.Reports).KeyAttributeId);
        var employees = sql.Partition("dbo", route.FromTable.Name, ["Id", "Manager", "Amount"]);
        Assert.Contains("FROM [dbo].[Employee] AS d WHERE d.[Id] = f.[Manager]", employees);
        var managers = sql.Partition("dbo", route.ToTable.Name, ["Id", "Manager", "Amount"]);
        Assert.Equal("SELECT f.[Id], f.[Manager], f.[Amount] FROM [dbo].[Employee] AS f", managers);
    }

    [Fact]
    public void ReferencedObservationsKeepTheirOwnMeasureAndOutgoingReference()
    {
        var source = Import("""
            model Festival
            table Movie(key MovieID: Int32, Title: String)
            table Screening(key ScreeningID: Int32, Feature: Movie, Tickets: Int64)
            table Refund(key RefundID: Int32, Original: Screening, Returned: Int64)
            sold = sum(Screening.Tickets)
            refunded = sum(Refund.Returned)
            show sold by Screening.Feature
            show refunded by Refund.Original
            """);
        var sql = AnalysisConversion.ProjectSqlServer(source);
        var target = binding.Read(sql.Projection.Measures);
        var feature = target.RelationshipList.Single(r => r.FromAttribute.Name == "Feature");
        var refund = target.RelationshipList.Single(r => r.FromAttribute.Name == "Original");
        Assert.NotSame(feature.FromTable, refund.ToTable);
        Assert.Same(feature.FromTable, target.MeasureList.Single(m => m.Name == "sold").Table);
        Assert.Same(refund.FromTable, target.MeasureList.Single(m => m.Name == "refunded").Table);
        Assert.Equal("Screening", sql.Projection.SourceTable(refund.ToTable.Name));
        Assert.Equal("ScreeningID", refund.ToAttribute.Name);
        Assert.Contains("FROM [dbo].[Screening] AS d WHERE d.[ScreeningID] = f.[Original]",
            sql.Partition("dbo", "Refund", ["Original", "Returned"]));
        Assert.Equal("SELECT f.[ScreeningID], f.[Tickets] FROM [dbo].[Screening] AS f",
            sql.Partition("dbo", refund.ToTable.Name, ["ScreeningID", "Tickets"]));
    }

    [Fact]
    public void RequestsCanSelectDifferentMembersOfTheSameCatalogue()
    {
        var selected = new ReportBindings([], [])
        {
            RoleSelections = [new("screened", [1]), new("advertised", [2,3])]
        };
        var report = Assert.Single(AnalysisConversion.Project(Import(Festival), selected).Reports);
        Assert.Equal(new[] { 1 }, report.Selection(report.Rows!.KeyAttributeId));
        Assert.Equal(new[] { 2,3 }, report.Selection(report.Across!.KeyAttributeId));
    }

    [Fact]
    public void IndependentCoordinateCanShareTheCatalogueWithoutSharingTheFilter()
    {
        var graph = Import(Festival.Replace("via Screening.Trailer", "independent"));
        var projection = AnalysisConversion.Project(graph);
        var report = Assert.Single(projection.Reports);
        var target = binding.Read(projection.Measures);
        Assert.Equal(report.Rows!.KeyAttributeId, Assert.Single(target.RelationshipList).ToAttribute.Id);
        var other = target.AttributeList.Single(a => a.Id == report.Across!.KeyAttributeId);
        Assert.NotEqual(report.Rows.KeyAttributeId, other.Id);
        Assert.Equal("Movie", projection.SourceTable(other.Table.Name));
    }

    [Fact]
    public void OnlyTheRouteWithAFallbackUsesASubstituteKey()
    {
        var graph = Import(Festival.Replace("via Screening.Trailer", "via Screening.Trailer unknown 0"));
        var sql = AnalysisConversion.ProjectSqlServer(graph);
        var target = binding.Read(sql.Projection.Measures);
        var report = Assert.Single(sql.Projection.Reports);
        var replacement = target.RelationshipList.Single(r => r.ToAttribute.Id == report.Across!.KeyAttributeId).FromAttribute;
        Assert.Equal("true", replacement.IsHidden);
        Assert.Equal("Feature", target.RelationshipList.Single(r => r.ToAttribute.Id == report.Rows!.KeyAttributeId).FromAttribute.Name);
        var query = sql.Partition("dbo", "Screening", ["Feature", "Trailer", replacement.Name]);
        Assert.Contains("f.[Feature], f.[Trailer]", query);
        Assert.Contains("FROM [dbo].[Movie] AS d WHERE d.[MovieID] = f.[Trailer]", query);
        Assert.Contains("THEN f.[Trailer] ELSE 0 END", query);
        Assert.Contains("AS [" + replacement.Name + "]", query);
    }
}
