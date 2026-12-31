namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    // Civil days need not exist in the bound dimension. An interval is
    // independent of the observations an author later selects with it.
    private sealed record DateInterval(TypedReading Start, TypedReading End) : Value;

    private sealed partial class Projection
    {
        private Value? CalendarOperation(Call call, Frame frame, int depth)
        {
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            if (call.Arguments.Any(a => a.Name != null)) return null;
            if (call is { Operation: "..", Arguments: [var a, var b] } &&
                Read(a.Value) is TypedReading { Kind: CellKind.Date } lo &&
                Read(b.Value) is TypedReading { Kind: CellKind.Date } hi)
                return new DateInterval(lo, hi);

            if (call is { Operation: "through" or "during", Arguments: [{ Value: Property { Subject: Symbol axis } date }, ..] } &&
                !frame.ContainsKey(axis.Name) && IsMemberAxis(axis.Name))
            {
                var key = Key(model, DomainTable(model, axis.Name));
                var field = RowAttribute(key, date.Name);
                if (field.DataTypeId != "meta:type:Date")
                    throw new InvalidOperationException("A timeline requires a date property.");
                var bounds = call.Operation == "through" ? null : Read(call.Arguments[1].Value) as DateInterval
                    ?? throw new InvalidOperationException("during expects a date interval.");
                return new RolePopulation(axis.Name, m => new DatedMembers(key.Id, field.Id,
                    bounds?.Start.Resolve(m), bounds?.End.Resolve(m) ?? new MemberAttribute(field.Id)), ReportOnly: true);
            }

            if (call is { Operation: "at", Arguments: [var range, var index] } &&
                Read(range.Value) is DateInterval days)
            {
                var offset = new MemberInteger(index.Value.AbsolutePosition() - 1);
                return new TypedReading(CellKind.Date, m =>
                {
                    var start = days.Start.Resolve(m);
                    var length = new CalendarScalar(CalendarFunction.DaysBetween, start, days.End.Resolve(m));
                    return new MemberChoice(new MemberFunction(ScalarFunction.LessOrEqual, offset, length),
                        new CalendarScalar(CalendarFunction.AddDays, start, offset), new MemberEmpty());
                });
            }

            if (call is { Operation: "count" or "first" or "last", Arguments: [var span] } &&
                span.Value is Symbol or Call { Operation: ".." } && Read(span.Value) is DateInterval interval)
            {
                return new TypedReading(call.Operation == "count" ? CellKind.Integer : CellKind.Date, m =>
                {
                    var start = interval.Start.Resolve(m);
                    var end = interval.End.Resolve(m);
                    var ordered = new MemberFunction(ScalarFunction.LessOrEqual, start, end);
                    if (call.Operation != "count")
                        return new MemberChoice(ordered, call.Operation == "first" ? start : end, new MemberEmpty());
                    var length = new CalendarScalar(CalendarFunction.DaysBetween, start, end);
                    return new MemberChoice(ordered, new MemberArithmetic(length, MemberOperator.Add, new MemberInteger(1)),
                        new MemberInteger(0));
                });
            }

            if (call is not { Operation: "min" or "max" or "first" or "last", Arguments: [var arg] }) return null;
            bool known = arg.Value is Call { Operation: "known", Arguments.Count: 1 };
            var series = known ? ((Call)arg.Value).Arguments[0].Value : arg.Value;
            if (series is not Call { Operation: "by", Arguments: [var item, var domain] }) return null;
            var rows = domain.Value switch
            {
                Call { Operation: "in", Arguments: [{ Value: Symbol role }, var set] }
                    when PopulationOf(Read(set.Value)) is { } source && role.Name == source.Role => source,
                Call { Operation: "selected" } => PopulationOf(Read(domain.Value)),
                _ => null
            };
            if (rows == null) return null;
            var operand = Read(item.Value);
            var cell = operand as TypedReading ?? new TypedReading(CellKind.Number,
                IteratedReading(operand, Key(model, DomainTable(model, rows.Role))).Resolve);
            if (cell.Kind is CellKind.Text or CellKind.Boolean)
                throw new InvalidOperationException("Expected numeric or date readings.");
            var operation = call.Operation switch
            {
                "min" => SetOperation.Min,
                "max" => SetOperation.Max,
                "first" => known ? SetOperation.FirstKnown : SetOperation.First,
                _ => known ? SetOperation.LastKnown : SetOperation.Last
            };
            return new TypedReading(cell.Kind, m =>
            {
                var source = rows.Resolve(m);
                if (operation is not (SetOperation.Min or SetOperation.Max) && source.Chronology == null)
                    throw new InvalidOperationException("First and last require an ordered population.");
                return new SetReading(source, operation, cell.Resolve(m));
            });
        }
    }
}
