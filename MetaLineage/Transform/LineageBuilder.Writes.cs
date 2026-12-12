using MetaLineage.Core;
using B = MetaTransformBinding;
using S = MetaTransformScript;

namespace MetaLineage.Transform;

public sealed partial class LineageBuilder
{
    private void AddWriter(TransformWriter write, SchemaIndex sources, SchemaIndex target,
        TransformValueLineage expressions, WorkspaceRevision scripts, WorkspaceRevision binding)
    {
        var id = $"{binding.Id}/{write.Write.Id}";
        var writer = new Derivation
        {
            Id = id, Workspace = scripts.Workspace, Name = $"{write.Script.Name} ({write.Action.Description.Label})"
        };
        var destination = target.Rows[write.Target.MetaSchemaTableId];
        Model.Derivations.Add(writer);
        Model.RowsetDerivations.Add(new() { Id = id, Derivation = writer, Rowset = destination });
        void Evidence(DefinitionReference reference) => Model.DerivationEvidences.Add(new()
        {
            Id = $"e{Model.DerivationEvidenceList.Count + 1}", Derivation = writer, DefinitionReference = reference
        });
        Evidence(Reference(binding, nameof(B.Write), write.Write.Id));
        Evidence(Reference(scripts, nameof(S.TransformScript), write.Script.Id));
        Evidence(Reference(scripts, write.Action.Description.Entity, write.Action.Id));

        var gaps = write.Limitations.ToHashSet(StringComparer.Ordinal);
        var rows = new Dictionary<B.ValidationSourceRowsetLink, RowsetInput>();
        foreach (var read in write.Reads)
        {
            var input = new RowsetInput
            {
                Id = $"r{Model.RowsetInputList.Count + 1}", Derivation = writer,
                Rowset = sources.Rows[read.Link.MetaSchemaTableId], Alias = read.Alias
            };
            rows.Add(read.Link, input);
            Model.RowsetInputs.Add(input);
        }

        var fields = new Dictionary<B.ValidationSourceColumnLink, ValueInput>();
        ValueInput? Input(B.ValidationSourceColumnLink link)
        {
            if (fields.TryGetValue(link, out var input)) return input;
            if (!rows.TryGetValue(link.ValidationSourceRowsetLink, out var occurrence))
            {
                gaps.Add($"Source field '{link.MetaSchemaFieldId}' has no confirmed occurrence in this write.");
                return null;
            }
            var column = sources.Columns[link.MetaSchemaFieldId];
            if (column.Rowset != occurrence.Rowset)
                throw new InvalidDataException($"Source field '{link.MetaSchemaFieldId}' belongs to another rowset.");
            input = new ValueInput
            {
                Id = $"i{Model.ValueInputList.Count + 1}", Derivation = writer,
                RowsetInput = occurrence, Value = column.Value
            };
            fields.Add(link, input);
            Model.ValueInputs.Add(input);
            return input;
        }

        foreach (var value in write.Values)
        {
            var field = target.Columns[value.ValidationTargetColumnLink.MetaSchemaFieldId];
            if (field.Rowset != destination)
                throw new InvalidDataException($"Write value '{value.Id}' belongs to another target rowset.");
            var output = new ValueDerivation
            {
                Id = $"{binding.Id}/{value.Id}", Derivation = writer, Value = field.Value
            };
            Model.ValueDerivations.Add(output);
            var trace = expressions.Trace(value);
            if (trace.Limitation != null)
                Model.ValueDerivationLimitations.Add(new()
                {
                    Id = output.Id, ValueDerivation = output, Explanation = trace.Limitation
                });
            foreach (var read in trace.SessionInputs)
                Model.SessionContextInputs.Add(new()
                {
                    Id = $"session/{Model.SessionContextInputList.Count + 1}", Key = read.Key,
                    ValueDerivation = output, DefinitionReference = Reference(scripts, nameof(S.FunctionCall), read.FunctionId)
                });
            AddValueEvidence(output, value, trace, binding, scripts);
            AddContributors(output, trace, Input);
        }

        var matches = new HashSet<(ValueInput, ValueInput)>();
        var filters = new HashSet<ValueInput>();
        var grouping = new HashSet<ValueInput>();
        TransformControls.Collect(write, expressions,
            (left, right) =>
            {
                if (Input(left) is { } l && Input(right) is { } r && l.RowsetInput != r.RowsetInput &&
                    matches.Add((l, r)))
                    Model.KeyMatchList.Add(new() { Id = $"m{Model.KeyMatchList.Count + 1}", Left = l, Right = r });
            },
            filter =>
            {
                if (Input(filter) is { } input && filters.Add(input))
                    Model.FilterInputs.Add(new() { Id = input.Id, ValueInput = input });
            },
            key =>
            {
                if (Input(key) is { } input && grouping.Add(input))
                    Model.GroupingKeys.Add(new() { Id = input.Id, ValueInput = input });
            }, gap => gaps.Add(gap), condition => AddCondition(writer, condition, Input, target, scripts));
        foreach (var gap in gaps)
            Model.DerivationLimitations.Add(new()
            {
                Id = $"l{Model.DerivationLimitationList.Count + 1}", Derivation = writer, Explanation = gap
            });
    }

