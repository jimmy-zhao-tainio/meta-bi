using Meta.Operations.Domain;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class WorkspaceRoundTripTests
{
    private static void RemoveRoleMaps(GenericModel model)
    {
        Assert.Equal(7, model.Entities.RemoveAll(entity => entity.Name is
            nameof(AnalysisRoleMap) or nameof(AnalysisRoleRoute) or nameof(AnalysisIndependentRole) or
            nameof(AnalysisUnresolvedRole) or nameof(AnalysisStrictReference) or
            nameof(AnalysisUnknownIntegerKey) or nameof(AnalysisUnknownTextKey)));
    }

    private static void RemoveRoleBindings(GenericModel model)
    {
        RemoveRoleMaps(model);
        Assert.Equal(6, model.Entities.RemoveAll(entity => entity.Name is
            nameof(AnalysisRoleDomain) or nameof(RoleReading) or nameof(SelectedRoleMeasure) or
            nameof(PreviousRoleMeasure) or nameof(RoleReduction) or nameof(TopRoleMembers)));
    }

    private static void RemovePopulationOrdering(GenericModel model)
    {
        // A pre-ordering workspace also predates analytical programs, including
        // their typed references to PopulationOrder and Population.
        RemoveRoleBindings(model);
        Assert.Equal(32,
            model.Entities.RemoveAll(entity => AnalyticsModels.AnalysisEntities.Contains(entity.Name)));
        Assert.Equal(7, model.Entities.RemoveAll(entity => entity.Name is
            nameof(PopulationOrder) or nameof(DescendingPopulationOrder) or nameof(SelectedPopulationOrder) or
            nameof(PopulationPosition) or nameof(PopulationRank) or nameof(PopulationOffset) or nameof(PopulationItem)));
    }

    [Fact]
    public void PreAnalysisWorkspaceAddsOnlyTheNewEmptyRelations()
    {
        var binding = new MetaAnalyticsWorkspaceBinding();
        var current = binding.Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        var previous = current.Clone();
        RemoveRoleBindings(previous.Model);
        Assert.Equal(32, previous.Model.Entities.RemoveAll(e => AnalyticsModels.AnalysisEntities.Contains(e.Name)));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(current,
            Script.AnalysisConversion.ForConversion(previous)));
        Assert.Null(previous.Model.FindEntity(nameof(AnalysisProgram)));
    }

    [Fact]
    public void PreRoleMapWorkspaceKeepsItsBoundRolesWithoutInventingApplicationRules()
    {
        var binding = new MetaAnalyticsWorkspaceBinding();
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new Script.AnalyticsScriptService();
        script.ImportCode(model, """
            module M
            domain Region(key regionId: Int32)
            role region: Region
            source lines(key id: Int64, regionId: Region, amount: Decimal) by region = regionId
            revenue = sum(lines.amount)
            analysis M
            role area: Region
            selectedAmount = revenue[area: selected]
            """);
        Assert.Single(model.AnalysisRoleDomainList);
        Assert.Empty(model.AnalysisRoleMapList);
        var current = binding.Write(model, AnalyticsModels.LoadContract());
        var previous = current.Clone();
        RemoveRoleMaps(previous.Model);
        var converted = AnalyticsModels.ForConversion(previous);
        Assert.Same(previous.Instance, converted.Instance);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(current, converted));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            Script.AnalysisConversion.ForConversion(current), Script.AnalysisConversion.ForConversion(previous)));
        Assert.Null(previous.Model.FindEntity(nameof(AnalysisRoleMap)));
    }

    [Theory]
    [InlineData(nameof(AnalysisRoleMap))]
    [InlineData(nameof(AnalysisRoleRoute))]
    [InlineData(nameof(AnalysisUnknownTextKey))]
    public void ForConversion_DoesNotCompletePartialRoleMaps(string missing)
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        Assert.Equal(1, source.Model.Entities.RemoveAll(entity => entity.Name == missing));
        Assert.Same(source, AnalyticsModels.ForConversion(source));
    }

    [Fact]
    public void ForConversion_RequiresTheExactPreRoleMapContract()
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        RemoveRoleMaps(source.Model);
        var domain = source.Model.FindEntity(nameof(AnalysisRoleDomain))!;
        Assert.Equal(1, domain.Relationships.RemoveAll(r => r.Entity == nameof(AnalysisRole)));
        Assert.Same(source, AnalyticsModels.ForConversion(source));
    }

    [Fact]
    public void ForConversion_DoesNotAdoptRowsOutsideThePreRoleMapContract()
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        RemoveRoleMaps(source.Model);
        source.Instance.GetOrCreateEntityRecords(nameof(AnalysisUnknownTextKey)).Add(new() { Id = "undeclared" });
        Assert.Same(source, AnalyticsModels.ForConversion(source));
    }

    [Fact]
    public void PreRoleWorkspaceKeepsItsAnalyticalDefinitions()
    {
        var binding = new MetaAnalyticsWorkspaceBinding();
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new Script.AnalyticsScriptService();
        script.ImportCode(model, "module M\nsource lines(key id: Int64, amount: Decimal)\nvalue = sum(lines.amount)");
        script.ImportCode(model, "analysis M\ncombined = value + value");
        var current = binding.Write(model, AnalyticsModels.LoadContract());
        var previous = current.Clone();
        RemoveRoleBindings(previous.Model);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(current, AnalyticsModels.ForConversion(previous)));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            Script.AnalysisConversion.ForConversion(current), Script.AnalysisConversion.ForConversion(previous)));
        Assert.Null(previous.Model.FindEntity(nameof(RoleReading)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ForConversion_RecognizesCompleteContractsBeforePopulations(bool hasKeyedSum)
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        var current = source.Model.ComputeContractSignature();
        RemovePopulationOrdering(source.Model);
        Assert.Equal(1, source.Model.Entities.RemoveAll(entity => entity.Name == nameof(SelectedPopulationReading)));
        Assert.Equal(4, source.Model.Entities.RemoveAll(entity => entity.Name is
            nameof(Population) or nameof(PopulationRole) or nameof(PopulationSum) or nameof(PopulationTotal)));
        if (!hasKeyedSum)
            Assert.Equal(1, source.Model.Entities.RemoveAll(entity => entity.Name == nameof(KeyedMeasureSum)));
        var previous = source.Model.ComputeContractSignature();

        var converted = AnalyticsModels.ForConversion(source);
        Assert.Equal(current, converted.Model.ComputeContractSignature());
        Assert.Same(source.Instance, converted.Instance);
        Assert.Equal(previous, source.Model.ComputeContractSignature());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PopulationWorkspaceBeforeOrdering_RetainsReadingScopeForAuthoringAndConversion(bool hasSelection)
    {
        var binding = new MetaAnalyticsWorkspaceBinding();
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new Script.AnalyticsScriptService();
        script.ImportCode(model, """
            module P
            domain R(key x: Int64)
            role r: R
            source facts(x: R, key id: Int64, v: Decimal) by r = x
            hits = count(facts.id)
            value = sum(facts.v)
            population eligible by r = hits
            once = value[eligible]
            repeated = sum(known(value by eligible))
            """);
        if (hasSelection)
            script.ImportCode(model, "module P\nouter = value[selected(eligible)]");
        var expected = binding.Write(model, AnalyticsModels.LoadContract());
        var previous = expected.Clone();
        RemovePopulationOrdering(previous.Model);
        if (!hasSelection)
            Assert.Equal(1, previous.Model.Entities.RemoveAll(e => e.Name == nameof(SelectedPopulationReading)));

        var read = binding.Read(previous);
        if (hasSelection)
            Assert.Equal("outer", Assert.Single(read.SelectedPopulationReadingList).Measure.Name);
        else
            Assert.Empty(read.SelectedPopulationReadingList);
        Assert.Empty(read.PopulationOrderList);
        Assert.Equal(script.ExportCode(model), script.ExportCode(read));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, AnalyticsModels.ForConversion(previous)));
        Assert.Null(previous.Model.FindEntity(nameof(PopulationOrder)));
        Assert.Equal(hasSelection, previous.Model.FindEntity(nameof(SelectedPopulationReading)) != null);
    }

    [Theory]
    [InlineData(nameof(Population))]
    [InlineData(nameof(PopulationOrder))]
    [InlineData(nameof(PopulationItem))]
    public void ForConversion_LeavesIncompletePopulationContractsUntouched(string missing)
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(TestModels.LoadSampleCommerce(), AnalyticsModels.LoadContract());
        Assert.Equal(1, source.Model.Entities.RemoveAll(entity => entity.Name == missing));
        Assert.Same(source, AnalyticsModels.ForConversion(source));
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
