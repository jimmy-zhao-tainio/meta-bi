namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record DateLiteral(DateOnly Value) : Value;
    private sealed record MemberRow(Attribute Key) : Value;
    private sealed record Sequence(EntitySet Rows, IReadOnlyList<MemberSort> Keys) : Value
    {
        internal MemberSequence Resolve(MetaAnalyticsModel m) => new(Rows.Resolve(m), Keys);
    }
    private sealed record AtPosition(Sequence Source, int Index) : Value;
    private sealed record PickedField(AtPosition Row, Attribute Column, DateOnly? DaysUntil = null)
        : TypedReading(DaysUntil == null ? Projection.AttributeKind(Column) : CellKind.Integer,
            m => new PositionReading(Row.Source.Resolve(m), Row.Index, Column.Id, DaysUntil));
    private sealed record MemberCount(EntitySet Rows, Attribute? Distinct = null)
        : TypedReading(CellKind.Integer, m => new SetReading(Rows.Resolve(m), SetOperation.Count,
            DistinctAttributeId: Distinct?.Id));

    private sealed partial class Projection
    {
        private Attribute RowAttribute(Attribute key, string name) =>
            model.AttributeList.SingleOrDefault(a => a.Table == key.Table && a.Name == name && a.IsNullable != "true")
            ?? throw new InvalidOperationException($"Expected a non-null field '{name}' on '{key.Table.Name}'.");

        private Value? SequenceOperation(Call call, Frame frame, int depth)
        {
            if (bindings?.Members.Count is not > 0) return null;
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            if (call is { Operation: "ordered", Arguments: [var input, _, ..] } &&
                Read(input.Value) is EntitySet rows)
            {
                List<MemberSort> keys = [];
                foreach (var argument in call.Arguments.Skip(1))
                {
                    if (argument is not { Name: null, Value: Call { Operation: "asc" or "desc", Arguments: [var key] } sort }
                        || Read(key.Value) is not MemberField { Attribute: { } attribute }
                        || attribute.Table != rows.Key.Table || attribute.IsNullable == "true")
                        throw new InvalidOperationException("Expected an order over non-null fields of one member.");
                    keys.Add(new(attribute.Id, sort.Operation == "desc"));
                }
                var position = InputOrder(rows.Input, rows.Key.Table, "Stable ordering");
                keys.Add(new(position.Id, false));
                if (rows.Fact is { } source)
                {
                    var count = Occurrences(source);
                    var original = rows;
                    rows = original with { Selection = m => new MemberIntersection(original.Resolve(m),
                        new ObservedMembers(original.Key.Id, MeasureId(m, count))) };
                }
                return new Sequence(rows, keys);
            }
            if (call is { Operation: "first" or "last", Arguments: [{ Value: Symbol variable }, var collection] })
            {
                Term domain = collection.Value;
                while (domain is Call { Operation: "ordered" or "where", Arguments: [var root, ..] }) domain = root.Value;
                if (domain is not Symbol || Read(domain) is not EntitySet baseSet) return null;
                var locals = new Frame(frame) { [variable.Name] = new MemberRow(baseSet.Key) };
                if (Bind(collection.Value, locals, depth + 1) is Sequence candidates)
                    return new AtPosition(candidates, call.Operation == "last" ? -1 : 1);
            }
            if (call is { Operation: "scope", Arguments: [var sourceTerm, { Name: null } index] } &&
                TryInteger(index.Value, out int i) && i > 0 && Read(sourceTerm.Value) is Sequence ordered)
                return new AtPosition(ordered, i);
            if (call is { Operation: "-", Arguments: [{ Value: Symbol inputDate }, var b] } && Read(inputDate) is DateLiteral date &&
                Read(b.Value) is PickedField { Column.DataTypeId: "meta:type:Date", DaysUntil: null } field)
                return new PickedField(field.Row, field.Column, date.Value);
            if (call is { Operation: "count", Arguments: [var term] })
            {
                if (term.Value is Call { Operation: "distinct", Arguments: [{ Value: Property prop }] } &&
                    Read(prop.Subject) is Sequence distinct)
                    return new MemberCount(distinct.Rows, RowAttribute(distinct.Rows.Key, prop.Name));
                if (Read(term.Value) is Sequence series) return new MemberCount(series.Rows);
            }
            if (call is { Operation: "where", Arguments: [var journey,
                    { Value: Call { Operation: ">", Arguments: [
                        { Value: Call { Operation: "occurrence", Arguments: [var group] } }, var skip] } }] } &&
                Read(journey.Value) is Sequence trips && Read(group.Value) is MemberField by &&
                by.Attribute.Table == trips.Rows.Key.Table && by.Attribute.IsNullable != "true" &&
                TryInteger(skip.Value, out int n) && n >= 0)
                return trips.Rows with { Selection = m => new LaterOccurrences(trips.Resolve(m), by.Attribute.Id, n) };
            return null;
        }
    }
}
