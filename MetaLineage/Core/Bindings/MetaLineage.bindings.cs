// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaLineage;
public sealed class MetaLineageWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaLineage.MetaLineageModel>
{
    public global::MetaLineage.MetaLineageModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaLineage", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaLineage' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaLineage.MetaLineageModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ActionCondition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ActionCondition"))
        {
            var row = new global::MetaLineage.ActionCondition
            {
                Id = source.Id
            };
            typed.ActionConditionList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Aggregation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Aggregation"))
        {
            var row = new global::MetaLineage.Aggregation
            {
                Id = source.Id
            };
            typed.AggregationList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.AnalyticalAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalAttribute"))
        {
            var row = new global::MetaLineage.AnalyticalAttribute
            {
                Id = source.Id
            };
            typed.AnalyticalAttributeList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.AnalyticalImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalImplementation"))
        {
            var row = new global::MetaLineage.AnalyticalImplementation
            {
                Id = source.Id
            };
            typed.AnalyticalImplementationList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.AnalyticalQueryResult>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalQueryResult"))
        {
            var row = new global::MetaLineage.AnalyticalQueryResult
            {
                Id = source.Id
            };
            typed.AnalyticalQueryResultList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.AnalyticalTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalTable"))
        {
            var row = new global::MetaLineage.AnalyticalTable
            {
                Id = source.Id
            };
            typed.AnalyticalTableList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.AttributeRealization>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRealization"))
        {
            var row = new global::MetaLineage.AttributeRealization
            {
                Id = source.Id
            };
            typed.AttributeRealizationList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Calculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Calculation"))
        {
            var row = new global::MetaLineage.Calculation
            {
                Id = source.Id
            };
            typed.CalculationList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Column>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Column"))
        {
            var row = new global::MetaLineage.Column
            {
                Id = source.Id
            };
            typed.ColumnList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ConditionalSelection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionalSelection"))
        {
            var row = new global::MetaLineage.ConditionalSelection
            {
                Id = source.Id
            };
            typed.ConditionalSelectionList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Conversion>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Conversion"))
        {
            var row = new global::MetaLineage.Conversion
            {
                Id = source.Id
            };
            typed.ConversionList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.CubeMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeMeasure"))
        {
            var row = new global::MetaLineage.CubeMeasure
            {
                Id = source.Id
            };
            typed.CubeMeasureList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DefinitionReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DefinitionReference"))
        {
            var row = new global::MetaLineage.DefinitionReference
            {
                Id = source.Id
            };
            row.EntityName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EntityName");
            row.RecordId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordId");
            typed.DefinitionReferenceList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Derivation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Derivation"))
        {
            var row = new global::MetaLineage.Derivation
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DerivationList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DerivationEvidence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DerivationEvidence"))
        {
            var row = new global::MetaLineage.DerivationEvidence
            {
                Id = source.Id
            };
            typed.DerivationEvidenceList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DerivationLimitation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DerivationLimitation"))
        {
            var row = new global::MetaLineage.DerivationLimitation
            {
                Id = source.Id
            };
            row.Explanation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Explanation");
            typed.DerivationLimitationList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Dimension>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Dimension"))
        {
            var row = new global::MetaLineage.Dimension
            {
                Id = source.Id
            };
            typed.DimensionList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DimensionGranularity>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionGranularity"))
        {
            var row = new global::MetaLineage.DimensionGranularity
            {
                Id = source.Id
            };
            typed.DimensionGranularityList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DimensionInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionInput"))
        {
            var row = new global::MetaLineage.DimensionInput
            {
                Id = source.Id
            };
            typed.DimensionInputList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DimensionUsage>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionUsage"))
        {
            var row = new global::MetaLineage.DimensionUsage
            {
                Id = source.Id
            };
            row.RoleName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RoleName");
            typed.DimensionUsageList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DirectCopy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectCopy"))
        {
            var row = new global::MetaLineage.DirectCopy
            {
                Id = source.Id
            };
            typed.DirectCopyList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.DuplicateElimination>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DuplicateElimination"))
        {
            var row = new global::MetaLineage.DuplicateElimination
            {
                Id = source.Id
            };
            typed.DuplicateEliminationList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.FilterInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FilterInput"))
        {
            var row = new global::MetaLineage.FilterInput
            {
                Id = source.Id
            };
            typed.FilterInputList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.GeneratedValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GeneratedValue"))
        {
            var row = new global::MetaLineage.GeneratedValue
            {
                Id = source.Id
            };
            typed.GeneratedValueList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.GroupingKey>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingKey"))
        {
            var row = new global::MetaLineage.GroupingKey
            {
                Id = source.Id
            };
            typed.GroupingKeyList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.JoinCondition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinCondition"))
        {
            var row = new global::MetaLineage.JoinCondition
            {
                Id = source.Id
            };
            typed.JoinConditionList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.KeyMatch>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyMatch"))
        {
            var row = new global::MetaLineage.KeyMatch
            {
                Id = source.Id
            };
            typed.KeyMatchList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Lookup>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Lookup"))
        {
            var row = new global::MetaLineage.Lookup
            {
                Id = source.Id
            };
            typed.LookupList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Measure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = new global::MetaLineage.Measure
            {
                Id = source.Id
            };
            typed.MeasureList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.MeasureEvaluation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureEvaluation"))
        {
            var row = new global::MetaLineage.MeasureEvaluation
            {
                Id = source.Id
            };
            typed.MeasureEvaluationList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.MeasureGroup>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureGroup"))
        {
            var row = new global::MetaLineage.MeasureGroup
            {
                Id = source.Id
            };
            typed.MeasureGroupList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.MeasureRealization>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureRealization"))
        {
            var row = new global::MetaLineage.MeasureRealization
            {
                Id = source.Id
            };
            typed.MeasureRealizationList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RelationalTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationalTable"))
        {
            var row = new global::MetaLineage.RelationalTable
            {
                Id = source.Id
            };
            typed.RelationalTableList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowCondition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowCondition"))
        {
            var row = new global::MetaLineage.RowCondition
            {
                Id = source.Id
            };
            typed.RowConditionList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowConditionInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowConditionInput"))
        {
            var row = new global::MetaLineage.RowConditionInput
            {
                Id = source.Id
            };
            typed.RowConditionInputList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowCount>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowCount"))
        {
            var row = new global::MetaLineage.RowCount
            {
                Id = source.Id
            };
            typed.RowCountList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowFilter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowFilter"))
        {
            var row = new global::MetaLineage.RowFilter
            {
                Id = source.Id
            };
            typed.RowFilterList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Rowset>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Rowset"))
        {
            var row = new global::MetaLineage.Rowset
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.RowsetList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowsetDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetDefinition"))
        {
            var row = new global::MetaLineage.RowsetDefinition
            {
                Id = source.Id
            };
            typed.RowsetDefinitionList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowsetDerivation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetDerivation"))
        {
            var row = new global::MetaLineage.RowsetDerivation
            {
                Id = source.Id
            };
            typed.RowsetDerivationList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowsetInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetInput"))
        {
            var row = new global::MetaLineage.RowsetInput
            {
                Id = source.Id
            };
            row.Alias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Alias");
            typed.RowsetInputList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.RowsetRealization>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetRealization"))
        {
            var row = new global::MetaLineage.RowsetRealization
            {
                Id = source.Id
            };
            typed.RowsetRealizationList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.SelectionCondition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectionCondition"))
        {
            var row = new global::MetaLineage.SelectionCondition
            {
                Id = source.Id
            };
            typed.SelectionConditionList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.SessionContextInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SessionContextInput"))
        {
            var row = new global::MetaLineage.SessionContextInput
            {
                Id = source.Id
            };
            row.Key = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Key");
            typed.SessionContextInputList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.TargetConditionInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetConditionInput"))
        {
            var row = new global::MetaLineage.TargetConditionInput
            {
                Id = source.Id
            };
            typed.TargetConditionInputList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.TargetMatch>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetMatch"))
        {
            var row = new global::MetaLineage.TargetMatch
            {
                Id = source.Id
            };
            typed.TargetMatchList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Value>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Value"))
        {
            var row = new global::MetaLineage.Value
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.ValueList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ValueContribution>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueContribution"))
        {
            var row = new global::MetaLineage.ValueContribution
            {
                Id = source.Id
            };
            typed.ValueContributionList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ValueDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDefinition"))
        {
            var row = new global::MetaLineage.ValueDefinition
            {
                Id = source.Id
            };
            typed.ValueDefinitionList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ValueDerivation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDerivation"))
        {
            var row = new global::MetaLineage.ValueDerivation
            {
                Id = source.Id
            };
            typed.ValueDerivationList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ValueDerivationEvidence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDerivationEvidence"))
        {
            var row = new global::MetaLineage.ValueDerivationEvidence
            {
                Id = source.Id
            };
            typed.ValueDerivationEvidenceList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ValueDerivationLimitation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDerivationLimitation"))
        {
            var row = new global::MetaLineage.ValueDerivationLimitation
            {
                Id = source.Id
            };
            row.Explanation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Explanation");
            typed.ValueDerivationLimitationList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.ValueInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueInput"))
        {
            var row = new global::MetaLineage.ValueInput
            {
                Id = source.Id
            };
            typed.ValueInputList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.Workspace>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Workspace"))
        {
            var row = new global::MetaLineage.Workspace
            {
                Id = source.Id
            };
            row.ModelName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ModelName");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.WorkspaceList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaLineage.WorkspaceRevision>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WorkspaceRevision"))
        {
            var row = new global::MetaLineage.WorkspaceRevision
            {
                Id = source.Id
            };
            row.Location = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Location");
            row.Revision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Revision");
            typed.WorkspaceRevisionList.Add(row);
            index54.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ActionCondition"))
        {
            var row = index0[source.Id];
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Aggregation"))
        {
            var row = index1[source.Id];
            row.RowsetInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetInputId", index40);
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalAttribute"))
        {
            var row = index2[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalImplementation"))
        {
            var row = index3[source.Id];
            row.Implementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ImplementationId", index53);
            row.Specification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SpecificationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalQueryResult"))
        {
            var row = index4[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticalTable"))
        {
            var row = index5[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRealization"))
        {
            var row = index6[source.Id];
            row.AnalyticalImplementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticalImplementationId", index3);
            row.Implementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ImplementationId", index2);
            row.Specification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SpecificationId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Calculation"))
        {
            var row = index7[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Column"))
        {
            var row = index8[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionalSelection"))
        {
            var row = index9[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Conversion"))
        {
            var row = index10[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeMeasure"))
        {
            var row = index11[source.Id];
            row.MeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureGroupId", index30);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DefinitionReference"))
        {
            var row = index12[source.Id];
            row.WorkspaceRevision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WorkspaceRevisionId", index54);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Derivation"))
        {
            var row = index13[source.Id];
            row.Workspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WorkspaceId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DerivationEvidence"))
        {
            var row = index14[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionReferenceId", index12);
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DerivationLimitation"))
        {
            var row = index15[source.Id];
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Dimension"))
        {
            var row = index16[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionGranularity"))
        {
            var row = index17[source.Id];
            row.AnalyticalAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticalAttributeId", index2);
            row.DimensionUsage = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionUsageId", index19);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionInput"))
        {
            var row = index18[source.Id];
            row.DimensionUsage = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionUsageId", index19);
            row.MeasureEvaluation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureEvaluationId", index29);
            row.RowsetInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetInputId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionUsage"))
        {
            var row = index19[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DefinitionReferenceId", index12);
            row.Dimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionId", index16);
            row.MeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureGroupId", index30);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectCopy"))
        {
            var row = index20[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DuplicateElimination"))
        {
            var row = index21[source.Id];
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FilterInput"))
        {
            var row = index22[source.Id];
            row.ValueInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueInputId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GeneratedValue"))
        {
            var row = index23[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingKey"))
        {
            var row = index24[source.Id];
            row.ValueInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueInputId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinCondition"))
        {
            var row = index25[source.Id];
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyMatch"))
        {
            var row = index26[source.Id];
            row.Left = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftId", index52);
            row.Right = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Lookup"))
        {
            var row = index27[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = index28[source.Id];
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index46);
            row.Workspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WorkspaceId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureEvaluation"))
        {
            var row = index29[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureGroup"))
        {
            var row = index30[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureRealization"))
        {
            var row = index31[source.Id];
            row.AnalyticalImplementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticalImplementationId", index3);
            row.Implementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ImplementationId", index28);
            row.Specification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SpecificationId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationalTable"))
        {
            var row = index32[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowCondition"))
        {
            var row = index33[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionReferenceId", index12);
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowConditionInput"))
        {
            var row = index34[source.Id];
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
            row.ValueInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueInputId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowCount"))
        {
            var row = index35[source.Id];
            row.Aggregation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregationId", index1);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowFilter"))
        {
            var row = index36[source.Id];
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Rowset"))
        {
            var row = index37[source.Id];
            row.Workspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WorkspaceId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetDefinition"))
        {
            var row = index38[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionReferenceId", index12);
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetDerivation"))
        {
            var row = index39[source.Id];
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetInput"))
        {
            var row = index40[source.Id];
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetRealization"))
        {
            var row = index41[source.Id];
            row.AnalyticalImplementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticalImplementationId", index3);
            row.Implementation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ImplementationId", index37);
            row.Specification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SpecificationId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectionCondition"))
        {
            var row = index42[source.Id];
            row.ConditionalSelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionalSelectionId", index9);
            row.ValueInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueInputId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SessionContextInput"))
        {
            var row = index43[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionReferenceId", index12);
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetConditionInput"))
        {
            var row = index44[source.Id];
            row.Column = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnId", index8);
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetMatch"))
        {
            var row = index45[source.Id];
            row.RowCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConditionId", index33);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueContribution"))
        {
            var row = index47[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
            row.ValueInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueInputId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDefinition"))
        {
            var row = index48[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionReferenceId", index12);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDerivation"))
        {
            var row = index49[source.Id];
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDerivationEvidence"))
        {
            var row = index50[source.Id];
            row.DefinitionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionReferenceId", index12);
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueDerivationLimitation"))
        {
            var row = index51[source.Id];
            row.ValueDerivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueDerivationId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueInput"))
        {
            var row = index52[source.Id];
            row.Derivation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DerivationId", index13);
            row.RowsetInput = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "RowsetInputId", index40);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WorkspaceRevision"))
        {
            var row = index54[source.Id];
            row.Workspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WorkspaceId", index53);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaLineage.MetaLineageModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaLineage"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ActionConditionList, row => row.Id, "ActionCondition");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AggregationList, row => row.Id, "Aggregation");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalyticalAttributeList, row => row.Id, "AnalyticalAttribute");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalyticalImplementationList, row => row.Id, "AnalyticalImplementation");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalyticalQueryResultList, row => row.Id, "AnalyticalQueryResult");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalyticalTableList, row => row.Id, "AnalyticalTable");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeRealizationList, row => row.Id, "AttributeRealization");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalculationList, row => row.Id, "Calculation");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnList, row => row.Id, "Column");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConditionalSelectionList, row => row.Id, "ConditionalSelection");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConversionList, row => row.Id, "Conversion");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeMeasureList, row => row.Id, "CubeMeasure");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DefinitionReferenceList, row => row.Id, "DefinitionReference");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DerivationList, row => row.Id, "Derivation");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DerivationEvidenceList, row => row.Id, "DerivationEvidence");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DerivationLimitationList, row => row.Id, "DerivationLimitation");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionList, row => row.Id, "Dimension");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionGranularityList, row => row.Id, "DimensionGranularity");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionInputList, row => row.Id, "DimensionInput");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionUsageList, row => row.Id, "DimensionUsage");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DirectCopyList, row => row.Id, "DirectCopy");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DuplicateEliminationList, row => row.Id, "DuplicateElimination");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FilterInputList, row => row.Id, "FilterInput");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GeneratedValueList, row => row.Id, "GeneratedValue");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupingKeyList, row => row.Id, "GroupingKey");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinConditionList, row => row.Id, "JoinCondition");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyMatchList, row => row.Id, "KeyMatch");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LookupList, row => row.Id, "Lookup");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureList, row => row.Id, "Measure");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureEvaluationList, row => row.Id, "MeasureEvaluation");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureGroupList, row => row.Id, "MeasureGroup");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureRealizationList, row => row.Id, "MeasureRealization");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationalTableList, row => row.Id, "RelationalTable");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowConditionList, row => row.Id, "RowCondition");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowConditionInputList, row => row.Id, "RowConditionInput");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowCountList, row => row.Id, "RowCount");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowFilterList, row => row.Id, "RowFilter");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetList, row => row.Id, "Rowset");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetDefinitionList, row => row.Id, "RowsetDefinition");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetDerivationList, row => row.Id, "RowsetDerivation");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetInputList, row => row.Id, "RowsetInput");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetRealizationList, row => row.Id, "RowsetRealization");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectionConditionList, row => row.Id, "SelectionCondition");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SessionContextInputList, row => row.Id, "SessionContextInput");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetConditionInputList, row => row.Id, "TargetConditionInput");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetMatchList, row => row.Id, "TargetMatch");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueList, row => row.Id, "Value");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueContributionList, row => row.Id, "ValueContribution");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueDefinitionList, row => row.Id, "ValueDefinition");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueDerivationList, row => row.Id, "ValueDerivation");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueDerivationEvidenceList, row => row.Id, "ValueDerivationEvidence");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueDerivationLimitationList, row => row.Id, "ValueDerivationLimitation");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueInputList, row => row.Id, "ValueInput");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WorkspaceList, row => row.Id, "Workspace");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WorkspaceRevisionList, row => row.Id, "WorkspaceRevision");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "ActionCondition.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            instance.GetOrCreateEntityRecords("ActionCondition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowsetInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowsetInput, row.RowsetInput.Id, index40, "Aggregation.RowsetInput");
                target.RelationshipIds.Add("RowsetInputId", row.RowsetInput.Id);
            }

            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "Aggregation.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("Aggregation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "AnalyticalAttribute.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index46, "AnalyticalAttribute.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("AnalyticalAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Implementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Implementation, row.Implementation.Id, index53, "AnalyticalImplementation.Implementation");
                target.RelationshipIds.Add("ImplementationId", row.Implementation.Id);
            }

            if (row.Specification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Specification, row.Specification.Id, index53, "AnalyticalImplementation.Specification");
                target.RelationshipIds.Add("SpecificationId", row.Specification.Id);
            }

            instance.GetOrCreateEntityRecords("AnalyticalImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "AnalyticalQueryResult.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("AnalyticalQueryResult").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "AnalyticalTable.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("AnalyticalTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalyticalImplementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticalImplementation, row.AnalyticalImplementation.Id, index3, "AttributeRealization.AnalyticalImplementation");
                target.RelationshipIds.Add("AnalyticalImplementationId", row.AnalyticalImplementation.Id);
            }

            if (row.Implementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Implementation, row.Implementation.Id, index2, "AttributeRealization.Implementation");
                target.RelationshipIds.Add("ImplementationId", row.Implementation.Id);
            }

            if (row.Specification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Specification, row.Specification.Id, index2, "AttributeRealization.Specification");
                target.RelationshipIds.Add("SpecificationId", row.Specification.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeRealization").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "Calculation.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("Calculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "Column.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index46, "Column.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("Column").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "ConditionalSelection.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("ConditionalSelection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "Conversion.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("Conversion").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureGroup, row.MeasureGroup.Id, index30, "CubeMeasure.MeasureGroup");
                target.RelationshipIds.Add("MeasureGroupId", row.MeasureGroup.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index28, "CubeMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("CubeMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.EntityName is not null)
                target.Values.Add("EntityName", row.EntityName);
            if (row.RecordId is not null)
                target.Values.Add("RecordId", row.RecordId);
            if (row.WorkspaceRevision is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WorkspaceRevision, row.WorkspaceRevision.Id, index54, "DefinitionReference.WorkspaceRevision");
                target.RelationshipIds.Add("WorkspaceRevisionId", row.WorkspaceRevision.Id);
            }

            instance.GetOrCreateEntityRecords("DefinitionReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Workspace is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Workspace, row.Workspace.Id, index53, "Derivation.Workspace");
                target.RelationshipIds.Add("WorkspaceId", row.Workspace.Id);
            }

            instance.GetOrCreateEntityRecords("Derivation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "DerivationEvidence.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "DerivationEvidence.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            instance.GetOrCreateEntityRecords("DerivationEvidence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Explanation is not null)
                target.Values.Add("Explanation", row.Explanation);
            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "DerivationLimitation.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            instance.GetOrCreateEntityRecords("DerivationLimitation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "Dimension.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("Dimension").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalyticalAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticalAttribute, row.AnalyticalAttribute.Id, index2, "DimensionGranularity.AnalyticalAttribute");
                target.RelationshipIds.Add("AnalyticalAttributeId", row.AnalyticalAttribute.Id);
            }

            if (row.DimensionUsage is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DimensionUsage, row.DimensionUsage.Id, index19, "DimensionGranularity.DimensionUsage");
                target.RelationshipIds.Add("DimensionUsageId", row.DimensionUsage.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionGranularity").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DimensionUsage is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DimensionUsage, row.DimensionUsage.Id, index19, "DimensionInput.DimensionUsage");
                target.RelationshipIds.Add("DimensionUsageId", row.DimensionUsage.Id);
            }

            if (row.MeasureEvaluation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureEvaluation, row.MeasureEvaluation.Id, index29, "DimensionInput.MeasureEvaluation");
                target.RelationshipIds.Add("MeasureEvaluationId", row.MeasureEvaluation.Id);
            }

            if (row.RowsetInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowsetInput, row.RowsetInput.Id, index40, "DimensionInput.RowsetInput");
                target.RelationshipIds.Add("RowsetInputId", row.RowsetInput.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleName is not null)
                target.Values.Add("RoleName", row.RoleName);
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "DimensionUsage.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.Dimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Dimension, row.Dimension.Id, index16, "DimensionUsage.Dimension");
                target.RelationshipIds.Add("DimensionId", row.Dimension.Id);
            }

            if (row.MeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureGroup, row.MeasureGroup.Id, index30, "DimensionUsage.MeasureGroup");
                target.RelationshipIds.Add("MeasureGroupId", row.MeasureGroup.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionUsage").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "DirectCopy.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("DirectCopy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "DuplicateElimination.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            instance.GetOrCreateEntityRecords("DuplicateElimination").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueInput, row.ValueInput.Id, index52, "FilterInput.ValueInput");
                target.RelationshipIds.Add("ValueInputId", row.ValueInput.Id);
            }

            instance.GetOrCreateEntityRecords("FilterInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "GeneratedValue.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("GeneratedValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueInput, row.ValueInput.Id, index52, "GroupingKey.ValueInput");
                target.RelationshipIds.Add("ValueInputId", row.ValueInput.Id);
            }

            instance.GetOrCreateEntityRecords("GroupingKey").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "JoinCondition.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            instance.GetOrCreateEntityRecords("JoinCondition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Left is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Left, row.Left.Id, index52, "KeyMatch.Left");
                target.RelationshipIds.Add("LeftId", row.Left.Id);
            }

            if (row.Right is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Right, row.Right.Id, index52, "KeyMatch.Right");
                target.RelationshipIds.Add("RightId", row.Right.Id);
            }

            instance.GetOrCreateEntityRecords("KeyMatch").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "Lookup.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("Lookup").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index46, "Measure.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            if (row.Workspace is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Workspace, row.Workspace.Id, index53, "Measure.Workspace");
                target.RelationshipIds.Add("WorkspaceId", row.Workspace.Id);
            }

            instance.GetOrCreateEntityRecords("Measure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "MeasureEvaluation.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureEvaluation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "MeasureGroup.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureGroup").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalyticalImplementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticalImplementation, row.AnalyticalImplementation.Id, index3, "MeasureRealization.AnalyticalImplementation");
                target.RelationshipIds.Add("AnalyticalImplementationId", row.AnalyticalImplementation.Id);
            }

            if (row.Implementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Implementation, row.Implementation.Id, index28, "MeasureRealization.Implementation");
                target.RelationshipIds.Add("ImplementationId", row.Implementation.Id);
            }

            if (row.Specification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Specification, row.Specification.Id, index28, "MeasureRealization.Specification");
                target.RelationshipIds.Add("SpecificationId", row.Specification.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureRealization").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "RelationalTable.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("RelationalTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "RowCondition.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "RowCondition.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            instance.GetOrCreateEntityRecords("RowCondition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "RowConditionInput.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            if (row.ValueInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueInput, row.ValueInput.Id, index52, "RowConditionInput.ValueInput");
                target.RelationshipIds.Add("ValueInputId", row.ValueInput.Id);
            }

            instance.GetOrCreateEntityRecords("RowConditionInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Aggregation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Aggregation, row.Aggregation.Id, index1, "RowCount.Aggregation");
                target.RelationshipIds.Add("AggregationId", row.Aggregation.Id);
            }

            instance.GetOrCreateEntityRecords("RowCount").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "RowFilter.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            instance.GetOrCreateEntityRecords("RowFilter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Workspace is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Workspace, row.Workspace.Id, index53, "Rowset.Workspace");
                target.RelationshipIds.Add("WorkspaceId", row.Workspace.Id);
            }

            instance.GetOrCreateEntityRecords("Rowset").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "RowsetDefinition.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "RowsetDefinition.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("RowsetDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "RowsetDerivation.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "RowsetDerivation.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("RowsetDerivation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Alias is not null)
                target.Values.Add("Alias", row.Alias);
            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "RowsetInput.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index37, "RowsetInput.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("RowsetInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalyticalImplementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticalImplementation, row.AnalyticalImplementation.Id, index3, "RowsetRealization.AnalyticalImplementation");
                target.RelationshipIds.Add("AnalyticalImplementationId", row.AnalyticalImplementation.Id);
            }

            if (row.Implementation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Implementation, row.Implementation.Id, index37, "RowsetRealization.Implementation");
                target.RelationshipIds.Add("ImplementationId", row.Implementation.Id);
            }

            if (row.Specification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Specification, row.Specification.Id, index37, "RowsetRealization.Specification");
                target.RelationshipIds.Add("SpecificationId", row.Specification.Id);
            }

            instance.GetOrCreateEntityRecords("RowsetRealization").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConditionalSelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionalSelection, row.ConditionalSelection.Id, index9, "SelectionCondition.ConditionalSelection");
                target.RelationshipIds.Add("ConditionalSelectionId", row.ConditionalSelection.Id);
            }

            if (row.ValueInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueInput, row.ValueInput.Id, index52, "SelectionCondition.ValueInput");
                target.RelationshipIds.Add("ValueInputId", row.ValueInput.Id);
            }

            instance.GetOrCreateEntityRecords("SelectionCondition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Key is not null)
                target.Values.Add("Key", row.Key);
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "SessionContextInput.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "SessionContextInput.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("SessionContextInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Column is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Column, row.Column.Id, index8, "TargetConditionInput.Column");
                target.RelationshipIds.Add("ColumnId", row.Column.Id);
            }

            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "TargetConditionInput.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            instance.GetOrCreateEntityRecords("TargetConditionInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RowCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowCondition, row.RowCondition.Id, index33, "TargetMatch.RowCondition");
                target.RelationshipIds.Add("RowConditionId", row.RowCondition.Id);
            }

            instance.GetOrCreateEntityRecords("TargetMatch").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("Value").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "ValueContribution.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            if (row.ValueInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueInput, row.ValueInput.Id, index52, "ValueContribution.ValueInput");
                target.RelationshipIds.Add("ValueInputId", row.ValueInput.Id);
            }

            instance.GetOrCreateEntityRecords("ValueContribution").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "ValueDefinition.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index46, "ValueDefinition.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("ValueDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "ValueDerivation.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index46, "ValueDerivation.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("ValueDerivation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefinitionReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefinitionReference, row.DefinitionReference.Id, index12, "ValueDerivationEvidence.DefinitionReference");
                target.RelationshipIds.Add("DefinitionReferenceId", row.DefinitionReference.Id);
            }

            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "ValueDerivationEvidence.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("ValueDerivationEvidence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Explanation is not null)
                target.Values.Add("Explanation", row.Explanation);
            if (row.ValueDerivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueDerivation, row.ValueDerivation.Id, index49, "ValueDerivationLimitation.ValueDerivation");
                target.RelationshipIds.Add("ValueDerivationId", row.ValueDerivation.Id);
            }

            instance.GetOrCreateEntityRecords("ValueDerivationLimitation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Derivation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Derivation, row.Derivation.Id, index13, "ValueInput.Derivation");
                target.RelationshipIds.Add("DerivationId", row.Derivation.Id);
            }

            if (row.RowsetInput is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowsetInput, row.RowsetInput.Id, index40, "ValueInput.RowsetInput");
                target.RelationshipIds.Add("RowsetInputId", row.RowsetInput.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index46, "ValueInput.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("ValueInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelName is not null)
                target.Values.Add("ModelName", row.ModelName);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("Workspace").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Location is not null)
                target.Values.Add("Location", row.Location);
            if (row.Revision is not null)
                target.Values.Add("Revision", row.Revision);
            if (row.Workspace is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Workspace, row.Workspace.Id, index53, "WorkspaceRevision.Workspace");
                target.RelationshipIds.Add("WorkspaceId", row.Workspace.Id);
            }

            instance.GetOrCreateEntityRecords("WorkspaceRevision").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}