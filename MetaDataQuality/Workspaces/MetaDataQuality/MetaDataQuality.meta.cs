#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDataQuality;

public sealed partial class RowReduction
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptTransformScriptId { get; set; } = null!;
    public string TransformScriptName { get; set; } = null!;
    public string MetaTransformScriptQuerySpecificationId { get; set; } = null!;
    public string InputName { get; set; } = null!;
    public string PopulationQuerySql { get; set; } = null!;
    public string? WithClauseSql { get; set; }
}

public sealed partial class ForcedUniqueness
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public RowReduction RowReduction { get; set; } = null!;
}

public sealed partial class NonDeterministicRowSelection
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public RowReduction RowReduction { get; set; } = null!;
}

public sealed partial class ConflictingDiscardedValues
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public RowReduction RowReduction { get; set; } = null!;
}

public sealed partial class RankedRowReduction
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptFunctionCallId { get; set; } = null!;
    public RowReduction RowReduction { get; set; } = null!;
}

public sealed partial class CorrelatedTopRowReduction
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptTopRowFilterId { get; set; } = null!;
    public RowReduction RowReduction { get; set; } = null!;
}

public sealed partial class GroupedExtremaReduction
{
    public string Id { get; set; } = null!;
    public string MetaTransformScriptGroupByClauseId { get; set; } = null!;
    public RowReduction RowReduction { get; set; } = null!;
}

public sealed partial class BindingAssessmentSource
{
    public string Id { get; set; } = null!;
    public string? BindingAnalysisId { get; set; }
    public string Workspace { get; set; } = null!;
}

public sealed partial class CompleteOccurrenceFilterScope
{
    public string Id { get; set; } = null!;
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class CorpusColumnEquivalence
{
    public string Id { get; set; } = null!;
    public string CanonicalSideAColumnName { get; set; } = null!;
    public string CanonicalSideBColumnName { get; set; } = null!;
    public string CanonicalUndirectedSignature { get; set; } = null!;
    public string OccurrenceCount { get; set; } = null!;
    public string TransformCount { get; set; } = null!;
}

public sealed partial class CorpusColumnEquivalenceOccurrenceLink
{
    public string Id { get; set; } = null!;
    public CorpusColumnEquivalence CorpusColumnEquivalence { get; set; } = null!;
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class CorpusRelationship
{
    public string Id { get; set; } = null!;
    public string CanonicalSideAObjectName { get; set; } = null!;
    public string CanonicalSideBObjectName { get; set; } = null!;
    public string CanonicalUndirectedSignature { get; set; } = null!;
    public string OccurrenceCount { get; set; } = null!;
    public string TransformCount { get; set; } = null!;
}

public sealed partial class CorpusRelationshipPattern
{
    public string Id { get; set; } = null!;
    public string CanonicalKeyPartSetSignature { get; set; } = null!;
    public string IsDominant { get; set; } = null!;
    public string KeyPartCount { get; set; } = null!;
    public string OccurrenceCount { get; set; } = null!;
    public string OccurrenceRatio { get; set; } = null!;
    public string RepresentativeDirectionalSignature { get; set; } = null!;
    public string TransformCount { get; set; } = null!;
    public CorpusRelationship CorpusRelationship { get; set; } = null!;
}

public sealed partial class CorpusRelationshipPatternOccurrenceLink
{
    public string Id { get; set; } = null!;
    public CorpusRelationshipPattern CorpusRelationshipPattern { get; set; } = null!;
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class DataQualityCandidate
{
    public string Id { get; set; } = null!;
    public string? Assumptions { get; set; }
    public string Name { get; set; } = null!;
    public string? NonExecutableReason { get; set; }
    public string? Rationale { get; set; }
    public string? SqlTemplate { get; set; }
}

public sealed partial class DataQualityCandidateEvidence
{
    public string Id { get; set; } = null!;
    public string ConfidenceBand { get; set; } = null!;
    public string ConfidenceReason { get; set; } = null!;
    public string ConsensusRatio { get; set; } = null!;
    public string DistinctRelationshipPatternCount { get; set; } = null!;
    public string DistinctSourceObjectCount { get; set; } = null!;
    public string DistinctSourceTransformCount { get; set; } = null!;
    public string DistinctTransformCount { get; set; } = null!;
    public string EffectiveTransformCount { get; set; } = null!;
    public string EvidenceDiversitySummary { get; set; } = null!;
    public string EvidenceQuality { get; set; } = null!;
    public string EvidenceType { get; set; } = null!;
    public string Explanation { get; set; } = null!;
    public string OccurrenceCount { get; set; } = null!;
    public string OutlierRatio { get; set; } = null!;
    public string TransformCount { get; set; } = null!;
    public CorpusRelationship CorpusRelationship { get; set; } = null!;
    public CorpusRelationshipPattern? CorpusRelationshipPattern { get; set; }
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class DataQualityCandidateJoinPatternLink
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public JoinPattern JoinPattern { get; set; } = null!;
}

public sealed partial class FilterPredicateObservation
{
    public string Id { get; set; } = null!;
    public string BaseObjectName { get; set; } = null!;
    public string PredicateDisplay { get; set; } = null!;
    public string PredicateSignature { get; set; } = null!;
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class GenerationExclusion
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class ImpliedForeignKeyMissingReference
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
}

public sealed partial class ImpliedJoinFanoutRisk
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
}

public sealed partial class ImpliedOutputDuplicateRisk
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
}

public sealed partial class ImpliedUniqueKeyViolation
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
}

