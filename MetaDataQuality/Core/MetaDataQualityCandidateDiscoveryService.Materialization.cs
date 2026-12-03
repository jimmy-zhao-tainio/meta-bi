using MetaDataQuality;
using System.Globalization;
using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private static MetaDataQualityModel MaterializeDataQualityModel(
        IReadOnlyList<ExtractedScriptEvidence> extracted)
    {
        var model = MetaDataQualityModel.CreateEmpty();
        var joinPatternIds = new HashSet<string>(StringComparer.Ordinal);
        var occurrenceIds = new HashSet<string>(StringComparer.Ordinal);
        var occurrenceBaseTableIds = new HashSet<string>(StringComparer.Ordinal);
        var occurrenceSignalIds = new HashSet<string>(StringComparer.Ordinal);
        var filterPredicateObservationIds = new HashSet<string>(StringComparer.Ordinal);
        var keyPartIds = new HashSet<string>(StringComparer.Ordinal);
        var joinPatternBySignature = new Dictionary<string, JoinPatternAggregate>(StringComparer.Ordinal);

        var joinPatternCounter = 0;
        var occurrenceCounter = 0;
        var occurrenceBaseTableCounter = 0;
        var occurrenceSignalCounter = 0;
        var filterPredicateObservationCounter = 0;
        var keyPartCounter = 0;

        foreach (var scriptEvidence in extracted)
        {
            MaterializeReductions(model, scriptEvidence.TransformScript, scriptEvidence.Scan.Reductions.Values);
            MaterializeJoinPatternsForScript(
                model,
                scriptEvidence,
                joinPatternBySignature,
                joinPatternIds,
                occurrenceIds,
                occurrenceBaseTableIds,
                occurrenceSignalIds,
                filterPredicateObservationIds,
                keyPartIds,
                ref joinPatternCounter,
                ref occurrenceCounter,
                ref occurrenceBaseTableCounter,
                ref occurrenceSignalCounter,
                ref filterPredicateObservationCounter,
                ref keyPartCounter);
        }

        var candidateIds = new HashSet<string>(StringComparer.Ordinal);
        var candidateJoinPatternLinkIds = new HashSet<string>(StringComparer.Ordinal);
        var candidateByFingerprint = new Dictionary<string, string>(StringComparer.Ordinal);
        var candidateById = new Dictionary<string, DataQualityCandidate>(StringComparer.Ordinal);
        var candidateCounter = 0;

        foreach (var aggregate in joinPatternBySignature.Values
                     .OrderBy(static item => item.Pattern.CanonicalSignature, StringComparer.Ordinal))
        {
            AddCandidatesForPattern(
                model,
                aggregate,
                candidateIds,
                candidateJoinPatternLinkIds,
                candidateByFingerprint,
                candidateById,
                ref candidateCounter);
        }

        return model;
    }

    private static void MaterializeJoinPatternsForScript(
        MetaDataQualityModel model,
        ExtractedScriptEvidence scriptEvidence,
        IDictionary<string, JoinPatternAggregate> joinPatternBySignature,
        ISet<string> seenJoinPatternIds,
        ISet<string> seenOccurrenceIds,
        ISet<string> seenOccurrenceBaseTableIds,
        ISet<string> seenOccurrenceSignalIds,
        ISet<string> seenFilterPredicateObservationIds,
        ISet<string> seenKeyPartIds,
        ref int joinPatternCounter,
        ref int occurrenceCounter,
        ref int occurrenceBaseTableCounter,
        ref int occurrenceSignalCounter,
        ref int filterPredicateObservationCounter,
        ref int keyPartCounter)
    {
        var script = scriptEvidence.TransformScript;
        var scan = scriptEvidence.Scan;
        if (scan.JoinLocations.Count == 0)
        {
            return;
        }

        foreach (var joinEvidence in scan.JoinLocations.OrderBy(static row => row.QualifiedJoinId, StringComparer.Ordinal))
        {
            if (string.IsNullOrWhiteSpace(joinEvidence.QualifiedJoinId))
            {
                continue;
            }

            var canonicalSignature = BuildJoinPatternSignature(script.Id, joinEvidence);
            if (!joinPatternBySignature.TryGetValue(canonicalSignature, out var aggregate))
            {
                var joinPatternId = BuildUniqueId(
                    seenJoinPatternIds,
                    "JoinPattern",
                    ref joinPatternCounter);
                var joinPattern = new JoinPattern
                {
                    Id = joinPatternId,
                    CanonicalSignature = canonicalSignature,
                    QualifiedJoinType = joinEvidence.QualifiedJoinType,
                    ContainsEqualityPredicate = joinEvidence.ContainsEqualityPredicate ? "true" : "false",
                    EqualityPredicateCount = joinEvidence.EqualityPredicateCount.ToString(),
                    UnsupportedReason = joinEvidence.UnsupportedReason,
                };
                model.JoinPatternList.Add(joinPattern);
                if (joinEvidence.IsPhysicalComparison)
                {
                    model.PhysicalJoinComparisonList.Add(new PhysicalJoinComparison
                    {
                        Id = $"{joinPattern.Id}.PhysicalJoinComparison",
                        JoinPattern = joinPattern,
                    });
                }
                aggregate = new JoinPatternAggregate(joinPattern);
                joinPatternBySignature.Add(canonicalSignature, aggregate);

                AddJoinPatternKeyParts(
                    model,
                    joinPattern,
                    joinEvidence.EqualityPredicates,
                    joinEvidence.IsPhysicalComparison,
                    seenKeyPartIds,
                    ref keyPartCounter);
            }

            var occurrenceId = BuildUniqueId(
                seenOccurrenceIds,
                $"{script.Id}.JoinPatternOccurrence.{joinEvidence.QualifiedJoinId}",
                ref occurrenceCounter);
            var occurrence = new JoinPatternOccurrence
            {
                Id = occurrenceId,
                JoinPattern = aggregate.Pattern,
                TransformScriptId = script.Id,
                TransformScriptName = script.Name,
                QueryExpressionId = joinEvidence.QueryExpressionId,
                QuerySpecificationId = joinEvidence.QuerySpecificationId,
                JoinTableReferenceId = joinEvidence.JoinTableReferenceId,
                QualifiedJoinId = joinEvidence.QualifiedJoinId,
                SearchConditionBooleanExpressionId = joinEvidence.SearchConditionBooleanExpressionId,
                FirstTableReferenceId = joinEvidence.FirstTableReferenceId,
                SecondTableReferenceId = joinEvidence.SecondTableReferenceId,
                ScopePath = joinEvidence.ScopePath,
                CteId = joinEvidence.CteId,
                CteName = joinEvidence.CteName,
            };
            model.JoinPatternOccurrenceList.Add(occurrence);
            if (joinEvidence.Rowset is { } rowset)
            {
                rowset.Id = occurrence.Id;
                rowset.JoinPatternOccurrence = occurrence;
                model.RowsetJoinComparisonList.Add(rowset);
            }
            if (joinEvidence.HasCompleteFilterEvidence)
            {
                model.CompleteOccurrenceFilterScopeList.Add(new CompleteOccurrenceFilterScope
                {
                    Id = occurrence.Id,
                    JoinPatternOccurrence = occurrence,
                });
            }

            AddJoinPatternOccurrenceBaseTables(
                model,
                occurrence,
                joinEvidence.BaseTables,
                seenOccurrenceBaseTableIds,
                ref occurrenceBaseTableCounter);

            AddJoinPatternOccurrenceSignals(
                model,
                occurrence,
                joinEvidence,
                seenOccurrenceSignalIds,
                ref occurrenceSignalCounter);
            AddFilterPredicateObservations(
                model,
                occurrence,
                joinEvidence.FilterPredicates,
                seenFilterPredicateObservationIds,
                ref filterPredicateObservationCounter);

            aggregate.RegisterOccurrence(joinEvidence);
        }
    }

    private static void AddCandidatesForPattern(
        MetaDataQualityModel model,
        JoinPatternAggregate aggregate,
        ISet<string> seenCandidateIds,
        ISet<string> seenCandidateJoinPatternLinkIds,
        IDictionary<string, string> candidateByFingerprint,
        IDictionary<string, DataQualityCandidate> candidateById,
        ref int candidateCounter)
    {
        var joinPatternIds = new[] { aggregate.Pattern.Id };
        if (aggregate.HasPotentialRelationship)
        {
            AddJoinOrphanCandidate(
                model,
                aggregate,
                joinPatternIds,
                seenCandidateIds,
                seenCandidateJoinPatternLinkIds,
                candidateByFingerprint,
                candidateById,
                ref candidateCounter);

            AddJoinMultiplicityExplosionCandidate(
                model,
                aggregate,
                joinPatternIds,
                seenCandidateIds,
                seenCandidateJoinPatternLinkIds,
                candidateByFingerprint,
                candidateById,
                ref candidateCounter);
        }

        if (aggregate.HasPotentialRelationship && aggregate.OuterJoinOccurrenceCount > 0)
        {
            AddOuterJoinNullExpansionCandidate(
                model,
                aggregate,
                joinPatternIds,
                seenCandidateIds,
                seenCandidateJoinPatternLinkIds,
                candidateByFingerprint,
                candidateById,
                ref candidateCounter);
        }

        if (aggregate.HasPotentialRelationship && aggregate.HasOccurrenceWithoutDistinctOrGroupBy)
        {
            AddOutputDuplicateRiskCandidate(
                model,
                aggregate,
                joinPatternIds,
                seenCandidateIds,
                seenCandidateJoinPatternLinkIds,
                candidateByFingerprint,
                candidateById,
                ref candidateCounter);
        }
    }

    private static void AddJoinOrphanCandidate(
        MetaDataQualityModel model,
        JoinPatternAggregate aggregate,
        IReadOnlyList<string> joinPatternIds,
        ISet<string> seenCandidateIds,
        ISet<string> seenCandidateJoinPatternLinkIds,
        IDictionary<string, string> candidateByFingerprint,
        IDictionary<string, DataQualityCandidate> candidateById,
        ref int candidateCounter)
    {
        var upsert = AddCandidate(
            model,
            aggregate,
            CandidateKinds.JoinOrphan,
            "Find rows in the right input that have no matching left input at this join.",
            "A required reference in this direction needs confirmation. Later query filters can change the output population.",
            joinPatternIds,
            seenCandidateIds,
            seenCandidateJoinPatternLinkIds,
            candidateByFingerprint,
            candidateById,
            ref candidateCounter);
        if (!upsert.IsNew)
        {
            return;
        }

        model.JoinOrphanList.Add(new JoinOrphan
        {
            Id = $"{upsert.Candidate.Id}.JoinOrphan",
            DataQualityCandidate = upsert.Candidate,
            EqualityPredicateCount = aggregate.MaxEqualityPredicateCount.ToString(),
        });
    }

    private static void AddOuterJoinNullExpansionCandidate(
        MetaDataQualityModel model,
        JoinPatternAggregate aggregate,
        IReadOnlyList<string> joinPatternIds,
        ISet<string> seenCandidateIds,
        ISet<string> seenCandidateJoinPatternLinkIds,
        IDictionary<string, string> candidateByFingerprint,
        IDictionary<string, DataQualityCandidate> candidateById,
        ref int candidateCounter)
    {
        var upsert = AddCandidate(
            model,
            aggregate,
            CandidateKinds.OuterJoinNullExpansion,
            "Find preserved rows for which this outer join supplies NULLs on the other side.",
            "Whether the missing match is allowed depends on the relationship. Later query filters can remove these rows.",
            joinPatternIds,
            seenCandidateIds,
            seenCandidateJoinPatternLinkIds,
            candidateByFingerprint,
            candidateById,
            ref candidateCounter);
        if (!upsert.IsNew)
        {
            return;
        }

        model.OuterJoinNullExpansionList.Add(new OuterJoinNullExpansion
        {
            Id = $"{upsert.Candidate.Id}.OuterJoinNullExpansion",
            DataQualityCandidate = upsert.Candidate,
            OuterJoinCount = aggregate.OuterJoinOccurrenceCount.ToString(),
        });
    }

    private static void AddJoinMultiplicityExplosionCandidate(
        MetaDataQualityModel model,
        JoinPatternAggregate aggregate,
        IReadOnlyList<string> joinPatternIds,
        ISet<string> seenCandidateIds,
        ISet<string> seenCandidateJoinPatternLinkIds,
        IDictionary<string, string> candidateByFingerprint,
        IDictionary<string, DataQualityCandidate> candidateById,
        ref int candidateCounter)
    {
        if (!aggregate.HasOccurrenceWithoutRightDetailProjection)
        {
            return;
        }

        var upsert = AddCandidate(
            model,
            aggregate,
            CandidateKinds.JoinMultiplicityExplosion,
            "Find left input rows with more than one matching right input row at this join.",
            "Whether multiple matches are valid depends on the intended cardinality. The final output can have a different grain.",
            joinPatternIds,
            seenCandidateIds,
            seenCandidateJoinPatternLinkIds,
            candidateByFingerprint,
            candidateById,
            ref candidateCounter);
        if (!upsert.IsNew)
        {
            return;
        }

        model.JoinMultiplicityExplosionList.Add(new JoinMultiplicityExplosion
        {
            Id = $"{upsert.Candidate.Id}.JoinMultiplicityExplosion",
            DataQualityCandidate = upsert.Candidate,
            EqualityPredicateCount = aggregate.MaxEqualityPredicateCount.ToString(),
        });
    }

    private static void AddOutputDuplicateRiskCandidate(
        MetaDataQualityModel model,
        JoinPatternAggregate aggregate,
        IReadOnlyList<string> joinPatternIds,
        ISet<string> seenCandidateIds,
        ISet<string> seenCandidateJoinPatternLinkIds,
        IDictionary<string, string> candidateByFingerprint,
        IDictionary<string, DataQualityCandidate> candidateById,
        ref int candidateCounter)
    {
        var upsert = AddCandidate(
            model,
            aggregate,
            CandidateKinds.OutputDuplicateRisk,
            "A join can repeat the key that should identify one output row. For example, the same order number may occur twice in an output that should have one row per order.",
            "Candidate key selection requires user confirmation.",
            joinPatternIds,
            seenCandidateIds,
            seenCandidateJoinPatternLinkIds,
            candidateByFingerprint,
            candidateById,
            ref candidateCounter);
        if (!upsert.IsNew)
        {
            return;
        }

        model.OutputDuplicateRiskList.Add(new OutputDuplicateRisk
        {
            Id = $"{upsert.Candidate.Id}.OutputDuplicateRisk",
            DataQualityCandidate = upsert.Candidate,
            QualifiedJoinCount = aggregate.QualifiedJoinOccurrenceCount.ToString(),
            HasDistinct = aggregate.AnyOccurrenceHasDistinct ? "true" : "false",
            HasGroupBy = aggregate.AnyOccurrenceHasGroupBy ? "true" : "false",
        });
    }

    private static CandidateUpsertResult AddCandidate(
        MetaDataQualityModel model,
        JoinPatternAggregate aggregate,
        string kind,
        string rationale,
        string assumptions,
        IReadOnlyList<string> joinPatternIds,
        ISet<string> seenCandidateIds,
        ISet<string> seenCandidateJoinPatternLinkIds,
        IDictionary<string, string> candidateByFingerprint,
        IDictionary<string, DataQualityCandidate> candidateById,
        ref int candidateCounter)
    {
        var fingerprint = BuildCandidateFingerprint(kind, joinPatternIds);
        if (candidateByFingerprint.TryGetValue(fingerprint, out var existingCandidateId)
            && candidateById.TryGetValue(existingCandidateId, out var existingCandidate))
        {
            AddCandidateJoinPatternLinks(
                model,
                existingCandidate,
                joinPatternIds,
                seenCandidateJoinPatternLinkIds);
            return new CandidateUpsertResult(existingCandidate, IsNew: false);
        }

        candidateCounter++;
        var candidateId = BuildUniqueId(
            seenCandidateIds,
            $"{kind}.{aggregate.Pattern.Id}.{candidateCounter}",
            ref candidateCounter);
        var nonExecutableReason = kind switch
        {
            CandidateKinds.OutputDuplicateRisk => "To check for duplicates, define which output rows to check and which columns should uniquely identify each row.",
            CandidateKinds.OuterJoinNullExpansion when aggregate.Pattern.QualifiedJoinType != "LeftOuter" =>
                "The outer join's preserved-side orientation is unsupported by this check.",
            _ => aggregate.Pattern.UnsupportedReason,
        };
        var candidate = new DataQualityCandidate
        {
            Id = candidateId,
            Name = $"{kind}:{aggregate.Pattern.Id}",
            Status = nonExecutableReason is null ? CandidateStatuses.Discovered : CandidateStatuses.NonExecutable,
            NonExecutableReason = nonExecutableReason,
            Rationale = rationale,
            Assumptions = assumptions,
        };
        model.DataQualityCandidateList.Add(candidate);
        candidateByFingerprint[fingerprint] = candidate.Id;
        candidateById[candidate.Id] = candidate;
        AddCandidateJoinPatternLinks(
            model,
            candidate,
            joinPatternIds,
            seenCandidateJoinPatternLinkIds);

        return new CandidateUpsertResult(candidate, IsNew: true);
    }

    private static void AddJoinPatternKeyParts(
        MetaDataQualityModel model,
        JoinPattern joinPattern,
        IReadOnlyList<EqualityPredicateEvidence> equalityPredicates,
        bool isPhysicalComparison,
        ISet<string> seenKeyPartIds,
        ref int keyPartCounter)
    {
        for (var i = 0; i < equalityPredicates.Count; i++)
        {
            var predicate = equalityPredicates[i];
            if (string.IsNullOrWhiteSpace(predicate.BooleanComparisonExpressionId)
                || string.IsNullOrWhiteSpace(predicate.FirstExpressionId)
                || string.IsNullOrWhiteSpace(predicate.SecondExpressionId))
            {
                continue;
            }

            var keyPartId = BuildUniqueId(
                seenKeyPartIds,
                $"{joinPattern.Id}.KeyPart.{i + 1}",
                ref keyPartCounter);
            var keyPart = new JoinPatternKeyPart
            {
                Id = keyPartId,
                JoinPattern = joinPattern,
                Ordinal = (i + 1).ToString(),
                BooleanComparisonExpressionId = predicate.BooleanComparisonExpressionId,
                FirstExpressionId = predicate.FirstExpressionId,
                SecondExpressionId = predicate.SecondExpressionId,
                FirstExpressionDisplay = predicate.FirstExpressionDisplay,
                SecondExpressionDisplay = predicate.SecondExpressionDisplay,
                FirstJoinInputColumnName = isPhysicalComparison ? predicate.FirstJoinInputColumnName : null,
                SecondJoinInputColumnName = isPhysicalComparison ? predicate.SecondJoinInputColumnName : null,
                FirstJoinInputObjectName = isPhysicalComparison ? predicate.FirstJoinInputObjectName : null,
                SecondJoinInputObjectName = isPhysicalComparison ? predicate.SecondJoinInputObjectName : null,
            };
            model.JoinPatternKeyPartList.Add(keyPart);
            AddJoinInputObjectIdentifierParts(
                model,
                keyPart,
                "First",
                predicate.FirstJoinInputObjectIdentifierParts);
            AddJoinInputObjectIdentifierParts(
                model,
                keyPart,
                "Second",
                predicate.SecondJoinInputObjectIdentifierParts);
        }
    }

    private static void AddJoinInputObjectIdentifierParts(
        MetaDataQualityModel model,
        JoinPatternKeyPart keyPart,
        string inputSide,
        IReadOnlyList<string> values)
    {
        for (var index = 0; index < values.Count; index++)
        {
            model.JoinPatternKeyPartInputObjectIdentifierPartList.Add(
                new JoinPatternKeyPartInputObjectIdentifierPart
                {
                    Id = $"{keyPart.Id}.{inputSide}ObjectPart.{index + 1}",
                    JoinPatternKeyPart = keyPart,
                    InputSide = inputSide,
                    Ordinal = index.ToString(CultureInfo.InvariantCulture),
                    Value = values[index],
                });
        }
    }

    private static void AddJoinPatternOccurrenceBaseTables(
        MetaDataQualityModel model,
        JoinPatternOccurrence occurrence,
        IReadOnlyList<BaseTableEvidence> baseTables,
        ISet<string> seenOccurrenceBaseTableIds,
        ref int occurrenceBaseTableCounter)
    {
        var dedupe = new HashSet<string>(StringComparer.Ordinal);
        foreach (var baseTable in baseTables)
        {
            var dedupeKey = string.Join(
                "|",
                baseTable.JoinInputTableReferenceId,
                baseTable.BaseTableReferenceId,
                baseTable.BaseNamedTableReferenceId,
                baseTable.BaseSchemaObjectNameId,
                baseTable.BaseObjectName,
                baseTable.ResolutionPath);
            if (!dedupe.Add(dedupeKey))
            {
                continue;
            }

            var baseTableId = BuildUniqueId(
                seenOccurrenceBaseTableIds,
                $"{occurrence.Id}.BaseTable.{baseTable.JoinInputTableReferenceId}.{baseTable.BaseTableReferenceId}",
                ref occurrenceBaseTableCounter);
            model.JoinPatternOccurrenceBaseTableList.Add(new JoinPatternOccurrenceBaseTable
            {
                Id = baseTableId,
                JoinPatternOccurrence = occurrence,
                JoinInputTableReferenceId = baseTable.JoinInputTableReferenceId,
                BaseTableReferenceId = baseTable.BaseTableReferenceId,
                BaseNamedTableReferenceId = baseTable.BaseNamedTableReferenceId,
                BaseSchemaObjectNameId = baseTable.BaseSchemaObjectNameId,
                BaseObjectName = baseTable.BaseObjectName,
                ResolutionDepth = baseTable.ResolutionDepth.ToString(),
                ResolutionPath = baseTable.ResolutionPath,
                ResolvedInCteId = baseTable.ResolvedInCteId,
                ResolvedInCteName = baseTable.ResolvedInCteName,
            });
        }
    }

    private static void AddJoinPatternOccurrenceSignals(
        MetaDataQualityModel model,
        JoinPatternOccurrence occurrence,
        JoinLocationEvidence joinEvidence,
        ISet<string> seenOccurrenceSignalIds,
        ref int occurrenceSignalCounter)
    {
        var riskSignals = ResolveUnsuppressedRiskSignals(joinEvidence);
        if (!riskSignals.HasAny)
        {
            return;
        }

        if (riskSignals.JoinMultiplicityExplosion)
        {
            AddJoinPatternOccurrenceSignal(
                model,
                occurrence,
                CandidateKinds.JoinMultiplicityExplosion,
                "Unsuppressed transform-scope row-multiplication risk signal.",
                seenOccurrenceSignalIds,
                ref occurrenceSignalCounter);
        }

        if (riskSignals.OutputDuplicateRisk)
        {
            AddJoinPatternOccurrenceSignal(
                model,
                occurrence,
                CandidateKinds.OutputDuplicateRisk,
                "Unsuppressed transform-scope duplicate-output risk signal.",
                seenOccurrenceSignalIds,
                ref occurrenceSignalCounter);
        }
    }

    private static void AddJoinPatternOccurrenceSignal(
        MetaDataQualityModel model,
        JoinPatternOccurrence occurrence,
        string signalKind,
        string explanation,
        ISet<string> seenOccurrenceSignalIds,
        ref int occurrenceSignalCounter)
    {
        var signalId = BuildUniqueId(
            seenOccurrenceSignalIds,
            $"{occurrence.Id}.Signal.{signalKind}",
            ref occurrenceSignalCounter);
        model.JoinPatternOccurrenceSignalList.Add(new JoinPatternOccurrenceSignal
        {
            Id = signalId,
            JoinPatternOccurrence = occurrence,
            SignalKind = signalKind,
            SourceCandidateKind = signalKind,
            Explanation = explanation,
        });
    }

    private static void AddFilterPredicateObservations(
        MetaDataQualityModel model,
        JoinPatternOccurrence occurrence,
        IReadOnlyList<FilterPredicateEvidence> filterPredicates,
        ISet<string> seenFilterPredicateObservationIds,
        ref int filterPredicateObservationCounter)
    {
        if (filterPredicates.Count == 0)
        {
            return;
        }

        var dedupe = new HashSet<(string BaseObjectName, string PredicateSignature)>();
        foreach (var predicate in filterPredicates
                     .Where(static row => !string.IsNullOrWhiteSpace(row.BaseObjectName)
                                          && !string.IsNullOrWhiteSpace(row.PredicateSignature)
                                          && !string.IsNullOrWhiteSpace(row.PredicateDisplay))
                     .OrderBy(static row => row.BaseObjectName, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(static row => row.PredicateSignature, StringComparer.Ordinal))
        {
            if (!dedupe.Add((predicate.BaseObjectName, predicate.PredicateSignature)))
            {
                continue;
            }

            var rowId = BuildUniqueId(
                seenFilterPredicateObservationIds,
                $"{occurrence.Id}.Filter",
                ref filterPredicateObservationCounter);
            model.FilterPredicateObservationList.Add(new FilterPredicateObservation
            {
                Id = rowId,
                JoinPatternOccurrence = occurrence,
                BaseObjectName = predicate.BaseObjectName,
                PredicateSignature = predicate.PredicateSignature,
                PredicateDisplay = predicate.PredicateDisplay,
            });
        }
    }

    private static OccurrenceRiskSignals ResolveUnsuppressedRiskSignals(JoinLocationEvidence evidence)
    {
        var unsuppressedJoinMultiplicity =
            evidence.HasPotentialRelationship
            && (!evidence.IsPhysicalComparison || !evidence.ProjectsRightDetailColumn);
        var unsuppressedOutputDuplicate =
            unsuppressedJoinMultiplicity
            && !evidence.HasGroupBy
            && !evidence.HasDistinct;

        return new OccurrenceRiskSignals(
            unsuppressedJoinMultiplicity,
            unsuppressedOutputDuplicate);
    }

    private static void AddCandidateJoinPatternLinks(
        MetaDataQualityModel model,
        DataQualityCandidate candidate,
        IReadOnlyList<string> joinPatternIds,
        ISet<string> seenCandidateJoinPatternLinkIds)
    {
        var existingPairs = model.DataQualityCandidateJoinPatternLinkList
            .Select(static row => $"{row.DataQualityCandidate.Id}|{row.JoinPattern.Id}")
            .ToHashSet(StringComparer.Ordinal);

        var linkCounter = 0;
        foreach (var joinPatternId in joinPatternIds
                     .Where(static value => !string.IsNullOrWhiteSpace(value))
                     .Distinct(StringComparer.Ordinal))
        {
            var pairKey = $"{candidate.Id}|{joinPatternId}";
            if (existingPairs.Contains(pairKey))
            {
                continue;
            }

            var joinPattern = model.JoinPatternList.FirstOrDefault(row => string.Equals(row.Id, joinPatternId, StringComparison.Ordinal))
                ?? throw new InvalidOperationException($"Join pattern '{joinPatternId}' was not found while creating candidate links.");
            var linkId = BuildUniqueId(
                seenCandidateJoinPatternLinkIds,
                $"{candidate.Id}.JoinPatternLink.{joinPatternId}",
                ref linkCounter);
            model.DataQualityCandidateJoinPatternLinkList.Add(new DataQualityCandidateJoinPatternLink
            {
                Id = linkId,
                DataQualityCandidate = candidate,
                JoinPattern = joinPattern,
            });
            existingPairs.Add(pairKey);
        }
    }

    private static string BuildCandidateFingerprint(
        string kind,
        IReadOnlyList<string> joinPatternIds)
    {
        var patternPart = joinPatternIds
            .Where(static value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(static value => value, StringComparer.Ordinal)
            .ToArray();
        var anchors = patternPart.Length == 0
            ? "(none)"
            : string.Join("||", patternPart);
        return $"{kind}|{anchors}";
    }

    private static string BuildJoinPatternSignature(string scriptId, JoinLocationEvidence evidence)
    {
        if (!evidence.IsPhysicalComparison)
        {
            return $"occurrence:{SignaturePart(scriptId)}{SignaturePart(evidence.QualifiedJoinId)}";
        }

        var firstKey = evidence.EqualityPredicates[0];
        var keyParts = evidence.EqualityPredicates
            .Select(predicate => SignaturePart(predicate.FirstJoinInputColumnName) + SignaturePart(predicate.SecondJoinInputColumnName))
            .Order(StringComparer.Ordinal);
        return "physical:" + SignaturePart(evidence.QualifiedJoinType)
            + SignaturePart(firstKey.FirstJoinInputObjectName)
            + SignaturePart(firstKey.SecondJoinInputObjectName)
            + SignaturePart(string.Concat(firstKey.FirstJoinInputObjectIdentifierParts.Select(SignaturePart)))
            + SignaturePart(string.Concat(firstKey.SecondJoinInputObjectIdentifierParts.Select(SignaturePart)))
            + string.Concat(keyParts);
    }

    private static string SignaturePart(string value) =>
        value.Length.ToString(CultureInfo.InvariantCulture) + ":" + value;

    private static string BuildUniqueId(
        ISet<string> seenIds,
        string baseId,
        ref int counter)
    {
        if (seenIds.Add(baseId))
        {
            return baseId;
        }

        while (true)
        {
            counter++;
            var withSuffix = $"{baseId}.{counter}";
            if (seenIds.Add(withSuffix))
            {
                return withSuffix;
            }
        }
    }

    private static bool IsOuterJoin(string qualifiedJoinType)
    {
        return string.Equals(qualifiedJoinType, "LeftOuter", StringComparison.OrdinalIgnoreCase)
               || string.Equals(qualifiedJoinType, "RightOuter", StringComparison.OrdinalIgnoreCase)
               || string.Equals(qualifiedJoinType, "FullOuter", StringComparison.OrdinalIgnoreCase);
    }

    private sealed class JoinPatternAggregate
    {
        public JoinPatternAggregate(JoinPattern pattern)
        {
            Pattern = pattern;
            ContainsEqualityPredicate = string.Equals(
                pattern.ContainsEqualityPredicate,
                "true",
                StringComparison.OrdinalIgnoreCase);
            MaxEqualityPredicateCount = int.TryParse(pattern.EqualityPredicateCount, out var parsed)
                ? parsed
                : 0;
        }

        public JoinPattern Pattern { get; }

        public bool ContainsEqualityPredicate { get; }

        public int QualifiedJoinOccurrenceCount { get; private set; }

        public int OuterJoinOccurrenceCount { get; private set; }

        public int MaxEqualityPredicateCount { get; private set; }

        public bool AnyOccurrenceHasGroupBy { get; private set; }

        public bool AnyOccurrenceHasDistinct { get; private set; }

        public bool HasOccurrenceWithoutDistinctOrGroupBy { get; private set; }

        public bool HasOccurrenceWithoutRightDetailProjection { get; private set; }

        public bool HasPotentialRelationship { get; private set; }

        public void RegisterOccurrence(JoinLocationEvidence evidence)
        {
            QualifiedJoinOccurrenceCount++;
            if (IsOuterJoin(evidence.QualifiedJoinType))
            {
                OuterJoinOccurrenceCount++;
            }

            if (evidence.EqualityPredicateCount > MaxEqualityPredicateCount)
            {
                MaxEqualityPredicateCount = evidence.EqualityPredicateCount;
            }

            HasPotentialRelationship |= evidence.HasPotentialRelationship;

            if (evidence.HasGroupBy)
            {
                AnyOccurrenceHasGroupBy = true;
            }

            if (evidence.HasDistinct)
            {
                AnyOccurrenceHasDistinct = true;
            }

            var riskSignals = ResolveUnsuppressedRiskSignals(evidence);
            if (riskSignals.JoinMultiplicityExplosion)
            {
                HasOccurrenceWithoutRightDetailProjection = true;
            }

            if (riskSignals.OutputDuplicateRisk)
            {
                HasOccurrenceWithoutDistinctOrGroupBy = true;
            }
        }
    }

    private readonly record struct OccurrenceRiskSignals(
        bool JoinMultiplicityExplosion,
        bool OutputDuplicateRisk)
    {
        public bool HasAny => JoinMultiplicityExplosion || OutputDuplicateRisk;
    }

    private readonly record struct CandidateUpsertResult(
        DataQualityCandidate Candidate,
        bool IsNew);
}
