namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private Scalar RowCountOf(Table source) => new(new Reference(Occurrences(source)), source.Name);

        private Scalar? Condition(Call call, Frame frame, int depth)
        {
            // Keep the predicate separate from its numeric result. A comparison
            // with a missing operand must remain unknown, even when inverted.
            var test = call;
            Term whenTrue = new Number("1"), whenFalse = new Number("0");
            if (call is { Operation: "if", Arguments: [{ Value: Call predicate }, var a, var b] })
                (test, whenTrue, whenFalse) = (predicate, a.Value, b.Value);

            var otherwise = frame;
            string op;
            Scalar left, right;
            if (test is { Operation: "empty", Arguments: [{ Value: Symbol input }] } &&
                BoundFact(input.Name, frame) is { } source)
            {
                op = "=";
                left = RowCountOf(source);
                right = new(new Integer(Name("0")), source.Name);
            }
            else if (test is { Operation: "any", Arguments: [{ Value: Call { Operation: "missing",
                Arguments: [{ Value: Property { Subject: Symbol rows } property }] } }] } &&
                BoundFact(rows.Name, frame) is { } table &&
                model.AttributeList.SingleOrDefault(a => a.Table == table && a.Name == property.Name) is { } field)
            {
                op = "!=";
                left = RowCountOf(table);
                right = new(new Aggregate(Name("count"), Name(table.Name), Name(field.Name), true), table.Name);
                // Only this branch has proved the column complete. Do not
                // implicitly skip unknown values elsewhere in the script.
                otherwise = new Frame(frame);
                otherwise.Present.Add(field);
            }
            else if (test is { Operation: "=" or "!=" or "<" or ">" or "<=" or ">=",
                Arguments: [{ Name: null } x, { Name: null } y] } &&
                Bind(x.Value, frame, depth + 1) is Scalar lhs && Bind(y.Value, frame, depth + 1) is Scalar rhs)
                (op, left, right) = (test.Operation, lhs, rhs);
            else return null;

            var yes = Bind(whenTrue, frame, depth + 1) as Scalar;
            var no = Bind(whenFalse, otherwise, depth + 1) as Scalar;
            if (no == null && whenFalse is not Symbol("missing")) return null;
            if (yes == null)
            {
                if (whenTrue is not Symbol("missing") || no == null) return null;
                op = op switch { "=" => "!=", "!=" => "=", "<" => ">=", ">" => "<=", "<=" => ">", ">=" => "<",
                    _ => throw new InvalidOperationException("Unknown comparison.") };
                (yes, no) = (no, null);
            }
            return new Scalar(new Choice(Name(op), left.Body, right.Body, yes.Body, no?.Body),
                yes.Fact ?? no?.Fact ?? left.Fact ?? right.Fact, IsPredicate: call.Operation != "if");
        }
    }
}
