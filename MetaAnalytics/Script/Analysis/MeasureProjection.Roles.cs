namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private Value? RoleOperation(Call call, Frame frame, int depth)
        {
            // The domain on a role is an explicit declaration. Select its
            // model binding first, then resolve the path from the fact below.
            Table? Domain(string name) => frame.ContainsKey(name) ? null :
                model.AnalysisRoleDomainList.SingleOrDefault(r => r.AnalysisRole.AnalysisSymbol.Name == name)?.Table;
            bool Marker(string name) => !frame.ContainsKey(name) &&
                model.AnalysisIntrinsicList.Any(i => i.AnalysisSymbol.Name == name);

            if (call is { Operation: "top", Arguments: [var count, { Value: Symbol role }, var key, ..] } &&
                (call.Arguments.Count == 3 || call.Arguments is [_, _, _, { Value: Symbol("ties") }] && Marker("ties")) &&
                Domain(role.Name) != null && TryInteger(count.Value, out int limit) && limit > 0 &&
                Bind(key.Value, frame, depth + 1) is Scalar { Fact: not null } score)
                return new RankedDomain(role.Name, score, limit, call.Arguments.Count == 4);

            Value? Read(Term operand, string axis, RoleOperationKind operation, RankedDomain? ranked = null)
            {
                if (Domain(axis) is not { } target ||
                    Bind(operand, frame, depth + 1) is not Scalar { Fact: not null } value ||
                    !facts.TryGetValue(value.Fact, out var fact)) return null;
                if (ranked != null && (!ranked.WithTies || ranked.Role != axis || ranked.Score.Fact != value.Fact)) return null;
                var links = model.RelationshipList.Where(r => r.FromTable == fact && r.ToTable == target &&
                    ScriptRelationships.IsDirect(model, r)).ToArray();
                if (links.Length != 1) throw new InvalidOperationException(
                    $"Role '{axis}' requires one regular key relationship from '{fact.Name}' to '{target.Name}'.");
                if (operation == RoleOperationKind.Previous && links[0].ToAttribute.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                    throw new InvalidOperationException($"Previous requires an ordered integer key on '{axis}'.");
                return new Scalar(new DomainReading(Operand(value), links[0], operation,
                    ranked == null ? null : Operand(ranked.Score), ranked?.Count), value.Fact);
            }

            if (call is { Operation: "scope", Arguments: [var source, { Name: { } axis } selector] })
            {
                if (selector.Value is Symbol("selected") && Marker("selected"))
                    return Read(source.Value, axis, RoleOperationKind.Selected);
                if (selector.Value is Call { Operation: "previous", Arguments: [{ Value: Symbol period }] } && period.Name == axis)
                    return Read(source.Value, axis, RoleOperationKind.Previous);
                if (selector.Value is Symbol member && Domain(axis) != null)
                {
                    if (Domain(member.Name) != null && member.Name != axis &&
                        Bind(source.Value, frame, depth + 1) is RankedDomain ranked && ranked.Role != axis)
                        return new Captured(ranked, axis, member.Name);
                    if (Bind(member, frame, depth + 1) is Captured winners && winners.Population.Role == axis &&
                        Bind(source.Value, frame, depth + 1) is Scalar { Fact: not null } amount)
                        return new ReadingAt(amount, winners);
                }
            }
            if (call is { Operation: "sum" or "mean", Arguments: [
                    { Value: Call { Operation: "by", Arguments: [var value, var population] } }] })
            {
                var reduction = call.Operation == "mean" ? RoleOperationKind.Mean : RoleOperationKind.Sum;
                if (population.Value is Call { Operation: "selected", Arguments: [{ Value: Symbol dimension }] })
                    return Read(value.Value, dimension.Name, reduction);
                if (population.Value is Call { Operation: "in", Arguments: [{ Value: Symbol subject }, var restriction] } &&
                    Bind(restriction.Value, frame, depth + 1) is RankedDomain cut)
                    return Read(value.Value, subject.Name, reduction, cut);
            }
            return null;
        }
    }
}
