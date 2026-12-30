namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record ParentMap(Attribute Key, Attribute Parent, HierarchyBinding Storage) : Value;
    private sealed record Family(ParentMap Map, Kin Relation) : Value;

    private sealed partial class Projection
    {
        private Value? FamilyOperation(Call call, Frame frame, int depth)
        {
            if (members == null || bindings?.Hierarchies.Count is not > 0) return null;
            var role = members.Axis;
            if (call is { Operation: "hierarchy", Arguments: [{ Value: Symbol node },
                    { Value: Property { Subject: Symbol owner } field }] } && node.Name == role &&
                owner.Name == role && !frame.ContainsKey(role))
            {
                var storage = bindings.Hierarchies.Single(b => b.Role == role);
                var key = Key(model, DomainTable(model, role));
                var parent = RowAttribute(key, field.Name);
                if (key == parent || key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                    parent.DataTypeId != key.DataTypeId || storage.MaxDepth <= 0 || storage.MaxDepth > Expression.MaxDepth)
                    throw new InvalidOperationException("Expected a bounded hierarchy with matching integer parent keys.");
                return new ParentMap(key, parent, storage);
            }
            if (call is { Operation: "ancestors" or "descendants" or "siblings", Arguments: [{ Value: Symbol axis }] }
                && axis.Name == role && !frame.ContainsKey(role))
            {
                var declaration = declarations.Values.SingleOrDefault(d => d.Kind == Kind.Definition && d.Parameters.Count == 0
                    && d.Body is Call { Operation: "hierarchy", Arguments: [{ Value: Symbol a }, _] } && a.Name == role);
                if (declaration == null || Global(declaration.Name, depth + 1) is not ParentMap map)
                    throw new InvalidOperationException($"Expected one hierarchy for '{role}'.");
                return new Family(map, call.Operation switch
                {
                    "descendants" => Kin.Descendants, "siblings" => Kin.Siblings, _ => Kin.Ancestors
                });
            }
            if (call is { Operation: "scope", Arguments: [var subject, { Name: { } dimension } selection] } &&
                dimension == role && Bind(selection.Value, frame, depth + 1) is Family set &&
                Bind(subject.Value, frame, depth + 1) is Scalar amount)
                return ReadFamily(set, amount);
            return null;
        }

        private AxisCalculation ReadFamily(Family family, Scalar? amount)
        {
            var (key, parent, storage) = family.Map;
            Token? operand = amount == null ? null : ReadingOperand(amount, key);
            return new(m =>
            {
                var id = operand == null ? null : MeasureId(m, operand.Value);
                if (id != null && !m.SumAggregateFunctionList.Any(s =>
                    s.AggregateFunction == m.MeasureList.Single(a => a.Id == id).AggregateFunction))
                    throw new InvalidOperationException("Family totals require additive measures.");
                return new FamilyReading(key.Id, parent.Id, storage.RootMarker, storage.MaxDepth, family.Relation, id);
            });
        }
    }
}
