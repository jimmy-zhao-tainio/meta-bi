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

            Value? Read(Term operand, string axis, RoleOperationKind operation)
            {
                var target = Domain(axis);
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
                if (DefinitionOf(cell) is not { Fact: not null } value) return null;
                return ReduceAt(value, target, operation);
            }

            if (call is { Operation: "scope", Arguments: [var source, { Name: { } axis } selector] })
            {
                if (plan.Reset(selector) == MemberScope.Selection)
                    return Read(source.Value, axis, RoleOperationKind.Selected);
                if (selector.Value is Call { Operation: "previous", Arguments: [{ Value: Symbol period }] } && period.Name == axis)
                    return Read(source.Value, axis, RoleOperationKind.Previous);
            }
            return null;
        }
    }
}
