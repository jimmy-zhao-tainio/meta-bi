using System.Globalization;
using System.Text;
using System.Xml;

namespace MetaAnalytics.Script.Analysis.Query;

internal static class NativeWriter
{
    // The binder may encounter the same calculation along independent paths.
    // Bind identical operations over the same ordered arguments only once.
    // A separate output member per slot preserves duplicates on the MDX axis.
    internal static string Write(IReadOnlyList<Expr> cells, string? cube) =>
        Write(cells, cube, cube != null, null, null);

    internal static string WriteSeries(Expr expression, bool mdx, Func<SeriesCell, string> input, Func<string, string> define) =>
        Write([expression], null, mdx, input, define);

    private static string Write(IReadOnlyList<Expr> cells, string? cube, bool mdx,
        Func<SeriesCell,string>? input, Func<string,string>? define)
    {
        if (cells.Count == 0) throw new InvalidOperationException("A native query needs at least one result.");
        if (cube != null && string.IsNullOrWhiteSpace(cube)) throw new InvalidOperationException("Expected a cube name.");
        var body = new StringBuilder(mdx ? "WITH\n" : "EVALUATE\n");
        var bound = new Dictionary<Expr, Slot>(ReferenceEqualityComparer.Instance);
        var common = new Dictionary<(Op, string, string?, string?), Slot>();
        var visiting = new HashSet<Expr>(ReferenceEqualityComparer.Instance);
        var work = new Stack<Expr>();
        foreach (var cell in cells)
        {
            work.Push(cell);
            while (work.TryPeek(out var node))
            {
                if (bound.ContainsKey(node)) { work.Pop(); continue; }
                if (visiting.Add(node))
                {
                    foreach (var arg in node.Args)
                    {
                        if (visiting.Contains(arg)) throw new InvalidOperationException("Circular native expression.");
                        if (!bound.ContainsKey(arg)) work.Push(arg);
                    }
                    continue;
                }

                visiting.Remove(work.Pop());
                if (node.Op == Op.Literal)
                {
                    if (node.Literal is SeriesCell reference && input != null)
                    {
                        bound.Add(node, new Slot(input(reference), true));
                        continue;
                    }
                    bound.Add(node, node == Expr.True ? True : node == Expr.False ? False :
                        new(Literal(node.Literal, mdx), node.Literal is null));
                    continue;
                }

                var args = node.Args.Select(a => bound[a]).ToArray();
                if (args.Length != Arity(node.Op))
                    throw new InvalidOperationException($"Expected {Arity(node.Op)} operands for '{node.Op}'.");
                if (Simplify(node.Op, args) is Slot alias)
                {
                    bound.Add(node, alias);
                    continue;
                }

                var key = (node.Op, args[0].Code, args.Length > 1 ? args[1].Code : null,
                    args.Length > 2 ? args[2].Code : null);
                if (common.TryGetValue(key, out var reused))
                {
                    bound.Add(node, reused);
                    continue;
                }
                Slot value = Formula(node.Op, args, mdx);
                var name = "__maExpr" + common.Count.ToString(CultureInfo.InvariantCulture);
                if (define != null) name = define(value.Code);
                else if (mdx)
                {
                    name = "[Measures].[" + name + "]";
                    // This is a scalar query. The MDX block evaluator can
                    // expand every use of a reference recursively, even in
                    // a linear chain of x + x. Request cell evaluation here.
                    body.Append("MEMBER ").Append(name).Append(" AS (").Append(value.Code).Append(") HINT LAZY\n");
                }
                else body.Append("VAR ").Append(name).Append(" = ").Append(value.Code).Append('\n');
                var slot = value with { Code = name };
                common.Add(key, slot);
                bound.Add(node, slot);
            }
        }

        if (define != null) return bound[cells.Single()].Code;
        if (mdx)
        {
            var axis = new string[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                axis[i] = "[Measures].[__MetaAnalyticsCell" + i.ToString(CultureInfo.InvariantCulture) + "]";
                body.Append("MEMBER ").Append(axis[i]).Append(" AS ").Append(bound[cells[i]].Code).Append('\n');
            }
            return body.Append("SELECT {").AppendJoin(", ", axis).Append("} ON 0 FROM [")
                .Append(XmlConvert.VerifyXmlChars(cube!).Replace("]", "]]")).Append(']').ToString();
        }

        if (common.Count > 0) body.Append("RETURN ");
        body.Append("ROW(");
        for (int i = 0; i < cells.Count; i++)
        {
            if (i != 0) body.Append(", ");
            body.Append("\"c").Append(i.ToString(CultureInfo.InvariantCulture)).Append("\", ").Append(bound[cells[i]].Code);
        }
        return body.Append(')').ToString();
    }

    private readonly record struct Slot(string Code, bool Nullable, bool Boolean = false, string? MissingOf = null);
    private static readonly Slot True = new("1", false, true), False = new("0", false, true);

    // Only structural facts are available here. Never compare supplied
    // values, evaluate an aggregate or make a data-dependent decision.
    private static Slot? Simplify(Op op, Slot[] args)
    {
        var a = args[0];
        if (op == Op.Missing && !a.Nullable) return False;
        if (op == Op.Not && a == False) return True;
        if (op == Op.Not && a == True) return False;
        if (op == Op.If)
        {
            if (a == True) return args[1];
            if (a == False) return args[2];
            if (a.Boolean && args[1] == True && args[2] == False) return a;
        }
        if (op is Op.And or Op.Or)
        {
            var identity = op == Op.And ? True : False;
            if (a == identity && args[1].Boolean) return args[1];
            if (args[1] == identity && a.Boolean) return a;
        }
        return null;
    }

