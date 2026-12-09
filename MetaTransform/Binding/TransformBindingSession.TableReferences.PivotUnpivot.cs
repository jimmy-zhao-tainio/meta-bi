using MetaTransformScript;

namespace MetaTransform.Binding;

internal sealed partial class TransformBindingSession
{
    private RuntimeTableReferenceBinding? BindPivotedTableReference(
        TableReference tableReference,
        PivotedTableReference pivotedTableReference,
        int visibleCommonTableExpressionOrdinal,
        BindingScope inheritedScope,
        RuntimeRowset? inheritedInputRowset)
    {
        var sourceTableReference = navigator.TryGetPivotedTableReferenceSourceTableReference(pivotedTableReference);
        if (sourceTableReference is null)
        {
            issues.Add(new TransformBindingIssue(
                "PivotTableReferenceSourceMissing",
                $"Pivoted table reference '{pivotedTableReference.Id}' is missing its source table reference.",
                tableReference.Id));
            return null;
        }

        var sourceBinding = BindTableReference(
            sourceTableReference,
            visibleCommonTableExpressionOrdinal,
            inheritedScope,
            inheritedInputRowset);
        if (sourceBinding is null)
        {
            return null;
        }

        if (string.Equals(sourceBinding.Rowset.DerivationKind, "Source", StringComparison.Ordinal) &&
            sourceBinding.Rowset.Columns.Count == 0)
        {
            issues.Add(new TransformBindingIssue(
                "PivotSourceShapeRequiresDerivedInput",
                $"Pivoted table reference '{pivotedTableReference.Id}' requires a syntax-derived source rowset shape (for example a derived table or CTE projection).",
                tableReference.Id));
            return null;
        }

        var localVisibleTableSources = sourceBinding.VisibleTableSources.ToArray();
        var scope = inheritedScope.WithLocalSources(localVisibleTableSources);

        var valueColumnNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var valueColumns = navigator.GetPivotedTableReferenceValueColumns(pivotedTableReference);
        RuntimeColumnDataType? pivotType = null;
        foreach (var valueColumnReference in valueColumns)
        {
            var bound = BindColumnReference(valueColumnReference, scope, groupingContext: null, withinAggregate: false);
            if (bound is not null)
            {
                boundColumnReferences.Add(bound);
                valueColumnNames.Add(bound.ResolvedColumn.Name);
                if (valueColumns.Count == 1 && navigator.TryGetPivotAggregateName(pivotedTableReference) is { } name)
                    pivotType = AggregateResultType(name.ToUpperInvariant(), bound.ResolvedColumn.DataType);
            }
            else
            {
                var parts = navigator.GetColumnReferenceParts(valueColumnReference);
                var fallbackName = parts.LastOrDefault();
                if (!string.IsNullOrWhiteSpace(fallbackName))
                {
                    valueColumnNames.Add(fallbackName);
                }
            }
        }

        var pivotColumnReference = navigator.TryGetPivotedTableReferencePivotColumn(pivotedTableReference);
        if (pivotColumnReference is null)
        {
            issues.Add(new TransformBindingIssue(
                "PivotTableReferencePivotColumnMissing",
                $"Pivoted table reference '{pivotedTableReference.Id}' is missing its pivot column reference.",
                tableReference.Id));
            return null;
        }

        string? pivotColumnName = null;
        var boundPivotColumn = BindColumnReference(pivotColumnReference, scope, groupingContext: null, withinAggregate: false);
        if (boundPivotColumn is not null)
        {
            boundColumnReferences.Add(boundPivotColumn);
            pivotColumnName = boundPivotColumn.ResolvedColumn.Name;
        }
        else
        {
            var pivotParts = navigator.GetColumnReferenceParts(pivotColumnReference);
            pivotColumnName = pivotParts.LastOrDefault();
        }

        var inColumns = navigator.GetPivotedTableReferenceInColumns(pivotedTableReference);
        if (inColumns.Count == 0)
        {
            issues.Add(new TransformBindingIssue(
                "PivotTableReferenceInColumnsMissing",
                $"Pivoted table reference '{pivotedTableReference.Id}' is missing its IN column list.",
                tableReference.Id));
            return null;
        }

        var passthroughColumns = sourceBinding.Rowset.Columns
            .Where(item =>
                !valueColumnNames.Contains(item.Name) &&
                !string.Equals(item.Name, pivotColumnName, StringComparison.OrdinalIgnoreCase))
            .Select((column, ordinal) => new RuntimeColumn(
                $"{tableReference.Id}:column:{ordinal + 1}",
                column.Name,
                ordinal,
                column.DataType))
            .ToList();

        for (var ordinal = 0; ordinal < inColumns.Count; ordinal++)
        {
            passthroughColumns.Add(new RuntimeColumn(
                $"{tableReference.Id}:column:{passthroughColumns.Count + 1}",
                inColumns[ordinal],
                passthroughColumns.Count,
                pivotType));
        }

        var exposedName = navigator.TryGetTableAlias(tableReference);
        if (string.IsNullOrWhiteSpace(exposedName))
        {
            issues.Add(new TransformBindingIssue(
                "PivotTableReferenceAliasMissing",
                $"Pivoted table reference '{pivotedTableReference.Id}' does not expose a required alias.",
                tableReference.Id));
            return null;
        }

        var rowset = new RuntimeRowset(
            $"{tableReference.Id}:rowset",
            exposedName,
            "Pivot",
            null,
            tableReference.Id,
            null,
            passthroughColumns,
            [new RuntimeRowsetInput(0, "Input", sourceBinding.Rowset)]);

        TrackRowset(rowset);

        var tableSource = new RuntimeTableSource(
            tableReference.Id,
            exposedName,
            string.Empty,
            rowset);

        TrackTableSource(tableSource);
        return new RuntimeTableReferenceBinding(rowset, [tableSource]);
    }

