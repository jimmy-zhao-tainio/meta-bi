namespace MetaAnalytics.Script;

// A coordinate names the actual key, independently of its position in a report.
public abstract record Coordinate(string Key);
public sealed record ResetKey(string KeyId, MemberScope Scope) : Coordinate(KeyId);
public sealed record ReferenceKey(string KeyId, string Source) : Coordinate(KeyId);
public sealed record ChooseKeys(MemberSet Rows) : Coordinate(Rows.KeyId)
{
    // Both a measure filter and current(role) can consume this same choice.
    public ValueSlot Slot { get; } = new();
    // Two choices made in one bracket share the same incoming coordinates.
    // Retain that identity even when a later choice replaces one of them.
    public IReadOnlyList<Coordinate> Input { get; internal init; } = [];
    public IEnumerable<ChooseKeys> Dependencies => Input.OfType<ChooseKeys>().Where(c => c.Key != Key);
}

public sealed record BoundReading(string MeasureId, IReadOnlyList<Coordinate> Coordinates) : MemberExpression;

// Evaluate these sets at the incoming cell. References below the iterator
// or displacement use those same sets, including ties and the empty set.
public sealed record HeldReading(IReadOnlyList<ChooseKeys> Choices, MemberExpression Operand) : MemberExpression;

// Intermediate only. The report writers receive choices whose scores already
// carry their enclosing coordinates, never a request to reinterpret a bracket.
internal sealed record InContext(MemberExpression Body, IReadOnlyList<Coordinate> Changes) : MemberExpression;

internal static class BoundReadings
{
    // Both branches see the same candidate population. In particular the
    // right operand of a difference must not be ranked inside the left one.
    internal static MemberSet BindSet(MemberSet rows, Func<ReportRanking, ReportRanking> visit,
        Func<CurrentMembers, MemberSet>? current = null,
        Func<MemberExpression, string?, MemberExpression>? read = null) => rows switch
    {
        CurrentMembers active when current != null => current(active),
        ReportRanking rank => visit(rank),
        TransferredMembers t => t with { Source = BindSet(t.Source, visit, current, read) },
        MemberCombination pair when pair.Left.KeyId != pair.Right.KeyId =>
            throw new InvalidOperationException("Set operands require the same member key."),
        MemberCombination pair => pair with { Left = BindSet(pair.Left, visit, current, read), Right = BindSet(pair.Right, visit, current, read) },
        DatedMembers d when read != null => d with
        {
            Start = d.Start == null ? null : read(d.Start, null),
            End = read(d.End, null)
        },
        MatchingMembers test when read != null => test with
        {
            Source = BindSet(test.Source, visit, current, read),
            Predicate = read(test.Predicate, test.KeyId)
        },
        _ => rows
    };

    internal static IEnumerable<ReportRanking> Rankings(MemberSet rows) => rows switch
    {
        ReportRanking rank => [rank],
        TransferredMembers t => Rankings(t.Source),
        MatchingMembers match => Rankings(match.Source),
        MemberCombination pair => Rankings(pair.Left).Concat(Rankings(pair.Right)),
        _ => []
    };

    internal static bool UsesReference(MemberExpression value, string key) => value switch
    {
        LetValue v => UsesReference(v.Argument, key) || UsesReference(v.Body, key),
        LetMembers v => Rankings(v.Argument).Any(r => UsesReference(r.Score, key)) || UsesReference(v.Body, key),
        HeldReading h => UsesReference(h.Operand, key) ||
            h.Choices.Any(c => Rankings(c.Rows).Any(r => UsesReference(r.Score, key))),
        BoundReading read => read.Coordinates.Any(c => c is ReferenceKey r && r.Source == key ||
            c is ChooseKeys choice && Rankings(choice.Rows).Any(r => UsesReference(r.Score, key))),
        SetReading s => Rankings(s.Source).Any(r => UsesReference(r.Score, key)) ||
            s.Operand != null && UsesReference(s.Operand, key),
        MemberRatio r => UsesReference(r.Numerator, key) || UsesReference(r.Denominator, key),
        PreviousReading p => UsesReference(p.Operand, key),
        OrderedWindowReading w => w.Sorts.Any(s => UsesReference(s.Value, key)) ||
            w.Operand != null && UsesReference(w.Operand, key),
        MemberArithmetic a => UsesReference(a.Left, key) || UsesReference(a.Right, key),
        MemberFunction f => UsesReference(f.Operand, key) || f.Other != null && UsesReference(f.Other, key),
        NormalProbability p => UsesReference(p.Centre, key) || UsesReference(p.Spread, key) || UsesReference(p.Threshold, key),
        NormalQuantile q => UsesReference(q.Centre, key) || UsesReference(q.Spread, key) || UsesReference(q.Probability, key),
        CalendarScalar d => UsesReference(d.Operand, key) || d.Other != null && UsesReference(d.Other, key),
        MemberChoice c => UsesReference(c.Test, key) || UsesReference(c.Yes, key) || UsesReference(c.No, key),
        _ => false
    };

