namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        // A member is a lexical value. The target iterators also change a
        // coordinate, so capture the parts which must see the enclosing cell
        // before descending into the native iteration.
        private Value? MemberTraversal(Value? source, Symbol variable, Term body, Frame frame, int depth)
        {
            bool Local(Term term) => term is Symbol s && plan.Links[s] == plan.Links[variable];
            bool UsesLocal(Term term) => term switch
            {
                Call c => c.Arguments.Any(a => UsesLocal(a.Value)),
                Property p => UsesLocal(p.Subject),
                _ => Local(term)
            };
            string? Target(Term term) => term is Call { Operation: "scope", Arguments:
                [_, { Name: { } role, Value: var member }] } && Local(member) ? role : null;

            var population = TraversalPopulation(source, Target(body));
            if (population == null) return null;
            if (Local(body)) return source;
            var captures = new List<Func<MetaAnalyticsModel, MemberExpression, MemberExpression>>();
            var key = Key(model, DomainTable(model, population.Role));
            Value? Read(Term term)
            {
                if (!UsesLocal(term))
                {
                    var value = Bind(term, frame, depth + 1);
                    return value is Scalar { Body: Integer } ? value : Capture(value, captures);
                }
                if (term is Property p && Local(p.Subject)) return AttributeValue(RowAttribute(key, p.Name));
                if (term is Call { Operation: "+" or "-" or "*" or "/", Arguments: [var a, var b] } op)
                    return MemberArithmeticValue(op.Operation, Read(a.Value), Read(b.Value));
                if (Target(term) is { } role && term is Call scope && !UsesLocal(scope.Arguments[0].Value))
                {
                    var operand = Bind(scope.Arguments[0].Value, frame, depth + 1);
                    if (role == population.Role) return operand;
                    var reference = Transfer(role, population.Role);
                    var reading = AsReading(operand);
                    return new AxisCalculation(m => new InContext(reading.Resolve(m), [reference]));
                }
                throw new InvalidOperationException($"Unsupported use of local member '{variable.Name}'.");
            }

            var item = IteratedReading(Read(body), key);
            return new MemberSeries(op => new(m =>
            {
                MemberExpression result = new SetReading(population.Resolve(m), op, item.Resolve(m));
                for (int i = captures.Count - 1; i >= 0; i--) result = captures[i](m, result);
                return result;
            }));
        }
    }
}
