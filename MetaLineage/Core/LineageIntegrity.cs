using Meta.Operations.Domain;

namespace MetaLineage.Core;

// The generated binding has already established required links and canonical object identity.
internal static class LineageIntegrity
{
    public static void Validate(MetaLineageModel model)
    {
        ValidateReferences(model);
        ValidateOwners(model);
        ValidateInputs(model);
        ValidateConditions(model);
        ValidateDerivations(model);
        var mappings = ValidateRealizations(model);
        ValidateCube(model, mappings);
    }

    private static void ValidateConditions(MetaLineageModel model)
    {
        var kinds = model.JoinConditions.Select(c => c.RowCondition)
            .Concat(model.RowFilters.Select(c => c.RowCondition))
            .Concat(model.DuplicateEliminations.Select(c => c.RowCondition))
            .Concat(model.TargetMatches.Select(c => c.RowCondition))
            .Concat(model.ActionConditions.Select(c => c.RowCondition))
            .ToLookup(c => c);
        foreach (var row in model.RowConditions)
        {
            Require(kinds[row].Count() == 1, row.Id, "A row condition requires exactly one role.");
            Require(row.DefinitionReference.WorkspaceRevision.Workspace == row.Derivation.Workspace, row.Id,
                "Row condition evidence belongs to a different workspace.");
        }

        var used = new HashSet<(RowCondition, ValueInput)>();
        foreach (var link in model.RowConditionInputs)
            Require(link.RowCondition.Derivation == link.ValueInput.Derivation &&
                    used.Add((link.RowCondition, link.ValueInput)), link.Id,
                "A row condition requires distinct inputs from its own derivation.");

        var targets = model.RowsetDerivations.ToDictionary(d => d.Derivation, d => d.Rowset);
        var predicates = model.TargetMatches.Select(m => m.RowCondition)
            .Concat(model.ActionConditions.Select(a => a.RowCondition))
            .Concat(model.RowFilters.Select(f => f.RowCondition))
            .Concat(model.JoinConditions.Select(j => j.RowCondition)).ToHashSet();
        var columns = new HashSet<(RowCondition, Column)>();
        foreach (var link in model.TargetConditionInputs)
            Require(predicates.Contains(link.RowCondition) &&
                    targets.GetValueOrDefault(link.RowCondition.Derivation) == link.Column.Rowset &&
                    columns.Add((link.RowCondition, link.Column)), link.Id,
                "A target condition requires distinct columns of the write target.");
    }

    private static void ValidateReferences(MetaLineageModel model)
    {
        var snapshots = new HashSet<Workspace>();
        foreach (var revision in model.WorkspaceRevisions)
        {
            Require(!string.IsNullOrWhiteSpace(revision.Location) && !string.IsNullOrWhiteSpace(revision.Revision),
                revision.Id, "A workspace revision needs a location and revision.");
            Require(snapshots.Add(revision.Workspace), revision.Id, "A lineage snapshot selects one revision per workspace.");
        }

        foreach (var reference in model.DefinitionReferences)
            Require(MetaName.IsValid(reference.EntityName) && MetaIdentity.IsValid(reference.RecordId),
                reference.Id, "A definition reference needs a valid entity name and record identity.");
    }

