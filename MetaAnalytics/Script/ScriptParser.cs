using System.Globalization;
using MetaAnalytics.Script.Analysis;
using Meta.Operations.Domain;

namespace MetaAnalytics.Script;

// These are transient source locations and syntax. Only the analytical objects are persisted.
internal readonly record struct Token(string Text, int Line, int Column, bool Quoted = false, bool Literal = false)
{
    internal InvalidOperationException Error(string message) =>
        new($"Script line {Line}, column {Column}: {message}");
}

internal sealed record ModelDefinition(Token Name)
{
    internal List<Source> Domains { get; } = [];
    internal List<Role> Roles { get; } = [];
    internal List<CalendarDeclaration> Calendars { get; } = [];
    internal List<PopulationDeclaration> Populations { get; } = [];
    internal List<OrderDeclaration> Orders { get; } = [];
    internal List<Source> Sources { get; } = [];
    internal List<Definition> Definitions { get; } = [];
}
internal sealed record Source(Token Name, List<Field> Fields, List<Association> Associations);
internal sealed record Role(Token Name, Token Domain);
internal sealed record CalendarDeclaration(Token Name, Token Role, List<(Token Level, Token Column)> Levels);
internal sealed record PopulationDeclaration(Token Name, List<Token> Roles, Token Occurrences);
internal sealed record PopulationReading(Token Source, Token Population, bool PerOccurrence, bool Selected = false) : Expression(Source);
internal sealed record OrderDeclaration(Token Name, Token Population, Token SortMeasure, bool Selected, bool Descending);
internal sealed record OrderLocation(Token Order, bool Rank) : Expression(Order);
internal sealed record OrderValue(Token Source, Token Order, int Number, bool Absolute) : Expression(Source);
internal enum Observation { Total, FirstDay, LastDay, FirstPresent, LastPresent }
internal sealed record CalendarReading(Token Source, Token Calendar, Token Level, string Window,
    int Argument, Observation Result) : Expression(Source);
internal sealed record Association(Token Role, Token Field);
internal sealed record Field(Token Name, Token Type, bool Key, bool Nullable);
internal sealed record Definition(Token Name, Token? Table, Token? Role, bool Hidden, Expression Body);
internal abstract record Expression(Token At)
{
    internal const int MaxDepth = 100;
}
internal sealed record Reference(Token Name, bool ById = false) : Expression(Name);
internal sealed record Integer(Token Value) : Expression(Value);
internal sealed record Aggregate(Token Function, Token Table, Token Column, bool Known) : Expression(Function);
internal sealed record RowCount(Token Function, Token Table) : Expression(Function);
internal sealed record PeerReading(Token Function, Token Score, Token Role) : Expression(Function);
internal sealed record Arithmetic(Token Op, Expression Left, Expression Right) : Expression(Op)
{
    internal static int Precedence(string op) => op switch { "*" or "/" => 2, "+" or "-" => 1, _ => 0 };
}
internal sealed record Choice(Token Op, Expression Left, Expression Right, Expression Yes, Expression? No) : Expression(Op);

internal sealed class ScriptParser
{
    private readonly List<Token> tokens = [];
    private int index;
    private Token Current => tokens[index];
    private bool Is(string text) => !Current.Quoted && Current.Text == text;
    private bool IsCall(string text) => Is(text) && tokens[index + 1] is { Quoted: false, Text: "(" };

    // Retain line boundaries outside parentheses for the stored expression grammar.
    // The entire file has already been tokenized, including comments and escapes.
    internal ScriptParser(IReadOnlyList<PlanParser.Lexeme> source, ref int position)
    {
        int depth = 0;
        while (position < source.Count - 1)
        {
            var word = source[position];
            if (word.Syntax == "}") break;
            if (depth == 0 && word.Line > source[position - 1].Line)
                tokens.Add(new Token("\n", word.Line, word.Column));
            if (word.Syntax == "(" && ++depth > Expression.MaxDepth) throw word.Error("Parentheses nested too deeply.");
            if (word.Syntax == ")") depth--;
            tokens.Add(new Token(word.Value, word.Line, word.Column,
                word.Kind is PlanParser.Class.QuotedName or PlanParser.Class.Text, word.Kind == PlanParser.Class.Text));
            position++;
        }
        tokens.Add(new Token("", source[position].Line, source[position].Column));
    }

