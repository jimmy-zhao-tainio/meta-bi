namespace MetaTransformScript.Sql;

public sealed record TransformScriptSqlFragment(
    string Sql, IReadOnlySet<string> TableReferences, IReadOnlySet<string> ColumnReferences,
    IReadOnlySet<string> Functions, string? ContextRequirement);

/// <summary>Render part of a modeled statement and report the syntax references actually visited.</summary>
public sealed class TransformScriptSqlFragmentWriter(MetaTransformScriptModel model)
{
    private readonly MetaTransformScriptSqlEmitter.MetaTransformScriptSqlModelIndex index = new();

    public (string Prefix, string Body) Write(SelectStatement statement) =>
        new MetaTransformScriptSqlEmitter(model, index).RenderSelectParts(statement);

    public TransformScriptSqlFragment Write(TableReference table, Func<NamedTableReference, string?> namedSourceSql) =>
        Capture(emitter => emitter.RenderTableReference(table), namedSourceSql, null);

    public TransformScriptSqlFragment Write(CommonTableExpression cte, Func<NamedTableReference, string?> namedSourceSql) =>
        Capture(emitter => emitter.RenderCommonTableExpression(cte), namedSourceSql, null);

    public TransformScriptSqlFragment Write(BooleanExpression condition, Func<ColumnReferenceExpression, string> projectedColumnSql) =>
        Capture(emitter => emitter.RenderBooleanExpression(condition), null, projectedColumnSql);

    private TransformScriptSqlFragment Capture(Func<MetaTransformScriptSqlEmitter, string> render,
        Func<NamedTableReference, string?>? namedSourceSql, Func<ColumnReferenceExpression, string>? projectedColumnSql)
    {
        var emitter = new MetaTransformScriptSqlEmitter(model, index)
        {
            TableReferences = new(StringComparer.Ordinal),
            ColumnReferences = new(StringComparer.Ordinal),
            Functions = new(StringComparer.OrdinalIgnoreCase),
            NamedSourceSql = namedSourceSql,
            ProjectedColumnSql = projectedColumnSql,
        };
        return new(render(emitter), emitter.TableReferences, emitter.ColumnReferences, emitter.Functions, emitter.ContextRequirement);
    }
}

internal sealed partial class MetaTransformScriptSqlEmitter
{
    internal (string Prefix, string Body) RenderSelectParts(SelectStatement statement) =>
        (RenderStatementWithCtesAndXmlNamespaces(statement.StatementWithCtesAndXmlNamespaces, string.Empty),
         RenderSelectStatementBody(statement));

    internal HashSet<string>? TableReferences { get; init; }
    internal HashSet<string>? ColumnReferences { get; init; }
    internal Func<NamedTableReference, string?>? NamedSourceSql { get; init; }
    internal Func<ColumnReferenceExpression, string>? ProjectedColumnSql { get; init; }
    internal HashSet<string>? Functions { get; init; }
    internal string? ContextRequirement { get; private set; }

    private string RenderFragmentDatePart(string function, ScalarExpression expression)
    {
        var primary = FindByBaseId(model.PrimaryExpressionList, static r => r.ScalarExpression?.Id, nameof(PrimaryExpression.ScalarExpression), expression.Id);
        var column = primary is null ? null : FindByBaseId(model.ColumnReferenceExpressionList, static r => r.PrimaryExpression?.Id, nameof(ColumnReferenceExpression.PrimaryExpression), primary.Id);
        var identifier = column is null ? null : FindOwnerLink(model.ColumnReferenceExpressionMultiPartIdentifierLinkList, static r => r.ColumnReferenceExpression?.Id, nameof(ColumnReferenceExpressionMultiPartIdentifierLink.ColumnReferenceExpression), column.Id);
        if (identifier is null)
            throw new InvalidOperationException($"{function} requires a date-part keyword as its first argument.");
        var parts = GetOrderedItems(model.MultiPartIdentifierIdentifiersItemList, static r => r.MultiPartIdentifier?.Id,
            nameof(MultiPartIdentifierIdentifiersItem.MultiPartIdentifier), static r => r.Ordinal, identifier.MultiPartIdentifier.Id).ToArray();
        if (parts.Length != 1 || !SqlServerDatePart.IsKeyword(parts[0].Identifier.Value))
            throw new InvalidOperationException($"{function} requires a recognized date-part keyword as its first argument.");

        var unit = parts[0].Identifier.Value!.ToUpperInvariant();
        if ((function.ToUpperInvariant(), unit) is ("DATENAME", "MONTH" or "MM" or "M" or "WEEKDAY" or "DW" or "W"))
            ContextRequirement ??= $"{function}({unit}) depends on the session language.";
        if ((function.ToUpperInvariant(), unit) is ("DATEPART" or "DATENAME" or "DATETRUNC", "WEEK" or "WK" or "WW")
            or ("DATEPART", "WEEKDAY" or "DW" or "W"))
            ContextRequirement ??= $"{function}({unit}) depends on the session's first day of the week.";
        return RenderIdentifier(parts[0].Identifier);
    }

