using MetaAnalytics;
using MetaAnalytics.Script;
using MetaConvert.AnalyticsToMultiDimensional;

namespace MetaMultiDimensional.Tests;

public sealed class DisplayReportTests
{
    [Fact]
    public void RecheckTheAxisAfterCopyingADisplayBoundReport()
    {
        var report = new MeasureReport("Trace", "point", "id", []).WithDisplay(4, 2, 1);
        var restricted = report with { SelectedKeys = [4, 1] };
        var error = Assert.Throws<InvalidOperationException>(() =>
            CubeReport.Write(MetaMultiDimensionalModel.CreateEmpty(), restricted));
        Assert.Contains("single unrestricted row axis", error.Message);
    }

    [Fact]
    public void OffScreenPeersHaveNoRelativeOriginButCanReadAbsoluteWindows()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(source, """
            module Trace
            domain Station(key StationKey: Int32)
            role point: Station
            source Observations(key id: Int32, origin: Station) by point = origin
            readings = count(Observations.id)
            """);
        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        var key = source.AttributeList.Single(a => a.Name == "StationKey").Id;
        string Query(OrderedWindowReading reading)
        {
            var total = new SetReading(new AllMembers(key), SetOperation.Sum, reading);
            var report = new MeasureReport("Trace", "point", key, [new ExpressionColumn("total", total)]);
            return CubeReport.Write(target, report.WithDisplay(4, 2, 1));
        }

        var position = new OrderedWindowReading(key, null, [], 0, 0, true, WindowReduction.Position) { Displayed = true };
        var window = position with { Start = -1, End = 1, Reduction = WindowReduction.Count };
        Assert.Contains(" > 0, Rank(", Query(position));
        Assert.Contains(" > 0, Count(Except(", Query(window));
        Assert.DoesNotContain("IIF(Rank(", Query(window with { Relative = false, Start = 1 }));
    }
}
