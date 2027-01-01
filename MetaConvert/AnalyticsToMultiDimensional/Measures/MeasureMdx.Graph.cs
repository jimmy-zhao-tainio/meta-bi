using System.Globalization;
using M = MetaAnalyticsMdx;

namespace MetaConvert.AnalyticsToMultiDimensional;

public sealed partial class MeasureMdx
{
    // One expression may be used many times. Each occurrence in a syntax tree
    // needs its own rows, including all its argument and identifier occurrences.
    private delegate M.Expression Expr(Graph graph);

    private sealed class Graph
    {
        public M.MetaAnalyticsMdxModel Model { get; } = M.MetaAnalyticsMdxModel.CreateEmpty();
        public HashSet<M.UnaryOperation> TitleCasePrefixes { get; } = new(ReferenceEqualityComparer.Instance);
        public string Write() => M.MdxSyntax.Write(Model, TitleCasePrefixes);
        private int sequence;
        public string Id() => (++sequence).ToString(CultureInfo.InvariantCulture);

        public M.Expression Node() => Add(Model.ExpressionList, new() { Id = Id() });

        public M.Identifier Name(string text, bool delimited)
        {
            var name = Add(Model.IdentifierList, new() { Id = Id(), Name = text });
            if (delimited) Model.DelimitedIdentifierList.Add(new() { Id = Id(), Identifier = name });
            return name;
        }

        public M.MetaAnalyticsMdxModel Expression(Expr value)
        {
            Model.ExpressionDocumentList.Add(new()
            {
                Id = Id(), Document = Add(Model.DocumentList, new() { Id = Id() }), Expression = value(this)
            });
            return Model;
        }

        public M.MetaAnalyticsMdxModel Member(string name, Expr formula, string? format, bool hidden)
        {
            var scriptId = Id();
            var document = Add(Model.DocumentList, new() { Id = Id() });
            var block = Add(Model.StatementBlockList, new() { Id = Id() });
            var statement = Add(Model.StatementList, new() { Id = Id(), StatementBlock = block });
            var createId = Id();
            var target = Property(Property(Word("CURRENTCUBE"), "Measures", true), name, true);
            var member = Add(Model.CalculationList, new()
            {
                Name = target(this), Formula = formula(this), Id = Id()
            });
            Model.MemberCalculationList.Add(new() { Id = Id(), Calculation = member });
            M.CalculationProperty? previous = null;
            if (format != null) Option("FORMAT_STRING", Text(format, singleQuoted: true));
            if (hidden) Option("VISIBLE", Number(0));
            Model.CreateStatementList.Add(new() { Id = createId, Statement = statement, Calculation = member });
            Model.ScriptDocumentList.Add(new() { Id = scriptId, Document = document, StatementBlock = block });
            return Model;

            void Option(string key, Expr value)
            {
                var identifier = Name(key, false);
                previous = Add(Model.CalculationPropertyList, new()
                {
                    Id = Id(), Calculation = member, Identifier = identifier, Value = value(this), PreviousProperty = previous
                });
            }
        }
    }

    private static T Add<T>(List<T> rows, T row)
    {
        rows.Add(row);
        return row;
    }

    private static Expr Word(string text) => Reference(text, false);
    private static Expr Identifier(string name) => Reference(name, true);
    private static Expr Reference(string name, bool delimited) => g =>
    {
        var node = g.Node();
        g.Model.NameReferenceList.Add(new()
        {
            Id = g.Id(), Expression = node, Identifier = g.Name(name, delimited)
        });
        return node;
    };

    private static Expr Property(Expr receiver, string name, bool delimited = false) => g =>
        Add(g.Model.PropertyAccessList, new()
        {
            Receiver = receiver(g), Id = g.Id(), Expression = g.Node(), Identifier = g.Name(name, delimited)
        }).Expression;

    private static Expr Column(string table, string name) => Property(Identifier(table), name, true);
    private static Expr Member(string name) => Column("Measures", name);
    private static Expr Group(Expr value) => g =>
        Add(g.Model.ParenthesizedExpressionList, new() { Expression = g.Node(), Inner = value(g), Id = g.Id() }).Expression;

    private static Expr Empty => g =>
        Add(g.Model.NullLiteralList, new() { Expression = g.Node(), Id = g.Id() }).Expression;

    private static Expr Text(string value, bool singleQuoted = false) => g =>
    {
        var literal = Add(g.Model.StringLiteralList, new() { Expression = g.Node(), Id = g.Id(), Value = value });
        if (singleQuoted) g.Model.SingleQuotedLiteralList.Add(new() { Id = g.Id(), StringLiteral = literal });
        return literal.Expression;
    };

