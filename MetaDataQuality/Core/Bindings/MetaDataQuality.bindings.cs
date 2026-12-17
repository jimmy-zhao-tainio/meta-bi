// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaDataQuality;
public sealed class MetaDataQualityWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaDataQuality.MetaDataQualityModel>
{
    public global::MetaDataQuality.MetaDataQualityModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaDataQuality", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaDataQuality' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaDataQuality.MetaDataQualityModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.BindingAssessmentSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BindingAssessmentSource"))
        {
            var row = new global::MetaDataQuality.BindingAssessmentSource
            {
                Id = source.Id
            };
            row.BindingAnalysisId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "BindingAnalysisId");
            row.Workspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Workspace");
            typed.BindingAssessmentSourceList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CompleteOccurrenceFilterScope>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CompleteOccurrenceFilterScope"))
        {
            var row = new global::MetaDataQuality.CompleteOccurrenceFilterScope
            {
                Id = source.Id
            };
            typed.CompleteOccurrenceFilterScopeList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ConflictingDiscardedValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConflictingDiscardedValues"))
        {
            var row = new global::MetaDataQuality.ConflictingDiscardedValues
            {
                Id = source.Id
            };
            typed.ConflictingDiscardedValuesList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CorpusColumnEquivalence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusColumnEquivalence"))
        {
            var row = new global::MetaDataQuality.CorpusColumnEquivalence
            {
                Id = source.Id
            };
            row.CanonicalSideAColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalSideAColumnName");
            row.CanonicalSideBColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalSideBColumnName");
            row.CanonicalUndirectedSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalUndirectedSignature");
            row.OccurrenceCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OccurrenceCount");
            row.TransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformCount");
            typed.CorpusColumnEquivalenceList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CorpusColumnEquivalenceOccurrenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusColumnEquivalenceOccurrenceLink"))
        {
            var row = new global::MetaDataQuality.CorpusColumnEquivalenceOccurrenceLink
            {
                Id = source.Id
            };
            typed.CorpusColumnEquivalenceOccurrenceLinkList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CorpusRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusRelationship"))
        {
            var row = new global::MetaDataQuality.CorpusRelationship
            {
                Id = source.Id
            };
            row.CanonicalSideAObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalSideAObjectName");
            row.CanonicalSideBObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalSideBObjectName");
            row.CanonicalUndirectedSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalUndirectedSignature");
            row.OccurrenceCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OccurrenceCount");
            row.TransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformCount");
            typed.CorpusRelationshipList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CorpusRelationshipPattern>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusRelationshipPattern"))
        {
            var row = new global::MetaDataQuality.CorpusRelationshipPattern
            {
                Id = source.Id
            };
            row.CanonicalKeyPartSetSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalKeyPartSetSignature");
            row.IsDominant = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "IsDominant");
            row.KeyPartCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "KeyPartCount");
            row.OccurrenceCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OccurrenceCount");
            row.OccurrenceRatio = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OccurrenceRatio");
            row.RepresentativeDirectionalSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RepresentativeDirectionalSignature");
            row.TransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformCount");
            typed.CorpusRelationshipPatternList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CorpusRelationshipPatternOccurrenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusRelationshipPatternOccurrenceLink"))
        {
            var row = new global::MetaDataQuality.CorpusRelationshipPatternOccurrenceLink
            {
                Id = source.Id
            };
            typed.CorpusRelationshipPatternOccurrenceLinkList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.CorrelatedTopRowReduction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorrelatedTopRowReduction"))
        {
            var row = new global::MetaDataQuality.CorrelatedTopRowReduction
            {
                Id = source.Id
            };
            row.MetaTransformScriptTopRowFilterId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTopRowFilterId");
            typed.CorrelatedTopRowReductionList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.DataQualityCandidate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataQualityCandidate"))
        {
            var row = new global::MetaDataQuality.DataQualityCandidate
            {
                Id = source.Id
            };
            row.Assumptions = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Assumptions");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.NonExecutableReason = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "NonExecutableReason");
            row.Rationale = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Rationale");
            row.SqlTemplate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SqlTemplate");
            typed.DataQualityCandidateList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.DataQualityCandidateEvidence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataQualityCandidateEvidence"))
        {
            var row = new global::MetaDataQuality.DataQualityCandidateEvidence
            {
                Id = source.Id
            };
            row.ConfidenceBand = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ConfidenceBand");
            row.ConfidenceReason = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ConfidenceReason");
            row.ConsensusRatio = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ConsensusRatio");
            row.DistinctRelationshipPatternCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DistinctRelationshipPatternCount");
            row.DistinctSourceObjectCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DistinctSourceObjectCount");
            row.DistinctSourceTransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DistinctSourceTransformCount");
            row.DistinctTransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DistinctTransformCount");
            row.EffectiveTransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EffectiveTransformCount");
            row.EvidenceDiversitySummary = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EvidenceDiversitySummary");
            row.EvidenceQuality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EvidenceQuality");
            row.EvidenceType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EvidenceType");
            row.Explanation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Explanation");
            row.OccurrenceCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OccurrenceCount");
            row.OutlierRatio = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OutlierRatio");
            row.TransformCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformCount");
            typed.DataQualityCandidateEvidenceList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.DataQualityCandidateJoinPatternLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataQualityCandidateJoinPatternLink"))
        {
            var row = new global::MetaDataQuality.DataQualityCandidateJoinPatternLink
            {
                Id = source.Id
            };
            typed.DataQualityCandidateJoinPatternLinkList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.FilterPredicateObservation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FilterPredicateObservation"))
        {
            var row = new global::MetaDataQuality.FilterPredicateObservation
            {
                Id = source.Id
            };
            row.BaseObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BaseObjectName");
            row.PredicateDisplay = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PredicateDisplay");
            row.PredicateSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PredicateSignature");
            typed.FilterPredicateObservationList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ForcedUniqueness>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ForcedUniqueness"))
        {
            var row = new global::MetaDataQuality.ForcedUniqueness
            {
                Id = source.Id
            };
            typed.ForcedUniquenessList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.GenerationExclusion>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GenerationExclusion"))
        {
            var row = new global::MetaDataQuality.GenerationExclusion
            {
                Id = source.Id
            };
            typed.GenerationExclusionList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.GroupedExtremaReduction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupedExtremaReduction"))
        {
            var row = new global::MetaDataQuality.GroupedExtremaReduction
            {
                Id = source.Id
            };
            row.MetaTransformScriptGroupByClauseId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptGroupByClauseId");
            typed.GroupedExtremaReductionList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ImpliedForeignKeyMissingReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedForeignKeyMissingReference"))
        {
            var row = new global::MetaDataQuality.ImpliedForeignKeyMissingReference
            {
                Id = source.Id
            };
            typed.ImpliedForeignKeyMissingReferenceList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ImpliedJoinFanoutRisk>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedJoinFanoutRisk"))
        {
            var row = new global::MetaDataQuality.ImpliedJoinFanoutRisk
            {
                Id = source.Id
            };
            typed.ImpliedJoinFanoutRiskList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ImpliedOutputDuplicateRisk>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedOutputDuplicateRisk"))
        {
            var row = new global::MetaDataQuality.ImpliedOutputDuplicateRisk
            {
                Id = source.Id
            };
            typed.ImpliedOutputDuplicateRiskList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ImpliedUniqueKeyViolation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedUniqueKeyViolation"))
        {
            var row = new global::MetaDataQuality.ImpliedUniqueKeyViolation
            {
                Id = source.Id
            };
            typed.ImpliedUniqueKeyViolationList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.IncompleteCompositeJoin>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IncompleteCompositeJoin"))
        {
            var row = new global::MetaDataQuality.IncompleteCompositeJoin
            {
                Id = source.Id
            };
            typed.IncompleteCompositeJoinList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.InnerJoinAgainstUsuallyOptionalRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InnerJoinAgainstUsuallyOptionalRelationship"))
        {
            var row = new global::MetaDataQuality.InnerJoinAgainstUsuallyOptionalRelationship
            {
                Id = source.Id
            };
            typed.InnerJoinAgainstUsuallyOptionalRelationshipList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinMultiplicityExplosion>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinMultiplicityExplosion"))
        {
            var row = new global::MetaDataQuality.JoinMultiplicityExplosion
            {
                Id = source.Id
            };
            row.EqualityPredicateCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EqualityPredicateCount");
            typed.JoinMultiplicityExplosionList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinOrphan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinOrphan"))
        {
            var row = new global::MetaDataQuality.JoinOrphan
            {
                Id = source.Id
            };
            row.EqualityPredicateCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EqualityPredicateCount");
            typed.JoinOrphanList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinOutlier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinOutlier"))
        {
            var row = new global::MetaDataQuality.JoinOutlier
            {
                Id = source.Id
            };
            typed.JoinOutlierList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinPattern>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPattern"))
        {
            var row = new global::MetaDataQuality.JoinPattern
            {
                Id = source.Id
            };
            row.CanonicalSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CanonicalSignature");
            row.ContainsEqualityPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ContainsEqualityPredicate");
            row.EqualityPredicateCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EqualityPredicateCount");
            row.QualifiedJoinType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "QualifiedJoinType");
            row.UnsupportedReason = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UnsupportedReason");
            typed.JoinPatternList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinPatternKeyPart>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternKeyPart"))
        {
            var row = new global::MetaDataQuality.JoinPatternKeyPart
            {
                Id = source.Id
            };
            row.BooleanComparisonExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BooleanComparisonExpressionId");
            row.FirstExpressionDisplay = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FirstExpressionDisplay");
            row.FirstExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "FirstExpressionId");
            row.FirstJoinInputColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FirstJoinInputColumnName");
            row.FirstJoinInputObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FirstJoinInputObjectName");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            row.SecondExpressionDisplay = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SecondExpressionDisplay");
            row.SecondExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SecondExpressionId");
            row.SecondJoinInputColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SecondJoinInputColumnName");
            row.SecondJoinInputObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SecondJoinInputObjectName");
            typed.JoinPatternKeyPartList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinPatternKeyPartInputObjectIdentifierPart>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternKeyPartInputObjectIdentifierPart"))
        {
            var row = new global::MetaDataQuality.JoinPatternKeyPartInputObjectIdentifierPart
            {
                Id = source.Id
            };
            row.InputSide = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "InputSide");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.JoinPatternKeyPartInputObjectIdentifierPartList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinPatternOccurrence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternOccurrence"))
        {
            var row = new global::MetaDataQuality.JoinPatternOccurrence
            {
                Id = source.Id
            };
            row.CteId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "CteId");
            row.CteName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "CteName");
            row.FirstTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FirstTableReferenceId");
            row.JoinTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "JoinTableReferenceId");
            row.QualifiedJoinId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "QualifiedJoinId");
            row.QueryExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "QueryExpressionId");
            row.QuerySpecificationId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "QuerySpecificationId");
            row.ScopePath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ScopePath");
            row.SearchConditionBooleanExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SearchConditionBooleanExpressionId");
            row.SecondTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SecondTableReferenceId");
            row.TransformScriptId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformScriptId");
            row.TransformScriptName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformScriptName");
            typed.JoinPatternOccurrenceList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinPatternOccurrenceBaseTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternOccurrenceBaseTable"))
        {
            var row = new global::MetaDataQuality.JoinPatternOccurrenceBaseTable
            {
                Id = source.Id
            };
            row.BaseNamedTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BaseNamedTableReferenceId");
            row.BaseObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BaseObjectName");
            row.BaseSchemaObjectNameId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BaseSchemaObjectNameId");
            row.BaseTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BaseTableReferenceId");
            row.JoinInputTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "JoinInputTableReferenceId");
            row.ResolutionDepth = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ResolutionDepth");
            row.ResolutionPath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ResolutionPath");
            row.ResolvedInCteId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ResolvedInCteId");
            row.ResolvedInCteName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ResolvedInCteName");
            typed.JoinPatternOccurrenceBaseTableList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.JoinPatternOccurrenceSignal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternOccurrenceSignal"))
        {
            var row = new global::MetaDataQuality.JoinPatternOccurrenceSignal
            {
                Id = source.Id
            };
            row.Explanation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Explanation");
            row.SignalKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SignalKind");
            row.SourceCandidateKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SourceCandidateKind");
            typed.JoinPatternOccurrenceSignalList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.LeftJoinAgainstUsuallyMandatoryRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LeftJoinAgainstUsuallyMandatoryRelationship"))
        {
            var row = new global::MetaDataQuality.LeftJoinAgainstUsuallyMandatoryRelationship
            {
                Id = source.Id
            };
            typed.LeftJoinAgainstUsuallyMandatoryRelationshipList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.MinorityColumnEquivalence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinorityColumnEquivalence"))
        {
            var row = new global::MetaDataQuality.MinorityColumnEquivalence
            {
                Id = source.Id
            };
            typed.MinorityColumnEquivalenceList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.MinorityJoinPattern>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinorityJoinPattern"))
        {
            var row = new global::MetaDataQuality.MinorityJoinPattern
            {
                Id = source.Id
            };
            typed.MinorityJoinPatternList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.MissingCommonFilter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingCommonFilter"))
        {
            var row = new global::MetaDataQuality.MissingCommonFilter
            {
                Id = source.Id
            };
            row.BaseObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "BaseObjectName");
            row.CommonPredicateDisplay = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CommonPredicateDisplay");
            row.CommonPredicateSignature = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CommonPredicateSignature");
            typed.MissingCommonFilterList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.NonDeterministicRowSelection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NonDeterministicRowSelection"))
        {
            var row = new global::MetaDataQuality.NonDeterministicRowSelection
            {
                Id = source.Id
            };
            typed.NonDeterministicRowSelectionList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.OuterJoinNullExpansion>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OuterJoinNullExpansion"))
        {
            var row = new global::MetaDataQuality.OuterJoinNullExpansion
            {
                Id = source.Id
            };
            row.OuterJoinCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OuterJoinCount");
            typed.OuterJoinNullExpansionList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.OutputDuplicateRisk>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputDuplicateRisk"))
        {
            var row = new global::MetaDataQuality.OutputDuplicateRisk
            {
                Id = source.Id
            };
            row.HasDistinct = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HasDistinct");
            row.HasGroupBy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HasGroupBy");
            row.QualifiedJoinCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "QualifiedJoinCount");
            typed.OutputDuplicateRiskList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.PhysicalJoinComparison>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PhysicalJoinComparison"))
        {
            var row = new global::MetaDataQuality.PhysicalJoinComparison
            {
                Id = source.Id
            };
            typed.PhysicalJoinComparisonList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.RankedRowReduction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RankedRowReduction"))
        {
            var row = new global::MetaDataQuality.RankedRowReduction
            {
                Id = source.Id
            };
            row.MetaTransformScriptFunctionCallId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptFunctionCallId");
            typed.RankedRowReductionList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.RowReduction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowReduction"))
        {
            var row = new global::MetaDataQuality.RowReduction
            {
                Id = source.Id
            };
            row.InputName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "InputName");
            row.MetaTransformScriptQuerySpecificationId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptQuerySpecificationId");
            row.MetaTransformScriptTransformScriptId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTransformScriptId");
            row.PopulationQuerySql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PopulationQuerySql");
            row.TransformScriptName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformScriptName");
            row.WithClauseSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WithClauseSql");
            typed.RowReductionList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.RowsetJoinComparison>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetJoinComparison"))
        {
            var row = new global::MetaDataQuality.RowsetJoinComparison
            {
                Id = source.Id
            };
            row.FirstInputName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "FirstInputName");
            row.FirstInputSourceSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FirstInputSourceSql");
            row.FirstKeyColumnsSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FirstKeyColumnsSql");
            row.FirstMatchQuerySql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "FirstMatchQuerySql");
            row.JoinConditionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "JoinConditionSql");
            row.SecondInputName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SecondInputName");
            row.SecondInputSourceSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SecondInputSourceSql");
            row.SecondKeyColumnsSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SecondKeyColumnsSql");
            row.SecondMatchQuerySql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SecondMatchQuerySql");
            row.WithClauseSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WithClauseSql");
            typed.RowsetJoinComparisonList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.SuspiciousExtraJoinPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SuspiciousExtraJoinPredicate"))
        {
            var row = new global::MetaDataQuality.SuspiciousExtraJoinPredicate
            {
                Id = source.Id
            };
            typed.SuspiciousExtraJoinPredicateList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ViewOutputKeyColumn>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ViewOutputKeyColumn"))
        {
            var row = new global::MetaDataQuality.ViewOutputKeyColumn
            {
                Id = source.Id
            };
            row.ColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ColumnName");
            row.MetaSchemaFieldId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaFieldId");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.ViewOutputKeyColumnList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataQuality.ViewOutputPrimaryKey>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ViewOutputPrimaryKey"))
        {
            var row = new global::MetaDataQuality.ViewOutputPrimaryKey
            {
                Id = source.Id
            };
            row.MetaSchemaKeyId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaKeyId");
            row.MetaTransformScriptTransformScriptId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTransformScriptId");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TransformScriptName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformScriptName");
            row.ViewName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ViewName");
            typed.ViewOutputPrimaryKeyList.Add(row);
            index44.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CompleteOccurrenceFilterScope"))
        {
            var row = index1[source.Id];
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConflictingDiscardedValues"))
        {
            var row = index2[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.RowReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowReductionId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusColumnEquivalenceOccurrenceLink"))
        {
            var row = index4[source.Id];
            row.CorpusColumnEquivalence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CorpusColumnEquivalenceId", index3);
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusRelationshipPattern"))
        {
            var row = index6[source.Id];
            row.CorpusRelationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CorpusRelationshipId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorpusRelationshipPatternOccurrenceLink"))
        {
            var row = index7[source.Id];
            row.CorpusRelationshipPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CorpusRelationshipPatternId", index6);
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorrelatedTopRowReduction"))
        {
            var row = index8[source.Id];
            row.RowReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowReductionId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataQualityCandidateEvidence"))
        {
            var row = index10[source.Id];
            row.CorpusRelationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CorpusRelationshipId", index5);
            row.CorpusRelationshipPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "CorpusRelationshipPatternId", index6);
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataQualityCandidateJoinPatternLink"))
        {
            var row = index11[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.JoinPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternId", index25);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FilterPredicateObservation"))
        {
            var row = index12[source.Id];
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ForcedUniqueness"))
        {
            var row = index13[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.RowReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowReductionId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GenerationExclusion"))
        {
            var row = index14[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupedExtremaReduction"))
        {
            var row = index15[source.Id];
            row.RowReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowReductionId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedForeignKeyMissingReference"))
        {
            var row = index16[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedJoinFanoutRisk"))
        {
            var row = index17[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedOutputDuplicateRisk"))
        {
            var row = index18[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ImpliedUniqueKeyViolation"))
        {
            var row = index19[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IncompleteCompositeJoin"))
        {
            var row = index20[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
            row.OutlierPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutlierPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InnerJoinAgainstUsuallyOptionalRelationship"))
        {
            var row = index21[source.Id];
            row.CorpusRelationshipPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CorpusRelationshipPatternId", index6);
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinMultiplicityExplosion"))
        {
            var row = index22[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinOrphan"))
        {
            var row = index23[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinOutlier"))
        {
            var row = index24[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternKeyPart"))
        {
            var row = index26[source.Id];
            row.JoinPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternId", index25);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternKeyPartInputObjectIdentifierPart"))
        {
            var row = index27[source.Id];
            row.JoinPatternKeyPart = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternKeyPartId", index26);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternOccurrence"))
        {
            var row = index28[source.Id];
            row.JoinPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternId", index25);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternOccurrenceBaseTable"))
        {
            var row = index29[source.Id];
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinPatternOccurrenceSignal"))
        {
            var row = index30[source.Id];
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LeftJoinAgainstUsuallyMandatoryRelationship"))
        {
            var row = index31[source.Id];
            row.CorpusRelationshipPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CorpusRelationshipPatternId", index6);
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinorityColumnEquivalence"))
        {
            var row = index32[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantEquivalence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantEquivalenceId", index3);
            row.OutlierEquivalence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutlierEquivalenceId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinorityJoinPattern"))
        {
            var row = index33[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
            row.OutlierPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutlierPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingCommonFilter"))
        {
            var row = index34[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
            row.OutlierPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutlierPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NonDeterministicRowSelection"))
        {
            var row = index35[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.RowReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowReductionId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OuterJoinNullExpansion"))
        {
            var row = index36[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputDuplicateRisk"))
        {
            var row = index37[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PhysicalJoinComparison"))
        {
            var row = index38[source.Id];
            row.JoinPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternId", index25);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RankedRowReduction"))
        {
            var row = index39[source.Id];
            row.RowReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowReductionId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowsetJoinComparison"))
        {
            var row = index41[source.Id];
            row.JoinPatternOccurrence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinPatternOccurrenceId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SuspiciousExtraJoinPredicate"))
        {
            var row = index42[source.Id];
            row.DataQualityCandidate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataQualityCandidateId", index9);
            row.DominantPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DominantPatternId", index6);
            row.OutlierPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutlierPatternId", index6);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ViewOutputKeyColumn"))
        {
            var row = index43[source.Id];
            row.ViewOutputPrimaryKey = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ViewOutputPrimaryKeyId", index44);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ViewOutputPrimaryKey"))
        {
            var row = index44[source.Id];
            row.OutputDuplicateRisk = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutputDuplicateRiskId", index37);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaDataQuality.MetaDataQualityModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaDataQuality"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BindingAssessmentSourceList, row => row.Id, "BindingAssessmentSource");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CompleteOccurrenceFilterScopeList, row => row.Id, "CompleteOccurrenceFilterScope");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConflictingDiscardedValuesList, row => row.Id, "ConflictingDiscardedValues");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorpusColumnEquivalenceList, row => row.Id, "CorpusColumnEquivalence");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorpusColumnEquivalenceOccurrenceLinkList, row => row.Id, "CorpusColumnEquivalenceOccurrenceLink");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorpusRelationshipList, row => row.Id, "CorpusRelationship");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorpusRelationshipPatternList, row => row.Id, "CorpusRelationshipPattern");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorpusRelationshipPatternOccurrenceLinkList, row => row.Id, "CorpusRelationshipPatternOccurrenceLink");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorrelatedTopRowReductionList, row => row.Id, "CorrelatedTopRowReduction");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataQualityCandidateList, row => row.Id, "DataQualityCandidate");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataQualityCandidateEvidenceList, row => row.Id, "DataQualityCandidateEvidence");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataQualityCandidateJoinPatternLinkList, row => row.Id, "DataQualityCandidateJoinPatternLink");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FilterPredicateObservationList, row => row.Id, "FilterPredicateObservation");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ForcedUniquenessList, row => row.Id, "ForcedUniqueness");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GenerationExclusionList, row => row.Id, "GenerationExclusion");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupedExtremaReductionList, row => row.Id, "GroupedExtremaReduction");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ImpliedForeignKeyMissingReferenceList, row => row.Id, "ImpliedForeignKeyMissingReference");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ImpliedJoinFanoutRiskList, row => row.Id, "ImpliedJoinFanoutRisk");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ImpliedOutputDuplicateRiskList, row => row.Id, "ImpliedOutputDuplicateRisk");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ImpliedUniqueKeyViolationList, row => row.Id, "ImpliedUniqueKeyViolation");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IncompleteCompositeJoinList, row => row.Id, "IncompleteCompositeJoin");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InnerJoinAgainstUsuallyOptionalRelationshipList, row => row.Id, "InnerJoinAgainstUsuallyOptionalRelationship");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinMultiplicityExplosionList, row => row.Id, "JoinMultiplicityExplosion");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinOrphanList, row => row.Id, "JoinOrphan");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinOutlierList, row => row.Id, "JoinOutlier");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinPatternList, row => row.Id, "JoinPattern");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinPatternKeyPartList, row => row.Id, "JoinPatternKeyPart");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinPatternKeyPartInputObjectIdentifierPartList, row => row.Id, "JoinPatternKeyPartInputObjectIdentifierPart");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinPatternOccurrenceList, row => row.Id, "JoinPatternOccurrence");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinPatternOccurrenceBaseTableList, row => row.Id, "JoinPatternOccurrenceBaseTable");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinPatternOccurrenceSignalList, row => row.Id, "JoinPatternOccurrenceSignal");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LeftJoinAgainstUsuallyMandatoryRelationshipList, row => row.Id, "LeftJoinAgainstUsuallyMandatoryRelationship");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinorityColumnEquivalenceList, row => row.Id, "MinorityColumnEquivalence");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinorityJoinPatternList, row => row.Id, "MinorityJoinPattern");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MissingCommonFilterList, row => row.Id, "MissingCommonFilter");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NonDeterministicRowSelectionList, row => row.Id, "NonDeterministicRowSelection");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OuterJoinNullExpansionList, row => row.Id, "OuterJoinNullExpansion");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OutputDuplicateRiskList, row => row.Id, "OutputDuplicateRisk");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PhysicalJoinComparisonList, row => row.Id, "PhysicalJoinComparison");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RankedRowReductionList, row => row.Id, "RankedRowReduction");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowReductionList, row => row.Id, "RowReduction");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetJoinComparisonList, row => row.Id, "RowsetJoinComparison");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SuspiciousExtraJoinPredicateList, row => row.Id, "SuspiciousExtraJoinPredicate");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ViewOutputKeyColumnList, row => row.Id, "ViewOutputKeyColumn");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ViewOutputPrimaryKeyList, row => row.Id, "ViewOutputPrimaryKey");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BindingAnalysisId is not null)
                target.Values.Add("BindingAnalysisId", row.BindingAnalysisId);
            if (row.Workspace is not null)
                target.Values.Add("Workspace", row.Workspace);
            instance.GetOrCreateEntityRecords("BindingAssessmentSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "CompleteOccurrenceFilterScope.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("CompleteOccurrenceFilterScope").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "ConflictingDiscardedValues.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.RowReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowReduction, row.RowReduction.Id, index40, "ConflictingDiscardedValues.RowReduction");
                target.RelationshipIds.Add("RowReductionId", row.RowReduction.Id);
            }

            instance.GetOrCreateEntityRecords("ConflictingDiscardedValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CanonicalSideAColumnName is not null)
                target.Values.Add("CanonicalSideAColumnName", row.CanonicalSideAColumnName);
            if (row.CanonicalSideBColumnName is not null)
                target.Values.Add("CanonicalSideBColumnName", row.CanonicalSideBColumnName);
            if (row.CanonicalUndirectedSignature is not null)
                target.Values.Add("CanonicalUndirectedSignature", row.CanonicalUndirectedSignature);
            if (row.OccurrenceCount is not null)
                target.Values.Add("OccurrenceCount", row.OccurrenceCount);
            if (row.TransformCount is not null)
                target.Values.Add("TransformCount", row.TransformCount);
            instance.GetOrCreateEntityRecords("CorpusColumnEquivalence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CorpusColumnEquivalence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusColumnEquivalence, row.CorpusColumnEquivalence.Id, index3, "CorpusColumnEquivalenceOccurrenceLink.CorpusColumnEquivalence");
                target.RelationshipIds.Add("CorpusColumnEquivalenceId", row.CorpusColumnEquivalence.Id);
            }

            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "CorpusColumnEquivalenceOccurrenceLink.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("CorpusColumnEquivalenceOccurrenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CanonicalSideAObjectName is not null)
                target.Values.Add("CanonicalSideAObjectName", row.CanonicalSideAObjectName);
            if (row.CanonicalSideBObjectName is not null)
                target.Values.Add("CanonicalSideBObjectName", row.CanonicalSideBObjectName);
            if (row.CanonicalUndirectedSignature is not null)
                target.Values.Add("CanonicalUndirectedSignature", row.CanonicalUndirectedSignature);
            if (row.OccurrenceCount is not null)
                target.Values.Add("OccurrenceCount", row.OccurrenceCount);
            if (row.TransformCount is not null)
                target.Values.Add("TransformCount", row.TransformCount);
            instance.GetOrCreateEntityRecords("CorpusRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CanonicalKeyPartSetSignature is not null)
                target.Values.Add("CanonicalKeyPartSetSignature", row.CanonicalKeyPartSetSignature);
            if (row.IsDominant is not null)
                target.Values.Add("IsDominant", row.IsDominant);
            if (row.KeyPartCount is not null)
                target.Values.Add("KeyPartCount", row.KeyPartCount);
            if (row.OccurrenceCount is not null)
                target.Values.Add("OccurrenceCount", row.OccurrenceCount);
            if (row.OccurrenceRatio is not null)
                target.Values.Add("OccurrenceRatio", row.OccurrenceRatio);
            if (row.RepresentativeDirectionalSignature is not null)
                target.Values.Add("RepresentativeDirectionalSignature", row.RepresentativeDirectionalSignature);
            if (row.TransformCount is not null)
                target.Values.Add("TransformCount", row.TransformCount);
            if (row.CorpusRelationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusRelationship, row.CorpusRelationship.Id, index5, "CorpusRelationshipPattern.CorpusRelationship");
                target.RelationshipIds.Add("CorpusRelationshipId", row.CorpusRelationship.Id);
            }

            instance.GetOrCreateEntityRecords("CorpusRelationshipPattern").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CorpusRelationshipPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusRelationshipPattern, row.CorpusRelationshipPattern.Id, index6, "CorpusRelationshipPatternOccurrenceLink.CorpusRelationshipPattern");
                target.RelationshipIds.Add("CorpusRelationshipPatternId", row.CorpusRelationshipPattern.Id);
            }

            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "CorpusRelationshipPatternOccurrenceLink.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("CorpusRelationshipPatternOccurrenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptTopRowFilterId is not null)
                target.Values.Add("MetaTransformScriptTopRowFilterId", row.MetaTransformScriptTopRowFilterId);
            if (row.RowReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowReduction, row.RowReduction.Id, index40, "CorrelatedTopRowReduction.RowReduction");
                target.RelationshipIds.Add("RowReductionId", row.RowReduction.Id);
            }

            instance.GetOrCreateEntityRecords("CorrelatedTopRowReduction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Assumptions is not null)
                target.Values.Add("Assumptions", row.Assumptions);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.NonExecutableReason is not null)
                target.Values.Add("NonExecutableReason", row.NonExecutableReason);
            if (row.Rationale is not null)
                target.Values.Add("Rationale", row.Rationale);
            if (row.SqlTemplate is not null)
                target.Values.Add("SqlTemplate", row.SqlTemplate);
            instance.GetOrCreateEntityRecords("DataQualityCandidate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConfidenceBand is not null)
                target.Values.Add("ConfidenceBand", row.ConfidenceBand);
            if (row.ConfidenceReason is not null)
                target.Values.Add("ConfidenceReason", row.ConfidenceReason);
            if (row.ConsensusRatio is not null)
                target.Values.Add("ConsensusRatio", row.ConsensusRatio);
            if (row.DistinctRelationshipPatternCount is not null)
                target.Values.Add("DistinctRelationshipPatternCount", row.DistinctRelationshipPatternCount);
            if (row.DistinctSourceObjectCount is not null)
                target.Values.Add("DistinctSourceObjectCount", row.DistinctSourceObjectCount);
            if (row.DistinctSourceTransformCount is not null)
                target.Values.Add("DistinctSourceTransformCount", row.DistinctSourceTransformCount);
            if (row.DistinctTransformCount is not null)
                target.Values.Add("DistinctTransformCount", row.DistinctTransformCount);
            if (row.EffectiveTransformCount is not null)
                target.Values.Add("EffectiveTransformCount", row.EffectiveTransformCount);
            if (row.EvidenceDiversitySummary is not null)
                target.Values.Add("EvidenceDiversitySummary", row.EvidenceDiversitySummary);
            if (row.EvidenceQuality is not null)
                target.Values.Add("EvidenceQuality", row.EvidenceQuality);
            if (row.EvidenceType is not null)
                target.Values.Add("EvidenceType", row.EvidenceType);
            if (row.Explanation is not null)
                target.Values.Add("Explanation", row.Explanation);
            if (row.OccurrenceCount is not null)
                target.Values.Add("OccurrenceCount", row.OccurrenceCount);
            if (row.OutlierRatio is not null)
                target.Values.Add("OutlierRatio", row.OutlierRatio);
            if (row.TransformCount is not null)
                target.Values.Add("TransformCount", row.TransformCount);
            if (row.CorpusRelationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusRelationship, row.CorpusRelationship.Id, index5, "DataQualityCandidateEvidence.CorpusRelationship");
                target.RelationshipIds.Add("CorpusRelationshipId", row.CorpusRelationship.Id);
            }

            if (row.CorpusRelationshipPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusRelationshipPattern, row.CorpusRelationshipPattern.Id, index6, "DataQualityCandidateEvidence.CorpusRelationshipPattern");
                target.RelationshipIds.Add("CorpusRelationshipPatternId", row.CorpusRelationshipPattern.Id);
            }

            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "DataQualityCandidateEvidence.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("DataQualityCandidateEvidence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "DataQualityCandidateJoinPatternLink.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.JoinPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPattern, row.JoinPattern.Id, index25, "DataQualityCandidateJoinPatternLink.JoinPattern");
                target.RelationshipIds.Add("JoinPatternId", row.JoinPattern.Id);
            }

            instance.GetOrCreateEntityRecords("DataQualityCandidateJoinPatternLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BaseObjectName is not null)
                target.Values.Add("BaseObjectName", row.BaseObjectName);
            if (row.PredicateDisplay is not null)
                target.Values.Add("PredicateDisplay", row.PredicateDisplay);
            if (row.PredicateSignature is not null)
                target.Values.Add("PredicateSignature", row.PredicateSignature);
            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "FilterPredicateObservation.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("FilterPredicateObservation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "ForcedUniqueness.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.RowReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowReduction, row.RowReduction.Id, index40, "ForcedUniqueness.RowReduction");
                target.RelationshipIds.Add("RowReductionId", row.RowReduction.Id);
            }

            instance.GetOrCreateEntityRecords("ForcedUniqueness").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "GenerationExclusion.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("GenerationExclusion").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptGroupByClauseId is not null)
                target.Values.Add("MetaTransformScriptGroupByClauseId", row.MetaTransformScriptGroupByClauseId);
            if (row.RowReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowReduction, row.RowReduction.Id, index40, "GroupedExtremaReduction.RowReduction");
                target.RelationshipIds.Add("RowReductionId", row.RowReduction.Id);
            }

            instance.GetOrCreateEntityRecords("GroupedExtremaReduction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "ImpliedForeignKeyMissingReference.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "ImpliedForeignKeyMissingReference.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            instance.GetOrCreateEntityRecords("ImpliedForeignKeyMissingReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "ImpliedJoinFanoutRisk.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "ImpliedJoinFanoutRisk.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            instance.GetOrCreateEntityRecords("ImpliedJoinFanoutRisk").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "ImpliedOutputDuplicateRisk.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "ImpliedOutputDuplicateRisk.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            instance.GetOrCreateEntityRecords("ImpliedOutputDuplicateRisk").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "ImpliedUniqueKeyViolation.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "ImpliedUniqueKeyViolation.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            instance.GetOrCreateEntityRecords("ImpliedUniqueKeyViolation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "IncompleteCompositeJoin.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "IncompleteCompositeJoin.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            if (row.OutlierPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutlierPattern, row.OutlierPattern.Id, index6, "IncompleteCompositeJoin.OutlierPattern");
                target.RelationshipIds.Add("OutlierPatternId", row.OutlierPattern.Id);
            }

            instance.GetOrCreateEntityRecords("IncompleteCompositeJoin").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CorpusRelationshipPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusRelationshipPattern, row.CorpusRelationshipPattern.Id, index6, "InnerJoinAgainstUsuallyOptionalRelationship.CorpusRelationshipPattern");
                target.RelationshipIds.Add("CorpusRelationshipPatternId", row.CorpusRelationshipPattern.Id);
            }

            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "InnerJoinAgainstUsuallyOptionalRelationship.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("InnerJoinAgainstUsuallyOptionalRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.EqualityPredicateCount is not null)
                target.Values.Add("EqualityPredicateCount", row.EqualityPredicateCount);
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "JoinMultiplicityExplosion.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("JoinMultiplicityExplosion").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.EqualityPredicateCount is not null)
                target.Values.Add("EqualityPredicateCount", row.EqualityPredicateCount);
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "JoinOrphan.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("JoinOrphan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "JoinOutlier.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "JoinOutlier.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("JoinOutlier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CanonicalSignature is not null)
                target.Values.Add("CanonicalSignature", row.CanonicalSignature);
            if (row.ContainsEqualityPredicate is not null)
                target.Values.Add("ContainsEqualityPredicate", row.ContainsEqualityPredicate);
            if (row.EqualityPredicateCount is not null)
                target.Values.Add("EqualityPredicateCount", row.EqualityPredicateCount);
            if (row.QualifiedJoinType is not null)
                target.Values.Add("QualifiedJoinType", row.QualifiedJoinType);
            if (row.UnsupportedReason is not null)
                target.Values.Add("UnsupportedReason", row.UnsupportedReason);
            instance.GetOrCreateEntityRecords("JoinPattern").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanComparisonExpressionId is not null)
                target.Values.Add("BooleanComparisonExpressionId", row.BooleanComparisonExpressionId);
            if (row.FirstExpressionDisplay is not null)
                target.Values.Add("FirstExpressionDisplay", row.FirstExpressionDisplay);
            if (row.FirstExpressionId is not null)
                target.Values.Add("FirstExpressionId", row.FirstExpressionId);
            if (row.FirstJoinInputColumnName is not null)
                target.Values.Add("FirstJoinInputColumnName", row.FirstJoinInputColumnName);
            if (row.FirstJoinInputObjectName is not null)
                target.Values.Add("FirstJoinInputObjectName", row.FirstJoinInputObjectName);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SecondExpressionDisplay is not null)
                target.Values.Add("SecondExpressionDisplay", row.SecondExpressionDisplay);
            if (row.SecondExpressionId is not null)
                target.Values.Add("SecondExpressionId", row.SecondExpressionId);
            if (row.SecondJoinInputColumnName is not null)
                target.Values.Add("SecondJoinInputColumnName", row.SecondJoinInputColumnName);
            if (row.SecondJoinInputObjectName is not null)
                target.Values.Add("SecondJoinInputObjectName", row.SecondJoinInputObjectName);
            if (row.JoinPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPattern, row.JoinPattern.Id, index25, "JoinPatternKeyPart.JoinPattern");
                target.RelationshipIds.Add("JoinPatternId", row.JoinPattern.Id);
            }

            instance.GetOrCreateEntityRecords("JoinPatternKeyPart").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InputSide is not null)
                target.Values.Add("InputSide", row.InputSide);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.JoinPatternKeyPart is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternKeyPart, row.JoinPatternKeyPart.Id, index26, "JoinPatternKeyPartInputObjectIdentifierPart.JoinPatternKeyPart");
                target.RelationshipIds.Add("JoinPatternKeyPartId", row.JoinPatternKeyPart.Id);
            }

            instance.GetOrCreateEntityRecords("JoinPatternKeyPartInputObjectIdentifierPart").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CteId is not null)
                target.Values.Add("CteId", row.CteId);
            if (row.CteName is not null)
                target.Values.Add("CteName", row.CteName);
            if (row.FirstTableReferenceId is not null)
                target.Values.Add("FirstTableReferenceId", row.FirstTableReferenceId);
            if (row.JoinTableReferenceId is not null)
                target.Values.Add("JoinTableReferenceId", row.JoinTableReferenceId);
            if (row.QualifiedJoinId is not null)
                target.Values.Add("QualifiedJoinId", row.QualifiedJoinId);
            if (row.QueryExpressionId is not null)
                target.Values.Add("QueryExpressionId", row.QueryExpressionId);
            if (row.QuerySpecificationId is not null)
                target.Values.Add("QuerySpecificationId", row.QuerySpecificationId);
            if (row.ScopePath is not null)
                target.Values.Add("ScopePath", row.ScopePath);
            if (row.SearchConditionBooleanExpressionId is not null)
                target.Values.Add("SearchConditionBooleanExpressionId", row.SearchConditionBooleanExpressionId);
            if (row.SecondTableReferenceId is not null)
                target.Values.Add("SecondTableReferenceId", row.SecondTableReferenceId);
            if (row.TransformScriptId is not null)
                target.Values.Add("TransformScriptId", row.TransformScriptId);
            if (row.TransformScriptName is not null)
                target.Values.Add("TransformScriptName", row.TransformScriptName);
            if (row.JoinPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPattern, row.JoinPattern.Id, index25, "JoinPatternOccurrence.JoinPattern");
                target.RelationshipIds.Add("JoinPatternId", row.JoinPattern.Id);
            }

            instance.GetOrCreateEntityRecords("JoinPatternOccurrence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BaseNamedTableReferenceId is not null)
                target.Values.Add("BaseNamedTableReferenceId", row.BaseNamedTableReferenceId);
            if (row.BaseObjectName is not null)
                target.Values.Add("BaseObjectName", row.BaseObjectName);
            if (row.BaseSchemaObjectNameId is not null)
                target.Values.Add("BaseSchemaObjectNameId", row.BaseSchemaObjectNameId);
            if (row.BaseTableReferenceId is not null)
                target.Values.Add("BaseTableReferenceId", row.BaseTableReferenceId);
            if (row.JoinInputTableReferenceId is not null)
                target.Values.Add("JoinInputTableReferenceId", row.JoinInputTableReferenceId);
            if (row.ResolutionDepth is not null)
                target.Values.Add("ResolutionDepth", row.ResolutionDepth);
            if (row.ResolutionPath is not null)
                target.Values.Add("ResolutionPath", row.ResolutionPath);
            if (row.ResolvedInCteId is not null)
                target.Values.Add("ResolvedInCteId", row.ResolvedInCteId);
            if (row.ResolvedInCteName is not null)
                target.Values.Add("ResolvedInCteName", row.ResolvedInCteName);
            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "JoinPatternOccurrenceBaseTable.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("JoinPatternOccurrenceBaseTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Explanation is not null)
                target.Values.Add("Explanation", row.Explanation);
            if (row.SignalKind is not null)
                target.Values.Add("SignalKind", row.SignalKind);
            if (row.SourceCandidateKind is not null)
                target.Values.Add("SourceCandidateKind", row.SourceCandidateKind);
            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "JoinPatternOccurrenceSignal.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("JoinPatternOccurrenceSignal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CorpusRelationshipPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CorpusRelationshipPattern, row.CorpusRelationshipPattern.Id, index6, "LeftJoinAgainstUsuallyMandatoryRelationship.CorpusRelationshipPattern");
                target.RelationshipIds.Add("CorpusRelationshipPatternId", row.CorpusRelationshipPattern.Id);
            }

            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "LeftJoinAgainstUsuallyMandatoryRelationship.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("LeftJoinAgainstUsuallyMandatoryRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "MinorityColumnEquivalence.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantEquivalence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantEquivalence, row.DominantEquivalence.Id, index3, "MinorityColumnEquivalence.DominantEquivalence");
                target.RelationshipIds.Add("DominantEquivalenceId", row.DominantEquivalence.Id);
            }

            if (row.OutlierEquivalence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutlierEquivalence, row.OutlierEquivalence.Id, index3, "MinorityColumnEquivalence.OutlierEquivalence");
                target.RelationshipIds.Add("OutlierEquivalenceId", row.OutlierEquivalence.Id);
            }

            instance.GetOrCreateEntityRecords("MinorityColumnEquivalence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "MinorityJoinPattern.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "MinorityJoinPattern.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            if (row.OutlierPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutlierPattern, row.OutlierPattern.Id, index6, "MinorityJoinPattern.OutlierPattern");
                target.RelationshipIds.Add("OutlierPatternId", row.OutlierPattern.Id);
            }

            instance.GetOrCreateEntityRecords("MinorityJoinPattern").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BaseObjectName is not null)
                target.Values.Add("BaseObjectName", row.BaseObjectName);
            if (row.CommonPredicateDisplay is not null)
                target.Values.Add("CommonPredicateDisplay", row.CommonPredicateDisplay);
            if (row.CommonPredicateSignature is not null)
                target.Values.Add("CommonPredicateSignature", row.CommonPredicateSignature);
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "MissingCommonFilter.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "MissingCommonFilter.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            if (row.OutlierPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutlierPattern, row.OutlierPattern.Id, index6, "MissingCommonFilter.OutlierPattern");
                target.RelationshipIds.Add("OutlierPatternId", row.OutlierPattern.Id);
            }

            instance.GetOrCreateEntityRecords("MissingCommonFilter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "NonDeterministicRowSelection.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.RowReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowReduction, row.RowReduction.Id, index40, "NonDeterministicRowSelection.RowReduction");
                target.RelationshipIds.Add("RowReductionId", row.RowReduction.Id);
            }

            instance.GetOrCreateEntityRecords("NonDeterministicRowSelection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OuterJoinCount is not null)
                target.Values.Add("OuterJoinCount", row.OuterJoinCount);
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "OuterJoinNullExpansion.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("OuterJoinNullExpansion").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HasDistinct is not null)
                target.Values.Add("HasDistinct", row.HasDistinct);
            if (row.HasGroupBy is not null)
                target.Values.Add("HasGroupBy", row.HasGroupBy);
            if (row.QualifiedJoinCount is not null)
                target.Values.Add("QualifiedJoinCount", row.QualifiedJoinCount);
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "OutputDuplicateRisk.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            instance.GetOrCreateEntityRecords("OutputDuplicateRisk").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPattern, row.JoinPattern.Id, index25, "PhysicalJoinComparison.JoinPattern");
                target.RelationshipIds.Add("JoinPatternId", row.JoinPattern.Id);
            }

            instance.GetOrCreateEntityRecords("PhysicalJoinComparison").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptFunctionCallId is not null)
                target.Values.Add("MetaTransformScriptFunctionCallId", row.MetaTransformScriptFunctionCallId);
            if (row.RowReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowReduction, row.RowReduction.Id, index40, "RankedRowReduction.RowReduction");
                target.RelationshipIds.Add("RowReductionId", row.RowReduction.Id);
            }

            instance.GetOrCreateEntityRecords("RankedRowReduction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InputName is not null)
                target.Values.Add("InputName", row.InputName);
            if (row.MetaTransformScriptQuerySpecificationId is not null)
                target.Values.Add("MetaTransformScriptQuerySpecificationId", row.MetaTransformScriptQuerySpecificationId);
            if (row.MetaTransformScriptTransformScriptId is not null)
                target.Values.Add("MetaTransformScriptTransformScriptId", row.MetaTransformScriptTransformScriptId);
            if (row.PopulationQuerySql is not null)
                target.Values.Add("PopulationQuerySql", row.PopulationQuerySql);
            if (row.TransformScriptName is not null)
                target.Values.Add("TransformScriptName", row.TransformScriptName);
            if (row.WithClauseSql is not null)
                target.Values.Add("WithClauseSql", row.WithClauseSql);
            instance.GetOrCreateEntityRecords("RowReduction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FirstInputName is not null)
                target.Values.Add("FirstInputName", row.FirstInputName);
            if (row.FirstInputSourceSql is not null)
                target.Values.Add("FirstInputSourceSql", row.FirstInputSourceSql);
            if (row.FirstKeyColumnsSql is not null)
                target.Values.Add("FirstKeyColumnsSql", row.FirstKeyColumnsSql);
            if (row.FirstMatchQuerySql is not null)
                target.Values.Add("FirstMatchQuerySql", row.FirstMatchQuerySql);
            if (row.JoinConditionSql is not null)
                target.Values.Add("JoinConditionSql", row.JoinConditionSql);
            if (row.SecondInputName is not null)
                target.Values.Add("SecondInputName", row.SecondInputName);
            if (row.SecondInputSourceSql is not null)
                target.Values.Add("SecondInputSourceSql", row.SecondInputSourceSql);
            if (row.SecondKeyColumnsSql is not null)
                target.Values.Add("SecondKeyColumnsSql", row.SecondKeyColumnsSql);
            if (row.SecondMatchQuerySql is not null)
                target.Values.Add("SecondMatchQuerySql", row.SecondMatchQuerySql);
            if (row.WithClauseSql is not null)
                target.Values.Add("WithClauseSql", row.WithClauseSql);
            if (row.JoinPatternOccurrence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinPatternOccurrence, row.JoinPatternOccurrence.Id, index28, "RowsetJoinComparison.JoinPatternOccurrence");
                target.RelationshipIds.Add("JoinPatternOccurrenceId", row.JoinPatternOccurrence.Id);
            }

            instance.GetOrCreateEntityRecords("RowsetJoinComparison").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataQualityCandidate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataQualityCandidate, row.DataQualityCandidate.Id, index9, "SuspiciousExtraJoinPredicate.DataQualityCandidate");
                target.RelationshipIds.Add("DataQualityCandidateId", row.DataQualityCandidate.Id);
            }

            if (row.DominantPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DominantPattern, row.DominantPattern.Id, index6, "SuspiciousExtraJoinPredicate.DominantPattern");
                target.RelationshipIds.Add("DominantPatternId", row.DominantPattern.Id);
            }

            if (row.OutlierPattern is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutlierPattern, row.OutlierPattern.Id, index6, "SuspiciousExtraJoinPredicate.OutlierPattern");
                target.RelationshipIds.Add("OutlierPatternId", row.OutlierPattern.Id);
            }

            instance.GetOrCreateEntityRecords("SuspiciousExtraJoinPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnName is not null)
                target.Values.Add("ColumnName", row.ColumnName);
            if (row.MetaSchemaFieldId is not null)
                target.Values.Add("MetaSchemaFieldId", row.MetaSchemaFieldId);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ViewOutputPrimaryKey is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ViewOutputPrimaryKey, row.ViewOutputPrimaryKey.Id, index44, "ViewOutputKeyColumn.ViewOutputPrimaryKey");
                target.RelationshipIds.Add("ViewOutputPrimaryKeyId", row.ViewOutputPrimaryKey.Id);
            }

            instance.GetOrCreateEntityRecords("ViewOutputKeyColumn").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaKeyId is not null)
                target.Values.Add("MetaSchemaKeyId", row.MetaSchemaKeyId);
            if (row.MetaTransformScriptTransformScriptId is not null)
                target.Values.Add("MetaTransformScriptTransformScriptId", row.MetaTransformScriptTransformScriptId);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TransformScriptName is not null)
                target.Values.Add("TransformScriptName", row.TransformScriptName);
            if (row.ViewName is not null)
                target.Values.Add("ViewName", row.ViewName);
            if (row.OutputDuplicateRisk is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutputDuplicateRisk, row.OutputDuplicateRisk.Id, index37, "ViewOutputPrimaryKey.OutputDuplicateRisk");
                target.RelationshipIds.Add("OutputDuplicateRiskId", row.OutputDuplicateRisk.Id);
            }

            instance.GetOrCreateEntityRecords("ViewOutputPrimaryKey").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}