using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private PendingReport MatrixReport(string name, Call show, Term by, Call values, Func<Symbol, Value?> consume)
        {
            var clauses = show.Arguments.Skip(2).ToDictionary(a => a.Name!, a => a.Value);
            if (clauses.Keys.Any(k => k is not ("across" or "where" or "keep" or "order" or "subtotal" or "total")))
                throw new InvalidOperationException($"Unsupported matrix clause in '{name}'.");

            static string Role(Term t) => t is Symbol s ? s.Name :
                throw new InvalidOperationException("A matrix axis must be a named role.");
            static string[] Roles(Term? t) => t switch
            {
                null => [],
                Call { Operation: "tuple" } tuple => tuple.Arguments.Select(a => Role(a.Value)).ToArray(),
                _ => [Role(t)]
            };
            var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var keys = new Dictionary<string, Attribute>(StringComparer.Ordinal);
            ReportAxis Axis(string role)
            {
                if (!labels.Add(role)) throw new InvalidOperationException($"Duplicate axis '{role}'.");
                var key = Key(model, DomainTable(model, role));
                if (key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                    throw new InvalidOperationException($"Matrix role '{role}' requires an integer key.");
                keys.Add(role, key);
                return new(role, key.Id);
            }
            var rows = Roles(by).Select(Axis).ToArray();
            var columns = Roles(clauses.GetValueOrDefault("across")).Select(Axis).ToArray();
            var sourceKeys = keys.Values.ToArray();
            Token Reading(Symbol s) => consume(s) is Scalar { Fact: not null } amount
                ? ReadingOperand(amount, sourceKeys)
                : throw new InvalidOperationException($"Expected a measure for '{s.Name}'.");

            Dictionary<string, Token> fields = new(StringComparer.Ordinal);
            foreach (var item in values.Arguments)
            {
                if (item.Value is not Symbol symbol || !labels.Add(symbol.Name))
                    throw new InvalidOperationException("Expected distinct measure names in a matrix.");
                fields.Add(symbol.Name, Reading(symbol));
            }
            MatrixRange? range = null;
            if (clauses.TryGetValue("where", out var filter))
            {
                if (filter is not Call { Operation: "in", Arguments: [{ Value: Symbol axis },
                    { Value: Call { Operation: "..", Arguments: [var low, var high] } }] } ||
                    !columns.Any(c => c.Name == axis.Name) || !TryInteger(low.Value, out int a) || !TryInteger(high.Value, out int b))
                    throw new InvalidOperationException("Expected an inclusive range on a column role.");
                range = new(keys[axis.Name].Id, a, b);
            }

            Func<MetaAnalyticsModel, MatrixTest>? test = null;
            if (clauses.TryGetValue("keep", out var predicate))
            {
                if (predicate is not Call { Operation: ">" or ">=" or "<" or "<=" or "=" or "!=",
                    Arguments: [{ Value: Symbol s }, { Value: Number n }] } comparison ||
                    !decimal.TryParse(n.Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var threshold))
                    throw new InvalidOperationException("Expected a comparison between a measure and a number.");
                var token = Reading(s);
                test = m => new(MeasureId(m, token), comparison.Operation, threshold);
            }

            Func<MetaAnalyticsModel, MatrixOrder>? order = null;
            if (clauses.TryGetValue("order", out var ordering))
            {
                if (ordering is not Call { Operation: "ordered", Arguments: [
                    { Value: Symbol axis }, { Value: Call { Operation: "asc" or "desc", Arguments: [{ Value: Symbol score }] } sort },
                    ..] } call || axis.Name != rows[^1].Name || !fields.TryGetValue(score.Name, out var token) ||
                    !(rows.Length == 1 && call.Arguments.Count == 2 ||
                      rows.Length > 1 && call.Arguments is [_, _, { Name: "within", Value: Symbol parent }] && parent.Name == rows[^2].Name))
                    throw new InvalidOperationException("Order the last row role by a displayed measure within its parent.");
                var position = InputOrder(axis.Name, keys[axis.Name].Table, "Matrix ordering");
                order = m => new(MeasureId(m, token), sort.Operation == "desc", position.Id);
            }

            List<int> depths = [];
            foreach (var role in Roles(clauses.GetValueOrDefault("subtotal")))
            {
                int depth = Array.FindIndex(rows, r => r.Name == role) + 1;
                if (depth == 0 || depth == rows.Length || depths.Contains(depth))
                    throw new InvalidOperationException("A subtotal must retain a distinct parent row role.");
                depths.Add(depth);
            }
            if (clauses.ContainsKey("total")) depths.Add(0);
            return new(m => new MeasureReport(name, rows[0], fields.Select(p =>
                new MeasureColumn(p.Key, MeasureId(m, p.Value))).ToArray())
            {
                AdditionalRows = rows[1..],
                Matrix = new(columns, range, test?.Invoke(m), order?.Invoke(m), depths.ToArray())
            });
        }
    }
}