    private static string Literal(object? value, bool mdx)
    {
        if (value is null) return mdx ? "NULL" : "BLANK()";
        if (value is string text) return "\"" + XmlConvert.VerifyXmlChars(text).Replace("\"", "\"\"") + "\"";
        if (value is not double number || !double.IsFinite(number))
            throw new InvalidOperationException("Expected a finite numeric value or text.");
        // Preserve double arithmetic even for integral inputs, including
        // values that exceed the signed integer range of the target parser.
        var token = number.ToString("R", CultureInfo.InvariantCulture);
        return "(" + token + (token.Contains('E') ? ")" : "E0)");
    }

    private static int Arity(Op op) => op switch
    {
        Op.Negate or Op.Abs or Op.Sqrt or Op.Exp or Op.Log or Op.Missing or Op.Not or
            Op.Upper or Op.Trim or Op.Text or Op.Floor => 1,
        Op.If => 3,
        _ => 2
    };

    private static Slot Formula(Op op, Slot[] args, bool mdx)
    {
        int arity = args.Length;
        string missing = mdx ? "NULL" : "BLANK()";
        string and = mdx ? " AND " : " && ";
        string or = mdx ? " OR " : " || ";
        string Empty(string x) => (mdx ? "IsEmpty(" : "ISBLANK(") + x + ")";
        string Choose(string test, string yes, string no) => (mdx ? "IIF(" : "IF(") + test + ", " + yes + ", " + no + ")";
        string Flag(string test) => Choose(test, "1", "0");
        string a = args[0].Code;
        string b = arity > 1 ? args[1].Code : "";
        if (op == Op.Missing) return new(Flag(Empty(a)), false, true, a);

        string value = op switch
        {
            Op.Add => $"{a} + {b}",
            Op.Subtract => $"{a} - {b}",
            Op.Multiply => $"{a} * {b}",
            Op.Divide => $"Divide({a}, {b})",
            Op.Power => $"{a} ^ {b}",
            Op.Negate => $"-({a})",
            Op.Abs => $"Abs({a})",
            Op.Sqrt => mdx ? $"Sqr({a})" : $"SQRT({a})",
            Op.Exp => $"Exp({a})",
            Op.Log => mdx ? $"VBA![Log]({a})" : $"LN({a})",
            Op.Round => mdx ? MdxRound(a, b) : $"ROUND({a}, {b})",
            Op.Equal => Flag($"{a} = {b}"),
            Op.Less => Flag($"{a} < {b}"),
            Op.Greater => Flag($"{a} > {b}"),
            Op.And => Flag($"({a} <> 0){and}({b} <> 0)"),
            Op.Or => Flag($"({a} <> 0){or}({b} <> 0)"),
            Op.Not => Flag($"{a} = 0"),
            Op.If => Choose($"{a} <> 0", b, args[2].Code),
            Op.Upper => mdx ? $"UCase({a})" : $"UPPER({a})",
            Op.Trim => mdx ? $"Trim({a})" : DaxTrim(a),
            Op.Text => mdx ? $"CStr({a})" : $"FORMAT({a}, \"General Number\", \"en-US\")",
            Op.Concat => mdx ? $"CStr({a}) + CStr({b})" : $"{a} & {b}",
            Op.Floor => $"Int({a})",
            _ => throw new InvalidOperationException($"Unsupported native operation '{op}'.")
        };

        // Guard operands independently of native blank coercion. An unchosen
        // conditional branch has no effect on the result.
        var guards = new List<string>();
        if (args[0].Nullable) guards.Add(Empty(a));
        if (arity == 2 && args[1].Nullable) guards.Add(Empty(b));
        if (op == Op.Sqrt) guards.Add(a + " < 0");
        if (op == Op.Log) guards.Add(a + " <= 0");
        if (op == Op.Power)
            guards.Add($"(({a} < 0){and}({b} <> Int({b}))){or}(({a} = 0){and}({b} <= 0))");
        if (guards.Count > 0) value = Choose(string.Join(or, guards), missing, value);
        bool boolean = op is Op.And or Op.Or or Op.Not or Op.Equal or Op.Less or Op.Greater ||
            op == Op.If && args[1].Boolean && args[2].Boolean;
        bool nullable = guards.Count != 0 || op == Op.Divide;
        // In IF(missing(x), fallback, x), the last branch is known present.
        // Preserve the native branch and the type of either possible answer.
        if (op == Op.If)
            nullable |= args[1].Nullable || args[2].Nullable && args[0].MissingOf != args[2].Code;
        return new(value, nullable, boolean);
    }

    // MDX Round uses midpoint-to-even. Scale in decimal so 1.005 rounds to
    // 1.01 rather than landing just below the binary midpoint.
    private static string MdxRound(string value, string digits)
    {
        string scale = $"CDec(10 ^ {digits})";
        return $"IIF({value} < 0, -1, 1) * Int(CDec(Abs({value})) * {scale} + CDec(0.5)) / {scale}";
    }

    // DAX TRIM also collapses interior runs of spaces. Keep everything
    // between the first and last non-space characters.
    private static string DaxTrim(string text) =>
        $"(VAR __MetaCharacters = FILTER(GENERATESERIES(1, LEN({text})), MID({text}, [Value], 1) <> \" \") " +
        "VAR __MetaStart = MINX(__MetaCharacters, [Value]) " +
        $"RETURN IF(ISEMPTY(__MetaCharacters), \"\", MID({text}, __MetaStart, MAXX(__MetaCharacters, [Value]) - __MetaStart + 1)))";
}
