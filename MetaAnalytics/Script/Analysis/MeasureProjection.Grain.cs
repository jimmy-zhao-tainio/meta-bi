namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record FactRow(Table Fact) : Value;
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

        private Scalar? RowField(Table fact, string name)
        {
            var field = model.AttributeList.SingleOrDefault(a => a.Table == fact && a.Name == name);
            if (field == null || !ScriptModelBuilder.SupportsAggregate("sum", field)) return null;
            return new(new Aggregate(Name("sum"), Name(fact.Name), Name(name), field.IsNullable == "true"), fact.Name);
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
                var locals = new Frame(frame) { [variable.Name] = new FactRow(fact) };
                if (Bind(body.Value, locals, depth + 1) is not Scalar value || value.Fact != fact.Name) return null;
                return ReduceAt(value, routes[0].ToTable, call.Operation == "sum" ? RoleOperationKind.Sum : RoleOperationKind.Mean);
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