    private static void ValidateOwners(MetaLineageModel model)
    {
        var owners = new Dictionary<Value, (Workspace Workspace, Rowset? Rowset)>();
        void Own(Value value, Workspace workspace, Rowset? rowset) =>
            Require(owners.TryAdd(value, (workspace, rowset)), value.Id, "Value has multiple owners.");

        foreach (var column in model.Columns)
            Own(column.Value, column.Rowset.Workspace, column.Rowset);
        foreach (var attribute in model.AnalyticalAttributes)
            Own(attribute.Value, attribute.Rowset.Workspace, attribute.Rowset);
        foreach (var measure in model.Measures)
            Own(measure.Value, measure.Workspace, null);
        foreach (var value in model.Values)
            Require(owners.ContainsKey(value), value.Id, "Value needs a column, analytical attribute or measure.");

        foreach (var link in model.RowsetDefinitions)
            Require(link.Rowset.Workspace == link.DefinitionReference.WorkspaceRevision.Workspace,
                link.Id, "Rowset definition belongs to a different workspace.");
        foreach (var link in model.ValueDefinitions)
            Require(owners[link.Value].Workspace == link.DefinitionReference.WorkspaceRevision.Workspace,
                link.Id, "Value definition belongs to a different workspace.");

        var targets = new Dictionary<Derivation, Rowset>();
        foreach (var output in model.RowsetDerivations)
            Require(targets.TryAdd(output.Derivation, output.Rowset), output.Id,
                "A derivation can have only one result rowset.");

        var writes = new HashSet<(Derivation, Value)>();
        foreach (var output in model.ValueDerivations)
        {
            Require(writes.Add((output.Derivation, output.Value)), output.Id,
                "The same derivation produces this value more than once.");
            // A measure is defined independently of a result rowset.
            Require(owners[output.Value].Rowset == targets.GetValueOrDefault(output.Derivation),
                output.Id, "Value does not belong to the result of this derivation.");
        }

        foreach (var input in model.ValueInputs)
        {
            Require(owners[input.Value].Rowset == input.RowsetInput?.Rowset, input.Id,
                "Value does not belong to this input rowset. Only measures omit the rowset.");
            if (input.RowsetInput is { } occurrence)
                Require(occurrence.Derivation == input.Derivation, input.Id,
                    "Rowset input belongs to a different derivation.");
        }
    }

    private static void ValidateInputs(MetaLineageModel model)
    {
        var contributors = new HashSet<(ValueDerivation, RowsetInput?, Value)>();
        foreach (var link in model.ValueContributions)
        {
            Require(link.ValueInput.Derivation == link.ValueDerivation.Derivation,
                link.Id, "Contribution belongs to a different derivation.");
            Require(contributors.Add((link.ValueDerivation, link.ValueInput.RowsetInput, link.ValueInput.Value)),
                link.Id, "Duplicate contributing value from the same input occurrence.");
        }
        foreach (var condition in model.SelectionConditions)
            Require(condition.ValueInput.Derivation == condition.ConditionalSelection.ValueDerivation.Derivation,
                condition.Id, "Selection condition belongs to a different derivation.");
        foreach (var match in model.KeyMatchList)
            Require(match.Left.Derivation == match.Right.Derivation &&
                    match.Left.RowsetInput != null && match.Right.RowsetInput != null &&
                    match.Left.RowsetInput != match.Right.RowsetInput, match.Id,
                "Matched keys must come from distinct rowset inputs of the same derivation.");
    }

