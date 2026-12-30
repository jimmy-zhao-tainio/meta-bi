namespace MetaAnalytics.Script;

// A projected set changes identity. Intersecting before that step requires
// the same source member. Intersecting afterwards requires the same target.
public abstract record MemberSet(string KeyId);
public sealed record DomainMembers(string KeyId) : MemberSet(KeyId);
public sealed record MemberIntersection(MemberSet Left, MemberSet Right) : MemberSet(Left.KeyId);
public sealed record RelatedMembers(string KeyId, MemberSet Source, string CountId) : MemberSet(KeyId);
public abstract record ComparisonOperand;
public sealed record ComparedAttribute(string Id) : ComparisonOperand;
public sealed record ComparedInteger(int Value) : ComparisonOperand;
public sealed record FilteredMembers(MemberSet Source, string LeftId, string Operator, ComparisonOperand Right)
    : MemberSet(Source.KeyId);
public sealed record MembershipColumn(string Label, MemberSet Set) : ReportColumn(Label);

public enum MemberScope { Current, Selection, EntireDomain }
public abstract record MemberExpression;
public sealed record MemberReading(string MeasureId, MemberScope Scope) : MemberExpression;
public sealed record MemberRatio(MemberExpression Numerator, MemberExpression Denominator) : MemberExpression;
public sealed record ExpressionColumn(string Label, MemberExpression Expression) : ReportColumn(Label);
