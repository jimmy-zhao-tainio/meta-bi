namespace MetaAnalytics.Script;

// A projected set changes identity. Intersecting before that step requires
// the same source member. Intersecting afterwards requires the same target.
public abstract record MemberSet(string KeyId);
public sealed record DomainMembers(string KeyId) : MemberSet(KeyId);
public sealed record MemberIntersection(MemberSet Left, MemberSet Right) : MemberSet(Left.KeyId);
public sealed record MemberDifference(MemberSet Left, MemberSet Right) : MemberSet(Left.KeyId);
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
public sealed record NormalProbability(MemberExpression Centre, MemberExpression Spread, MemberExpression Threshold,
    bool Above) : MemberExpression;
public enum SetOperation { Count, Sum, Mean }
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
public sealed record FamilyReading(string KeyId, string ParentId, int RootMarker, int MaxDepth,
    Kin Relation, string? MeasureId) : MemberExpression;
public sealed record MemberAttribute(string AttributeId) : MemberExpression;
public sealed record MemberText(string Value) : MemberExpression;
public sealed record MemberDate(DateOnly Value) : MemberExpression;
public sealed record MemberInKeys(string KeyId, IReadOnlyList<int> Keys) : MemberExpression;
public enum ScalarFunction
{
    Trim, Upper, Text, CompletedYears, Round, Concat, Equal, NotEqual, Greater, GreaterOrEqual,
    Less, LessOrEqual, And, Or, Not
}
public sealed record MemberFunction(ScalarFunction Function, MemberExpression Operand, MemberExpression? Other = null)
    : MemberExpression;
public sealed record MemberReading(string MeasureId, MemberScope Scope) : MemberExpression;
public sealed record MemberRatio(MemberExpression Numerator, MemberExpression Denominator) : MemberExpression;
public sealed record MemberInteger(int Value) : MemberExpression;
public sealed record MemberDecimal(decimal Value) : MemberExpression;
public enum MemberOperator { Add, Subtract, Multiply }
public sealed record MemberArithmetic(MemberExpression Left, MemberOperator Operator, MemberExpression Right) : MemberExpression;
public sealed record FixedMemberReading(string MeasureId, string KeyId, int Key) : MemberExpression
{
    public IReadOnlyList<ReportCoordinate> Additional { get; init; } = [];
    public IEnumerable<ReportCoordinate> Coordinates => Additional.Prepend(new ReportCoordinate(KeyId, Key));
}
public sealed record PeriodShift(string LevelId, int Offset, IReadOnlyList<string> MatchIds);
public sealed record ToDateReading(string MeasureId, string KeyId, string PeriodId, PeriodShift? Shift) : MemberExpression;
public sealed record WindowSort(string Id, bool IsMeasure, bool Descending);
public enum WindowReduction { Member, Count, Sum, Mean }
public sealed record OrderedWindowReading(string KeyId, string? PartitionKeyId, IReadOnlyList<WindowSort> Sorts,
    int Start, int End, bool Relative, WindowReduction Reduction, MemberExpression? Operand = null) : MemberExpression
{
    public string? MeasureId => Operand is MemberReading { Scope: MemberScope.Current } m ? m.MeasureId : null;
}
public enum SampleStatistic { Slope, Intercept, RSquared, Prediction, Percentile, Deviation, Mean, LowerBound, UpperBound, ProbabilityAbove }
public sealed record SampleReading(string KeyId, string ValueId, SampleStatistic Statistic, string? PredictorId = null,
    double? Parameter = null, MemberExpression? At = null) : MemberExpression;
public sealed record ExpressionColumn(string Label, MemberExpression Expression) : ReportColumn(Label);
