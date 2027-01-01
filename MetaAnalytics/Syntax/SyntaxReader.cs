using System.Text;

namespace MetaAnalytics.Syntax;

// Shared lexical conventions. Neither language's expression grammar depends on the other.
internal enum TokenKind { End, Word, Bracket, SingleQuoted, DoubleQuoted, Number, Symbol }

internal readonly record struct Token(TokenKind Kind, string Value, int Offset, int Line, int Column, int Length)
{
    internal bool Is(string syntax) => Kind switch
    {
        TokenKind.Word => StringComparer.OrdinalIgnoreCase.Equals(Value, syntax),
        TokenKind.Symbol => Value == syntax,
        _ => false
    };

    internal FormatException Error(string message) =>
        new($"Line {Line}, column {Column}: {message}");
}

internal sealed class SyntaxReader
{
    private readonly List<Token> tokens = new();
    private int Position { get; set; }
    public Token Current => tokens[Position];
    public Token Peek(int offset = 1) => tokens[Math.Clamp(Position + offset, 0, tokens.Count - 1)];
    public bool End => Current.Kind == TokenKind.End;
    public bool Is(string syntax) => Current.Is(syntax);
    public Token Read() => End ? Current : tokens[Position++];
    public bool Take(string syntax)
    {
        if (!Is(syntax)) return false;
        Read();
        return true;
    }

    public Token Expect(string syntax) => Is(syntax) ? Read() : throw Error($"Expected '{syntax}'.");
    public FormatException Error(string message) => Current.Error(message);

    internal SyntaxReader(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        int i = 0, line = 1, startOfLine = 0;
        char At(int ahead = 0) => i + ahead < text.Length ? text[i + ahead] : '\0';
        void Next()
        {
            char c = text[i++];
            if (c == '\r' || c == '\n')
            {
                if (c == '\r' && At() == '\n') i++;
                line++;
                startOfLine = i;
            }
        }
        while (i < text.Length)
        {
            char first = At();
            if (char.IsWhiteSpace(first) || (i == 0 && first == '\ufeff'))
            {
                Next();
                continue;
            }

            int start = i, row = line, col = start - startOfLine + 1;
            void Emit(TokenKind kind, string? value = null) =>
                tokens.Add(new Token(kind, value ?? text[start..i], start, row, col, i - start));
            FormatException Invalid(string message) => new($"Line {row}, column {col}: {message}");

            if ((first is '/' or '-') && At(1) == first)
            {
                while (i < text.Length && At() is not ('\r' or '\n')) i++;
                continue;
            }
            if (first == '/' && At(1) == '*')
            {
                i += 2;
                while (i < text.Length && !(At() == '*' && At(1) == '/')) Next();
                if (i == text.Length) throw Invalid("Unterminated comment.");
                i += 2;
                continue;
            }
            if (first is '[' or '\'' or '"')
            {
                char delimiter = first == '[' ? ']' : first;
                int from = ++i;
                StringBuilder? value = null;
                while (true)
                {
                    if (i == text.Length) throw Invalid($"Expected closing '{delimiter}'.");
                    if (At() != delimiter) { Next(); continue; }
                    if (At(1) != delimiter) break;
                    (value ??= new()).Append(text, from, i - from + 1);
                    i += 2;
                    from = i;
                }
                string decoded = value?.Append(text, from, i - from).ToString() ?? text[from..i];
                i++;
                Emit(first switch
                {
                    '[' => TokenKind.Bracket,
                    '\'' => TokenKind.SingleQuoted,
                    _ => TokenKind.DoubleQuoted
                }, decoded);
                continue;
            }
            if (char.IsAsciiDigit(first) || first == '.' && char.IsAsciiDigit(At(1)))
            {
                while (char.IsAsciiDigit(At())) i++;
                if (At() == '.' && (char.IsAsciiDigit(At(1)) || !char.IsLetter(At(1))))
                {
                    i++;
                    while (char.IsAsciiDigit(At())) i++;
                }
                if (At() is 'e' or 'E')
                {
                    i++;
                    if (At() is '+' or '-') i++;
                    if (!char.IsAsciiDigit(At())) throw Invalid("Missing exponent digits.");
                    while (char.IsAsciiDigit(At())) i++;
                }
                Emit(TokenKind.Number);
                continue;
            }
            if (char.IsLetter(first) || first is '_' or '$' or '@')
            {
                i++;
                while (char.IsLetterOrDigit(At()) || At() is '_' or '$' or '@') i++;
                Emit(TokenKind.Word);
                continue;
            }

            if (char.IsControl(first)) throw Invalid("Invalid control character.");
            i += (first, At(1)) switch
            {
                ('!' or '<' or '>' or '=' or ':', '=') or ('<' or '=', '>') or ('|', '|') or ('&', '&') => 2,
                _ => 1
            };
            Emit(TokenKind.Symbol);
        }

        tokens.Add(new Token(TokenKind.End, "", i, line, i - startOfLine + 1, 0));
    }
}

internal static class SyntaxText
{
    public static string Bracket(string value) => "[" + value.Replace("]", "]]") + "]";
    public static string SingleQuoted(string value) => "'" + value.Replace("'", "''") + "'";
    public static string DoubleQuoted(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
    public static string Word(string value) => Check(value, TokenKind.Word);
    public static string Number(string value) => Check(value, TokenKind.Number);

    private static string Check(string value, TokenKind kind)
    {
        var reader = new SyntaxReader(value);
        var token = reader.Read();
        if (token.Kind != kind || token.Length != value.Length || !reader.End)
            throw new InvalidOperationException($"Expected one {kind}.");
        return value;
    }
}
