using MetaAnalytics;
using MetaAnalyticsDax;

namespace MetaConvert.AnalyticsToTabular;

/// <summary>Builds DAX for measures in a projected, admitted analytics workspace.</summary>
public sealed partial class MeasureDax
{
    private readonly MetaAnalyticsModel source;
    private readonly Dictionary<string, Func<Term>> definitions = new(StringComparer.Ordinal);
    private readonly ILookup<string, (string Function, string? Reduction)> aggregates;
    private readonly ILookup<string, Operation> arithmetic;
    private readonly ILookup<string, Operation> comparisons;
    private readonly ILookup<string, bool> replaceMissing;
    private readonly ILookup<string, bool> combineAll;
    private readonly ILookup<string, bool> expectPresent;
    private readonly ILookup<string, Observation> observations;
    private readonly ILookup<string, bool> correspondingDay;

    public MeasureDax(MetaAnalyticsModel source)
    {
        ArgumentNullException.ThrowIfNull(source);
        this.source = source;
        aggregates = Choices<(string, string?)>(
            (source.SumAggregateFunctionList.Select(x => x.AggregateFunction.Id), ("SUM", "SUMX")),
            (source.AverageAggregateFunctionList.Select(x => x.AggregateFunction.Id), ("AVERAGE", "AVERAGEX")),
            (source.CountAggregateFunctionList.Select(x => x.AggregateFunction.Id), ("COUNT", null)),
            (source.DistinctCountAggregateFunctionList.Select(x => x.AggregateFunction.Id), ("DISTINCTCOUNT", null)),
            (source.MinimumAggregateFunctionList.Select(x => x.AggregateFunction.Id), ("MIN", null)),
            (source.MaximumAggregateFunctionList.Select(x => x.AggregateFunction.Id), ("MAX", null)));
        arithmetic = Choices<Operation>(
            (source.AdditionList.Select(x => x.ArithmeticOperation.Id), Plus),
            (source.SubtractionList.Select(x => x.ArithmeticOperation.Id), Minus),
            (source.MultiplicationList.Select(x => x.ArithmeticOperation.Id), Times));
        comparisons = Choices<Operation>(
            (source.NumericEqualityList.Select(x => x.ComparisonOperator.Id), StrictEqual),
            (source.NumericInequalityList.Select(x => x.ComparisonOperator.Id), NotEqual),
            (source.NumericLessThanList.Select(x => x.ComparisonOperator.Id), Less),
            (source.NumericGreaterThanList.Select(x => x.ComparisonOperator.Id), Greater),
            (source.NumericLessOrEqualList.Select(x => x.ComparisonOperator.Id), AtMost),
            (source.NumericGreaterOrEqualList.Select(x => x.ComparisonOperator.Id), AtLeast));
        replaceMissing = Choices<bool>(
            (source.PropagateMissingOperandsList.Select(x => x.MissingOperandPolicy.Id), false),
            (source.TreatMissingOperandsAsZeroList.Select(x => x.MissingOperandPolicy.Id), true));
        combineAll = Choices<bool>(
            (source.AllClausesList.Select(x => x.ConditionCombination.Id), true),
            (source.AnyClauseList.Select(x => x.ConditionCombination.Id), false));
        expectPresent = Choices<bool>(
            (source.PresentValueList.Select(x => x.PresenceExpectation.Id), true),
            (source.MissingValueList.Select(x => x.PresenceExpectation.Id), false));
        observations = Choices<Observation>(
            (source.CalendarTotalList.Select(x => x.CalendarResult.Id), Observation.Total),
            (source.FirstCalendarDayList.Select(x => x.CalendarResult.Id), Observation.FirstDay),
            (source.LastCalendarDayList.Select(x => x.CalendarResult.Id), Observation.LastDay),
            (source.FirstPresentCalendarObservationList.Select(x => x.CalendarResult.Id), Observation.FirstPresent),
            (source.LastPresentCalendarObservationList.Select(x => x.CalendarResult.Id), Observation.LastPresent));
        correspondingDay = Choices<bool>(
            (source.WholeCalendarPeriodList.Select(x => x.CalendarDaySelection.Id), false),
            (source.CorrespondingCalendarDayList.Select(x => x.CalendarDaySelection.Id), true));

        void Define(Measure measure, Func<Term> build)
        {
            if (!definitions.TryAdd(measure.Id, build))
                throw new InvalidOperationException($"Multiple definitions for measure '{measure.Id}'.");
        }

        foreach (var m in source.MeasureList)
            if (m.AggregateFunction != null || m.SourceAttribute != null)
                Define(m, () => Aggregate(m));
        foreach (var c in source.MeasureConstantList) Define(c.Measure, () => Number(Integer(c.IntegerValue)));
        foreach (var r in source.RatioMeasureList)
            Define(r.Measure, () => Call("DIVIDE", Read(r.NumeratorMeasure), Read(r.DenominatorMeasure)));
        foreach (var a in source.MeasureArithmeticList) Define(a.Measure, () => Arithmetic(a));
        foreach (var c in source.ConditionalMeasureList) Define(c.Measure, () => Conditional(c));
        foreach (var c in source.CalendarMeasureList) Define(c.Measure, () => Calendar(c));
        foreach (var k in source.KeyedMeasureList) Define(k.Measure, () => KeyScore(k));
        foreach (var a in source.KeyedMeasureAverageList) Define(a.Measure, () => KeyReduction(a.KeyedMeasure, "AVERAGEX"));
        foreach (var s in source.KeyedMeasureSumList) Define(s.Measure, () => KeyReduction(s.KeyedMeasure, "SUMX"));
        foreach (var r in source.KeyedMeasureRankList) Define(r.Measure, () => KeyRank(r.KeyedMeasure));
        foreach (var r in source.RoleReadingList) Define(r.Measure, () => Role(r));
        foreach (var t in source.PopulationTotalList)
            Define(t.Measure, () => PopulationValue(t.Measure, t.Population, t.SourceMeasure, weighted: false));
        foreach (var s in source.PopulationSumList)
            Define(s.Measure, () => PopulationValue(s.Measure, s.Population, s.SourceMeasure, weighted: true));
        foreach (var r in source.PopulationRankList)
            Define(r.Measure, () => Ordered(r.PopulationOrder, Navigation.Rank));
        foreach (var p in source.PopulationPositionList)
            Define(p.Measure, () => Ordered(p.PopulationOrder, Navigation.Position));
        foreach (var o in source.PopulationOffsetList)
            Define(o.Measure, () => Ordered(o.PopulationOrder, Navigation.Offset, o.SourceMeasure, Integer(o.Offset)));
        foreach (var i in source.PopulationItemList)
            Define(i.Measure, () => Ordered(i.PopulationOrder, Navigation.Item, i.SourceMeasure, Integer(i.Position)));
    }