    // Only the fragment selected for reuse is visited. A session read elsewhere in the
    // transform (for example an audit column in the SELECT list) does not affect a join.
    private static string? FunctionContextRequirement(string name, int argumentCount)
    {
        var dependency = name.ToUpperInvariant() switch
        {
            "CURRENT_TIMESTAMP" or "GETDATE" or "GETUTCDATE" or "SYSDATETIME" or "SYSUTCDATETIME" or "SYSDATETIMEOFFSET" => "the clock",
            "NEWID" or "NEWSEQUENTIALID" or "CRYPT_GEN_RANDOM" => "a newly generated value",
            "RAND" when argumentCount == 0 => "the session's random-number state",
            "FORMAT" when argumentCount < 3 => "the session language",
            var n when SessionFunctions.Contains(n) => "the calling session",
            var n when SecurityFunctions.Contains(n) => "the security context",
            var n when CatalogFunctions.Contains(n) => "server or database metadata",
            _ => null
        };
        return dependency is null ? null : $"{name} depends on {dependency} in the original execution context.";
    }

    private static readonly HashSet<string> SessionFunctions =
    [
        "SESSION_CONTEXT", "CONTEXT_INFO", "SESSIONPROPERTY", "CONNECTIONPROPERTY", "APP_NAME", "HOST_NAME",
        "HOST_ID", "APPLOCK_MODE", "APPLOCK_TEST", "CURSOR_STATUS", "REQUEST_REQUEST_ID", "XACT_STATE",
        "SCOPE_IDENTITY", "CURRENT_TRANSACTION_ID", "TRIGGER_NESTLEVEL", "ROWCOUNT_BIG",
        "ERROR_LINE", "ERROR_MESSAGE", "ERROR_NUMBER", "ERROR_PROCEDURE", "ERROR_SEVERITY", "ERROR_STATE",
    ];

    private static readonly HashSet<string> SecurityFunctions =
    [
        "ORIGINAL_LOGIN", "SUSER_ID", "SUSER_NAME", "SUSER_SID", "SUSER_SNAME", "USER_ID", "USER_NAME",
        "IS_MEMBER", "IS_ROLEMEMBER", "IS_SRVROLEMEMBER", "HAS_PERMS_BY_NAME", "DATABASE_PRINCIPAL_ID", "IS_OBJECTSIGNED",
    ];

    private static readonly HashSet<string> CatalogFunctions =
    [
        "DB_ID", "DB_NAME", "SCHEMA_ID", "SCHEMA_NAME", "OBJECT_ID", "OBJECT_NAME", "OBJECT_SCHEMA_NAME",
        "OBJECT_DEFINITION", "OBJECTPROPERTY", "OBJECTPROPERTYEX", "COL_NAME", "COL_LENGTH", "COLUMNPROPERTY",
        "TYPE_ID", "TYPE_NAME", "TYPEPROPERTY", "IDENT_CURRENT", "IDENT_INCR", "IDENT_SEED", "INDEXPROPERTY",
        "INDEX_COL", "FILE_ID", "FILE_IDEX", "FILE_NAME", "FILEPROPERTY", "MIN_ACTIVE_ROWVERSION", "DATABASEPROPERTYEX", "SERVERPROPERTY",
    ];
}
