using A = MetaAnalytics;

namespace MetaConvert.AnalyticsToMultiDimensional;

public sealed partial class MeasureMdx
{
    // The same formula can read either ordinary members or operands re-evaluated
    // over a calendar window / population. Constants retain their original scope.
    private delegate Expr Operand(A.Measure measure);
    private delegate Expr Scalar(Operand read);
    private readonly Dictionary<A.Measure, Scalar> scalars = new();
    private readonly HashSet<A.Measure> constants = new();

    private void DefineScalars()
    {
        foreach (var constant in source.MeasureConstantList)
        {
            constants.Add(constant.Measure);
            Publish(constant.Measure, Integer(constant.IntegerValue));
        }
        foreach (var ratio in source.RatioMeasureList)
            scalars.Add(ratio.Measure, read =>
            {
                var a = read(ratio.NumeratorMeasure);
                var b = read(ratio.DenominatorMeasure);
                return If(Missing(a, b), Empty, Call("Divide", a, b));
            });
        foreach (var row in source.MeasureArithmeticList)
            scalars.Add(row.Measure, read =>
            {
                var a = read(row.LeftMeasure);
                var b = read(row.RightMeasure);
                var op = row.ArithmeticOperation;
                Func<Expr, Expr, Expr> arithmetic =
                    source.AdditionList.Any(x => x.ArithmeticOperation == op) ? Plus :
                    source.SubtractionList.Any(x => x.ArithmeticOperation == op) ? Minus :
                    source.MultiplicationList.Any(x => x.ArithmeticOperation == op) ? Times :
                    throw new InvalidOperationException("Unknown arithmetic operation.");
                if (source.TreatMissingOperandsAsZeroList.Any(x => x.MissingOperandPolicy == row.MissingOperandPolicy))
                    return arithmetic(Call("CoalesceEmpty", a, Number(0)), Call("CoalesceEmpty", b, Number(0)));
                return If(Missing(a, b), Empty, arithmetic(a, b));
            });
        foreach (var conditional in source.ConditionalMeasureList)
            scalars.Add(conditional.Measure, read => Conditional(conditional, read));
        foreach (var (measure, scalar) in scalars)
            Publish(measure, scalar(Read));
    }

    private static Expr Missing(Expr a, Expr b) => Or(IsEmpty(a), IsEmpty(b));

    private sealed record Test(Expr Unknown, Expr Predicate);

    private Test Compare(A.MeasureComparison comparison, Operand read)
    {
        var op = comparison.ComparisonOperator;
        var a = read(comparison.LeftMeasure);
        var b = read(comparison.RightMeasure);
        Expr predicate =
            source.NumericEqualityList.Any(x => x.ComparisonOperator == op) ? Equal(a, b) :
            source.NumericInequalityList.Any(x => x.ComparisonOperator == op) ? Different(a, b) :
            source.NumericLessThanList.Any(x => x.ComparisonOperator == op) ? Less(a, b) :
            source.NumericLessOrEqualList.Any(x => x.ComparisonOperator == op) ? AtMost(a, b) :
            source.NumericGreaterThanList.Any(x => x.ComparisonOperator == op) ? Greater(a, b) :
            source.NumericGreaterOrEqualList.Any(x => x.ComparisonOperator == op) ? AtLeast(a, b) :
            throw new InvalidOperationException("Unknown numerical comparison.");
        return new(Missing(a, b), predicate);
    }

    private Expr Conditional(A.ConditionalMeasure row, Operand read)
    {
        var yes = read(row.WhenTrue);
        var no = row.WhenFalse == null ? Empty : read(row.WhenFalse);
        var missing = row.WhenMissing == null ? Empty : read(row.WhenMissing);
        if (row.MeasureComparison != null)
        {
            var test = Compare(row.MeasureComparison, read);
            return If(test.Unknown, missing, If(test.Predicate, yes, no));
        }

        // A known false clause decides ALL, and a known true clause decides ANY,
        // even if another comparison has an absent operand.
        var condition = row.MeasureCondition ?? throw new InvalidOperationException("Missing condition.");
        bool all = source.AllClausesList.Any(x => x.ConditionCombination == condition.ConditionCombination);
        var clauses = new List<Test>();
        foreach (var clause in source.MeasureConditionComparisonList
            .Where(x => x.MeasureCondition == condition).OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase))
        {
            var test = Compare(clause.MeasureComparison, read);
            clauses.Add(Flag(clause.Negated) ? test with { Predicate = Not(Group(test.Predicate)) } : test);
        }
        foreach (var clause in source.MeasureConditionPresenceList
            .Where(x => x.MeasureCondition == condition).OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase))
        {
            var empty = IsEmpty(read(clause.Measure));
            bool present = source.PresentValueList.Any(x => x.PresenceExpectation == clause.PresenceExpectation);
            clauses.Add(new(Equal(Number(0), Number(1)), present ? Not(empty) : empty));
        }
        var decided = clauses.Select(t => Group(And(Not(Group(t.Unknown)),
            all ? Not(Group(t.Predicate)) : Group(t.Predicate)))).Aggregate(Or);
        var unknown = clauses.Select(t => Group(t.Unknown)).Aggregate(Or);
        return If(decided, all ? no : yes, If(unknown, missing, all ? yes : no));
    }
}
