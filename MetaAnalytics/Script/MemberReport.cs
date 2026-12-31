namespace MetaAnalytics.Script;

// A projected set changes identity. Intersecting before that step requires
// the same source member. Intersecting afterwards requires the same target.
public abstract record MemberSet(string KeyId)
{
    // A coordinate-sensitive set must be read before an iterator clears its own axis.
    public bool ReadsCurrent => this is CurrentMembers or DatedMembers ||
        this is TransferredMembers transfer && transfer.Source.ReadsCurrent ||
        this is MatchingMembers match && match.Source.ReadsCurrent ||
        this is MemberCombination pair && (pair.Left.ReadsCurrent || pair.Right.ReadsCurrent);
    public string? Chronology => this switch
    {
        DatedMembers ordered => ordered.DateId,
        MatchingMembers match => match.Source.Chronology,
        LocalMembers local => local.Ordering,
        _ => null
    };
}
public sealed record DatedMembers(string KeyId, string DateId, MemberExpression? Start, MemberExpression End)
    : MemberSet(KeyId);
public sealed record MatchingMembers(MemberSet Source, MemberExpression Predicate) : MemberSet(Source.KeyId);
public sealed record CurrentMembers(string KeyId) : MemberSet(KeyId);
public sealed record AllMembers(string KeyId) : MemberSet(KeyId);
public sealed record DomainMembers(string KeyId) : MemberSet(KeyId);
// The eligible members supplied by the request, before ranking or displaying rows.
public sealed record SelectedMembers(string KeyId) : MemberSet(KeyId);
// Re-express a set of identities using another key of the same logical domain.
public sealed record TransferredMembers(string KeyId, MemberSet Source) : MemberSet(KeyId);
public abstract record MemberCombination(MemberSet Left, MemberSet Right) : MemberSet(Left.KeyId);
public sealed record MemberIntersection(MemberSet Left, MemberSet Right) : MemberCombination(Left, Right);
public sealed record MemberDifference(MemberSet Left, MemberSet Right) : MemberCombination(Left, Right);
public sealed record MemberUnion(MemberSet Left, MemberSet Right) : MemberCombination(Left, Right);
public sealed record DependencyGraph(string KeyId, string ConsumerKeyId, string RootFlagId, string CountId,
    string NameId, string PositionId, int Capacity);
public sealed record ReachableMembers(DependencyGraph Graph) : MemberSet(Graph.KeyId);
public sealed record DependencyNames(string Label, DependencyGraph Graph) : ReportColumn(Label);
public sealed record RelatedMembers(string KeyId, MemberSet Source, string CountId) : MemberSet(KeyId);
public abstract record ComparisonOperand;
public sealed record ComparedAttribute(string Id) : ComparisonOperand;
public sealed record ComparedInteger(int Value) : ComparisonOperand;
public sealed record ComparedDate(DateOnly Value) : ComparisonOperand;
public sealed record ComparedBoolean(bool Value) : ComparisonOperand;
public sealed record ComparedText(string Value) : ComparisonOperand;
public sealed record FilteredMembers(MemberSet Source, string LeftId, string Operator, ComparisonOperand Right)
    : MemberSet(Source.KeyId);
public sealed record MembershipColumn(string Label, MemberSet Set) : ReportColumn(Label);
public sealed record ObservedMembers(string KeyId, string CountId) : MemberSet(KeyId);
// Zero-based positions in the ordered stratum. Store the shorter side of the draw.
public sealed record SampleGroup(int Size, bool Exclude, IReadOnlyList<int> Positions);
public sealed record SampledMembers(string KeyId, string PositionId, string? StratumId,
    IReadOnlyList<SampleGroup> Groups) : MemberSet(KeyId);
public sealed record MemberSort(string AttributeId, bool Descending);
public sealed record MemberSequence(MemberSet Source, IReadOnlyList<MemberSort> Keys);
public sealed record LaterOccurrences(MemberSequence Sequence, string GroupId, int Skip) : MemberSet(Sequence.Source.KeyId);
public sealed record MemberCountColumn(string Label, MemberSet Source, string? DistinctAttributeId = null) : ReportColumn(Label);
public sealed record PositionColumn(string Label, MemberSequence Sequence, int Index, string AttributeId,
    DateOnly? DaysUntil = null) : ReportColumn(Label);

public enum MemberScope { Current, Selection, EntireDomain }
public abstract record MemberExpression;

// Each application gets fresh lexical bindings. A repeated name in a nested
// definition must never change which caller supplied an expression.
public sealed class ValueSlot { }
public sealed record LocalValue(ValueSlot Slot) : MemberExpression;
public sealed record LocalMembers(string KeyId, ValueSlot Slot, string? Ordering = null) : MemberSet(KeyId);
public sealed record LetValue(ValueSlot Slot, MemberExpression Argument, MemberExpression Body,
    IReadOnlyList<string> RoleKeys) : MemberExpression;
public sealed record LetMembers(ValueSlot Slot, MemberSet Argument, MemberExpression Body) : MemberExpression;
public sealed record RoleFilter(string KeyId, MemberScope Scope = MemberScope.Current) : MemberExpression;
public sealed record NormalProbability(MemberExpression Centre, MemberExpression Spread, MemberExpression Threshold,
    bool Above) : MemberExpression;
public sealed record NormalQuantile(MemberExpression Centre, MemberExpression Spread, MemberExpression Probability)
    : MemberExpression;
public enum CalendarFunction { Year, Month, Day, MonthStart, MonthEnd, ShiftMonths, DaysBetween, AddDays }
public sealed record CalendarScalar(CalendarFunction Function, MemberExpression Operand, MemberExpression? Other = null)
    : MemberExpression;