    private static void ValidateDerivations(MetaLineageModel model)
    {
        var inputs = model.ValueContributions.ToLookup(c => c.ValueDerivation, c => c.ValueInput);
        var described = new HashSet<ValueDerivation>();
        void Describe(ValueDerivation output) =>
            Require(described.Add(output), output.Id, "More than one derivation method is declared for this result.");

        void SingleSource(ValueDerivation output)
        {
            Describe(output);
            Require(inputs[output].Count() == 1, output.Id, "Expected exactly one contributing value.");
        }

        foreach (var copy in model.DirectCopyList)
            SingleSource(copy.ValueDerivation);
        foreach (var conversion in model.Conversions)
            SingleSource(conversion.ValueDerivation);
        foreach (var lookup in model.Lookups)
            SingleSource(lookup.ValueDerivation);
        foreach (var evaluation in model.MeasureEvaluations)
        {
            SingleSource(evaluation.ValueDerivation);
            Require(inputs[evaluation.ValueDerivation].Single().RowsetInput == null,
                evaluation.Id, "Measure evaluation requires a measure.");
        }
        foreach (var calculation in model.Calculations)
        {
            Describe(calculation.ValueDerivation);
            Require(inputs.Contains(calculation.ValueDerivation), calculation.Id,
                "Calculation needs a contributing value.");
        }
        var sessionCalls = new HashSet<(ValueDerivation, DefinitionReference)>();
        foreach (var input in model.SessionContextInputs)
            Require(input.DefinitionReference.WorkspaceRevision.Workspace == input.ValueDerivation.Derivation.Workspace &&
                    sessionCalls.Add((input.ValueDerivation, input.DefinitionReference)), input.Id,
                "A session input requires distinct evidence in the writer's workspace.");
        var runtime = model.SessionContextInputs.Select(s => s.ValueDerivation).ToHashSet();
        foreach (var generated in model.GeneratedValues)
        {
            Describe(generated.ValueDerivation);
            Require(!inputs.Contains(generated.ValueDerivation) && !runtime.Contains(generated.ValueDerivation), generated.Id,
                "A generated value cannot have a contributing value.");
        }

        var counts = new HashSet<Aggregation>();
        foreach (var count in model.RowCounts)
            Require(counts.Add(count.Aggregation), count.Id, "Repeated row count for this aggregation.");
        var measures = model.Measures.Select(m => m.Value).ToHashSet();
        var attributes = model.AnalyticalAttributes.Select(a => a.Value).ToHashSet();
        var aggregateOutputs = new HashSet<ValueDerivation>();
        foreach (var aggregate in model.Aggregations)
        {
            var output = aggregate.ValueDerivation;
            Describe(output);
            aggregateOutputs.Add(output);
            Require(aggregate.RowsetInput.Derivation == output.Derivation, aggregate.Id,
                "Aggregate population belongs to a different derivation.");
            if (counts.Contains(aggregate))
                Require(!inputs.Contains(output), aggregate.Id, "A row count takes its population alone.");
            else
            {
                Require(inputs.Contains(output), aggregate.Id, "Aggregation needs a value or an explicit row count.");
                // A direct attribute measure aggregates its own table. SQL aggregates may span joined rows.
                if (measures.Contains(output.Value) && inputs[output].Count() == 1)
                {
                    var source = inputs[output].Single();
                    if (attributes.Contains(source.Value))
                        Require(aggregate.RowsetInput == source.RowsetInput, aggregate.Id,
                            "Measure attribute and population disagree.");
                }
            }
        }

        // A conditional aggregate has both a population and a condition specific to this result.
        var conditions = model.SelectionConditions.Select(c => c.ConditionalSelection).ToHashSet();
        var selections = new HashSet<ValueDerivation>();
        foreach (var selection in model.ConditionalSelections)
        {
            Require(selections.Add(selection.ValueDerivation), selection.Id, "Repeated selection for this output.");
            if (!aggregateOutputs.Contains(selection.ValueDerivation))
                Describe(selection.ValueDerivation);
            Require(conditions.Contains(selection), selection.Id, "Conditional selection needs a condition.");
        }
    }

