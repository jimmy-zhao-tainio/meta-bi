namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private readonly Dictionary<string, Dictionary<string, AxisCalculation>> scenarios = new(StringComparer.Ordinal);

        // Each assignment reads the original model. Do not bind the preceding
        // assignment as a local, as would happen in an ordinary record.
        private Dictionary<string, AxisCalculation> Scenario(string name, int depth)
        {
            reading?.Add(name);
            if (scenarios.TryGetValue(name, out var saved)) return saved;
            if (declarations.GetValueOrDefault(name) is not
                { Kind: Kind.Scenario, Body: Call { Operation: "record", Arguments: { Count: > 0 } changes } }
                || !active.Add(name))
                throw new InvalidOperationException($"Expected an independent scenario '{name}'.");
            var previous = reading;
            reading = dependencies[name] = new(StringComparer.Ordinal);
            Dictionary<string, AxisCalculation> assignments = new(StringComparer.Ordinal);
            foreach (var change in changes)
            {
                if (change.Name is not { } target || !model.MeasureList.Any(m => m.Name == target))
                    throw new InvalidOperationException("A scenario assignment requires a bound measure.");
                assignments.Add(target, AsReading(Bind(change.Value, new Frame(), depth + 1)));
            }
            reading = previous;
            active.Remove(name);
            aliases.Add(name);
            return scenarios[name] = assignments;
        }

        private Value? ScenarioOperation(Call call, Frame frame, int depth)
        {
            if (call is { Operation: "original", Arguments: [{ Name: null } source] }
                && Bind(source.Value, frame, depth + 1) is Scalar { Fact: not null } original)
                return CurrentReading(original);
            if (call is not { Operation: "scope", Arguments: [
                    { Name: null } body, { Name: null, Value: Symbol scenario }] }
                || frame.ContainsKey(scenario.Name) || declarations.GetValueOrDefault(scenario.Name)?.Kind != Kind.Scenario)
                return null;
            var assignments = Scenario(scenario.Name, depth);
            if (body.Value is Call { Operation: "original" } unchanged)
                return Bind(unchanged, frame, depth + 1);
            if (Bind(body.Value, frame, depth + 1) is not Scalar { Body: Reference reference })
                throw new InvalidOperationException("Expected a model measure at the scenario coordinate.");
            var subject = model.MeasureList.SingleOrDefault(m => m.Name == reference.Name.Text)
                ?? throw new InvalidOperationException("A scenario needs an inspectable model definition.");

            // Substitute through the model's arithmetic graph. Reading a finished
            // profit or ratio at its original value would lose the overrides.
            Dictionary<Measure, AxisCalculation> resolved = [];
            HashSet<Measure> visiting = [];
            AxisCalculation Change(Measure current)
            {
                if (assignments.TryGetValue(current.Name, out var replacement)) return replacement;
                if (resolved.TryGetValue(current, out var known)) return known;
                if (!visiting.Add(current)) throw new InvalidOperationException("Circular measure dependency.");
                AxisCalculation edited;
                if (model.MeasureArithmeticList.SingleOrDefault(a => a.Measure == current) is { } arithmetic)
                {
                    if (!model.PropagateMissingOperandsList.Any(p => p.MissingOperandPolicy == arithmetic.MissingOperandPolicy))
                        throw new InvalidOperationException("Expected propagating arithmetic in a scenario.");
                    var op = arithmetic.ArithmeticOperation;
                    var symbol = model.AdditionList.Any(a => a.ArithmeticOperation == op) ? "+" :
                        model.SubtractionList.Any(a => a.ArithmeticOperation == op) ? "-" :
                        model.MultiplicationList.Any(a => a.ArithmeticOperation == op) ? "*" :
                        throw new InvalidOperationException("Unsupported arithmetic in scenario.");
                    edited = MemberArithmeticValue(symbol, Change(arithmetic.LeftMeasure), Change(arithmetic.RightMeasure));
                }
                else if (model.RatioMeasureList.SingleOrDefault(r => r.Measure == current) is { } ratio)
                    edited = MemberArithmeticValue("/", Change(ratio.NumeratorMeasure), Change(ratio.DenominatorMeasure));
                else if (current.SourceAttribute != null || model.MeasureConstantList.Any(c => c.Measure == current))
                    edited = new(_ => new MemberReading(current.Id, MemberScope.Current));
                else throw new InvalidOperationException($"Cannot re-evaluate '{current.Name}' under a scenario.");
                visiting.Remove(current);
                return resolved[current] = edited;
            }
            return Change(subject);
        }

        private PendingReport Publication(Declaration request, IReadOnlyList<string> axes,
            Stack<string> pending, HashSet<string> consumed)
        {
            if (request.Body is not Property { Subject: Symbol owner } target ||
                declarations.GetValueOrDefault(owner.Name) is not { Kind: Kind.Input, Body: Symbol("Model") })
                throw new InvalidOperationException("Expected a model and publication property.");
            var changes = Scenario(request.Name, 0);
            if (consumed.Add(request.Name)) pending.Push(request.Name);
            var labels = changes.Keys.Concat(axes).ToArray();
            if (labels.Distinct(StringComparer.OrdinalIgnoreCase).Count() != labels.Length)
                throw new InvalidOperationException("Duplicate axes or fields in publication.");
            var keys = axes.Select(axis => new ReportAxis(axis, Key(model, DomainTable(model, axis)).Id)).ToArray();
            return new(m => new MeasureReport(request.Name, keys.FirstOrDefault(),
                changes.Select(pair => (ReportColumn)new ExpressionColumn(pair.Key, pair.Value.Resolve(m))).ToArray())
            {
                AdditionalRows = keys.Skip(1).ToArray(),
                Destination = new(owner.Name, target.Name)
            });
        }
    }
}
