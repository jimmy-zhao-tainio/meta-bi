using MetaDataQuality;

namespace MetaDataQuality.Core;

internal sealed class RelationshipAggregate(string signature, string sideA, string sideB)
{
    public string RelationshipSignature { get; } = signature;
    public string CanonicalSideAObjectName { get; } = sideA;
    public string CanonicalSideBObjectName { get; } = sideB;
    public Dictionary<string, PatternAggregate> Patterns { get; } = new(StringComparer.Ordinal);
    public HashSet<string> TransformScriptIds { get; } = new(StringComparer.Ordinal);
    public int OccurrenceCount { get; private set; }

    public void Register(JoinPatternOccurrence occurrence)
    {
        OccurrenceCount++;
        TransformScriptIds.Add(occurrence.TransformScriptId);
    }
}

internal enum JoinDirection
{
    SideAToSideB,
    SideBToSideA,
    Self,
}

internal sealed record ObservedJoin(JoinPatternOccurrence Occurrence, JoinDirection Direction, string RelationshipSignature);

internal sealed class PatternAggregate(string signature, IEnumerable<string> keyParts, string representative)
{
    public string CanonicalPatternSignature { get; } = signature;
    public IReadOnlySet<string> KeyParts { get; } = keyParts.ToHashSet(StringComparer.Ordinal);
    public string RepresentativeDirectionalSignature { get; } = representative;
    public List<ObservedJoin> Observations { get; } = [];
    public HashSet<string> TransformScriptIds { get; } = new(StringComparer.Ordinal);

    public void Register(ObservedJoin observation)
    {
        Observations.Add(observation);
        TransformScriptIds.Add(observation.Occurrence.TransformScriptId);
    }
}

internal sealed class ColumnEquivalenceAggregate(string signature, string sideA, string sideB)
{
    public string CanonicalUndirectedSignature { get; } = signature;
    public string CanonicalSideAColumnName { get; } = sideA;
    public string CanonicalSideBColumnName { get; } = sideB;
    public List<ObservedJoin> Observations { get; } = [];
    public HashSet<string> TransformScriptIds { get; } = new(StringComparer.Ordinal);

    public void Register(ObservedJoin observation)
    {
        Observations.Add(observation);
        TransformScriptIds.Add(observation.Occurrence.TransformScriptId);
    }
}

internal sealed record MaterializedRelationship(
    CorpusRelationship Row,
    RelationshipAggregate Aggregate,
    IReadOnlyList<MaterializedPattern> Patterns);

internal sealed record MaterializedPattern(
    CorpusRelationshipPattern Row,
    PatternAggregate Aggregate)
{
    public int OccurrenceCount => Aggregate.Observations.Count;
    public int TransformCount => Aggregate.TransformScriptIds.Count;
}

internal sealed record MaterializedColumnEquivalence(
    CorpusColumnEquivalence Row,
    ColumnEquivalenceAggregate Aggregate)
{
    public int OccurrenceCount => Aggregate.Observations.Count;
    public int TransformCount => Aggregate.TransformScriptIds.Count;
}