public enum SetOperation { Count, Sum, Mean, One, Min, Max, First, Last, FirstKnown, LastKnown }
public sealed record SetReading(MemberSet Source, SetOperation Operation, MemberExpression? Operand = null,
    string? DistinctAttributeId = null) : MemberExpression;
public sealed record PositionReading(MemberSequence Sequence, int Index, string AttributeId,
    DateOnly? DaysUntil = null) : MemberExpression;
public sealed record SeriesCell(string KeyId, string PositionId, int Capacity, int Index, string? AttributeId, bool IsDate);
public sealed record SeriesReading : MemberExpression
{
    private readonly Analysis.Query.Expr expression;
    internal SeriesReading(Analysis.Query.Expr expression) => this.expression = expression;
    public string Render(bool mdx, Func<SeriesCell, string> input, Func<string, string> define) =>
        Analysis.Query.NativeWriter.WriteSeries(expression, mdx, input, define);
}
public enum Kin { Descendants, Ancestors, Siblings }
public sealed record ParentChain(string KeyId, string ParentId, int RootMarker, int MaxDepth);
// A null expansion opens every branch. An empty set shows only roots.
public sealed record HierarchyRows(ParentChain Chain, MemberSet? Expanded) : MemberSet(Chain.KeyId);
public sealed record FamilyReading(string KeyId, string ParentId, int RootMarker, int MaxDepth,
    Kin Relation, string? MeasureId) : MemberExpression
{
    // Absent distance follows all strict links. This is separate from the model's depth bound.
    public int? Generation { get; init; }
    public ParentChain Chain => new(KeyId, ParentId, RootMarker, MaxDepth);
    public SetOperation Operation { get; init; } = MeasureId == null ? SetOperation.Count : SetOperation.Sum;
}
public sealed record MemberAttribute(string AttributeId) : MemberExpression;
public sealed record MemberText(string Value) : MemberExpression;
public sealed record MemberDate(DateOnly Value) : MemberExpression;
public sealed record MemberInKeys(string KeyId, IReadOnlyList<int> Keys) : MemberExpression;
// Group membership belongs to the report cell, independent of filters or inner iterators.
public sealed record GroupedRole(string KeyId) : MemberExpression;
public sealed record MemberEmpty : MemberExpression;
public sealed record MemberChoice(MemberExpression Test, MemberExpression Yes, MemberExpression No) : MemberExpression;
public enum ScalarFunction
{
    Trim, Upper, Text, CompletedYears, Round, Concat, Equal, NotEqual, Greater, GreaterOrEqual,
    Less, LessOrEqual, And, Or, Not, Missing, Power, Floor, Log, Exp,
    Sin, BitAnd, Shift, Choose, Radix, ParseInteger, ExactText, FindText, CharacterCode, Character
}
public sealed record MemberFunction(ScalarFunction Function, MemberExpression Operand, MemberExpression? Other = null)
    : MemberExpression;
public sealed record MemberReading(string MeasureId, MemberScope Scope) : MemberExpression;
// Move the coordinate before evaluating the operand, including any selections
// and nested calculations that exist only in the report.
public sealed record PreviousReading(string KeyId, MemberExpression Operand) : MemberExpression;
public sealed record MemberRatio(MemberExpression Numerator, MemberExpression Denominator) : MemberExpression;
public sealed record MemberInteger(int Value) : MemberExpression;
public sealed record MemberDecimal(decimal Value) : MemberExpression;
public enum MemberOperator { Add, Subtract, Multiply }
public sealed record MemberArithmetic(MemberExpression Left, MemberOperator Operator, MemberExpression Right) : MemberExpression
{
    public bool MissingAsZero { get; init; }
}
public sealed record FixedMemberReading(string MeasureId, string KeyId, int Key) : MemberExpression
{
    public IReadOnlyList<ReportCoordinate> Additional { get; init; } = [];
    public IEnumerable<ReportCoordinate> Coordinates => Additional.Prepend(new ReportCoordinate(KeyId, Key));
}
public sealed record PeriodShift(string LevelId, int Offset, IReadOnlyList<string> MatchIds);
public sealed record ToDateReading(string MeasureId, string KeyId, string PeriodId, PeriodShift? Shift) : MemberExpression;
public sealed record WindowSort(MemberExpression Value, bool Descending)
{
    public WindowSort(string id, bool isMeasure, bool descending)
        : this(isMeasure ? new MemberReading(id, MemberScope.Current) : new MemberAttribute(id), descending) { }
    public string? Id => Value switch
    {
        MemberReading m => m.MeasureId,
        MemberAttribute a => a.AttributeId,
        _ => null
    };
    public bool IsMeasure => Value is MemberReading;
}
public enum WindowReduction { Member, Count, Sum, Mean, Place, Position, Join }
public sealed record OrderedWindowReading(string KeyId, string? PartitionKeyId, IReadOnlyList<WindowSort> Sorts,
    int Start, int End, bool Relative, WindowReduction Reduction, MemberExpression? Operand = null) : MemberExpression
{
    public bool Displayed { get; init; }
    public string? Separator { get; init; }
    public string? MeasureId => Operand is MemberReading { Scope: MemberScope.Current } m ? m.MeasureId : null;
}
public enum SampleStatistic { Slope, Intercept, RSquared, Prediction, Percentile, Deviation, Mean, LowerBound, UpperBound, ProbabilityAbove }
public sealed record SampleReading(string KeyId, string ValueId, SampleStatistic Statistic, string? PredictorId = null,
    double? Parameter = null, MemberExpression? At = null) : MemberExpression;
public sealed record ExpressionColumn(string Label, MemberExpression Expression) : ReportColumn(Label);
