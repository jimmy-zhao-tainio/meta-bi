using System.Text;
using MetaAnalytics.Syntax;

namespace MetaAnalyticsMdx;

public static partial class MdxSyntax
{
    public static string Write(MetaAnalyticsMdxModel model)
        => Write(model, null);

    // Keyword casing belongs to the output surface, not the operator's identity.
    public static string Write(MetaAnalyticsMdxModel model, IReadOnlySet<UnaryOperation>? titleCasePrefixes)
    {
        ArgumentNullException.ThrowIfNull(model);
        int rowCount = SyntaxGraph.Validate(model);
        try { return new Writer(model, titleCasePrefixes).Render(rowCount); }
        catch (ArgumentException e)
        {
            throw new InvalidOperationException("Multiple MDX variants or flags for the same owner.", e);
        }
    }

    private sealed partial class Writer(MetaAnalyticsMdxModel model, IReadOnlySet<UnaryOperation>? titleCasePrefixes)
    {
        private readonly HashSet<object> visited = new(ReferenceEqualityComparer.Instance);
        private int depth;
        private void Enter()
        {
            if (++depth > MaximumDepth) throw new InvalidOperationException("MDX nesting is too deep.");
        }
        private readonly Dictionary<Expression, object> hints = new();
        private readonly Dictionary<Expression, object> expressions = new();
        private readonly Dictionary<Document, object> documents = new();
        private readonly Dictionary<Query, object> sources = new();
        private readonly Dictionary<Calculation, object> calculations = new();
        private readonly Dictionary<QueryAxis, object> axisNames = new();
        private readonly Dictionary<Statement, object> statements = new();

        // All links use the actual typed workspace objects. Sibling order belongs
        // to the Previous... relationship, independent of list or storage order.
        private readonly ILookup<KeyAccess, KeyComponent> keys = model.KeyComponentList.ToLookup(x => x.KeyAccess);
        private readonly ILookup<TupleExpression, TupleMember> members = model.TupleMemberList.ToLookup(x => x.TupleExpression);
        private readonly ILookup<SetExpression, SetElement> elements = model.SetElementList.ToLookup(x => x.SetExpression);
        private readonly ILookup<FunctionCall, Argument> arguments = model.ArgumentList.ToLookup(x => x.FunctionCall);
        private readonly ILookup<CaseExpression, WhenClause> branches = model.WhenClauseList.ToLookup(x => x.CaseExpression);
        private readonly ILookup<Query, WithDefinition> definitions = model.WithDefinitionList.ToLookup(x => x.Query);
        private readonly ILookup<Query, QueryAxis> axes = model.QueryAxisList.ToLookup(x => x.Query);
        private readonly ILookup<Query, CellProperty> cells = model.CellPropertyList.ToLookup(x => x.Query);
        private readonly ILookup<QueryAxis, AxisProperty> properties = model.AxisPropertyList.ToLookup(x => x.QueryAxis);
        private readonly ILookup<Calculation, CalculationProperty> options = model.CalculationPropertyList.ToLookup(x => x.Calculation);
        private readonly ILookup<StatementBlock, Statement> blocks = model.StatementList.ToLookup(x => x.StatementBlock);

        private readonly Dictionary<Identifier, DelimitedIdentifier> delimited = model.DelimitedIdentifierList.ToDictionary(x => x.Identifier);
        private readonly Dictionary<StringLiteral, SingleQuotedLiteral> singleQuoted = model.SingleQuotedLiteralList.ToDictionary(x => x.StringLiteral);
        private readonly Dictionary<Calculation, QuotedFormula> enclosed = model.QuotedFormulaList.ToDictionary(x => x.Calculation);
        private readonly Dictionary<QueryAxis, NonEmptyAxis> nonEmpty = model.NonEmptyAxisList.ToDictionary(x => x.QueryAxis);
        private readonly Dictionary<Query, WildcardSelection> wildcard = model.WildcardSelectionList.ToDictionary(x => x.Query);
        private readonly Dictionary<Subselect, NonVisualSubselect> nonVisual = model.NonVisualSubselectList.ToDictionary(x => x.Subselect);
        private readonly Dictionary<CreateStatement, SessionCalculation> session = model.SessionCalculationList.ToDictionary(x => x.CreateStatement);
        private readonly Dictionary<CreateStatement, HiddenCalculation> hidden = model.HiddenCalculationList.ToDictionary(x => x.CreateStatement);
        private readonly Dictionary<CreateStatement, DynamicSet> dynamicSets = model.DynamicSetList.ToDictionary(x => x.CreateStatement);
        private readonly Dictionary<CreateStatement, StaticSet> staticSets = model.StaticSetList.ToDictionary(x => x.CreateStatement);

        private T Visit<T>(T row) where T : class
        {
            if (!visited.Add(row))
                throw new InvalidOperationException("An MDX syntax occurrence is cyclic or has more than one owner.");
            return row;
        }

