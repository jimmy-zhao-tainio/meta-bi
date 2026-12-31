using MetaAnalytics.Script;
using MetaMultiDimensional;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    public static string Write(MetaMultiDimensionalModel model, MeasureReport report)
    {
        report.ValidateDisplay();
        static string Identifier(string name) => "[" + name.Replace("]", "]]") + "]";
        static string Member(string name) => "[Measures]." + Identifier(name);
        static string Text(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        var cube = model.CubeList.Single();
        string AttributeName(string id) => model.DimensionAttributeList.Single(a => a.Id == id).Name;
        string Hierarchy(string id)
        {
            var key = model.DimensionAttributeList.Single(a => a.Id == id);
            var dimension = model.CubeDimensionList.Single(d => d.Cube == cube && d.Dimension == key.Dimension);
            return Identifier(dimension.Name) + "." + Identifier(key.Name);
        }
        string Members(string id) => $"{Hierarchy(id)}.{Identifier(AttributeName(id))}.Members";
        string Current(string id) => Hierarchy(id) + ".CurrentMember.Properties(\"KEY0\", TYPED)";
        string Ranked(ReportRanking rank, string score, bool inline = false)
        {
            var members = Pool(rank.KeyAttributeId);
            var present = inline ? $"Filter({members}, NOT IsEmpty({score}))" : $"NonEmpty({members}, {{{score}}})";
            if (!rank.WithTies)
            {
                var position = Current(rank.InputOrderAttributeId!);
                  var scored = $"Order(Order({present}, {position}, BASC), {score}, {(rank.Ascending ? "BASC" : "BDESC")})";
                var empty = $"Order(Except({members}, {present}), {position}, BASC)";
                return $"Head(Union({scored}, {empty}), {rank.Count})";
            }
            // Rank uses descending scores. Test for missing values before
            // negating, since MDX arithmetic can turn an empty cell into zero.
            var ordered = rank.Ascending ? $"-({score})" : score;
            return $"Filter({members}, IIF(IsEmpty({score}), Count({present}) < {rank.Count}, " +
                $"Rank({Hierarchy(rank.KeyAttributeId)}.CurrentMember, {present}, {ordered}) <= {rank.Count}))";
        }

        var measures = model.MeasureList.ToDictionary(m => m.Id, m => Member(m.Name));
        foreach (var calculation in model.MdxCalculationList.Where(c => c.Cube == cube))
            measures.Add(calculation.Id, calculation.Name);

        // Query aliases preserve distinct positions if two record fields
        // refer to the same physical measure. Never override a cube member.
        int nextSlot=0;
        var locals = new Dictionary<ValueSlot, string>();
        var reserved = measures.Values.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var definitions = new List<string>();
        var outputs = new List<string>();
        var intermediates = new Dictionary<string, string>(StringComparer.Ordinal);
        var suffixes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var namedSets = new Dictionary<string, string>(StringComparer.Ordinal);
        string Named(string body)
        {
            if (namedSets.TryGetValue(body, out var existing)) return existing;
            var name = $"__BySet{namedSets.Count}";
            while (model.NamedSetList.Any(s => s.Cube == cube && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)) ||
                model.CubeDimensionList.Any(d => d.Cube == cube && string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase)))
                name += "_";
            var reference = Identifier(name);
            definitions.Add($"SET {reference} AS {body}");
            namedSets.Add(body, reference);
            return reference;
        }
        string Intermediate(string label, string body)
        {
            if (!intermediates.TryGetValue(body, out var name))
                intermediates[body] = name = Define(label, body);
            return name;
        }
        string Define(string label, string expression)
        {
            string target = Member(label);
            if (!string.Equals(target, expression, StringComparison.OrdinalIgnoreCase))
            {
                int suffix = suffixes.GetValueOrDefault(label);
                while (!reserved.Add(target)) target = Member(label + " " + ++suffix);
                suffixes[label] = suffix;
                definitions.Add($"MEMBER {target} AS {expression}");
            }
            return target;
        }

        if (report.RowSet is { } rowSet && (rowSet.KeyId != report.Rows?.KeyAttributeId || report.Across != null ||
            report.AdditionalRows.Count != 0 || report.Matrix != null || report.RestrictRows != null ||
            report.SelectedKeys != null || report.DetailRows != null))
            throw new InvalidOperationException("A row set requires one matching, unranked axis.");
        var axis = report.Rows?.KeyAttributeId ?? "";
        if (report.Matrix is { } matrix)
        {
            if (report.Rows == null || report.Across != null || report.SelectedKeys != null ||
                report.DetailRows != null || report.RestrictRows != null)
                throw new InvalidOperationException("Incompatible matrix selection.");
            var group = report.AdditionalRows.Prepend(report.Rows).ToArray();
            var matrixRows = MatrixRows(group, matrix, Hierarchy, Members, Current, measures, Expression);
            foreach (var a in report.Axes)
            {
                var h = Hierarchy(a.KeyAttributeId);
                outputs.Add(Define(a.Name,
                    $"IIF({h}.CurrentMember IS {h}.DefaultMember, NULL, {Current(a.KeyAttributeId)})"));
            }
            foreach (var field in report.Columns)
                outputs.Add(Define(field.Label, field switch
                {
                    MeasureColumn m => measures[m.MeasureId],
                    ExpressionColumn e => Expression(e.Expression),
                    _ => throw new InvalidOperationException("Unsupported matrix column.")
                }));
            return "WITH\n" + string.Join("\n", definitions) +
                "\nSELECT {" + string.Join(", ", outputs) + "} ON 0,\n" +
                $"{matrixRows} ON 1\nFROM {Identifier(cube.Name)}";
        }

        string Test(CoordinateTest test) =>
            $"{Current(test.LeftAttributeId)} {(test.Equal ? "=" : "<>")} {Current(test.RightAttributeId)}";
        string Product(PairAxes axes) => $"CrossJoin({Members(axes.LeftKeyId)}, {Members(axes.RightKeyId)})";
        string Pairs(PairSet set) => set switch
        {
            PairProduct p => Product(p.Axes),
            MatchingPairs p => $"Filter({Pairs(p.Source)}, {Test(p.Test)})",
            ObservedPairs p => $"Filter({Product(p.Axes)}, {measures[p.OccurrencesId]} > 0)",
            PairIntersection p => $"Intersect({Pairs(p.Left)}, {Pairs(p.Right)})",
            PairDifference p => $"Except({Pairs(p.Left)}, {Pairs(p.Right)})",
            PairUnion p => $"Union({Pairs(p.Left)}, {Pairs(p.Right)})",
            _ => throw new InvalidOperationException("Unsupported pair set.")
        };
        static string Day(DateOnly date) => FormattableString.Invariant($"VBA!DateSerial({date.Year}, {date.Month}, {date.Day})");
        string Ordered(MemberSequence sequence)
        {
            var rows = MemberRows(sequence.Source);
            foreach (var key in sequence.Keys.Reverse())
                rows = $"Order({rows}, {Current(key.AttributeId)}, {(key.Descending ? "BDESC" : "BASC")})";
            return rows;
        }
        string Repeats(LaterOccurrences repeats)
        {
            var peers = $"Exists({Ordered(repeats.Sequence)}, {{{Hierarchy(repeats.GroupId)}.CurrentMember}})";
            return $"Filter({MemberRows(repeats.Sequence.Source)}, " +
                $"Rank({Hierarchy(repeats.KeyId)}.CurrentMember, {peers}) > {repeats.Skip})";
        }
        string AtSet(MemberSet source, string body) => !source.ReadsCurrent && report.Axes.Any(a => a.KeyAttributeId == source.KeyId)
            ? $"({Intermediate("__BySetValue", body)}, {Hierarchy(source.KeyId)}.DefaultMember)" : body;
        string IteratedValue(MemberExpression value) => value is MemberReading { Scope: MemberScope.Current } m
            ? measures[m.MeasureId] : Intermediate("__ByCell", Expression(value));
        string ReadSet(SetReading reading, Func<MemberExpression, string>? inline = null)
        {
            // Inside a local set alias, lifting the expression to a query
            // member would lose the alias. Iterate those members in place.
            string Finish(string body) => inline == null ? AtSet(reading.Source, body) : body;
            var rows = MemberRows(reading.Source, inline);
            if (reading.Operation == SetOperation.One && reading.Operand == null && reading.DistinctAttributeId == null)
                return Finish($"IIF(Count({rows}) = 1, ({rows}).Item(0).Item(0).Properties(\"KEY0\", TYPED) HINT STRICT, NULL)");
            if (reading.Operation == SetOperation.Count && reading.Operand == null)
            {
                if (reading.DistinctAttributeId is { } attribute) rows = $"Exists({Members(attribute)}, {rows})";
                return Finish($"Count({rows})");
            }
            if (reading.Operand == null || reading.DistinctAttributeId != null)
                throw new InvalidOperationException("Expected one measure for a set reduction.");
            if (reading.Operation is SetOperation.Min or SetOperation.Max)
            {
                var op = reading.Operation == SetOperation.Min ? "Min" : "Max";
                return Finish($"{op}({rows}, {(inline ?? IteratedValue)(reading.Operand)})");
            }
            if (reading.Operation is SetOperation.First or SetOperation.Last or SetOperation.FirstKnown or SetOperation.LastKnown)
            {
                var date = Current(reading.Source.Chronology ?? throw new InvalidOperationException("Expected dated members."));
                var direction = reading.Operation is SetOperation.First or SetOperation.FirstKnown ? "Min" : "Max";
                var amount = (inline ?? IteratedValue)(reading.Operand);
                if (reading.Operation is SetOperation.FirstKnown or SetOperation.LastKnown)
                    rows = $"Filter({rows}, NOT IsEmpty({amount}))";
                var stamp = $"VBA!CDbl({date})";
                var candidates = $"__ByDates{nextSlot++}";
                var first = $"Filter(({rows} AS {candidates}), {stamp} = {direction}({candidates}, {stamp}))";
                return Finish($"IIF(Count({first}) = 1, Sum({first}, {amount}) HINT STRICT, NULL)");
            }
            var fold = reading.Operation switch
            {
                SetOperation.Sum => "Sum", SetOperation.Mean => "Avg",
                _ => throw new InvalidOperationException("Unsupported set reduction.")
            };
            var value = (inline ?? IteratedValue)(reading.Operand);
            // Evaluate eligibility at each cell's remaining coordinates.
            var present = inline == null ? $"NonEmpty({rows}, {{{value}}})" : $"Filter({rows}, NOT IsEmpty({value}))";
            return Finish($"IIF(Count({present}) > 0, {fold}({present}, {value}) HINT STRICT, NULL)");
        }
        string AtPosition(PositionReading pick)
        {
            if (pick.Index == 0) throw new InvalidOperationException("A member position cannot be zero.");
            var rows = Ordered(pick.Sequence);
            int n = Math.Abs(pick.Index);
            var prefix = pick.Index > 0 ? $"Head({rows}, {n})" : $"Tail({rows}, {n})";
            var one = pick.Index > 0 ? $"Tail({prefix}, 1)" : $"Head({prefix}, 1)";
            var cell = $"Exists({Members(pick.AttributeId)}, {one}).Item(0).Item(0).Properties(\"KEY0\", TYPED)";
            if (pick.DaysUntil is { } date) cell = $"VBA!DateDiff(\"d\", {cell}, {Day(date)})";
            return AtSet(pick.Sequence.Source, $"IIF(Count({prefix}) = {n}, {cell} HINT STRICT, NULL)");
        }
        var set = report.Rows == null ? "" : report.RestrictRows is { } cut ? MemberRows(cut) : Pool(axis);
        if (report.Rows == null)
        {
            string Pick(OrderedMeasureColumn pick)
            {
                var measure = measures[pick.MeasureId];
                var present = $"NonEmpty({Members(pick.KeyAttributeId)}, {{{measure}}})";
                var first = $"Head(Order({present}, {Current(pick.OrderAttributeId)}, {(pick.Last ? "BDESC" : "BASC")}), 1)";
                return $"Sum({first}, {measure})";
            }
            foreach (var column in report.Columns)
            {
                var expression = column switch
                {
                    OrderedMeasureColumn pick => Pick(pick),
                    ExpressionColumn e => Expression(e.Expression),
                    MemberCountColumn count => ReadSet(new(count.Source, SetOperation.Count,
                        DistinctAttributeId: count.DistinctAttributeId)),
                    PositionColumn pick => AtPosition(new(pick.Sequence, pick.Index, pick.AttributeId, pick.DaysUntil)),
                    CardinalityColumn n => $"Count({Pairs(n.Set)})",
                    SetMeasureColumn m => ReadPairs(m.Set, m.MeasureId),
                    MeasureColumn { EvaluateAtRow: null } m => measures[m.MeasureId],
                    _ => throw new InvalidOperationException("Unsupported summary column or non-additive set measure.")
                };
                outputs.Add(Define(column.Label, expression));
            }
            return (definitions.Count == 0 ? "" : "WITH\n" + string.Join("\n", definitions) + "\n") +
                "SELECT {" + string.Join(", ", outputs) + "} ON 0\nFROM " + Identifier(cube.Name);
        }
        if (report.RowSet != null && report.RowSet is not HierarchyRows) set = MemberRows(report.RowSet);
        if (report.SelectedKeys != null && (report.Across != null || report.AdditionalRows.Count > 0))
            throw new InvalidOperationException("Explicit member selections require one axis.");
        string Period(ToDateReading reading)
        {
            var days = Members(reading.KeyId);
            var period = $"Order(Exists({days}, {{{Hierarchy(reading.PeriodId)}.CurrentMember}}), {Current(reading.KeyId)}, BASC)";
            var elapsed = $"Head({period}, Rank({Hierarchy(reading.KeyId)}.CurrentMember, {period}))";
            if (reading.Shift is { } shift)
            {
                var levels = $"Order({Members(shift.LevelId)}, {Current(shift.LevelId)}, BASC)";
                var index = $"Rank({Hierarchy(shift.LevelId)}.CurrentMember, {levels}) + ({shift.Offset})";
                var target = $"IIF({index} > 0 AND {index} <= Count({levels}), Subset({levels}, {index} - 1, 1), {{}})";
                var match = string.Join(", ", shift.MatchIds.Select(id => Hierarchy(id) + ".CurrentMember"));
                elapsed = $"Generate({elapsed}, Exists(Exists({days}, {target}), {{({match})}}))";
            }
            return $"{Rollup(reading.MeasureId)}({elapsed}, {measures[reading.MeasureId]})";
        }
        string ArithmeticExpression(MemberArithmetic a, Func<MemberExpression, string>? inline = null)
        {
            var op = a.Operator switch { MemberOperator.Add => "+", MemberOperator.Subtract => "-",
                MemberOperator.Multiply => "*", _ => throw new InvalidOperationException() };
            var left = inline?.Invoke(a.Left) ?? Intermediate("__ByLeft", Expression(a.Left));
            var right = inline?.Invoke(a.Right) ?? Intermediate("__ByRight", Expression(a.Right));
            if (a.MissingAsZero)
                return $"(CoalesceEmpty({left}, 0) {op} CoalesceEmpty({right}, 0))";
            return $"IIF(IsEmpty({left}) OR IsEmpty({right}), NULL, {left} {op} {right})";
        }
        // Each coordinate already contains an aggregate. Counts add, extrema
        // retain their operator. Distinct counts cannot be combined this way.
        string Rollup(string id) => model.MeasureList.SingleOrDefault(m => m.Id == id)?.AggregateFunction switch
        {
            "Sum" or "Count" => "Sum",
            "Min" => "Min",
            "Max" => "Max",
            _ => throw new InvalidOperationException($"Measure '{id}' has no supported rollup over a selection.")
        };
        string ReadPairs(PairSet set, string id) => $"{Rollup(id)}({Pairs(set)}, {measures[id]})";
        string Pool(string key)
        {
            var members = Members(key);
            if (report.Selection(key) is not { } keys) return members;
            var test = string.Join(" OR ", keys.Distinct().Select(k =>
                $"{Current(key)} = {k.ToString(System.Globalization.CultureInfo.InvariantCulture)}"));
            return $"Filter({members}, {(keys.Count == 0 ? "0 = 1" : test)})";
        }
        // Evaluate a group of simultaneous choices before entering any of
        // their members. Separate nested sums would make the second choice
        // depend on the first. Keep aliases local to the incoming cell.
        static string Cross(IEnumerable<string> sets) => sets.Aggregate((a, b) => $"CrossJoin({a}, {b})");

        string Capture(ChooseKeys node, Dictionary<ChooseKeys, string> scope)
        {
            if (scope.TryGetValue(node, out var existing)) return existing;
            if (!node.Dependencies.Any()) return locals.Count == 0 ? MemberRows(node.Rows)
                : MemberRows(node.Rows, x => Score(x, scope));
            var inner = new Dictionary<ChooseKeys, string>(scope, ReferenceEqualityComparer.Instance);
            var earlier = new Stack<string>();
            foreach (var group in node.Dependencies.Where(c => !inner.ContainsKey(c))
                         .GroupBy(c => c.Input, ReferenceEqualityComparer.Instance))
                earlier.Push(BindGroup(group.ToArray(), inner));

            // Previous choices survive even when their own role is replaced.
            // Generate projects only the members selected by this consumer.
            var members = MemberRows(node.Rows, x => Score(x, inner));
            foreach (var first in earlier) members = $"Generate({first}, {members})";
            return members;
        }

        string BindGroup(ChooseKeys[] group, Dictionary<ChooseKeys, string> scope)
        {
            var id = $"__BySelection{nextSlot++}";
            var members = Cross(group.Select(c => Capture(c, scope)));
            foreach (var c in group)
                scope.Add(c, group.Length == 1 ? id : $"Extract({id}, {Hierarchy(c.Key)})");
            return $"{members} AS {id}";
        }

        string Hold(HeldReading held, Dictionary<ChooseKeys, string>? saved = null)
        {
            Dictionary<ChooseKeys, string> scope = saved == null
                ? new(ReferenceEqualityComparer.Instance) : new(saved, ReferenceEqualityComparer.Instance);
            var stages = new Stack<string>();
            foreach (var choice in held.Choices)
            {
                if (scope.ContainsKey(choice)) continue;
                var name = $"__ByHeld{nextSlot++}";
                var rows = Capture(choice, scope);
                // Alias [current, ...chosen] and iterate just its first entry.
                // The continuation runs exactly once in the incoming cell even
                // for an empty choice. ALL keeps an elected current member.
                stages.Push($"Head((Union({{{Hierarchy(choice.Key)}.CurrentMember}}, {rows}, ALL) AS {name}), 1)");
                scope.Add(choice, $"Tail({name}, Count({name}) - 1)");
            }
            foreach (var choice in held.Choices) locals.Add(choice.Slot, scope[choice]);
            var value = Score(held.Operand, scope);
            foreach (var choice in held.Choices) locals.Remove(choice.Slot);
            foreach (var first in stages) value = $"Sum({first}, {value})";
            return value;
        }

        // A lexical value is read at the caller's coordinates, even inside
        // another iteration of the very same hierarchy. Keep the singleton
        // in local MDX scope so a nested calculation can return to it.
        string BindValue(LetValue v, Dictionary<ChooseKeys, string> scope)
        {
            var alias = $"__ByAt{nextSlot++}";
            var tuple = string.Join(", ", v.RoleKeys.Select(k => Hierarchy(k) + ".CurrentMember"));
            var source = Score(v.Argument, scope);
            locals.Add(v.Slot, tuple.Length == 0 ? $"({source})" : $"Sum({alias}, {source})");
            var body = Score(v.Body, scope);
            locals.Remove(v.Slot);
            return tuple.Length == 0 ? body : $"Sum({{({tuple})}} AS {alias}, {body})";
        }

        string BindMembers(LetMembers v, Dictionary<ChooseKeys, string> scope)
        {
            var alias = $"__BySet{nextSlot++}";
            var rows = MemberRows(v.Argument, x => Score(x, scope));
            var first = $"Head((Union({{{Hierarchy(v.Argument.KeyId)}.CurrentMember}}, {rows}, ALL) AS {alias}), 1)";
            locals.Add(v.Slot, $"Tail({alias}, Count({alias}) - 1)");
            var body = Score(v.Body, scope);
            locals.Remove(v.Slot);
            return $"Sum({first}, {body})";
        }

        static string Inline(string _, string expression) => "(" + expression + ")";
        string Score(MemberExpression expression, Dictionary<ChooseKeys, string> scope) => expression switch
        {
            LetValue v => BindValue(v, scope),
            LetMembers v => BindMembers(v, scope),
            BoundReading read => Context(read, scope),
            HeldReading held => Hold(held, scope),
            SetReading s => ReadSet(s, v => Score(v, scope)),
            PreviousReading previous => Previous(previous, v => Score(v, scope)),
            OrderedWindowReading window => WindowReading(window, Hierarchy, v => Score(v, scope), report.DisplayKeys),
            MemberRatio r => $"Divide({Score(r.Numerator, scope)}, {Score(r.Denominator, scope)})",
            MemberArithmetic a => ArithmeticExpression(a, v => Score(v, scope)),
            MemberFunction f => ScalarExpression(f, v => Score(v, scope), Inline),
            CalendarScalar d => CalendarExpression(d, v => Score(v, scope)),
            NormalQuantile q => QuantileExpression(q, v => Score(v, scope)),
            MemberChoice c => Choice(c, v => Score(v, scope), Inline),
            NormalProbability p => NormalTail(Score(p.Centre, scope), Score(p.Spread, scope),
                Score(p.Threshold, scope), p.Above, Inline),
            SampleReading s => StatisticReading(s, Members, id => measures[id], v => Score(v, scope), Inline),
            _ => Expression(expression)
        };

        string Context(BoundReading read, Dictionary<ChooseKeys, string>? saved = null)
        {
            Dictionary<ChooseKeys, string> bound = saved == null
                ? new(ReferenceEqualityComparer.Instance) : new(saved, ReferenceEqualityComparer.Instance);
            var coordinates = new List<string> { measures[read.MeasureId] };
            var ranges = new List<string>();
            foreach (var change in read.Coordinates)
            {
                switch (change)
                {
                    case ReferenceKey key:
                        coordinates.Add($"LinkMember({Hierarchy(key.Source)}.CurrentMember, {Hierarchy(key.Key)})");
                        break;
                    case ResetKey { Scope: MemberScope.Selection } r when report.Selection(r.Key) != null:
                        ranges.Add(Pool(r.Key));
                        break;
                    case ResetKey key:
                        coordinates.Add($"{Hierarchy(key.Key)}.DefaultMember");
                        break;
                    case ChooseKeys:
                        break;
                    default: throw new InvalidOperationException("Unsupported role binding.");
                }
            }

            var stages = new Stack<string>();
            var choices = read.Coordinates.OfType<ChooseKeys>().ToArray();
            var reused = choices.SelectMany(c => c.Dependencies).ToHashSet(ReferenceEqualityComparer.Instance);
            foreach (var group in choices.GroupBy(c => c.Input, ReferenceEqualityComparer.Instance))
            {
                if (group.Any(c => !bound.ContainsKey(c) && reused.Contains(c)))
                    stages.Push(BindGroup(group.ToArray(), bound));
                else
                    ranges.AddRange(group.Select(c => Capture(c, bound)));
            }
            var value = coordinates.Count == 1 ? coordinates[0] : "(" + string.Join(", ", coordinates) + ")";
            if (ranges.Count == 0 && stages.Count == 0) return value;
            if (ranges.Count > 0) value = $"{Rollup(read.MeasureId)}({Cross(ranges)}, {value})";
            foreach (var stage in stages) value = $"Sum({stage}, {value})";
            return value;
        }
        string Previous(PreviousReading reading, Func<MemberExpression, string>? inline = null)
        {
            var key = Hierarchy(reading.KeyId);
            var value = inline == null ? $"({IteratedValue(reading.Operand)}, {key}.CurrentMember.PrevMember)"
                : $"Sum({{{key}.CurrentMember.PrevMember}}, {inline(reading.Operand)})";
            return $"IIF(Rank({key}.CurrentMember, {key}.Levels(1).Members) > 1, {value}, NULL)";
        }
        string Grouped(string key)
        {
            if (!report.Axes.Any(a => a.KeyAttributeId == key)) return "0";
            if (report.Matrix == null) return "1";
            // MatrixRows uses DefaultMember exactly for the rolled-up row suffix.
            var h = Hierarchy(key);
            return $"IIF({h}.CurrentMember IS {h}.DefaultMember, 0, 1)";
        }
        string Choice(MemberChoice c, Func<MemberExpression,string> read, Func<string, string, string> define)
        {
            var test = define("__ByCondition", read(c.Test));
            return $"IIF(IsEmpty({test}), NULL, IIF({test} <> 0, {read(c.Yes)}, {read(c.No)}))";
        }
        string Expression(MemberExpression expr) => expr switch
        {
            PreviousReading previous => Previous(previous),
            HeldReading held => Hold(held),
            PairReading p => ReadPairs(p.Set, p.MeasureId),
            PairCount p => $"Count({Pairs(p.Set)})",
            BoundReading m => Context(m),
            MemberInteger n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            MemberDecimal d => d.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            MemberText t => Text(t.Value),
            MemberDate d => Day(d.Value),
            CalendarScalar d => CalendarExpression(d, Expression),
            MemberAttribute a => AttributeReading(Current(a.AttributeId),
                model.DimensionAttributeList.Single(c => c.Id == a.AttributeId).DataTypeId),
            MemberInKeys k => InKeys(k, Current(k.KeyId)),
            GroupedRole g => Grouped(g.KeyId),
            RoleFilter f when report.Selection(f.KeyId) != null => "1",
            RoleFilter { Scope: MemberScope.Selection } => "0",
            RoleFilter f => $"IIF({Hierarchy(f.KeyId)}.CurrentMember IS {Hierarchy(f.KeyId)}.DefaultMember, 0, 1)",
            LocalValue v => locals[v.Slot],
            LetValue v => BindValue(v, new(ReferenceEqualityComparer.Instance)),
            LetMembers v => BindMembers(v, new(ReferenceEqualityComparer.Instance)),
            MemberEmpty => "NULL",
            MemberChoice c => Choice(c, Expression, Intermediate),
            MemberFunction f => ScalarExpression(f, Expression, Intermediate),
            SetReading s => ReadSet(s),
            PositionReading p => AtPosition(p),
            FamilyReading f => Relatives(f, Hierarchy, Members, Current, measures, Intermediate),
            SeriesReading s when report.Rows == null => ReadSeries(s, Members, Current, Intermediate),
            MemberArithmetic a => ArithmeticExpression(a),
            FixedMemberReading f => "Sum(" + f.Coordinates.Select(c => FormattableString.Invariant(
                $"Filter({Members(c.KeyId)}, {Current(c.KeyId)} = {c.Key})")).Aggregate((a,b) => $"CrossJoin({a}, {b})") +
                $", {measures[f.MeasureId]})",
            OrderedWindowReading w => WindowReading(w, Hierarchy, IteratedValue, report.DisplayKeys),
            ToDateReading t => Period(t),
            SampleReading s => StatisticReading(s, Members, id => measures[id], Expression, Intermediate),
            NormalQuantile q => QuantileExpression(q, Expression, Intermediate),
            NormalProbability p => NormalTail(Expression(p.Centre), Expression(p.Spread), Expression(p.Threshold),
                p.Above, Intermediate),
            MemberReading { Scope: MemberScope.Current } m => measures[m.MeasureId],
            MemberReading { Scope: MemberScope.EntireDomain } m => $"({measures[m.MeasureId]}, {Hierarchy(axis)}.DefaultMember)",
            MemberReading { Scope: MemberScope.Selection } m when model.MeasureList.Any(v =>
                v.Id == m.MeasureId && v.AggregateFunction == "Sum") => $"Sum({Pool(axis)}, {measures[m.MeasureId]})",
            MemberRatio r => $"Divide({Expression(r.Numerator)}, {Expression(r.Denominator)})",
            _ => throw new InvalidOperationException("Expected a supported calculation over additive selections.")
        };
        string Predicate(FilteredMembers p)
        {
            var rhs = p.Right switch
            {
                ComparedAttribute a => Current(a.Id),
                ComparedText t => Text(t.Value),
                ComparedDate d => Day(d.Value),
                ComparedBoolean b => b.Value ? "TRUE" : "FALSE",
                ComparedInteger n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                _ => throw new InvalidOperationException("Invalid comparison operand.")
            };
            var op = p.Operator switch
            {
                "!=" => "<>", "=" or ">" or "<" or "<=" or ">=" => p.Operator,
                _ => throw new InvalidOperationException("Invalid comparison.")
            };
            return $"{Current(p.LeftId)} {op} {rhs}";
        }
        string Timeline(DatedMembers days, Func<MemberExpression, string> read)
        {
            var caller = $"__ByDateAnchor{nextSlot++}";
            var stamp = $"VBA!CDbl({Current(days.DateId)})";
            string Bound(MemberExpression value)
            {
                var date = read(value);
                return $"Sum({caller}, IIF(IsEmpty({date}), NULL, VBA!CDbl({date}) HINT STRICT))";
            }
            var end = Bound(days.End);
            var range = $"NOT IsEmpty({end}) AND {stamp} <= {end}";
            if (days.Start != null)
            {
                var start = Bound(days.Start);
                range += $" AND NOT IsEmpty({start}) AND {stamp} >= {start}";
            }
            return $"Generate({{{Hierarchy(days.KeyId)}.CurrentMember}} AS {caller}, Filter({Members(days.KeyId)}, {range}))";
        }
        string MemberRows(MemberSet s, Func<MemberExpression, string>? score = null) => s switch
        {
            DatedMembers days => Timeline(days, score ?? Expression),
            MatchingMembers rows => $"Filter({MemberRows(rows.Source, score)}, {(score ?? Expression)(rows.Predicate)} = 1)",
            ReportRanking r => Ranked(r, (score ?? IteratedValue)(r.Score), inline: score != null),
            SelectedMembers eligible => Pool(eligible.KeyId),
            TransferredMembers t => $"Generate({MemberRows(t.Source, score)}, " +
                $"{{LinkMember({Hierarchy(t.Source.KeyId)}.CurrentMember, {Hierarchy(t.KeyId)})}})",
            LocalMembers local => locals[local.Slot],
            CurrentMembers active => $"Exists({Members(active.KeyId)}, {{{Hierarchy(active.KeyId)}.CurrentMember}})",
            AllMembers all => Members(all.KeyId),
            DomainMembers d => Members(d.KeyId),
            SampledMembers sample => SampleRows(sample, Hierarchy, Members, Current, Named),
            ObservedMembers m => $"Filter({Members(m.KeyId)}, {measures[m.CountId]} > 0)",
            LaterOccurrences r => Repeats(r),
            FilteredMembers f => $"Filter({MemberRows(f.Source)}, {Predicate(f)})",
            MemberCombination p when p.Left.KeyId != p.Right.KeyId => throw new InvalidOperationException("Set keys differ."),
            MemberIntersection i => $"Intersect({MemberRows(i.Left, score)}, {MemberRows(i.Right, score)})",
            MemberDifference d => $"Except({MemberRows(d.Left, score)}, {MemberRows(d.Right, score)})",
            MemberUnion u => $"Union({MemberRows(u.Left, score)}, {MemberRows(u.Right, score)})",
            ReachableMembers r => Reachable(r.Graph, Hierarchy, Members, Current, measures[r.Graph.CountId], Named),
            RelatedMembers r => $"Filter({Members(r.KeyId)}, Sum({MemberRows(r.Source)}, {measures[r.CountId]}) > 0)",
            _ => throw new InvalidOperationException("Unsupported member set.")
        };
        var slicer = "";
        if (report.DetailRows is { } detail)
        {
            set = $"Filter({set}, {measures[detail.CountId]} > 0)";
            var coordinates = detail.Coordinates.Select(c => FormattableString.Invariant($"{Hierarchy(c.KeyId)}.&[{c.Key}]"));
            slicer = "\nWHERE (" + string.Join(", ", coordinates) + ")";
        }
        var rows = report.RowSet is HierarchyRows layout
            ? Outline(layout, layout.Expanded == null ? null : Named(MemberRows(layout.Expanded)),
                Hierarchy, Members, Current, Intermediate)
            : report.DisplayKeys is { } screen ? DisplayRows(set, Current(axis), screen)
            : $"Order({set}, {Current(axis)}, BASC)";
        outputs.Add(Define(report.Axis, Current(axis)));
        var prefix = new List<string> { Hierarchy(axis) + ".CurrentMember" };
        foreach (var other in report.Axes.Skip(1))
        {
            var second = other.KeyAttributeId;
            if (other.Population is { } candidates)
            {
                var outer = prefix.Count == 1 ? prefix[0] : "(" + string.Join(", ", prefix) + ")";
                var children = $"Order({MemberRows(candidates)}, {Current(second)}, BASC)";
                rows = $"Generate({rows}, CrossJoin({{{outer}}}, {children}))";
            }
            else rows = $"CrossJoin({rows}, Order({Pool(second)}, {Current(second)}, BASC))";
            prefix.Add(Hierarchy(second) + ".CurrentMember");
            outputs.Add(Define(other.Name, Current(second)));
        }

        string Captured(ReportRanking rank, string valueId)
        {
            if (!model.MeasureList.Any(m => m.Id == valueId && m.AggregateFunction == "Sum"))
                throw new InvalidOperationException("Reading a captured set requires an additive cube measure.");
            var coordinate = $"LinkMember({Hierarchy(axis)}.CurrentMember, {Hierarchy(report.Across!.KeyAttributeId)})";
            var score = Define("__ByScore", $"({IteratedValue(rank.Score)}, {coordinate})");
            return $"Sum({Ranked(rank, score)}, {measures[valueId]})";
        }
        foreach (var column in report.Columns)
        {
            var expression = column switch
            {
                MembershipColumn m => $"Count(Intersect({{{Hierarchy(axis)}.CurrentMember}}, {MemberRows(m.Set)}))",
                ExpressionColumn c => Expression(c.Expression),
                RoutedColumn m when m.TargetKeyId == axis => measures[m.MeasureId],
                RoutedColumn { ReplaceRow: false } m => $"({measures[m.MeasureId]}, LinkMember({Hierarchy(axis)}.CurrentMember, {Hierarchy(m.TargetKeyId)}))",
                RoutedColumn m => $"({measures[m.MeasureId]}, {Hierarchy(axis)}.DefaultMember, LinkMember({Hierarchy(axis)}.CurrentMember, {Hierarchy(m.TargetKeyId)}))",
                ConditionalColumn m => $"IIF({Test(m.Test)}, {measures[m.MeasureId]}, NULL)",
                MemberColumn member => Current(member.AttributeId),
                DependencyNames d when d.Graph.KeyId == axis =>
                    DirectNames(d.Graph, Hierarchy, Members, Current, measures[d.Graph.CountId]),
                RelatedKeyColumn r => $"Filter({Members(r.KeyId)}, {measures[r.CountId]} > 0)" +
                    ".Item(0).Item(0).Properties(\"KEY0\", TYPED)",
                MeasureColumn { EvaluateAtRow: { } rank } m => Captured(rank, m.MeasureId),
                MeasureColumn m => measures[m.MeasureId],
                _ => throw new InvalidOperationException("Unsupported report field.")
            };
            outputs.Add(Define(column.Label, expression));
        }
        return "WITH\n" + string.Join("\n", definitions) +
            "\nSELECT {" + string.Join(", ", outputs) + "} ON 0,\n" +
            $"{rows} ON 1\nFROM {Identifier(cube.Name)}{slicer}";
    }
}
