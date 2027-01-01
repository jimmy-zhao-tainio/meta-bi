namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    // A projection may wrap an occurrence in records before returning it.
    // Retain its exact population (including any order, ties and filters).
    // A key or a computed value does not carry the member's identity.
    private sealed record ProjectedItems(Value Source, ItemShape Element) : Value
    {
        internal Value? Field(string name) => Element.Fields?.GetValueOrDefault(name) switch
        {
            { Fields: not null } nested => new ProjectedItems(Source, nested),
            { Domain: not null } => Source,
            _ => null
        };
    }

    private sealed partial class Projection
    {
        private ItemShape? MemberShape(Value? source)
        {
            if (source is ProjectedItems items) return items.Element;
            var role = source switch
            {
                RoleSequence order => order.Axis,
                RoleSlice slice => slice.Sequence.Axis,
                MixedPopulation mixed => mixed.Carrier,
                RolePopulation members => members.Role,
                SelectedRole selected => selected.Role,
                RankedDomain rank => rank.Role,
                Captured saved => saved.Population.Role,
                _ => null
            };
            if (role == null) return null;
            var domain = model.AnalysisRoleDomainList.Single(r => r.AnalysisRole.AnalysisSymbol.Name == role);
            return new(source is MixedPopulation ? null : role, domain.AnalysisRole.Domain.Name);
        }

        // A member is a lexical value. The target iterators also change a
        // coordinate, so capture the parts which must see the enclosing cell
        // before descending into the native iteration.
        private Value? MemberTraversal(Value? source, Symbol variable, Term body, Frame frame, int depth)
        {
            if (source == null || MemberShape(source) is not { } input) return null;
            ItemShape? Project(Term term) => ItemShape.Project(term, variable.Name, input, declarations);
            var members = source is ProjectedItems items ? items.Source : source;
            if (Project(body) is { } result)
                return result.Fields == null ? members : new ProjectedItems(members, result);

            bool Local(Term term) => term is Symbol s && plan.Links[s] == plan.Links[variable];
            bool UsesLocal(Term term) => term switch
            {
                Call c => c.Arguments.Any(a => UsesLocal(a.Value)),
                Property p => UsesLocal(p.Subject),
                _ => Local(term)
            };
            string? Target(Term term) => term is Call { Operation: "scope", Arguments:
                [_, { Name: { } role, Value: var member }] } && Project(member)?.Domain != null ? role : null;

            var target = Target(body);
            var population = TraversalPopulation(members, target);
            if (population == null) return null;
            if (target == population.Role && body is Call transfer && !UsesLocal(transfer.Arguments[0].Value))
                return RoleSeries(population, Bind(transfer.Arguments[0].Value, frame, depth + 1));
            var captures = new List<Func<MetaAnalyticsModel, MemberExpression, MemberExpression>>();
            var key = Key(model, DomainTable(model, population.Role));
            Value? Read(Term term)
            {
                if (!UsesLocal(term))
                {
                    var value = Bind(term, frame, depth + 1);
                    return value is Scalar { Body: Integer } ? value : Capture(value, captures);
                }
                if (term is Property p && Project(p.Subject)?.Domain != null) return AttributeValue(RowAttribute(key, p.Name));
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

            var series = SetSeries(population.Resolve, IteratedReading(Read(body), key));
            if (captures.Count == 0) return series;
            return new MemberSeries(op =>
            {
                var reduced = series.Reduce(op);
                if (op == SetOperation.Count) return reduced;
                return new(m =>
                {
                    var result = reduced.Resolve(m);
                    for (int i = captures.Count - 1; i >= 0; i--) result = captures[i](m, result);
                    return result;
                });
            });
        }
    }
}
