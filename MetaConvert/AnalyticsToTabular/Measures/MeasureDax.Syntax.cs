using System.Globalization;
using D = MetaAnalyticsDax;

namespace MetaConvert.AnalyticsToTabular;

public sealed partial class MeasureDax
{
    // A term can be used repeatedly. Each use creates a distinct syntax
    // occurrence, including its arguments, names and operator variants.
    private delegate D.Expression Term(Graph graph);
    private delegate Term Operation(Term left, Term right);

    private sealed class Graph
    {
        private int sequence;
        public readonly D.MetaAnalyticsDaxModel Model = D.MetaAnalyticsDaxModel.CreateEmpty();
        public readonly HashSet<D.Expression> Grouped = new(ReferenceEqualityComparer.Instance);
        public string Id() => (++sequence).ToString(CultureInfo.InvariantCulture);

        public D.Expression Node() => Add(Model.ExpressionList, new() { Id = Id() });

        public D.Identifier Identifier(string name, bool quoted)
        {
            var identifier = Add(Model.IdentifierList, new() { Id = Id(), Name = name });
            if (quoted) Model.QuotedIdentifierList.Add(new() { Id = Id(), Identifier = identifier });
            return identifier;
        }
    }

    private static T Add<T>(List<T> rows, T row)
    {
        rows.Add(row);
        return row;
    }

    private static Term Name(string name, bool quoted = false) => g =>
    {
        var id = g.Identifier(name, quoted);
        return Add(g.Model.NameReferenceList, new() { Id = g.Id(), Expression = g.Node(), Identifier = id }).Expression;
    };

    private static Term Field(string name, string? table = null) => g =>
    {
        var qualifier = table == null ? null : g.Identifier(table, true);
        return Add(g.Model.FieldReferenceList, new()
            { Id = g.Id(), Expression = g.Node(), Name = name, Qualifier = qualifier }).Expression;
    };

    private static Term Text(string value) => g =>
        Add(g.Model.TextLiteralList, new() { Id = g.Id(), Expression = g.Node(), Value = value }).Expression;

    private static int Integer(string value) => int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);

    private static Term Number(int value) => g =>
    {
        var number = Add(g.Model.NumberLiteralList, new()
        {
            Id = g.Id(), Expression = g.Node(), Value = Math.Abs((long)value).ToString(CultureInfo.InvariantCulture)
        });
        if (value >= 0) return number.Expression;
        var sign = Unary(g, number.Expression);
        g.Model.NegativeList.Add(new() { Id = g.Id(), UnaryOperation = sign });
        return sign.Expression;
    };

    private static Term Call(string name, params Term[] arguments) => g =>
    {
        var function = Add(g.Model.FunctionNameList, new() { Id = g.Id(), Name = name });
        var call = Add(g.Model.FunctionCallList, new() { Id = g.Id(), Expression = g.Node(), FunctionName = function });
        D.Argument? prior = null;
        foreach (var argument in arguments)
        {
            var value = argument(g);
            prior = Add(g.Model.ArgumentList, new()
                { Id = g.Id(), FunctionCall = call, PreviousArgument = prior, Value = value });
        }
        return call.Expression;
    };

    private static Term Let(IEnumerable<(string Name, Term Value)> bindings, Term result) => g =>
    {
        var scope = Add(g.Model.VariableScopeList, new() { Id = g.Id(), Expression = g.Node() });
        D.VariableBinding? prior = null;
        foreach (var (name, value) in bindings)
            prior = Add(g.Model.VariableBindingList, new()
                { Id = g.Id(), VariableScope = scope, PreviousBinding = prior, Name = name, Value = value(g) });
        scope.Result = result(g);
        return scope.Expression;
    };

    private static Term Group(Term term) => g =>
    {
        var expression = term(g);
        g.Grouped.Add(expression);
        return expression;
    };

    private static Term Tuple(Term[] values) => values.Length == 1 ? Group(values[0]) : g =>
    {
        var first = values[0](g);
        var row = Add(g.Model.RowConstructorList, new() { Id = g.Id(), Expression = g.Node() });
        var prior = Add(g.Model.RowElementList, new() { Id = g.Id(), RowConstructor = row, Value = first });
        foreach (var value in values.Skip(1))
            prior = Add(g.Model.RowElementList, new()
                { Id = g.Id(), RowConstructor = row, PreviousElement = prior, Value = value(g) });
        return row.Expression;
    };

    private static D.UnaryOperation Unary(Graph g, D.Expression operand)
    {
        var result = g.Node();
        return Add(g.Model.UnaryOperationList, new() { Id = g.Id(), Expression = result, Operand = operand });
    }

    private static Term Not(Term value) => g =>
    {
        var op = Unary(g, value(g));
        g.Model.LogicalNotList.Add(new() { Id = g.Id(), UnaryOperation = op });
        return op.Expression;
    };

    private static Term Binary(Term left, Term right, Action<Graph, D.BinaryOperation> attach) => g =>
    {
        var lhs = left(g);
        var rhs = right(g);
        var result = g.Node();
        var op = Add(g.Model.BinaryOperationList, new() { Id = g.Id(), Expression = result, Left = lhs, Right = rhs });
        attach(g, op);
        return result;
    };

    private static Term Plus(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.AdditionList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term Minus(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.SubtractionList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term Times(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.MultiplicationList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term Equal(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.EqualityList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term StrictEqual(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.StrictEqualityList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term NotEqual(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.InequalityList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term Less(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.LessThanList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term Greater(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.GreaterThanList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term AtMost(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.LessOrEqualList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term AtLeast(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.GreaterOrEqualList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term In(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.MembershipList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term And(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.ConjunctionList.Add(new() { Id = g.Id(), BinaryOperation = b }));
    private static Term Or(Term x, Term y) => Binary(x, y, (g, b) =>
        g.Model.DisjunctionList.Add(new() { Id = g.Id(), BinaryOperation = b }));
}
