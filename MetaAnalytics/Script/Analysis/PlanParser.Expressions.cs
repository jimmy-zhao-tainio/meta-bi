namespace MetaAnalytics.Script.Analysis;

internal sealed partial class PlanParser
{
    // Only the *outer* expression of a clause stops at a delimiter. Parentheses,
    // a call, or a subscript start a fresh expression context.
    [Flags]
    private enum Stop { None = 0, By = 1, Where = 2, In = 4 }
    private int depth;
    private const int DepthLimit = 128;
    internal const int Prefix = 16;
    internal const int Postfix = 17;

    internal static int Precedence(string? op) => op switch
    {
        "for" => 1,
        "by" or "ordered" => 2,
        "where" => 3,
        "shifted" or "over" => 4,
        "union" or "except" => 5,
        "intersect" or "cross" => 6,
        "of" or "via" => 7,
        "or" => 8,
        "and" => 9,
        "=" or "!=" or "<" or "<=" or ">" or ">=" or "in" => 10,
        ".." => 11,
        "&" => 12,
        "+" or "-" => 13,
        "*" or "/" => 14,
        "^" => 15,
        _ => 0
    };

    private bool StartsDefinition => NewLine && Current.IsName &&
        (Peek().Syntax is "=" or ":" || Current.Syntax == "order" && Peek().IsName && Peek(2).Syntax == "=");

    // A selected key and the value 'selected' are different terms. A prefix
    // must have an operand on its own line, never the next declaration.
    internal static bool IsBoundary(string name) =>
        Precedence(name) > 0 || name is "then" or "else" or "across" or "keep" or "subtotal" or "total" or "drill";

    private bool HasOperand => Peek().Line == Current.Line &&
        (Peek().Kind is Class.Numeric or Class.QuotedName or Class.Text || Peek().Syntax is "(" or "{" ||
         Peek().Kind == Class.Name && !IsBoundary(Peek().Value) && !(Peek().Syntax == "order" && Peek(2).IsName));

    private static Call Apply(string op, params Term[] values) =>
        new(op, values.Select(value => new Argument(value)).ToList());

    private Term Read(int minimum = 0, Stop stop = Stop.None)
    {
        if (++depth > DepthLimit) throw Current.Error("Expression nested too deeply.");
        Term left = ReadPrimary(stop);
        for (int length = 0; !End && !StartsDefinition; length++)
        {
            if (length > DepthLimit) throw Current.Error("Expression chain too long.");
            if (Take(".")) { left = new Property(left, Name()); continue; }
            if (Take("%")) { left = Apply("percent", left); continue; }
            if (Take("["))
            {
                var arguments = Arguments("]");
                if (arguments.Count == 0) throw Current.Error("Expected a scope or position.");
                arguments.Insert(0, new(left));
                left = new Call("scope", arguments);
                continue;
            }

            var op = Current.Syntax;
            var power = Precedence(op);
            if (power <= minimum || op == "by" && stop.HasFlag(Stop.By)
                || op == "where" && stop.HasFlag(Stop.Where) || op == "in" && stop.HasFlag(Stop.In)) break;
            index++;
            switch (op)
            {
                case "for":
                    var variable = new Symbol(Name());
                    Expect("in");
                    left = Apply("for", variable, Read(power, stop), left);
                    break;
                case "ordered":
                    Expect("by");
                    left = ReadOrder(left);
                    break;
                case "over":
                    var axis = Read(Prefix);
                    string method = Name();
                    if (method is "last" or "first" && Take("known")) method += "Known";
                    left = Apply("over", left, axis, new Symbol(method));
                    break;
                case "shifted":
                    var offset = Read(Prefix);
                    var level = Read(Prefix);
                    var items = new List<Argument> { new(left), new(offset), new(level) };
                    if (Take("matching"))
                        do items.Add(new(Read(Prefix))); while (Take(","));
                    left = new Call("shifted", items);
                    break;
                default:
                    left = Apply(op!, left, Read(op == "^" ? power - 1 : power, stop));
                    if (op == ".." && Take("relative")) left = Apply("relative", left);
                    break;
            }
        }
        depth--;
        return left;
    }

