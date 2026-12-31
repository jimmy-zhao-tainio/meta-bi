namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    // Observe the last operation only. If an earlier operation produced no
    // value it is a missing input here. Ordinary absence (such as no match
    // in a search) must never be labelled a failed calculation.
    private static Fields Observe(AxisCalculation reading)
    {
        static MemberExpression Missing(MemberExpression e) => new MemberFunction(ScalarFunction.Missing, e);
        static MemberExpression Inputs(MemberExpression result)
        {
            MemberExpression[] operands = result switch
            {
                MemberRatio r => [r.Numerator, r.Denominator],
                NormalQuantile q => [q.Centre, q.Spread, q.Probability],
                MemberFunction { Function: ScalarFunction.ParseInteger or ScalarFunction.Log
                    or ScalarFunction.Character or ScalarFunction.CharacterCode, Other: null } f => [f.Operand],
                MemberFunction { Function: ScalarFunction.Power or ScalarFunction.BitAnd or ScalarFunction.Shift
                    or ScalarFunction.Choose or ScalarFunction.Radix, Other: { } other } f => [f.Operand, other],
                _ => throw new InvalidOperationException("Observe requires an operation with a defined failure domain.")
            };
            return operands.Select(Missing).Aggregate((a, b) => new MemberFunction(ScalarFunction.Or, a, b));
        }
        return new Fields(new()
        {
            ["value"] = reading,
            ["absent"] = new TypedReading(CellKind.Boolean, m => Inputs(reading.Resolve(m))),
            ["failed"] = new TypedReading(CellKind.Boolean, m =>
            {
                var result = reading.Resolve(m);
                return new MemberFunction(ScalarFunction.And,
                    new MemberFunction(ScalarFunction.Not, Inputs(result)), Missing(result));
            })
        });
    }
}
