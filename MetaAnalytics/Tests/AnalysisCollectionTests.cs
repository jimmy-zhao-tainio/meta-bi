using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisCollectionTests
{
    private static MeasureReport Project(string script, string definitions = "", string sources = "")
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Checks
            stored {
                domain Station(key Code: Int32, height: Int32)
                role station: Station
                source Log(key id: Int32, origin: Station, quantity: Int64) by station = origin
                {{sources}}
                amount = sum(Log.quantity)
                {{definitions}}
            }
            role point: Station
            input amount: Number
            {{script}}
            """);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        return Assert.Single(AnalysisConversion.Project(source, new ReportBindings([], [])).Reports);
    }

    [Fact]
    public void DiscoveryReadsTheBoundModuleBeforeReportHelpersAreGenerated()
    {
        const string script = """
            twice(measure x) = x + x
            show count(measures()), count(columns(point)), count(functions()), twice(amount) by point
            """;
        static int Read(MeasureReport report, int i) =>
            Assert.IsType<MemberInteger>(Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression).Value;
        var original = Project(script);
        var extended = Project(script, "doubleAmount = amount + amount");
        Assert.Equal(1, Read(original, 0));
        Assert.Equal(2, Read(extended, 0));
        Assert.Equal(2, Read(extended, 1));
        Assert.Equal(1, Read(extended, 2));
    }

    [Fact]
    public void MetadataCanBeReadWithoutInventingAPathForAnUnrelatedMeasure()
    {
        const string extra = "source Overheads(key id: Int32, quantity: Int64)";
        const string global = "cost = sum(Overheads.quantity)";
        Project("show join(m.name for m in measures(), \",\") by point", global, extra);
        Assert.Throws<InvalidOperationException>(() =>
            Project("show sum(m.value for m in measures()) by point", global, extra));
    }

    [Fact]
    public void AnEmptyFunctionInventoryStillHasKnownFields()
    {
        Project("show join(f.name for f in functions(), \",\") by point");
        Assert.Throws<InvalidOperationException>(() =>
            Project("show join(f.typo for f in functions(), \",\") by point"));
    }

    [Theory]
    [InlineData("measure")]
    [InlineData("value")]
    public void AReusableDefinitionCanReturnRowsForAnOuterReduction(string formal)
    {
        var report = Project($$"""
            bounds({{formal}} x) = rows({value: x}, {value: x + x})
            show count(bounds(amount)), mean(r.value for r in bounds(amount)) by point
            """);
        var column = Assert.IsType<ExpressionColumn>(report.Columns[0]);
        Assert.Equal(new MemberInteger(2), column.Expression);
        Assert.IsType<ExpressionColumn>(report.Columns[1]);
    }

    [Fact]
    public void ADependentPopulationCannotReadALaterAxis()
    {
        const string extra = """
            domain Stop(key StopKey: Int32)
            domain Line(key LineKey: Int32)
            role stop: Stop
            role line: Line
            source Routes(key id: Int32, stationId: Station, stopId: Stop, lineId: Line)
                by station = stationId, stop = stopId, line = lineId
            """;
        const string roles = """
            role stop: Stop
            role line: Line
            matches = selected stop where stop.StopKey = line.LineKey

            """;
        Project(roles + "show point.height by point, line, stop in matches", sources: extra);
        Assert.Throws<InvalidOperationException>(() =>
            Project(roles + "show point.height by point, stop in matches, line", sources: extra));
    }

    [Fact]
    public void DisplayIdentityAndOrderAreOwnedByTheRequest()
    {
        var report = Project("show position(displayed(point)) by point");
        int[] requested = [4,2,3];
        var first = report.WithDisplay(requested);
        requested[0] = 9;
        Assert.Equal(new[] {4,2,3}, first.DisplayKeys);
        Assert.Null(report.DisplayKeys);
        Assert.Throws<InvalidOperationException>(() => report.WithDisplay(1,2,1));
    }

    [Theory]
    [InlineData("count(rows({first: amount}, {second: amount}))")]
    [InlineData("count(rows({first: amount}, 12))")]
    [InlineData("sum(r.name for r in measures())")]
    [InlineData("join(c.isKey for c in columns(point), \",\")")]
    [InlineData("observe(find(\"x\", \"y\"))")]
    public void InvalidShapesCannotBecomePlausibleReadings(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => Project($"show {expression} by point"));
    }
}
