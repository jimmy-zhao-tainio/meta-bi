using System.Text;

namespace MetaAnalytics.Script.Analysis;

internal sealed partial class PlanParser
{
    private enum Class { Name, QuotedName, Text, Numeric, Operator, End }

    private readonly record struct Lexeme(Class Kind, string Value, int Line, int Column)
    {
        internal bool IsName => Kind is Class.Name or Class.QuotedName;
        internal string? Syntax => Kind is Class.Name or Class.Operator ? Value : null;
        internal InvalidOperationException Error(string message) =>
            new($"Analysis line {Line}, column {Column}: {message}");
    }

    private static List<Lexeme> Scan(string source)
    {
        var result = new List<Lexeme>();
        int line = 1, start = 0, i = 0;
        while (i < source.Length)
        {
            int begin = i;
            char ch = source[i++];
            var at = new Lexeme(Class.Operator, "", line, begin - start + 1);
            if (ch is '\n' or '\r')
            {
                if (ch == '\r' && i < source.Length && source[i] == '\n') i++;
                start = i;
                line++;
                continue;
            }
            if (char.IsWhiteSpace(ch)) continue;
            if (ch == '-' && i < source.Length && source[i] == '-')
            {
                while (i < source.Length && source[i] is not ('\n' or '\r')) i++;
                continue;
            }
            if (ch is '"' or '\u0060')
            {
                // Both text and quoted identifiers double their own delimiter.
                var value = new StringBuilder();
                while (true)
                {
                    if (i == source.Length || source[i] is '\n' or '\r')
                        throw at.Error("Unterminated quoted value.");
                    if (source[i++] != ch) value.Append(source[i - 1]);
                    else if (i < source.Length && source[i] == ch) value.Append(source[i++]);
                    else break;
                }
                result.Add(at with { Kind = ch == '"' ? Class.Text : Class.QuotedName, Value = value.ToString() });
                continue;
            }

            var kind = Class.Operator;
            if (char.IsLetter(ch) || ch == '_')
            {
                kind = Class.Name;
                while (i < source.Length && (char.IsLetterOrDigit(source[i]) || source[i] == '_')) i++;
            }
            else if (char.IsAsciiDigit(ch))
            {
                kind = Class.Numeric;
                while (i < source.Length && char.IsAsciiDigit(source[i])) i++;
                if (i + 1 < source.Length && source[i] == '.' && char.IsAsciiDigit(source[i + 1]))
                {
                    i++;
                    while (i < source.Length && char.IsAsciiDigit(source[i])) i++;
                }
            }
            else if (i < source.Length && (ch is '<' or '>' or '!' && source[i] == '=' || ch == '.' && source[i] == '.'))
                i++;
            result.Add(at with { Kind = kind, Value = source[begin..i] });
        }
        result.Add(new Lexeme(Class.End, "", line, i - start + 1));
        return result;
    }

    private readonly List<Lexeme> tokens;
    private int index;
    private Lexeme Current => tokens[index];
    private Lexeme Peek(int by = 1) => tokens[Math.Min(index + by, tokens.Count - 1)];
    private bool End => Current.Kind == Class.End;
    private bool NewLine => index > 0 && Current.Line > tokens[index - 1].Line;
    private bool Take(string syntax)
    {
        if (Current.Syntax != syntax) return false;
        index++;
        return true;
    }

    private void Expect(string syntax)
    {
        if (!Take(syntax)) throw Current.Error($"Expected '{syntax}'.");
    }

    private string Name()
    {
        if (!Current.IsName || string.IsNullOrWhiteSpace(Current.Value))
            throw Current.Error("Expected a name.");
        return tokens[index++].Value;
    }

    private void EndLine()
    {
        if (!End && !NewLine)
            throw Current.Error($"Unexpected '{Current.Value}'. Expected a new declaration on the next line.");
    }
}
