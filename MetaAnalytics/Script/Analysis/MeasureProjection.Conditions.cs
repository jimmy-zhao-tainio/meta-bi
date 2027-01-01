namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private Scalar RowCountOf(Table source) => new(new Reference(Occurrences(source)), source.Name);

        private Value? Condition(Call call, Frame frame, int depth)
        {
            if (call is { Operation: "if", Arguments: [var testArg, var positive, var negative] })
            {
                var testValue = Bind(testArg.Value, frame, depth + 1);
                if (testValue is TypedReading { Kind: CellKind.Boolean } or Scalar { IsPredicate: true, Body: Reference })
                {
                    Value? Branch(Term term) => term is Symbol("missing") ? null : Bind(term, frame, depth + 1);
                    var a = Branch(positive.Value);
                    var b = Branch(negative.Value);
                    var definition = ChoiceDefinition(DefinitionOf(testValue), (positive.Value, a), (negative.Value, b));
                    // Materialising a model-only branch as a report operand would
                    // publish an extra hidden measure even when no report reads it.
                    if (definition != null && (!query || testValue is Scalar && a is not AxisCalculation && b is not AxisCalculation))
                        return definition;
                    var condition = TypedOperand(testValue)!;
                    AxisCalculation Arm(Term term, Value? value) =>
                        term is Symbol("missing") ? new(_ => new MemberEmpty()) : AsReading(value);
                    var whenTrue = Arm(positive.Value, a);
                    var whenFalse = Arm(negative.Value, b);
                    return new TypedReading(CellKind.Number, m => new MemberChoice(condition.Resolve(m),
                        whenTrue.Resolve(m), whenFalse.Resolve(m))) { Definition = definition };
                }
            }
            // Keep the predicate separate from its numeric result. A comparison
            // with a missing operand must remain unknown, even when inverted.
            var test = call is { Operation: "if", Arguments: [{ Value: Call predicate }, _, _] }
                ? predicate : call;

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

            var comparison = Comparison(op, left, right);
            if (call.Operation != "if") return comparison;
            var yes = call.Arguments[1].Value;
            var no = call.Arguments[2].Value;
            return ChoiceDefinition(comparison, (yes, Bind(yes, frame, depth + 1)), (no, Bind(no, otherwise, depth + 1)));
        }

        private static Scalar Comparison(string op, Scalar left, Scalar right) =>
            new(new Choice(Name(op), left.Body, right.Body, new Integer(Name("1")), new Integer(Name("0"))),
                left.Fact ?? right.Fact, IsPredicate: true);

        private static Scalar? ChoiceDefinition(Scalar? condition, (Term Term, Value? Value) whenTrue,
            (Term Term, Value? Value) whenFalse)
        {
            if (condition is not { IsPredicate: true }) return null;
            // A published comparison already yields 1, 0 or missing. Keep its
            // reference so it is read under the consuming measure's coordinates.
            var (op, left, right) = condition.Body switch
            {
                Choice c => (c.Op.Text, c.Left, c.Right),
                Reference r => ("!=", (Expression)r, new Integer(Name("0"))),
                _ => throw new InvalidOperationException("Expected a comparison or a named predicate.")
            };
            var yes = DefinitionOf(whenTrue.Value);
            var no = DefinitionOf(whenFalse.Value);
            // Only a literal missing branch can be omitted from the model.
            // A report-only branch with no definition is still a real calculation.
            if (no == null && whenFalse.Term is not Symbol("missing")) return null;
            if (yes == null)
            {
                if (whenTrue.Term is not Symbol("missing") || no == null) return null;
                op = op switch { "=" => "!=", "!=" => "=", "<" => ">=", ">" => "<=", "<=" => ">", ">=" => "<",
                    _ => throw new InvalidOperationException("Unknown comparison.") };
                (yes, no) = (no, null);
            }
            return new Scalar(new Choice(Name(op), left, right, yes.Body, no?.Body),
                yes.Fact ?? no?.Fact ?? condition.Fact);
        }
    }
}
