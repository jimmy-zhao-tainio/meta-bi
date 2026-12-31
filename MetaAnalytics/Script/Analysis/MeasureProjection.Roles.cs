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

            if (call is { Operation: "top" or "bottom", Arguments: [var count, { Value: Symbol role }, var key, ..] } &&
                (call.Arguments.Count == 3 || call.Arguments is [_, _, _, { Value: Symbol("ties") ties }] && plan.IsIntrinsic(ties)) &&
                Domain(role.Name) != null && TryInteger(count.Value, out int limit) && limit > 0 &&
                Bind(key.Value, frame, depth + 1) is { } score)
            {
                if (score is not Scalar && !(score is AxisCalculation cell && IsNumeric(cell)))
                    throw new InvalidOperationException($"Ranking '{role.Name}' requires a numeric score.");
                return new RankedDomain(role.Name, score, limit, call.Arguments.Count == 4, call.Operation == "bottom");
            }

            Value? Read(Term operand, string axis, RoleOperationKind operation, RankedDomain? ranked = null)
            {
                var target = Domain(axis);
                if (target == null && operation is RoleOperationKind.Sum or RoleOperationKind.Mean &&
                    !frame.ContainsKey(axis) && globals.GetValueOrDefault(axis) is EntitySet { Fact: null } entity)
                    target = entity.Key.Table;
                if (target == null) return null;
                var cell = Bind(operand, frame, depth + 1);
                if (query && operation == RoleOperationKind.Previous && cell is AxisCalculation expression)
                {
                    var key = Key(model, target);
                    RequireOrderedKey(key);
                    var reading = AsReading(expression);
                    return new AxisCalculation(m => new PreviousReading(key.Id, reading.Resolve(m)))
                    {
                        Definition = expression.Definition is { Fact: not null } measure
                            ? ReduceAt(measure, target, operation) : null
                    };
                }
                if (query && ranked == null && operation is RoleOperationKind.Sum or RoleOperationKind.Mean &&
                    IsMemberAxis(axis) && cell is Scalar or AxisCalculation)
                    return RoleSeries(SelectionOf(axis), cell).Reduce(
                        operation == RoleOperationKind.Mean ? SetOperation.Mean : SetOperation.Sum);
                if (cell is AxisCalculation { Definition: null } computed && ranked == null &&
                    operation is RoleOperationKind.Sum or RoleOperationKind.Mean)
                    return DomainSeries(Key(model, target), computed).Reduce(
                        operation == RoleOperationKind.Mean ? SetOperation.Mean : SetOperation.Sum);
                if (DefinitionOf(cell) is not { Fact: not null } value) return null;
                if (ranked != null && (ranked.Role != axis || ranked.ModelScore?.Fact != value.Fact)) return null;
                return ReduceAt(value, target, operation, ranked);
            }

            if (call is { Operation: "scope", Arguments: [var source, { Name: { } axis } selector] })
            {
                if (plan.Reset(selector) == MemberScope.Selection)
                    return Read(source.Value, axis, RoleOperationKind.Selected);
                if (selector.Value is Call { Operation: "previous", Arguments: [{ Value: Symbol period }] } && period.Name == axis)
                    return Read(source.Value, axis, RoleOperationKind.Previous);
            }
            if (call is { Operation: "sum" or "mean", Arguments: [
                    { Value: Call { Operation: "by", Arguments: [var value, var population] } }] })
            {
                var reduction = call.Operation == "mean" ? RoleOperationKind.Mean : RoleOperationKind.Sum;
                if (population.Value is Symbol member)
                {
                    if (query && (frame.ContainsKey(member.Name) || !IsMemberAxis(member.Name)))
                    {
                        var members = Bind(member, frame, depth + 1);
                        if (members is MixedPopulation)
                            throw new InvalidOperationException($"Choose a role for '{member.Name}'. Use 'by role in {member.Name}'.");
                        if (PopulationOf(members) is { } view)
                            return RoleSeries(view, Bind(value.Value, frame, depth + 1)).Reduce(
                                call.Operation == "mean" ? SetOperation.Mean : SetOperation.Sum);
                    }
                    return Read(value.Value, member.Name, reduction);
                }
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
