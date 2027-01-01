using System.Globalization;
using MetaAnalytics.Syntax;

namespace MetaAnalyticsDax;

/// <summary>DAX syntax only. Catalog lookup, types and evaluation context are separate concerns.</summary>
public static partial class DaxSyntax
{
    public static MetaAnalyticsDaxModel ParseExpression(string text) => new Parser(text).Parse(query: false);
    public static MetaAnalyticsDaxModel ParseQuery(string text) => new Parser(text).Parse(query: true);

    public static string Write(MetaAnalyticsDaxModel model) => Write(model, null);

    /// <summary>Also parenthesize selected expression occurrences, without changing the syntax graph.</summary>
    public static string Write(MetaAnalyticsDaxModel model, IReadOnlySet<Expression>? grouped)
    {
        ArgumentNullException.ThrowIfNull(model);
        int rows = SyntaxGraph.Validate(model);
        return new Writer(model, grouped).Write(rows);
    }

    private const int DepthLimit = 512;

    // Power associates to the right. SSAS returns 512 for 2^3^2 and 64 for (2^3)^2.
    private static int LeftPower(string token) => Power(token) - (token == "^" ? 0 : 1);
    private static int RightPower(string token) => Power(token) - (token == "^" ? 1 : 0);
    private static int Power(string token) => token switch
    {
        "||" => 1,
        "&&" => 2,
        "=" or "==" or "<>" or "<" or ">" or "<=" or ">=" or "IN" => 4,
        "&" => 5,
        "+" or "-" => 6,
        "*" or "/" => 7,
        "^" => 9,
        _ => 0
    };
    private static int PrefixPower(string token) => token == "NOT" ? 3 : 8;

