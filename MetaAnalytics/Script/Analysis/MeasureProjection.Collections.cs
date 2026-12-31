using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    // Only the shape is finite at binding time. Every item can still depend
    // on live measures, selections and the coordinate that consumes the list.
    private sealed record RowList(IReadOnlyList<Value> Items, Value? EmptyShape = null) : Value;

    private sealed partial class Projection
    {
        private Value? CollectionOperation(Call call, Frame frame, int depth)
        {
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            static TypedReading Label(string name) => new(CellKind.Text, _ => new MemberText(name));
            static TypedReading Flag(bool value) => new(CellKind.Boolean, _ => new MemberInteger(value ? 1 : 0));
            // Validate projections of empty inventories without emitting a row.
            static TypedReading Column(CellKind kind) => new(kind, _ =>
                throw new InvalidOperationException("An empty inventory has no current item."));
            if (call is { Operation: "columns", Arguments: [{ Value: Symbol role }] } &&
                !frame.ContainsKey(role.Name) && IsMemberAxis(role.Name))
            {
                var table = DomainTable(model, role.Name);
                return new RowList(model.AttributeList.Where(a => a.Table == table)
                    .OrderBy(a => int.Parse(a.Ordinal, CultureInfo.InvariantCulture))
                    .Select(a => new Fields(new()
                    {
                        ["name"] = Label(a.Name), ["isKey"] = Flag(a.IsKey == "true"),
                        ["nullable"] = Flag(a.IsNullable == "true")
                    })).ToArray());
            }
            if (call is { Operation: "assignments", Arguments: [{ Value: Symbol scenario }] }
                && !frame.ContainsKey(scenario.Name))
                return new RowList(Scenario(scenario.Name, depth).Select(edit => new Fields(new()
                {
                    ["name"] = Label(edit.Key), ["value"] = edit.Value,
                    ["original"] = new AxisCalculation(m => new MemberReading(
                        m.MeasureList.Single(v => v.Name == edit.Key).Id, MemberScope.Current))
                })).ToArray());
            if (call is { Operation: "functions", Arguments.Count: 0 })
            {
                var functions = plan.Declarations.Where(d => d.Kind == Kind.Definition && d.Parameters.Count > 0)
                    .OrderBy(d => d.Name, StringComparer.Ordinal)
                    .Select(d => new Fields(new()
                    {
                        ["name"] = Label(d.Name),
                        ["parameters"] = new RowList(d.Parameters.Select(p => new Fields(new()
                        {
                            ["name"] = Label(p.Name), ["type"] = Label(p.Type)
                        })).ToArray())
                    })).ToArray();
                if (functions.Length > 0) return new RowList(functions);
                var parameter = new Fields(new()
                {
                    ["name"] = Column(CellKind.Text), ["type"] = Column(CellKind.Text)
                });
                return new RowList([], new Fields(new()
                {
                    ["name"] = Column(CellKind.Text), ["parameters"] = new RowList([], parameter)
                }));
            }
            if (call is { Operation: "measures", Arguments.Count: 0 })
            {
                // Inspect the input module, before any analysis helpers are published.
                var measures = model.MeasureList.Where(m => m.IsHidden != "true" && facts.ContainsKey(m.Table.Name))
                    .OrderBy(m => m.Name, StringComparer.Ordinal)
                    .Select(m => new Fields(new()
                    {
                        ["name"] = Label(m.Name), ["source"] = Label(m.Table.Name),
                        ["calculated"] = Flag(m.AggregateFunction == null),
                        ["value"] = new Scalar(new Reference(Name(m.Name)), m.Table.Name)
                    })).ToArray();
                if (measures.Length > 0) return new RowList(measures);
                return new RowList([], new Fields(new()
                {
                    ["name"] = Column(CellKind.Text), ["source"] = Column(CellKind.Text),
                    ["calculated"] = Column(CellKind.Boolean), ["value"] = Column(CellKind.Number)
                }));
            }
            if (call.Operation == "rows")
            {
                var records = call.Arguments.Select(arg => Read(arg.Value) as Fields ??
                    throw new InvalidOperationException("Each row needs named fields.")).ToArray();
                if (records.Length == 0 || records.Any(row =>
                    !records[0].Members.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(row.Members.Keys)
                    || row.Members.Values.Any(v => v == null)))
                    throw new InvalidOperationException("All rows must supply the same fields.");
                return new RowList(records);
            }
            if (call is { Operation: "for", Arguments: [{ Value: Symbol variable }, var input, var expression] })
            {
                var source = Read(input.Value);
                if (source is not RowList rows)
                    return MemberTraversal(source, variable, expression.Value, frame, depth);
                Value ProjectRow(Value row) =>
                    Bind(expression.Value, new Frame(frame) { [variable.Name] = row }, depth + 1)
                    ?? throw new InvalidOperationException("Unsupported expression in a row projection.");
                return new RowList(rows.Items.Select(ProjectRow).ToArray(),
                    rows.EmptyShape == null ? null : ProjectRow(rows.EmptyShape));
            }

            if (call.Operation is not ("count" or "sum" or "mean" or "join") ||
                call.Arguments is not [var subject, ..] ||
                subject.Value is not (Symbol or Property or Call { Operation: "for" or "rows" or "measures" or "columns" or "functions" or "assignments" })
                    && !(subject.Value is Call use && declarations.GetValueOrDefault(use.Operation)?.IsCallable == true) ||
                Read(subject.Value) is not RowList series) return null;
            if (call.Operation == "count")
                return new TypedReading(CellKind.Integer, _ => new MemberInteger(series.Items.Count));

            // Combine in a balanced tree so expression depth grows logarithmically.
            static MemberExpression Fold(MemberExpression[] entries, Func<MemberExpression, MemberExpression, MemberExpression> merge)
            {
                MemberExpression Part(int start, int count) => count == 1 ? entries[start] :
                    merge(Part(start, count / 2), Part(start + count / 2, count - count / 2));
                return Part(0, entries.Length);
            }
            if (call.Operation == "join")
            {
                if (call.Arguments[1].Value is not TextValue delimiter ||
                    series.Items.Any(v => v is not TypedReading { Kind: CellKind.Text }) ||
                    series.EmptyShape is not (null or TypedReading { Kind: CellKind.Text }))
                    throw new InvalidOperationException("Expected a sequence of text and a literal separator.");
                return new TypedReading(CellKind.Text, m => series.Items.Count == 0 ? new MemberEmpty() :
                    Fold(series.Items.Cast<TypedReading>().Select(v => v.Resolve(m)).ToArray(), (a, b) =>
                        new MemberFunction(ScalarFunction.Concat, a,
                            new MemberFunction(ScalarFunction.Concat, new MemberText(delimiter.Value), b))));
            }
            if (series.EmptyShape != null) _ = AsReading(series.EmptyShape);
            var terms = series.Items.Select(AsReading).ToArray();
            return new AxisCalculation(m =>
            {
                if (terms.Length == 0) return new MemberEmpty();
                var cells = terms.Select(item => item.Resolve(m)).ToArray();
                MemberExpression Add(MemberExpression a, MemberExpression b) =>
                    new MemberArithmetic(a, MemberOperator.Add, b) { MissingAsZero = true };
                var total = Fold(cells, Add);
                var count = Fold(cells.Select(cell => (MemberExpression)new MemberChoice(
                    new MemberFunction(ScalarFunction.Missing, cell), new MemberInteger(0), new MemberInteger(1))).ToArray(), Add);
                return call.Operation == "mean" ? new MemberRatio(total, count) :
                    new MemberChoice(new MemberFunction(ScalarFunction.Equal, count, new MemberInteger(0)),
                        new MemberEmpty(), total);
            });
        }
    }
}
