namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private Value? TextOperation(Call call, Frame frame, int depth)
        {
            ScalarFunction? function = call.Operation switch
            {
                "integer" => ScalarFunction.ParseInteger,
                "same" => ScalarFunction.ExactText,
                "find" => ScalarFunction.FindText,
                "code" => ScalarFunction.CharacterCode,
                "character" => ScalarFunction.Character,
                _ => null
            };
            if (function is not { } op) return null;
            var args = call.Arguments;
            var valid = op switch
            {
                ScalarFunction.ParseInteger => args.Count is 1 or 2,
                ScalarFunction.ExactText or ScalarFunction.FindText => args.Count == 2,
                _ => args.Count == 1
            };
            if (!valid || args.Any(a => a.Name != null))
                throw new InvalidOperationException($"Invalid arguments for '{call.Operation}'.");

            AxisCalculation Argument(int i, CellKind kind)
            {
                if (args[i].Value is Symbol("missing")) return new(_ => new MemberEmpty());
                var value = Bind(args[i].Value, frame, depth + 1);
                return value switch
                {
                    TypedReading typed when typed.Kind == kind => typed,
                    Scalar { Body: Integer } when kind == CellKind.Integer => AsReading(value),
                    _ => throw new InvalidOperationException($"Argument {i + 1} of '{call.Operation}' requires {kind}.")
                };
            }

            var first = Argument(0, op == ScalarFunction.Character ? CellKind.Integer : CellKind.Text);
            var other = args.Count == 2
                ? Argument(1, op == ScalarFunction.ParseInteger ? CellKind.Integer : CellKind.Text) : null;
            var result = op switch
            {
                ScalarFunction.Character => CellKind.Text,
                ScalarFunction.ExactText => CellKind.Boolean,
                _ => CellKind.Integer
            };
            return new TypedReading(result, m => new MemberFunction(op, first.Resolve(m), other?.Resolve(m)));
        }
    }
}