    private Term ReadPrimary(Stop stop)
    {
        if (Current.Kind == Class.Numeric) return new Number(tokens[index++].Value);
        if (Current.Kind == Class.Text) return new TextValue(tokens[index++].Value);
        if (Take("("))
        {
            var items = ReadList(Stop.None);
            Expect(")");
            return items.Count == 1 ? items[0].Value : new Call("tuple", items);
        }
        if (Take("{")) return ReadRecord();
        if (Current.Syntax is "-" or "+") return Apply(tokens[index++].Value, Read(Prefix));
        if (Take("if"))
        {
            var condition = Read();
            Expect("then");
            var yes = Read();
            Expect("else");
            return Apply("if", condition, yes, Read(0, stop));
        }
        if (Current.Syntax is "last" or "first" && Peek().IsName && Peek(2).Syntax == "in")
        {
            var op = Name();
            var variable = new Symbol(Name());
            Expect("in");
            return Apply(op, variable, Read(0, stop));
        }
        if (Current.Syntax == "solve" && Peek().IsName)
        {
            index++;
            var variable = new Symbol(Name());
            Expect("where");
            return Apply("solve", variable, Read(0, stop));
        }
        if (Current.Syntax == "hierarchy" && Peek().IsName)
        {
            index++;
            var subject = Read(Prefix);
            Expect("under");
            return Apply("hierarchy", subject, Read(0, stop));
        }
        if (Current.Syntax == "regress" && HasOperand && Peek().Syntax != "(")
        {
            index++;
            var response = Read();
            Expect("on");
            var predictor = Read(0, Stop.In);
            Expect("in");
            return Apply("regress", response, predictor, Read(0, stop));
        }
        if (Current.Syntax is "top" or "bottom" && HasOperand && Peek().Syntax != "(")
        {
            string op = Name();
            var count = Read(Prefix);
            var subjects = Read(0, Stop.By);
            Expect("by");
            var score = Read(0, stop);
            if (!Take("with")) return Apply(op, count, subjects, score);
            Expect("ties");
            return Apply(op, count, subjects, score, new Symbol("ties"));
        }
        if (Current.Syntax == "sample" && HasOperand && Peek().Syntax != "(") return Sample(stop);
        if (Current.Syntax == "approximate" && HasOperand && Peek().Syntax != "(")
        {
            index++;
            var estimate = Read(0, stop);
            Expect("within");
            var tolerance = Read(0, stop);
            Expect("at");
            var confidence = Read(0, stop);
            Expect("confidence");
            return new Call("approximate", [new(estimate), new(tolerance, "within"), new(confidence, "confidence")]);
        }
        if (Current.Syntax is "not" or "empty" or "missing" or "selected" or "any" or "distinct" && HasOperand)
        {
            string op = Name();
            if (Take("("))
            {
                var args = ReadList(Stop.None);
                Expect(")");
                if (op == "distinct" && args.Count > 1) return Apply(op, new Call("tuple", args));
                return new Call(op, args);
            }
            return Apply(op, Read(op == "not" ? 9 : Prefix, stop));
        }
        var name = Name();
        return Take("(") ? new Call(name, Arguments(")")) : new Symbol(name);
    }

    private Call Sample(Stop stop)
    {
        Expect("sample");
        var size = Read(Prefix);
        var source = Read(0, stop);
        var options = new List<Argument> { new(size), new(source) };
        if (Take("stratified"))
        {
            Expect("by");
            options.Add(new(Read(0, stop), "stratifiedBy"));
        }
        if (Current.Syntax is "with" or "without")
        {
            var replacement = Take("with");
            if (!replacement) Expect("without");
            Expect("replacement");
            options.Add(new(new Symbol(replacement ? "true" : "false"), "replacement"));
        }
        if (Take("seed")) options.Add(new(Read(0, stop), "seed"));
        return new("sample", options);
    }

    private List<Argument> Arguments(string close)
    {
        var items = new List<Argument>();
        if (Take(close)) return items;
        do
        {
            string? name = null;
            if (close == "]" && Current.IsName && Peek().Syntax == "." && Peek(2).IsName && Peek(3).Syntax == ":")
            {
                var table = Name();
                Expect(".");
                name = TableModel.Qualified(table, Name());
                Expect(":");
            }
            else if (Current.IsName && Peek().Syntax == ":")
            {
                name = Name();
                Expect(":");
            }
            items.Add(new(Read(), name));
        } while (Take(","));
        Expect(close);
        return items;
    }
}
