using System.Text;
using static MetaAnalytics.Script.Analysis.PlanParser;

namespace MetaAnalytics.Script.Analysis;

internal sealed class PlanWriter
{
    private readonly HashSet<object> qualified = new(ReferenceEqualityComparer.Instance);

    internal static string Write(Plan plan) => "model " + Name(plan.Name) + Environment.NewLine + Body(plan);

    internal static string Body(Plan plan) => new PlanWriter().WriteBody(plan, null);

    internal static string TableBody(Plan plan, IReadOnlySet<AnalysisSymbol> references)
    {
        var writer = new PlanWriter();
        foreach (var (node, symbol) in plan.Links)
            if (references.Contains(symbol)) writer.qualified.Add(node);
        return writer.WriteBody(plan, references.Select(s => s.Name).ToHashSet(StringComparer.Ordinal));
    }

    private string WriteBody(Plan plan, HashSet<string>? implicitRoles)
    {
        if (plan.Declarations.Count == 0) throw Invalid("empty analysis");
        var result = new StringBuilder();
        Kind? prior = null;
        int reports = 0;
        foreach (var declaration in plan.Declarations)
        {
            var (kind, name, parameters, body) = declaration;
            if (kind == Kind.Role && implicitRoles?.Contains(name) == true) continue;
            if (prior is null || prior is Kind.Input or Kind.Role && kind is not (Kind.Input or Kind.Role))
                result.Append('\n');
            if (kind != Kind.Definition && parameters.Count != 0)
                throw Invalid(name);
            string prefix = name == "show" && parameters.Count != 0 ? Quote(name, '\u0060') : Name(name);
            string text = kind switch
            {
                Kind.Input or Kind.Role => (kind == Kind.Input ? "input " : "role ") + prefix + ": " + Identifier(body),
                Kind.Scenario when body is Call { Operation: "record" } scenario =>
                    "scenario " + prefix + " " + Record(scenario.Arguments, scenario: true),
                Kind.Detail => "detail " + prefix + " = " + Show(body),
                Kind.Publication => "publish " + prefix + " as " + Show(body),
                Kind.Ordering when body is Call { Operation: "ordered" } order =>
                    "order " + prefix + " = " + Order(order.Arguments, declaration: true),
                Kind.Report when body is Call { Operation: "show" } report && name == "show" + ++reports =>
                    Report(report.Arguments),
                Kind.Definition => prefix + Parameters(parameters) + " = " + Show(body),
                _ => throw Invalid(name)
            };
            result.Append(text).Append('\n');
            prior = kind;
        }
        var choices = plan.Choices.Where(c => implicitRoles?.Contains(c.Role) != true).ToArray();
        if (choices.Length > 0) result.AppendLine();
        foreach (var choice in choices.OrderBy(c => c.Role, StringComparer.Ordinal))
        {
            result.Append("apply ").Append(Name(choice.Role)).Append(' ');
            if (choice.Independent) result.Append("independent");
            else if (choice.Unresolved) result.Append("unresolved");
            else result.Append("via ").Append(string.Join(", ", choice.Routes.OrderBy(r => r.Table, StringComparer.Ordinal)
                .Select(r => Name(r.Table) + "." + Name(r.Column) + (r.UnknownMember switch
                {
                    null => "",
                    string s => " unknown " + Quote(s, '"'),
                    long n => " unknown " + n.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    _ => throw Invalid("unknown member")
                }))));
            result.AppendLine();
        }
        // Only CR/LF delimit statements. Unicode separators are legal key data.
        return result.ToString().Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
    }

    private static InvalidOperationException Invalid(string name) =>
        new($"Cannot write this form of '{name}' in an analysis.");

