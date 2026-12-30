namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record Instant(DateTime Utc) : Value;
    private sealed record Offset(TimeSpan Value) : Value;
    private sealed record KeySet(string Role, Attribute Key, IReadOnlyList<int> Keys) : Value;
    private sealed record BoundText(string Text) : TypedReading(CellKind.Text, _ => new MemberText(Text));

    private sealed partial class Projection
    {
        private Fields SessionFields(SessionBinding session)
        {
            var key = Key(model, DomainTable(model, session.RegionRole));
            if (key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                throw new InvalidOperationException("Session regions require integer member keys.");
            return new(new()
            {
                ["now"] = new Instant(session.Now.UtcDateTime),
                ["timezone"] = new Offset(session.Now.Offset),
                ["culture"] = new BoundText(session.Culture),
                ["user"] = new Fields(new()
                {
                    ["currency"] = new BoundText(session.Currency),
                    ["regions"] = new KeySet(session.RegionRole, key, session.Regions.Distinct().ToArray())
                })
            });
        }

        // Resolve identities here. Both the amount and its rate remain live
        // measure readings, even when a period has no matching quote.
        private AxisCalculation Converted(Scalar amount, string code, string role)
        {
            if (bindings?.ExchangeRate is not { } rates || rates.PeriodRole != role ||
                !rates.CurrencyKeys.TryGetValue(code, out var currencyKey) ||
                globals.GetValueOrDefault(rates.Measure) is not Scalar factor)
                throw new InvalidOperationException($"Expected an exchange rate for '{code}' at '{role}'.");
            var period = Key(model, DomainTable(model, role));
            var currency = Key(model, model.TableList.Single(t => t.Name == rates.CurrencyDimension));
            if (period == currency || period.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                currency.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                throw new InvalidOperationException("Conversion requires distinct integer period and currency keys.");
            var value = ReadingOperand(amount, period);
            var rate = ReadingOperand(factor, period, currency);
            return new(m => new MemberArithmetic(
                new FixedMemberReading(MeasureId(m, value), period.Id, rates.PeriodKey),
                MemberOperator.Multiply,
                new FixedMemberReading(MeasureId(m, rate), period.Id, rates.PeriodKey)
                {
                    Additional = [new(currency.Id, currencyKey)]
                }));
        }
    }
}
