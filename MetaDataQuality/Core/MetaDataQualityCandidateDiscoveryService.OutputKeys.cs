using Meta.Integration;
using MetaSchema;
using MetaTransform.Binding;
using MetaTransformBinding;
using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private static void DiscoverOutputPrimaryKeys(MetaTransformScriptModel scripts, MetaTransformBindingModel binding,
        BindingAnalysis analysis, MetaDataQualityModel quality)
    {
        var schemas = scripts.TransformScriptSchemaIdentifierLinkList.ToDictionary(link => link.TransformScript, link => link.Identifier.Value);
        var names = scripts.TransformScriptObjectIdentifierLinkList.ToDictionary(link => link.TransformScript, link => link.Identifier.Value);
        var views = scripts.ScriptObjectViewList.Select(view => view.TransformScript)
            .Where(view => schemas.ContainsKey(view) && names.ContainsKey(view)).ToDictionary(view => view.Id);
        var targets = binding.ValidationTargetRowsetLinkList.Where(link =>
            views.ContainsKey(link.TransformBindingTarget.TransformBinding.MetaTransformScriptTransformScriptId)).ToArray();
        if (targets.Length == 0) return;

        var state = TypedWorkspaceModelMapper.LoadStateAsync(analysis.TargetSchemaWorkspace).GetAwaiter().GetResult();
        if (BindingInputSnapshot.Fingerprint(state) != analysis.TargetSchemaFingerprint)
            throw new InvalidOperationException("The target schema has changed since binding. Bind the transforms again before discovering output keys.");
        var schema = new MetaSchemaWorkspaceBinding().Read(state);
        var primaryKeys = schema.PrimaryKeyList.ToDictionary(pk => pk.Key.Table.Id, pk => pk.Key);
        var keyFields = schema.KeyFieldList.ToLookup(field => field.Key);
        var mappings = binding.ValidationTargetColumnLinkList.ToLookup(link => link.ValidationTargetRowsetLink);
        var headers = scripts.TransformScriptViewColumnsItemList.ToLookup(item => item.TransformScript);

        foreach (var target in targets)
        {
            if (!primaryKeys.TryGetValue(target.MetaSchemaTableId, out var key)) continue;
            var view = views[target.TransformBindingTarget.TransformBinding.MetaTransformScriptTransformScriptId];
            if (schemas[view] is not { Length: > 0 } schemaName || names[view] is not { Length: > 0 } viewName) continue;
            var mapped = mappings[target].ToDictionary(link => link.MetaSchemaFieldId, link => link.Column);
            var declaredNames = headers[view].ToDictionary(item => item.Ordinal, item => item.Identifier.Value);
            var parts = keyFields[key].ToArray();
            var columns = new List<ViewOutputKeyColumn>();
            foreach (var part in parts)
            {
                if (!mapped.TryGetValue(part.Field.Id, out var column)) break;
                var name = column.Name;
                if (declaredNames.Count > 0)
                {
                    // A view header overrides the SELECT labels by ordinal.
                    // Only use a binding that agrees with the exposed key field.
                    if (declaredNames.GetValueOrDefault(column.Ordinal) is not { } exposed ||
                        !string.Equals(exposed, column.Name, StringComparison.OrdinalIgnoreCase)) break;
                    name = exposed;
                }
                columns.Add(new() { Ordinal = part.Ordinal, MetaSchemaFieldId = part.Field.Id, ColumnName = name });
            }
            if (columns.Count == 0 || columns.Count != parts.Length) continue;

            var candidate = new DataQualityCandidate
            {
                Id = $"{CandidateKinds.OutputDuplicateRisk}.{quality.ViewOutputPrimaryKeyList.Count + 1}",
                Name = $"{CandidateKinds.OutputDuplicateRisk}:{view.Name}", Status = CandidateStatuses.Discovered,
                Rationale = $"Find repeated values of the {target.ResolvedSqlIdentifier} primary key in the final view output."
            };
            var risk = new OutputDuplicateRisk { Id = candidate.Id, DataQualityCandidate = candidate };
            var population = new ViewOutputPrimaryKey
            {
                Id = candidate.Id, OutputDuplicateRisk = risk, SchemaName = schemaName, ViewName = viewName,
                MetaTransformScriptTransformScriptId = view.Id, TransformScriptName = view.Name, MetaSchemaKeyId = key.Id
            };
            quality.DataQualityCandidateList.Add(candidate);
            quality.OutputDuplicateRiskList.Add(risk);
            quality.ViewOutputPrimaryKeyList.Add(population);
            foreach (var column in columns)
            {
                column.Id = $"{population.Id}.{column.Ordinal}";
                column.ViewOutputPrimaryKey = population;
                quality.ViewOutputKeyColumnList.Add(column);
            }
        }
    }
}
