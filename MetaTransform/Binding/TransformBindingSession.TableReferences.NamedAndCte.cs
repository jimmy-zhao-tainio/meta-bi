using MetaTransformScript;

namespace MetaTransform.Binding;

internal sealed partial class TransformBindingSession
{
    private RuntimeTableReferenceBinding? BindNamedTableReference(
        TableReference tableReference,
        NamedTableReference namedTableReference,
        int visibleCommonTableExpressionOrdinal,
        BindingScope inheritedScope)
    {
        var identifierParts = navigator.GetNamedTableReferenceParts(namedTableReference);
        if (identifierParts.Count == 0)
        {
            issues.Add(new TransformBindingIssue(
                "UnsupportedSchemaObjectNameShape",
                $"Named table reference '{namedTableReference.Id}' does not expose a supported multipart identifier.",
                namedTableReference.Id));
            return null;
        }

        if (identifierParts.Count == 1)
        {
            var commonTableExpressionBinding = TryBindCommonTableExpressionReference(
                tableReference,
                identifierParts[0],
                visibleCommonTableExpressionOrdinal);

            if (commonTableExpressionBinding.IsResolved)
            {
                return commonTableExpressionBinding.Binding;
            }
        }

        var tableSampleNumber = navigator.TryGetNamedTableReferenceTableSampleNumber(namedTableReference);
        var tableSampleRepeatSeed = navigator.TryGetNamedTableReferenceTableSampleRepeatSeed(namedTableReference);
        if (tableSampleNumber is not null || tableSampleRepeatSeed is not null)
        {
            if (tableSampleNumber is not null)
            {
                BindScalarExpression(tableSampleNumber, inheritedScope, null, groupingContext: null, withinAggregate: false);
            }

            if (tableSampleRepeatSeed is not null)
            {
                BindScalarExpression(tableSampleRepeatSeed, inheritedScope, null, groupingContext: null, withinAggregate: false);
            }
        }

        var sqlIdentifier = TransformScriptSqlIdentifier.FormatParts(identifierParts);
        var alias = navigator.TryGetTableAlias(tableReference);
        var columns = new List<RuntimeColumn>();
        if (sourceSchemaResolver is not null)
        {
            var sourceResolution = ResolveSourceSchemaIdentifier(sqlIdentifier);
            if (sourceResolution.IsResolved)
            {
                foreach (var field in sourceResolution.Table!.Fields
                             .OrderBy(item => item.Ordinal)
                             .ThenBy(item => item.FieldName, StringComparer.OrdinalIgnoreCase))
                {
                    columns.Add(new RuntimeColumn(
                        $"{tableReference.Id}:source-column:{columns.Count + 1}",
                        field.FieldName,
                        columns.Count,
                        CreateRuntimeColumnDataType(
                            field,
                            $"{sourceResolution.Table.CanonicalSqlIdentifier}.{field.FieldName}")));
                }
            }
        }

        var rowset = new RuntimeRowset(
            $"{tableReference.Id}:rowset",
            sqlIdentifier,
            "Source",
            "Source",
            tableReference.Id,
            sqlIdentifier,
            columns,
            []);

        TrackRowset(rowset);

        var tableSource = new RuntimeTableSource(
            tableReference.Id,
            alias ?? identifierParts[^1],
            sqlIdentifier,
            rowset) { HasExplicitAlias = alias is not null };

        TrackTableSource(tableSource);
        return new RuntimeTableReferenceBinding(rowset, [tableSource]);
    }

    private CommonTableExpressionReferenceBindingResult TryBindCommonTableExpressionReference(
        TableReference tableReference,
        string commonTableExpressionName,
        int visibleCommonTableExpressionOrdinal)
    {
        if (!scriptScope.Ctes.TryGetValue(commonTableExpressionName, out var definition))
        {
            return CommonTableExpressionReferenceBindingResult.Unresolved;
        }

        if (definition.Ordinal > visibleCommonTableExpressionOrdinal)
        {
            issues.Add(new TransformBindingIssue(
                "CommonTableExpressionForwardReferenceNotAllowed",
                $"CommonTableExpression '{commonTableExpressionName}' is not yet visible at this binding location.",
                tableReference.Id));
            return CommonTableExpressionReferenceBindingResult.Resolved(null);
        }

        var rowset = BindCommonTableExpression(definition);
        if (rowset is null)
        {
            return CommonTableExpressionReferenceBindingResult.Resolved(null);
        }

        var exposedName = navigator.TryGetTableAlias(tableReference) ?? definition.Name;
        var tableSource = new RuntimeTableSource(
            tableReference.Id,
            exposedName,
            string.Empty,
            rowset);

        TrackTableSource(tableSource);
        return CommonTableExpressionReferenceBindingResult.Resolved(
            new RuntimeTableReferenceBinding(rowset, [tableSource]));
    }

