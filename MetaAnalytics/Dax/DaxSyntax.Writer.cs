using MetaAnalytics.Syntax;
using static MetaAnalytics.Syntax.SyntaxText;

namespace MetaAnalyticsDax;

public static partial class DaxSyntax
{
    // One syntax occurrence has one owner. Traversing the reachable tree also
    // checks that optional variants and independent child lists are unambiguous.
    private sealed partial class Writer(MetaAnalyticsDaxModel m, IReadOnlySet<Expression>? grouped)
    {
        private readonly HashSet<object> visited = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<object, (object Marker, string Text)> markers = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<Expression,Func<Form>> forms = new();
        private readonly Dictionary<Definition,Func<string>> definitions = new();
        private readonly ILookup<FunctionCall,Argument> arguments = m.ArgumentList.ToLookup(x => x.FunctionCall);
        private readonly ILookup<VariableScope,VariableBinding> variables = m.VariableBindingList.ToLookup(x => x.VariableScope);
        private readonly ILookup<RowConstructor,RowElement> rowItems = m.RowElementList.ToLookup(x => x.RowConstructor);
        private readonly ILookup<TableConstructor,TableElement> tableItems = m.TableElementList.ToLookup(x => x.TableConstructor);
        private int depth;

        private static InvalidOperationException Invalid(string message) => new(message);

        private T Visit<T>(T row) where T : class
        {
            if (row is null || !visited.Add(row)) throw Invalid("Missing, cyclic or shared DAX syntax occurrence.");
            return row;
        }

        private IReadOnlyList<T> Ordered<T>(IEnumerable<T> rows, Func<T,T?> previous, bool required = false)
            where T : class
        {
            var ordered = SyntaxGraph.InOrder(rows,previous);
            if (required && ordered.Count == 0) throw Invalid("A required DAX list is empty.");
            foreach (var item in ordered) Visit(item);
            return ordered;
        }

        private void Mark<T>(IEnumerable<T> rows, Func<T,object> owner, string text) where T : class
        {
            foreach (var row in rows)
                if (!markers.TryAdd(owner(row),(row,text))) throw Invalid("Ambiguous DAX syntax variant.");
        }

        private string? Option(object row)
        {
            if (!markers.TryGetValue(row,out var pair)) return null;
            Visit(pair.Marker);
            return pair.Text;
        }

        private string Required(object row) => Option(row) ?? throw Invalid("Missing DAX syntax variant.");

        private void Variant<T>(IEnumerable<T> rows, Func<T,Expression> parent, Func<T,Form> write) where T : class
        {
            foreach (var row in rows)
                if (!forms.TryAdd(parent(row), () => write(Visit(row))))
                    throw Invalid("An expression has multiple DAX syntax variants.");
        }

        internal string Write(int rows)
        {
            if (m.ExpressionRootList.Count + m.QueryList.Count != 1)
                throw Invalid("Expected exactly one DAX query or standalone expression.");
            IndexExpressions();
            IndexQuery();
            var text = m.ExpressionRootList.Count == 1
                ? Value(Visit(m.ExpressionRootList.Single()).Expression)
                : QueryText(Visit(m.QueryList.Single()));
            if (visited.Count != rows) throw Invalid("Unreachable DAX syntax occurrence.");
            return text;
        }

