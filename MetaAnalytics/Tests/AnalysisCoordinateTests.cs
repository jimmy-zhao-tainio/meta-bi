using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisCoordinateTests
{
    private static readonly ReportBindings Both = new([], [])
    {
        RelatedRoles = [new("finish", "Ending")],
        Facts = [new("entries", "Events")]
    };

    private static InMemoryWorkspace Source(string definitions)
    {
        var script = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            module Trial
            domain Point(key id: Int32, zone: Int32, feed: Int32)
            domain Ending(key id: Int32, zone: Int32)
            role startAt: Point
            role endAt: Ending
            source Events(key eventId: Int32, a: Point, b: Ending, amount: Int64, fee: Int64?, tax: Int64?)
                by startAt = a, endAt = b
            volume = sum(Events.amount)
            """);
        script.ImportCode(model, $"""
            analysis Trial
            role start: Point
            role finish: Point
            input entries: Events
            input volume: Number
            {definitions}
            """);
        return new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
    }

    [Fact]
    public void DetailRequiresAnExposedSubjectAndAllCoordinatesInDeclaredOrder()
    {
        var script = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            module Work
            domain Event(key id: Int32, ref: Int32)
            domain Day(key id: Int32)
            domain Site(key id: Int32)
            role row: Event
            role day: Day
            role site: Site
            source Hours(key eventId: Event, whenId: Day, whereId: Site, effort: Int64)
                by row = eventId, day = whenId, site = whereId
            analysis Work
            role day: Day
            role site: Site
            input events: Hours
            input reference: Number
            duration = sum(events.effort)
            detail duration = { reference, site } for entry in events
            show duration by site, day drill through detail
            show duration by day across site
            """);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var binding = new ReportBindings([new("reference","events","ref")], [])
        {
            Facts = [new("events","Hours")], Members = [new("events","Event")]
        };
        var requests = AnalysisConversion.Project(source, binding).Reports;
        var nested = requests[0];
        Assert.Null(nested.Across);
        Assert.Equal("day", Assert.Single(nested.AdditionalRows).Name);
        var drill = nested.Drill("duration", 7, 42);
        Assert.Equal("events", drill.Axis);
        Assert.IsType<MemberColumn>(drill.Columns[0]);
        var lookup = Assert.IsType<RelatedKeyColumn>(drill.Columns[1]);
        Assert.Equal(nested.KeyAttributeId, lookup.KeyId);
        Assert.Equal(lookup.CountId, drill.DetailRows!.CountId);
        Assert.Equal([7,42], drill.DetailRows.Coordinates.Select(c => c.Key).ToArray());
        Assert.Throws<InvalidOperationException>(() => nested.Drill("duration", 7));
        Assert.Throws<InvalidOperationException>(() => requests[1].Drill("duration", 42, 7));
        Assert.Throws<InvalidOperationException>(() => nested.Drill("effort", 7, 42));
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, binding with { Members = [] }));
    }

    [Fact]
    public void WindowKeepsPartitionOrderAndSignedOffsets()
    {
        var source = Source("""
            input area: Number
            order route = start by volume desc, area asc within finish
            block = route[-1..+3 relative]
            near = sum(volume by start in block)
            next = volume[route + 2]
            delta = next - volume
            """);
        var binding = Both with
        {
            Properties = [new("area","start","zone")],
            InputOrders = [new("start","feed")]
        };
        var request = new MemberRequest("start", ["near", "delta"], "finish");
        var projection = AnalysisConversion.Project(source, binding, members: request);
        var report = Assert.Single(projection.Reports);
        var m = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var total = Assert.IsType<OrderedWindowReading>(Assert.IsType<ExpressionColumn>(report.Columns[0]).Expression);
        Assert.Equal(report.Across!.KeyAttributeId, total.PartitionKeyId);
        Assert.Equal((-1, 3, true, WindowReduction.Sum), (total.Start, total.End, total.Relative, total.Reduction));
        Assert.Equal(new WindowSort(total.MeasureId!, true, true), total.Sorts[0]);
        Assert.Equal(new[] { "zone", "feed" }, total.Sorts.Skip(1).Select(s => m.AttributeList.Single(a => a.Id == s.Id).Name));
        var change = Assert.IsType<MemberArithmetic>(Assert.IsType<ExpressionColumn>(report.Columns[1]).Expression);
        var ahead = Assert.IsType<OrderedWindowReading>(change.Left);
        Assert.Equal((2, 2), (ahead.Start, ahead.End));
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, binding, members: request with { Across = null }));
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, binding with { InputOrders = [] }, members: request));
    }

    [Fact]
    public void NavigationUsesTheDeclaredParentAndCarriesTheTraversalLimit()
    {
        var source = Source("""
            network = hierarchy start under start.zone
            children = descendants(start)
            lineage = ancestors(start)
            others = siblings(start)
            sumInBranch = volume[start: children]
            """);
        var request = new MemberRequest("start", ["children","lineage","others","sumInBranch"])
        {
            Counts = ["children","lineage","others"]
        };
        AnalysisProjection Project(int depth) => AnalysisConversion.Project(source, Both with
        {
            Hierarchies = [new("start", -1, depth)]
        }, members: request);
        Assert.Throws<InvalidOperationException>(() => Project(0));
        var projected = Project(8);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projected.Measures);
        var values = projected.Reports.Single().Columns.Cast<ExpressionColumn>()
            .Select(c => Assert.IsType<FamilyReading>(c.Expression)).ToArray();
        Assert.Equal([Kin.Descendants, Kin.Ancestors, Kin.Siblings, Kin.Descendants], values.Select(v => v.Relation));
        Assert.All(values, v =>
        {
            Assert.Equal((-1, 8), (v.RootMarker, v.MaxDepth));
            Assert.Equal("zone", model.AttributeList.Single(a => a.Id == v.ParentId).Name);
        });
        Assert.All(values.Take(3), v => Assert.Null(v.MeasureId));
        Assert.Equal(model.MeasureList.Single(m => m.Name == "volume").Id, values[3].MeasureId);
    }

    [Fact]
    public void SessionSelectionAndLocalCalendarBelongToTheRequest()
    {
        var source = Source("""
            input context: Session
            localDay = date(context.now, context.timezone)
            show volume by start in context.user.regions
            """);
        var stamp = new DateTimeOffset(2027, 1, 1, 0, 15, 0, TimeSpan.Zero);
        var user = new SessionBinding("context", stamp, "en", "USD", "start", [5, 5, 2]);
        AnalysisProjection Request(SessionBinding session) => AnalysisConversion.Project(source,
            Both with { Session = session }, summary: [new("localDay")]);
        var original = Request(user);
        var other = Request(user with { Now = stamp.ToOffset(TimeSpan.FromHours(-1)), Regions = [] });
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original.Measures, other.Measures));
        Assert.Equal([5,2], original.Reports.Single(r => r.Rows != null).SelectedKeys);
        Assert.Empty(other.Reports.Single(r => r.Rows != null).SelectedKeys!);
        MemberExpression Day(AnalysisProjection projection) => Assert.IsType<ExpressionColumn>(
            projection.Reports.Single(r => r.Rows == null).Columns.Single()).Expression;
        Assert.Equal(new MemberDate(new(2027, 1, 1)), Day(original));
        Assert.Equal(new MemberDate(new(2026, 12, 31)), Day(other));
        Assert.Throws<InvalidOperationException>(() => Request(user with { RegionRole = "finish" }));
    }

    [Fact]
    public void QualifiedMeasuresAndMemberKeysBindIndependently()
    {
        var source = Source("""
            input supply: Model
            input baseline: Point
            change = original(volume) - supply.amount[finish: baseline]
            """);
        var binding = Both with
        {
            ModelMeasures = [new("supply","amount","volume")],
            Keys = [new("baseline","finish",41)]
        };
        AnalysisProjection Project(ReportBindings b) => AnalysisConversion.Project(source, b, summary: [new("change")]);
        var report = Assert.Single(Project(binding).Reports);
        var change = Assert.IsType<MemberArithmetic>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var fixedValue = Assert.IsType<FixedMemberReading>(change.Right);
        Assert.Equal(41, fixedValue.Key);
        Assert.Equal(Assert.IsType<MemberReading>(change.Left).MeasureId, fixedValue.MeasureId);
        Assert.Throws<InvalidOperationException>(() => Project(binding with { Keys = [new("baseline","start",41)] }));
        Assert.Throws<InvalidOperationException>(() => Project(binding with { ModelMeasures = [new("supply","amount","absent")] }));
    }

    [Fact]
    public void CalendarShiftRetainsTheMatchingTuple()
    {
        var source = Source("""
            input periods: Calendar
            input first: Number
            input second: Number
            earlier = toDate(periods.Month) shifted -2 periods.Year matching first, second
            comparison = volume[start: earlier]
            """);
        var binding = Both with
        {
            Properties = [new("first","start","feed"),new("second","start","zone")],
            CalendarLevels = [new("periods","Month","start","zone"),new("periods","Year","start","feed")]
        };
        AnalysisProjection Project(ReportBindings b) => AnalysisConversion.Project(source, b, members: new("start", ["comparison"]));
        var report = Assert.Single(Project(binding).Reports);
        var reading = Assert.IsType<ToDateReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        Assert.Equal(-2, reading.Shift!.Offset);
        Assert.Equal(new[] { reading.Shift.LevelId, reading.PeriodId }, reading.Shift.MatchIds);
        Assert.Throws<InvalidOperationException>(() => Project(binding with
        {
            Properties = [new("first","start","feed"),new("second","finish","zone")]
        }));
    }

    [Fact]
    public void RequestedRatiosKeepDistinctScopesOnTheSameMeasure()
    {
        var source = Source("""
            chosen = volume[start: selected]
            whole = volume[start: all]
            oneShare = volume / chosen
            otherShare = volume / whole
            """);
        var projection = AnalysisConversion.Project(source, Both,
            members: new("start", ["oneShare", "otherShare"]));
        var report = Assert.Single(projection.Reports);
        var ratios = report.Columns.Select(c => Assert.IsType<MemberRatio>(Assert.IsType<ExpressionColumn>(c).Expression)).ToArray();
        var current = Assert.IsType<MemberReading>(ratios[0].Numerator);
        Assert.Equal(MemberScope.Current, current.Scope);
        Assert.Equal(current, ratios[1].Numerator);
        Assert.Equal(current with { Scope = MemberScope.Selection }, ratios[0].Denominator);
        Assert.Equal(current with { Scope = MemberScope.EntireDomain }, ratios[1].Denominator);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, Both,
            members: new("finish", ["oneShare", "otherShare"])));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData(" with ties", true)]
    public void OnlyAnExplicitTiePolicyExtendsTheCut(string clause, bool withTies)
    {
        var source = Source($$"""
            detail = { total: sum(entries.amount) }
            leaders = top 2 start by detail.total{{clause}}
            show detail by start in leaders
            """);
        var bound = Both with { InputOrders = [new("start", "feed")] };
        var projection = AnalysisConversion.Project(source, bound);
        var report = Assert.Single(projection.Reports);
        var field = Assert.IsType<MeasureColumn>(Assert.Single(report.Columns));
        Assert.Equal("detail.total", field.Label);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var position = model.AttributeList.Single(a => a.Table.Name == "Point" && a.Name == "feed");
        Assert.Equal(new ReportRanking(report.KeyAttributeId, field.MeasureId, 2, withTies ? null : position.Id), report.RestrictRows);
        if (withTies)
            Assert.Equal(report.RestrictRows, Assert.Single(AnalysisConversion.Project(source, Both).Reports).RestrictRows);
        else
            Assert.Contains("declared input order", Assert.Throws<InvalidOperationException>(
                () => AnalysisConversion.Project(source, Both)).Message);
    }

    [Fact]
    public void InputOrderMustResolveOnceOnTheBoundRole()
    {
        var source = Source("""
            leaders = top 2 start by volume
            show volume by start in leaders
            """);
        void Reject(params RoleOrderBinding[] orders) =>
            Assert.Contains("input order", Assert.Throws<InvalidOperationException>(
                () => AnalysisConversion.Project(source, Both with { InputOrders = orders })).Message);
        Reject(new RoleOrderBinding("finish", "id"));
        Reject(new RoleOrderBinding("start", "missing"));
        Reject(new("start", "id"), new("start", "feed"));
    }

    [Fact]
    public void MissingGuardOnlyProvesTheTestedColumnInItsCompleteBranch()
    {
        var source = Source("net = if any missing entries.fee then missing else sum(entries.fee)");
        var projection = AnalysisConversion.Project(source, Both, [new("net")]);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var choice = Assert.Single(model.ConditionalMeasureList);
        Assert.Equal("fee", choice.WhenTrue.SourceAttribute!.Name);
        Assert.Null(choice.WhenFalse);
        Assert.Same(choice.MeasureComparison!.ComparisonOperator, Assert.Single(model.NumericEqualityList).ComparisonOperator);
        foreach (var definition in new[]
        {
            "net = if any missing entries.fee then missing else sum(entries.tax)",
            "net = if any missing entries.fee then sum(entries.fee) else missing",
            "ok = if any missing entries.fee then missing else sum(entries.fee)\nnet = sum(entries.fee)"
        })
            Assert.Throws<InvalidOperationException>(() =>
                AnalysisConversion.Project(Source(definition), Both, [new("net")]));
    }

    [Fact]
    public void AReusableWindowRequiresItsOwnAxisAndPartitionAtEveryUse()
    {
        const string definitions = """
            order route = start by volume desc within finish
            doubleIt(measure x) = x + x
            readings = { gap: doubleIt(volume - volume[route - 1]) }
            """;
        var binding = Both with { InputOrders = [new("start", "feed")] };
        var good = Source(definitions + "\nshow readings by start across finish");
        var report = Assert.Single(AnalysisConversion.Project(good, binding).Reports);
        var field = Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns));
        Assert.Equal("readings.gap", field.Label);
        var sum = Assert.IsType<MemberArithmetic>(field.Expression);
        var gap = Assert.IsType<MemberArithmetic>(sum.Left);
        var predecessor = Assert.IsType<OrderedWindowReading>(gap.Right);
        Assert.Equal(report.Rows!.KeyAttributeId, predecessor.KeyId);
        Assert.Equal(report.Across!.KeyAttributeId, predecessor.PartitionKeyId);
        Assert.Equal(-1, predecessor.Start);

        var wrong = Source(definitions + "\nshow readings by start across finish\nshow readings by start");
        Assert.Contains("Ending", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(wrong, binding)).Message);
        Assert.Contains("axis", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(Source(definitions), binding, [new("readings.gap")])).Message);
    }

    [Fact]
    public void ReusingAGapInsideANeighbourhoodPreservesBothOrders()
    {
        var source = Source("""
            order route = start by volume desc within finish
            span = route[-1..+1 relative]
            gap = volume - volume[route - 1]
            series(set peers, measure x) = x by start in peers
            typical = mean(series(span, gap))
            show typical by start across finish
            """);
        var binding = Both with { InputOrders = [new("start", "feed")] };
        var report = Assert.Single(AnalysisConversion.Project(source, binding).Reports);
        var field = Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns));
        var neighbourhood = Assert.IsType<OrderedWindowReading>(field.Expression);
        Assert.Equal(WindowReduction.Mean, neighbourhood.Reduction);
        Assert.Equal((-1, 1), (neighbourhood.Start, neighbourhood.End));
        var gap = Assert.IsType<MemberArithmetic>(neighbourhood.Operand);
        var prior = Assert.IsType<OrderedWindowReading>(gap.Right);
        Assert.Equal((-1, -1), (prior.Start, prior.End));
        Assert.Equal(neighbourhood.PartitionKeyId, prior.PartitionKeyId);
        Assert.Equal(neighbourhood.KeyId, prior.KeyId);
    }

    [Fact]
    public void IterationSuppliesTheOrderedRoleButNeverItsPartition()
    {
        const string definitions = """
            order route = start by volume desc within finish
            gap = volume - volume[route - 1]
            allGaps = gap by start
            typical = mean(allGaps)
            total = sum(gap by start)
            """;
        var binding = Both with { InputOrders = [new("start", "feed")] };
        var report = Assert.Single(AnalysisConversion.Project(
            Source(definitions + "\nshow typical, total by finish"), binding).Reports);
        Assert.Equal(2, report.Columns.Count);
        foreach (var column in report.Columns)
        {
            var reduction = Assert.IsType<SetReading>(Assert.IsType<ExpressionColumn>(column).Expression);
            var gap = Assert.IsType<MemberArithmetic>(reduction.Operand);
            var previous = Assert.IsType<OrderedWindowReading>(gap.Right);
            Assert.Equal(reduction.Source.KeyId, previous.KeyId);
            Assert.Equal(report.Rows!.KeyAttributeId, previous.PartitionKeyId);
        }
        Assert.Contains("Ending", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(Source(definitions), binding, [new("typical"), new("total")])).Message);
    }

    [Fact]
    public void SetArgumentsRetainTheBoundDimensionEvenForTwoRolesWithTheSameKeyType()
    {
        var binding = Both with { Members = [new("points","Point")] };
        var source = Source("""
            input points: Points
            typical(set group, measure m) = mean(m by start in group)
            answer = typical(points, volume)
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, binding, [new("answer")]).Reports);
        var expr = Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns));
        var reduction = Assert.IsType<SetReading>(expr.Expression);
        Assert.Equal(SetOperation.Mean, reduction.Operation);
        Assert.IsType<DomainMembers>(reduction.Source);

        var incompatible = Source("""
            input points: Points
            typical(set group, measure m) = mean(m by finish in group)
            answer = typical(points, volume)
            """);
        Assert.Contains("finish", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(incompatible, binding, [new("answer")])).Message);
    }

    [Fact]
    public void TheInputPositionBreaksTiesAfterAllAuthoredOrderKeys()
    {
        var source = Source("""
            input points: Points
            input area: Number
            path = points ordered by area desc
            third = path[3].id
            repeated = path where occurrence(area) > 2
            """);
        var settings = Both with
        {
            Members = [new("points", "Point")],
            Properties = [new("area","points","zone")]
        };
        SummaryItem[] request = [new("third"), new("repeated", Count: true)];
        Assert.Contains("declared input order", Assert.Throws<InvalidOperationException>(
            () => AnalysisConversion.Project(source, settings, request)).Message);
        var projection = AnalysisConversion.Project(source,
            settings with { InputOrders = [new("points", "feed")] }, request);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        var fields = Assert.Single(projection.Reports).Columns;
        var pick = Assert.IsType<PositionColumn>(fields[0]);
        var repeats = Assert.IsType<LaterOccurrences>(Assert.IsType<MemberCountColumn>(fields[1]).Source);
        string Id(string field) => model.AttributeList.Single(a => a.Table.Name == "Point" && a.Name == field).Id;
        Assert.Equal(3, pick.Index);
        Assert.Equal(Id("id"), pick.AttributeId);
        Assert.Equal(new MemberSort[] { new(Id("zone"), true), new(Id("feed"), false) }, pick.Sequence.Keys);
        Assert.Equal(pick.Sequence, repeats.Sequence);
        Assert.Equal(Id("zone"), repeats.GroupId);
        Assert.Equal(2, repeats.Skip);
    }

    [Fact]
    public void IterationRequiresARealIdentityEvenWhenTwoGroupingKeysAreAvailable()
    {
        var source = Source("""
            total = sum(e.amount * e.amount for e in entries)
            """);
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, Both, [new("total")]));
        Assert.Contains("row identity", error.Message);
    }

    [Theory]
    [InlineData("first known", false)]
    [InlineData("last known", true)]
    public void PositionIsIndependentOfTheMeasureAndKey(string direction, bool last)
    {
        var source = Source($"""
            reading = volume over start {direction}
            """);
        Assert.Contains("declared input order", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, Both, [new("reading")])).Message);
        var projection = AnalysisConversion.Project(source,
            Both with { InputOrders = [new("start", "feed")] }, [new("reading")]);
        var column = Assert.IsType<OrderedMeasureColumn>(Assert.Single(Assert.Single(projection.Reports).Columns));
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.Equal(last, column.Last);
        Assert.Equal("feed", model.AttributeList.Single(a => a.Id == column.OrderAttributeId).Name);
        Assert.Equal("id", model.AttributeList.Single(a => a.Id == column.KeyAttributeId).Name);
        Assert.Equal("volume", model.MeasureList.Single(m => m.Id == column.MeasureId).Name);
    }

    [Fact]
    public void AForeignKeyCannotServeAsTheOrdersOwnRowIdentity()
    {
        var source = Source("""
            input group: Number
            first = entries where group > 0
            """);
        var settings = Both with
        {
            Members = [new("entries","Point")],
            Properties = [new("group","entries","zone")]
        };
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, settings, members: new("entries", ["first"])));
        Assert.Contains("row identity", error.Message);
    }

    [Fact]
    public void RepeatedDifferenceRetainsTheOrderedKeysAndTheFactOfOccurrence()
    {
        var source = Source("""
            addresses = start cross finish where finish != start
            used = distinct (start, finish) in entries
            remaining = addresses except used
            present = addresses except remaining
            amount = volume[present]
            """);
        var saved = source.Clone();
        var projection = AnalysisConversion.Project(source, Both, [new("present", Count: true), new("amount")]);
        var report = Assert.Single(projection.Reports);
        Assert.Null(report.Rows);
        var set = Assert.IsType<CardinalityColumn>(report.Columns[0]).Set;
        Assert.Equal(set, Assert.IsType<SetMeasureColumn>(report.Columns[1]).Set);
        var outer = Assert.IsType<PairDifference>(set);
        var inner = Assert.IsType<PairDifference>(outer.Right);
        var used = Assert.IsType<ObservedPairs>(inner.Right);
        Assert.Equal(outer.Axes, used.Axes);
        Assert.NotEqual(used.Axes.LeftKeyId, used.Axes.RightKeyId);
        Assert.NotEqual(used.OccurrencesId, Assert.IsType<SetMeasureColumn>(report.Columns[1]).MeasureId);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(saved, source));
    }

    [Fact]
    public void ACellPredicateLeavesItsNeighboursAndTheProductIntact()
    {
        var source = Source("""
            different = volume where finish.zone != start.zone
            show volume, different by start across finish
            """);
        var projection = AnalysisConversion.Project(source, Both);
        var report = Assert.Single(projection.Reports);
        var normal = Assert.IsType<MeasureColumn>(report.Columns[0]);
        var restricted = Assert.IsType<ConditionalColumn>(report.Columns[1]);
        Assert.Equal(normal.MeasureId, restricted.MeasureId);
        Assert.Null(report.RestrictRows);
        Assert.False(restricted.Test.Equal);
        var target = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        string Owner(string id) => target.AttributeList.Single(a => a.Id == id).Table.Name;
        Assert.Equal("Point", Owner(report.KeyAttributeId));
        Assert.Equal("Ending", Owner(report.Across!.KeyAttributeId));
        Assert.Equal("Ending", Owner(restricted.Test.LeftAttributeId));
        Assert.Equal("Point", Owner(restricted.Test.RightAttributeId));
    }

    [Fact]
    public void RejectSetSubtractionWithTransposedRoleKeys()
    {
        var source = Source("""
            addresses = start cross finish
            used = distinct (finish, start) in entries
            remaining = addresses except used
            """);
        var e = Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, Both, [new("remaining", Count: true)]));
        Assert.Contains("same order", e.Message);
    }

    [Fact]
    public void ADisconnectedCoordinateCannotStandInForAFactRelationship()
    {
        var source = Source("""
            used = distinct (start, finish) in entries
            """);
        var disconnected = Both with { RelatedRoles = [], IndependentRoles = [new("finish", "Replica")] };
        Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, disconnected, [new("used", Count: true)]));
    }

    [Fact]
    public void ARouteRequiresAnExplicitPathEvenWhenTheNameMatchesAColumn()
    {
        var source = Source("""
            routed = volume[start via entries.b]
            show routed by start
            """);
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(source, Both));
        var settings = Both with { Routes = [new("start", "entries", "b", "b")] };
        var projection = AnalysisConversion.Project(source, settings);
        var report = Assert.Single(projection.Reports);
        var routed = Assert.IsType<RoutedColumn>(Assert.Single(report.Columns));
        Assert.True(routed.ReplaceRow);
        var target = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.Equal("Ending", target.AttributeList.Single(a => a.Id == routed.TargetKeyId).Table.Name);
    }
}
