using MetaDataQuality;

namespace MetaDataQuality.Core;

internal sealed class CorpusObservationBuilder
{
    private readonly Dictionary<string, RelationshipAggregate> relationships = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ColumnEquivalenceAggregate> columns = new(StringComparer.Ordinal);

    public IReadOnlyCollection<RelationshipAggregate> Relationships => relationships.Values;
    public IReadOnlyCollection<ColumnEquivalenceAggregate> ColumnEquivalences => columns.Values;

    public CorpusObservationBuilder(MetaDataQualityModel model)
    {
        var physical = model.PhysicalJoinComparisonList.Select(row => row.JoinPattern).ToHashSet();
        physical.ExceptWith(model.RowsetJoinComparisonList.Select(row => row.JoinPatternOccurrence.JoinPattern));
        if (physical.Count == 0) return;

        var keys = model.JoinPatternKeyPartList
            .Where(part => physical.Contains(part.JoinPattern))
            .ToLookup(part => part.JoinPattern);
        var comparisons = new Dictionary<JoinPattern, Comparison?>();
        var occurrenceIds = new HashSet<string>(StringComparer.Ordinal);

        // This order selects the representative direction and determines the order of both sets of links.
        foreach (var occurrence in model.JoinPatternOccurrenceList
                     .Where(row => physical.Contains(row.JoinPattern))
                     .OrderBy(row => row.TransformScriptName, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(row => row.Id, StringComparer.Ordinal))
        {
            if (!occurrenceIds.Add(occurrence.Id))
                throw new ArgumentException($"Duplicate join occurrence '{occurrence.Id}'.", nameof(model));

            var join = occurrence.JoinPattern;
            if (!comparisons.TryGetValue(join, out var comparison))
            {
                comparison = Resolve(join, keys[join]);
                comparisons.Add(join, comparison);
            }
            comparison?.Register(occurrence);
        }
    }

    private Comparison? Resolve(JoinPattern join, IEnumerable<JoinPatternKeyPart> parts)
    {
        var keyParts = parts.OrderBy(part => CorpusInferenceNormalization.ParseOrdinalOrMax(part.Ordinal)).ToArray();
        if (keyParts.Length == 0 || !int.TryParse(join.EqualityPredicateCount, out var expectedParts)
            || keyParts.Length != expectedParts)
            return null;

        var left = keyParts[0].FirstJoinInputObjectName;
        var right = keyParts[0].SecondJoinInputObjectName;
        if (string.IsNullOrEmpty(left) || string.IsNullOrEmpty(right)
            || keyParts.Any(part => part.FirstJoinInputObjectName != left
                || part.SecondJoinInputObjectName != right
                || string.IsNullOrEmpty(part.FirstJoinInputColumnName)
                || string.IsNullOrEmpty(part.SecondJoinInputColumnName)))
            return null;

        var pairs = keyParts.Select(part => (
            Left: CorpusInferenceNormalization.FormatIdentifierPart(part.FirstJoinInputColumnName!),
            Right: CorpusInferenceNormalization.FormatIdentifierPart(part.SecondJoinInputColumnName!))).ToArray();
        var order = string.CompareOrdinal(left, right);
        var (sideA, sideB) = order > 0 ? (right, left) : (left, right);
        var signature = $"{sideA}|{sideB}";
        if (!relationships.TryGetValue(signature, out var relationship))
        {
            relationship = new RelationshipAggregate(signature, sideA, sideB);
            relationships.Add(signature, relationship);
        }

        var forward = OrderedPairs(pairs.Select(pair => $"{pair.Left}={pair.Right}"));
        var forwardSignature = string.Join("&", forward);
        var canonical = forward;
        var patternSignature = forwardSignature;
        if (order >= 0)
        {
            var reverse = OrderedPairs(pairs.Select(pair => $"{pair.Right}={pair.Left}"));
            var reverseSignature = string.Join("&", reverse);
            if (order > 0 || string.CompareOrdinal(reverseSignature, forwardSignature) < 0)
            {
                canonical = reverse;
                patternSignature = reverseSignature;
            }
        }

        if (!relationship.Patterns.TryGetValue(patternSignature, out var pattern))
        {
            pattern = new PatternAggregate(patternSignature, canonical, $"{left}->{right}|{forwardSignature}");
            relationship.Patterns.Add(patternSignature, pattern);
        }

        var direction = order switch
        {
            < 0 => JoinDirection.SideAToSideB,
            > 0 => JoinDirection.SideBToSideA,
            _ => JoinDirection.Self,
        };
        var equivalents = string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right)
            ? []
            : pairs.Select(pair => ResolveColumns($"{left}.{pair.Left}", $"{right}.{pair.Right}"))
                .Distinct().ToArray();
        return new Comparison(relationship, pattern, direction, equivalents);
    }

    private ColumnEquivalenceAggregate ResolveColumns(string left, string right)
    {
        var (sideA, sideB) = string.CompareOrdinal(left, right) > 0 ? (right, left) : (left, right);
        var signature = $"{sideA}|{sideB}";
        if (!columns.TryGetValue(signature, out var aggregate))
        {
            aggregate = new ColumnEquivalenceAggregate(signature, sideA, sideB);
            columns.Add(signature, aggregate);
        }
        return aggregate;
    }

    private static string[] OrderedPairs(IEnumerable<string> pairs) =>
        pairs.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();

    private sealed record Comparison(
        RelationshipAggregate Relationship,
        PatternAggregate Pattern,
        JoinDirection Direction,
        ColumnEquivalenceAggregate[] Columns)
    {
        public void Register(JoinPatternOccurrence occurrence)
        {
            var observation = new ObservedJoin(occurrence, Direction, Relationship.RelationshipSignature);
            Relationship.Register(occurrence);
            Pattern.Register(observation);
            foreach (var column in Columns)
                column.Register(observation);
        }
    }
}