        private readonly record struct Form(string Text, int Power = int.MaxValue);
        private void IndexExpressions()
        {
            Mark(m.DisjunctionList,x => x.BinaryOperation,"||");
            Mark(m.ConjunctionList,x => x.BinaryOperation,"&&");
            Mark(m.EqualityList,x => x.BinaryOperation,"=");
            Mark(m.StrictEqualityList,x => x.BinaryOperation,"==");
            Mark(m.InequalityList,x => x.BinaryOperation,"<>");
            Mark(m.LessThanList,x => x.BinaryOperation,"<");
            Mark(m.GreaterThanList,x => x.BinaryOperation,">");
            Mark(m.LessOrEqualList,x => x.BinaryOperation,"<=");
            Mark(m.GreaterOrEqualList,x => x.BinaryOperation,">=");
            Mark(m.MembershipList,x => x.BinaryOperation,"IN");
            Mark(m.ConcatenationList,x => x.BinaryOperation,"&");
            Mark(m.AdditionList,x => x.BinaryOperation,"+");
            Mark(m.SubtractionList,x => x.BinaryOperation,"-");
            Mark(m.MultiplicationList,x => x.BinaryOperation,"*");
            Mark(m.DivisionList,x => x.BinaryOperation,"/");
            Mark(m.ExponentiationList,x => x.BinaryOperation,"^");
            Mark(m.LogicalNotList,x => x.UnaryOperation,"NOT");
            Mark(m.PositiveList,x => x.UnaryOperation,"+");
            Mark(m.NegativeList,x => x.UnaryOperation,"-");
            Mark(m.QuotedIdentifierList,x => x.Identifier,"quoted");
            Mark(m.BlanksFirstList,x => x.BlankOrdering,"FIRST");
            Mark(m.BlanksLastList,x => x.BlankOrdering,"LAST");
            Mark(m.BlanksDefaultList,x => x.BlankOrdering,"DEFAULT");
            Variant(m.NumberLiteralList,x => x.Expression,x => new(Number(x.Value)));
            Variant(m.TextLiteralList,x => x.Expression,x => new(DoubleQuoted(x.Value)));
            Variant(m.DateTimeLiteralList,x => x.Expression,x => new(IsDate(x.Value)
                ? "dt" + DoubleQuoted(x.Value) : throw Invalid("Invalid date or datetime literal.")));
            Variant(m.TrueLiteralList,x => x.Expression,_ => new("TRUE"));
            Variant(m.FalseLiteralList,x => x.Expression,_ => new("FALSE"));
            Variant(m.ParameterReferenceList,x => x.Expression,x => new(Word("@" + Nonempty(x.Name))));
            Variant(m.NameReferenceList,x => x.Expression,x => new(Reference(x.Identifier)));
            Variant(m.FieldReferenceList,x => x.Expression,x => new(
                (x.Qualifier == null ? "" : Reference(x.Qualifier)) + Bracket(Nonempty(x.Name))));
            var fields = m.FieldReferenceList.Select(x => x.Expression).ToHashSet();
            Variant(m.LevelReferenceList,x => x.Expression,x => new(fields.Contains(x.Field)
                ? Value(x.Field) + "." + Bracket(Nonempty(x.Name))
                : throw Invalid("A DAX level reference requires a field.")));
            Variant(m.BlankOrderingList,x => x.Expression,x => new(Value(x.Direction) + " BLANKS " + Required(x)));
            Variant(m.FunctionCallList,x => x.Expression,Call);
            Variant(m.TableConstructorList,x => x.Expression,t => new("{" +
                string.Join(", ", Ordered(tableItems[t],i => i.PreviousElement).Select(i => Value(i.Value))) + "}"));
            Variant(m.RowConstructorList,x => x.Expression,row =>
            {
                var items = Ordered(rowItems[row],i => i.PreviousElement);
                if (items.Count < 2) throw Invalid("A DAX row requires at least two expressions.");
                return new("(" + string.Join(", ", items.Select(i => Value(i.Value))) + ")");
            });
            Variant(m.VariableScopeList,x => x.Expression,scope =>
            {
                var assignments = Ordered(variables[scope],i => i.PreviousBinding,required: true);
                return new(string.Join(" ",assignments.Select(i => $"VAR {Bare(i.Name)} = {Value(i.Value)}"))
                    + " RETURN " + Value(scope.Result), 0);
            });
            Variant(m.UnaryOperationList,x => x.Expression,x =>
            {
                var token = Required(x);
                var precedence = PrefixPower(token);
                return new(token + (token == "NOT" ? " " : "") + Value(x.Operand,precedence),precedence);
            });
            Variant(m.BinaryOperationList,x => x.Expression,x =>
            {
                var token = Required(x);
                var precedence = Power(token);
                return new($"{Value(x.Left,LeftPower(token))} {token} {Value(x.Right,RightPower(token))}",precedence);
            });
        }

        private readonly HashSet<Expression> blankOrders = m.BlankOrderingList.Select(x => x.Expression).ToHashSet();
        private string Value(Expression expression, int minimum = -1, bool allowBlanks = false)
        {
            if (++depth > DepthLimit) throw Invalid("DAX expression nested too deeply.");
            if (!allowBlanks && blankOrders.Contains(expression)) throw Invalid("BLANKS belongs to a direction in ORDERBY.");
            if (!forms.TryGetValue(Visit(expression),out var write)) throw Invalid("Missing DAX expression variant.");
            var value = write();
            depth--;
            return value.Power <= minimum || grouped?.Contains(expression) == true
                ? "(" + value.Text + ")"
                : value.Text;
        }

        private static string Nonempty(string name) =>
            !string.IsNullOrWhiteSpace(name) ? name : throw Invalid("Expected a non-empty DAX identifier.");
        private static string Bare(string name) =>
            !Nonempty(name).StartsWith('@') ? Word(name) : throw Invalid("Expected a DAX identifier.");
        private string Name(Identifier id) =>
            Option(Visit(id)) == null ? Bare(id.Name) : SingleQuoted(Nonempty(id.Name));

        private string Reference(Identifier id)
        {
            var name = Name(id);
            if (ReservedOperand(name) || name.ToUpperInvariant() is "TRUE" or "FALSE" or "NOT" or "VAR")
                throw Invalid("A DAX keyword used as a table reference must be quoted.");
            return name;
        }

        private string Function(FunctionName name)
        {
            Stack<string> parts = new();
            for (FunctionName? part = name; part != null; part = part.Qualifier)
                parts.Push(Bare(Visit(part).Name));
            return string.Join(".",parts);
        }

        private Form Call(FunctionCall call)
        {
            var name = Function(call.FunctionName);
            var args = Ordered(arguments[call],i => i.PreviousArgument);
            if (args is [{ Value: null }]) throw Invalid("An omitted DAX argument requires a separator.");
            string ArgumentText(Argument arg, int index)
            {
                if (arg.Value == null) return "";
                return Value(arg.Value,allowBlanks: index % 2 == 1 &&
                    call.FunctionName.Name.Equals("ORDERBY",StringComparison.OrdinalIgnoreCase));
            }
            return new(name + "(" + string.Join(", ",args.Select(ArgumentText)) + ")");
        }
    }
}
