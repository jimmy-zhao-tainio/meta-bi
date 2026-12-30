using MetaAnalytics.Script;
using MetaMultiDimensional;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    public static string Write(MetaMultiDimensionalModel model, MeasureReport report)
    {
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
        string Ranked(ReportRanking rank, string score)
        {
            var members = Members(rank.KeyAttributeId);
            var present = $"NonEmpty({members}, {{{score}}})";
            if (!rank.WithTies)
            {
                var position = Current(rank.InputOrderAttributeId!);
                var scored = $"Order(Order({present}, {position}, BASC), {score}, BDESC)";
                var empty = $"Order(Except({members}, {present}), {position}, BASC)";
                return $"Head(Union({scored}, {empty}), {rank.Count})";
            }
            return $"Filter({members}, IIF(IsEmpty({score}), Count({present}) < {rank.Count}, " +
                $"Rank({Hierarchy(rank.KeyAttributeId)}.CurrentMember, {present}, {score}) <= {rank.Count}))";
        }

        var measures = model.MeasureList.ToDictionary(m => m.Id, m => Member(m.Name));
        foreach (var calculation in model.MdxCalculationList.Where(c => c.Cube == cube))
            measures.Add(calculation.Id, calculation.Name);

        // Query aliases preserve distinct positions if two record fields
        // refer to the same physical measure. Never override a cube member.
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
        if (report.Matrix is { } matrix)
        {
            if (report.Rows == null || report.Across != null || report.SelectedKeys != null ||
                report.DetailRows != null || report.RestrictRows != null)
                throw new InvalidOperationException("Incompatible matrix selection.");
            var group = report.AdditionalRows.Prepend(report.Rows).ToArray();
            var matrixRows = MatrixRows(group, matrix, Hierarchy, Members, Current, measures);
            foreach (var a in report.Axes)
            {
                var h = Hierarchy(a.KeyAttributeId);
                outputs.Add(Define(a.Name,
                    $"IIF({h}.CurrentMember IS {h}.DefaultMember, NULL, {Current(a.KeyAttributeId)})"));
            }
            foreach (var field in report.Columns.Cast<MeasureColumn>())
                outputs.Add(Define(field.Label, measures[field.MeasureId]));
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
            PairDifference p => $"Except({Pairs(p.Left)}, {Pairs(p.Right)})",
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
        string AtSet(MemberSet source, string body) => report.Axes.Any(a => a.KeyAttributeId == source.KeyId)
            ? $"({Intermediate("__BySetValue", body)}, {Hierarchy(source.KeyId)}.DefaultMember)" : body;
        string IteratedValue(MemberExpression value) => value is MemberReading { Scope: MemberScope.Current } m
            ? measures[m.MeasureId] : Intermediate("__ByCell", Expression(value));
        string ReadSet(SetReading reading)
        {
            var rows = MemberRows(reading.Source);
            if (reading.Operation == SetOperation.Count && reading.Operand == null)
            {
                if (reading.DistinctAttributeId is { } attribute) rows = $"Exists({Members(attribute)}, {rows})";
                return AtSet(reading.Source, $"Count({rows})");
            }
            if (reading.Operand == null || reading.DistinctAttributeId != null)
                throw new InvalidOperationException("Expected one measure for a set reduction.");
            var fold = reading.Operation switch
            {
                SetOperation.Sum => "Sum", SetOperation.Mean => "Avg",
                _ => throw new InvalidOperationException("Unsupported set reduction.")
            };
            var value = IteratedValue(reading.Operand);
            // Evaluate eligibility at each cell's remaining coordinates.
            var present = $"NonEmpty({rows}, {{{value}}})";
            return AtSet(reading.Source, $"IIF(Count({present}) > 0, {fold}({present}, {value}) HINT STRICT, NULL)");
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
        var axis = report.Rows?.KeyAttributeId ?? "";
        var set = report.Rows == null ? "" : report.RestrictRows is { } cut ? Ranked(cut, measures[cut.ScoreId]) : Members(axis);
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
                    SetMeasureColumn m when model.MeasureList.Any(v => v.Id == m.MeasureId && v.AggregateFunction == "Sum")
                        => $"Sum({Pairs(m.Set)}, {measures[m.MeasureId]})",
                    MeasureColumn { EvaluateAtRow: null } m => measures[m.MeasureId],
                    _ => throw new InvalidOperationException("Unsupported summary column or non-additive set measure.")
                };
                outputs.Add(Define(column.Label, expression));
            }
            return (definitions.Count == 0 ? "" : "WITH\n" + string.Join("\n", definitions) + "\n") +
                "SELECT {" + string.Join(", ", outputs) + "} ON 0\nFROM " + Identifier(cube.Name);
        }
        if (report.RowSet != null) set = MemberRows(report.RowSet);
        if (report.SelectedKeys is { } keys)
        {
            if (report.RestrictRows != null || report.Across != null || report.AdditionalRows.Count > 0)
                throw new InvalidOperationException("Explicit member selections require one unranked axis.");
            var test = string.Join(" OR ", keys.Distinct().Select(k =>
                $"{Current(axis)} = {k.ToString(System.Globalization.CultureInfo.InvariantCulture)}"));
            set = $"Filter({set}, {(keys.Count == 0 ? "0 = 1" : test)})";
        }
        string Period(ToDateReading reading)
        {
            if (!model.MeasureList.Any(v => v.Id == reading.MeasureId && v.AggregateFunction == "Sum"))
                throw new InvalidOperationException("A calendar set needs an additive measure.");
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
            return $"Sum({elapsed}, {measures[reading.MeasureId]})";
        }
        string ArithmeticExpression(MemberArithmetic a)
        {
            var op = a.Operator switch { MemberOperator.Add => "+", MemberOperator.Subtract => "-",
                MemberOperator.Multiply => "*", _ => throw new InvalidOperationException() };
            var left = Intermediate("__ByLeft", Expression(a.Left));
            var right = Intermediate("__ByRight", Expression(a.Right));
            return $"IIF(IsEmpty({left}) OR IsEmpty({right}), NULL, {left} {op} {right})";
        }
        string Expression(MemberExpression expr) => expr switch
        {
            MemberInteger n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            MemberDecimal d => d.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            MemberText t => Text(t.Value),
            MemberDate d => Day(d.Value),
            MemberAttribute a => AttributeReading(Current(a.AttributeId),
                model.DimensionAttributeList.Single(c => c.Id == a.AttributeId).DataTypeId),
            MemberInKeys k => InKeys(k, Current(k.KeyId)),
            MemberFunction f => ScalarExpression(f, Expression, Intermediate),
            SetReading s => ReadSet(s),
            PositionReading p => AtPosition(p),
            FamilyReading f => Relatives(f, Hierarchy, Members, Current, measures, Intermediate),
            SeriesReading s when report.Rows == null => ReadSeries(s, Members, Current, Intermediate),
            MemberArithmetic a => ArithmeticExpression(a),
            FixedMemberReading f => "Sum(" + f.Coordinates.Select(c => FormattableString.Invariant(
                $"Filter({Members(c.KeyId)}, {Current(c.KeyId)} = {c.Key})")).Aggregate((a,b) => $"CrossJoin({a}, {b})") +
                $", {measures[f.MeasureId]})",
            OrderedWindowReading w => WindowReading(w, Hierarchy, id => measures[id], IteratedValue),
            ToDateReading t => Period(t),
            SampleReading s => StatisticReading(s, Members, id => measures[id], Expression, Intermediate),
            NormalProbability p => NormalTail(Expression(p.Centre), Expression(p.Spread), Expression(p.Threshold),
                p.Above, Intermediate),
            MemberReading { Scope: MemberScope.Current } m => measures[m.MeasureId],
            MemberReading { Scope: MemberScope.EntireDomain } m => $"({measures[m.MeasureId]}, {Hierarchy(axis)}.DefaultMember)",
            MemberReading { Scope: MemberScope.Selection } m when model.MeasureList.Any(v =>
                v.Id == m.MeasureId && v.AggregateFunction == "Sum") => $"Sum({set}, {measures[m.MeasureId]})",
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
        string MemberRows(MemberSet s) => s switch
        {
            DomainMembers d => Members(d.KeyId),
            SampledMembers sample => SampleRows(sample, Hierarchy, Members, Current, Named),
            ObservedMembers m => $"Filter({Members(m.KeyId)}, {measures[m.CountId]} > 0)",
            LaterOccurrences r => Repeats(r),
            FilteredMembers f => $"Filter({MemberRows(f.Source)}, {Predicate(f)})",
            MemberIntersection i => $"Intersect({MemberRows(i.Left)}, {MemberRows(i.Right)})",
            MemberDifference d when d.Left.KeyId == d.Right.KeyId => $"Except({MemberRows(d.Left)}, {MemberRows(d.Right)})",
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
        var rows = $"Order({set}, {Current(axis)}, BASC)";
        outputs.Add(Define(report.Axis, Current(axis)));
        foreach (var other in report.Axes.Skip(1))
        {
            var second = other.KeyAttributeId;
            rows = $"CrossJoin({rows}, Order({Members(second)}, {Current(second)}, BASC))";
            outputs.Add(Define(other.Name, Current(second)));
        }

        string Captured(ReportRanking rank, string valueId)
        {
            if (!model.MeasureList.Any(m => m.Id == valueId && m.AggregateFunction == "Sum"))
                throw new InvalidOperationException("Reading a captured set requires an additive cube measure.");
            var coordinate = $"LinkMember({Hierarchy(axis)}.CurrentMember, {Hierarchy(report.Across!.KeyAttributeId)})";
            var score = Define("__ByScore", $"({measures[rank.ScoreId]}, {coordinate})");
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