    private static ILookup<string, T> Choices<T>(params (IEnumerable<string> Ids, T Choice)[] variants) =>
        variants.SelectMany(v => v.Ids.Select(id => (Id: id, v.Choice)))
            .ToLookup(x => x.Id, x => x.Choice, StringComparer.Ordinal);

    public MetaAnalyticsDaxModel Expression(Measure measure) => Build(measure).Model;

    internal string Write(Measure measure)
    {
        var graph = Build(measure);
        return DaxSyntax.Write(graph.Model, graph.Grouped);
    }

    private Graph Build(Measure measure)
    {
        ArgumentNullException.ThrowIfNull(measure);
        if (!definitions.TryGetValue(measure.Id, out var build))
            throw new InvalidOperationException($"No definition for measure '{measure.Id}'.");
        var graph = new Graph();
        var result = build()(graph);
        graph.Model.ExpressionRootList.Add(new() { Id = graph.Id(), Expression = result });
        return graph;
    }

    private static Term Read(Measure measure) => Field(measure.Name);
    private static Term Optional(Measure? measure) => measure == null ? Call("BLANK") : Read(measure);
    private static Term Blank(Term value) => Call("ISBLANK", value);
    private static Term Present(Term value) => Not(Blank(value));
    private static Term Direction(bool descending) => Name(descending ? "DESC" : "ASC");
    private static Term Key(Relationship relationship) => Field(relationship.ToAttribute.Name, relationship.ToTable.Name);