        private bool Flag<T, TFlag>(Dictionary<T, TFlag> flags, T owner) where T : class where TFlag : class
        {
            if (!flags.TryGetValue(owner, out var flag)) return false;
            Visit(flag);
            return true;
        }

        private IReadOnlyList<T> Ordered<T>(IEnumerable<T> rows, Func<T, T?> previous) where T : class
        {
            var ordered = SyntaxGraph.InOrder(rows, previous);
            foreach (var row in ordered) Visit(row);
            return ordered;
        }

        private static TValue Required<T, TValue>(Dictionary<T, TValue> index, T owner) where T : class =>
            index.TryGetValue(owner, out var value) ? value :
                throw new InvalidOperationException("Missing MDX syntax variant.");

        private object Variant<T>(Dictionary<T, object> index, T owner) where T : class => Visit(Required(index, owner));

        public string Render(int rowCount)
        {
            foreach (var row in model.LazyHintList) hints.Add(row.Expression, row);
            foreach (var row in model.StrictHintList) hints.Add(row.Expression, row);
            foreach (var row in model.EagerHintList) hints.Add(row.Expression, row);
            foreach (var row in model.NameReferenceList) expressions.Add(row.Expression, row);
            foreach (var row in model.PropertyAccessList) expressions.Add(row.Expression, row);
            foreach (var row in model.LibraryAccessList) expressions.Add(row.Expression, row);
            foreach (var row in model.KeyAccessList) expressions.Add(row.Expression, row);
            foreach (var row in model.StringLiteralList) expressions.Add(row.Expression, row);
            foreach (var row in model.NumericLiteralList) expressions.Add(row.Expression, row);
            foreach (var row in model.NullLiteralList) expressions.Add(row.Expression, row);
            foreach (var row in model.TrueLiteralList) expressions.Add(row.Expression, row);
            foreach (var row in model.FalseLiteralList) expressions.Add(row.Expression, row);
            foreach (var row in model.ThisReferenceList) expressions.Add(row.Expression, row);
            foreach (var row in model.ParenthesizedExpressionList) expressions.Add(row.Expression, row);
            foreach (var row in model.TupleExpressionList) expressions.Add(row.Expression, row);
            foreach (var row in model.SetExpressionList) expressions.Add(row.Expression, row);
            foreach (var row in model.FunctionCallList) expressions.Add(row.Expression, row);
            foreach (var row in model.CaseExpressionList) expressions.Add(row.Expression, row);
            foreach (var row in model.AliasedExpressionList) expressions.Add(row.Expression, row);
            foreach (var row in model.UnaryOperationList) expressions.Add(row.Expression, row);
            foreach (var row in model.BinaryOperationList) expressions.Add(row.Expression, row);
            foreach (var row in model.ExpressionDocumentList) documents.Add(row.Document, row);
            foreach (var row in model.QueryDocumentList) documents.Add(row.Document, row);
            foreach (var row in model.ScriptDocumentList) documents.Add(row.Document, row);
            foreach (var row in model.CubeSourceList) sources.Add(row.Query, row);
            foreach (var row in model.SubselectList) sources.Add(row.Query, row);
            foreach (var row in model.MemberCalculationList) calculations.Add(row.Calculation, row);
            foreach (var row in model.SetCalculationList) calculations.Add(row.Calculation, row);
            foreach (var row in model.NamedAxisList) axisNames.Add(row.QueryAxis, row);
            foreach (var row in model.NumberedAxisList) axisNames.Add(row.QueryAxis, row);
            foreach (var row in model.CalculateStatementList) statements.Add(row.Statement, row);
            foreach (var row in model.CreateStatementList) statements.Add(row.Statement, row);
            foreach (var row in model.AssignmentList) statements.Add(row.Statement, row);
            foreach (var row in model.ScopeStatementList) statements.Add(row.Statement, row);
            foreach (var row in model.FreezeStatementList) statements.Add(row.Statement, row);
            RegisterOperators();

            if (model.DocumentList.Count != 1) throw new InvalidOperationException("Expected one MDX document.");
            string text = Variant(documents, Visit(model.DocumentList[0])) switch
            {
                ExpressionDocument e => Expr(e.Expression),
                QueryDocument q => QueryText(q.Query),
                ScriptDocument s => Script(s.StatementBlock),
                _ => throw new InvalidOperationException("Invalid MDX document.")
            };
            if (visited.Count != rowCount) throw new InvalidOperationException("Detached MDX syntax in the workspace.");
            return text;
        }

        private string Name(Identifier identifier)
        {
            var name = Visit(identifier).Name;
            if (string.IsNullOrEmpty(name)) throw new InvalidOperationException("Missing MDX name.");
            return Flag(delimited, identifier) ? SyntaxText.Bracket(name) : SyntaxText.Word(name);
        }