    internal void Parse(ModelDefinition schema)
    {
        Newlines();
        if (Is("")) throw Current.Error("Expected a stored declaration.");
        while (!Is(""))
        {
            if (Take("role"))
            {
                var name = Name();
                Expect(":");
                schema.Roles.Add(new Role(name, Name()));
            }
            else if (Take("domain")) schema.Domains.Add(ReadSource(domain: true));
            else if (Take("source")) schema.Sources.Add(ReadSource(domain: false));
            else if (Is("population") && tokens[index + 1] is not { Quoted: false, Text: "=" or "by" or "on" })
            {
                index++;
                var name = Name();
                Expect("by");
                var roles = new List<Token>();
                do { Newlines(); roles.Add(Name()); } while (Take(","));
                Expect("=");
                Newlines();
                schema.Populations.Add(new PopulationDeclaration(name, roles, Name()));
            }
            else if (Is("order") && tokens[index + 1] is not { Quoted: false, Text: "=" or "by" or "on" })
            {
                index++;
                var name = Name();
                Expect("=");
                Newlines();
                var selected = IsCall("selected");
                var population = selected ? ReadSelectedPopulation() : Name();
                Expect("by");
                var score = Name();
                var descending = Take("desc");
                if (!descending) Take("asc");
                schema.Orders.Add(new OrderDeclaration(name, population, score, selected, descending));
            }
            else if (Is("calendar") && tokens[index + 1] is not { Quoted: false, Text: "=" or "by" or "on" })
            {
                index++;
                var name = Name();
                Expect("on");
                var calendar = new CalendarDeclaration(name, Name(), []);
                Expect("(");
                do
                {
                    var level = Name();
                    calendar.Levels.Add((level, Take("=") ? Name() : level));
                } while (Take(","));
                Expect(")");
                schema.Calendars.Add(calendar);
            }
            else
            {
                bool hidden = Take("hidden");
                var name = Name();
                Token? table = Take("on") ? Name() : null;
                Token? role = Take("by") ? Name() : null;
                Expect("=");
                Newlines();
                schema.Definitions.Add(new Definition(name, table, role, hidden, ReadExpression()));
            }
            EndLine();
        }
    }

    private Source ReadSource(bool domain)
    {
        var source = new Source(Name(), [], []);
        Expect("(");
        do
        {
            var key = Take("key");
            var name = Name();
            Expect(":");
            source.Fields.Add(new Field(name, Name(), key, Take("?")));
        } while (Take(","));
        Expect(")");
        if (domain) return source;

        int end = index;
        Newlines();
        if (!Take("by")) index = end;
        else
        {
            do
            {
                Newlines();
                var role = Name();
                Expect("=");
                source.Associations.Add(new Association(role, Name()));
            } while (Take(","));
        }
        return source;
    }

