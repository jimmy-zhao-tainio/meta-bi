namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private enum CellKind { Number, Integer, Text, Date, Boolean }
    private sealed record TypedReading(CellKind Kind, Func<MetaAnalyticsModel, MemberExpression> Read)
        : AxisCalculation(Read);

    private sealed partial class Projection
    {
        private bool IsMemberAxis(string role) => members != null && (members.Axis == role || members.Across == role)
            && declarations.GetValueOrDefault(role)?.Kind == Kind.Role;

        private static TypedReading AttributeValue(Attribute field)
        {
            if (field.IsNullable == "true")
                throw new InvalidOperationException($"Expected a non-null member property '{field.Name}'.");
            var kind = field.DataTypeId switch
            {
                "meta:type:String" => CellKind.Text,
                "meta:type:Date" => CellKind.Date,
                "meta:type:Boolean" => CellKind.Boolean,
                "meta:type:Int32" or "meta:type:Int64" => CellKind.Integer,
                _ when ScriptModelBuilder.SupportsAggregate("sum", field) => CellKind.Number,
                _ => throw new InvalidOperationException($"Unsupported member property '{field.Name}'.")
            };
            return new(kind, _ => new MemberAttribute(field.Id));
        }

        private TypedReading? ScalarOperation(Call call, Frame frame, int depth)
        {
            if (members == null || call.Arguments.Any(a => a.Name != null)) return null;
            if (call is { Operation: "today", Arguments.Count: 0 })
            {
                var day = bindings?.Today ?? throw new InvalidOperationException("Bind today's date for this request.");
                return new(CellKind.Date, _ => new MemberDate(day));
            }
            if (call is { Operation: "in", Arguments: [{ Value: Symbol axis }, { Value: Symbol set }] } &&
                !frame.ContainsKey(axis.Name) && !frame.ContainsKey(set.Name) && IsMemberAxis(axis.Name) &&
                bindings?.KeySets.SingleOrDefault(b => b.Input == set.Name) is { } bound)
            {
                if (axis.Name != bound.Role) throw new InvalidOperationException($"Different role for '{bound.Input}'.");
                var key = Key(model, DomainTable(model, axis.Name));
                var keys = bound.Keys.Distinct().ToArray();
                return new(CellKind.Boolean, _ => new MemberInKeys(key.Id, keys));
            }
            if (call.Operation is not ("trim" or "upper" or "text" or "years" or "round" or "&" or
                "=" or "!=" or ">" or ">=" or "<" or "<=" or "and" or "or" or "not")) return null;

            TypedReading? Read(Term term)
            {
                var value = Bind(term, frame, depth + 1);
                return value switch
                {
                    TypedReading typed => typed,
                    DateLiteral date => new(CellKind.Date, _ => new MemberDate(date.Value)),
                    Scalar { Body: Integer } => new(CellKind.Integer, AsReading(value).Resolve),
                    Scalar or AxisCalculation => new(CellKind.Number, AsReading(value).Resolve),
                    _ => null
                };
            }

            if (call.Arguments.Count is < 1 or > 2 || Read(call.Arguments[0].Value) is not { } left) return null;
            var right = call.Arguments.Count == 2 ? Read(call.Arguments[1].Value) : null;
            if (call.Arguments.Count == 2 && right == null) return null;
            TypedReading Apply(ScalarFunction op, CellKind kind = CellKind.Boolean) =>
                new(kind, m => new MemberFunction(op, left.Resolve(m), right?.Resolve(m)));

            return (call.Operation, left.Kind, right?.Kind) switch
            {
                ("trim", CellKind.Text, null) => Apply(ScalarFunction.Trim, CellKind.Text),
                ("upper", CellKind.Text, null) => Apply(ScalarFunction.Upper, CellKind.Text),
                ("text", CellKind.Integer, null) => Apply(ScalarFunction.Text, CellKind.Text),
                ("&", CellKind.Text, CellKind.Text) => Apply(ScalarFunction.Concat, CellKind.Text),
                ("years", CellKind.Date, CellKind.Date) => Apply(ScalarFunction.CompletedYears, CellKind.Integer),
                ("round", CellKind.Integer or CellKind.Number, CellKind.Integer) => Apply(ScalarFunction.Round, CellKind.Number),
                ("and", CellKind.Boolean, CellKind.Boolean) => Apply(ScalarFunction.And),
                ("or", CellKind.Boolean, CellKind.Boolean) => Apply(ScalarFunction.Or),
                ("not", CellKind.Boolean, null) => Apply(ScalarFunction.Not),
                (var op, CellKind.Integer or CellKind.Number, CellKind.Integer or CellKind.Number) => op switch
                {
                    "=" => Apply(ScalarFunction.Equal), "!=" => Apply(ScalarFunction.NotEqual),
                    ">" => Apply(ScalarFunction.Greater), ">=" => Apply(ScalarFunction.GreaterOrEqual),
                    "<" => Apply(ScalarFunction.Less), "<=" => Apply(ScalarFunction.LessOrEqual),
                    _ => null
                },
                _ => null
            };
        }
    }
}