        private string Reference(Identifier identifier)
        {
            var name = Name(identifier);
            if (ReservedOperand(name) || name.ToUpperInvariant() is
                "TRUE" or "FALSE" or "NULL" or "THIS" or "CASE" or "NOT" or "EXISTING")
                throw new InvalidOperationException("An MDX keyword used as an identifier must be delimited.");
            return name;
        }

        private string Expr(Expression expression, int minimum = AliasPower)
        {
            Enter();
            string value;
            if (hints.TryGetValue(expression, out var hint))
            {
                string suffix = Visit(hint) switch
                {
                    LazyHint => " HINT LAZY",
                    EagerHint => " HINT EAGER",
                    StrictHint => " HINT STRICT",
                    _ => throw new InvalidOperationException("Unknown MDX evaluation hint.")
                };
                value = Operation(expression, AliasPower) + suffix;
                if (minimum > AliasPower) value = "(" + value + ")";
            }
            else value = Operation(expression, minimum);
            depth--;
            return value;
        }

        private string Operation(Expression expression, int minimum)
        {
            var variant = Variant(expressions, Visit(expression));
            switch (variant)
            {
                case NameReference reference: return Reference(reference.Identifier);
                case PropertyAccess access: return Expr(access.Receiver, AccessPower) + "." + Name(access.Identifier);
                case LibraryAccess library: return Expr(library.Library, AccessPower) + "!" + Name(library.Identifier);
                case KeyAccess key:
                    var components = Ordered(keys[key], x => x.PreviousComponent);
                    if (components.Count == 0) throw new InvalidOperationException("Missing member key.");
                    return (key.Receiver == null ? "" : Expr(key.Receiver, AccessPower) + ".") +
                        string.Concat(components.Select(x => "&" + SyntaxText.Bracket(x.KeyValue)));
                case NumericLiteral number: return SyntaxText.Number(number.NumberText);
                case StringLiteral literal: return Flag(singleQuoted, literal)
                    ? SyntaxText.SingleQuoted(literal.Value) : SyntaxText.DoubleQuoted(literal.Value);
                case TrueLiteral: return "TRUE";
                case FalseLiteral: return "FALSE";
                case NullLiteral: return "NULL";
                case ThisReference: return "THIS";
                case ParenthesizedExpression group: return "(" + Expr(group.Inner) + ")";
                case TupleExpression tuple:
                    var items = Ordered(members[tuple], x => x.PreviousMember);
                    if (items.Count < 2) throw new InvalidOperationException("A tuple requires at least two components.");
                    return "(" + string.Join(", ", items.Select(x => Expr(x.Member))) + ")";
                case SetExpression set:
                    return "{" + string.Join(", ", Ordered(elements[set], x => x.PreviousElement).Select(x => Expr(x.Element))) + "}";
                case FunctionCall call:
                    var args = Ordered(arguments[call], x => x.PreviousArgument);
                    if (args.Count == 1 && args[0].Value == null)
                        throw new InvalidOperationException("One omitted MDX argument cannot be represented.");
                    return Expr(call.Function, AccessPower) + "(" +
                        string.Join(", ", args.Select(x => x.Value == null ? "" : Expr(x.Value))) + ")";
                case CaseExpression branch:
                    var clauses = Ordered(branches[branch], x => x.PreviousClause);
                    if (clauses.Count == 0) throw new InvalidOperationException("CASE requires a WHEN clause.");
                    var result = new StringBuilder("CASE");
                    if (branch.Selector != null) result.Append(' ').Append(Expr(branch.Selector));
                    foreach (var clause in clauses)
                        result.Append(" WHEN ").Append(Expr(clause.Condition)).Append(" THEN ").Append(Expr(clause.Result));
                    if (branch.Otherwise != null) result.Append(" ELSE ").Append(Expr(branch.Otherwise));
                    return result.Append(" END").ToString();
                case AliasedExpression alias:
                    return Group(Expr(alias.Value, AliasPower + 1) + " AS " + Name(alias.Alias), AliasPower);
                case UnaryOperation prefix:
                    string word = Required(unary, prefix);
                    int level = PrefixPower(word);
                    if (word.Length > 1 && titleCasePrefixes?.Contains(prefix) == true)
                        word = word[..1] + word[1..].ToLowerInvariant();
                    string value = Expr(prefix.Operand, level);
                    // Avoid accidentally emitting a '--' comment.
                    string gap = word.Length > 1 || (word == "-" && value.StartsWith('-')) ? " " : "";
                    return Group(word + gap + value, level);
                case BinaryOperation op:
                    string symbol = Required(binary, op);
                    int power = Power(symbol);
                    return Group(Expr(op.Left, LeftPower(symbol)) + " " + symbol + " " + Expr(op.Right, RightPower(symbol)), power);
                default: throw new InvalidOperationException("Unknown MDX expression.");
            }

            string Group(string text, int precedence) => precedence < minimum ? "(" + text + ")" : text;
        }
    }
}