    private void AddCondition(Derivation writer, TransformCondition condition,
        Func<B.ValidationSourceColumnLink, ValueInput?> resolve, SchemaIndex target, WorkspaceRevision scripts)
    {
        var id = $"condition/{Model.RowConditionList.Count + 1}";
        var row = new RowCondition
        {
            Id = id, Derivation = writer, DefinitionReference = Reference(scripts, condition.Entity, condition.Record)
        };
        Model.RowConditions.Add(row);
        switch (condition.Kind)
        {
            case ConditionRole.Join:
                Model.JoinConditions.Add(new() { Id = id, RowCondition = row });
                break;
            case ConditionRole.Filter:
                Model.RowFilters.Add(new() { Id = id, RowCondition = row });
                break;
            case ConditionRole.TargetMatch:
                Model.TargetMatches.Add(new() { Id = id, RowCondition = row });
                break;
            case ConditionRole.Action:
                Model.ActionConditions.Add(new() { Id = id, RowCondition = row });
                break;
            case ConditionRole.Distinct:
                Model.DuplicateEliminations.Add(new() { Id = id, RowCondition = row });
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(condition));
        }
        foreach (var value in condition.Fields.Select(resolve).OfType<ValueInput>().Distinct())
            Model.RowConditionInputs.Add(new() { Id = $"{id}/{value.Id}", RowCondition = row, ValueInput = value });
        foreach (var field in condition.TargetFields.Distinct(StringComparer.Ordinal))
            Model.TargetConditionInputs.Add(new()
            {
                Id = $"{id}/{field}", RowCondition = row, Column = target.Columns[field]
            });
    }

    private void AddValueEvidence(ValueDerivation output, B.WriteValue value, TransformValueTrace trace,
        WorkspaceRevision binding, WorkspaceRevision scripts)
    {
        void ValueEvidence(DefinitionReference reference) => Model.ValueDerivationEvidences.Add(new()
        {
            Id = $"v{Model.ValueDerivationEvidenceList.Count + 1}", ValueDerivation = output, DefinitionReference = reference
        });
        ValueEvidence(Reference(binding, nameof(B.WriteValue), value.Id));
        foreach (var expression in trace.Expressions)
            ValueEvidence(Reference(scripts, nameof(S.ScalarExpression), expression));
    }

    private void AddContributors(ValueDerivation output, TransformValueTrace trace,
        Func<B.ValidationSourceColumnLink, ValueInput?> resolve)
    {
        var complete = true;
        foreach (var source in trace.Contributors)
        {
            if (resolve(source) is { } input)
                Model.ValueContributions.Add(new()
                {
                    Id = $"c{Model.ValueContributionList.Count + 1}", ValueDerivation = output, ValueInput = input
                });
            else complete = false;
        }
        var conditions = trace.Conditions.Select(resolve).OfType<ValueInput>().ToArray();
        if (conditions.Length > 0)
        {
            var selection = new ConditionalSelection { Id = output.Id, ValueDerivation = output };
            Model.ConditionalSelections.Add(selection);
            foreach (var condition in conditions)
                Model.SelectionConditions.Add(new()
                {
                    Id = $"s{Model.SelectionConditionList.Count + 1}", ConditionalSelection = selection, ValueInput = condition
                });
        }
        if (complete) AddMethod(output, trace.Method);
    }

    private void AddMethod(ValueDerivation output, LineageMethod method)
    {
        switch (method)
        {
            case LineageMethod.DirectCopy:
                Model.DirectCopyList.Add(new() { Id = output.Id, ValueDerivation = output });
                break;
            case LineageMethod.Conversion:
                Model.Conversions.Add(new() { Id = output.Id, ValueDerivation = output });
                break;
            case LineageMethod.Calculation:
                Model.Calculations.Add(new() { Id = output.Id, ValueDerivation = output });
                break;
            case LineageMethod.GeneratedValue:
                Model.GeneratedValues.Add(new() { Id = output.Id, ValueDerivation = output });
                break;
        }
    }
}
