using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisPredictionTests
{
    private static AnalysisProjection Project(string expression, string source = "key owner: Device",
        string answer = "prediction", string type = "Predictor")
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Service
            stored {
                domain Device(key Code: Int32, capacity: Int32)
                role device: Device
                source Operations(key id: Int32, item: Device, units: Int64) by device = item
                source Results({{source}}, value: Int64) by device = owner
                work = sum(Operations.units)
                events = count(Operations.id)
                prediction = sum(Results.value)
                echoed = prediction + prediction
            }
            role device: Device
            input work: Number
            input events: Number
            input echoed: Number
            input model: {{type}}
            estimated = {{expression}}
            show estimated, work - estimated by device
            """);
        var persisted = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        return AnalysisConversion.Project(persisted, new ReportBindings([], [])
        {
            Predictors = [new("model", "device", answer, ["volume", "frequency"])]
        });
    }

    private const string Request = "predict(model, {frequency: events, volume: work})";

    [Fact]
    public void TheFeatureQueryKeepsProviderOrderAndUsesTheBoundIdentity()
    {
        var projection = Project(Request);
        var features = Assert.Single(projection.Reports, r => r.Prediction != null);
        var answers = Assert.Single(projection.Reports, r => r.Prediction == null);
        Assert.Equal(answers.KeyAttributeId, features.KeyAttributeId);
        Assert.Equal(new[] { "volume", "frequency" }, features.Columns.Select(c => c.Label));
        Assert.Equal("Results", features.Prediction!.Table);
        Assert.Equal("owner", features.Prediction.KeyColumn);
        Assert.Equal("value", features.Prediction.ValueColumn);
    }

    [Theory]
    [InlineData("predict(model, {frequency: events})")]
    [InlineData("predict(model, {frequency: events, units: work})")]
    [InlineData("predict(model, {frequency: events, volume: echoed})")]
    [InlineData("predict(model, {frequency: events, volume: \"unknown\"})")]
    [InlineData(Request + " + " + Request)]
    public void RejectsWrongFeaturesFeedbackAndCompetingWrites(string expression) =>
        Assert.Throws<InvalidOperationException>(() => Project(expression));

    [Fact]
    public void TheResponseNeedsOneValuePerRequestedIdentity()
    {
        Assert.Throws<InvalidOperationException>(() => Project(Request, "key id: Int32, owner: Device"));
        Assert.Throws<InvalidOperationException>(() => Project(Request, answer: "echoed"));
        Assert.Throws<InvalidOperationException>(() => Project(Request, type: "Number"));
    }

    [Fact]
    public void MissingValuesRemainDistinctFromAProviderThatDropsOrInventsIdentities()
    {
        var target = new PredictionTarget("model", "Results", "owner", "value", ["a"]);
        FeatureRow[] rows = [new(2, [4]), new(7, [9])];
        var results = target.Score(rows, _ => [new(7, null), new(2, 0)]);
        Assert.Equal(new PredictedValue[] { new(2, 0), new(7, null) }, results);
        Assert.Throws<InvalidOperationException>(() => target.Score(rows, _ => [new(2, 0)]));
        Assert.Throws<InvalidOperationException>(() => target.Score(rows, _ => [new(2, 0), new(3, 0)]));
        Assert.Throws<InvalidOperationException>(() => target.Score(rows, _ => [new(2, 0), new(2, 1)]));
        Assert.Throws<InvalidOperationException>(() =>
            target.Score([rows[0], rows[0]], _ => throw new Exception("Invalid request reached provider.")));
        Assert.Throws<InvalidOperationException>(() =>
            target.Score([new(1, [])], _ => throw new Exception("Invalid request reached provider.")));
    }
}