    private RuntimeRowset? BindCommonTableExpression(RuntimeCommonTableExpressionDefinition definition)
    {
        switch (definition.State)
        {
            case RuntimeCommonTableExpressionBindingState.Resolved:
            case RuntimeCommonTableExpressionBindingState.Binding:
                return definition.Rowset;
            case RuntimeCommonTableExpressionBindingState.Failed:
                return null;
        }

        definition.State = RuntimeCommonTableExpressionBindingState.Binding;
        var expectedOutputColumnNames =
            definition.ColumnAliases.Count > 0
                ? definition.ColumnAliases
                : TryDeriveOutputColumnNamesFromQueryExpression(definition.QueryExpressionId);
        if (expectedOutputColumnNames is not null && expectedOutputColumnNames.Count > 0)
        {
            var placeholder = CreateCommonTableExpressionPlaceholder(definition, expectedOutputColumnNames);
            TrackRowset(placeholder);
            definition.Rowset = placeholder;
        }

        var innerBinding = BindQueryExpression(
            definition.QueryExpressionId,
            $"{definition.QueryExpressionId}:output-rowset",
            $"{definition.Name}:inner",
            null,
            definition.Ordinal,
            BindingScope.Empty,
            null,
            expectedOutputColumnNames);

        if (innerBinding is null)
        {
            definition.State = RuntimeCommonTableExpressionBindingState.Failed;
            definition.Rowset = null;
            return null;
        }

        if (expectedOutputColumnNames is not null && expectedOutputColumnNames.Count != innerBinding.OutputRowset.Columns.Count)
        {
            issues.Add(new TransformBindingIssue(
                "CommonTableExpressionColumnAliasCountMismatch",
                $"CommonTableExpression '{definition.Name}' exposes {expectedOutputColumnNames.Count} expected output columns but its query produces {innerBinding.OutputRowset.Columns.Count} columns.",
                definition.Id));
            definition.State = RuntimeCommonTableExpressionBindingState.Failed;
            definition.Rowset = null;
            return null;
        }

        var columns = innerBinding.OutputRowset.Columns
            .Select((column, ordinal) => new RuntimeColumn(
                $"{definition.Id}:column:{ordinal + 1}",
                expectedOutputColumnNames is null || expectedOutputColumnNames.Count == 0 ? column.Name : expectedOutputColumnNames[ordinal],
                ordinal,
                column.DataType))
            .ToArray();

        var rowset = new RuntimeRowset(
            $"{definition.Id}:rowset",
            definition.Name,
            "CommonTableExpression",
            null,
            definition.Id,
            null,
            columns,
            [new RuntimeRowsetInput(0, "Input", innerBinding.OutputRowset)]);

        TrackRowset(rowset);
        definition.State = RuntimeCommonTableExpressionBindingState.Resolved;
        definition.Rowset = rowset;
        return rowset;
    }

    private RuntimeRowset CreateCommonTableExpressionPlaceholder(
        RuntimeCommonTableExpressionDefinition definition,
        IReadOnlyList<string> outputColumnNames)
    {
        return new RuntimeRowset(
            $"{definition.Id}:placeholder-rowset",
            $"{definition.Name}:placeholder",
            "CommonTableExpressionPlaceholder",
            null,
            definition.Id,
            null,
            outputColumnNames
                .Select((columnName, ordinal) => new RuntimeColumn(
                    $"{definition.Id}:placeholder-column:{ordinal + 1}",
                    columnName,
                    ordinal))
                .ToArray(),
            []);
    }
}