    private static void ValidateCube(MetaLineageModel model,
        IReadOnlyDictionary<(AnalyticalImplementation, Rowset), Rowset> rowsets)
    {
        var groups = new Dictionary<Value, MeasureGroup>();
        foreach (var cubeMeasure in model.CubeMeasures)
            Require(cubeMeasure.Measure.Workspace == cubeMeasure.MeasureGroup.Rowset.Workspace &&
                    groups.TryAdd(cubeMeasure.Measure.Value, cubeMeasure.MeasureGroup),
                cubeMeasure.Id, "A cube measure must belong to one group in its workspace.");

        foreach (var usage in model.DimensionUsages)
        {
            var workspace = usage.MeasureGroup.Rowset.Workspace;
            Require(usage.Dimension.Rowset.Workspace == workspace &&
                    (usage.DefinitionReference == null || usage.DefinitionReference.WorkspaceRevision.Workspace == workspace),
                usage.Id, "Dimension usage must belong to the same cube workspace as its group and dimension.");
        }

        var evaluated = model.ValueContributions.ToLookup(c => c.ValueDerivation, c => c.ValueInput.Value);
        var roles = new HashSet<(RowsetInput, MeasureEvaluation)>();
        foreach (var input in model.DimensionInputs)
        {
            var output = input.MeasureEvaluation.ValueDerivation;
            Require(input.RowsetInput.Rowset == input.DimensionUsage.Dimension.Rowset &&
                    input.RowsetInput.Derivation == output.Derivation &&
                    roles.Add((input.RowsetInput, input.MeasureEvaluation)),
                input.Id, "A dimension input must identify one role for the evaluated measure in this query.");
            Require(groups.GetValueOrDefault(evaluated[output].Single()) == input.DimensionUsage.MeasureGroup,
                input.Id, "Dimension usage belongs to a different measure group.");
        }

        var grains = new HashSet<DimensionUsage>();
        foreach (var grain in model.DimensionGranularityList)
            Require(grain.AnalyticalAttribute.Rowset == grain.DimensionUsage.Dimension.Rowset && grains.Add(grain.DimensionUsage),
                grain.Id, "Expected one granularity from the selected dimension per usage.");

        var mapped = model.MeasureRealizations.ToLookup(r => r.Specification.Value);
        foreach (var aggregate in model.Aggregations)
        {
            var measure = aggregate.ValueDerivation.Value;
            var population = aggregate.RowsetInput.Rowset;
            if (groups.TryGetValue(measure, out var group))
                Require(group.Rowset == population, aggregate.Id, "Aggregate population differs from its measure group.");
            foreach (var realization in mapped[measure])
                if (groups.TryGetValue(realization.Implementation.Value, out var native) &&
                    rowsets.TryGetValue((realization.AnalyticalImplementation, population), out var rows))
                    Require(native.Rowset == rows, realization.Id, "Realized population differs from its measure group.");
        }
    }

    private static Dictionary<(AnalyticalImplementation, Rowset), Rowset> ValidateRealizations(MetaLineageModel model)
    {
        var implementations = new HashSet<(Workspace, Workspace)>();
        foreach (var pair in model.AnalyticalImplementations)
            Require(pair.Specification != pair.Implementation && implementations.Add((pair.Specification, pair.Implementation)),
                pair.Id, "Expected a unique pairing of distinct specification and implementation workspaces.");

        var rowsets = new Dictionary<(AnalyticalImplementation, Rowset), Rowset>();
        var nativeRowsets = new HashSet<Rowset>();
        foreach (var link in model.RowsetRealizations)
        {
            var pair = link.AnalyticalImplementation;
            Require(link.Specification.Workspace == pair.Specification && link.Implementation.Workspace == pair.Implementation,
                link.Id, "Rowset realization is outside its analytical implementation.");
            Require(rowsets.TryAdd((pair, link.Specification), link.Implementation) && nativeRowsets.Add(link.Implementation),
                link.Id, "Ambiguous rowset realization.");
        }

        var specifications = new HashSet<(AnalyticalImplementation, Value)>();
        var nativeValues = new HashSet<Value>();
        void Map(string id, AnalyticalImplementation pair, Workspace specification, Workspace implementation,
            Value source, Value target)
        {
            Require(pair.Specification == specification && pair.Implementation == implementation,
                id, "Realization is outside its analytical implementation.");
            Require(specifications.Add((pair, source)) && nativeValues.Add(target), id, "Ambiguous analytical realization.");
        }

        foreach (var link in model.MeasureRealizations)
            Map(link.Id, link.AnalyticalImplementation, link.Specification.Workspace, link.Implementation.Workspace,
                link.Specification.Value, link.Implementation.Value);
        foreach (var link in model.AttributeRealizations)
        {
            Map(link.Id, link.AnalyticalImplementation, link.Specification.Rowset.Workspace, link.Implementation.Rowset.Workspace,
                link.Specification.Value, link.Implementation.Value);
            if (rowsets.TryGetValue((link.AnalyticalImplementation, link.Specification.Rowset), out var target))
                Require(link.Implementation.Rowset == target, link.Id, "Attribute is outside the realized rowset.");
        }
        return rowsets;
    }

    private static void Require(bool valid, string id, string message)
    {
        if (!valid)
            throw new InvalidDataException($"Lineage record '{id}': {message}");
    }
}
