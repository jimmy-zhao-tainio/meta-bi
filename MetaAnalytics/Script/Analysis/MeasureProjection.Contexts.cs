namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record KeySelection(string Role, Attribute Key, int ValueAt) : Value;
    private sealed record PeriodSelection(string Role, Attribute Key, Attribute Period, PeriodShift? Shift = null) : Value;
    private sealed record RoleSequence(string Axis, Attribute Key, Attribute? Partition,
        Func<MetaAnalyticsModel, WindowSort[]> Resolve) : Value;
    private sealed record RoleSlice(RoleSequence Sequence, int Start, int End, bool Relative) : Value;

    private sealed partial class Projection
    {
        private void BindContexts()
        {
            if (bindings == null) return;
            void CheckInput(string name, string type)
            {
                if (!model.AnalysisInputList.Any(i => i.AnalysisSymbol.Name == name && i.AnalysisType.Name == type)
                    || bindings.Properties.Any(p => p.Input == name) || bindings.Facts.Any(f => f.Input == name)
                    || globals.ContainsKey(name))
                    throw new InvalidOperationException($"Expected one {type} binding for '{name}'.");
            }

            foreach (var group in bindings.ModelMeasures.GroupBy(b => b.Input))
            {
                CheckInput(group.Key, "Model");
                var fields = new Dictionary<string, Value?>(StringComparer.Ordinal);
                foreach (var b in group)
                {
                    if (globals.GetValueOrDefault(b.Measure) is not Scalar measure ||
                        !fields.TryAdd(b.Property, measure))
                        throw new InvalidOperationException($"Expected one model measure for '{group.Key}.{b.Property}'.");
                }
                globals.Add(group.Key, new Fields(fields));
            }

            foreach (var k in bindings.Keys)
            {
                var table = DomainTable(model, k.Role);
                var key = Key(model, table);
                CheckInput(k.Input, ((Symbol)declarations[k.Role].Body).Name);
                if (key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                    throw new InvalidOperationException($"Expected an integer member key for '{k.Input}'.");
                globals.Add(k.Input, new KeySelection(k.Role, key, k.Key));
            }

            foreach (var b in bindings.KeySets)
            {
                var key = Key(model, DomainTable(model, b.Role));
                if (!declarations.TryGetValue(b.Input, out var input) || input is not { Kind: Kind.Input, Body: Symbol type }
                    || bindings.KeySets.Count(k => k.Input == b.Input) != 1
                    || key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64"))
                    throw new InvalidOperationException($"Expected one integer member set for '{b.Input}'.");
                CheckInput(b.Input, type.Name);
                globals.Add(b.Input, new KeySet(b.Role, key, b.Keys.Distinct().ToArray()));
            }

            if (bindings.Session is { } session)
            {
                CheckInput(session.Input, "Session");
                globals.Add(session.Input, SessionFields(session));
            }
            foreach (var b in bindings.Texts)
            {
                if (!declarations.TryGetValue(b.Input, out var input) || input is not { Kind: Kind.Input, Body: Symbol type })
                    throw new InvalidOperationException($"Expected an input for '{b.Input}'.");
                CheckInput(b.Input, type.Name);
                globals.Add(b.Input, new BoundText(b.Value));
            }
            if (bindings.Dependencies is { } graph) BindGraph(graph);

            foreach (var group in bindings.CalendarLevels.GroupBy(b => b.Input))
            {
                CheckInput(group.Key, "Calendar");
                var role = group.First().Role;
                var key = Key(model, DomainTable(model, role));
                var levels = new Dictionary<string, Value?>(StringComparer.Ordinal);
                foreach (var b in group)
                {
                    var period = RowAttribute(key, b.Attribute);
                    if (role != b.Role || !OrderedKey(period) || !OrderedKey(key) ||
                        !levels.TryAdd(b.Level, new PeriodSelection(role, key, period)))
                        throw new InvalidOperationException($"Expected one ordered level '{b.Level}' on '{role}'.");
                }
                globals.Add(group.Key, new Fields(levels));
            }
            static bool OrderedKey(Attribute a) => a.DataTypeId is "meta:type:Int32" or "meta:type:Int64" or "meta:type:Date";
        }

        private Token ReadingOperand(Scalar measure, params Attribute?[] keys)
        {
            foreach (var key in keys)
                if (key != null && model.RelationshipList.Count(r => r.FromTable.Name == measure.Fact &&
                    r.ToAttribute == key && ScriptRelationships.IsDirect(model, r)) != 1)
                    throw new InvalidOperationException($"Expected one direct path from '{measure.Fact}' to '{key.Table.Name}'.");
            var operand = Operand(measure);
            RequireName(operand);
            return operand;
        }

        private AxisCalculation CurrentReading(Scalar scalar)
        {
            var operand = ReadingOperand(scalar);
            return new(m => new MemberReading(MeasureId(m, operand), MemberScope.Current));
        }

        private Value? ContextOperation(Call call, Frame frame, int depth)
        {
            if (bindings == null) return null;
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            if (call is { Operation: "date", Arguments: [{ Name: null } instant, { Name: null } offset] } &&
                Read(instant.Value) is Instant time && Read(offset.Value) is Offset zone)
            {
                var day = DateOnly.FromDateTime(time.Utc.Add(zone.Value));
                return new TypedReading(CellKind.Date, _ => new MemberDate(day));
            }
            if (call is { Operation: "convert", Arguments: [{ Name: null } source, { Name: null } to,
                    { Name: "at", Value: Symbol role }] } && !frame.ContainsKey(role.Name) &&
                Read(source.Value) is Scalar amountAtDay && Read(to.Value) is BoundText currency)
                return Converted(amountAtDay, currency.Text, role.Name);
            if (bindings.CalendarLevels.Count != 0)
            {
                if (call is { Operation: "toDate", Arguments: [{ Value: Property level }] } &&
                    Read(level) is PeriodSelection period && period.Role == members?.Axis)
                    return period;
                if (call is { Operation: "shifted", Arguments: [var from, var distance, { Value: Property target }, _, ..] } &&
                    Read(from.Value) is PeriodSelection { Shift: null } selection &&
                    Read(target) is PeriodSelection destination && destination.Key == selection.Key &&
                    TryInteger(distance.Value, out int steps) && steps != int.MinValue)
                {
                    List<string> ids = [];
                    foreach (var match in call.Arguments.Skip(3))
                    {
                        if (match.Value is not Symbol property || frame.ContainsKey(property.Name) ||
                            bindings.Properties.SingleOrDefault(p => p.Input == property.Name && p.Role == selection.Role)
                                is not { } field)
                            throw new InvalidOperationException("Match keys must be properties of the calendar role.");
                        var id = RowAttribute(selection.Key, field.Attribute).Id;
                        if (!ids.Contains(id)) ids.Add(id);
                    }
                    return selection with { Shift = new(destination.Period.Id, steps, ids) };
                }
            }

            if (call is { Operation: "scope", Arguments: [var expression, { Name: { } axis } selector] }
                && (bindings.Keys.Count != 0 || bindings.CalendarLevels.Count != 0))
            {
                var context = Read(selector.Value);
                if (context is KeySelection k && k.Role == axis && Read(expression.Value) is Scalar amount)
                {
                    var operand = ReadingOperand(amount, k.Key);
                    return new AxisCalculation(m => new FixedMemberReading(MeasureId(m, operand), k.Key.Id, k.ValueAt));
                }
                if (context is PeriodSelection p && p.Role == axis && Read(expression.Value) is Scalar value)
                {
                    var operand = ReadingOperand(value, p.Key);
                    return new AxisCalculation(m => new ToDateReading(MeasureId(m, operand), p.Key.Id, p.Period.Id, p.Shift));
                }
            }
            return members == null ? null : WindowOperation(call, frame, Read);
        }

        private Value? WindowOperation(Call call, Frame frame, Func<Term, Value?> read)
        {
            if (call is { Operation: "ordered", Arguments: [{ Value: Symbol role }, _, ..] } &&
                !frame.ContainsKey(role.Name) && role.Name == members!.Axis &&
                declarations.GetValueOrDefault(role.Name)?.Kind == Kind.Role)
            {
                var key = Key(model, DomainTable(model, role.Name));
                var within = call.Arguments[^1].Name == "within";
                Attribute? partition = null;
                if (within)
                {
                    if (call.Arguments[^1].Value is not Symbol other || frame.ContainsKey(other.Name) ||
                        other.Name != members.Across || other.Name == role.Name)
                        throw new InvalidOperationException("The order partition needs its own report axis.");
                    partition = Key(model, DomainTable(model, other.Name));
                }
                else if (members.Across != null) throw new InvalidOperationException("Declare the partition for a two-axis order.");
                List<Func<MetaAnalyticsModel, WindowSort>> keys = [];
                foreach (var item in call.Arguments.Skip(1).Take(call.Arguments.Count - (within ? 2 : 1)))
                {
                    if (item is not { Name: null, Value: Call { Operation: "asc" or "desc", Arguments: [var sort] } direction })
                        throw new InvalidOperationException("Expected a directed order key.");
                    bool desc = direction.Operation == "desc";
                    if (sort.Value is Symbol property && !frame.ContainsKey(property.Name) &&
                        bindings!.Properties.SingleOrDefault(p => p.Input == property.Name && p.Role == role.Name) is { } field)
                    {
                        var id = RowAttribute(key, field.Attribute).Id;
                        keys.Add(_ => new(id, false, desc));
                    }
                    else if (read(sort.Value) is Scalar { Fact: not null } score)
                    {
                        var operand = ReadingOperand(score, key, partition);
                        keys.Add(m => new(MeasureId(m, operand), true, desc));
                    }
                    else throw new InvalidOperationException("Expected a member property or measure as order key.");
                }
                var position = InputOrder(role.Name, key.Table, "Stable ordering");
                keys.Add(_ => new(position.Id, false, false));
                return new RoleSequence(role.Name, key, partition, m => keys.Select(k => k(m)).ToArray());
            }
            if (call is { Operation: "scope", Arguments: [var source, { Name: null } at] })
            {
                var range = at.Value is Call { Operation: "relative", Arguments: [var inner] } ? inner.Value : at.Value;
                if (range is Call { Operation: "..", Arguments: [var start, var end] } &&
                    TryInteger(start.Value, out var low) && TryInteger(end.Value, out var high) &&
                    read(source.Value) is RoleSequence order)
                    return new RoleSlice(order, low, high, range != at.Value);

                if (at.Value is Call { Operation: "+" or "-", Arguments: [var sequence, var offset] } move &&
                    TryInteger(offset.Value, out var n) && read(sequence.Value) is RoleSequence from &&
                    read(source.Value) is Scalar value)
                {
                    var delta = move.Operation == "-" ? checked(-n) : n;
                    return ReadSlice(new(from, delta, delta, true), WindowReduction.Sum, value);
                }
            }
            if (call is { Operation: "mean" or "sum", Arguments: [{ Value: Call { Operation: "by",
                    Arguments: [var measure, { Value: Call { Operation: "in", Arguments: [{ Value: Symbol subject }, var restriction] } }] } }] }
                && read(restriction.Value) is RoleSlice slice && subject.Name == slice.Sequence.Axis &&
                !frame.ContainsKey(subject.Name) && read(measure.Value) is Scalar reading)
                return ReadSlice(slice, call.Operation == "mean" ? WindowReduction.Mean : WindowReduction.Sum, reading);
            return null;
        }

        private AxisCalculation ReadSlice(RoleSlice slice, WindowReduction reduction, Scalar? value = null)
        {
            var order = slice.Sequence;
            Token? operand = value == null ? null : ReadingOperand(value, order.Key, order.Partition);
            return new(m => new OrderedWindowReading(order.Key.Id, order.Partition?.Id, order.Resolve(m),
                slice.Start, slice.End, slice.Relative, reduction, operand == null ? null : MeasureId(m, operand.Value)));
        }
    }
}
