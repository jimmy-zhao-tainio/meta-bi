using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class AnalysisAppliedQueryTests
{
    private static readonly Lazy<Meta.Operations.Domain.GenericModel> Contract = new(AnalyticsModels.LoadContract);

    private static MetaAnalyticsModel Travel(string application)
    {
        var script = new AnalyticsScriptService();
        var original = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(original, $$"""
            model Travel
            stored {
                domain Airport(key AirportID: Int32)
                source Flight(key id: Int32, Origin: Int32, Destination: Int32, Passengers: Int64)
                passengers = sum(Flight.Passengers)
            }
            role airport: Airport
            input passengers: Number
            show passengers by airport
            apply airport {{application}}
            """);
        var binding = new MetaAnalyticsWorkspaceBinding();
        var saved = binding.Read(binding.Write(original, Contract.Value));
        var round = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(round, script.ExportCode(saved));
        return binding.Read(binding.Write(round, Contract.Value));
    }

    private static AnalysisData Flights(object? origin = null) => new AnalysisData()
        .Table("Airport","AirportID",[1],[2])
        .Table("Flight","id Origin Destination Passengers airport",[1,origin ?? 1,2,13,55],[2,2,1,10,56]);

    private static void Same(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Travel"), actual.Mdx("Travel"));
    }

    [Fact]
    public void TheSameObservationsCanBeUsedUnderDifferentApplicationsWithoutMutation()
    {
        var input = Flights().At("airport",1);
        var origin = Travel("via Flight.Origin");
        var destination = Travel("via Flight.Destination");
        var independent = Travel("independent");
        var from = AnalysisQuery.Select(origin,input,"passengers");
        var to = AnalysisQuery.Select(destination,input,"passengers");
        Assert.NotEqual(from.Dax(),to.Dax());
        Assert.NotEqual(from.Mdx("Travel"),to.Mdx("Travel"));
        Same(to,AnalysisQuery.Select(origin,input,"passengers[airport via Flight.Destination]"));
        Same(from,AnalysisQuery.Select(origin,input,"passengers"));
        Same(AnalysisQuery.Select(independent,Flights(),"passengers"),
            AnalysisQuery.Select(independent,input,"passengers"));
        Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(independent,input,"passengers[airport via Flight.Origin]"));
    }

    [Fact]
    public void AppliedPathsHaveNoFallbackToAnUnrelatedNamesake()
    {
        var origin = Travel("via Flight.Origin");
        var input = Flights().Table("Extra","id airport n",[4,900,31]).Sum("another","Extra","n");
        var total = AnalysisQuery.Select(origin,input,"another");
        Same(total,AnalysisQuery.Select(origin,input.At("airport",2),"another"));
        Assert.Contains("Flight.Origin", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(origin, Flights(7).Selected("airport",2))).Message);
    }

    [Fact]
    public void AnOccurrenceNumberCannotStandInForTheDeclaredAirportKey()
    {
        var application = Travel("via Flight.Origin");
        var data = new AnalysisData().Table("Airport","ordinal AirportID",[1,2],[2,1])
            .Table("Flight","id Origin Destination Passengers",[1,1,2,13],[2,2,1,10]);
        Assert.Contains("AirportID", Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(application, data)).Message);
    }

    [Fact]
    public void AnUnresolvedApplicationCannotBeCompletedByAnIncidentalHostBinding()
    {
        var model = Travel("unresolved");
        foreach (var data in new[] { Flights(), Flights().Role("airport","Airport").Link("Flight","airport","Origin") })
            Assert.Contains("airport",Assert.Throws<InvalidOperationException>(() =>
                AnalysisQuery.Select(model,data,"passengers")).Message);
    }

    [Fact]
    public void AnAppliedRoleAndAModeledSumCannotBeReboundByTheCaller()
    {
        var model = Travel("via Flight.Origin");
        foreach (var input in new[]
        {
            Flights().Role("airport","Airport"),
            Flights().Independent("airport","Airport"),
            Flights().Link("Flight","airport","Destination"),
            Flights().Sum("passengers","Flight","Destination"),
            Flights().Formula("passengers","42"),
            Flights().Constant("passengers",42),
            Flights().Property("passengers","airport","AirportID")
        }) Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Report(model,input));
        Same(AnalysisQuery.Report(model,Flights()),
            AnalysisQuery.Report(model,Flights().Sum("passengers","Flight","Passengers")));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(null)]
    public void UnknownMembersSurviveReloadAndBelongOnlyToTheirOwnRoute(int? key)
    {
        var strict = Travel("via Flight.Origin");
        var unknown = Travel("via Flight.Origin unknown 0");
        AnalysisData Input(int? foreign) => new AnalysisData().Table("Airport","AirportID",[0],[1],[2])
            .Table("Flight","id Origin Destination Passengers",[1,foreign,7,13],[2,2,1,10]);
        var data = Input(key);
        Same(AnalysisQuery.Report(strict,Input(0)),AnalysisQuery.Report(unknown,data));
        Assert.Contains("Flight.Origin",Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(strict,data)).Message);
        Assert.Contains("Flight.Destination",Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Select(unknown,data,"passengers[airport via Flight.Destination]")).Message);
        Assert.Contains("unknown member",Assert.Throws<InvalidOperationException>(() =>
            AnalysisQuery.Report(unknown,Flights())).Message);
    }
}
