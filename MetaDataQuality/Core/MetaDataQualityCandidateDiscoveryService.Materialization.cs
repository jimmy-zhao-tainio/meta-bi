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
        var patterns = new Dictionary<string, JoinPatternAggregate>(StringComparer.Ordinal);
        var occurrenceIds = new EvidenceIds();
        var baseTableIds = new EvidenceIds();
        var filterIds = new EvidenceIds();

        foreach (var scriptEvidence in extracted)
        {
            var script = scriptEvidence.TransformScript;
            var scan = scriptEvidence.Scan;
            MaterializeReductions(model, script, scan.Reductions.Values);

            foreach (var join in scan.JoinLocations.OrderBy(row => row.QualifiedJoinId, StringComparer.Ordinal))
            {
                var signature = BuildJoinPatternSignature(script.Id, join);
                if (!patterns.TryGetValue(signature, out var aggregate))
                {
                    aggregate = new JoinPatternAggregate(AddJoinPattern(model, signature, join));
                    patterns.Add(signature, aggregate);
                }

                var id = occurrenceIds.Allocate($"{script.Id}.JoinPatternOccurrence.{join.QualifiedJoinId}");
                var occurrence = AddJoinOccurrence(model, aggregate.Pattern, script, join, id);
                AddJoinPatternOccurrenceBaseTables(model, occurrence, join.BaseTables, baseTableIds);
                AddFilterPredicateObservations(model, occurrence, join.FilterPredicates, filterIds);
                aggregate.RegisterOccurrence(join);
            }
        }

        AddJoinCandidates(model, patterns.Values);
        return model;
    }

    private static JoinPattern AddJoinPattern(MetaDataQualityModel model, string signature, JoinLocationEvidence join)
    {
        var index = model.JoinPatternList.Count;
        var pattern = new JoinPattern
        {
            Id = index == 0 ? "JoinPattern" : $"JoinPattern.{index}",
            CanonicalSignature = signature,
            QualifiedJoinType = join.QualifiedJoinType,
            ContainsEqualityPredicate = join.EqualityPredicates.Count > 0 ? "true" : "false",
            EqualityPredicateCount = join.EqualityPredicates.Count.ToString(CultureInfo.InvariantCulture),
            UnsupportedReason = join.UnsupportedReason,
        };
        model.JoinPatternList.Add(pattern);
        if (join.IsPhysicalComparison)
        {
            model.PhysicalJoinComparisonList.Add(new PhysicalJoinComparison
            {
                Id = $"{pattern.Id}.PhysicalJoinComparison",
                JoinPattern = pattern,
            });
        }
        AddJoinPatternKeyParts(model, pattern, join.EqualityPredicates, join.IsPhysicalComparison);
        return pattern;
    }

    private static JoinPatternOccurrence AddJoinOccurrence(
        MetaDataQualityModel model, JoinPattern pattern, TransformScript script, JoinLocationEvidence join, string id)
    {
        var occurrence = new JoinPatternOccurrence
        {
            Id = id,
            JoinPattern = pattern,
            TransformScriptId = script.Id,
            TransformScriptName = script.Name,
            QueryExpressionId = join.QueryExpressionId,
            QuerySpecificationId = join.QuerySpecificationId,
            JoinTableReferenceId = join.JoinTableReferenceId,
            QualifiedJoinId = join.QualifiedJoinId,
            SearchConditionBooleanExpressionId = join.SearchConditionBooleanExpressionId,
            FirstTableReferenceId = join.FirstTableReferenceId,
            SecondTableReferenceId = join.SecondTableReferenceId,
            ScopePath = join.ScopePath,
            CteId = join.CteId,
            CteName = join.CteName,
        };
        model.JoinPatternOccurrenceList.Add(occurrence);
        if (join.Rowset is { } rowset)
        {
            rowset.Id = occurrence.Id;
            rowset.JoinPatternOccurrence = occurrence;
            model.RowsetJoinComparisonList.Add(rowset);
        }
        if (join.HasCompleteFilterEvidence)
        {
            model.CompleteOccurrenceFilterScopeList.Add(new CompleteOccurrenceFilterScope
            {
                Id = occurrence.Id,
                JoinPatternOccurrence = occurrence,
            });
        }
        if (join.HasReplayableComparison)
        {
            const string kind = CandidateKinds.JoinMultiplicityExplosion;
            model.JoinPatternOccurrenceSignalList.Add(new JoinPatternOccurrenceSignal
            {
                Id = $"{occurrence.Id}.Signal.{kind}",
                JoinPatternOccurrence = occurrence,
                SignalKind = kind,
                SourceCandidateKind = kind,
                Explanation = "The join comparison can measure matches per left input row.",
            });
        }
        return occurrence;
    }

    private static void AddJoinCandidates(MetaDataQualityModel model, IEnumerable<JoinPatternAggregate> patterns)
    {
        // Join checks have their own sequence, independent of any row reductions already in the model.
        var sequence = 0;
        foreach (var aggregate in patterns.OrderBy(item => item.Pattern.CanonicalSignature, StringComparer.Ordinal))
        {
            if (!aggregate.HasReplayableComparison) continue;

            var pattern = aggregate.Pattern;
            var orphan = AddCandidate(pattern, CandidateKinds.JoinOrphan,
                "Find rows in the right input that have no matching left input at this join.",
                "A required reference in this direction needs confirmation. Later query filters can change the output population.");
            model.JoinOrphanList.Add(new JoinOrphan
            {
                Id = $"{orphan.Id}.JoinOrphan",
                DataQualityCandidate = orphan,
                EqualityPredicateCount = pattern.EqualityPredicateCount,
            });

            var multiplicity = AddCandidate(pattern, CandidateKinds.JoinMultiplicityExplosion,
                "Find left input rows with more than one matching right input row at this join.",
                "Whether multiple matches are valid depends on the intended cardinality. The final output can have a different grain.");
            model.JoinMultiplicityExplosionList.Add(new JoinMultiplicityExplosion
            {
                Id = $"{multiplicity.Id}.JoinMultiplicityExplosion",
                DataQualityCandidate = multiplicity,
                EqualityPredicateCount = pattern.EqualityPredicateCount,
            });

            if (aggregate.OuterJoinOccurrenceCount == 0) continue;

            var outer = AddCandidate(pattern, CandidateKinds.OuterJoinNullExpansion,
                "Find preserved rows for which this outer join supplies NULLs on the other side.",
                "Whether the missing match is allowed depends on the relationship. Later query filters can remove these rows.");
            model.OuterJoinNullExpansionList.Add(new OuterJoinNullExpansion
            {
                Id = $"{outer.Id}.OuterJoinNullExpansion",
                DataQualityCandidate = outer,
                OuterJoinCount = aggregate.OuterJoinOccurrenceCount.ToString(CultureInfo.InvariantCulture),
            });
        }

        DataQualityCandidate AddCandidate(JoinPattern pattern, string kind, string rationale, string assumptions)
        {
            var candidate = new DataQualityCandidate
            {
                Id = $"{kind}.{pattern.Id}.{++sequence}",
                Name = $"{kind}:{pattern.Id}",
                Rationale = rationale,
                Assumptions = assumptions,
            };
            model.DataQualityCandidateList.Add(candidate);
            model.DataQualityCandidateJoinPatternLinkList.Add(new DataQualityCandidateJoinPatternLink
            {
                Id = $"{candidate.Id}.JoinPatternLink.{pattern.Id}",
                DataQualityCandidate = candidate,
                JoinPattern = pattern,
            });
            return candidate;
        }
    }

    private static void AddJoinPatternKeyParts(
        MetaDataQualityModel model,
        JoinPattern joinPattern,
        IReadOnlyList<EqualityPredicateEvidence> equalityPredicates,
        bool isPhysicalComparison)
    {
        for (var i = 0; i < equalityPredicates.Count; i++)
        {
            var predicate = equalityPredicates[i];
            if (string.IsNullOrWhiteSpace(predicate.BooleanComparisonExpressionId)
                || string.IsNullOrWhiteSpace(predicate.FirstExpression.Id)
                || string.IsNullOrWhiteSpace(predicate.SecondExpression.Id))
            {
                continue;
            }

            var keyPart = new JoinPatternKeyPart
            {
                Id = $"{joinPattern.Id}.KeyPart.{i + 1}",
                JoinPattern = joinPattern,
                Ordinal = (i + 1).ToString(),
                BooleanComparisonExpressionId = predicate.BooleanComparisonExpressionId,
                FirstExpressionId = predicate.FirstExpression.Id,
                SecondExpressionId = predicate.SecondExpression.Id,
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
        EvidenceIds baseTableIds)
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

            var baseTableId = baseTableIds.Allocate(
                $"{occurrence.Id}.BaseTable.{baseTable.JoinInputTableReferenceId}.{baseTable.BaseTableReferenceId}");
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

    private static void AddFilterPredicateObservations(
        MetaDataQualityModel model,
        JoinPatternOccurrence occurrence,
        IReadOnlyList<FilterPredicateEvidence> filterPredicates,
        EvidenceIds filterIds)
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

            var rowId = filterIds.Allocate($"{occurrence.Id}.Filter");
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

    private sealed class EvidenceIds
    {
        private readonly HashSet<string> used = new(StringComparer.Ordinal);
        private int suffix;

        public string Allocate(string baseId)
        {
            var id = baseId;
            while (!used.Add(id))
                id = $"{baseId}.{++suffix}";
            return id;
        }
    }

    private sealed class JoinPatternAggregate(JoinPattern pattern)
    {
        public JoinPattern Pattern { get; } = pattern;

        public int OuterJoinOccurrenceCount { get; private set; }

        public bool HasReplayableComparison { get; private set; }

        public void RegisterOccurrence(JoinLocationEvidence evidence)
        {
            if (evidence.QualifiedJoinType == "LeftOuter")
            {
                OuterJoinOccurrenceCount++;
            }

            HasReplayableComparison |= evidence.HasReplayableComparison;
        }
    }
}
