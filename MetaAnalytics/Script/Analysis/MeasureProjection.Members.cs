namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record EntitySet(Attribute Key, Table? Fact, Func<MetaAnalyticsModel, MemberSet> Resolve,
        string Input) : Value;
    private sealed record MemberField(Attribute Attribute) : Value;
    private sealed record MemberSeries(Func<SetOperation, AxisCalculation> Reduce) : Value;
    private record AxisCalculation(Func<MetaAnalyticsModel, MemberExpression> Resolve) : Value
    {
        // A report can retain its expression as well as an equivalent measure.
        internal Scalar? Definition { get; init; }
    }

    private static Scalar? DefinitionOf(Value? value) => value switch
    {
        Scalar s => s,
        AxisCalculation cell => cell.Definition,
        _ => null
    };

    private sealed partial class Projection
    {
        private void BindMembers(IReadOnlyDictionary<string, Attribute>? properties)
        {
            if (bindings == null) return;
            foreach (var b in bindings.Members)
            {
                var table = model.TableList.Single(t => t.Name == b.Dimension);
                if (!declarations.TryGetValue(b.Input, out var input) || input.Kind != Kind.Input ||
                    !model.DimensionTableList.Any(d => d.TableKind == table.TableKind) ||
                    bindings.Properties.Any(p => p.Input == b.Input))
                    throw new InvalidOperationException($"Expected an entity input and dimension for '{b.Input}'.");
                var key = Key(model, table);
                Table? fact = null;
                if (bindings.Facts.SingleOrDefault(f => f.Input == b.Input) is { } source)
                {
                    fact = facts[source.Table];
                    var id = Key(model, fact);
                    if (!model.RelationshipList.Any(r => r.FromAttribute == id && r.ToAttribute == key &&
                        ScriptRelationships.IsDirect(model, r)))
                        throw new InvalidOperationException($"'{b.Input}' needs a dimension keyed by its own row identity.");
                }
                if (!globals.TryAdd(b.Input, new EntitySet(key, fact, _ => new DomainMembers(key.Id), b.Input)))
                    throw new InvalidOperationException($"Ambiguous entity binding '{b.Input}'.");
            }
            foreach (var field in bindings.Properties)
                if (globals.GetValueOrDefault(field.Role) is EntitySet)
                    globals.Add(field.Input, new MemberField(properties![field.Input]));
                else if (IsMemberAxis(field.Role))
                    globals.Add(field.Input, AttributeValue(properties![field.Input]));
            foreach (var date in bindings.Dates)
                globals.Add(date.Input, new DateLiteral(date.Value));
        }

        private AxisCalculation AtAxis(Scalar value, MemberScope scope)
        {
            var dimension = DomainTable(model, members!.Axis);
            if (!Independent(dimension) && model.RelationshipList.Count(r => r.FromTable.Name == value.Fact && r.ToTable == dimension &&
                ScriptRelationships.IsDirect(model, r)) != 1)
                throw new InvalidOperationException($"Expected a direct relationship for '{members.Axis}'.");
            var operand = Operand(value);
            RequireName(operand);
            return new(m => new MemberReading(MeasureId(m, operand), scope));
        }

        private Value? MemberOperation(Call call, Frame frame, int depth)
        {
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            if (query && call is { Operation: "selected", Arguments: [{ Value: Symbol pick }] } &&
                !frame.ContainsKey(pick.Name) && IsMemberAxis(pick.Name))
                return new SelectedRole(pick.Name);
            if (query && call is { Operation: "current", Arguments: [{ Value: Symbol active }] } &&
                !frame.ContainsKey(active.Name) && IsMemberAxis(active.Name))
            {
                var key = Key(model, DomainTable(model, active.Name));
                return new RolePopulation(active.Name, _ => new CurrentMembers(key.Id), ReportOnly: true);
            }
            if (call is { Operation: "count" or "one", Arguments: [{ Name: null } counted] } &&
                (query || call.Operation == "count"))
            {
                var rows = Read(counted.Value);
                if (query && TraversalPopulation(rows) is { } population)
                {
                    var key = Key(model, DomainTable(model, population.Role));
                    if (call.Operation == "one" && key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                        throw new InvalidOperationException("Expected numeric identity.");
                    var op = call.Operation == "one" ? SetOperation.One : SetOperation.Count;
                    return new AxisCalculation(m => new SetReading(population.Resolve(m), op));
                }
                if (rows is Family family)
                    return ReadFamily(family, null, call.Operation == "one" ? SetOperation.One : SetOperation.Count);
                if (call.Operation == "one") return null;
                if (rows is Pairs routes) return new AxisCalculation(m => new PairCount(routes.Resolve(m)));
                if (rows is RoleSlice slice) return ReadSlice(slice, WindowReduction.Count);
                if (rows is RoleSequence sequence)
                    return ReadSlice(new(sequence, 1, int.MaxValue, false), WindowReduction.Count);
                if (rows is EntitySet { Fact: null } set) return new MemberCount(set);
            }
            if (call is { Operation: "by", Arguments: [var amount, { Value: Call { Operation: "in",
                    Arguments: [{ Value: Symbol role }, var domain] } }] } &&
                !frame.ContainsKey(role.Name) && Read(domain.Value) is { } rowsToRead)
            {
                if (query && RestrictedPopulation(rowsToRead, role.Name) is { } population)
                {
                    return RoleSeries(population, Read(amount.Value));
                }
                if (rowsToRead is RoleSlice window)
                {
                    if (role.Name != window.Sequence.Axis)
                        throw new InvalidOperationException($"The window does not supply members of '{role.Name}'.");
                    var operand = IteratedReading(Read(amount.Value), window.Sequence.Key, window.Sequence.Partition);
                    return new MemberSeries(op => ReadSlice(window,
                        op == SetOperation.Mean ? WindowReduction.Mean : WindowReduction.Sum, operand));
                }
                if (rowsToRead is EntitySet eligible)
                {
                    if (eligible.Key != Key(model, DomainTable(model, role.Name)))
                        throw new InvalidOperationException($"The set does not supply members of '{role.Name}'.");
                    var operand = IteratedReading(Read(amount.Value), eligible.Key);
                    return new MemberSeries(op => new(m => new SetReading(eligible.Resolve(m), op, operand.Resolve(m))));
                }
            }
            // A plain role reduction belongs to RoleOperation. Only bind
            // expressions that can supply an explicitly restricted series here.
            if (call is { Operation: "sum" or "mean", Arguments: [var values] } &&
                (values.Value is Symbol or Property or Call { Operation: "for" } or Call { Operation: "by", Arguments: [_, { Value: Call { Operation: "in" } }] }
                    || values.Value is Call f && declarations.ContainsKey(f.Operation)) &&
                Read(values.Value) is MemberSeries series)
                return series.Reduce(call.Operation == "mean" ? SetOperation.Mean : SetOperation.Sum);
            if (call is { Operation: "dependencies", Arguments: [var sourceSet] } &&
                Bind(sourceSet.Value, frame, depth + 1) is GraphRoots roots)
                return roots.Graph.Nodes with { Resolve = _ => new ReachableMembers(roots.Graph.Layout) };
            if (call.Arguments is not [var first, var second]) return null;

            if (first.Name != null || second.Name != null) return null;
            bool combination = call.Operation is "intersect" or "except" or "union";
            if (!combination && call.Operation is not ("where" or "of")) return null;
            var subject = Read(first.Value);
            if (query && call.Operation == "where" && PopulationOf(subject) is { } filtered)
            {
                if (Read(second.Value) is not TypedReading { Kind: CellKind.Boolean } condition)
                    throw new InvalidOperationException("A member condition must be Boolean.");
                return new RolePopulation(filtered.Role, m => new MatchingMembers(filtered.Resolve(m), condition.Resolve(m)),
                    ReportOnly: true);
            }
            // Dispatch on the bound left operand once, even in a chain of pair operations.
            if (combination && subject is Pairs pairs)
                return CombinePairs(call.Operation, pairs, Read(second.Value));
            MemberSet Combine(MemberSet a, MemberSet b) => call.Operation switch
            {
                "intersect" => new MemberIntersection(a, b),
                "except" => new MemberDifference(a, b),
                "union" => new MemberUnion(a, b),
                _ => throw new InvalidOperationException("Expected a set operation.")
            };
            if (query && combination && TraversalPopulation(subject) is { } lhs)
            {
                var other = Read(second.Value);
                if (TraversalPopulation(other) is not { } rhs)
                    throw new InvalidOperationException($"Both sides of '{call.Operation}' must supply members.");
                if (subject is not MixedPopulation && other is not MixedPopulation && lhs.Role == rhs.Role)
                    return new RolePopulation(lhs.Role, m => Combine(lhs.Resolve(m), rhs.Resolve(m)), ReportOnly: true);
                SameDomain(lhs.Role, rhs.Role);
                // Choose storage deterministically for counting or visiting values.
                // Only an explicit consumer can select a coordinate for the set.
                var carrier = string.CompareOrdinal(lhs.Role, rhs.Role) <= 0 ? lhs.Role : rhs.Role;
                return new MixedPopulation(carrier, (m, key) =>
                    Combine(Transfer(lhs.Resolve(m), key), Transfer(rhs.Resolve(m), key)));
            }
            if (subject is not EntitySet left) return null;
            EntitySet Filter(EntitySet set, Term test)
            {
                if (test is Call { Operation: "and", Arguments: [var a, var b] })
                    return Filter(Filter(set, a.Value), b.Value);
                if (Read(test) is MemberField { Attribute: { DataTypeId: "meta:type:Boolean" } flag } &&
                    flag.Table == set.Key.Table && flag.IsNullable != "true")
                    return set with { Resolve = m => new FilteredMembers(set.Resolve(m), flag.Id, "=", new ComparedBoolean(true)) };
                if (test is not Call { Operation: "=" or "!=" or ">" or ">=" or "<" or "<=", Arguments: [var x, var y] } predicate ||
                    Read(x.Value) is not MemberField { Attribute: { } column } || column.Table != set.Key.Table ||
                    column.IsNullable == "true")
                    throw new InvalidOperationException("Expected a non-null predicate on this member.");
                ComparisonOperand operand;
                if (TryInteger(y.Value, out int n) && ScriptModelBuilder.SupportsAggregate("sum", column))
                    operand = new ComparedInteger(n);
                else if (Read(y.Value) is DateLiteral date && column.DataTypeId == "meta:type:Date")
                    operand = new ComparedDate(date.Value);
                else if (Read(y.Value) is BoundText text && column.DataTypeId == "meta:type:String")
                    operand = new ComparedText(text.Text);
                else if (Read(y.Value) is MemberField { Attribute: { } field } && field.Table == column.Table &&
                    field.DataTypeId == column.DataTypeId && field.IsNullable != "true")
                    operand = new ComparedAttribute(field.Id);
                else throw new InvalidOperationException("Comparison operands must belong to the same row and have compatible types.");
                return set with { Resolve = m => new FilteredMembers(set.Resolve(m), column.Id, predicate.Operation, operand) };
            }
            if (call.Operation == "where") return Filter(left, second.Value);

            if (Read(second.Value) is not EntitySet right) return null;
            if (call.Operation is "intersect" or "except" or "union" && left.Key == right.Key && left.Fact == right.Fact)
                return left with { Resolve = m => Combine(left.Resolve(m), right.Resolve(m)) };
            if (call.Operation == "of" && right.Fact is { } source &&
                model.RelationshipList.Count(r => r.FromTable == source && r.ToAttribute == left.Key &&
                    ScriptRelationships.IsDirect(model, r)) == 1)
            {
                var count = Occurrences(source);
                return left with { Resolve = m => new MemberIntersection(left.Resolve(m),
                    new RelatedMembers(left.Key.Id, right.Resolve(m), MeasureId(m, count))) };
            }
            return null;
        }

        private sealed record RolePopulation(string Role, Func<MetaAnalyticsModel, MemberSet> Resolve,
            RankedDomain? Rank = null, bool ReportOnly = false) : Value;

        private sealed record MixedPopulation(string Carrier, Func<MetaAnalyticsModel, string, MemberSet> Resolve) : Value;

        private void SameDomain(string left, string right)
        {
            AnalysisRole Role(string name) =>
                model.AnalysisRoleDomainList.SingleOrDefault(r => r.AnalysisRole.AnalysisSymbol.Name == name)?.AnalysisRole
                ?? throw new InvalidOperationException($"Expected a bound role for '{name}'.");
            if (Role(left).Domain != Role(right).Domain)
                throw new InvalidOperationException($"Roles '{left}' and '{right}' have different member domains.");
        }

        private static MemberSet Transfer(MemberSet set, string key) =>
            set.KeyId == key ? set : new TransferredMembers(key, set);

        private RolePopulation? TraversalPopulation(Value? source, string? target = null)
        {
            if (source is not MixedPopulation mixed) return PopulationOf(source);
            var role = target ?? mixed.Carrier;
            SameDomain(mixed.Carrier, role);
            var key = Key(model, DomainTable(model, role)).Id;
            return new(role, m => mixed.Resolve(m, key), ReportOnly: true);
        }

        private RolePopulation? RestrictedPopulation(Value? source, string role)
        {
            if (TraversalPopulation(source, role) is not { } members) return null;
            if (source is not MixedPopulation && members.Role == role) return members;
            SameDomain(role, members.Role);
            var key = Key(model, DomainTable(model, role)).Id;
            return new(role, m => new MemberIntersection(new SelectedMembers(key),
                Transfer(members.Resolve(m), key)), ReportOnly: true);
        }

        private RolePopulation SelectionOf(string role)
        {
            var members = new SelectedMembers(Key(model, DomainTable(model, role)).Id);
            return new(role, _ => members);
        }

        private RolePopulation? PopulationOf(Value? rows) => rows switch
        {
            RolePopulation combined => combined,
            SelectedRole selected => SelectionOf(selected.Role),
            RankedDomain rank => new(rank.Role, RankingOf(rank), rank),
            Captured c => new(c.Population.Role, RankingOf(c.Population, c), c.Population, true),
            _ => null
        };

        private MemberSeries RoleSeries(RolePopulation population, Value? item)
        {
            var target = DomainTable(model, population.Role);
            var operand = IteratedReading(item, Key(model, target));
            return new MemberSeries(op => new AxisCalculation(m =>
                new SetReading(population.Resolve(m), op, operand.Resolve(m)))
            {
                Definition = !population.ReportOnly && !Independent(target) && DefinitionOf(item) is { Fact: not null } scalar &&
                    (population.Rank == null || scalar.Fact == population.Rank.ModelScore?.Fact)
                    ? ReduceAt(scalar, target, op == SetOperation.Mean ? RoleOperationKind.Mean : RoleOperationKind.Sum,
                        population.Rank)
                    : null
            });
        }

        private MemberSeries DomainSeries(Attribute key, AxisCalculation value)
        {
            var operand = AsReading(value);
            return new(op => new(m => new SetReading(new SelectedMembers(key.Id), op, operand.Resolve(m))));
        }

        private AxisCalculation IteratedReading(Value? value, params Attribute?[] keys)
        {
            if (value is not Scalar { Fact: not null } scalar || scalar.Body is Integer)
                return AsReading(value);
            var operand = ReadingOperand(scalar, keys);
            return new(m => new MemberReading(MeasureId(m, operand), MemberScope.Current));
        }

        private static bool IsNumeric(AxisCalculation cell) =>
            cell is not TypedReading typed || typed.Kind is CellKind.Integer or CellKind.Number;

        private AxisCalculation AsReading(Value? v) => v switch
        {
            AxisCalculation c when IsNumeric(c) => c,
            Scalar { Body: Integer n } => new(_ => new MemberInteger(int.Parse(n.Value.Text, System.Globalization.CultureInfo.InvariantCulture))),
            Scalar s => CurrentReading(s),
            _ => throw new InvalidOperationException("Expected a numeric member reading.")
        };
        private AxisCalculation MemberArithmeticValue(string operation, Value? left, Value? right)
        {
            if (left is AxisCalculation x && !IsNumeric(x) || right is AxisCalculation y && !IsNumeric(y))
                throw new InvalidOperationException("Arithmetic requires numeric operands.");
            var a = AsReading(left);
            var b = AsReading(right);
            Scalar? definition = DefinitionOf(left) is { } l && DefinitionOf(right) is { } r
                ? new Scalar(new Arithmetic(Name(operation), l.Body, r.Body), l.Fact ?? r.Fact) : null;
            if (operation == "/") return new(m => new MemberRatio(a.Resolve(m), b.Resolve(m))) { Definition = definition };
            var op = operation switch
            {
                "+" => MemberOperator.Add, "-" => MemberOperator.Subtract, "*" => MemberOperator.Multiply,
                _ => throw new InvalidOperationException("Unsupported member operation.")
            };
            return new(m => new MemberArithmetic(a.Resolve(m), op, b.Resolve(m))) { Definition = definition };
        }

        private readonly Dictionary<Table, Token> counts = [];
        private Token Occurrences(Table source)
        {
            if (counts.TryGetValue(source, out var existing)) return existing;
            var count = Operand(new Scalar(new Aggregate(Name("count"), Name(source.Name), Name(Key(model, source).Name), false), source.Name));
            RequireName(count);
            return counts[source] = count;
        }

        internal PendingReport MemberReport(MemberRequest request, Stack<string> pending, HashSet<string> consumed)
        {
            var key = globals.GetValueOrDefault(request.Axis) is EntitySet domain
                ? domain.Key : Key(model, DomainTable(model, request.Axis));
            var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { request.Axis };
            ReportAxis? across = null;
            if (request.Across is { } other)
            {
                var second = Key(model, DomainTable(model, other));
                if (!labels.Add(other) || second == key) throw new InvalidOperationException("Expected distinct report axes.");
                across = new(other, second.Id);
            }
            if (request.Counts.Except(request.Fields, StringComparer.Ordinal).Any())
                throw new InvalidOperationException("Expected a requested field to count.");
            var columns = new List<Func<MetaAnalyticsModel, ReportColumn>>();
            foreach (var name in request.Fields)
            {
                if (!labels.Add(name)) throw new InvalidOperationException($"Duplicate field '{name}'.");
                var value = Global(name, 0);
                if (aliases.Contains(name) && consumed.Add(name)) pending.Push(name);
                var count = request.Counts.Contains(name);
                if (value is RoleSlice slice)
                    value = ReadSlice(slice, count ? WindowReduction.Count : WindowReduction.Member);
                else if (count && value is Family family)
                    value = ReadFamily(family, null);
                else if (count) throw new InvalidOperationException($"Expected an ordered set for '{name}'.");
                if (value is Scalar scalar) value = AtAxis(scalar, MemberScope.Current);
                if (value is EntitySet set && set.Key == key)
                    columns.Add(m => new MembershipColumn(name, set.Resolve(m)));
                else if (value is AxisCalculation c)
                    columns.Add(m => new ExpressionColumn(name, c.Resolve(m)));
                else throw new InvalidOperationException($"Cannot evaluate '{name}' on '{request.Axis}'.");
            }
            if (columns.Count == 0) throw new InvalidOperationException("Expected at least one requested field.");
            return new(m => new MeasureReport("members", request.Axis, key.Id, columns.Select(c => c(m)).ToArray(), across: across))
                { MemberRequest = true };
        }
    }
}
