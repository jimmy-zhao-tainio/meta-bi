using Meta.Operations.Domain;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class WorkspaceRoundTripTests
{
    [Theory]
    [InlineData("Demos/MetaAnalyticsCliIntegration/Commerce")]
    [InlineData("Demos/AdventureWorksBiStackDemo/Runs/analytics/Analytics")]
    public async Task ShippedAnalyticsWorkspacesUseTheCurrentContract(string relativePath)
    {
        var path = Path.Combine(MetaBi.Tests.Common.CliTestRunner.FindRepositoryRoot(), relativePath);
        await using var opened = await Meta.Surfaces.Xml.XmlWorkspaceReader.OpenAsync(path);
        var source = opened.State;
        Assert.Equal(AnalyticsModels.LoadContract().ComputeContractSignature(), source.Model.ComputeContractSignature());
        var binding = new MetaAnalyticsWorkspaceBinding();
        var typed = binding.Read(source);
        Assert.Empty(typed.AnalysisProgramList);
        Assert.NotEmpty(typed.MeasureList);
        Assert.Same(source, Script.AnalysisConversion.ForConversion(source));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(source, binding.Write(typed, AnalyticsModels.LoadContract())));
    }

    [Theory]
    [InlineData(nameof(InputTable))]
    [InlineData(nameof(AnalysisProgram))]
    [InlineData(nameof(AnalysisRoleRoute))]
    [InlineData(nameof(PopulationItem))]
    [InlineData(nameof(KeyedMeasureSum))]
    public void ConversionRequiresTheCurrentContractEvenWithoutAnAnalysis(string missing)
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        Assert.Equal(1, source.Model.Entities.RemoveAll(entity => entity.Name == missing));
        var error = Assert.Throws<InvalidOperationException>(() => Script.AnalysisConversion.ForConversion(source));
        Assert.Contains("current MetaAnalytics", error.Message);
        Assert.Null(source.Model.FindEntity(missing));
    }

    [Fact]
    public void ConversionChecksTheRelationshipsEvenWhenAllEntitiesExist()
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        var domain = source.Model.FindEntity(nameof(AnalysisRoleDomain))!;
        Assert.Equal(1, domain.Relationships.RemoveAll(r => r.Entity == nameof(AnalysisRole)));
        var error = Assert.Throws<InvalidOperationException>(() => Script.AnalysisConversion.Project(source));
        Assert.Contains("current MetaAnalytics", error.Message);
    }

    [Fact]
    public void AProgramCannotSupplyItsOwnMissingApplicationContract()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new Script.AnalyticsScriptService().ImportCode(model, """
            model Balances
            table Entries(key id: Int64, amount: Decimal)
            balance = sum(Entries.amount)
            """);
        Assert.Single(model.AnalysisProgramList);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        Assert.Equal(7, source.Model.Entities.RemoveAll(entity => entity.Name is
            nameof(AnalysisRoleMap) or nameof(AnalysisRoleRoute) or nameof(AnalysisIndependentRole) or
            nameof(AnalysisUnresolvedRole) or nameof(AnalysisStrictReference) or
            nameof(AnalysisUnknownIntegerKey) or nameof(AnalysisUnknownTextKey)));
        var error = Assert.Throws<InvalidOperationException>(() => Script.AnalysisConversion.ProjectSqlServer(source));
        Assert.Contains("current MetaAnalytics", error.Message);
        Assert.Null(source.Model.FindEntity(nameof(AnalysisRoleMap)));
    }

    [Fact]
    public void SampleCommerce_RoundTripsWithReferenceCompleteAnalyticsObjects()
    {
        var path = CreateTempPath();
        try
        {
            Meta.Surfaces.Xml.TypedWorkspaceXmlSerializer.Save(TestModels.LoadSampleCommerce(), path, global::MetaAnalytics.Core.AnalyticsModels.LoadContract(), new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding());

            var loaded = Meta.Surfaces.Xml.TypedWorkspaceXmlSerializer.Load<MetaAnalyticsModel>(path, new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding(), searchUpward: false);
            var sales = Assert.Single(loaded.TableList, row => row.Id == "table:sales");
            var date = Assert.Single(loaded.TableList, row => row.Id == "table:date");
            var salesAmount = Assert.Single(loaded.MeasureList, row => row.Id == "measure:sales-amount");
            var relationship = Assert.Single(loaded.RelationshipList, row => row.Id == "relationship:sales:order-date");
            var perspectiveMeasure = Assert.Single(loaded.PerspectiveMeasureList, row => row.Measure.Id == salesAmount.Id);

            Assert.Same(sales, salesAmount.Table);
            Assert.Equal("Sales Amount", Assert.IsType<Attribute>(salesAmount.SourceAttribute).Name);
            Assert.Same(sales, relationship.FromTable);
            Assert.Same(date, relationship.ToTable);
            Assert.Same(salesAmount, perspectiveMeasure.Measure);
            Assert.Contains(
                loaded.SumAggregateFunctionList,
                row => ReferenceEquals(row.AggregateFunction, salesAmount.AggregateFunction));
            Assert.Single(loaded.SecurityRoleList);
            Assert.Contains(loaded.MeasureTranslationList, row => row.Measure == salesAmount && row.Culture.Name == "sv-SE");
        }
        finally
        {
            DeleteDirectoryIfExists(path);
        }
    }

    [Fact]
    public void GeneratedSaveRejectsReferenceOutsideCanonicalCollection()
    {
        var model = TestModels.LoadSampleCommerce();
        var measure = model.MeasureList.Single(row => row.Id == "measure:sales-amount");
        var perspective = model.PerspectiveList.Single(row => row.Id == "perspective:sales");

        model.PerspectiveMeasureList.Add(new PerspectiveMeasure
        {
            Id = "bad-perspective-measure",
            Perspective = perspective,
            Measure = new Measure
            {
                Id = measure.Id,
                Table = measure.Table,
                SourceAttribute = measure.SourceAttribute,
                Name = measure.Name,
                AggregateFunction = measure.AggregateFunction,
            },
        });

        var path = CreateTempPath();
        try
        {
            Assert.Throws<InvalidOperationException>(() => Meta.Surfaces.Xml.TypedWorkspaceXmlSerializer.Save(model, path, global::MetaAnalytics.Core.AnalyticsModels.LoadContract(), new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding()));
        }
        finally
        {
            model.PerspectiveMeasureList.RemoveAll(row => row.Id == "bad-perspective-measure");
            DeleteDirectoryIfExists(path);
        }
    }

    private static string CreateTempPath()
    {
        return Path.Combine(Path.GetTempPath(), "metaanalytics-tests", Guid.NewGuid().ToString("N"));
    }

    private static void DeleteDirectoryIfExists(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }
}
