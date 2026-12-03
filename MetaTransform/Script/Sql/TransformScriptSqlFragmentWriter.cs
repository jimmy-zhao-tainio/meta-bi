namespace MetaTransformScript.Sql;

public sealed record TransformScriptSqlFragment(
    string Sql, IReadOnlySet<string> TableReferences, IReadOnlySet<string> ColumnReferences,
    IReadOnlySet<string> Functions, string? ContextRequirement);

/// <summary>Render part of a modeled statement and report the syntax references actually visited.</summary>
public sealed class TransformScriptSqlFragmentWriter(MetaTransformScriptModel model)
{
    private readonly MetaTransformScriptSqlEmitter.MetaTransformScriptSqlModelIndex index = new();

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
    internal HashSet<string>? TableReferences { get; init; }
    internal HashSet<string>? ColumnReferences { get; init; }
    internal Func<NamedTableReference, string?>? NamedSourceSql { get; init; }
    internal Func<ColumnReferenceExpression, string>? ProjectedColumnSql { get; init; }
    internal HashSet<string>? Functions { get; init; }
    internal string? ContextRequirement { get; private set; }
}
