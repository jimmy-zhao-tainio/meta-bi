namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record FactRow(Table Fact) : Value
    {
        // A row field and an outer aggregate may name exactly the same column.
        // Only occurrences reached through this variable move to row grain.
        internal HashSet<Expression> Fields { get; } = new(ReferenceEqualityComparer.Instance);
    }

    [Flags]
    private enum Grain { Constant = 0, Row = 1, Outer = 2 }

    private sealed record OrderedReading(Scalar Amount, Attribute Key, Attribute Position, bool Last) : Value;

    private sealed partial class Projection
    {
        private Relationship DirectLink(Scalar value, Table target)
        {
            var fact = facts[value.Fact!];
            var links = model.RelationshipList.Where(r => r.FromTable == fact && r.ToTable == target &&
                ScriptRelationships.IsDirect(model, r)).ToArray();
            if (links.Length != 1)
                throw new InvalidOperationException($"Expected one regular key relationship from '{fact.Name}' to '{target.Name}'.");
            return links[0];
        }

        private static void RequireOrderedKey(Attribute key)
        {
            if (key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                throw new InvalidOperationException($"Previous requires an ordered integer key on '{key.Table.Name}'.");
        }

        private Scalar ReduceAt(Scalar value, Table target, RoleOperationKind operation, RankedDomain? ranked = null)
        {
            var link = DirectLink(value, target);
            if (operation == RoleOperationKind.Previous) RequireOrderedKey(link.ToAttribute);
            return new Scalar(new DomainReading(Operand(value), link, operation,
                ranked == null ? null : Operand(ranked.ModelScore ??
                    throw new InvalidOperationException("This ranking requires a report.")), ranked?.Count), value.Fact);
        }

        private Table? BoundFact(string input, Frame frame) =>
            !frame.ContainsKey(input) && bindings?.Facts.SingleOrDefault(f => f.Input == input) is { } binding
                ? facts[binding.Table] : null;

        private Scalar? RowField(Table fact, string name, FactRow? row = null)
        {
            var field = model.AttributeList.SingleOrDefault(a => a.Table == fact && a.Name == name);
            if (field == null || !ScriptModelBuilder.SupportsAggregate("sum", field)) return null;
            var aggregate = new Aggregate(Name("sum"), Name(fact.Name), Name(name), field.IsNullable == "true");
            row?.Fields.Add(aggregate);
            return new(aggregate, fact.Name);
        }

        private Scalar FoldRows(FactRow row, Table identity, Expression body, RoleOperationKind operation)
        {
            var fact = row.Fact;
            // Named operands can share a subtree and may hide a row field.
            var dependencies = new Dictionary<Expression, Grain>(ReferenceEqualityComparer.Instance);
            Grain OperandGrain(Token name) => helpers.TryGetValue(name.Text, out var value)
                ? DependsOn(value.Body) : Grain.Outer;
            Grain Scoped(Token name)
            {
                if (OperandGrain(name).HasFlag(Grain.Row))
                    throw new InvalidOperationException("Cannot carry a local row field into another coordinate.");
                return Grain.Outer;
            }
            Grain DependsOn(Expression e)
            {
                if (dependencies.TryGetValue(e, out var known)) return known;
                return dependencies[e] = e switch
                {
                    Integer => Grain.Constant,
                    Aggregate a when row.Fields.Contains(a) => Grain.Row,
                    Reference r => OperandGrain(r.Name),
                    Arithmetic a => DependsOn(a.Left) | DependsOn(a.Right),
                    Choice c => DependsOn(c.Left) | DependsOn(c.Right) | DependsOn(c.Yes) |
                        (c.No == null ? Grain.Constant : DependsOn(c.No)),
                    DomainReading d => Scoped(d.Source) | (d.Score is Token score ? Scoped(score) : Grain.Constant),
                    CalendarReading c => Scoped(c.Source),
                    PopulationReading p => Scoped(p.Source),
                    OrderValue o => Scoped(o.Source),
                    _ => Grain.Outer
                };
            }

            Expression Reduce(Expression e)
            {
                var grain = DependsOn(e);
                if (grain == Grain.Row)
                    return ReduceAt(new Scalar(e, fact.Name), identity, operation).Body;
                if (!grain.HasFlag(Grain.Row))
                {
                    var count = RowCountOf(fact).Body;
                    var repeated = operation == RoleOperationKind.Sum ? new Arithmetic(Name("*"), count, e) : e;
                    return new Choice(Name(">"), count, new Integer(Name("0")), repeated, null);
                }

                // Products and ratios with a fixed factor preserve the set of
                // present rows, or yield missing throughout. A fixed addend
                // would require the number of present terms in each cell.
                if (e is Arithmetic a && a.Op.Text is "*" or "/")
                {
                    if (!DependsOn(a.Right).HasFlag(Grain.Row)) return a with { Left = Reduce(a.Left) };
                    if (a.Op.Text == "*" && !DependsOn(a.Left).HasFlag(Grain.Row))
                        return a with { Right = Reduce(a.Right) };
                }
                throw new InvalidOperationException("Cannot preserve the outer reading in this row calculation.");
            }

            return new(Reduce(body), fact.Name);
        }

        private Value? GrainOperation(Call call, Frame frame, int depth)
        {
            if (call is { Operation: "sum" or "mean", Arguments: [{ Value: Call { Operation: "for",
                Arguments: [{ Value: Symbol variable }, { Value: Symbol source }, var body] } }] } &&
                BoundFact(source.Name, frame) is { } fact)
            {
                // A row field is a singleton sum only at the identity of this fact.
                // A many-to-one link (e.g. the order of a line) cannot stand in for it.
                var identity = Key(model, fact);
                var routes = model.RelationshipList.Where(r => r.FromAttribute == identity &&
                    ScriptRelationships.IsDirect(model, r)).ToArray();
                if (routes.Length != 1)
                    throw new InvalidOperationException($"Iteration over '{source.Name}' needs a dimension keyed by its row identity.");
                var row = new FactRow(fact);
                var locals = new Frame(frame) { [variable.Name] = row };
                if (Bind(body.Value, locals, depth + 1) is not Scalar value || value.Fact != fact.Name) return null;
                return FoldRows(row, routes[0].ToTable, value.Body,
                    call.Operation == "sum" ? RoleOperationKind.Sum : RoleOperationKind.Mean);
            }

            if (call is not { Operation: "over", Arguments: [var subject, { Value: Symbol axis }, { Value: Symbol method }] }
                || frame.ContainsKey(axis.Name)) return null;
            var target = DomainTable(model, axis.Name);
            if (subject.Value is Property { Subject: Symbol input } field && BoundFact(input.Name, frame) is { } table)
            {
                // Fold the raw column at the innermost axis before evaluating
                // any further reductions on the resulting member readings.
                if (method.Name != "sum" || RowField(table, field.Name) is not { } amount) return null;
                return ReduceAt(amount, target, RoleOperationKind.Sum);
            }
            if (Bind(subject.Value, frame, depth + 1) is not Scalar { Fact: not null } level) return null;
            if (method.Name is "sum" or "mean")
                return ReduceAt(level, target, method.Name == "sum" ? RoleOperationKind.Sum : RoleOperationKind.Mean);
            if (method.Name is not ("firstKnown" or "lastKnown")) return null;
            var link = DirectLink(level, target);
            return new OrderedReading(level, link.ToAttribute, InputOrder(axis.Name, target, method.Name), method.Name == "lastKnown");
        }
    }
}
