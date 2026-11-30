using Meta.Operations.Domain;
using Meta.Operations;
using Meta.Integration;
using Meta.Surfaces.CSharp;
using Meta.Surfaces;

namespace MetaAnalytics.Tests;

public sealed class CSharpWorkspaceContractTests
{
    [Fact]
    public void MetaAnalyticsModel_IsProducedAndConsumedByTheCSharpSurfaceContract()
    {
        var model = TestModels.LoadSampleCommerce();
        var numerator = model.Measures["measure:sales-amount"];
        var ratio = new Measure { Id = "measure:unit-price", Name = "Unit Price", Table = numerator.Table };
        model.Measures.Add(ratio);
        model.RatioMeasures.Add(new RatioMeasure
        {
            Id = "ratio:unit-price",
            Measure = ratio,
            NumeratorMeasure = numerator,
            DenominatorMeasure = model.Measures["measure:quantity"],
        });
        var score = new Measure { Id = "score", Name = "Score", Table = numerator.Table };
        var average = new Measure { Id = "average", Name = "Average Score", Table = numerator.Table };
        var rank = new Measure { Id = "rank", Name = "Score Rank", Table = numerator.Table };
        model.MeasureList.AddRange([score, average, rank]);
        var keyed = new KeyedMeasure
        {
            Id = "product-score",
            Measure = score,
            SourceMeasure = numerator,
            Relationship = model.Relationships["relationship:sales:product"],
        };
        model.KeyedMeasures.Add(keyed);
        model.KeyedMeasureAverages.Add(new() { Id = "mean", Measure = average, KeyedMeasure = keyed });
        model.KeyedMeasureRanks.Add(new() { Id = "rank", Measure = rank, KeyedMeasure = keyed });
        var date = model.Relationships["relationship:sales:order-date"];
        model.ExplicitFilterPaths.Add(new() { Id = "explicit" });
        date.ExplicitFilterPath = model.ExplicitFilterPaths["explicit"];
        date.ReferentialIntegrityGuarantee = model.ReferentialIntegrityGuarantees["guaranteed"];

        var sourceState = TypedWorkspaceModelMapper.ToInMemoryWorkspace(
            model, global::MetaAnalytics.Core.AnalyticsModels.LoadContract(), new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding());

        var csharp = MetaCSharpWriter.Write(sourceState);
        var source = Assert.Single(csharp.Sources.Values);
        Assert.Contains("public sealed partial class MetaAnalyticsModel", source);
        Assert.Contains("CreateEmpty()", source);
        Assert.Contains("List<Table> TableList", source);
        Assert.Contains("MetaAnalyticsInstance", source);
        Assert.Contains("MetaAnalyticsModel Create()", source);
        Assert.Contains("model.Tables.Add(new()", source);
        Assert.DoesNotContain("BuiltIn", source);

        var readState = MetaCSharpReader.Read(csharp);
        var consumed = TypedWorkspaceModelMapper.FromInMemoryWorkspace(
            readState,
            new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding());

        Assert.Null(InMemoryWorkspaceComparer.FindDifference(
            sourceState,
            readState));
        Assert.Contains(
            consumed.TableList,
            table => table.Name == "Sales");
        Assert.Contains(
            consumed.MeasureList,
            measure => measure.Name == "Sales Amount");
        var loadedRatio = consumed.RatioMeasures["ratio:unit-price"];
        Assert.Same(consumed.Measures["measure:unit-price"], loadedRatio.Measure);
        Assert.Same(consumed.Measures["measure:sales-amount"], loadedRatio.NumeratorMeasure);
        Assert.Same(consumed.Measures["measure:quantity"], loadedRatio.DenominatorMeasure);
        Assert.Null(loadedRatio.Measure.SourceAttribute);
        Assert.Null(loadedRatio.Measure.AggregateFunction);
        var loadedKeyed = consumed.KeyedMeasures["product-score"];
        Assert.Same(loadedKeyed, consumed.KeyedMeasureAverages["mean"].KeyedMeasure);
        Assert.Same(loadedKeyed, consumed.KeyedMeasureRanks["rank"].KeyedMeasure);
        Assert.Same(consumed.Measures["measure:sales-amount"], loadedKeyed.SourceMeasure);
        Assert.Same(consumed.Relationships["relationship:sales:product"], loadedKeyed.Relationship);
        var loadedDate = consumed.Relationships[date.Id];
        Assert.Same(consumed.ExplicitFilterPaths["explicit"], loadedDate.ExplicitFilterPath);
        Assert.Same(consumed.ReferentialIntegrityGuarantees["guaranteed"], loadedDate.ReferentialIntegrityGuarantee);
    }
}