    private static bool IsDate(string value) => DateTime.TryParseExact(value,
        ["yyyy-M-d", "yyyy-M-d'T'H:mm:ss", "yyyy-M-d H:mm:ss"],
        CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    private static bool IsType(string? type) => type is "ANYVAL" or "SCALAR" or "TABLE"
        or "ANYREF" or "CALENDARREF" or "COLUMNREF" or "MEASUREREF" or "TABLEREF";
    private static bool IsSubtype(string? type) => type is "BOOLEAN" or "DATETIME" or "DECIMAL"
        or "DOUBLE" or "INT64" or "NUMERIC" or "STRING" or "VARIANT";

    private static bool ReservedOperand(string value) =>
        value.ToUpperInvariant() is "RETURN" or "DEFINE" or "EVALUATE" or "ORDER" or "START";

    private sealed partial class Parser(string text)
    {
        private readonly SyntaxReader r = new(text);
        private readonly MetaAnalyticsDaxModel m = MetaAnalyticsDaxModel.CreateEmpty();
        private int next;
        private int depth;
        private string Id() => (++next).ToString(CultureInfo.InvariantCulture);
        private static T Add<T>(List<T> rows, T row)
        {
            rows.Add(row);
            return row;
        }

        internal MetaAnalyticsDaxModel Parse(bool query)
        {
            if (query) ReadQuery();
            else
            {
                var value = Read();
                m.ExpressionRootList.Add(new() { Id = Id(), Expression = value });
            }
            if (!r.End) throw r.Error("Unexpected token after DAX " + (query ? "query." : "expression."));
            return m;
        }

        private string Word()
        {
            if (r.Current.Kind != TokenKind.Word || r.Current.Value.StartsWith('@'))
                throw r.Error("Expected an unquoted name.");
            return r.Read().Value;
        }

        private string Delimited(TokenKind kind)
        {
            if (r.Current.Kind != kind || string.IsNullOrWhiteSpace(r.Current.Value))
                throw r.Error(kind == TokenKind.Bracket ? "Expected a bracketed name." : "Expected a table name.");
            return r.Read().Value;
        }

        private Identifier Name()
        {
            var quoted = r.Current.Kind == TokenKind.SingleQuoted;
            var name = quoted ? Delimited(TokenKind.SingleQuoted) : Word();
            var id = Add(m.IdentifierList,new() { Id = Id(), Name = name });
            if (quoted) m.QuotedIdentifierList.Add(new() { Id = Id(), Identifier = id });
            return id;
        }

        private Expression Node() => Add(m.ExpressionList,new() { Id = Id() });

        private Expression Read(int minimum = 0)
        {
            if (++depth > DepthLimit) throw r.Error("DAX expression nested too deeply.");
            Expression left;
            if (r.Is("NOT") || r.Is("-") || r.Is("+"))
            {
                var token = r.Read().Value.ToUpperInvariant();
                var operand = Read(PrefixPower(token));
                left = Node();
                var op = Add(m.UnaryOperationList,new() { Id = Id(), Expression = left, Operand = operand });
                switch (token)
                {
                    case "NOT": m.LogicalNotList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                    case "-": m.NegativeList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                    case "+": m.PositiveList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                }
            }
            else left = Primary();

            while (r.Current.Kind is TokenKind.Word or TokenKind.Symbol)
            {
                var symbol = r.Current.Value.ToUpperInvariant();
                var power = Power(symbol);
                if (power <= minimum) break;
                r.Read();
                var right = Read(RightPower(symbol));
                left = Binary(left, symbol, right);
            }
            depth--;
            return left;
        }

        private Expression Binary(Expression left, string symbol, Expression right)
        {
            var result = Node();
            var op = Add(m.BinaryOperationList,new() { Id = Id(), Expression = result, Left = left, Right = right });
            switch (symbol)
            {
                case "||": Add(m.DisjunctionList, new() { Id = Id(), BinaryOperation = op }); break;
                case "&&": Add(m.ConjunctionList, new() { Id = Id(), BinaryOperation = op }); break;
                case "=": Add(m.EqualityList, new() { Id = Id(), BinaryOperation = op }); break;
                case "==": Add(m.StrictEqualityList, new() { Id = Id(), BinaryOperation = op }); break;
                case "<>": Add(m.InequalityList, new() { Id = Id(), BinaryOperation = op }); break;
                case "<": Add(m.LessThanList, new() { Id = Id(), BinaryOperation = op }); break;
                case ">": Add(m.GreaterThanList, new() { Id = Id(), BinaryOperation = op }); break;
                case "<=": Add(m.LessOrEqualList, new() { Id = Id(), BinaryOperation = op }); break;
                case ">=": Add(m.GreaterOrEqualList, new() { Id = Id(), BinaryOperation = op }); break;
                case "IN": Add(m.MembershipList, new() { Id = Id(), BinaryOperation = op }); break;
                case "&": Add(m.ConcatenationList, new() { Id = Id(), BinaryOperation = op }); break;
                case "+": Add(m.AdditionList, new() { Id = Id(), BinaryOperation = op }); break;
                case "-": Add(m.SubtractionList, new() { Id = Id(), BinaryOperation = op }); break;
                case "*": Add(m.MultiplicationList, new() { Id = Id(), BinaryOperation = op }); break;
                case "/": Add(m.DivisionList, new() { Id = Id(), BinaryOperation = op }); break;
                case "^": Add(m.ExponentiationList, new() { Id = Id(), BinaryOperation = op }); break;
                default: throw r.Error("Unsupported binary operation.");
            }
            return result;
        }

        private Expression Primary()
        {
            if (r.Take("("))
            {
                var first = Read();
                if (r.Take(")")) return first;
                r.Expect(",");
                var row = Add(m.RowConstructorList,new() { Id = Id(), Expression = Node() });
                var previous = Add(m.RowElementList,new() { Id = Id(), RowConstructor = row, Value = first });
                do
                {
                    previous = Add(m.RowElementList,new()
                        { Id = Id(), RowConstructor = row, PreviousElement = previous, Value = Read() });
                } while (r.Take(","));
                r.Expect(")");
                return row.Expression;
            }
            if (r.Take("{"))
            {
                var table = Add(m.TableConstructorList,new() { Id = Id(), Expression = Node() });
                TableElement? previous = null;
                if (!r.Take("}"))
                {
                    do
                    {
                        previous = Add(m.TableElementList,new()
                            { Id = Id(), TableConstructor = table, PreviousElement = previous, Value = Read() });
                    } while (r.Take(","));
                    r.Expect("}");
                }
                return table.Expression;
            }
            if (r.Take("VAR")) return Scope();
            if (r.Current.Kind == TokenKind.Number)
                return Add(m.NumberLiteralList,new() { Id = Id(), Expression = Node(), Value = r.Read().Value }).Expression;
            if (r.Current.Kind == TokenKind.DoubleQuoted)
                return Add(m.TextLiteralList,new() { Id = Id(), Expression = Node(), Value = r.Read().Value }).Expression;
            if (r.Is("dt") && r.Peek().Kind == TokenKind.DoubleQuoted)
            {
                r.Read();
                if (!IsDate(r.Current.Value)) throw r.Error("Invalid date or datetime literal.");
                return Add(m.DateTimeLiteralList,new() { Id = Id(), Expression = Node(), Value = r.Read().Value }).Expression;
            }
            if (r.Current.Kind == TokenKind.Word && r.Current.Value.StartsWith('@'))
            {
                var token = r.Read();
                if (token.Value.Length == 1) throw token.Error("Expected a query parameter name.");
                return Add(m.ParameterReferenceList,new() { Id = Id(), Expression = Node(), Name = token.Value[1..] }).Expression;
            }
            if (r.Current.Kind == TokenKind.Word && (r.Peek().Is("(") || r.Peek().Is(".")))
                return Call();
            if (r.Take("TRUE")) return Add(m.TrueLiteralList,new() { Id = Id(), Expression = Node() }).Expression;
            if (r.Take("FALSE")) return Add(m.FalseLiteralList,new() { Id = Id(), Expression = Node() }).Expression;
            if (r.Current.Kind == TokenKind.Word && ReservedOperand(r.Current.Value))
                throw r.Error("Expected an expression.");
            var qualifier = r.Current.Kind == TokenKind.Bracket ? null : Name();
            if (qualifier != null && r.Current.Kind != TokenKind.Bracket)
                return Add(m.NameReferenceList,new() { Id = Id(), Expression = Node(), Identifier = qualifier }).Expression;
            var field = Add(m.FieldReferenceList,new()
                { Id = Id(), Expression = Node(), Qualifier = qualifier, Name = Delimited(TokenKind.Bracket) });
            if (!r.Take(".")) return field.Expression;
            return Add(m.LevelReferenceList,new() { Id = Id(), Expression = Node(), Field = field.Expression,
                Name = Delimited(TokenKind.Bracket) }).Expression;
        }

        private FunctionName ReadFunctionName()
        {
            FunctionName? previous = null;
            do
            {
                previous = Add(m.FunctionNameList,new() { Id = Id(), Qualifier = previous, Name = Word() });
            } while (r.Take("."));
            return previous;
        }

        private Expression Call()
        {
            var function = ReadFunctionName();
            r.Expect("(");
            var call = Add(m.FunctionCallList,new() { Id = Id(), Expression = Node(), FunctionName = function });
            if (r.Take(")")) return call.Expression;
            Argument? previous = null;
            int index = 0;
            do
            {
                index++;
                var value = r.Is(",") || r.Is(")") ? null : Read();
                if (value != null && index % 2 == 0 && function.Name.Equals("ORDERBY", StringComparison.OrdinalIgnoreCase)
                    && r.Take("BLANKS"))
                {
                    var order = Add(m.BlankOrderingList,new() { Id = Id(), Expression = Node(), Direction = value });
                    if (r.Take("FIRST")) m.BlanksFirstList.Add(new() { Id = Id(), BlankOrdering = order });
                    else if (r.Take("LAST")) m.BlanksLastList.Add(new() { Id = Id(), BlankOrdering = order });
                    else
                    {
                        r.Expect("DEFAULT");
                        m.BlanksDefaultList.Add(new() { Id = Id(), BlankOrdering = order });
                    }
                    value = order.Expression;
                }
                previous = Add(m.ArgumentList,new() { Id = Id(), FunctionCall = call, PreviousArgument = previous, Value = value });
            } while (r.Take(","));
            r.Expect(")");
            return call.Expression;
        }

        private Expression Scope()
        {
            var scope = Add(m.VariableScopeList,new() { Id = Id(), Expression = Node() });
            VariableBinding? previous = null;
            do
            {
                var name = Word();
                r.Expect("=");
                previous = Add(m.VariableBindingList,new()
                    { Id = Id(), VariableScope = scope, PreviousBinding = previous, Name = name, Value = Read() });
            } while (r.Take("VAR"));
            r.Expect("RETURN");
            scope.Result = Read();
            return scope.Expression;
        }
    }
}
