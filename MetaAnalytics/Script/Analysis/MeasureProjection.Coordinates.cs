namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record Routed(Scalar Amount, string Role, string TargetKeyId, bool ReplaceRow) : Value;
    private sealed record Conditional(Scalar Amount, string Left, string Right, CoordinateTest Test) : Value
    {
        internal bool Matches(string a, string b) => (a == Left && b == Right) || (a == Right && b == Left);
    }

    // Ordered pairs carry both keys through every operation. In particular,
    // a projection onto two independent lists of keys loses correlation.
    private sealed record Pairs(PairAxes Axes, Func<MetaAnalyticsModel, PairSet> Resolve) : Value;

    private sealed partial class Projection
    {
        private static Pairs CombinePairs(string operation, Pairs left, Value? operand)
        {
            if (operand is not Pairs right || left.Axes != right.Axes)
                throw new InvalidOperationException($"Both sides of '{operation}' require the same roles in the same order.");
            PairSet Combine(PairSet a, PairSet b) => operation switch
            {
                "intersect" => new PairIntersection(a, b),
                "except" => new PairDifference(a, b),
                "union" => new PairUnion(a, b),
                _ => throw new InvalidOperationException("Expected a set operation.")
            };
            return left with { Resolve = m => Combine(left.Resolve(m), right.Resolve(m)) };
        }

        private Value? CoordinateOperation(Call call, Frame frame, int depth)
        {
            if (call.Operation is not ("cross" or "where" or "in" or "scope") ||
                call.Arguments is not [{ Name: null } first, { Name: null } second]) return null;

            Value? Read(Term v) => Bind(v, frame, depth + 1);
            AnalysisRoleDomain? Role(string name) => frame.ContainsKey(name) ? null :
                model.AnalysisRoleDomainList.SingleOrDefault(r => r.AnalysisRole.AnalysisSymbol.Name == name);
            PairAxes? Axes(string left, string right) =>
                left != right && Role(left) is { } a && Role(right) is { } b
                    ? new(Key(model, a.Table).Id, Key(model, b.Table).Id) : null;

            if (call.Operation == "cross" && first.Value is Symbol x && second.Value is Symbol y &&
                Axes(x.Name, y.Name) is { } grid)
                return new Pairs(grid, _ => new PairProduct(grid));

            if (call.Operation == "in" && first.Value is Call { Operation: "distinct", Arguments: [
                    { Value: Call { Operation: "tuple", Arguments: [{ Value: Symbol a }, { Value: Symbol b }] } }] }
                && second.Value is Symbol input && BoundFact(input.Name, frame) is { } source &&
                Axes(a.Name, b.Name) is { } observed)
            {
                RequirePaths(source, observed);
                // Membership is a fact of occurrence, independent of every
                // measured amount. Count the non-null key, including zero sales.
                var count = Occurrences(source);
                return new Pairs(observed, m => new ObservedPairs(observed, MeasureId(m, count)));
            }

            if (call.Operation == "where" && second.Value is Call { Operation: "=" or "!=",
                Arguments: [var lhs, var rhs] } compare)
            {
                (string Role, Attribute Field)? Field(Term t)
                {
                    if (t is Symbol s && Role(s.Name) is { } role)
                        return (s.Name, Key(model, role.Table));
                    if (t is Property { Subject: Symbol p } member && Role(p.Name) is { } bound &&
                        model.AttributeList.SingleOrDefault(f => f.Table == bound.Table &&
                            f.Name == member.Name && f.IsNullable != "true") is { } field)
                        return (p.Name, field);
                    return null;
                }
                if (Field(lhs.Value) is not { } l || Field(rhs.Value) is not { } r ||
                    Axes(l.Role, r.Role) is not { } axes || l.Field.DataTypeId != r.Field.DataTypeId)
                    return null;
                if (lhs.Value is Symbol && rhs.Value is Symbol &&
                    Role(l.Role)!.AnalysisRole.Domain != Role(r.Role)!.AnalysisRole.Domain)
                    throw new InvalidOperationException("Key equality requires a common role domain.");
                var test = new CoordinateTest(l.Field.Id, r.Field.Id, compare.Operation == "=");
                return Read(first.Value) switch
                {
                    Scalar { Fact: not null } amount => new Conditional(amount, l.Role, r.Role, test),
                    Pairs set when set.Axes == axes || set.Axes == new PairAxes(axes.RightKeyId, axes.LeftKeyId)
                        => new Pairs(set.Axes, m => new MatchingPairs(set.Resolve(m), test)),
                    _ => null
                };
            }

            if (call.Operation != "scope") return null;
            if (second.Value is Call { Operation: "via", Arguments: [
                    { Value: Symbol axis }, { Value: Property { Subject: Symbol owner } path }] } &&
                Role(axis.Name) is { } current && BoundFact(owner.Name, frame) is { } fact &&
                bindings?.Routes.SingleOrDefault(p => p.Input == owner.Name && p.Property == path.Name &&
                    p.Role == axis.Name) is { } route && Read(first.Value) is Scalar amountAtRole)
            {
                var link = model.RelationshipList.Single(r => r.FromTable == fact &&
                    r.FromAttribute.Name == route.ForeignKey && ScriptRelationships.IsDirect(model, r));
                // If the row already filters the routed fact, replacing it
                // would also change every other fact that sees that row.
                // A separate physical role can instead narrow just one fact.
                bool replace = model.RelationshipList.Any(r => r.FromTable == fact && r.ToTable == current.Table);
                if (amountAtRole.Body is not Reference reference ||
                    !DependsOnFact(model.MeasureList.Single(m => m.Name == reference.Name.Text), fact, replace) ||
                    (!replace && model.RelationshipList.Any(r => r.ToTable == link.ToTable && r.FromTable != fact)) ||
                    link.ToAttribute.DataTypeId != Key(model, current.Table).DataTypeId)
                    throw new InvalidOperationException("A route must affect its bound fact alone and use compatible keys.");
                return new Routed(amountAtRole, axis.Name, link.ToAttribute.Id, replace);
            }
            if (Read(second.Value) is Pairs pairs && Read(first.Value) is Scalar { Fact: { } table } value)
            {
                RequirePaths(facts[table], pairs.Axes);
                var name = Operand(value);
                RequireName(name);
                return new AxisCalculation(m =>
                {
                    var set = pairs.Resolve(m);
                    return BoundReadings.AtSelection(m, m.MeasureList.Single(v => v.Name == name.Text), leaf =>
                    {
                        foreach (var key in new[] { set.Axes.LeftKeyId, set.Axes.RightKeyId })
                            if (m.RelationshipList.Count(r => r.FromTable == leaf.Table && r.ToAttribute.Id == key &&
                                ScriptRelationships.IsDirect(m, r)) != 1)
                                throw new InvalidOperationException($"'{leaf.Name}' needs a direct path to each endpoint.");
                        return new PairReading(set, leaf.Id);
                    });
                });
            }
            return null;
        }

        private bool DependsOnFact(Measure value, Table fact, bool exclusive)
        {
            var pending = new Stack<Measure>();
            var visited = new HashSet<Measure>();
            pending.Push(value);
            bool found = false;
            while (pending.TryPop(out var m))
            {
                if (!visited.Add(m)) continue;
                if (m.SourceAttribute is { } field)
                {
                    if (field.Table == fact) found = true;
                    else if (exclusive) return false;
                }
                else if (model.MeasureArithmeticList.SingleOrDefault(a => a.Measure == m) is { } op)
                {
                    pending.Push(op.LeftMeasure);
                    pending.Push(op.RightMeasure);
                }
                else if (model.RatioMeasureList.SingleOrDefault(r => r.Measure == m) is { } ratio)
                {
                    pending.Push(ratio.NumeratorMeasure);
                    pending.Push(ratio.DenominatorMeasure);
                }
                else if (!model.MeasureConstantList.Any(c => c.Measure == m)) return false;
            }
            return found;
        }

        private void RequirePaths(Table fact, PairAxes axes)
        {
            foreach (var id in new[] { axes.LeftKeyId, axes.RightKeyId })
                if (model.RelationshipList.Count(r => r.FromTable == fact && r.ToAttribute.Id == id &&
                    ScriptRelationships.IsDirect(model, r)) != 1)
                    throw new InvalidOperationException($"Expected one direct relationship on '{fact.Name}' for each endpoint.");
        }

        internal static string MeasureId(MetaAnalyticsModel m, Token name) =>
            m.MeasureList.Single(v => v.Name == name.Text).Id;

        internal PendingReport Summary(IReadOnlyList<SummaryItem> items, Stack<string> pending, HashSet<string> consumed)
        {
            var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var columns = new List<Func<MetaAnalyticsModel, ReportColumn>>();
            foreach (var item in items)
            {
                var path = item.Name.Split('.');
                var value = Global(path[0], 0);
                foreach (var field in path.Skip(1))
                    value = value switch
                    {
                        Fields record => record.Members.GetValueOrDefault(field),
                        Fit fit => fit.Property(field),
                        _ => null
                    };
                if (aliases.Contains(path[0]) && consumed.Add(path[0])) pending.Push(path[0]);
                var label = item.Count ? $"count({item.Name})" : item.Name;
                if (!labels.Add(label)) throw new InvalidOperationException($"Duplicate field '{label}'.");
                if (item.Count && value is Roots rates)
                    columns.Add(_ => new ExpressionColumn(label, new SeriesReading(rates.Count)));
                else if (item.Count && value is Pairs pairs)
                    columns.Add(m => new CardinalityColumn(label, pairs.Resolve(m)));
                else if (item.Count && value is EntitySet set)
                    columns.Add(m => new MemberCountColumn(label, set.Resolve(m)));
                else if (!item.Count && value is MemberCount count)
                    columns.Add(m => new MemberCountColumn(label, count.Rows.Resolve(m), count.Distinct?.Id));
                else if (!item.Count && value is PickedField picked)
                    columns.Add(m => new PositionColumn(label, picked.Row.Source.Resolve(m),
                        picked.Row.Index, picked.Column.Id, picked.DaysUntil));
                else if (!item.Count && value is OrderedReading pick)
                {
                    var operand = Operand(pick.Amount);
                    RequireName(operand);
                    columns.Add(m => new OrderedMeasureColumn(label, MeasureId(m, operand),
                        pick.Key.Id, pick.Position.Id, pick.Last));
                }
                else if (!item.Count && value is AxisCalculation calculation)
                    columns.Add(m => calculation.Resolve(m) switch
                    {
                        PairReading p => new SetMeasureColumn(label, p.Set, p.MeasureId),
                        PairCount p => new CardinalityColumn(label, p.Set),
                        var expression => new ExpressionColumn(label, expression)
                    });
                else if (!item.Count && value is Scalar { Fact: not null } scalar)
                {
                    var operand = Operand(scalar);
                    RequireName(operand);
                    columns.Add(m => new MeasureColumn(label, MeasureId(m, operand)));
                }
                else throw new InvalidOperationException($"Unsupported summary field '{label}'.");
            }
            return new(m => new MeasureReport("summary", null, columns.Select(c => c(m)).ToArray()));
        }
    }
}