    internal static string Name(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Contains('\n') || name.Contains('\r')) throw Invalid(name);
        if (!char.IsDigit(name[0]) && name.All(c => char.IsLetterOrDigit(c) || c == '_')) return name;
        return Quote(name, '\u0060');
    }

    private static string Quote(string value, char delimiter)
    {
        if (value.Contains('\n') || value.Contains('\r')) throw Invalid("multiline value");
        return delimiter + value.Replace(delimiter.ToString(), new string(delimiter, 2)) + delimiter;
    }

    internal static string Subject(string name) =>
        name is "if" or "regress" or "sample" or "approximate" or "top" or "bottom" or "solve" or "hierarchy"
            ? Quote(name, '\u0060') : Name(name);

    private static string Identifier(Term term) =>
        term is Symbol symbol ? Name(symbol.Name) : throw Invalid("identifier");

    private static string Parameters(List<Formal> parameters) => parameters.Count == 0 ? "" :
        "(" + string.Join(", ", parameters.Select(p => Name(p.Type) + " " + Name(p.Name))) + ")";

    private string ArgumentText(Argument part) =>
        (part.Name == null ? "" : (qualified.Contains(part) ? part.Name : Name(part.Name)) + ": ") +
        Show(part.Value, inList: true);

    private string Commas(IEnumerable<Argument> parts) => string.Join(", ", parts.Select(ArgumentText));

    private string Record(List<Argument> fields, bool scenario = false)
    {
        if (fields.Count == 0) throw Invalid("record");
        if (!scenario && fields.All(field => field.Name == null)) return "{ " + Commas(fields) + " }";
        var lines = fields.Select(field =>
            Name(field.Name ?? throw Invalid("record field")) + (scenario ? " = " : ": ") + Show(field.Value));
        return "{\n    " + string.Join("\n", lines).Replace("\n", "\n    ") + "\n}";
    }

    private string Report(List<Argument> parts)
    {
        if (parts.Count == 0 || parts[0] is not { Name: null, Value: Call { Operation: "values" } values } ||
            values.Arguments.Count == 0 || values.Arguments.Any(v => v.Name != null)) throw Invalid("show");
        // Parenthesize clauses used *inside* a value so 'by' and 'where'
        // cannot be mistaken for grouping and filtering the report.
        var text = new StringBuilder("show ").Append(string.Join(", ", values.Arguments.Select(v => Show(v.Value, 4, inList: true))));
        string separator = parts.Count > 3 ? "\n    " : " ";
        foreach (var (value, key) in parts.Skip(1))
        {
            string clause = key switch
            {
                "total" when value is Symbol { Name: "true" } => "total",
                "drill" => "drill through " + Identifier(value),
                "order" when value is Call { Operation: "ordered" } order => "order " + Order(order.Arguments, true),
                "by" or "across" or "subtotal" when value is Call { Operation: "tuple" } tuple &&
                    tuple.Arguments.Count >= 2 && tuple.Arguments.All(a => a.Name == null) =>
                    key + " " + string.Join(", ", tuple.Arguments.Select(a => Show(a.Value, 4, inList: true))),
                "by" or "across" or "subtotal" or "where" or "keep" => key + " " + Show(value, 4),
                _ => throw Invalid("show clause")
            };
            text.Append(separator).Append(clause);
        }
        return text.ToString();
    }

    private string Order(List<Argument> args, bool declaration)
    {
        if (args.Count < 2 || args[0].Name != null) throw Invalid("order");
        var text = new StringBuilder(Show(args[0].Value, 3)).Append(declaration ? " by " : " ordered by ");
        for (int i = 1; i < args.Count; i++)
        {
            if (args[i].Name == "within" && i > 1 && i == args.Count - 1)
                text.Append(" within ").Append(Show(args[i].Value, 4));
            else if (args[i] is { Name: null, Value: Call { Operation: "asc" or "desc", Arguments: [{ Name: null } key] } direction })
            {
                if (i > 1) text.Append(", ");
                text.Append(Show(key.Value, 4)).Append(' ').Append(direction.Operation);
            }
            else throw Invalid("order key");
        }
        return text.ToString();
    }

    internal string Show(Term term, int minimum = 0, bool inList = false)
    {
        if (term is Number literal)
        {
            var parts = literal.Value.Split('.');
            if (parts.Length > 2 || parts.Any(part => part.Length == 0 || !part.All(char.IsAsciiDigit)))
                throw Invalid("number");
            return literal.Value;
        }
        if (term is TextValue text) return Quote(text.Value, '"');
        if (term is Symbol reference && qualified.Contains(term)) return reference.Name;
        if (term is Symbol name) return Subject(name.Name);
        if (term is Property p) return Show(p.Subject, Postfix) + "." + Name(p.Name);
        if (term is not Call call) throw Invalid("term");

        var (op, args) = call;
        string Wrap(string value, int strength) => strength < minimum ? "(" + value + ")" : value;
        // A matching list or an order can consume the next field, even when
        // nested in another expression such as the final branch of an if.
        if (inList && op is "ordered" or "shifted") minimum = Math.Max(minimum, Precedence(op) + 1);
        string Part(int i, int strength = 0) => Show(args[i].Value, strength, inList);
        bool positional = args.All(a => a.Name == null);
        int n = args.Count;
        int power = Precedence(op);

        if (op == "record") return Record(args);
        if (op == "ordered") return Wrap(Order(args, false), power);
        if (op == "scope" && n >= 2 && args[0].Name == null)
            return Part(0, Postfix) + "[" + Commas(args.Skip(1)) + "]";
        if (op == "sample" && n >= 2 && args[0].Name == null && args[1].Name == null)
        {
            var sample = new StringBuilder("sample ").Append(Part(0, Prefix)).Append(' ').Append(Part(1));
            foreach (var (value, option) in args.Skip(2))
                sample.Append(option switch
                {
                    "stratifiedBy" => " stratified by " + Show(value, inList: inList),
                    "replacement" when value is Symbol { Name: "true" } => " with replacement",
                    "replacement" when value is Symbol { Name: "false" } => " without replacement",
                    "seed" => " seed " + Show(value, inList: inList),
                    _ => throw Invalid("sample option")
                });
            return Wrap(sample.ToString(), 0);
        }
        if (op == "approximate" && args is [{ Name: null }, { Name: "within" }, { Name: "confidence" }])
            return Wrap($"approximate {Part(0)} within {Part(1)} at {Part(2)} confidence", 0);
        if (positional)
        {
            switch (op)
            {
                case "tuple" when n >= 2:
                    return "(" + Commas(args) + ")";
                case "percent" when n == 1: return Part(0, Postfix) + "%";
                case "relative" when n == 1 && args[0].Value is Call { Operation: ".." }:
                    return Wrap(Part(0) + " relative", Precedence(".."));
                case "if" when n == 3:
                    return Wrap($"if {Part(0)} then {Part(1)} else {Part(2)}", 0);
                case "for" when n == 3:
                    return Wrap($"{Part(2, 1)} for {Identifier(args[0].Value)} in {Part(1, 2)}", power);
                case "top" or "bottom" when n == 3 || n == 4 && args[3].Value is Symbol { Name: "ties" }:
                    return Wrap($"{op} {Part(0, Prefix)} {Part(1, 3)} by {Part(2)}" + (n == 4 ? " with ties" : ""), 0);
                case "shifted" when n >= 3:
                    return Wrap($"{Part(0, power)} shifted {Part(1, Prefix)} {Part(2, Prefix)}" +
                        (n == 3 ? "" : " matching " + Commas(args.Skip(3))), power);
                case "over" when n == 3:
                    var reducer = Identifier(args[2].Value) switch
                    {
                        "lastKnown" => "last known", "firstKnown" => "first known", var other => other
                    };
                    return Wrap($"{Part(0, power)} over {Part(1, Prefix)} {reducer}", power);
                case "regress" when n == 3: return Wrap($"regress {Part(0)} on {Part(1, 11)} in {Part(2)}", 0);
                case "hierarchy" when n == 2: return Wrap($"hierarchy {Identifier(args[0].Value)} under {Part(1)}", 0);
                case "solve" when n == 2: return Wrap($"solve {Identifier(args[0].Value)} where {Part(1)}", 0);
                case "first" or "last" when n == 2 && args[0].Value is Symbol:
                    return Wrap($"{op} {Part(0)} in {Part(1)}", 0);
                case "+" or "-" when n == 1:
                    return Wrap(op + Part(0, Postfix), Prefix);
                case "distinct" when n == 1:
                    return args[0].Value is Call { Operation: "tuple" } ? "distinct " + Part(0) : "distinct(" + Part(0) + ")";
                case "empty" or "missing" or "not" or "selected" or "any" when n == 1:
                    var operand = args[0].Value;
                    if (operand is Symbol keyword && (IsBoundary(keyword.Name) || keyword.Name == "order")
                        || operand is Call { Operation: "+" or "-", Arguments.Count: 1 })
                        return op + "(" + Part(0) + ")";
                    return Wrap(op + " " + Part(0, Prefix), op == "not" ? Precedence("and") : Prefix);
            }
            if (power > 0 && n == 2 && op is not ("for" or "shifted" or "over"))
            {
                string separator = op == ".." ? ".." : " " + op + " ";
                return Wrap(Part(0, power + (op == "^" ? 1 : 0)) + separator + Part(1, power + (op == "^" ? 0 : 1)), power);
            }
        }
        if (op is "if" or "for" or "over" or "shifted" or "scope" or "top" or "bottom" or
            "approximate" or "sample" or "solve" or "hierarchy" or "regress" or "tuple" or
            "empty" or "missing" or "not" or "selected" or "any" or "distinct" || power > 0)
            throw Invalid(op);
        return Name(op) + "(" + Commas(args) + ")";
    }
}