    private Expression ReadExpression(int precedence = 0, int depth = 0)
    {
        if (depth > Expression.MaxDepth) throw Current.Error("Expression nested too deeply.");
        var start = Current;
        Expression left;
        if (Take("("))
        {
            left = ReadExpression(0, depth + 1);
            Expect(")");
        }
        else if (Take("if"))
        {
            var a = ReadExpression(0, depth + 1);
            var op = Current;
            if (op.Quoted || op.Text is not ("=" or "!=" or "<" or ">" or "<=" or ">="))
                throw op.Error("Expected a numeric comparison.");
            index++;
            var b = ReadExpression(0, depth + 1);
            Expect("then");
            var yes = ReadExpression(0, depth + 1);
            Expect("else");
            var no = Take("missing") ? null : ReadExpression(0, depth + 1);
            left = new Choice(op, a, b, yes, no);
        }
        else if (Is("-") || (!Current.Quoted && Current.Text.Length > 0 && char.IsAsciiDigit(Current.Text[0])))
        {
            bool negative = Take("-");
            if (Current.Quoted || !int.TryParse((negative ? "-" : "") + Current.Text,
                NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
                throw start.Error("Expected a signed 32-bit integer constant.");
            index++;
            left = new Integer(start with { Text = value.ToString(CultureInfo.InvariantCulture) });
        }
        else
        {
            var name = Name();
            left = Take("(") ? ReadCall(name) :
                Is("[") ? ReadScope(name, Observation.Total) : new Reference(name);
        }

        while (true)
        {
            int rank = Current.Quoted ? 0 : Arithmetic.Precedence(Current.Text);
            if (rank <= precedence) return left;
            var op = tokens[index++];
            Newlines();
            left = new Arithmetic(op, left, ReadExpression(rank, depth + 1));
        }
    }

    private Expression ReadCall(Token name)
    {
        if (name.Quoted) throw name.Error("Expected a function name.");
        if (name.Text is "first" or "last")
        {
            bool present = IsCall("known");
            if (present) { index++; Expect("("); }
            var result = name.Text == "first"
                ? (present ? Observation.FirstPresent : Observation.FirstDay)
                : (present ? Observation.LastPresent : Observation.LastDay);
            var reading = ReadScope(Name(), result);
            if (present) Expect(")");
            Expect(")");
            return reading;
        }
        if (name.Text == "measure")
        {
            if (!Current.Literal) throw Current.Error("Expected a quoted measure identity.");
            var id = tokens[index++];
            if (!MetaIdentity.TryValidate(id.Text, out var error)) throw id.Error(error);
            Expect(")");
            return new Reference(id, ById: true);
        }
        if (name.Text == "position")
        {
            var order = Name();
            Expect(")");
            return new OrderLocation(order, Rank: false);
        }
        if (name.Text == "place")
        {
            var score = Name();
            if (Take(")")) return new OrderLocation(score, Rank: true);
            if (Take("by")) return SelectedFamily(name, score);
            Expect(",");
            var role = Name();
            Expect(",");
            Expect("selected");
            Expect("(");
            SameRole(role);
            Expect(")");
            Expect(")");
            return new PeerReading(name, score, role);
        }
        if (name.Text is not ("sum" or "mean" or "count" or "min" or "max"))
            throw name.Error($"Unsupported measure function '{name.Text}'.");
        bool distinct = name.Text == "count" && IsCall("distinct");
        bool known = IsCall("known");
        if (distinct || known) { index++; Expect("("); }
        var subject = Name();
        if (name.Text == "count" && !distinct && !known && Take(")"))
            return new RowCount(name, subject);
        if (name.Text is "sum" or "mean" && known && Take("by"))
        {
            // "selected" alone may name a population or a role in the expanded form.
            if (name.Text == "sum" && IsCall("selected"))
            {
                var reading = new PopulationReading(subject, ReadSelectedPopulation(), PerOccurrence: true, Selected: true);
                Expect(")");
                Expect(")");
                return reading;
            }
            if (Is("selected") && tokens[index + 1] is not { Quoted: false, Text: ")" })
                return SelectedFamily(name, subject);
            var role = Name();
            Expect(")");
            Expect(")");
            if (name.Text == "sum" && !Is("[")) return new PopulationReading(subject, role, PerOccurrence: true);
            Expect("[");
            SameRole(role);
            Expect(":");
            Expect("selected");
            Expect("]");
            return new PeerReading(name, subject, role);
        }
        Expect(".");
        var column = Name();
        if (known || distinct) Expect(")");
        Expect(")");
        return new Aggregate(distinct ? name with { Text = "distinct" } : name, subject, column, known);
    }

    private Expression ReadScope(Token source, Observation result)
    {
        Expect("[");
        if (result == Observation.Total && IsCall("selected"))
        {
            var reading = new PopulationReading(source, ReadSelectedPopulation(), PerOccurrence: false, Selected: true);
            Expect("]");
            return reading;
        }
        if (result == Observation.Total && IsCall("at"))
        {
            Expect("at");
            Expect("(");
            var order = Name();
            Expect(",");
            var position = ReadOrderNumber(absolute: true);
            Expect(")");
            Expect("]");
            return new OrderValue(source, order, position, Absolute: true);
        }
        var window = Name();
        if (result == Observation.Total && Take("]"))
            return new PopulationReading(source, window, PerOccurrence: false);
        if (result == Observation.Total && (Is("-") || Is("+")))
        {
            var offset = ReadOrderNumber(absolute: false);
            Expect("]");
            return new OrderValue(source, window, offset, Absolute: false);
        }
        if (window.Quoted || window.Text is not ("toDate" or "trailing" or "period" or "corresponding"))
            throw window.Error("Expected toDate, trailing, period or corresponding.");
        Expect("(");
        var calendar = Name();
        Expect(".");
        var level = Name();
        int argument = 0;
        if (window.Text != "toDate")
        {
            Expect(",");
            bool negative = Take("-");
            if (Current.Quoted || !int.TryParse(Current.Text, NumberStyles.None, CultureInfo.InvariantCulture, out argument))
                throw Current.Error("Expected a day count or period offset in the range -2147483647 to 2147483647.");
            if (negative) argument = -argument;
            if (window.Text == "trailing" && argument <= 0)
                throw Current.Error("Expected a positive number of days.");
            index++;
        }
        Expect(")");
        Expect("]");
        return new CalendarReading(source, calendar, level, window.Text, argument, result);
    }

    private int ReadOrderNumber(bool absolute)
    {
        var negative = !absolute && Take("-");
        if (!absolute && !negative) Expect("+");
        if (Current.Quoted || !int.TryParse((negative ? "-" : "") + Current.Text,
                NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) || absolute && value < 1)
            throw Current.Error(absolute ? "Expected a positive 32-bit position." : "Expected a signed 32-bit offset.");
        index++;
        return value;
    }

    private Token ReadSelectedPopulation()
    {
        Expect("selected");
        Expect("(");
        var population = Name();
        Expect(")");
        return population;
    }

    private PeerReading SelectedFamily(Token function, Token score)
    {
        Expect("selected");
        var role = Name();
        if (function.Text != "place") Expect(")"); // known(...)
        Expect(")");
        return new PeerReading(function, score, role);
    }

    private void SameRole(Token role)
    {
        var selected = Name();
        if (selected.Text != role.Text)
            throw selected.Error($"The selected population must use role '{role.Text}'.");
    }

    private Token Name()
    {
        var t = Current;
        if (t.Literal || !t.Quoted && (t.Text.Length == 0 || !(char.IsLetter(t.Text[0]) || t.Text[0] == '_')))
            throw t.Error("Expected a name.");
        if (!MetaIdentity.TryValidate(t.Text, out var error)) throw t.Error(error);
        index++;
        return t;
    }

    private bool Take(string text)
    {
        if (!Is(text)) return false;
        index++;
        return true;
    }

    private void Expect(string text)
    {
        if (!Take(text)) throw Current.Error($"Expected '{text}'.");
    }

    private void Newlines() { while (Take("\n")) { } }
    private void EndLine()
    {
        if (!Is("") && !Is("\n")) throw Current.Error($"Unexpected '{Current.Text}' after declaration.");
        Newlines();
    }
}