public sealed partial class IncompleteCompositeJoin
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
    public CorpusRelationshipPattern OutlierPattern { get; set; } = null!;
}

public sealed partial class InnerJoinAgainstUsuallyOptionalRelationship
{
    public string Id { get; set; } = null!;
    public CorpusRelationshipPattern CorpusRelationshipPattern { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class JoinMultiplicityExplosion
{
    public string Id { get; set; } = null!;
    public string EqualityPredicateCount { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class JoinOrphan
{
    public string Id { get; set; } = null!;
    public string EqualityPredicateCount { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class JoinOutlier
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class JoinPattern
{
    public string Id { get; set; } = null!;
    public string CanonicalSignature { get; set; } = null!;
    public string ContainsEqualityPredicate { get; set; } = null!;
    public string EqualityPredicateCount { get; set; } = null!;
    public string? QualifiedJoinType { get; set; }
    public string? UnsupportedReason { get; set; }
}

public sealed partial class JoinPatternKeyPart
{
    public string Id { get; set; } = null!;
    public string BooleanComparisonExpressionId { get; set; } = null!;
    public string? FirstExpressionDisplay { get; set; }
    public string FirstExpressionId { get; set; } = null!;
    public string? FirstJoinInputColumnName { get; set; }
    public string? FirstJoinInputObjectName { get; set; }
    public string Ordinal { get; set; } = null!;
    public string? SecondExpressionDisplay { get; set; }
    public string SecondExpressionId { get; set; } = null!;
    public string? SecondJoinInputColumnName { get; set; }
    public string? SecondJoinInputObjectName { get; set; }
    public JoinPattern JoinPattern { get; set; } = null!;
}

public sealed partial class JoinPatternKeyPartInputObjectIdentifierPart
{
    public string Id { get; set; } = null!;
    public string InputSide { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string Value { get; set; } = null!;
    public JoinPatternKeyPart JoinPatternKeyPart { get; set; } = null!;
}

public sealed partial class JoinPatternOccurrence
{
    public string Id { get; set; } = null!;
    public string? CteId { get; set; }
    public string? CteName { get; set; }
    public string? FirstTableReferenceId { get; set; }
    public string JoinTableReferenceId { get; set; } = null!;
    public string QualifiedJoinId { get; set; } = null!;
    public string QueryExpressionId { get; set; } = null!;
    public string QuerySpecificationId { get; set; } = null!;
    public string? ScopePath { get; set; }
    public string? SearchConditionBooleanExpressionId { get; set; }
    public string? SecondTableReferenceId { get; set; }
    public string TransformScriptId { get; set; } = null!;
    public string TransformScriptName { get; set; } = null!;
    public JoinPattern JoinPattern { get; set; } = null!;
}

public sealed partial class JoinPatternOccurrenceBaseTable
{
    public string Id { get; set; } = null!;
    public string BaseNamedTableReferenceId { get; set; } = null!;
    public string BaseObjectName { get; set; } = null!;
    public string BaseSchemaObjectNameId { get; set; } = null!;
    public string BaseTableReferenceId { get; set; } = null!;
    public string JoinInputTableReferenceId { get; set; } = null!;
    public string ResolutionDepth { get; set; } = null!;
    public string? ResolutionPath { get; set; }
    public string? ResolvedInCteId { get; set; }
    public string? ResolvedInCteName { get; set; }
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class JoinPatternOccurrenceSignal
{
    public string Id { get; set; } = null!;
    public string? Explanation { get; set; }
    public string SignalKind { get; set; } = null!;
    public string SourceCandidateKind { get; set; } = null!;
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class LeftJoinAgainstUsuallyMandatoryRelationship
{
    public string Id { get; set; } = null!;
    public CorpusRelationshipPattern CorpusRelationshipPattern { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class MinorityColumnEquivalence
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusColumnEquivalence DominantEquivalence { get; set; } = null!;
    public CorpusColumnEquivalence OutlierEquivalence { get; set; } = null!;
}

public sealed partial class MinorityJoinPattern
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
    public CorpusRelationshipPattern OutlierPattern { get; set; } = null!;
}

public sealed partial class MissingCommonFilter
{
    public string Id { get; set; } = null!;
    public string BaseObjectName { get; set; } = null!;
    public string CommonPredicateDisplay { get; set; } = null!;
    public string CommonPredicateSignature { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
    public CorpusRelationshipPattern OutlierPattern { get; set; } = null!;
}

public sealed partial class OuterJoinNullExpansion
{
    public string Id { get; set; } = null!;
    public string OuterJoinCount { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class OutputDuplicateRisk
{
    public string Id { get; set; } = null!;
    public string? HasDistinct { get; set; }
    public string? HasGroupBy { get; set; }
    public string? QualifiedJoinCount { get; set; }
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
}

public sealed partial class ViewOutputPrimaryKey
{
    public string Id { get; set; } = null!;
    public OutputDuplicateRisk OutputDuplicateRisk { get; set; } = null!;
    public string MetaTransformScriptTransformScriptId { get; set; } = null!;
    public string TransformScriptName { get; set; } = null!;
    public string SchemaName { get; set; } = null!;
    public string ViewName { get; set; } = null!;
    public string MetaSchemaKeyId { get; set; } = null!;
}

public sealed partial class ViewOutputKeyColumn
{
    public string Id { get; set; } = null!;
    public ViewOutputPrimaryKey ViewOutputPrimaryKey { get; set; } = null!;
    public string MetaSchemaFieldId { get; set; } = null!;
    public string ColumnName { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
}

public sealed partial class PhysicalJoinComparison
{
    public string Id { get; set; } = null!;
    public JoinPattern JoinPattern { get; set; } = null!;
}

public sealed partial class RowsetJoinComparison
{
    public string Id { get; set; } = null!;
    public string FirstInputName { get; set; } = null!;
    public string FirstMatchQuerySql { get; set; } = null!;
    public string SecondInputName { get; set; } = null!;
    public string SecondMatchQuerySql { get; set; } = null!;
    public string? FirstInputSourceSql { get; set; }
    public string? FirstKeyColumnsSql { get; set; }
    public string? JoinConditionSql { get; set; }
    public string? SecondInputSourceSql { get; set; }
    public string? SecondKeyColumnsSql { get; set; }
    public string? WithClauseSql { get; set; }
    public JoinPatternOccurrence JoinPatternOccurrence { get; set; } = null!;
}

public sealed partial class SuspiciousExtraJoinPredicate
{
    public string Id { get; set; } = null!;
    public DataQualityCandidate DataQualityCandidate { get; set; } = null!;
    public CorpusRelationshipPattern DominantPattern { get; set; } = null!;
    public CorpusRelationshipPattern OutlierPattern { get; set; } = null!;
}

public sealed partial class MetaDataQualityModel
{
    public static MetaDataQualityModel CreateEmpty() => new();

    public List<RowReduction> RowReductionList { get; set; } = new();
    public RecordCollection<RowReduction> RowReductions => new(this, static model => model.RowReductionList, static record => record.Id);
    public List<ForcedUniqueness> ForcedUniquenessList { get; set; } = new();
    public RecordCollection<ForcedUniqueness> ForcedUniquenessRecords => new(this, static model => model.ForcedUniquenessList, static record => record.Id);
    public List<NonDeterministicRowSelection> NonDeterministicRowSelectionList { get; set; } = new();
    public RecordCollection<NonDeterministicRowSelection> NonDeterministicRowSelectionRecords => new(this, static model => model.NonDeterministicRowSelectionList, static record => record.Id);
    public List<ConflictingDiscardedValues> ConflictingDiscardedValuesList { get; set; } = new();
    public RecordCollection<ConflictingDiscardedValues> ConflictingDiscardedValuesRecords => new(this, static model => model.ConflictingDiscardedValuesList, static record => record.Id);
    public List<RankedRowReduction> RankedRowReductionList { get; set; } = new();
    public RecordCollection<RankedRowReduction> RankedRowReductions => new(this, static model => model.RankedRowReductionList, static record => record.Id);
    public List<CorrelatedTopRowReduction> CorrelatedTopRowReductionList { get; set; } = new();
    public RecordCollection<CorrelatedTopRowReduction> CorrelatedTopRowReductions => new(this, static model => model.CorrelatedTopRowReductionList, static record => record.Id);
    public List<GroupedExtremaReduction> GroupedExtremaReductionList { get; set; } = new();
    public RecordCollection<GroupedExtremaReduction> GroupedExtremaReductions => new(this, static model => model.GroupedExtremaReductionList, static record => record.Id);
    public List<BindingAssessmentSource> BindingAssessmentSourceList { get; set; } = new();
    public RecordCollection<BindingAssessmentSource> BindingAssessmentSources => new(this, static model => model.BindingAssessmentSourceList, static record => record.Id);

    public List<CompleteOccurrenceFilterScope> CompleteOccurrenceFilterScopeList { get; set; } = new();
    public RecordCollection<CompleteOccurrenceFilterScope> CompleteOccurrenceFilterScopes => new(this, static model => model.CompleteOccurrenceFilterScopeList, static record => record.Id);

    public List<CorpusColumnEquivalence> CorpusColumnEquivalenceList { get; set; } = new();
    public RecordCollection<CorpusColumnEquivalence> CorpusColumnEquivalences => new(this, static model => model.CorpusColumnEquivalenceList, static record => record.Id);

    public List<CorpusColumnEquivalenceOccurrenceLink> CorpusColumnEquivalenceOccurrenceLinkList { get; set; } = new();
    public RecordCollection<CorpusColumnEquivalenceOccurrenceLink> CorpusColumnEquivalenceOccurrenceLinks => new(this, static model => model.CorpusColumnEquivalenceOccurrenceLinkList, static record => record.Id);

    public List<CorpusRelationship> CorpusRelationshipList { get; set; } = new();
    public RecordCollection<CorpusRelationship> CorpusRelationships => new(this, static model => model.CorpusRelationshipList, static record => record.Id);

    public List<CorpusRelationshipPattern> CorpusRelationshipPatternList { get; set; } = new();
    public RecordCollection<CorpusRelationshipPattern> CorpusRelationshipPatterns => new(this, static model => model.CorpusRelationshipPatternList, static record => record.Id);

    public List<CorpusRelationshipPatternOccurrenceLink> CorpusRelationshipPatternOccurrenceLinkList { get; set; } = new();
    public RecordCollection<CorpusRelationshipPatternOccurrenceLink> CorpusRelationshipPatternOccurrenceLinks => new(this, static model => model.CorpusRelationshipPatternOccurrenceLinkList, static record => record.Id);

    public List<DataQualityCandidate> DataQualityCandidateList { get; set; } = new();
    public RecordCollection<DataQualityCandidate> DataQualityCandidates => new(this, static model => model.DataQualityCandidateList, static record => record.Id);

    public List<DataQualityCandidateEvidence> DataQualityCandidateEvidenceList { get; set; } = new();
    public RecordCollection<DataQualityCandidateEvidence> DataQualityCandidateEvidences => new(this, static model => model.DataQualityCandidateEvidenceList, static record => record.Id);

    public List<DataQualityCandidateJoinPatternLink> DataQualityCandidateJoinPatternLinkList { get; set; } = new();
    public RecordCollection<DataQualityCandidateJoinPatternLink> DataQualityCandidateJoinPatternLinks => new(this, static model => model.DataQualityCandidateJoinPatternLinkList, static record => record.Id);

    public List<FilterPredicateObservation> FilterPredicateObservationList { get; set; } = new();
    public RecordCollection<FilterPredicateObservation> FilterPredicateObservations => new(this, static model => model.FilterPredicateObservationList, static record => record.Id);

    public List<GenerationExclusion> GenerationExclusionList { get; set; } = new();
    public RecordCollection<GenerationExclusion> GenerationExclusions => new(this, static model => model.GenerationExclusionList, static record => record.Id);

    public List<ImpliedForeignKeyMissingReference> ImpliedForeignKeyMissingReferenceList { get; set; } = new();
    public RecordCollection<ImpliedForeignKeyMissingReference> ImpliedForeignKeyMissingReferences => new(this, static model => model.ImpliedForeignKeyMissingReferenceList, static record => record.Id);

    public List<ImpliedJoinFanoutRisk> ImpliedJoinFanoutRiskList { get; set; } = new();
    public RecordCollection<ImpliedJoinFanoutRisk> ImpliedJoinFanoutRisks => new(this, static model => model.ImpliedJoinFanoutRiskList, static record => record.Id);

    public List<ImpliedOutputDuplicateRisk> ImpliedOutputDuplicateRiskList { get; set; } = new();
    public RecordCollection<ImpliedOutputDuplicateRisk> ImpliedOutputDuplicateRisks => new(this, static model => model.ImpliedOutputDuplicateRiskList, static record => record.Id);

    public List<ImpliedUniqueKeyViolation> ImpliedUniqueKeyViolationList { get; set; } = new();
    public RecordCollection<ImpliedUniqueKeyViolation> ImpliedUniqueKeyViolations => new(this, static model => model.ImpliedUniqueKeyViolationList, static record => record.Id);

    public List<IncompleteCompositeJoin> IncompleteCompositeJoinList { get; set; } = new();
    public RecordCollection<IncompleteCompositeJoin> IncompleteCompositeJoins => new(this, static model => model.IncompleteCompositeJoinList, static record => record.Id);

    public List<InnerJoinAgainstUsuallyOptionalRelationship> InnerJoinAgainstUsuallyOptionalRelationshipList { get; set; } = new();
    public RecordCollection<InnerJoinAgainstUsuallyOptionalRelationship> InnerJoinAgainstUsuallyOptionalRelationships => new(this, static model => model.InnerJoinAgainstUsuallyOptionalRelationshipList, static record => record.Id);

    public List<JoinMultiplicityExplosion> JoinMultiplicityExplosionList { get; set; } = new();
    public RecordCollection<JoinMultiplicityExplosion> JoinMultiplicityExplosions => new(this, static model => model.JoinMultiplicityExplosionList, static record => record.Id);

    public List<JoinOrphan> JoinOrphanList { get; set; } = new();
    public RecordCollection<JoinOrphan> JoinOrphans => new(this, static model => model.JoinOrphanList, static record => record.Id);

    public List<JoinOutlier> JoinOutlierList { get; set; } = new();
    public RecordCollection<JoinOutlier> JoinOutliers => new(this, static model => model.JoinOutlierList, static record => record.Id);

    public List<JoinPattern> JoinPatternList { get; set; } = new();
    public RecordCollection<JoinPattern> JoinPatterns => new(this, static model => model.JoinPatternList, static record => record.Id);

    public List<JoinPatternKeyPart> JoinPatternKeyPartList { get; set; } = new();
    public RecordCollection<JoinPatternKeyPart> JoinPatternKeyParts => new(this, static model => model.JoinPatternKeyPartList, static record => record.Id);

    public List<JoinPatternKeyPartInputObjectIdentifierPart> JoinPatternKeyPartInputObjectIdentifierPartList { get; set; } = new();
    public RecordCollection<JoinPatternKeyPartInputObjectIdentifierPart> JoinPatternKeyPartInputObjectIdentifierParts => new(this, static model => model.JoinPatternKeyPartInputObjectIdentifierPartList, static record => record.Id);

    public List<JoinPatternOccurrence> JoinPatternOccurrenceList { get; set; } = new();
    public RecordCollection<JoinPatternOccurrence> JoinPatternOccurrences => new(this, static model => model.JoinPatternOccurrenceList, static record => record.Id);

    public List<JoinPatternOccurrenceBaseTable> JoinPatternOccurrenceBaseTableList { get; set; } = new();
    public RecordCollection<JoinPatternOccurrenceBaseTable> JoinPatternOccurrenceBaseTables => new(this, static model => model.JoinPatternOccurrenceBaseTableList, static record => record.Id);

    public List<JoinPatternOccurrenceSignal> JoinPatternOccurrenceSignalList { get; set; } = new();
    public RecordCollection<JoinPatternOccurrenceSignal> JoinPatternOccurrenceSignals => new(this, static model => model.JoinPatternOccurrenceSignalList, static record => record.Id);

    public List<LeftJoinAgainstUsuallyMandatoryRelationship> LeftJoinAgainstUsuallyMandatoryRelationshipList { get; set; } = new();
    public RecordCollection<LeftJoinAgainstUsuallyMandatoryRelationship> LeftJoinAgainstUsuallyMandatoryRelationships => new(this, static model => model.LeftJoinAgainstUsuallyMandatoryRelationshipList, static record => record.Id);

    public List<MinorityColumnEquivalence> MinorityColumnEquivalenceList { get; set; } = new();
    public RecordCollection<MinorityColumnEquivalence> MinorityColumnEquivalences => new(this, static model => model.MinorityColumnEquivalenceList, static record => record.Id);

    public List<MinorityJoinPattern> MinorityJoinPatternList { get; set; } = new();
    public RecordCollection<MinorityJoinPattern> MinorityJoinPatterns => new(this, static model => model.MinorityJoinPatternList, static record => record.Id);

    public List<MissingCommonFilter> MissingCommonFilterList { get; set; } = new();
    public RecordCollection<MissingCommonFilter> MissingCommonFilters => new(this, static model => model.MissingCommonFilterList, static record => record.Id);

    public List<OuterJoinNullExpansion> OuterJoinNullExpansionList { get; set; } = new();
    public RecordCollection<OuterJoinNullExpansion> OuterJoinNullExpansions => new(this, static model => model.OuterJoinNullExpansionList, static record => record.Id);

    public List<ViewOutputPrimaryKey> ViewOutputPrimaryKeyList { get; set; } = new();
    public RecordCollection<ViewOutputPrimaryKey> ViewOutputPrimaryKeys => new(this, static model => model.ViewOutputPrimaryKeyList, static row => row.Id);
    public List<ViewOutputKeyColumn> ViewOutputKeyColumnList { get; set; } = new();
    public RecordCollection<ViewOutputKeyColumn> ViewOutputKeyColumns => new(this, static model => model.ViewOutputKeyColumnList, static row => row.Id);
    public List<OutputDuplicateRisk> OutputDuplicateRiskList { get; set; } = new();
    public RecordCollection<OutputDuplicateRisk> OutputDuplicateRisks => new(this, static model => model.OutputDuplicateRiskList, static record => record.Id);

    public List<PhysicalJoinComparison> PhysicalJoinComparisonList { get; set; } = new();
    public RecordCollection<PhysicalJoinComparison> PhysicalJoinComparisons => new(this, static model => model.PhysicalJoinComparisonList, static record => record.Id);

    public List<RowsetJoinComparison> RowsetJoinComparisonList { get; set; } = new();
    public RecordCollection<RowsetJoinComparison> RowsetJoinComparisons => new(this, static model => model.RowsetJoinComparisonList, static record => record.Id);

    public List<SuspiciousExtraJoinPredicate> SuspiciousExtraJoinPredicateList { get; set; } = new();
    public RecordCollection<SuspiciousExtraJoinPredicate> SuspiciousExtraJoinPredicates => new(this, static model => model.SuspiciousExtraJoinPredicateList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDataQualityModel model,
        global::System.Func<MetaDataQualityModel, List<T>> getRecords,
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

public static partial class MetaDataQualityInstance
{
    public static MetaDataQualityModel Create()
    {
        var model = MetaDataQualityModel.CreateEmpty();

        return model;
    }
}
