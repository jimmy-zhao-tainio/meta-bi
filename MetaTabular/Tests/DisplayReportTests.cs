using MetaAnalytics;
using MetaAnalytics.Script;
using MetaConvert.AnalyticsToTabular;

namespace MetaTabular.Tests;

public sealed class DisplayReportTests
{
    [Fact]
    public void RecheckTheAxisAfterCopyingADisplayBoundReport()
    {
        var report = new MeasureReport("Trace", "point", "id", []).WithDisplay(4, 2, 1);
        var restricted = report with { SelectedKeys = [4, 1] };
        var error = Assert.Throws<InvalidOperationException>(() =>
            TabularReport.Write(MetaTabularModel.CreateEmpty(), restricted));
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
        var target = AnalyticsToTabularConverter.Convert(source);
        var key = source.AttributeList.Single(a => a.Name == "StationKey").Id;
        string Query(OrderedWindowReading reading)
        {
            var total = new SetReading(new AllMembers(key), SetOperation.Sum, reading);
            var report = new MeasureReport("Trace", "point", key, [new ExpressionColumn("total", total)]);
            return TabularReport.Write(target, report.WithDisplay(4, 2, 1));
        }

        var position = new OrderedWindowReading(key, null, [], 0, 0, true, WindowReduction.Position) { Displayed = true };
        var window = position with { Start = -1, End = 1, Reduction = WindowReduction.Count };
        Assert.Contains("IF(ISBLANK(__ByHere), BLANK(), __ByPosition)", Query(position));
        Assert.Contains("IF(ISBLANK(__ByHere), BLANK(), COUNTROWS(__ByWindow) + 0)", Query(window));
        Assert.DoesNotContain("ISBLANK(__ByHere)", Query(window with { Relative = false, Start = 1 }));
    }
}
