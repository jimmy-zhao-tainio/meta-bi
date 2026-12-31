namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private enum CellKind { Number, Integer, Text, Date, Boolean }
    private record TypedReading(CellKind Kind, Func<MetaAnalyticsModel, MemberExpression> Read)
        : AxisCalculation(Read);

    private sealed partial class Projection
    {
        private bool IsMemberAxis(string role) => declarations.GetValueOrDefault(role)?.Kind == Kind.Role &&
            model.AnalysisRoleDomainList.Any(r => r.AnalysisRole.AnalysisSymbol.Name == role);

        private static TypedReading AttributeValue(Attribute field)
            => new(AttributeKind(field), _ => new MemberAttribute(field.Id));

        internal static CellKind AttributeKind(Attribute field)
        {
            if (field.IsNullable == "true")
                throw new InvalidOperationException($"Expected a non-null member property '{field.Name}'.");
            return field.DataTypeId switch
            {
                "meta:type:String" => CellKind.Text,
                "meta:type:Date" => CellKind.Date,
                "meta:type:Boolean" => CellKind.Boolean,
                "meta:type:Int32" or "meta:type:Int64" => CellKind.Integer,
                _ when ScriptModelBuilder.SupportsAggregate("sum", field) => CellKind.Number,
                _ => throw new InvalidOperationException($"Unsupported member property '{field.Name}'.")
            };
        }

        private TypedReading? ScalarOperation(Call call, Frame frame, int depth)
        {
            if (call.Arguments.Any(a => a.Name != null)) return null;
            if (call is { Operation: "filtered", Arguments: [{ Value: Symbol subject }] } &&
                !frame.ContainsKey(subject.Name))
            {
                if (IsMemberAxis(subject.Name))
                {
                    var id = Key(model, DomainTable(model, subject.Name)).Id;
                    return new(CellKind.Boolean, _ => new RoleFilter(id));
                }
                if (BoundFact(subject.Name, frame) is not { } fact)
                    throw new InvalidOperationException("filtered expects a role or a bound fact input.");
                var sources = model.RelationshipList.Where(r => r.FromTable == fact && ScriptRelationships.IsDirect(model, r))
                    .Select(r => r.ToAttribute.Id).Distinct().Select(id => (MemberExpression)new RoleFilter(id));
                var restriction = sources.DefaultIfEmpty(new MemberInteger(0))
                    .Aggregate((left, right) => new MemberFunction(ScalarFunction.Or, left, right));
                return new(CellKind.Boolean, _ => restriction);
            }
            if (call is { Operation: "grouped", Arguments: [{ Value: Symbol role }] } &&
                !frame.ContainsKey(role.Name) && IsMemberAxis(role.Name))
            {
                var key = Key(model, DomainTable(model, role.Name));
                return new(CellKind.Boolean, _ => new GroupedRole(key.Id));
            }
            if (call is { Operation: "if", Arguments: [var test, var yes, var no] } &&
                Bind(test.Value, frame, depth + 1) is TypedReading { Kind: CellKind.Boolean } condition)
            {
                AxisCalculation Branch(Term term) => term is Symbol("missing")
                    ? new(_ => new MemberEmpty()) : AsReading(Bind(term, frame, depth + 1));
                var a = Branch(yes.Value);
                var b = Branch(no.Value);
                return new(CellKind.Number, m => new MemberChoice(condition.Resolve(m), a.Resolve(m), b.Resolve(m)));
            }
            if (call is { Operation: "today", Arguments.Count: 0 })
            {
                var day = bindings?.Today ?? throw new InvalidOperationException("Bind today's date for this request.");
                return new(CellKind.Date, _ => new MemberDate(day));
            }
            if (call is { Operation: "in", Arguments: [{ Value: Symbol axis }, var set] } &&
                !frame.ContainsKey(axis.Name) && IsMemberAxis(axis.Name) &&
                Bind(set.Value, frame, depth + 1) is KeySet bound)
            {
                if (axis.Name != bound.Role) throw new InvalidOperationException($"Incompatible member set for '{axis.Name}'.");
                return new(CellKind.Boolean, _ => new MemberInKeys(bound.Key.Id, bound.Keys));
            }
            if (call.Operation is not ("trim" or "upper" or "text" or "years" or "round" or "&" or "^" or "floor" or "ln" or "exp" or
                "=" or "!=" or ">" or ">=" or "<" or "<=" or "and" or "or" or "not" or "missing")) return null;
            if (call.Arguments.Count is < 1 or > 2) return null;
            var first = Bind(call.Arguments[0].Value, frame, depth + 1);
            var second = call.Arguments.Count == 2 ? Bind(call.Arguments[1].Value, frame, depth + 1) : null;
            // Plain comparisons between measures are publishable model definitions.
            if (!frame.Predicate && members == null && first is Scalar && second is Scalar &&
                call.Operation is "=" or "!=" or ">" or ">=" or "<" or "<=") return null;

            TypedReading? Read(Value? value)
            {
                return value switch
                {
                    TypedReading typed => typed,
                    Scalar { IsPredicate: true } flag => new(CellKind.Boolean, CurrentReading(flag).Resolve),
                    DateLiteral date => new(CellKind.Date, _ => new MemberDate(date.Value)),
                    Scalar { Body: Integer } => new(CellKind.Integer, AsReading(value).Resolve),
                    Scalar or AxisCalculation => new(CellKind.Number, AsReading(value).Resolve),
                    _ => null
                };
            }

            if (Read(first) is not { } left) return null;
            var right = Read(second);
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
                ("floor", CellKind.Integer or CellKind.Number, null) => Apply(ScalarFunction.Floor, CellKind.Integer),
                ("ln", CellKind.Integer or CellKind.Number, null) => Apply(ScalarFunction.Log, CellKind.Number),
                ("exp", CellKind.Integer or CellKind.Number, null) => Apply(ScalarFunction.Exp, CellKind.Number),
                ("^", CellKind.Integer or CellKind.Number, CellKind.Integer or CellKind.Number) => Apply(ScalarFunction.Power, CellKind.Number),
                ("and", CellKind.Boolean, CellKind.Boolean) => Apply(ScalarFunction.And),
                ("or", CellKind.Boolean, CellKind.Boolean) => Apply(ScalarFunction.Or),
                ("not", CellKind.Boolean, null) => Apply(ScalarFunction.Not),
                ("missing", _, null) => Apply(ScalarFunction.Missing),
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
