using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaLineage.Transform;

public sealed partial class LineageBuilder
{
    private void AddPartition(Rowset target, DefinitionReference evidence, string name, string? expression,
        string? connection, IEnumerable<(AnalyticalAttribute Attribute, string? SourceName)> columns)
    {
        var id = $"partition/{evidence.Id}";
        var writer = new Derivation { Id = id, Workspace = target.Workspace, Name = name };
        Model.Derivations.Add(writer);
        Model.RowsetDerivations.Add(new() { Id = id, Derivation = writer, Rowset = target });
        Model.DerivationEvidences.Add(new() { Id = id, Derivation = writer, DefinitionReference = evidence });

        // A declared partition remains explainable even when its SQL or connection cannot be resolved.
        var outputs = new List<(ValueDerivation Output, string? SourceName)>();
        foreach (var (attribute, sourceName) in columns)
        {
            var output = new ValueDerivation { Id = $"{id}/{attribute.Id}", Derivation = writer, Value = attribute.Value };
            Model.ValueDerivations.Add(output);
            Model.ValueDerivationEvidences.Add(new() { Id = output.Id, ValueDerivation = output, DefinitionReference = evidence });
            outputs.Add((output, sourceName));
        }

        if (string.IsNullOrWhiteSpace(expression))
        {
            AddLimitation(writer, "The partition has no SQL query.");
            return;
        }
        var source = PartitionSchema(connection);
        if (source?.Schema is not { } schema)
        {
            AddLimitation(writer, string.IsNullOrWhiteSpace(connection)
                ? "The partition has no source connection reference."
                : $"No source schema is mapped to partition connection '{connection}'.");
            return;
        }

        MetaTransformScriptModel script;
        try
        {
            script = new MetaTransformScriptSqlService().ImportFromSqlCode(expression, "Partition");
        }
        catch (InvalidOperationException error)
        {
            // Multiple batches may also collide on the single bare SELECT name during import.
            AddLimitation(writer, error is MetaTransformScriptSqlImportException sql
                ? $"The partition SQL could not be imported ({sql.Kind})."
                : "The partition expression could not be imported as one SQL query.");
            return;
        }
        var syntax = new TransformScriptNavigator(script);
        if (script.TransformScriptList is not [var statement] || script.TransformScriptObjectIdentifierLinkList.Count != 0 ||
            syntax.TryGetSelectStatement(statement) is not { } select || syntax.GetCommonTableExpressions(select).Count != 0 ||
            syntax.TryGetQuerySpecification(select) is not { } query || script.QuerySpecificationList.Count != 1 ||
            syntax.TryGetFromClause(query) is not { } from || syntax.GetTableReferences(from) is not [var table] ||
            syntax.TryGetNamedTableReference(table) is not { } named)
        {
            AddLimitation(writer, "Partition lineage requires a single SELECT from one named table or view.");
            return;
        }

        var parts = syntax.GetNamedTableReferenceParts(named);
        var names = StringComparer.OrdinalIgnoreCase;
        if (parts.Count is not (2 or 3) || (parts.Count == 3 && !names.Equals(parts[0], source.System)))
        {
            AddLimitation(writer, "The partition source must identify a schema and table in the mapped database.");
            return;
        }
        var candidates = schema.SchemaObjectList.Where(o => source.Rows.ContainsKey(o.Id) &&
            names.Equals(o.Schema.Name, parts[^2]) && names.Equals(o.Name, parts[^1])).ToArray();
        if (candidates is not [var obj])
        {
            AddLimitation(writer, "The partition source does not identify a unique table or view in the mapped schema.");
            return;
        }

        var read = new RowsetInput
        {
            Id = id, Derivation = writer, Rowset = source.Rows[obj.Id], Alias = syntax.TryGetTableAlias(table)
        };
        Model.RowsetInputs.Add(read);
        if (syntax.TryGetWhereSearchCondition(query) != null || syntax.TryGetGroupByClause(query) != null ||
            syntax.TryGetHavingSearchCondition(query) != null || syntax.HasDistinctRowFilter(query) ||
            syntax.TryGetTopRowFilter(query) != null || script.QueryExpressionOffsetClauseLinkList.Count != 0 ||
            syntax.TryGetNamedTableReferenceTableSampleNumber(named) != null)
            AddLimitation(writer, "Partition row filters, grouping or row limits are not represented.");

        var fields = schema.FieldList.Where(f => f.SchemaObject == obj)
            .ToLookup(f => f.Name, f => source.Columns[f.Id], names);
        var projected = PartitionProjection(syntax, query, fields, obj, read.Alias);
        var inputs = new Dictionary<Column, ValueInput>();
        foreach (var (output, sourceName) in outputs)
        {
            if (sourceName == null || projected.GetValueOrDefault(sourceName) is not { } field)
            {
                Model.ValueDerivationLimitations.Add(new()
                {
                    Id = output.Id, ValueDerivation = output,
                    Explanation = $"No unambiguous direct partition projection for {output.Value.Name}."
                });
                continue;
            }
            if (!inputs.TryGetValue(field, out var input))
            {
                input = new ValueInput { Id = output.Id, Derivation = writer, RowsetInput = read, Value = field.Value };
                inputs.Add(field, input);
                Model.ValueInputs.Add(input);
            }
            Model.ValueContributions.Add(new() { Id = output.Id, ValueDerivation = output, ValueInput = input });
            Model.DirectCopyList.Add(new() { Id = output.Id, ValueDerivation = output });
        }
    }

    private static Dictionary<string, Column?> PartitionProjection(TransformScriptNavigator syntax,
        QuerySpecification query, ILookup<string, Column> fields, MetaSchema.SchemaObject table, string? alias)
    {
        var names = StringComparer.OrdinalIgnoreCase;
        var projected = new Dictionary<string, Column?>(names);
        bool InScope(IReadOnlyList<string> qualifier)
        {
            if (qualifier.Count == 0) return true;
            if (alias != null) return qualifier.Count == 1 && names.Equals(qualifier[0], alias);
            return qualifier.Count <= 3 && names.Equals(qualifier[^1], table.Name) &&
                (qualifier.Count < 2 || names.Equals(qualifier[^2], table.Schema.Name)) &&
                (qualifier.Count < 3 || names.Equals(qualifier[0], table.Schema.System.Name));
        }

        // A second output of the same name is ambiguous, including a calculated output shadowing a star.
        void Project(string name, IEnumerable<Column> matches)
        {
            if (!projected.TryAdd(name, matches.ToArray() is [var field] ? field : null))
                projected[name] = null;
        }

        foreach (var item in syntax.GetSelectElements(query))
        {
            if (syntax.TryGetSelectStarExpression(item) is { } star)
            {
                if (!InScope(syntax.GetSelectStarQualifierParts(star))) return [];
                foreach (var field in fields) Project(field.Key, field);
                continue;
            }
            if (syntax.TryGetSelectScalarExpression(item) is not { } scalar) return [];
            var output = syntax.TryGetSelectScalarExpressionAlias(scalar);
            if (syntax.TryGetSelectScalarExpressionBody(scalar) is { } expression &&
                syntax.TryGetDirectColumnReference(expression) is { } reference &&
                syntax.GetColumnReferenceParts(reference) is { Count: > 0 } parts)
            {
                if (!InScope(parts.SkipLast(1).ToArray())) return [];
                Project(output ?? parts[^1], fields[parts[^1]]);
            }
            else if (output != null) Project(output, []);
        }
        return projected;
    }
}
