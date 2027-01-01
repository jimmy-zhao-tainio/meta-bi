using System.Globalization;
using MetaAnalytics.Syntax;

namespace MetaAnalyticsMdx;

public static partial class MdxSyntax
{
    private const int MaximumDepth = 256;

    public static MetaAnalyticsMdxModel ParseExpression(string text) => new Parser(text).ExpressionDocument();
    public static MetaAnalyticsMdxModel ParseQuery(string text) => new Parser(text).QueryDocument();
    public static MetaAnalyticsMdxModel ParseScript(string text) => new Parser(text).ScriptDocument();

    private sealed partial class Parser(string text)
    {
        private SyntaxReader input = new(text);
        private readonly MetaAnalyticsMdxModel model = MetaAnalyticsMdxModel.CreateEmpty();
        private int sequence;
        private int depth;
        private void Enter()
        {
            if (++depth > MaximumDepth) throw input.Error("MDX nesting is too deep.");
        }
        private string Id() => (++sequence).ToString(CultureInfo.InvariantCulture);
        private static T Add<T>(List<T> rows, T row) { rows.Add(row); return row; }
        private Document NewDocument() => Add(model.DocumentList, new() { Id = Id() });
        private Expression NewExpression() => Add(model.ExpressionList, new() { Id = Id() });

        public MetaAnalyticsMdxModel ExpressionDocument()
        {
            model.ExpressionDocumentList.Add(new() { Id = Id(), Document = NewDocument(), Expression = ReadExpression() });
            return Finish();
        }

        public MetaAnalyticsMdxModel QueryDocument()
        {
            model.QueryDocumentList.Add(new() { Id = Id(), Document = NewDocument(), Query = ReadQuery() });
            input.Take(";");
            return Finish();
        }

        public MetaAnalyticsMdxModel ScriptDocument()
        {
            if (input.End) throw input.Error("Expected an MDX statement.");
            model.ScriptDocumentList.Add(new() { Id = Id(), Document = NewDocument(), StatementBlock = ReadBlock(false) });
            return Finish();
        }

        private MetaAnalyticsMdxModel Finish()
        {
            if (!input.End) throw input.Error("Unexpected trailing MDX input.");
            return model;
        }

        private Identifier Name()
        {
            var token = input.Current;
            if (token.Kind is not (TokenKind.Bracket or TokenKind.Word) || token.Value.Length == 0)
                throw input.Error("Expected an MDX identifier.");
            input.Read();
            var name = Add(model.IdentifierList, new() { Id = Id(), Name = token.Value });
            if (token.Kind == TokenKind.Bracket)
                model.DelimitedIdentifierList.Add(new() { Id = Id(), Identifier = name });
            return name;
        }

        // Operators are syntax. '+' can mean either arithmetic or set union.
        // Binding the operand types belongs to the analytical model.
        private Expression ReadExpression(int minimum = AliasPower)
        {
            Enter();
            var value = ReadOperators(minimum);
            if (minimum == AliasPower && input.Take("HINT"))
            {
                if (input.Take("EAGER")) model.EagerHintList.Add(new() { Id = Id(), Expression = value });
                else if (input.Take("STRICT")) model.StrictHintList.Add(new() { Id = Id(), Expression = value });
                else if (input.Take("LAZY")) model.LazyHintList.Add(new() { Id = Id(), Expression = value });
                else throw input.Error("Expected EAGER, STRICT or LAZY.");
            }
            depth--;
            return value;
        }

        private Expression ReadOperators(int minimum)
        {
            var left = ReadAtom();
            while (true)
            {
                var token = input.Current;
                if (token.Kind is not (TokenKind.Word or TokenKind.Symbol)) return left;
                string symbol = token.Value.ToUpperInvariant();
                int power = Power(symbol);
                if (power < minimum) return left;
                input.Read();
                if (symbol == "AS")
                {
                    left = Add(model.AliasedExpressionList, new()
                    {
                        Id = Id(), Expression = NewExpression(), Value = left, Alias = Name()
                    }).Expression;
                }
                else left = Binary(symbol, left, ReadExpression(RightPower(symbol)));
            }
        }

