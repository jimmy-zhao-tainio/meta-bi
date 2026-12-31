namespace MetaAnalytics.Script.Analysis;

// A coordinate change selects its inputs in the enclosing frame.
// Two brackets nest. Assignments inside one bracket share that frame.
internal static partial class MeasureProjection
{
    private sealed record SelectedRole(string Role) : Value;

    private sealed partial class Projection
    {
        private Func<MetaAnalyticsModel, ReportRanking> RankingOf(RankedDomain rank, Captured? frozen = null)
        {
            var table = DomainTable(model, rank.Role);
            var key = Key(model, table);
            string? order = rank.WithTies ? null : InputOrder(rank.Role, table, rank.Ascending ? "Exact bottom" : "Exact top").Id;
            var target = frozen == null ? null : Key(model, DomainTable(model, frozen.Role));
            var calculation = IteratedReading(rank.Score, key, target);
            return m =>
            {
                var score = calculation.Resolve(m);
                if (frozen != null)
                {
                    var reference = Key(model, DomainTable(model, frozen.At));
                    score = new InContext(score, [new ReferenceKey(target!.Id, reference.Id)]);
                }
                return new(key.Id, score, rank.Count, order, rank.Ascending);
            };
        }

        private Value? ChangeRoles(Call call, Frame frame, int depth)
        {
            if (call.Arguments.Count < 2 || call.Arguments.Skip(1).Any(a => a.Name == null)) return null;
            var changes = new List<Func<MetaAnalyticsModel, Coordinate>>();
            var source = call.Arguments[0].Value;
            Value? Read(Term v) => Bind(v, frame, depth + 1);

            foreach (var argument in call.Arguments.Skip(1))
            {
                string role = argument.Name!;
                if (!IsMemberAxis(role) || frame.ContainsKey(role)) return null;
                var key = Key(model, DomainTable(model, role));
                if (plan.Reset(argument) is { } reset)
                {
                    changes.Add(_ => new ResetKey(key.Id, reset));
                    continue;
                }
                if (argument.Value is Symbol other && !frame.ContainsKey(other.Name) && IsMemberAxis(other.Name))
                {
                    // Capture the population using an independent coordinate.
                    // Its members can subsequently be read at a different one.
                    if (call.Arguments.Count != 2 || other.Name == role ||
                        Read(source) is not RankedDomain cut || cut.Role == role) return null;
                    var table = DomainTable(model, other.Name);
                    var domains = model.AnalysisRoleDomainList.ToDictionary(
                        r => r.AnalysisRole.AnalysisSymbol.Name, r => r.AnalysisRole.Domain);
                    if (domains[role] != domains[other.Name] || model.RelationshipList.Any(r => r.ToTable == table))
                        throw new InvalidOperationException("An independent role of the same domain is required.");
                    return new Captured(cut, role, other.Name);
                }
                if (argument.Value is Call { Operation: "previous" }) return null;
                var selection = Read(argument.Value);
                if (selection is SelectedRole population)
                {
                    if (population.Role != role) throw new InvalidOperationException("Different member domain.");
                    changes.Add(_ => new ResetKey(key.Id, MemberScope.Selection));
                    continue;
                }
                if (PopulationOf(selection) is not { } chosen) return null;
                if (chosen.Role != role) throw new InvalidOperationException("Wrong role in selection.");
                changes.Add(m => new ChooseKeys(chosen.Resolve(m)));
            }

            var value = Read(source);
            if (value is not (Scalar or AxisCalculation)) return null;
            if (value is TypedReading typed)
                return new TypedReading(typed.Kind, m => new InContext(typed.Resolve(m), changes.Select(c => c(m)).ToArray()));
            var body = AsReading(value);
            return new AxisCalculation(m => new InContext(body.Resolve(m), changes.Select(c => c(m)).ToArray()))
            {
                Definition = call.Arguments.Count == 2 && plan.Reset(call.Arguments[1]) == MemberScope.Selection &&
                    DefinitionOf(value) is { Fact: not null } measure
                    ? ReduceAt(measure, DomainTable(model, call.Arguments[1].Name!), RoleOperationKind.Selected)
                    : null
            };
        }
    }
}