    private Term Aggregate(Measure m)
    {
        if (m.AggregateFunction == null || m.SourceAttribute == null)
            throw new InvalidOperationException($"Incomplete aggregate measure '{m.Id}'.");
        return Call(aggregates[m.AggregateFunction.Id].Single().Function, Field(m.SourceAttribute.Name, m.Table.Name));
    }

    private Term Arithmetic(MeasureArithmetic calculation)
    {
        var op = arithmetic[calculation.ArithmeticOperation.Id].Single();
        var left = Read(calculation.LeftMeasure);
        var right = Read(calculation.RightMeasure);
        if (replaceMissing[calculation.MissingOperandPolicy.Id].Single())
            return op(Call("COALESCE", left, Number(0)), Call("COALESCE", right, Number(0)));
        return WithOperands(left, right, Call("BLANK"), op(Name("__Left"), Name("__Right")));
    }

    private static Term WithOperands(Term left, Term right, Term missing, Term known) =>
        Let([("__Left", left), ("__Right", right)],
            Call("IF", Or(Blank(Name("__Left")), Blank(Name("__Right"))), missing, known));

    private Term Conditional(ConditionalMeasure definition)
    {
        var yes = Read(definition.WhenTrue);
        var no = Optional(definition.WhenFalse);
        var missing = Optional(definition.WhenMissing);
        if (definition is { MeasureComparison: { } cmp, MeasureCondition: null })
        {
            var op = comparisons[cmp.ComparisonOperator.Id].Single();
            return WithOperands(Read(cmp.LeftMeasure), Read(cmp.RightMeasure), missing,
                Call("IF", op(Name("__Left"), Name("__Right")), yes, no));
        }
        if (definition is not { MeasureCondition: { } condition, MeasureComparison: null })
            throw new InvalidOperationException($"Expected one predicate for conditional '{definition.Id}'.");

        // A known false in ALL (or known true in ANY) settles the outcome
        // even when a different comparison has a missing operand.
        var all = combineAll[condition.ConditionCombination.Id].Single();
        var clauses = new List<(Term Unknown, Term Matches)>();
        foreach (var clause in source.MeasureConditionComparisonList.Where(x => x.MeasureCondition.Id == condition.Id)
                     .OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase))
        {
            var comparison = clause.MeasureComparison;
            var left = Read(comparison.LeftMeasure);
            var right = Read(comparison.RightMeasure);
            var matches = comparisons[comparison.ComparisonOperator.Id].Single()(left, right);
            var negated = clause.Negated != null && bool.Parse(clause.Negated);
            clauses.Add((Or(Blank(left), Blank(right)), negated ? Not(Group(matches)) : matches));
        }
        foreach (var clause in source.MeasureConditionPresenceList.Where(x => x.MeasureCondition.Id == condition.Id)
                     .OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase))
        {
            var empty = Blank(Read(clause.Measure));
            clauses.Add((Equal(Number(0), Number(1)), expectPresent[clause.PresenceExpectation.Id].Single() ? Not(empty) : empty));
        }
        var decisive = clauses.Select(c => Group(And(Not(Group(c.Unknown)),
            all ? Not(Group(c.Matches)) : Group(c.Matches)))).Aggregate(Or);
        var unknown = clauses.Select(c => Group(c.Unknown)).Aggregate(Or);
        return Call("IF", decisive, all ? no : yes, Call("IF", unknown, missing, all ? yes : no));
    }
}
