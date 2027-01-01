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

            return null;
        }
    }
}
