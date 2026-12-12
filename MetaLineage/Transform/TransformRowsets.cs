using B = MetaTransformBinding;
using S = MetaTransformScript;

namespace MetaLineage.Transform;

internal sealed record TransformRead(B.ValidationSourceRowsetLink Link, B.TableSource Occurrence, string? Alias);

internal enum WriteOperation { InsertQuery, InsertValues, Update, MergeInsert, MergeUpdate }

internal sealed record WriteAction(WriteOperation Operation, string Id, S.MergeWhenClause? When = null)
{
    public (string Entity, string Label) Description => Operation switch
    {
        WriteOperation.InsertQuery => (nameof(S.QueryExpression), "INSERT"),
        WriteOperation.InsertValues => (nameof(S.RowValue), "INSERT VALUES"),
        WriteOperation.Update => (nameof(S.SetClause), "UPDATE"),
        WriteOperation.MergeInsert => (nameof(S.MergeInsertAction), "MERGE INSERT"),
        WriteOperation.MergeUpdate => (nameof(S.MergeUpdateAction), "MERGE UPDATE"),
        _ => throw new ArgumentOutOfRangeException(nameof(Operation))
    };
}

internal sealed record TransformWriter(
    B.Write Write, B.TransformBinding Transform, S.TransformScript Script,
    WriteAction Action,
    IReadOnlyList<B.WriteValue> Values, IReadOnlyList<TransformRead> Reads, IReadOnlyList<string> Limitations)
{
    public B.ValidationTargetRowsetLink Target => Write.ValidationTargetRowsetLink;
}

internal sealed record TransformRowsets(IReadOnlyList<TransformWriter> Writers, IReadOnlyList<string> Limitations)
{
    public static TransformRowsets Extract(
        B.MetaTransformBindingModel binding, S.MetaTransformScriptModel scripts, S.TransformScriptNavigator navigator)
    {
        var scriptsById = scripts.TransformScriptList.ToDictionary(s => s.Id, StringComparer.Ordinal);
        S.TransformScript Script(string id, string? name)
        {
            if (!scriptsById.TryGetValue(id, out var script) || (name is not null && script.Name != name))
                throw new InvalidDataException($"Binding refers to a different transform script '{id}' ({name}).");
            return script;
        }

        var bound = binding.TransformBindingList.ToDictionary(t => t,
            t => Script(t.MetaTransformScriptTransformScriptId, t.TransformScriptName));
        foreach (var assessment in binding.TransformAssessmentList)
        {
            var script = Script(assessment.MetaTransformScriptTransformScriptId, assessment.TransformScriptName);
            if (assessment.Validation is { } validation && bound[validation.TransformBinding] != script)
                throw new InvalidDataException($"Assessment '{assessment.Id}' validates another transform.");
        }

        var actions = WriteActions(binding, bound, navigator);
        var values = binding.WriteValueList.ToLookup(v => v.Write);
        var parents = binding.SourceTargetList.ToLookup(edge => edge.Target, edge => edge.Source);
        var sources = binding.ValidationSourceRowsetLinkList.ToLookup(link => link.Validation);
        var occurrences = binding.TableSourceList.ToLookup(t => t.Rowset);
        var boundTables = binding.TableSourceList.ToLookup(t => (t.TransformBinding, t.MetaTransformScriptTableReferenceId));
        var tables = scripts.TableReferenceList.ToDictionary(t => t.Id, StringComparer.Ordinal);
        var writers = new List<TransformWriter>();
        foreach (var write in binding.WriteList.OrderBy(w => w.Id, StringComparer.Ordinal))
        {
            var target = write.ValidationTargetRowsetLink;
            var transform = target.Validation.TransformBinding;
            if (target.TransformBindingTarget.TransformBinding != transform || target.Rowset.TransformBinding != transform)
                throw new InvalidDataException($"Write '{write.Id}' targets another transform.");
            if (!actions.TryGetValue(write, out var action))
                throw new InvalidDataException($"Write '{write.Id}' has no corresponding script action.");

            var outputs = values[write].ToArray();
            var guardInputs = TransformControls.GuardTables(navigator, bound[transform], action)
                .Select(table => boundTables[(transform, table.Id)].ToArray())
                .Where(matches => matches.Length == 1).Select(matches => matches[0].Rowset);
            var reached = Ancestors(write, outputs, guardInputs, parents);
            var gaps = new List<string>();
            var reads = new List<TransformRead>();
            var validated = sources[target.Validation].ToDictionary(link => link.Rowset);
            foreach (var rowset in reached.OrderBy(r => r.Id, StringComparer.Ordinal))
            {
                if (!validated.TryGetValue(rowset, out var link))
                {
                    if (rowset.DerivationKind is "Source" or "FunctionTableReference")
                        gaps.Add($"Input '{rowset.Name}' ({rowset.Id}) has no validated source table.");
                    continue;
                }

                // Separate aliases of the same physical table are separate inputs.
                var candidates = occurrences[rowset].ToArray();
                if (candidates.Length != 1)
                {
                    gaps.Add($"Input '{rowset.Name}' ({rowset.Id}) has {candidates.Length} table occurrences. Its alias is unresolved.");
                    continue;
                }
                var occurrence = candidates[0];
                if (occurrence.TransformBinding != transform ||
                    !tables.TryGetValue(occurrence.MetaTransformScriptTableReferenceId, out var table) ||
                    navigator.TryGetTableAlias(table) is { } alias && alias != occurrence.ExposedName)
                    throw new InvalidDataException($"Table source '{occurrence.Id}' does not match the transform script.");
                reads.Add(new(link, occurrence, navigator.TryGetTableAlias(table)));
            }
            if (outputs.Length == 0)
                gaps.Add("No validated write values identify the input rowsets for this action.");
            else if (validated.Keys.Any(rowset => !reached.Contains(rowset)))
                gaps.Add("The statement has additional reads outside this write's projection.");

            writers.Add(new(write, transform, bound[transform], action, outputs, reads, gaps));
        }

        // A failed partial assessment has no TransformBinding. Report it once at the script, never on a sibling writer.
        var represented = writers.Select(w => w.Script).ToHashSet();
        foreach (var target in binding.DeleteList.Select(d => d.ValidationTargetRowsetLink)
                     .Concat(binding.TruncateList.Select(t => t.ValidationTargetRowsetLink))
                     .Concat(binding.MergeDeleteList.Select(d => d.ValidationTargetRowsetLink)))
            represented.Add(bound[target.Validation.TransformBinding]);
        var codes = binding.AssessmentObservationList.ToLookup(
            o => o.TransformAssessment.MetaTransformScriptTransformScriptId, o => o.DiagnosticCode);
        var limitations = new List<string>();
        foreach (var script in scripts.TransformScriptList.Where(s => !represented.Contains(s)))
        {
            var reasons = string.Join(", ", codes[script.Id].Distinct(StringComparer.Ordinal));
            limitations.Add($"{script.Name} ({script.Id}) has no validated write" +
                (reasons.Length == 0 ? "." : $" ({reasons})."));
        }
        return new(writers, limitations);
    }

