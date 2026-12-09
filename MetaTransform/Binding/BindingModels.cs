namespace MetaTransform.Binding;

public sealed record TransformBindingIssue(
    string Code,
    string Message,
    string? MetaTransformScriptEntityId = null);

public sealed record RuntimeColumn(
    string Id,
    string Name,
    int Ordinal,
    RuntimeColumnDataType? DataType = null)
{
    public string? MetaTransformScriptScalarExpressionId { get; init; }
}

public sealed record RuntimeColumnDataType(
    string MetaDataTypeId,
    bool? IsNullable,
    int? Length,
    int? Precision,
    int? Scale,
    string DisplayName)
{
    // Literal context participates in SQL type unification, but is lost on a column read.
    internal int? IntegerLiteralPrecision { get; init; }
    internal bool IsUntypedNull { get; init; }
}

public sealed record RuntimeRowsetInput(
    int Ordinal,
    string? InputRole,
    RuntimeRowset Rowset);

public sealed record RuntimeRowset(
    string Id,
    string Name,
    string DerivationKind,
    string? RowsetRole,
    string? MetaTransformScriptEntityId,
    string? SqlIdentifier,
    IReadOnlyList<RuntimeColumn> Columns,
    IReadOnlyList<RuntimeRowsetInput> Inputs);

public sealed record RuntimeTableSource(
    string SyntaxTableReferenceId,
    string ExposedName,
    string SqlIdentifier,
    RuntimeRowset Rowset)
{
    internal bool HasExplicitAlias { get; init; }
}

internal sealed record RuntimeStoredProcedureOperationBinding(
    string MetaTransformScriptStoredProcedureContractOperationId,
    RuntimeRowset Rowset);

public sealed record RuntimeColumnReference(
    string SyntaxColumnReferenceId,
    IReadOnlyList<string> IdentifierParts,
    RuntimeColumn ResolvedColumn,
    RuntimeTableSource ResolvedTableSource);

public sealed record RuntimeSelectStarExpansion(string SyntaxSelectStarId, IReadOnlyList<RuntimeColumnReference> Columns);

public sealed record BindingScope(
    IReadOnlyList<RuntimeTableSource> VisibleTableSources,
    int LocalVisibleTableSourceCount = 0)
{
    internal static BindingScope Empty { get; } = new([]);

    private BindingScope? Parent { get; init; }

    internal BindingScope WithLocalSources(IReadOnlyList<RuntimeTableSource> sources) =>
        new([.. sources, .. VisibleTableSources], sources.Count) { Parent = this };

    internal IEnumerable<IReadOnlyList<RuntimeTableSource>> SourceLevels()
    {
        for (BindingScope? scope = this; scope is not null; scope = scope.Parent)
        {
            var localCount = Math.Clamp(scope.LocalVisibleTableSourceCount, 0, scope.VisibleTableSources.Count);
            if (localCount > 0)
                yield return scope.VisibleTableSources.Take(localCount).ToArray();
            if (scope.Parent is null && localCount < scope.VisibleTableSources.Count)
                yield return scope.VisibleTableSources.Skip(localCount).ToArray();
        }
    }

    internal RuntimeTableSource[] FindNearestSources(Func<RuntimeTableSource, bool> matches) =>
        SourceLevels().Select(level => level.Where(matches).ToArray()).FirstOrDefault(level => level.Length > 0) ?? [];
}

internal sealed record RuntimeTableReferenceBinding(
    RuntimeRowset Rowset,
    IReadOnlyList<RuntimeTableSource> VisibleTableSources);

internal sealed record RuntimeQueryBindingResult(
    BindingScope Scope,
    RuntimeRowset? InputRowset,
    RuntimeRowset OutputRowset)
{
    // Adjacent UNIONs of the same kind share one SQL Server result-type decision.
    internal bool? UnionAll { get; init; }
    internal IReadOnlyList<RuntimeRowset> UnionBranches { get; init; } = [];
}

internal sealed record RuntimeWriteValue(
    RuntimeColumn ValueColumn,
    string TargetFieldName,
    string? MetaTransformScriptScalarExpressionId);

