#nullable enable
using System;
using System.Collections.Generic;

namespace MetaLineage;

public sealed partial class ActionCondition
{
    public string Id { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
}

public sealed partial class Aggregation
{
    public string Id { get; set; } = null!;
    public RowsetInput RowsetInput { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class AnalyticalAttribute
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public Value Value { get; set; } = null!;
}

public sealed partial class AnalyticalImplementation
{
    public string Id { get; set; } = null!;
    public Workspace Implementation { get; set; } = null!;
    public Workspace Specification { get; set; } = null!;
}

public sealed partial class AnalyticalQueryResult
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class AnalyticalTable
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class AttributeRealization
{
    public string Id { get; set; } = null!;
    public AnalyticalImplementation AnalyticalImplementation { get; set; } = null!;
    public AnalyticalAttribute Implementation { get; set; } = null!;
    public AnalyticalAttribute Specification { get; set; } = null!;
}

public sealed partial class Calculation
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class Column
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
    public Value Value { get; set; } = null!;
}

public sealed partial class ConditionalSelection
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class Conversion
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class CubeMeasure
{
    public string Id { get; set; } = null!;
    public MeasureGroup MeasureGroup { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class DefinitionReference
{
    public string Id { get; set; } = null!;
    public string EntityName { get; set; } = null!;
    public string RecordId { get; set; } = null!;
    public WorkspaceRevision WorkspaceRevision { get; set; } = null!;
}

public sealed partial class Derivation
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class DerivationEvidence
{
    public string Id { get; set; } = null!;
    public DefinitionReference DefinitionReference { get; set; } = null!;
    public Derivation Derivation { get; set; } = null!;
}

public sealed partial class DerivationLimitation
{
    public string Id { get; set; } = null!;
    public string Explanation { get; set; } = null!;
    public Derivation Derivation { get; set; } = null!;
}

public sealed partial class Dimension
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class DimensionGranularity
{
    public string Id { get; set; } = null!;
    public AnalyticalAttribute AnalyticalAttribute { get; set; } = null!;
    public DimensionUsage DimensionUsage { get; set; } = null!;
}

public sealed partial class DimensionInput
{
    public string Id { get; set; } = null!;
    public DimensionUsage DimensionUsage { get; set; } = null!;
    public MeasureEvaluation MeasureEvaluation { get; set; } = null!;
    public RowsetInput RowsetInput { get; set; } = null!;
}

public sealed partial class DimensionUsage
{
    public string Id { get; set; } = null!;
    public string? RoleName { get; set; }
    public DefinitionReference? DefinitionReference { get; set; }
    public Dimension Dimension { get; set; } = null!;
    public MeasureGroup MeasureGroup { get; set; } = null!;
}

public sealed partial class DirectCopy
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class DuplicateElimination
{
    public string Id { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
}

public sealed partial class FilterInput
{
    public string Id { get; set; } = null!;
    public ValueInput ValueInput { get; set; } = null!;
}

public sealed partial class GeneratedValue
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class GroupingKey
{
    public string Id { get; set; } = null!;
    public ValueInput ValueInput { get; set; } = null!;
}

public sealed partial class JoinCondition
{
    public string Id { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
}

public sealed partial class KeyMatch
{
    public string Id { get; set; } = null!;
    public ValueInput Left { get; set; } = null!;
    public ValueInput Right { get; set; } = null!;
}

public sealed partial class Lookup
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class Measure
{
    public string Id { get; set; } = null!;
    public Value Value { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class MeasureEvaluation
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class MeasureGroup
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class MeasureRealization
{
    public string Id { get; set; } = null!;
    public AnalyticalImplementation AnalyticalImplementation { get; set; } = null!;
    public Measure Implementation { get; set; } = null!;
    public Measure Specification { get; set; } = null!;
}

public sealed partial class RelationalTable
{
    public string Id { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class RowCondition
{
    public string Id { get; set; } = null!;
    public DefinitionReference DefinitionReference { get; set; } = null!;
    public Derivation Derivation { get; set; } = null!;
}

public sealed partial class RowConditionInput
{
    public string Id { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
    public ValueInput ValueInput { get; set; } = null!;
}

public sealed partial class RowCount
{
    public string Id { get; set; } = null!;
    public Aggregation Aggregation { get; set; } = null!;
}

public sealed partial class RowFilter
{
    public string Id { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
}

public sealed partial class Rowset
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class RowsetDefinition
{
    public string Id { get; set; } = null!;
    public DefinitionReference DefinitionReference { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class RowsetDerivation
{
    public string Id { get; set; } = null!;
    public Derivation Derivation { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class RowsetInput
{
    public string Id { get; set; } = null!;
    public string? Alias { get; set; }
    public Derivation Derivation { get; set; } = null!;
    public Rowset Rowset { get; set; } = null!;
}

public sealed partial class RowsetRealization
{
    public string Id { get; set; } = null!;
    public AnalyticalImplementation AnalyticalImplementation { get; set; } = null!;
    public Rowset Implementation { get; set; } = null!;
    public Rowset Specification { get; set; } = null!;
}

public sealed partial class SelectionCondition
{
    public string Id { get; set; } = null!;
    public ConditionalSelection ConditionalSelection { get; set; } = null!;
    public ValueInput ValueInput { get; set; } = null!;
}

public sealed partial class SessionContextInput
{
    public string Id { get; set; } = null!;
    public string Key { get; set; } = null!;
    public DefinitionReference DefinitionReference { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class TargetConditionInput
{
    public string Id { get; set; } = null!;
    public Column Column { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
}

public sealed partial class TargetMatch
{
    public string Id { get; set; } = null!;
    public RowCondition RowCondition { get; set; } = null!;
}

public sealed partial class Value
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class ValueContribution
{
    public string Id { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
    public ValueInput ValueInput { get; set; } = null!;
}

public sealed partial class ValueDefinition
{
    public string Id { get; set; } = null!;
    public DefinitionReference DefinitionReference { get; set; } = null!;
    public Value Value { get; set; } = null!;
}

public sealed partial class ValueDerivation
{
    public string Id { get; set; } = null!;
    public Derivation Derivation { get; set; } = null!;
    public Value Value { get; set; } = null!;
}

public sealed partial class ValueDerivationEvidence
{
    public string Id { get; set; } = null!;
    public DefinitionReference DefinitionReference { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class ValueDerivationLimitation
{
    public string Id { get; set; } = null!;
    public string Explanation { get; set; } = null!;
    public ValueDerivation ValueDerivation { get; set; } = null!;
}

public sealed partial class ValueInput
{
    public string Id { get; set; } = null!;
    public Derivation Derivation { get; set; } = null!;
    public RowsetInput? RowsetInput { get; set; }
    public Value Value { get; set; } = null!;
}

public sealed partial class Workspace
{
    public string Id { get; set; } = null!;
    public string ModelName { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class WorkspaceRevision
{
    public string Id { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string Revision { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class MetaLineageModel
{
    public static MetaLineageModel CreateEmpty() => new();

    public List<ActionCondition> ActionConditionList { get; set; } = new();
    public RecordCollection<ActionCondition> ActionConditions => new(this, static model => model.ActionConditionList, static record => record.Id);

    public List<Aggregation> AggregationList { get; set; } = new();
    public RecordCollection<Aggregation> Aggregations => new(this, static model => model.AggregationList, static record => record.Id);

    public List<AnalyticalAttribute> AnalyticalAttributeList { get; set; } = new();
    public RecordCollection<AnalyticalAttribute> AnalyticalAttributes => new(this, static model => model.AnalyticalAttributeList, static record => record.Id);

    public List<AnalyticalImplementation> AnalyticalImplementationList { get; set; } = new();
    public RecordCollection<AnalyticalImplementation> AnalyticalImplementations => new(this, static model => model.AnalyticalImplementationList, static record => record.Id);

    public List<AnalyticalQueryResult> AnalyticalQueryResultList { get; set; } = new();
    public RecordCollection<AnalyticalQueryResult> AnalyticalQueryResults => new(this, static model => model.AnalyticalQueryResultList, static record => record.Id);

    public List<AnalyticalTable> AnalyticalTableList { get; set; } = new();
    public RecordCollection<AnalyticalTable> AnalyticalTables => new(this, static model => model.AnalyticalTableList, static record => record.Id);

    public List<AttributeRealization> AttributeRealizationList { get; set; } = new();
    public RecordCollection<AttributeRealization> AttributeRealizations => new(this, static model => model.AttributeRealizationList, static record => record.Id);

    public List<Calculation> CalculationList { get; set; } = new();
    public RecordCollection<Calculation> Calculations => new(this, static model => model.CalculationList, static record => record.Id);

    public List<Column> ColumnList { get; set; } = new();
    public RecordCollection<Column> Columns => new(this, static model => model.ColumnList, static record => record.Id);

    public List<ConditionalSelection> ConditionalSelectionList { get; set; } = new();
    public RecordCollection<ConditionalSelection> ConditionalSelections => new(this, static model => model.ConditionalSelectionList, static record => record.Id);

    public List<Conversion> ConversionList { get; set; } = new();
    public RecordCollection<Conversion> Conversions => new(this, static model => model.ConversionList, static record => record.Id);

    public List<CubeMeasure> CubeMeasureList { get; set; } = new();
    public RecordCollection<CubeMeasure> CubeMeasures => new(this, static model => model.CubeMeasureList, static record => record.Id);

    public List<DefinitionReference> DefinitionReferenceList { get; set; } = new();
    public RecordCollection<DefinitionReference> DefinitionReferences => new(this, static model => model.DefinitionReferenceList, static record => record.Id);

    public List<Derivation> DerivationList { get; set; } = new();
    public RecordCollection<Derivation> Derivations => new(this, static model => model.DerivationList, static record => record.Id);

    public List<DerivationEvidence> DerivationEvidenceList { get; set; } = new();
    public RecordCollection<DerivationEvidence> DerivationEvidences => new(this, static model => model.DerivationEvidenceList, static record => record.Id);

    public List<DerivationLimitation> DerivationLimitationList { get; set; } = new();
    public RecordCollection<DerivationLimitation> DerivationLimitations => new(this, static model => model.DerivationLimitationList, static record => record.Id);

    public List<Dimension> DimensionList { get; set; } = new();
    public RecordCollection<Dimension> Dimensions => new(this, static model => model.DimensionList, static record => record.Id);

    public List<DimensionGranularity> DimensionGranularityList { get; set; } = new();
    public RecordCollection<DimensionGranularity> DimensionGranularitys => new(this, static model => model.DimensionGranularityList, static record => record.Id);

    public List<DimensionInput> DimensionInputList { get; set; } = new();
    public RecordCollection<DimensionInput> DimensionInputs => new(this, static model => model.DimensionInputList, static record => record.Id);

    public List<DimensionUsage> DimensionUsageList { get; set; } = new();
    public RecordCollection<DimensionUsage> DimensionUsages => new(this, static model => model.DimensionUsageList, static record => record.Id);

    public List<DirectCopy> DirectCopyList { get; set; } = new();
    public RecordCollection<DirectCopy> DirectCopys => new(this, static model => model.DirectCopyList, static record => record.Id);

    public List<DuplicateElimination> DuplicateEliminationList { get; set; } = new();
    public RecordCollection<DuplicateElimination> DuplicateEliminations => new(this, static model => model.DuplicateEliminationList, static record => record.Id);

    public List<FilterInput> FilterInputList { get; set; } = new();
    public RecordCollection<FilterInput> FilterInputs => new(this, static model => model.FilterInputList, static record => record.Id);

    public List<GeneratedValue> GeneratedValueList { get; set; } = new();
    public RecordCollection<GeneratedValue> GeneratedValues => new(this, static model => model.GeneratedValueList, static record => record.Id);

    public List<GroupingKey> GroupingKeyList { get; set; } = new();
    public RecordCollection<GroupingKey> GroupingKeys => new(this, static model => model.GroupingKeyList, static record => record.Id);

    public List<JoinCondition> JoinConditionList { get; set; } = new();
    public RecordCollection<JoinCondition> JoinConditions => new(this, static model => model.JoinConditionList, static record => record.Id);

    public List<KeyMatch> KeyMatchList { get; set; } = new();
    public RecordCollection<KeyMatch> KeyMatchs => new(this, static model => model.KeyMatchList, static record => record.Id);

    public List<Lookup> LookupList { get; set; } = new();
    public RecordCollection<Lookup> Lookups => new(this, static model => model.LookupList, static record => record.Id);

    public List<Measure> MeasureList { get; set; } = new();
    public RecordCollection<Measure> Measures => new(this, static model => model.MeasureList, static record => record.Id);

    public List<MeasureEvaluation> MeasureEvaluationList { get; set; } = new();
    public RecordCollection<MeasureEvaluation> MeasureEvaluations => new(this, static model => model.MeasureEvaluationList, static record => record.Id);

    public List<MeasureGroup> MeasureGroupList { get; set; } = new();
    public RecordCollection<MeasureGroup> MeasureGroups => new(this, static model => model.MeasureGroupList, static record => record.Id);

    public List<MeasureRealization> MeasureRealizationList { get; set; } = new();
    public RecordCollection<MeasureRealization> MeasureRealizations => new(this, static model => model.MeasureRealizationList, static record => record.Id);

    public List<RelationalTable> RelationalTableList { get; set; } = new();
    public RecordCollection<RelationalTable> RelationalTables => new(this, static model => model.RelationalTableList, static record => record.Id);

    public List<RowCondition> RowConditionList { get; set; } = new();
    public RecordCollection<RowCondition> RowConditions => new(this, static model => model.RowConditionList, static record => record.Id);

    public List<RowConditionInput> RowConditionInputList { get; set; } = new();
    public RecordCollection<RowConditionInput> RowConditionInputs => new(this, static model => model.RowConditionInputList, static record => record.Id);

    public List<RowCount> RowCountList { get; set; } = new();
    public RecordCollection<RowCount> RowCounts => new(this, static model => model.RowCountList, static record => record.Id);

    public List<RowFilter> RowFilterList { get; set; } = new();
    public RecordCollection<RowFilter> RowFilters => new(this, static model => model.RowFilterList, static record => record.Id);

    public List<Rowset> RowsetList { get; set; } = new();
    public RecordCollection<Rowset> Rowsets => new(this, static model => model.RowsetList, static record => record.Id);

    public List<RowsetDefinition> RowsetDefinitionList { get; set; } = new();
    public RecordCollection<RowsetDefinition> RowsetDefinitions => new(this, static model => model.RowsetDefinitionList, static record => record.Id);

    public List<RowsetDerivation> RowsetDerivationList { get; set; } = new();
    public RecordCollection<RowsetDerivation> RowsetDerivations => new(this, static model => model.RowsetDerivationList, static record => record.Id);

    public List<RowsetInput> RowsetInputList { get; set; } = new();
    public RecordCollection<RowsetInput> RowsetInputs => new(this, static model => model.RowsetInputList, static record => record.Id);

    public List<RowsetRealization> RowsetRealizationList { get; set; } = new();
    public RecordCollection<RowsetRealization> RowsetRealizations => new(this, static model => model.RowsetRealizationList, static record => record.Id);

    public List<SelectionCondition> SelectionConditionList { get; set; } = new();
    public RecordCollection<SelectionCondition> SelectionConditions => new(this, static model => model.SelectionConditionList, static record => record.Id);

    public List<SessionContextInput> SessionContextInputList { get; set; } = new();
    public RecordCollection<SessionContextInput> SessionContextInputs => new(this, static model => model.SessionContextInputList, static record => record.Id);

    public List<TargetConditionInput> TargetConditionInputList { get; set; } = new();
    public RecordCollection<TargetConditionInput> TargetConditionInputs => new(this, static model => model.TargetConditionInputList, static record => record.Id);

    public List<TargetMatch> TargetMatchList { get; set; } = new();
    public RecordCollection<TargetMatch> TargetMatches => new(this, static model => model.TargetMatchList, static record => record.Id);

    public List<Value> ValueList { get; set; } = new();
    public RecordCollection<Value> Values => new(this, static model => model.ValueList, static record => record.Id);

    public List<ValueContribution> ValueContributionList { get; set; } = new();
    public RecordCollection<ValueContribution> ValueContributions => new(this, static model => model.ValueContributionList, static record => record.Id);

    public List<ValueDefinition> ValueDefinitionList { get; set; } = new();
    public RecordCollection<ValueDefinition> ValueDefinitions => new(this, static model => model.ValueDefinitionList, static record => record.Id);

    public List<ValueDerivation> ValueDerivationList { get; set; } = new();
    public RecordCollection<ValueDerivation> ValueDerivations => new(this, static model => model.ValueDerivationList, static record => record.Id);

    public List<ValueDerivationEvidence> ValueDerivationEvidenceList { get; set; } = new();
    public RecordCollection<ValueDerivationEvidence> ValueDerivationEvidences => new(this, static model => model.ValueDerivationEvidenceList, static record => record.Id);

    public List<ValueDerivationLimitation> ValueDerivationLimitationList { get; set; } = new();
    public RecordCollection<ValueDerivationLimitation> ValueDerivationLimitations => new(this, static model => model.ValueDerivationLimitationList, static record => record.Id);

    public List<ValueInput> ValueInputList { get; set; } = new();
    public RecordCollection<ValueInput> ValueInputs => new(this, static model => model.ValueInputList, static record => record.Id);

    public List<Workspace> WorkspaceList { get; set; } = new();
    public RecordCollection<Workspace> Workspaces => new(this, static model => model.WorkspaceList, static record => record.Id);

    public List<WorkspaceRevision> WorkspaceRevisionList { get; set; } = new();
    public RecordCollection<WorkspaceRevision> WorkspaceRevisions => new(this, static model => model.WorkspaceRevisionList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaLineageModel model,
        global::System.Func<MetaLineageModel, List<T>> getRecords,
        global::System.Func<T, string> getId) : IReadOnlyList<T>
    {
        private List<T> Records => getRecords(model);

        public int Count => Records.Count;
        public T this[int index] => Records[index];
        public T this[string id]
        {
            get
            {
                foreach (var record in Records)
                {
                    if (global::System.StringComparer.Ordinal.Equals(getId(record), id))
                        return record;
                }

                throw new KeyNotFoundException($"Record '{id}' was not found.");
            }
        }

        public void Add(T record) => Records.Add(record);
        public IEnumerator<T> GetEnumerator() => Records.GetEnumerator();
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() =>
            GetEnumerator();
    }
}

public static partial class MetaLineageInstance
{
    public static MetaLineageModel Create()
    {
        var model = MetaLineageModel.CreateEmpty();

        return model;
    }
}
