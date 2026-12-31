namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private TypedReading? DateOperation(Call call, Frame frame, int depth)
        {
            CalendarFunction? function = call.Operation switch
            {
                "year" => CalendarFunction.Year,
                "month" => CalendarFunction.Month,
                "day" => CalendarFunction.Day,
                "monthStart" => CalendarFunction.MonthStart,
                "monthEnd" => CalendarFunction.MonthEnd,
                "shiftMonths" => CalendarFunction.ShiftMonths,
                "daysBetween" => CalendarFunction.DaysBetween,
                _ => null
            };
            if (function is not { } op) return null;

            var binary = op is CalendarFunction.ShiftMonths or CalendarFunction.DaysBetween;
            if (call.Arguments.Count != (binary ? 2 : 1) || call.Arguments.Any(a => a.Name != null))
                throw new InvalidOperationException($"Invalid arguments for '{call.Operation}'.");

            AxisCalculation Argument(int index, CellKind kind)
            {
                var value = Bind(call.Arguments[index].Value, frame, depth + 1);
                return value switch
                {
                    TypedReading typed when typed.Kind == kind => typed,
                    DateLiteral date when kind == CellKind.Date => new(_ => new MemberDate(date.Value)),
                    Scalar { Body: Integer } when kind == CellKind.Integer => AsReading(value),
                    _ => throw new InvalidOperationException($"Argument {index + 1} of '{call.Operation}' requires {kind}.")
                };
            }

            var first = Argument(0, CellKind.Date);
            var other = op switch
            {
                CalendarFunction.ShiftMonths => Argument(1, CellKind.Integer),
                CalendarFunction.DaysBetween => Argument(1, CellKind.Date),
                _ => null
            };
            var result = op is CalendarFunction.MonthStart or CalendarFunction.MonthEnd or CalendarFunction.ShiftMonths
                ? CellKind.Date : CellKind.Integer;
            return new(result, m => new CalendarScalar(op, first.Resolve(m), other?.Resolve(m)));
        }
    }
}