    // The target table does not identify a projection. Each MERGE action has its own write-value rowset.
    private static HashSet<B.Rowset> Ancestors(
        B.Write write, IEnumerable<B.WriteValue> values, IEnumerable<B.Rowset> guardInputs, ILookup<B.Rowset, B.Rowset> parents)
    {
        var target = write.ValidationTargetRowsetLink;
        var pending = new Stack<B.Rowset>(guardInputs);
        foreach (var value in values)
        {
            var link = value.ValidationTargetColumnLink;
            if (link.ValidationTargetRowsetLink != target)
                throw new InvalidDataException($"Write value '{value.Id}' belongs to another write target.");
            pending.Push(link.Column.Rowset);
        }
        var reached = new HashSet<B.Rowset>();
        while (pending.TryPop(out var rowset))
        {
            if (!reached.Add(rowset)) continue;
            if (rowset.TransformBinding != target.Validation.TransformBinding)
                throw new InvalidDataException($"Input rowset '{rowset.Id}' belongs to another transform.");
            foreach (var parent in parents[rowset]) pending.Push(parent);
        }
        return reached;
    }

    private static Dictionary<B.Write, WriteAction> WriteActions(
        B.MetaTransformBindingModel binding, IReadOnlyDictionary<B.TransformBinding, S.TransformScript> bound,
        S.TransformScriptNavigator navigator)
    {
        var actions = new Dictionary<B.Write, WriteAction>();
        S.TransformScript Script(B.Write write) => bound[write.ValidationTargetRowsetLink.Validation.TransformBinding];
        void Merge(B.Write write, WriteOperation kind, string id)
        {
            var when = navigator.GetMergeWhenClauses(Script(write)).SingleOrDefault(clause =>
                navigator.TryGetMergeWhenClauseAction(clause) is { } action &&
                (kind == WriteOperation.MergeInsert
                    ? navigator.TryGetMergeInsertAction(action)?.Id
                    : navigator.TryGetMergeUpdateAction(action)?.Id) == id);
            Add(write, new(kind, id, when), when != null);
        }
        void Add(B.Write write, WriteAction action, bool matches)
        {
            if (!matches || !actions.TryAdd(write, action))
                throw new InvalidDataException($"Write '{write.Id}' does not identify a unique action in script '{Script(write).Id}'.");
        }

        foreach (var item in binding.InsertQueryWriteList)
            Add(item.Write, new(WriteOperation.InsertQuery, item.MetaTransformScriptQueryExpressionId),
                navigator.TryGetInsertStatementQueryExpressionId(Script(item.Write)) == item.MetaTransformScriptQueryExpressionId);
        foreach (var item in binding.InsertValuesWriteList)
            Add(item.Write, new(WriteOperation.InsertValues, item.MetaTransformScriptRowValueId),
                navigator.GetInsertValuesRows(Script(item.Write)).Any(r => r.Id == item.MetaTransformScriptRowValueId));
        foreach (var item in binding.UpdateWriteList)
            Add(item.Write, new(WriteOperation.Update, item.MetaTransformScriptSetClauseId),
                navigator.TryGetUpdateStatementSetClause(Script(item.Write))?.Id == item.MetaTransformScriptSetClauseId);
        foreach (var item in binding.MergeInsertWriteList)
            Merge(item.Write, WriteOperation.MergeInsert, item.MetaTransformScriptMergeInsertActionId);
        foreach (var item in binding.MergeUpdateWriteList)
            Merge(item.Write, WriteOperation.MergeUpdate, item.MetaTransformScriptMergeUpdateActionId);
        return actions;
    }
}
