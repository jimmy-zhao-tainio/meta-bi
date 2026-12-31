namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private Value? NumberOperation(Call call, Frame frame, int depth)
        {
            if (declarations.GetValueOrDefault(call.Operation)?.IsCallable == true) return null;
            if (call is { Operation: "pi", Arguments.Count: 0 })
                return new TypedReading(CellKind.Number, _ => new MemberDecimal(3.141592653589793m));

            ScalarFunction? operation = call.Operation switch
            {
                "sin" => ScalarFunction.Sin,
                "bitAnd" => ScalarFunction.BitAnd,
                "shift" => ScalarFunction.Shift,
                "choose" => ScalarFunction.Choose,
                "radix" => ScalarFunction.Radix,
                _ => null
            };
            if (operation is not { } op) return null;
            if (call.Arguments.Count != (op == ScalarFunction.Sin ? 1 : 2) ||
                call.Arguments.Any(a => a.Name != null))
                throw new InvalidOperationException($"Invalid arguments for '{call.Operation}'.");

            AxisCalculation Operand(int index)
            {
                var value = Bind(call.Arguments[index].Value, frame, depth + 1);
                if (value is Scalar { IsPredicate: true })
                    throw new InvalidOperationException($"'{call.Operation}' requires numeric arguments.");
                return AsReading(value);
            }

            var first = Operand(0);
            var second = op == ScalarFunction.Sin ? null : Operand(1);
            var kind = op switch
            {
                ScalarFunction.Sin => CellKind.Number,
                ScalarFunction.Radix => CellKind.Text,
                _ => CellKind.Integer
            };
            return new TypedReading(kind, m => new MemberFunction(op, first.Resolve(m), second?.Resolve(m)));
        }
    }
}
