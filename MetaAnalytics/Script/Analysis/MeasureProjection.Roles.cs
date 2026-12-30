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
                var target = Domain(axis);
                if (target == null && operation is RoleOperationKind.Sum or RoleOperationKind.Mean &&
                    !frame.ContainsKey(axis) && globals.GetValueOrDefault(axis) is EntitySet { Fact: null } entity)
                    target = entity.Key.Table;
                if (target == null) return null;
                var cell = Bind(operand, frame, depth + 1);
                if (cell is AxisCalculation computed && ranked == null &&
                    operation is RoleOperationKind.Sum or RoleOperationKind.Mean)
                    return DomainSeries(Key(model, target), computed).Reduce(
                        operation == RoleOperationKind.Mean ? SetOperation.Mean : SetOperation.Sum);
                if (cell is not Scalar { Fact: not null } value) return null;
                if (ranked != null && (!ranked.WithTies || ranked.Role != axis || ranked.Score.Fact != value.Fact)) return null;
                return ReduceAt(value, target, operation, ranked);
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
                if (population.Value is Symbol member)
                    return Read(value.Value, member.Name, reduction);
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