    internal static MemberExpression AtSelection(MetaAnalyticsModel model, Measure root, Func<Measure, MemberExpression> bind)
    {
        MemberExpression Expand(Measure measure)
        {
            if (model.MeasureConstantList.Any(c => c.Measure == measure))
                return new MemberReading(measure.Id, MemberScope.Current);
            // Re-evaluate the calculation at the chosen members. Summing the
            // precomputed ratios of individual members changes the question.
            if (model.RatioMeasureList.SingleOrDefault(r => r.Measure == measure) is { } ratio)
                return new MemberRatio(Expand(ratio.NumeratorMeasure), Expand(ratio.DenominatorMeasure));
            if (model.MeasureArithmeticList.SingleOrDefault(a => a.Measure == measure) is { } arithmetic)
            {
                var op = arithmetic.ArithmeticOperation;
                var kind = model.AdditionList.Any(a => a.ArithmeticOperation == op) ? MemberOperator.Add
                    : model.SubtractionList.Any(a => a.ArithmeticOperation == op) ? MemberOperator.Subtract
                    : model.MultiplicationList.Any(a => a.ArithmeticOperation == op) ? MemberOperator.Multiply
                    : throw new InvalidOperationException("Unsupported arithmetic operation.");
                var zero = model.TreatMissingOperandsAsZeroList.Any(p => p.MissingOperandPolicy == arithmetic.MissingOperandPolicy);
                if (!zero && !model.PropagateMissingOperandsList.Any(p => p.MissingOperandPolicy == arithmetic.MissingOperandPolicy))
                    throw new InvalidOperationException("Unsupported missing operand policy.");
                return new MemberArithmetic(Expand(arithmetic.LeftMeasure), kind, Expand(arithmetic.RightMeasure))
                    { MissingAsZero = zero };
            }
            return bind(measure);
        }
        return Expand(root);
    }

