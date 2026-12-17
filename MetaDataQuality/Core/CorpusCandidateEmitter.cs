using System.Globalization;
using MetaDataQuality;

namespace MetaDataQuality.Core;

internal sealed class CorpusCandidateEmitter(
    MetaDataQualityModel model, CorpusInferenceOptions options, CorpusInferenceIdAllocator ids)
{
    private readonly HashSet<JoinPatternOccurrence> fanout = model.JoinPatternOccurrenceSignalList
        .Where(row => row.SignalKind == CandidateKinds.JoinMultiplicityExplosion)
        .Select(row => row.JoinPatternOccurrence).ToHashSet();
    private readonly HashSet<JoinPatternOccurrence> completeFilters = model.CompleteOccurrenceFilterScopeList
        .Select(row => row.JoinPatternOccurrence).ToHashSet();
    private readonly ILookup<JoinPatternOccurrence, FilterPredicateObservation> filters = model.FilterPredicateObservationList
        .Where(row => !string.IsNullOrWhiteSpace(row.BaseObjectName) && !string.IsNullOrWhiteSpace(row.PredicateSignature))
        .ToLookup(row => row.JoinPatternOccurrence);

    public void Emit(
        IReadOnlyList<MaterializedRelationship> relationships,
        IReadOnlyList<MaterializedColumnEquivalence> columns)
    {
        foreach (var relationship in relationships)
        {
            EmitRelationshipChecks(relationship);
            foreach (var pattern in relationship.Patterns)
                EmitOptionalityCheck(pattern);
        }
        EmitColumnChecks(relationships, columns);
    }

    private void EmitRelationshipChecks(MaterializedRelationship relationship)
    {
        var total = relationship.Aggregate.OccurrenceCount;
        if (total < options.MinTablePairOccurrenceCount
            || relationship.Aggregate.TransformScriptIds.Count < options.MinTablePairTransformCount)
            return;

        var dominant = relationship.Patterns
            .OrderByDescending(pattern => pattern.OccurrenceCount)
            .ThenByDescending(pattern => pattern.TransformCount)
            .ThenBy(pattern => pattern.Row.CanonicalKeyPartSetSignature, StringComparer.Ordinal)
            .First();
        var ratio = dominant.OccurrenceCount / (double)total;
        if (dominant.OccurrenceCount < options.DominantPatternMinOccurrenceCount || ratio < options.DominantPatternMinRatio)
            return;

        dominant.Row.IsDominant = "true";
        CommonFilter[]? commonFilters = null;
        foreach (var outlier in relationship.Patterns)
        {
            if (outlier == dominant) continue;
            var outlierRatio = outlier.OccurrenceCount / (double)total;
            if (outlierRatio > options.MinorityPatternMaxRatio) continue;

            EmitPatternChecks(dominant, outlier, ratio, outlierRatio);
            if (outlier.Aggregate.Observations.All(row => completeFilters.Contains(row.Occurrence)))
            {
                commonFilters ??= CommonFilters(dominant);
                foreach (var filter in commonFilters)
                    EmitMissingFilter(dominant, outlier, filter);
            }
        }

        if (total >= options.MinRelationshipOccurrenceCount
            && relationship.Aggregate.TransformScriptIds.Count >= options.MinRelationshipTransformCount
            && ratio >= options.MinConsensusRatio
            && dominant.OccurrenceCount >= options.MinDominantPatternOccurrenceCount)
        {
            EmitLookupChecks(dominant, ratio);
            EmitFanoutCheck(dominant, ratio);
        }
    }

    private void EmitPatternChecks(MaterializedPattern dominant, MaterializedPattern outlier,
        double consensusRatio, double outlierRatio)
    {
        var target = $"{outlier.Row.CorpusRelationship.Id}:{outlier.Row.Id}";
        var evidence = new Evidence(outlier.Row.CorpusRelationship, outlier.Row, 2,
            outlier.OccurrenceCount, outlier.TransformCount, consensusRatio, outlierRatio);
        var minority = AddCandidate(CandidateKinds.MinorityJoinPattern, target,
            "A minority join pattern was found for a relationship with strong corpus consensus.",
            "Consensus reflects observed transform usage and may still include intentional exceptions.",
            evidence, "RelationshipConsensusMinority",
            $"Outlier pattern '{outlier.Row.CanonicalKeyPartSetSignature}' differs from dominant pattern '{dominant.Row.CanonicalKeyPartSetSignature}'.");
        model.MinorityJoinPatternList.Add(new MinorityJoinPattern
        {
            Id = ids.Next(CandidateKinds.MinorityJoinPattern), DataQualityCandidate = minority,
            DominantPattern = dominant.Row, OutlierPattern = outlier.Row,
        });

        if (dominant.Aggregate.KeyParts.Count >= 2 && outlier.Aggregate.KeyParts.IsProperSubsetOf(dominant.Aggregate.KeyParts))
        {
            var incomplete = AddCandidate(CandidateKinds.IncompleteCompositeJoin, target,
                "A join pattern omits key parts from the dominant composite relationship pattern.",
                "Missing key parts can be intentional only when grain semantics differ by design.",
                evidence, "RelationshipConsensusIncompleteComposite",
                $"Outlier pattern '{outlier.Row.CanonicalKeyPartSetSignature}' is a strict subset of dominant composite pattern '{dominant.Row.CanonicalKeyPartSetSignature}'.");
            model.IncompleteCompositeJoinList.Add(new IncompleteCompositeJoin
            {
                Id = ids.Next(CandidateKinds.IncompleteCompositeJoin), DataQualityCandidate = incomplete,
                DominantPattern = dominant.Row, OutlierPattern = outlier.Row,
            });
        }
        else if (dominant.Aggregate.KeyParts.IsProperSubsetOf(outlier.Aggregate.KeyParts))
        {
            var extra = AddCandidate(CandidateKinds.SuspiciousExtraJoinPredicate, target,
                "A join pattern adds predicates beyond the dominant relationship pattern.",
                "Extra predicates can be intentional filters and should be reviewed for accidental row loss.",
                evidence, "RelationshipConsensusSuspiciousExtra",
                $"Outlier pattern '{outlier.Row.CanonicalKeyPartSetSignature}' is a strict superset of dominant pattern '{dominant.Row.CanonicalKeyPartSetSignature}'.");
            model.SuspiciousExtraJoinPredicateList.Add(new SuspiciousExtraJoinPredicate
            {
                Id = ids.Next(CandidateKinds.SuspiciousExtraJoinPredicate), DataQualityCandidate = extra,
                DominantPattern = dominant.Row, OutlierPattern = outlier.Row,
            });
        }
    }

    private sealed record CommonFilter(FilterPredicateObservation Predicate, double Ratio);

    private CommonFilter[] CommonFilters(MaterializedPattern dominant)
    {
        if (!dominant.Aggregate.Observations.All(row => completeFilters.Contains(row.Occurrence))) return [];

        var common = new List<CommonFilter>();
        var groups = dominant.Aggregate.Observations.SelectMany(row => filters[row.Occurrence]
                .OrderBy(filter => filter.BaseObjectName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(filter => filter.PredicateSignature, StringComparer.Ordinal)
                .ThenBy(filter => filter.Id, StringComparer.Ordinal))
            .GroupBy(filter => (filter.BaseObjectName, filter.PredicateSignature))
            .Select(group => new
            {
                Predicate = group.First(),
                Occurrences = group.Select(row => row.JoinPatternOccurrence).Distinct().Count(),
                Transforms = DistinctTransforms(group.Select(row => row.JoinPatternOccurrence)),
            })
            .OrderByDescending(group => group.Occurrences)
            .ThenByDescending(group => group.Transforms)
            .ThenBy(group => group.Predicate.BaseObjectName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(group => group.Predicate.PredicateSignature, StringComparer.Ordinal);
        foreach (var group in groups)
        {
            var ratio = group.Occurrences / (double)dominant.OccurrenceCount;
            if (group.Occurrences >= options.MinCommonFilterOccurrenceCount
                && group.Transforms >= options.MinCommonFilterTransformCount
                && ratio >= options.MinCommonFilterConsensusRatio)
                common.Add(new CommonFilter(group.Predicate, ratio));
        }
        return common.ToArray();
    }

    private void EmitMissingFilter(MaterializedPattern dominant, MaterializedPattern outlier, CommonFilter filter)
    {
        var predicate = filter.Predicate;
        var missing = outlier.Aggregate.Observations.Select(row => row.Occurrence)
            .Where(occurrence => !filters[occurrence].Any(item =>
                item.BaseObjectName == predicate.BaseObjectName && item.PredicateSignature == predicate.PredicateSignature))
            .ToArray();
        if (missing.Length == 0) return;

        // The consensus compares filter usage. The review belongs to the occurrences that omit it.
        var present = outlier.OccurrenceCount - missing.Length;
        var ratio = present / (double)outlier.OccurrenceCount;
        if (ratio > options.MissingCommonFilterOutlierMaxRatio) return;

        var relationship = outlier.Row.CorpusRelationship;
        var evidence = new Evidence(relationship, outlier.Row, 2, present, outlier.TransformCount, filter.Ratio, ratio);
        var candidate = AddCandidate(CandidateKinds.MissingCommonFilter, $"{relationship.Id}:{outlier.Row.Id}:{predicate.BaseObjectName}",
            "A dominant relationship pattern consistently uses a filter predicate that an outlier pattern omits.",
            "Common filters can be intentionally omitted for historical/full extracts and should be validated by domain owners.",
            evidence, "CommonFilterConsensusMissing",
            $"Dominant pattern '{dominant.Row.CanonicalKeyPartSetSignature}' usually applies '{predicate.PredicateDisplay}' on '{predicate.BaseObjectName}', but outlier pattern '{outlier.Row.CanonicalKeyPartSetSignature}' mostly omits it.");
        model.MissingCommonFilterList.Add(new MissingCommonFilter
        {
            Id = ids.Next(CandidateKinds.MissingCommonFilter), DataQualityCandidate = candidate,
            DominantPattern = dominant.Row, OutlierPattern = outlier.Row,
            BaseObjectName = predicate.BaseObjectName,
            CommonPredicateSignature = predicate.PredicateSignature,
            CommonPredicateDisplay = predicate.PredicateDisplay,
        });
        AddOutliers(candidate, missing);
    }

    private void EmitLookupChecks(MaterializedPattern dominant, double consensusRatio)
    {
        var relationship = dominant.Row.CorpusRelationship;
        if (string.Equals(relationship.CanonicalSideAObjectName.Trim(), relationship.CanonicalSideBObjectName.Trim(),
                StringComparison.OrdinalIgnoreCase))
            return;

        var forward = dominant.Aggregate.Observations.Count(row => row.Direction == JoinDirection.SideAToSideB);
        var reverse = dominant.Aggregate.Observations.Count(row => row.Direction == JoinDirection.SideBToSideA);
        if (forward == reverse) return;

        var target = $"{relationship.Id}:{dominant.Row.Id}";
        var evidence = new Evidence(relationship, dominant.Row, 1, dominant.OccurrenceCount, dominant.TransformCount,
            consensusRatio, 1d - consensusRatio);
        var reference = AddCandidate(CandidateKinds.ImpliedForeignKeyMissingReference, target,
            "High-consensus joins suggest a missing-reference check.",
            "Implied FK direction is inferred from dominant directional occurrences and should be validated by domain owners.",
            evidence, "ImpliedForeignKeyConsensus",
            $"Dominant relationship pattern '{dominant.Row.CanonicalKeyPartSetSignature}' reached consensus ratio {CorpusInferenceNormalization.FormatRatio(consensusRatio)}.");
        model.ImpliedForeignKeyMissingReferenceList.Add(new ImpliedForeignKeyMissingReference
        {
            Id = ids.Next(CandidateKinds.ImpliedForeignKeyMissingReference),
            DataQualityCandidate = reference,
            DominantPattern = dominant.Row,
        });

        var consistency = Math.Max(forward, reverse) / (double)(forward + reverse);
        if (dominant.OccurrenceCount < options.MinLookupSideOccurrenceCount
            || dominant.TransformCount < options.MinLookupSideTransformCount
            || consistency < options.MinLookupSideConsistencyRatio
            || dominant.OccurrenceCount < options.MinKeyPartOccurrenceCount)
            return;

        var outlierRatio = 1d - consistency;
        var unique = AddCandidate(CandidateKinds.ImpliedUniqueKeyViolation, target,
            "High-consensus join behavior suggests a unique-key expectation on the lookup side.",
            "Unique-side inference is based on dominant directional usage and should be validated against business constraints.",
            evidence with { OutlierRatio = outlierRatio }, "ImpliedUniqueKeyConsensus",
            $"Dominant relationship pattern '{dominant.Row.CanonicalKeyPartSetSignature}' reached consensus ratio {CorpusInferenceNormalization.FormatRatio(consensusRatio)} with directional outlier ratio {CorpusInferenceNormalization.FormatRatio(outlierRatio)}.");
        model.ImpliedUniqueKeyViolationList.Add(new ImpliedUniqueKeyViolation
        {
            Id = ids.Next(CandidateKinds.ImpliedUniqueKeyViolation),
            DataQualityCandidate = unique,
            DominantPattern = dominant.Row,
        });
    }

    private void EmitFanoutCheck(MaterializedPattern dominant, double consensusRatio)
    {
        if (fanout.Count == 0) return;
        var signaled = dominant.Aggregate.Observations.Select(row => row.Occurrence).Where(fanout.Contains).ToArray();
        var ratio = signaled.Length / (double)dominant.OccurrenceCount;
        if (signaled.Length < options.MinFanoutSignalOccurrenceCount || ratio < options.MinFanoutSignalRatio)
            return;

        var transformCount = DistinctTransforms(signaled);
        if (transformCount < options.MinFanoutSignalTransformCount) return;

        var relationship = dominant.Row.CorpusRelationship;
        var evidence = new Evidence(relationship, dominant.Row, 1, signaled.Length, transformCount, consensusRatio, 1d - ratio);
        var preview = FormatOccurrenceIdPreview(signaled.Select(row => row.Id).Order(StringComparer.Ordinal).ToArray());
        var candidate = AddCandidate(CandidateKinds.ImpliedJoinFanoutRisk, $"{relationship.Id}:{dominant.Row.Id}",
            "High-consensus relationship usage repeatedly carries row-multiplication risk signals.",
            "Fanout risk can be intentional for detail-grain outputs and should be validated by data owners.",
            evidence, "ImpliedJoinFanoutRiskConsensus",
            $"Dominant relationship pattern '{dominant.Row.CanonicalKeyPartSetSignature}' repeatedly maps to row-multiplication risk signals in transform-level analysis. Signaled occurrences: {preview}.");
        model.ImpliedJoinFanoutRiskList.Add(new ImpliedJoinFanoutRisk
        {
            Id = ids.Next(CandidateKinds.ImpliedJoinFanoutRisk),
            DataQualityCandidate = candidate,
            DominantPattern = dominant.Row,
        });
    }

    private static int DistinctTransforms(IEnumerable<JoinPatternOccurrence> occurrences) =>
        occurrences.Select(row => row.TransformScriptId).Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.Ordinal).Count();

    private enum Optionality { Inner, LeftOuterSideAOptional, LeftOuterSideBOptional, Other }

    private static Optionality Classify(ObservedJoin observation)
    {
        var joinType = observation.Occurrence.JoinPattern.QualifiedJoinType;
        if (string.Equals(joinType, "Inner", StringComparison.OrdinalIgnoreCase))
            return Optionality.Inner;
        if (!string.Equals(joinType, "LeftOuter", StringComparison.OrdinalIgnoreCase))
            return Optionality.Other;

        return observation.Direction switch
        {
            JoinDirection.SideAToSideB => Optionality.LeftOuterSideBOptional,
            JoinDirection.SideBToSideA => Optionality.LeftOuterSideAOptional,
            _ => Optionality.Other,
        };
    }

    private void EmitOptionalityCheck(MaterializedPattern pattern)
    {
        if (pattern.OccurrenceCount < options.MinPatternOccurrenceCount
            || pattern.TransformCount < options.MinPatternTransformCount)
            return;

        var groups = pattern.Aggregate.Observations.GroupBy(Classify, row => row.Occurrence)
            .Select(group => new { Kind = group.Key, Occurrences = group.ToArray(), TransformCount = DistinctTransforms(group) })
            .OrderByDescending(group => group.Occurrences.Length)
            .ThenByDescending(group => group.TransformCount)
            .ThenBy(group => group.Kind)
            .ToArray();

        var dominant = groups[0];
        var consensus = dominant.Occurrences.Length / (double)pattern.OccurrenceCount;
        if (dominant.Kind == Optionality.Other
            || dominant.Occurrences.Length < options.DominantOptionalityMinOccurrenceCount
            || consensus < options.DominantOptionalityMinRatio)
            return;

        // Opposite LEFT JOIN directions make different inputs optional. A tie selects neither.
        var left = groups.Where(group => group.Kind is Optionality.LeftOuterSideAOptional or Optionality.LeftOuterSideBOptional).ToArray();
        var inner = groups.FirstOrDefault(group => group.Kind == Optionality.Inner);
        if (left.Length == 0 || inner is null) return;
        if (dominant.Kind == Optionality.Inner && left.Length == 2
            && left[0].Occurrences.Length == left[1].Occurrences.Length && left[0].TransformCount == left[1].TransformCount)
            return;

        var outlier = dominant.Kind == Optionality.Inner ? left[0] : inner;
        var ratio = outlier.Occurrences.Length / (double)pattern.OccurrenceCount;
        if (outlier.Occurrences.Length < options.OutlierOptionalityMinOccurrenceCount
            || ratio > options.OutlierOptionalityMaxRatio)
            return;

        var relationship = pattern.Row.CorpusRelationship;
        var nullableSide = left[0].Kind == Optionality.LeftOuterSideAOptional
            ? relationship.CanonicalSideAObjectName : relationship.CanonicalSideBObjectName;
        var target = $"{relationship.Id}:{pattern.Row.Id}";
        var evidence = new Evidence(relationship, pattern.Row, 1,
            outlier.Occurrences.Length, outlier.TransformCount, consensus, ratio);
        DataQualityCandidate candidate;
        if (outlier.Kind == Optionality.Inner)
        {
            candidate = AddCandidate(CandidateKinds.InnerJoinAgainstUsuallyOptionalRelationship, target,
                "A relationship pattern is usually joined as optional, but a minority inner-join usage was detected.",
                "Join optionality can be intentional by transform purpose and should be validated by data owners.",
                evidence, "OptionalityDriftInnerAgainstUsuallyOptional",
                $"Pattern '{pattern.Row.CanonicalKeyPartSetSignature}' is usually LEFT OUTER joined (nullable side is '{nullableSide}') but has INNER outlier usage.");
            model.InnerJoinAgainstUsuallyOptionalRelationshipList.Add(new InnerJoinAgainstUsuallyOptionalRelationship
            {
                Id = ids.Next(CandidateKinds.InnerJoinAgainstUsuallyOptionalRelationship),
                DataQualityCandidate = candidate,
                CorpusRelationshipPattern = pattern.Row,
            });
        }
        else
        {
            candidate = AddCandidate(CandidateKinds.LeftJoinAgainstUsuallyMandatoryRelationship, target,
                "A relationship pattern is usually joined as mandatory, but a minority left-join usage was detected.",
                "Join optionality can be intentional by transform purpose and should be validated by data owners.",
                evidence, "OptionalityDriftLeftAgainstUsuallyMandatory",
                $"Pattern '{pattern.Row.CanonicalKeyPartSetSignature}' is usually INNER joined but has LEFT OUTER outlier usage (nullable side is '{nullableSide}').");
            model.LeftJoinAgainstUsuallyMandatoryRelationshipList.Add(new LeftJoinAgainstUsuallyMandatoryRelationship
            {
                Id = ids.Next(CandidateKinds.LeftJoinAgainstUsuallyMandatoryRelationship),
                DataQualityCandidate = candidate,
                CorpusRelationshipPattern = pattern.Row,
            });
        }
        AddOutliers(candidate, outlier.Occurrences);
    }

    private void AddOutliers(DataQualityCandidate candidate, IEnumerable<JoinPatternOccurrence> occurrences)
    {
        foreach (var occurrence in occurrences)
            model.JoinOutlierList.Add(new JoinOutlier
            {
                Id = ids.Next(nameof(JoinOutlier)),
                DataQualityCandidate = candidate,
                JoinPatternOccurrence = occurrence,
            });
    }

    private readonly record struct ColumnUse(string Anchor, string Counterpart, MaterializedColumnEquivalence Equivalence)
    {
        public int OccurrenceCount => Equivalence.OccurrenceCount;
        public int TransformCount => Equivalence.TransformCount;
    }

    private static IEnumerable<ColumnUse> ColumnUses(IEnumerable<MaterializedColumnEquivalence> columns)
    {
        foreach (var column in columns)
        {
            var a = column.Row.CanonicalSideAColumnName;
            var b = column.Row.CanonicalSideBColumnName;
            yield return new ColumnUse(a, b, column);
            if (a != b) yield return new ColumnUse(b, a, column);
        }
    }

    private void EmitColumnChecks(IReadOnlyList<MaterializedRelationship> relationships,
        IReadOnlyList<MaterializedColumnEquivalence> columns)
    {
        var bySignature = relationships.ToDictionary(item => item.Row.CanonicalUndirectedSignature, item => item.Row,
            StringComparer.Ordinal);
        foreach (var group in ColumnUses(columns).GroupBy(use => use.Anchor, StringComparer.Ordinal)
                     .OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            if (group.Count() < 2) continue;
            var total = group.Sum(use => use.OccurrenceCount);
            if (total < options.MinColumnAnchorOccurrenceCount) continue;

            var dominant = group.OrderByDescending(use => use.OccurrenceCount)
                .ThenByDescending(use => use.TransformCount)
                .ThenBy(use => use.Counterpart, StringComparer.Ordinal).First();
            var consensus = dominant.OccurrenceCount / (double)total;
            if (dominant.OccurrenceCount < options.DominantColumnEquivalenceMinOccurrenceCount
                || consensus < options.DominantColumnEquivalenceMinRatio)
                continue;

            var transformCount = group.SelectMany(use => use.Equivalence.Aggregate.TransformScriptIds)
                .Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal).Count();
            if (transformCount < options.MinColumnAnchorTransformCount) continue;

            foreach (var outlier in group.OrderBy(use => use.Counterpart, StringComparer.Ordinal))
            {
                var ratio = outlier.OccurrenceCount / (double)total;
                if (outlier == dominant || ratio > options.MinorityColumnEquivalenceMaxRatio) continue;

                var signature = outlier.Equivalence.Aggregate.Observations
                    .GroupBy(row => row.RelationshipSignature, StringComparer.Ordinal)
                    .OrderByDescending(rows => rows.Count()).ThenBy(rows => rows.Key, StringComparer.Ordinal)
                    .First().Key;
                var evidence = new Evidence(bySignature[signature], null, 2, outlier.OccurrenceCount,
                    outlier.TransformCount, consensus, ratio);
                var candidate = AddCandidate(CandidateKinds.MinorityColumnEquivalence, $"{group.Key}:{outlier.Equivalence.Row.Id}",
                    "A column is usually joined to one counterpart column, but minority equivalence usage points to a different counterpart.",
                    "Minority equivalence can be intentional when semantics differ by transform purpose and should be reviewed by domain owners.",
                    evidence, "ColumnEquivalenceConsensusMinority",
                    $"Column '{group.Key}' is usually equated with '{dominant.Counterpart}', but minority usage equates it with '{outlier.Counterpart}'.");
                model.MinorityColumnEquivalenceList.Add(new MinorityColumnEquivalence
                {
                    Id = ids.Next(CandidateKinds.MinorityColumnEquivalence),
                    DataQualityCandidate = candidate,
                    DominantEquivalence = dominant.Equivalence.Row,
                    OutlierEquivalence = outlier.Equivalence.Row,
                });
            }
        }
    }

    private readonly record struct Evidence(
        CorpusRelationship Relationship, CorpusRelationshipPattern? Pattern, int PatternCount,
        int Occurrences, int Transforms, double ConsensusRatio, double OutlierRatio);

    private DataQualityCandidate AddCandidate(string kind, string target, string rationale, string assumptions,
        Evidence evidence, string evidenceType, string explanation)
    {
        var candidate = new DataQualityCandidate
        {
            Id = ids.Next($"DataQualityCandidate.{kind}"),
            Name = $"{kind}:{target}",
            Rationale = rationale,
            Assumptions = assumptions,
        };
        model.DataQualityCandidateList.Add(candidate);

        var transforms = evidence.Transforms.ToString(CultureInfo.InvariantCulture);
        var objects = evidence.Relationship.CanonicalSideAObjectName == evidence.Relationship.CanonicalSideBObjectName ? 1 : 2;
        var consensus = CorpusInferenceNormalization.FormatRatio(evidence.ConsensusRatio);
        var quality = evidence.Transforms >= options.MinHighConfidenceDistinctTransformCount ? "High"
            : evidence.Transforms >= options.MinMediumConfidenceDistinctTransformCount ? "Medium" : "Low";
        var band = ResolveConfidenceBand(evidence.Transforms, objects, evidence.ConsensusRatio);
        var reason = band switch
        {
            "High" => "Strong diversity and consensus",
            "Medium" => "Adequate corpus support but limited diversity or consensus",
            _ => "Low diversity or borderline corpus support",
        };
        model.DataQualityCandidateEvidenceList.Add(new DataQualityCandidateEvidence
        {
            Id = ids.Next("DataQualityCandidateEvidence"),
            DataQualityCandidate = candidate,
            CorpusRelationship = evidence.Relationship,
            CorpusRelationshipPattern = evidence.Pattern,
            EvidenceType = evidenceType,
            OccurrenceCount = evidence.Occurrences.ToString(CultureInfo.InvariantCulture),
            TransformCount = transforms,
            DistinctTransformCount = transforms,
            DistinctSourceTransformCount = transforms,
            EffectiveTransformCount = transforms,
            DistinctSourceObjectCount = objects.ToString(CultureInfo.InvariantCulture),
            DistinctRelationshipPatternCount = evidence.PatternCount.ToString(CultureInfo.InvariantCulture),
            ConsensusRatio = consensus,
            OutlierRatio = CorpusInferenceNormalization.FormatRatio(evidence.OutlierRatio),
            EvidenceQuality = quality,
            ConfidenceBand = band,
            ConfidenceReason = $"{reason} ({transforms} transforms, {objects} source objects, consensus {consensus}).",
            EvidenceDiversitySummary = $"Distinct transforms: {transforms}; source objects: {objects}; relationship patterns: {evidence.PatternCount}; effective transforms: {transforms}.",
            Explanation = explanation,
        });
        return candidate;
    }

    private string ResolveConfidenceBand(
        int distinctTransformCount,
        int distinctSourceObjectCount,
        double consensusRatio)
    {
        if (distinctTransformCount >= options.MinHighConfidenceDistinctTransformCount
            && consensusRatio >= options.MinHighConfidenceConsensusRatio
            && distinctSourceObjectCount >= 2)
        {
            return "High";
        }

        if (distinctTransformCount >= options.MinMediumConfidenceDistinctTransformCount
            && consensusRatio >= options.MinMediumConfidenceConsensusRatio)
        {
            return "Medium";
        }

        return "Low";
    }

    private static string FormatOccurrenceIdPreview(IReadOnlyList<string> occurrenceIds)
    {
        if (occurrenceIds.Count == 0)
        {
            return "(none)";
        }

        const int previewLimit = 10;
        var preview = occurrenceIds
            .Take(previewLimit)
            .ToArray();
        return occurrenceIds.Count <= previewLimit
            ? string.Join(", ", preview)
            : $"{string.Join(", ", preview)} (+{occurrenceIds.Count - previewLimit} more)";
    }
}
