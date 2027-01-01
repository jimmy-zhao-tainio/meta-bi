namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record EntitySet(Attribute Key, Table? Fact, Func<MetaAnalyticsModel, MemberSet>? Selection,
        string Input) : Value
    {
        internal MemberSet Resolve(MetaAnalyticsModel m) => Selection?.Invoke(m) ?? new DomainMembers(Key.Id);
    }
    private sealed record MemberField(Attribute Attribute) : Value;
    private sealed record MemberSeries(Func<SetOperation, AxisCalculation> Reduce, Sample? Observations = null) : Value;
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
                if (!globals.TryAdd(b.Input, new EntitySet(key, fact, null, b.Input)))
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
            if (call is { Operation: "selected", Arguments: [{ Value: Symbol pick }] } &&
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
                if (call.Operation == "count" && rows is MemberSeries countedSeries)
                    return countedSeries.Reduce(SetOperation.Count);
                if (rows is ProjectedItems mapped && call.Operation == "count") rows = mapped.Source;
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
            if (call is { Operation: "by", Arguments: [var amount, var populationArg] })
            {
                if (populationArg.Value is Call { Operation: "in", Arguments: [{ Value: Symbol role }, var domain] }
                    && !frame.ContainsKey(role.Name))
                {
                    var set = Read(domain.Value);
                    if (RestrictedPopulation(set, role.Name) is { } restricted)
                        return RoleSeries(restricted, Read(amount.Value));
                    if (set is RoleSlice window)
                    {
                        if (role.Name != window.Sequence.Axis)
                            throw new InvalidOperationException($"The window does not supply members of '{role.Name}'.");
                        return WindowSeries(window, Read(amount.Value));
                    }
                    if (set is EntitySet eligible)
                    {
                        if (eligible.Key != Key(model, DomainTable(model, role.Name)))
                            throw new InvalidOperationException($"The set does not supply members of '{role.Name}'.");
                        var operand = IteratedReading(Read(amount.Value), eligible.Key);
                        return SetSeries(eligible.Resolve, operand);
                    }
                    if (set is MemberSeries or ProjectedItems)
                        throw new InvalidOperationException($"Expected members of '{role.Name}' in the restriction.");
                    return null;
                }
                // The collection supplies a coordinate only if its members
                // still share a single reference.
                var rows = populationArg.Value is Symbol name && !frame.ContainsKey(name.Name) && IsMemberAxis(name.Name)
                    ? SelectionOf(name.Name) : Read(populationArg.Value);
                if (rows is MixedPopulation)
                {
                    var label = populationArg.Value is Symbol symbol ? symbol.Name : "members";
                    throw new InvalidOperationException($"Choose a role for '{label}'. Use 'by role in {label}'.");
                }
                if (rows is MemberSeries or ProjectedItems)
                    throw new InvalidOperationException("A coordinate requires a collection of members.");
                if (PopulationOf(rows) is { } population)
                    return RoleSeries(population, Read(amount.Value));
                if (rows is EntitySet { Fact: null } entities)
                {
                    var item = Read(amount.Value);
                    if (entities.Selection != null)
                        return SetSeries(entities.Resolve, IteratedReading(item, entities.Key));
                    return SelectedSeries(entities.Key, m => new SelectedMembers(entities.Key.Id), item);
                }
                if (rows is RoleSlice span) return WindowSeries(span, Read(amount.Value));
                if (rows is RoleSequence order)
                    return WindowSeries(new(order, 1, int.MaxValue, false), Read(amount.Value));
            }
            if (call is { Operation: "sum" or "mean" or "min" or "max" or "first" or "last", Arguments: [var values] })
            {
                bool known = values.Value is Call { Operation: "known", Arguments.Count: 1 };
                var argument = known ? ((Call)values.Value).Arguments[0].Value : values.Value;
                if ((argument is Symbol or Property or Call { Operation: "for" or "by" }
                    || argument is Call f && declarations.ContainsKey(f.Operation)) && Read(argument) is MemberSeries series)
                {
                    var op = call.Operation switch
                    {
                        "sum" => SetOperation.Sum, "mean" => SetOperation.Mean,
                        "min" => SetOperation.Min, "max" => SetOperation.Max,
                        "first" => known ? SetOperation.FirstKnown : SetOperation.First,
                        _ => known ? SetOperation.LastKnown : SetOperation.Last
                    };
                    var reduced = series.Reduce(op);
                    if (query && op == SetOperation.Mean && series.Observations is { } sample)
                        return new SampleMean(sample, reduced.Resolve) { Definition = reduced.Definition };
                    return !query && reduced.Definition is { } definition ? definition : reduced;
                }
            }
            if (call is { Operation: "dependencies", Arguments: [var sourceSet] } &&
                Bind(sourceSet.Value, frame, depth + 1) is GraphRoots roots)
                return roots.Graph.Nodes with { Selection = _ => new ReachableMembers(roots.Graph.Layout) };
            if (call.Arguments is not [var first, var second]) return null;

            if (first.Name != null || second.Name != null) return null;
            bool combination = call.Operation is "intersect" or "except" or "union";
            if (!combination && call.Operation is not ("where" or "of")) return null;
            var subject = Read(first.Value);
            if (query && call.Operation == "where" && PopulationOf(subject) is { } filtered)
            {
                var test = Bind(second.Value, new Frame(frame) { Predicate = true }, depth + 1);
                if (TypedOperand(test) is not { Kind: CellKind.Boolean } condition)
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
                    return set with { Selection = m => new FilteredMembers(set.Resolve(m), flag.Id, "=", new ComparedBoolean(true)) };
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
                return set with { Selection = m => new FilteredMembers(set.Resolve(m), column.Id, predicate.Operation, operand) };
            }
            if (call.Operation == "where") return Filter(left, second.Value);

            if (Read(second.Value) is not EntitySet right) return null;
            if (call.Operation is "intersect" or "except" or "union" && left.Key == right.Key && left.Fact == right.Fact)
                return left with { Selection = m => Combine(left.Resolve(m), right.Resolve(m)) };
            if (call.Operation == "of" && right.Fact is { } source &&
                model.RelationshipList.Count(r => r.FromTable == source && r.ToAttribute == left.Key &&
                    ScriptRelationships.IsDirect(model, r)) == 1)
            {
                var count = Occurrences(source);
                return left with { Selection = m => new MemberIntersection(left.Resolve(m),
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

        private MemberSeries WindowSeries(RoleSlice window, Value? item)
        {
            var operand = IteratedReading(item, window.Sequence.Key, window.Sequence.Partition);
            return new(op => op switch
            {
                SetOperation.Count => ReadSlice(window, WindowReduction.Count),
                SetOperation.Mean => ReadSlice(window, WindowReduction.Mean, operand),
                SetOperation.Sum => ReadSlice(window, WindowReduction.Sum, operand),
                _ => throw new InvalidOperationException($"'{op}' is not supported on an ordered window.")
            });
        }

        private MemberSeries RoleSeries(RolePopulation population, Value? item)
        {
            var key = Key(model, DomainTable(model, population.Role));
            if (population.ReportOnly)
                return SetSeries(population.Resolve, item as TypedReading ?? IteratedReading(item, key));
            return SelectedSeries(key, population.Resolve, item, population.Rank);
        }

        private MemberSeries SelectedSeries(Attribute key, Func<MetaAnalyticsModel, MemberSet> select,
            Value? item, RankedDomain? rank = null)
        {
            if (item is Scalar { Fact: not null, Body: not Integer } amount) item = Named(amount);
            var operand = item as TypedReading ?? IteratedReading(item, key);
            var series = SetSeries(select, operand, op =>
                !Independent(key.Table) && DefinitionOf(item) is { Fact: not null } scalar &&
                (rank == null || scalar.Fact == rank.ModelScore?.Fact)
                    ? ReduceAt(scalar, key.Table, op == SetOperation.Mean ? RoleOperationKind.Mean : RoleOperationKind.Sum, rank)
                    : null);
            // The statistics writers read a measure over one selected dimension.
            // Keep that option only if it represents the complete series.
            if (rank == null &&
                DefinitionOf(item) is { Body: Reference r, Fact: not null, IsPredicate: false })
                return series with { Observations = new Sample(key, [(new Symbol(r.Name.Text), r.Name)]) };
            return series;
        }

        private static MemberSeries SetSeries(Func<MetaAnalyticsModel, MemberSet> population, AxisCalculation operand,
            Func<SetOperation, Scalar?>? definition = null) => new(op =>
        {
            if (op == SetOperation.Count) return new(m => new SetReading(population(m), op));
            if (op is SetOperation.Sum or SetOperation.Mean)
            {
                if (!IsNumeric(operand)) throw new InvalidOperationException("Expected numeric readings.");
                return new AxisCalculation(m => new SetReading(population(m), op, operand.Resolve(m)))
                    { Definition = definition?.Invoke(op) };
            }
            var kind = operand is TypedReading typed ? typed.Kind : CellKind.Number;
            if (kind is CellKind.Text or CellKind.Boolean)
                throw new InvalidOperationException("Expected numeric or date readings.");
            return new TypedReading(kind, m =>
            {
                var source = population(m);
                if (op is not (SetOperation.Min or SetOperation.Max) && source.Chronology == null)
                    throw new InvalidOperationException("First and last require an ordered population.");
                return new SetReading(source, op, operand.Resolve(m));
            });
        });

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