    private static Expr Integer(string value) => Number(int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture));
    private static Expr Number(int value)
    {
        string magnitude = Math.Abs((long)value).ToString(CultureInfo.InvariantCulture);
        Expr literal = g => Add(g.Model.NumericLiteralList, new()
        {
            Expression = g.Node(), Id = g.Id(), NumberText = magnitude
        }).Expression;
        return value < 0 ? Negate(literal) : literal;
    }

    private static Expr Set(Expr element) => g =>
    {
        var set = Add(g.Model.SetExpressionList, new() { Expression = g.Node(), Id = g.Id() });
        g.Model.SetElementList.Add(new() { Id = g.Id(), SetExpression = set, Element = element(g) });
        return set.Expression;
    };

    private static Expr Tuple(params Expr[] members)
    {
        if (members.Length == 1) return Group(members[0]);
        return g =>
        {
            var node = g.Node();
            var first = members[0](g);
            var tuple = Add(g.Model.TupleExpressionList, new() { Id = g.Id(), Expression = node });
            var previous = Add(g.Model.TupleMemberList, new() { Id = g.Id(), TupleExpression = tuple, Member = first });
            foreach (var member in members.Skip(1))
                previous = Add(g.Model.TupleMemberList, new()
                {
                    Id = g.Id(), TupleExpression = tuple, Member = member(g), PreviousMember = previous
                });
            return node;
        };
    }

    private static Expr Call(string function, params Expr?[] operands) => Invoke(Word(function), operands);
    private static Expr Method(Expr receiver, string name, params Expr[] operands) => Invoke(Property(receiver, name), operands);
    private static Expr Invoke(Expr function, Expr?[] operands) => g =>
    {
        var call = Add(g.Model.FunctionCallList, new() { Function = function(g), Id = g.Id(), Expression = g.Node() });
        M.Argument? previous = null;
        foreach (var value in operands)
            previous = Add(g.Model.ArgumentList, new()
            {
                Id = g.Id(), FunctionCall = call, PreviousArgument = previous, Value = value?.Invoke(g)
            });
        return call.Expression;
    };

    private static Expr Strict(Expr value) => g =>
        Add(g.Model.StrictHintList, new() { Expression = value(g), Id = g.Id() }).Expression;

    private static Expr Prefix(Expr operand, Action<Graph, M.UnaryOperation> mark) => g =>
    {
        var op = Add(g.Model.UnaryOperationList, new() { Id = g.Id(), Expression = g.Node(), Operand = operand(g) });
        mark(g, op);
        return op.Expression;
    };

    private static Expr Binary(Expr left, Expr right, Action<Graph, M.BinaryOperation> mark) => g =>
    {
        var op = Add(g.Model.BinaryOperationList, new()
        {
            Left = left(g), Right = right(g), Id = g.Id(), Expression = g.Node()
        });
        mark(g, op);
        return op.Expression;
    };

    private static Expr Existing(Expr value, bool titleCase = false) => Prefix(value, (g, op) =>
    {
        g.Model.ExistingOperationList.Add(new() { Id = g.Id(), UnaryOperation = op });
        if (titleCase) g.TitleCasePrefixes.Add(op);
    });
    private static Expr Not(Expr value) => Prefix(value,
        static (g, op) => g.Model.NotOperationList.Add(new() { Id = g.Id(), UnaryOperation = op }));
    private static Expr Negate(Expr value) => Prefix(value,
        static (g, op) => g.Model.UnaryMinusList.Add(new() { Id = g.Id(), UnaryOperation = op }));
    private static Expr Plus(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.PlusOperationList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Minus(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.MinusOperationList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Times(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.MultiplyOperationList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr And(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.AndOperationList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Or(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.OrOperationList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Is(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.IsOperationList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Equal(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.EqualToList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Different(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.NotEqualToList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Less(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.LessThanList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr AtMost(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.LessOrEqualList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr Greater(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.GreaterThanList.Add(new() { Id = g.Id(), BinaryOperation = op }));
    private static Expr AtLeast(Expr left, Expr right) => Binary(left, right,
        static (g, op) => g.Model.GreaterOrEqualList.Add(new() { Id = g.Id(), BinaryOperation = op }));

    private static Expr If(Expr test, Expr yes, Expr no) => Call("IIF", test, yes, no);
    private static Expr IsEmpty(Expr arg) => Call("IsEmpty", arg);
    private static Expr Count(Expr arg) => Call("Count", arg);
}