    private RuntimeTableReferenceBinding? BindUnpivotedTableReference(
        TableReference tableReference,
        UnpivotedTableReference unpivotedTableReference,
        int visibleCommonTableExpressionOrdinal,
        BindingScope inheritedScope,
        RuntimeRowset? inheritedInputRowset)
    {
        var sourceTableReference = navigator.TryGetUnpivotedTableReferenceSourceTableReference(unpivotedTableReference);
        if (sourceTableReference is null)
        {
            issues.Add(new TransformBindingIssue(
                "UnpivotTableReferenceSourceMissing",
                $"Unpivoted table reference '{unpivotedTableReference.Id}' is missing its source table reference.",
                tableReference.Id));
            return null;
        }

        var sourceBinding = BindTableReference(
            sourceTableReference,
            visibleCommonTableExpressionOrdinal,
            inheritedScope,
            inheritedInputRowset);
        if (sourceBinding is null)
        {
            return null;
        }

        if (string.Equals(sourceBinding.Rowset.DerivationKind, "Source", StringComparison.Ordinal) &&
            sourceBinding.Rowset.Columns.Count == 0)
        {
            issues.Add(new TransformBindingIssue(
                "UnpivotSourceShapeRequiresDerivedInput",
                $"Unpivoted table reference '{unpivotedTableReference.Id}' requires source columns from a schema or query projection.",
                tableReference.Id));
            return null;
        }

        var localSources = sourceBinding.VisibleTableSources;
        var scope = inheritedScope.WithLocalSources(localSources);
        var consumedColumns = new HashSet<(string TableReferenceId, string ColumnId)>();
        var inputTypes = new List<RuntimeColumnDataType?>();
        foreach (var inColumnReference in navigator.GetUnpivotedTableReferenceInColumns(unpivotedTableReference))
        {
            var bound = BindColumnReference(inColumnReference, scope, groupingContext: null, withinAggregate: false);
            inputTypes.Add(bound?.ResolvedColumn.DataType);
            if (bound is not null)
            {
                boundColumnReferences.Add(bound);
                consumedColumns.Add((bound.ResolvedTableSource.SyntaxTableReferenceId, bound.ResolvedColumn.Id));
            }
        }

        var valueColumnName = navigator.TryGetUnpivotedTableReferenceValueColumnName(unpivotedTableReference);
        if (string.IsNullOrWhiteSpace(valueColumnName))
        {
            issues.Add(new TransformBindingIssue(
                "UnpivotValueColumnMissing",
                $"Unpivoted table reference '{unpivotedTableReference.Id}' is missing its value column name.",
                tableReference.Id));
            return null;
        }

        var pivotColumnName = navigator.TryGetUnpivotedTableReferencePivotColumnName(unpivotedTableReference);
        if (string.IsNullOrWhiteSpace(pivotColumnName))
        {
            issues.Add(new TransformBindingIssue(
                "UnpivotPivotColumnMissing",
                $"Unpivoted table reference '{unpivotedTableReference.Id}' is missing its pivot column name.",
                tableReference.Id));
            return null;
        }

        var localColumns = localSources.SelectMany(source => source.Rowset.Columns,
            (source, column) => (Source: source, Column: column));
        var comparer = StringComparer.OrdinalIgnoreCase;
        var conflict = comparer.Equals(valueColumnName, pivotColumnName)
            ? valueColumnName
            : localColumns.Select(c => c.Column.Name).FirstOrDefault(name =>
                comparer.Equals(name, valueColumnName) || comparer.Equals(name, pivotColumnName));

        var retained = localColumns.Where(c => !consumedColumns.Contains((c.Source.SyntaxTableReferenceId, c.Column.Id)))
            .Select(c => c.Column);
        IEnumerable<(string Name, RuntimeColumnDataType? DataType)> output;
        if (conflict is not null)
        {
            issues.Add(new TransformBindingIssue("UnpivotOutputNameConflict",
                $"UNPIVOT column name '{conflict}' conflicts with a local input column or another generated column.", tableReference.Id));
            // Keep names available to enclosing expressions so one invalid UNPIVOT does
            // not produce further missing-column or ambiguous-column diagnostics.
            output = retained.Select(c => c.Name).Append(valueColumnName).Append(pivotColumnName)
                .Distinct(comparer).Select(name => (name, (RuntimeColumnDataType?)null));
        }
        else
        {
            output = retained.Select(c => (c.Name, c.DataType))
                .Append((valueColumnName, UnpivotValueType(inputTypes, tableReference.Id)))
                .Append((pivotColumnName, SqlResult("nvarchar", true, "UNPIVOT column name", length: 128)));
        }
        var outputColumns = output.Select((c, ordinal) => new RuntimeColumn(
            $"{tableReference.Id}:column:{ordinal + 1}", c.Name, ordinal, c.DataType)).ToArray();

        var exposedName = navigator.TryGetTableAlias(tableReference);
        if (string.IsNullOrWhiteSpace(exposedName))
        {
            issues.Add(new TransformBindingIssue(
                "UnpivotTableReferenceAliasMissing",
                $"Unpivoted table reference '{unpivotedTableReference.Id}' does not expose a required alias.",
                tableReference.Id));
            return null;
        }

        var rowset = new RuntimeRowset(
            $"{tableReference.Id}:rowset",
            exposedName,
            "Unpivot",
            null,
            tableReference.Id,
            null,
            outputColumns,
            [new RuntimeRowsetInput(0, "Input", sourceBinding.Rowset)]);

        TrackRowset(rowset);

        var tableSource = new RuntimeTableSource(
            tableReference.Id,
            exposedName,
            string.Empty,
            rowset);

        TrackTableSource(tableSource);
        return new RuntimeTableReferenceBinding(rowset, [tableSource]);
    }

    private RuntimeColumnDataType? UnpivotValueType(IReadOnlyList<RuntimeColumnDataType?> inputTypes, string site)
    {
        var known = inputTypes.OfType<RuntimeColumnDataType>().ToArray();
        if (known.Length == 0) return null;
        if (known.Select(t => t.MetaDataTypeId).Distinct(StringComparer.Ordinal).Skip(1).Any() ||
            ConflictingFacet(t => t.Length) || ConflictingFacet(t => t.Precision) || ConflictingFacet(t => t.Scale))
        {
            issues.Add(new TransformBindingIssue("UnpivotColumnTypeMismatch",
                "The UNPIVOT input columns must have the same SQL Server data type and facets.", site));
            return null;
        }
        if (known.Length != inputTypes.Count || !known.All(t => HasSameDataTypeContract(known[0], t))) return null;
        return known[0] with { IsNullable = NullableUnion(known), DisplayName = "UNPIVOT value" };

        bool ConflictingFacet(Func<RuntimeColumnDataType, int?> facet) =>
            known.Select(facet).Where(value => value.HasValue).Distinct().Skip(1).Any();
    }
}