internal abstract record RuntimeMutationEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset);

internal abstract record RuntimeWriteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    RuntimeRowset ValueRowset,
    IReadOnlyList<RuntimeWriteValue> Values,
    bool RequiresRequiredFieldCoverage)
    : RuntimeMutationEffect(TargetSqlIdentifier, TargetRowset);

internal sealed record RuntimeInsertQueryWriteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    RuntimeRowset ValueRowset,
    IReadOnlyList<RuntimeWriteValue> Values,
    bool RequiresRequiredFieldCoverage,
    string MetaTransformScriptQueryExpressionId)
    : RuntimeWriteEffect(
        TargetSqlIdentifier,
        TargetRowset,
        ValueRowset,
        Values,
        RequiresRequiredFieldCoverage);

internal sealed record RuntimeInsertValuesWriteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    RuntimeRowset ValueRowset,
    IReadOnlyList<RuntimeWriteValue> Values,
    bool RequiresRequiredFieldCoverage,
    string MetaTransformScriptRowValueId)
    : RuntimeWriteEffect(
        TargetSqlIdentifier,
        TargetRowset,
        ValueRowset,
        Values,
        RequiresRequiredFieldCoverage);

internal sealed record RuntimeUpdateWriteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    RuntimeRowset ValueRowset,
    IReadOnlyList<RuntimeWriteValue> Values,
    bool RequiresRequiredFieldCoverage,
    string MetaTransformScriptSetClauseId)
    : RuntimeWriteEffect(
        TargetSqlIdentifier,
        TargetRowset,
        ValueRowset,
        Values,
        RequiresRequiredFieldCoverage);

internal sealed record RuntimeMergeInsertWriteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    RuntimeRowset ValueRowset,
    IReadOnlyList<RuntimeWriteValue> Values,
    bool RequiresRequiredFieldCoverage,
    string MetaTransformScriptMergeInsertActionId)
    : RuntimeWriteEffect(
        TargetSqlIdentifier,
        TargetRowset,
        ValueRowset,
        Values,
        RequiresRequiredFieldCoverage);

internal sealed record RuntimeMergeUpdateWriteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    RuntimeRowset ValueRowset,
    IReadOnlyList<RuntimeWriteValue> Values,
    bool RequiresRequiredFieldCoverage,
    string MetaTransformScriptMergeUpdateActionId)
    : RuntimeWriteEffect(
        TargetSqlIdentifier,
        TargetRowset,
        ValueRowset,
        Values,
        RequiresRequiredFieldCoverage);

internal sealed record RuntimeDeleteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    string MetaTransformScriptDeleteStatementId)
    : RuntimeMutationEffect(TargetSqlIdentifier, TargetRowset);

internal sealed record RuntimeMergeDeleteEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    string MetaTransformScriptMergeDeleteActionId)
    : RuntimeMutationEffect(TargetSqlIdentifier, TargetRowset);

internal sealed record RuntimeTruncateEffect(
    string TargetSqlIdentifier,
    RuntimeRowset TargetRowset,
    string MetaTransformScriptTruncateStatementId)
    : RuntimeMutationEffect(TargetSqlIdentifier, TargetRowset);

public sealed record TransformBindingResult(
    string TransformScriptId,
    string TransformScriptName,
    BindingScope? TopLevelScope,
    RuntimeRowset? TopLevelInputRowset,
    RuntimeRowset? TopLevelRowset,
    IReadOnlyList<RuntimeTableSource> TableSources,
    IReadOnlyList<RuntimeColumnReference> ColumnReferences,
    IReadOnlyList<RuntimeRowset> Rowsets,
    IReadOnlyList<TransformBindingIssue> Issues)
{
    internal IReadOnlyList<RuntimeMutationEffect> MutationEffects { get; init; } = [];
    internal IReadOnlyList<RuntimeStoredProcedureOperationBinding> StoredProcedureOperationBindings { get; init; } = [];

    public IReadOnlyList<RuntimeSelectStarExpansion> SelectStarExpansions { get; init; } = [];

    public bool HasErrors => Issues.Count > 0;
}
