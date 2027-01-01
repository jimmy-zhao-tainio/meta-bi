using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisCoordinateTests
{
    [Theory]
    [InlineData("echo(value x) = x", "echo(\"north\")")]
    [InlineData("label(value x) = \"north\"", "label(volume)")]
    public void ValueParametersCannotProduceTextThroughNumericBindings(string definition, string call)
    {
        var source = Source($"{definition}\nanswer = {call}\nshow answer by start");
        Assert.Contains("value parameter", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, Both)).Message);
    }

    [Fact]
    public void ValueArgumentsBindAtTheCallEvenWhenAnotherFunctionChangesTheSameRole()
    {
        var source = Source("""
            compare(value origin, value next) = next - origin
            visit(value origin) = sum(compare(next: volume, origin: origin) by selected start)
            answer = visit(volume)
            show answer by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        var origin = Assert.IsType<LetValue>(Assert.IsType<ExpressionColumn>(report.Columns[0]).Expression);
        var visit = Assert.IsType<SetReading>(origin.Body);
        var inner = Assert.IsType<LetValue>(visit.Operand);
        var forwarded = Assert.IsType<LetValue>(inner.Body);
        Assert.Same(origin.Slot, Assert.IsType<LocalValue>(forwarded.Argument).Slot);
        Assert.NotSame(origin.Slot, forwarded.Slot);
        var difference = Assert.IsType<MemberArithmetic>(forwarded.Body);
        Assert.Same(inner.Slot, Assert.IsType<LocalValue>(difference.Left).Slot);
        Assert.Same(forwarded.Slot, Assert.IsType<LocalValue>(difference.Right).Slot);
    }

    [Fact]
    public void CapturedSetsRetainTheRoleEvenWhenKeysHaveIdenticalTypes()
    {
        var source = Source("""
            amount(value members) = volume[finish: members]
            show amount(current(start)) by start across finish
            """);
        Assert.Contains("Wrong role", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(source, Both)).Message);
    }

    [Fact]
    public void PlaceDependsOnlyOnTheDeclaredKeysWhilePositionsAndVisitsRequireFeedOrder()
    {
        var source = Source("""
            order field = start by volume desc within finish
            ranked = place(field)
            ordinal = position(field)
            leader = volume[at(field, 1)]
            priorRank = ranked[field - 1]
            """);
        MeasureReport Alone(string expression) =>
            Assert.Single(AnalysisConversion.Project(Source($"order field = start by volume desc within finish\nanswer = {expression}"),
                Both, members: new MemberRequest("start", ["answer"], "finish")).Reports);
        static OrderedWindowReading Reading(MeasureReport report, int i) =>
            Assert.IsType<OrderedWindowReading>(Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression);
        Assert.Single(Reading(Alone("place(field)"), 0).Sorts);
        Assert.Contains("input order", Assert.Throws<InvalidOperationException>(() => Alone("position(field)")).Message);
        Assert.Contains("input order", Assert.Throws<InvalidOperationException>(() => Alone("volume[at(field,1)]")).Message);
        var report = Assert.Single(AnalysisConversion.Project(source, Both with { InputOrders = [new("start", "feed")] },
            members: new MemberRequest("start", ["ranked", "ordinal", "leader", "priorRank"], "finish")).Reports);
        Assert.Single(Reading(report, 0).Sorts);
        Assert.Equal(2, Reading(report, 1).Sorts.Count);
        Assert.False(Reading(report, 2).Relative);
        Assert.Equal(1, Reading(report, 2).Start);
        Assert.Single(Assert.IsType<OrderedWindowReading>(Reading(report, 3).Operand).Sorts);
    }

    [Fact]
    public void AbsoluteSlotsSupplyTheirOwnMemberAndKeepThePartition()
    {
        var binding = Both with { InputOrders = [new("start", "feed")] };
        MeasureReport Read(string term, string axis = "finish") => Assert.Single(AnalysisConversion.Project(
            Source($"order field = start by volume desc within finish\nanswer = {term}\nshow answer by {axis}"), binding).Reports);
        Assert.Single(Read("place(field)[at(field, 3)]").Columns);
        Assert.Contains("axis", Assert.Throws<InvalidOperationException>(() => Read("volume[field - 1]")).Message);
        Assert.Contains("axis", Assert.Throws<InvalidOperationException>(() => Read("volume[at(field, 1)]", "start")).Message);
        Assert.Contains("positive", Assert.Throws<InvalidOperationException>(() => Read("volume[at(field, 0)]")).Message);
    }

    [Fact]
    public void GroupingIsAnObservationOfTheDisplayWhileABranchStillNeedsItsCoordinates()
    {
        var source = Source("""
            atEnd = grouped(finish)
            shown = if atEnd then volume else 0
            show shown by start
            show shown by start across finish
            """);
        var reports = AnalysisConversion.Project(source, Both).Reports;
        Assert.Equal(2, reports.Count);
        foreach (var report in reports)
        {
            var column = Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns));
            Assert.IsType<GroupedRole>(Assert.IsType<MemberChoice>(column.Expression).Test);
        }
        var invalid = Source("""
            order route = start by volume desc within finish
            test = if grouped(finish) then place(route) else 0
            show test by start
            """);
        Assert.Contains("axis", Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(invalid, Both)).Message);
    }

    [Fact]
    public void DirectRoleFiltersAndFiltersReachingTheFactRemainDistinctFromGrouping()
    {
        var source = Source("""
            fromStart = if filtered(start) then 1 else 0
            fromEnd = if filtered(finish) then 1 else 0
            onEvents = if filtered(entries) then 1 else 0
            displayed = if grouped(start) then 1 else 0
            show fromStart, fromEnd, onEvents, displayed by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        MemberExpression Test(int i) =>
            Assert.IsType<MemberChoice>(Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression).Test;

        // Events has a direct relationship to each endpoint, even with only start displayed.
        Assert.NotEqual(Test(0), Test(1));
        Assert.NotEqual(Test(0), Test(2));
        Assert.NotEqual(Test(1), Test(2));
        Assert.NotEqual(Test(0), Test(3));
    }

    [Fact]
    public void AMeasureOrDimensionInputDoesNotSupplyAFactFilter()
    {
        var binding = Both with { Members = [new("points", "Point")] };
        AnalysisProjection Project(string input) => AnalysisConversion.Project(Source($"""
            input points: Points
            restricted = if filtered({input}) then 1 else 0
            show restricted by start
            """), binding);
        Assert.Single(Project("entries").Reports);
        Assert.Throws<InvalidOperationException>(() => Project("volume"));
        Assert.Throws<InvalidOperationException>(() => Project("points"));
    }

    [Theory]
    [InlineData("filtered()")]
    [InlineData("filtered(start, finish)")]
    public void FilterObservationRequiresExactlyOneSubjectAtImport(string expression)
    {
        var error = Assert.Throws<InvalidOperationException>(() => Source($"restricted = {expression}"));
        Assert.Contains("number of arguments", error.Message);
    }

    [Fact]
    public void AuthoredFilteredFunctionKeepsItsMeasureArgumentAndResult()
    {
        var source = Source("""
            filtered(measure x) = x
            reading = filtered(volume)
            show volume, reading by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        var original = Assert.IsType<MeasureColumn>(report.Columns[0]);
        var result = Assert.IsType<MeasureColumn>(report.Columns[1]);
        Assert.Equal(original.MeasureId, result.MeasureId);
    }

    [Fact]
    public void CurrentMembersUseTheIncomingSelectionForRowsAndTheActiveCoordinateForCells()
    {
        var source = Source("""
            leaders = top 2 start by volume with ties
            eligible = current(start) intersect leaders
            here = one(current(start))
            chosen = here[start: leaders]
            restored = here[start: selected][start: leaders]
            unrestricted = here[start: all]
            show here, chosen, restored, unrestricted, count(eligible) by start in eligible
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        SetReading Read(int i) => Assert.IsType<SetReading>(Assert.IsType<ExpressionColumn>(report.Columns[i]).Expression);
        var rows = Assert.IsType<MemberIntersection>(report.RestrictRows);
        Assert.False(rows.ReadsCurrent);
        Assert.Equal(new SelectedMembers(report.KeyAttributeId), rows.Left);
        var rank = Assert.IsType<ReportRanking>(rows.Right);

        Assert.Equal(SetOperation.One, Read(0).Operation);
        Assert.Equal(new CurrentMembers(report.KeyAttributeId), Read(0).Source);
        Assert.Equal(rank, Read(1).Source);
        Assert.Equal(rows.Left, Read(2).Source);
        Assert.Equal(new AllMembers(report.KeyAttributeId), Read(3).Source);
        var cell = Assert.IsType<MemberIntersection>(Read(4).Source);
        Assert.True(cell.ReadsCurrent);
        Assert.Equal(Read(0).Source, cell.Left);
        Assert.Equal(rank, cell.Right);
    }

    [Fact]
    public void IterationSuppliesItsOwnCurrentMemberWhileGroupingStaysWithTheReport()
    {
        var source = Source("""
            local = if grouped(start) then 0 else one(current(start))
            leaders = top 2 start by volume with ties
            total = sum(local by selected start)
            show total[start: leaders] by finish
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        var total = Assert.IsType<SetReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var selected = Assert.IsType<SelectedMembers>(total.Source);
        Assert.NotEqual(report.KeyAttributeId, selected.KeyId);
        var local = Assert.IsType<MemberChoice>(total.Operand);
        Assert.Equal(new GroupedRole(selected.KeyId), local.Test);
        Assert.Equal(new CurrentMembers(selected.KeyId), Assert.IsType<SetReading>(local.No).Source);
    }

    [Fact]
    public void TheCurrentSetAndTheMeasureUseOneChoiceAcrossAVisit()
    {
        var source = Source("""
            best = top 1 finish by volume with ties
            identity = one(current(finish))
            fixedKeys = sum((volume + identity) by selected start)[finish: best]
            localKeys = sum(identity[finish: best] by selected start)
            show fixedKeys, localKeys by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        var held = Assert.IsType<HeldReading>(Assert.IsType<ExpressionColumn>(report.Columns[0]).Expression);
        var choice = Assert.Single(held.Choices);
        var row = Assert.IsType<MemberArithmetic>(Assert.IsType<SetReading>(held.Operand).Operand);
        Assert.Same(choice, Assert.Single(Assert.IsType<BoundReading>(row.Left).Coordinates));
        var keys = Assert.IsType<LocalMembers>(Assert.IsType<SetReading>(row.Right).Source);
        Assert.Same(choice.Slot, keys.Slot);

        var local = Assert.IsType<SetReading>(Assert.IsType<ExpressionColumn>(report.Columns[1]).Expression);
        Assert.IsType<ReportRanking>(Assert.IsType<SetReading>(local.Operand).Source);
    }

    [Fact]
    public void TheNextSelectorScoresCandidatesAgainstTheIncomingChoice()
    {
        var source = Source("""
            best = top 1 finish by volume with ties
            ranked = top 1 start by one(current(finish)) with ties
            peerCount = count(current(start))[start: ranked][finish: best]
            show peerCount by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        var held = Assert.IsType<HeldReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var ranking = Assert.IsType<ReportRanking>(Assert.IsType<SetReading>(held.Operand).Source);
        var captured = Assert.IsType<LocalMembers>(Assert.IsType<SetReading>(ranking.Score).Source);
        Assert.Same(Assert.Single(held.Choices).Slot, captured.Slot);
    }

    [Fact]
    public void NestedDisplacementsKeepTheOuterChoiceInSetOperations()
    {
        var source = Source("""
            best = top 1 finish by volume with ties
            order route = start by volume desc
            eligible = current(finish) intersect selected finish
            seen = count(eligible)
            before = seen[route - 1][start: previous(start)][finish: best]
            show before by start
            """);
        var binding = Both with { InputOrders = [new("start", "feed")] };
        var report = Assert.Single(AnalysisConversion.Project(source, binding).Reports);
        var held = Assert.IsType<HeldReading>(Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression);
        var prior = Assert.IsType<PreviousReading>(held.Operand);
        var window = Assert.IsType<OrderedWindowReading>(prior.Operand);
        var intersection = Assert.IsType<MemberIntersection>(Assert.IsType<SetReading>(window.Operand).Source);
        Assert.Same(Assert.Single(held.Choices).Slot, Assert.IsType<LocalMembers>(intersection.Left).Slot);
        Assert.IsType<SelectedMembers>(intersection.Right);
    }

    [Fact]
    public void AChoiceCanApplyToTheOrderAndTheReadingTogetherOrBeScoredPerCandidate()
    {
        var source = Source("""
            topEnd = top 1 finish by volume with ties
            picked = volume[finish: topEnd]
            order localOrder = start by picked desc
            order byVolume = start by volume desc
            local = picked[localOrder - 1]
            fixedEnd = volume[byVolume - 1][finish: topEnd]
            """);
        var binding = Both with { InputOrders = [new("start", "feed")] };
        var report = Assert.Single(AnalysisConversion.Project(source, binding,
            members: new MemberRequest("start", ["local", "fixedEnd"])).Reports);
        var local = Assert.IsType<OrderedWindowReading>(Assert.IsType<ExpressionColumn>(report.Columns[0]).Expression);
        var score = Assert.IsType<BoundReading>(local.Sorts[0].Value);
        Assert.IsType<ChooseKeys>(Assert.Single(score.Coordinates));
        var held = Assert.IsType<HeldReading>(Assert.IsType<ExpressionColumn>(report.Columns[1]).Expression);
        var window = Assert.IsType<OrderedWindowReading>(held.Operand);
        var choice = Assert.Single(held.Choices);
        Assert.Same(choice, Assert.Single(Assert.IsType<BoundReading>(window.Sorts[0].Value).Coordinates));
        Assert.Same(choice, Assert.Single(Assert.IsType<BoundReading>(window.Operand).Coordinates));
    }

    private static readonly ReportBindings Both = new([], [])
    {
        RelatedRoles = [new("finish", "Ending")],
        Facts = [new("entries", "Events")]
    };

    private static InMemoryWorkspace Source(string definitions)
    {
        var script = new AnalyticsScriptService();
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportApplication(model, """
            model Trial
            stored {
                domain Point(key id: Int32, zone: Int32, feed: Int32)
                domain Ending(key id: Int32, zone: Int32)
                role startAt: Point
                role endAt: Ending
                source Events(key eventId: Int32, a: Point, b: Ending, amount: Int64, fee: Int64?, tax: Int64?)
                    by startAt = a, endAt = b
                volume = sum(Events.amount)
            }
            """, $"""
            model Trial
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
            model Work
            stored {
                domain Event(key id: Int32, ref: Int32)
                domain Day(key id: Int32)
                domain Site(key id: Int32)
                role row: Event
                role day: Day
                role site: Site
                source Hours(key eventId: Event, whenId: Day, whereId: Site, effort: Int64)
                    by row = eventId, day = whenId, site = whereId
            }
            role day: Day
            role site: Site
            input events: Hours
            input reference: Number
            duration = sum(events.effort)
            detail duration = { reference: entry.reference, site: entry.site } for entry in events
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
            Assert.Null(v.Generation);
            Assert.Equal("zone", model.AttributeList.Single(a => a.Id == v.ParentId).Name);
        });
        Assert.All(values.Take(3), v => Assert.Null(v.MeasureId));
        Assert.Equal(model.MeasureList.Single(m => m.Name == "volume").Id, values[3].MeasureId);
    }

    [Fact]
    public void AuthoredFunctionsKeepTheirMeaningWhenAReportFunctionIsAdded()
    {
        var source = Source("""
            current(measure x) = x
            expand(measure x, measure y) = x + y
            combined = expand(current(volume), volume)
            show combined by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both).Reports);
        Assert.Equal("combined", Assert.Single(report.Columns).Label);
    }

    [Fact]
    public void AHierarchyAxisRetainsItsRoleAndBindsExpansionBeforeReadingTheDisplayedRows()
    {
        var binding = Both with { Hierarchies = [new("start", -1, 8)] };
        var source = Source("""
            network = hierarchy start under start.zone
            best = top 2 start by volume with ties
            visible = expand(network, current(start) intersect best)
            show volume by network
            show volume by visible
            """);
        var reports = AnalysisConversion.Project(source, binding).Reports;
        var all = Assert.IsType<HierarchyRows>(reports[0].RowSet);
        Assert.Null(all.Expanded);
        Assert.Equal("start", reports[0].Axis);
        Assert.Equal((-1, 8), (all.Chain.RootMarker, all.Chain.MaxDepth));
        var cut = Assert.IsType<HierarchyRows>(reports[1].RowSet);
        Assert.Equal(all.Chain, cut.Chain);
        var eligible = Assert.IsType<MemberIntersection>(cut.Expanded);
        Assert.Equal(new SelectedMembers(all.KeyId), eligible.Left);
        Assert.IsType<ReportRanking>(eligible.Right);

        var other = Source("""
            network = hierarchy start under start.zone
            show volume by expand(network, selected finish)
            """);
        Assert.Contains("own role", Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(other, binding)).Message);
    }

    [Fact]
    public void ExactGenerationSurvivesIdentityCountAndAmountReadingsIndependentlyOfTheDepthBound()
    {
        var source = Source("""
            network = hierarchy start under start.zone
            parent = one(ancestors(start, 1))
            second = descendants(start, 2)
            branch = volume[start: second]
            show parent, count(second), branch by start
            """);
        var report = Assert.Single(AnalysisConversion.Project(source, Both with
        {
            Hierarchies = [new("start", -1, 8)]
        }).Reports);
        var cells = report.Columns.Cast<ExpressionColumn>().Select(c => Assert.IsType<FamilyReading>(c.Expression)).ToArray();
        Assert.All(cells, c => Assert.Equal(8, c.MaxDepth));
        Assert.Equal([Kin.Ancestors, Kin.Descendants, Kin.Descendants], cells.Select(c => c.Relation));
        Assert.Equal(new int?[] { 1, 2, 2 }, cells.Select(c => c.Generation));
        Assert.Equal([SetOperation.One, SetOperation.Count, SetOperation.Sum], cells.Select(c => c.Operation));
        Assert.Null(cells[0].MeasureId);
        Assert.Null(cells[1].MeasureId);
        Assert.NotNull(cells[2].MeasureId);
    }

    [Theory]
    [InlineData("ancestors(start, 0)", "positive integer")]
    [InlineData("descendants(start, -1)", "positive integer")]
    [InlineData("ancestors(start, 1.5)", "positive integer")]
    [InlineData("descendants(start, volume)", "positive integer")]
    [InlineData("ancestors(start, 1, 2)", "number of arguments")]
    [InlineData("siblings(start, 1)", "number of arguments")]
    [InlineData("current(start, finish)", "number of arguments")]
    [InlineData("current(volume)", "expects a role")]
    public void NavigationRejectsInvalidArgumentsAtImport(string expression, string reason)
    {
        var error = Assert.Throws<InvalidOperationException>(() => Source($"invalid = {expression}"));
        Assert.Contains(reason, error.Message);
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
        foreach (var (ratio, scope) in ratios.Zip(new[] {MemberScope.Selection, MemberScope.EntireDomain}))
        {
            var denominator = Assert.IsType<BoundReading>(ratio.Denominator);
            Assert.Equal(current.MeasureId, denominator.MeasureId);
            Assert.Equal(new ResetKey(report.KeyAttributeId, scope), Assert.Single(denominator.Coordinates));
        }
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
    public void AFilteredInputCannotBeReducedAsTheEntireDimension()
    {
        var source = Source("""
            input points: Points
            input area: Number
            chosen = points where area > 1
            answer = sum(volume by chosen)
            """);
        var binding = Both with
        {
            Members = [new("points", "Point")],
            Properties = [new("area","points","zone")]
        };
        var projection = AnalysisConversion.Project(source, binding, [new("answer")]);
        var model = new MetaAnalyticsWorkspaceBinding().Read(projection.Measures);
        Assert.DoesNotContain(model.MeasureList, m => m.Name == "answer");
        var column = Assert.IsType<ExpressionColumn>(Assert.Single(Assert.Single(projection.Reports).Columns));
        var reading = Assert.IsType<SetReading>(column.Expression);
        var filter = Assert.IsType<FilteredMembers>(reading.Source);
        Assert.IsType<DomainMembers>(filter.Source);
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