        private Expression ReadAtom()
        {
            var token = input.Current;
            if (input.Take("NOT") || input.Take("-") || input.Take("+") || input.Take("EXISTING"))
                return Unary(token.Value.ToUpperInvariant());
            if (input.Take("&")) return ReadSuffix(ReadKey(null));
            var expr = NewExpression();
            if (input.Take("("))
            {
                var first = ReadExpression();
                if (!input.Is(","))
                    model.ParenthesizedExpressionList.Add(new() { Id = Id(), Expression = expr, Inner = first });
                else
                {
                    var tuple = Add(model.TupleExpressionList, new() { Id = Id(), Expression = expr });
                    var previous = Add(model.TupleMemberList, new() { Id = Id(), TupleExpression = tuple, Member = first });
                    while (input.Take(","))
                        previous = Add(model.TupleMemberList, new()
                        {
                            Id = Id(), TupleExpression = tuple, PreviousMember = previous, Member = ReadExpression()
                        });
                }
                input.Expect(")");
            }
            else if (input.Take("{"))
            {
                var set = Add(model.SetExpressionList, new() { Id = Id(), Expression = expr });
                SetElement? previous = null;
                if (!input.Is("}"))
                    do
                    {
                        previous = Add(model.SetElementList, new()
                        {
                            Id = Id(), SetExpression = set, PreviousElement = previous, Element = ReadExpression()
                        });
                    } while (input.Take(","));
                input.Expect("}");
            }
            else if (input.Take("CASE")) ReadCase(expr);
            else if (input.Take("NULL")) model.NullLiteralList.Add(new() { Id = Id(), Expression = expr });
            else if (input.Take("TRUE")) model.TrueLiteralList.Add(new() { Id = Id(), Expression = expr });
            else if (input.Take("FALSE")) model.FalseLiteralList.Add(new() { Id = Id(), Expression = expr });
            else if (input.Take("THIS")) model.ThisReferenceList.Add(new() { Id = Id(), Expression = expr });
            else if (token.Kind == TokenKind.Number)
                model.NumericLiteralList.Add(new() { Id = Id(), Expression = expr, NumberText = input.Read().Value });
            else if (token.Kind is TokenKind.SingleQuoted or TokenKind.DoubleQuoted)
            {
                var literal = Add(model.StringLiteralList, new() { Id = Id(), Expression = expr, Value = input.Read().Value });
                if (token.Kind == TokenKind.SingleQuoted)
                    model.SingleQuotedLiteralList.Add(new() { Id = Id(), StringLiteral = literal });
            }
            else
            {
                if (token.Kind == TokenKind.Word && ReservedOperand(token.Value))
                    throw token.Error("Expected an MDX operand.");
                model.NameReferenceList.Add(new() { Id = Id(), Expression = expr, Identifier = Name() });
            }
            if (token.Kind is TokenKind.Number or TokenKind.SingleQuoted or TokenKind.DoubleQuoted && input.Is("("))
                throw input.Error("An MDX literal is not callable.");
            return ReadSuffix(expr);
        }

        private void ReadCase(Expression expr)
        {
            var branch = Add(model.CaseExpressionList, new()
            {
                Id = Id(), Expression = expr, Selector = input.Is("WHEN") ? null : ReadExpression()
            });
            WhenClause? previous = null;
            do
            {
                input.Expect("WHEN");
                var condition = ReadExpression();
                input.Expect("THEN");
                previous = Add(model.WhenClauseList, new()
                {
                    Id = Id(), CaseExpression = branch, PreviousClause = previous, Condition = condition, Result = ReadExpression()
                });
            } while (input.Is("WHEN"));
            if (input.Take("ELSE")) branch.Otherwise = ReadExpression();
            input.Expect("END");
        }

        private Expression ReadSuffix(Expression receiver)
        {
            while (true)
            {
                if (input.Take("."))
                {
                    if (input.Take("&")) receiver = ReadKey(receiver);
                    else receiver = Add(model.PropertyAccessList, new()
                    {
                        Id = Id(), Expression = NewExpression(), Receiver = receiver, Identifier = Name()
                    }).Expression;
                }
                else if (input.Take("!"))
                    receiver = Add(model.LibraryAccessList, new()
                    {
                        Id = Id(), Expression = NewExpression(), Library = receiver, Identifier = Name()
                    }).Expression;
                else if (input.Take("("))
                {
                    var call = Add(model.FunctionCallList, new() { Id = Id(), Expression = NewExpression(), Function = receiver });
                    Argument? previous = null;
                    if (!input.Is(")"))
                        do
                        {
                            previous = Add(model.ArgumentList, new()
                            {
                                Id = Id(), FunctionCall = call, PreviousArgument = previous,
                                Value = input.Is(",") || input.Is(")") ? null : ReadExpression()
                            });
                        } while (input.Take(","));
                    input.Expect(")");
                    receiver = call.Expression;
                }
                else return receiver;
            }
        }

        // A composite member key has a single receiver and several independent components.
        private Expression ReadKey(Expression? receiver)
        {
            var key = Add(model.KeyAccessList, new() { Id = Id(), Expression = NewExpression(), Receiver = receiver });
            KeyComponent? previous = null;
            do
            {
                if (input.Current.Kind != TokenKind.Bracket) throw input.Error("Expected a bracketed key component.");
                previous = Add(model.KeyComponentList, new()
                {
                    Id = Id(), KeyAccess = key, KeyValue = input.Read().Value, PreviousComponent = previous
                });
            } while (input.Take("&"));
            return key.Expression;
        }
    }

    private static bool ReservedOperand(string word) => word.ToUpperInvariant() is
        "AS" or "THEN" or "WHEN" or "ELSE" or "END" or "ON" or "FROM" or "WHERE" or
        "WITH" or "SELECT" or "AND" or "OR" or "XOR" or "IS" or "CALCULATE" or "SCOPE" or "CREATE" or "HINT";
}
