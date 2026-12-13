using MetaTransformScript;
using static MetaTransformScript.Sql.Parsing.MetaTransformScriptSqlModelBuilder;

namespace MetaTransformScript.Sql.Parsing;

public sealed partial class MetaTransformScriptSqlParser
{
    internal enum TopLevelStatementShape
    {
        BareSelect,
        BareMutation,
        CreateWrappedModule
    }

    public MetaTransformScriptModel ParseSelect(string sqlCode, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlCode);
        var tokens = new MetaTransformScriptSqlLexer(sqlCode).Tokenize();
        var builder = new MetaTransformScriptSqlModelBuilder();
        var parser = new Parser(sqlCode, tokens, builder, null, name);
        parser.ParseSelectDocument();
        return builder.Build();
    }

    public MetaTransformScriptModel ParseSqlCode(
        string sqlCode,
        string? sourcePath = null,
        string? bareSelectName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlCode);

        var tokens = new MetaTransformScriptSqlLexer(sqlCode).Tokenize();
        var builder = new MetaTransformScriptSqlModelBuilder();
        new Parser(sqlCode, tokens, builder, sourcePath, bareSelectName).ParseDocument();
        return builder.Build();
    }

    internal TopLevelStatementShape ParseSqlCodeIntoBuilder(
        string sqlCode,
        MetaTransformScriptSqlModelBuilder builder,
        string? sourcePath = null,
        string? bareSelectName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlCode);
        ArgumentNullException.ThrowIfNull(builder);

        var tokens = new MetaTransformScriptSqlLexer(sqlCode).Tokenize();
        return ParseSqlCodeIntoBuilder(sqlCode, tokens, builder, sourcePath, bareSelectName);
    }

    internal TopLevelStatementShape ParseSqlCodeIntoBuilder(
        string sqlCode,
        IReadOnlyList<MetaTransformScriptSqlToken> tokens,
        MetaTransformScriptSqlModelBuilder builder,
        string? sourcePath = null,
        string? bareSelectName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sqlCode);
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(builder);

        return new Parser(sqlCode, tokens, builder, sourcePath, bareSelectName).ParseDocument();
    }

    private sealed partial class Parser
    {
        private static readonly HashSet<string> ClauseKeywords = new(StringComparer.OrdinalIgnoreCase)
        {
            "AS",
            "FROM",
            "WHERE",
            "GROUP",
            "HAVING",
            "WINDOW",
            "ORDER",
            "OFFSET",
            "FETCH",
            "WITH",
            "UNION",
            "EXCEPT",
            "INTERSECT",
            "JOIN",
            "PIVOT",
            "UNPIVOT",
            "INNER",
            "LEFT",
            "RIGHT",
            "FULL",
            "CROSS",
            "OUTER",
            "ON",
            "SET",
            "INTO",
            "VALUES",
            "USING",
            "WHEN",
            "MATCHED",
            "THEN",
            "UPDATE",
            "DELETE",
            "INSERT",
            "MERGE",
            "TRUNCATE",
            "TABLE",
            "BY",
            "SOURCE",
            "TARGET",
            "OUTPUT",
            "OPTION",
            "TOP",
            "PERCENT",
            "GO"
        };

        private static readonly HashSet<string> SupportedTargetHintKeywords = new(StringComparer.OrdinalIgnoreCase)
        {
            "FORCESEEK",
            "HOLDLOCK",
            "INDEX",
            "NOLOCK",
            "NOWAIT",
            "PAGLOCK",
            "READCOMMITTED",
            "READCOMMITTEDLOCK",
            "READPAST",
            "REPEATABLEREAD",
            "ROWLOCK",
            "SERIALIZABLE",
            "TABLOCK",
            "TABLOCKX",
            "UPDLOCK",
            "XLOCK"
        };

        private readonly IReadOnlyList<MetaTransformScriptSqlToken> tokens;
        private readonly MetaTransformScriptSqlModelBuilder builder;
        private readonly string sqlCode;
        private readonly string? sourcePath;
        private readonly string? bareSelectName;
        private int position;
        private bool allowMergeActionPseudoColumn;

        public Parser(
            string sqlCode,
            IReadOnlyList<MetaTransformScriptSqlToken> tokens,
            MetaTransformScriptSqlModelBuilder builder,
            string? sourcePath,
            string? bareSelectName)
        {
            this.sqlCode = sqlCode;
            this.tokens = tokens;
            this.builder = builder;
            this.sourcePath = sourcePath;
            this.bareSelectName = bareSelectName;
        }
    }
}
