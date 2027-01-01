using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisPairSetTests
{
    private static readonly ReportBindings Endpoints = new([], [])
    {
        RelatedRoles = [new("destination", "Arrival")],
        Facts = [new("journeys", "Trips"), new("orders", "Bookings")]
    };

    private static InMemoryWorkspace Network(string analysis)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Network
            stored {
                domain Port(key id: Int32)
                domain Arrival(key id: Int32)
                role departure: Port
                role arrival: Arrival
                source Trips(key id: Int32, a: Port, b: Arrival) by departure = a, arrival = b
                source Bookings(key id: Int32, a: Port, b: Arrival, amount: Int64) by departure = a, arrival = b
                revenue = sum(Bookings.amount)
                bookingsCount = count(Bookings.id)
                unitPrice = revenue / bookingsCount
            }
            role origin: Port
            role destination: Port
            input journeys: Trips
            input orders: Bookings
            input revenue: Number
            served = distinct (origin, destination) in journeys
            {{analysis}}
            """);
        return new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
    }

    [Fact]
    public void RatiosOfRequestAndPairCountsRemainDistinctAfterSelection()
    {
        var source = Network("""
            perBooking = unitPrice[served]
            perRoute = revenue[served] / count(served)
            difference = perBooking - perRoute
            """);
        var projection = AnalysisConversion.Project(source, Endpoints, [new("difference")]);
        var column = Assert.IsType<ExpressionColumn>(Assert.Single(Assert.Single(projection.Reports).Columns));
        var difference = Assert.IsType<MemberArithmetic>(column.Expression);
        Assert.Equal(MemberOperator.Subtract, difference.Operator);
        var perBooking = Assert.IsType<MemberRatio>(difference.Left);
        var perRoute = Assert.IsType<MemberRatio>(difference.Right);
        Assert.Equal(perBooking.Numerator, perRoute.Numerator);
        Assert.NotEqual(perBooking.Denominator, perRoute.Denominator);
    }

    [Fact]
    public void SetParametersCarryAnOrderedPairThroughNestedCalls()
    {
        var source = Network("""
            common(set a, set b) = a intersect b
            readAt(measure m, set routes) = m[routes]
            booked = distinct (origin, destination) in orders
            direct = revenue[served intersect booked]
            nested = readAt(revenue, common(served, booked))
            """);
        var projection = AnalysisConversion.Project(source, Endpoints, [new("direct"), new("nested")]);
        var columns = Assert.Single(projection.Reports).Columns;
        var direct = Assert.IsType<SetMeasureColumn>(columns[0]);
        Assert.IsType<PairIntersection>(direct.Set);
        Assert.Equal(direct with { Label = "nested" }, Assert.IsType<SetMeasureColumn>(columns[1]));
    }

    [Fact]
    public void CombinationsKeepBothKeysAndIndependentOccurrenceMeasures()
    {
        var source = Network("""
            booked = distinct (origin, destination) in orders
            exclusive = (served union booked) except (served intersect booked)
            offDiagonal = exclusive where destination != origin
            amount = revenue[offDiagonal]
            """);
        var projection = AnalysisConversion.Project(source, Endpoints, [new("offDiagonal", Count: true), new("amount")]);
        var report = Assert.Single(projection.Reports);
        var set = Assert.IsType<MatchingPairs>(Assert.IsType<CardinalityColumn>(report.Columns[0]).Set);
        var amount = Assert.IsType<SetMeasureColumn>(report.Columns[1]);
        Assert.Equal(set, amount.Set);
        var difference = Assert.IsType<PairDifference>(set.Source);
        var either = Assert.IsType<PairUnion>(difference.Left);
        var both = Assert.IsType<PairIntersection>(difference.Right);
        Assert.Equal(either.Left, both.Left);
        Assert.Equal(either.Right, both.Right);
        var served = Assert.IsType<ObservedPairs>(both.Left);
        var booked = Assert.IsType<ObservedPairs>(both.Right);
        Assert.Equal(served.Axes, booked.Axes);
        Assert.Equal(new CoordinateTest(served.Axes.RightKeyId, served.Axes.LeftKeyId, false), set.Test);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        string Owner(string id)
        {
            // Script counts add zero to a raw count so an empty cell has zero occurrences.
            var raw = model.MeasureArithmeticList.Single(a => a.Measure.Id == id).LeftMeasure;
            Assert.Contains(model.CountAggregateFunctionList, c => c.AggregateFunction == raw.AggregateFunction);
            Assert.Equal("true", raw.SourceAttribute?.IsKey);
            return raw.Table.Name;
        }
        Assert.Equal("Trips", Owner(served.OccurrencesId));
        Assert.Equal("Bookings", Owner(booked.OccurrencesId));
        Assert.NotEqual(amount.MeasureId, booked.OccurrencesId);
    }

    [Theory]
    [InlineData("union", "destination cross origin")]
    [InlineData("intersect", "destination cross origin")]
    [InlineData("union", "origin cross stopover")]
    [InlineData("intersect", "stopover cross destination")]
    [InlineData("union", "origin")]
    [InlineData("intersect", "origin")]
    public void ACombinationRequiresTheSameOrderedPairOfRoles(string operation, string other)
    {
        var source = Network($"""
            role stopover: Port
            combined = served {operation} ({other})
            """);
        var bindings = Endpoints with { IndependentRoles = [new("stopover", "Stop")] };
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, bindings, [new("combined", Count: true)]));
        Assert.Contains("same roles in the same order", error.Message);
    }
}