    internal static MemberExpression Resolve(MetaAnalyticsModel model, MemberExpression body)
    {
        var held = new HashSet<ChooseKeys>(ReferenceEqualityComparer.Instance);

        // Bind before descending. A nested current() must refer to the chosen
        // members, even when a new candidate would change their rank.
        MemberExpression Hold(IEnumerable<ChooseKeys> choices, Func<MemberExpression> build)
        {
            var fresh = choices.Where(held.Add).ToArray();
            var result = build();
            foreach (var choice in fresh) held.Remove(choice);
            return fresh.Length == 0 ? result : new HeldReading(fresh, result);
        }

        MemberExpression At(Measure root, IReadOnlyList<Coordinate> frame) => AtSelection(model, root, measure =>
        {
            if (model.PreviousRoleMeasureList.SingleOrDefault(p => p.RoleReading.Measure == measure)
                is { RoleReading: var prior })
            {
                var source = new MemberReading(prior.SourceMeasure.Id, MemberScope.Current);
                return Visit(new PreviousReading(prior.Relationship.ToAttribute.Id, source), frame);
            }
            foreach (var change in frame)
                if (model.RelationshipList.Count(r => r.FromTable == measure.Table && r.ToAttribute.Id == change.Key &&
                        ScriptRelationships.IsDirect(model, r)) != 1)
                    throw new InvalidOperationException($"Changing '{change.Key}' requires one direct path from '{measure.Name}'.");
            return new BoundReading(measure.Id, frame);
        });

        MemberExpression Visit(MemberExpression expr, IReadOnlyList<Coordinate> frame)
        {
            // Ranking supplies its own candidate. Other coordinates remain
            // available to the score, including earlier choices on other roles.
            IReadOnlyList<Coordinate> Except(string key) => frame.Where(c => c.Key != key).ToArray();
            ReportRanking Rank(ReportRanking source) =>
                source with { Score = Visit(source.Score, Except(source.KeyId)) };

            // A choice already belongs to its incoming frame. Rebinding its
            // scores here would re-run the choice under later assignments.
            MemberSet Current(CurrentMembers active) => frame.SingleOrDefault(c => c.Key == active.KeyId) switch
            {
                null => active,
                ChooseKeys choice when held.Contains(choice) =>
                    new LocalMembers(choice.Key, choice.Slot, choice.Rows.Chronology),
                ChooseKeys choice => choice.Rows,
                ResetKey { Scope: MemberScope.Selection } => new SelectedMembers(active.KeyId),
                ResetKey { Scope: MemberScope.EntireDomain } => new AllMembers(active.KeyId),
                _ => throw new InvalidOperationException("Cannot enumerate a role reference as a population.")
            };

            MemberExpression Read(MemberExpression operand) => Visit(operand, frame);
            MemberSet Members(MemberSet rows) => BindSet(rows, Rank, Current,
                (value, key) => key == null ? Read(value) : Visit(value, Except(key)));
            MemberExpression Across(string key, Func<MemberExpression> build)
            {
                if (frame.OfType<ReferenceKey>().Any(r => r.Source == key))
                    throw new InvalidOperationException($"Cannot rebind the source of a role reference '{key}'.");
                return Hold(frame.OfType<ChooseKeys>().Where(c => c.Key != key), build);
            }
            MemberExpression? Optional(MemberExpression? operand) => operand == null ? null : Read(operand);

            switch (expr)
            {
                case InContext scope:
                    var keys = scope.Changes.Select(c => c.Key).ToHashSet();
                    if (keys.Count != scope.Changes.Count)
                        throw new InvalidOperationException("Duplicate role in a coordinate change.");
                    // Selector scores visit candidates before the new bracket
                    // takes effect. All selectors see the same incoming choices.
                    MemberExpression ApplyChanges()
                    {
                        var next = frame.Where(c => !keys.Contains(c.Key)).ToList();
                        foreach (var change in scope.Changes)
                            next.Add(change is ChooseKeys pick ? new ChooseKeys(Members(pick.Rows)) { Input = frame } : change);
                        return Visit(scope.Body, next);
                    }
                    return scope.Changes.Any(c => c is ChooseKeys)
                        ? Hold(frame.OfType<ChooseKeys>(), ApplyChanges) : ApplyChanges();
                case MemberRatio r:
                    return new MemberRatio(Read(r.Numerator), Read(r.Denominator));
                case MemberArithmetic op:
                    return op with { Left = Read(op.Left), Right = Read(op.Right) };
                case MemberFunction f:
                    return f with { Operand = Read(f.Operand), Other = Optional(f.Other) };
                case CalendarScalar d:
                    return d with { Operand = Read(d.Operand), Other = Optional(d.Other) };
                case MemberAttribute a when !frame.Any(c => model.AttributeList.Any(field =>
                    field.Id == c.Key && field.Table == model.AttributeList.Single(t => t.Id == a.AttributeId).Table)):
                    return a;
                case MemberChoice c:
                    return new MemberChoice(Read(c.Test), Read(c.Yes), Read(c.No));
                case NormalQuantile q:
                    return q with { Centre = Read(q.Centre), Spread = Read(q.Spread), Probability = Read(q.Probability) };
                case NormalProbability p:
                    return p with { Centre = Read(p.Centre), Spread = Read(p.Spread), Threshold = Read(p.Threshold) };
                case MemberReading { Scope: MemberScope.Current } m when frame.Count > 0:
                    return At(model.MeasureList.Single(v => v.Id == m.MeasureId), frame);
                case LetValue v:
                    return v with { Argument = Read(v.Argument), Body = Read(v.Body) };
                case LetMembers v:
                    return v with { Argument = Members(v.Argument), Body = Read(v.Body) };
                case RoleFilter f:
                    return frame.SingleOrDefault(c => c.Key == f.KeyId) switch
                    {
                        null => f,
                        ResetKey { Scope: MemberScope.Selection } => f with { Scope = MemberScope.Selection },
                        ResetKey => new MemberInteger(0),
                        _ => new MemberInteger(1)
                    };
                case LocalValue or MemberInteger or MemberDecimal or MemberDate or MemberText or GroupedRole or MemberEmpty:
                    return expr;
                case SetReading { Source: ReportRanking or SelectedMembers or MemberCombination or TransferredMembers or CurrentMembers or LocalMembers or DatedMembers or MatchingMembers } s:
                    return Across(s.Source.KeyId, () => s with
                    {
                        Source = Members(s.Source),
                        Operand = s.Operand == null ? null : Visit(s.Operand, Except(s.Source.KeyId))
                    });
                case SetReading s when frame.Count == 0:
                    return s with { Operand = Optional(s.Operand) };
                case PreviousReading p:
                    if (frame.Any(c => c.Key == p.KeyId))
                        throw new InvalidOperationException("Previous requires one current member on its role.");
                    return Across(p.KeyId, () => p with { Operand = Read(p.Operand) });
                case OrderedWindowReading w:
                    if (frame.Any(c => c.Key == w.KeyId))
                        throw new InvalidOperationException("An ordered window requires its own current member.");
                    return Across(w.KeyId, () => w with
                    {
                        Sorts = w.Sorts.Select(s => s.Value is MemberAttribute ? s : s with { Value = Read(s.Value) }).ToArray(),
                        Operand = Optional(w.Operand)
                    });
                case SampleReading s when frame.Count == 0:
                    return s with { At = Optional(s.At) };
                default:
                    if (frame.Count != 0)
                        throw new InvalidOperationException("Cannot re-evaluate this expression under changed coordinates.");
                    return expr;
            }
        }
        return Visit(body, []);
    }
}
