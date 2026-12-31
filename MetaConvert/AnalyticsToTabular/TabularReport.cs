using MetaAnalytics.Script;
using MetaTabular;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    // Iterate the role keys even when every value at a coordinate is blank.
    public static string Write(MetaTabularModel model, MeasureReport report)
    {
        report.ValidateDisplay();
        static string Identifier(string name) => "[" + name.Replace("]", "]]") + "]";
        static string Label(string name) => "\"" + name.Replace("\"", "\"\"") + "\"";
        string Column(string id)
        {
            var key = model.TabularColumnList.Single(c => c.Id == id);
            return "'" + key.TabularTable.Name.Replace("'", "''") + "'" + Identifier(key.Name);
        }
        string Measure(string id) => Identifier(model.TabularMeasureList.Single(m => m.Id == id).Name);
        if (report.RowSet is { } rowSet && (rowSet.KeyId != report.Rows?.KeyAttributeId || report.Across != null ||
            report.AdditionalRows.Count != 0 || report.Matrix != null || report.RestrictRows != null ||
            report.SelectedKeys != null || report.DetailRows != null))
            throw new InvalidOperationException("A row set requires one matching, unranked axis.");

        string Candidates(string key)
        {
            var column = Column(key);
            if (report.Selection(key) is not { } keys)
                return $"VALUES({column})";
            var literals = string.Join(", ", keys.Distinct().Select(k => k.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            return keys.Count == 0 ? $"FILTER(ALL({column}), FALSE())"
                : $"FILTER(ALL({column}), {column} IN {{{literals}}})";
        }
        // A surrounding iterator can turn the displayed row into a filter.
        // Rank over the requested population while preserving the other roles.
        string Ranked(ReportRanking rank, string score) =>
            $"TOPN({rank.Count}, {Pool(rank.KeyAttributeId)}, IF(ISBLANK({score}), 1, 0), ASC, {score}, {(rank.Ascending ? "ASC" : "DESC")}" +
            (rank.WithTies ? ")" : $", CALCULATE(SELECTEDVALUE({Column(rank.InputOrderAttributeId!)})), ASC)");

        string Test(CoordinateTest test, PairAxes axes)
        {
            string Value(string id) => id == axes.LeftKeyId || id == axes.RightKeyId
                ? Column(id) : $"CALCULATE(SELECTEDVALUE({Column(id)}))";
            return $"{Value(test.LeftAttributeId)} {(test.Equal ? "==" : "<>")} {Value(test.RightAttributeId)}";
        }
        string Product(PairAxes axes) =>
            $"CROSSJOIN(VALUES({Column(axes.LeftKeyId)}), VALUES({Column(axes.RightKeyId)}))";
        string Pairs(PairSet set) => set switch
        {
            PairProduct p => Product(p.Axes),
            MatchingPairs p => $"FILTER({Pairs(p.Source)}, {Test(p.Test, p.Axes)})",
            ObservedPairs p => $"FILTER({Product(p.Axes)}, {Measure(p.OccurrencesId)} > 0)",
            PairIntersection p => $"INTERSECT({Pairs(p.Left)}, {Pairs(p.Right)})",
            PairDifference p => $"EXCEPT({Pairs(p.Left)}, {Pairs(p.Right)})",
            PairUnion p => $"DISTINCT(UNION({Pairs(p.Left)}, {Pairs(p.Right)}))",
            _ => throw new InvalidOperationException("Unsupported pair set.")
        };
        static string Day(DateOnly date) => FormattableString.Invariant($"DATE({date.Year}, {date.Month}, {date.Day})");
        string Order(MemberSequence source, bool reverse = false) => string.Join(", ", source.Keys.Select(k =>
            $"CALCULATE(SELECTEDVALUE({Column(k.AttributeId)})), {(k.Descending != reverse ? "DESC" : "ASC")}"));
        string Repeats(LaterOccurrences repeats)
        {
            var sequence = repeats.Sequence;
            var rows = Members(sequence.Source);
            var group = Column(repeats.GroupId);
            var prefix = $"TOPN({repeats.Skip}, {rows}, {Order(sequence)})";
            var kept = $"GENERATE(VALUES({group}), CALCULATETABLE({prefix}))";
            return $"EXCEPT({rows}, SELECTCOLUMNS({kept}, \"__key\", {Column(repeats.KeyId)}))";
        }
        // Transition the display row once. The set rebinds its own key and
        // retains the remaining coordinates for eligibility and measure reads.
        string AtSet(MemberSet source, string body) => report.Rows == null || source.ReadsCurrent ? body :
            $"CALCULATE({body}, ALL({Column(source.KeyId)}))";
        string ReadSet(SetReading reading, Func<MemberExpression, string>? inline = null)
        {
            var members = Members(reading.Source, inline);
            if (reading.Operation == SetOperation.One && reading.Operand == null && reading.DistinctAttributeId == null)
                return AtSet(reading.Source, $"IF(COUNTROWS({members}) = 1, MAXX({members}, {Column(reading.Source.KeyId)}))");
            if (reading.Operation == SetOperation.Count && reading.Operand == null)
            {
                if (reading.DistinctAttributeId is { } attribute)
                    members = $"CALCULATETABLE(VALUES({Column(attribute)}), {members})";
                return AtSet(reading.Source, $"COUNTROWS({members}) + 0");
            }
            if (reading.Operand == null || reading.DistinctAttributeId != null)
                throw new InvalidOperationException("Expected one measure for a set reduction.");
            if (reading.Operation is SetOperation.Min or SetOperation.Max)
            {
                var op = reading.Operation == SetOperation.Min ? "MINX" : "MAXX";
                return AtSet(reading.Source, $"{op}({members}, {(inline ?? Expression)(reading.Operand)})");
            }
            if (reading.Operation is SetOperation.First or SetOperation.Last or SetOperation.FirstKnown or SetOperation.LastKnown)
            {
                var date = Column(reading.Source.Chronology ?? throw new InvalidOperationException("Expected dated members."));
                var direction = reading.Operation is SetOperation.First or SetOperation.FirstKnown ? "ASC" : "DESC";
                var amount = (inline ?? Expression)(reading.Operand);
                var points = $"ADDCOLUMNS({members}, \"@ByPoint\", {amount}, \"@ByDate\", CALCULATE(SELECTEDVALUE({date})))";
                if (reading.Operation is SetOperation.FirstKnown or SetOperation.LastKnown)
                    points = $"FILTER({points}, NOT ISBLANK([@ByPoint]))";
                return AtSet(reading.Source, $"(VAR __ByEnd = TOPN(1, {points}, [@ByDate], {direction}) " +
                    "RETURN IF(COUNTROWS(__ByEnd) = 1, MAXX(__ByEnd, [@ByPoint])))");
            }
            var fold = reading.Operation switch
            {
                SetOperation.Sum => "SUMX", SetOperation.Mean => "AVERAGEX",
                _ => throw new InvalidOperationException("Unsupported set reduction.")
            };
            var cells = $"ADDCOLUMNS({members}, \"@ByCell\", {(inline ?? Expression)(reading.Operand)})";
            return AtSet(reading.Source, $"(VAR __ByPresent = FILTER({cells}, NOT ISBLANK([@ByCell])) " +
                $"RETURN IF(ISEMPTY(__ByPresent), BLANK(), {fold}(__ByPresent, [@ByCell])))");
        }
        string AtPosition(PositionReading pick)
        {
            if (pick.Index == 0) throw new InvalidOperationException("A member position cannot be zero.");
            int n = Math.Abs(pick.Index);
            var order = Order(pick.Sequence, pick.Index < 0);
            var opposite = Order(pick.Sequence, pick.Index > 0);
            var cell = $"CALCULATE(SELECTEDVALUE({Column(pick.AttributeId)}), TOPN(1, __prefix, {opposite}))";
            if (pick.DaysUntil is { } date) cell = $"DATEDIFF({cell}, {Day(date)}, DAY)";
            return AtSet(pick.Sequence.Source, $"(VAR __prefix = TOPN({n}, {Members(pick.Sequence.Source)}, {order}) " +
                $"RETURN IF(COUNTROWS(__prefix) = {n}, {cell}, BLANK()))");
        }
        // Build shared populations before iterating display rows, where
        // context transition can reduce a member's peers to itself.
        var populations = new List<string>();
        var populationNames = new Dictionary<string, string>(StringComparer.Ordinal);
        string Population(string source)
        {
            if (populationNames.TryGetValue(source, out var existing)) return existing;
            var name = $"__BySet{populations.Count}";
            while (model.TabularTableList.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)))
                name += "_";
            populationNames.Add(source, name);
            populations.Add($"VAR {name} = {source}");
            return name;
        }
        string Evaluate(string table) => populations.Count == 0 ? $"EVALUATE {table}" :
            $"EVALUATE {string.Join("\n", populations)}\nRETURN {table}";
        var axis = report.Rows == null ? "" : Column(report.KeyAttributeId);
        string selected = $"ALL({axis})";
        var locals = new Dictionary<ValueSlot, string>();
        int nextValue = 0;
        string Let(ValueSlot slot, string argument, MemberExpression body, Func<MemberExpression, string> read)
        {
            var name = $"__ByValue{nextValue++}";
            locals.Add(slot, name);
            var result = $"(VAR {name} = {argument} RETURN {read(body)})";
            locals.Remove(slot);
            return result;
        }

        if (report.Matrix is { } matrix)
            return WriteMatrix(report, matrix, Column, Measure, Label, Identifier,
                (expression, depth) => Render(expression, null, depth));
        if (report.Rows == null)
        {
            string Pick(OrderedMeasureColumn pick)
            {
                var measure = Measure(pick.MeasureId);
                var present = $"FILTER(VALUES({Column(pick.KeyAttributeId)}), NOT ISBLANK({measure}))";
                var position = $"CALCULATE(SELECTEDVALUE({Column(pick.OrderAttributeId)}))";
                return $"MAXX(TOPN(1, {present}, {position}, {(pick.Last ? "DESC" : "ASC")}), {measure})";
            }
            string Summary(ReportColumn c) => c switch
            {
                OrderedMeasureColumn pick => Pick(pick),
                ExpressionColumn e => Expression(e.Expression),
                MemberCountColumn count => ReadSet(new(count.Source, SetOperation.Count,
                    DistinctAttributeId: count.DistinctAttributeId)),
                PositionColumn pick => AtPosition(new(pick.Sequence, pick.Index, pick.AttributeId, pick.DaysUntil)),
                CardinalityColumn n => $"COUNTROWS({Pairs(n.Set)}) + 0",
                SetMeasureColumn m => $"CALCULATE({Measure(m.MeasureId)}, {Pairs(m.Set)})",
                MeasureColumn { EvaluateAtRow: null } m => Measure(m.MeasureId),
                _ => throw new InvalidOperationException("Unsupported summary column.")
            };
            var fields = string.Join(",\n  ", report.Columns.Select(c => $"{Label(c.Label)}, {Summary(c)}"));
            return Evaluate($"ROW(\n  {fields})");
        }
        if (report.SelectedKeys != null)
        {
            if (report.Across != null || report.AdditionalRows.Count > 0)
                throw new InvalidOperationException("Explicit member selections require one axis.");
        }
        if (report.Selection(report.KeyAttributeId) != null) selected = Candidates(report.KeyAttributeId);
        var rows = report.RestrictRows is { } cut ? Members(cut) : Candidates(report.KeyAttributeId);
        if (report.RowSet != null && report.RowSet is not HierarchyRows)
            rows = selected = Population(Members(report.RowSet));
        string Period(ToDateReading reading)
        {
            var key = Column(reading.KeyId);
            var period = Column(reading.PeriodId);
            var table = "'" + model.TabularColumnList.Single(c => c.Id == reading.KeyId).TabularTable.Name.Replace("'", "''") + "'";
            var vars = $"VAR __ByDay = {key} VAR __ByPeriod = CALCULATE(SELECTEDVALUE({period})) " +
                $"VAR __ByElapsed = FILTER(ALL({table}), {period} == __ByPeriod && {key} <= __ByDay) ";
            string filter = "__ByElapsed";
            if (reading.Shift is { } shift)
            {
                // Rank observed periods, then match whole tuples. Matching each
                // property separately would silently manufacture extra days.
                var level = Column(shift.LevelId);
                var matching = shift.MatchIds.Select(Column).ToArray();
                var tuple = string.Join(", ", matching.Select((c,i) => $"\"@Match{i}\", {c}"));
                string rank = $"VAR __ByLevel = {level} RETURN COUNTROWS(FILTER(__ByLevels, {level} < __ByLevel)) + 0";
                vars += $"VAR __ByLevels = ALL({level}) " +
                    $"VAR __ByWanted = SELECTCOLUMNS(__ByElapsed, \"@Target\", ({rank}) + ({shift.Offset}), {tuple}) ";
                filter = $"FILTER(ALL({table}), (({rank}), {string.Join(", ", matching)}) IN __ByWanted)";
            }
            return $"({vars}RETURN CALCULATE({Measure(reading.MeasureId)}, {filter}))";
        }
        string ArithmeticExpression(MemberArithmetic a, Func<MemberExpression, string>? inline = null)
        {
            var op = a.Operator switch { MemberOperator.Add => "+", MemberOperator.Subtract => "-",
                MemberOperator.Multiply => "*", _ => throw new InvalidOperationException() };
            var render = inline ?? Expression;
            if (a.MissingAsZero)
                return $"(COALESCE({render(a.Left)}, 0) {op} COALESCE({render(a.Right)}, 0))";
            return $"(VAR __ByLeft = {render(a.Left)} VAR __ByRight = {render(a.Right)} " +
                $"RETURN IF(ISBLANK(__ByLeft) || ISBLANK(__ByRight), BLANK(), __ByLeft {op} __ByRight))";
        }
        string Pool(string key) => report.Selection(key) == null ? $"ALL({Column(key)})" :
            report.SelectedKeys != null && key == report.Rows?.KeyAttributeId ? selected : Candidates(key);

        string Context(MemberExpression read, Dictionary<ChooseKeys, string>? saved)
        {
            // Bind each choice once, outside the iterators that consume it.
            // A ratio or arithmetic score must retain the same bindings in both operands.
            Dictionary<ChooseKeys, string> bindings = saved == null
                ? new(ReferenceEqualityComparer.Instance) : new(saved, ReferenceEqualityComparer.Instance);
            var lets = new List<string>();
            string Score(MemberExpression expression) => expression switch
            {
                BoundReading child => Cell(child),
                MemberRatio r => $"DIVIDE({Score(r.Numerator)}, {Score(r.Denominator)})",
                MemberArithmetic a => ArithmeticExpression(a, Score),
                MemberFunction f => ScalarExpression(f, Score),
                NormalQuantile q => QuantileExpression(q, Score),
                _ => Render(expression, bindings)
            };
            string Bind(ChooseKeys input)
            {
                if (bindings.TryGetValue(input, out var existing)) return existing;
                var selection = Members(input.Rows, Score);
                var name = $"__BySelection{bindings.Count}";
                lets.Add($"VAR {name} = {selection}");
                bindings.Add(input, name);
                return name;
            }
            string Set(Coordinate change) => change switch
            {
                ResetKey { Scope: MemberScope.Selection } r => Pool(r.Key),
                ResetKey r => $"ALL({Column(r.Key)})",
                ReferenceKey k => $"TREATAS({{{Column(k.Source)}}}, {Column(k.Key)})",
                ChooseKeys choices => Bind(choices),
                _ => throw new InvalidOperationException("Unsupported role binding.")
            };
            string Cell(BoundReading x) =>
                $"CALCULATE({Measure(x.MeasureId)}, {string.Join(", ", x.Coordinates.Select(Set))})";
            string value;
            if (read is HeldReading held)
            {
                foreach (var choice in held.Choices) locals.Add(choice.Slot, Bind(choice));
                value = Render(held.Operand, bindings);
                foreach (var choice in held.Choices) locals.Remove(choice.Slot);
            }
            else value = Cell((BoundReading)read);
            return lets.Count == 0 ? value : $"({string.Join(" ", lets)} RETURN {value})";
        }
        string Previous(PreviousReading reading, Func<MemberExpression, string> render)
        {
            var key = Column(reading.KeyId);
            // Read the anchor from a row or a context established by an
            // enclosing calculation. A year need not be consecutive.
            return $"(VAR __ByAnchor = CALCULATE(SELECTEDVALUE({key})) " +
                $"VAR __ByPrior = MAXX(FILTER(ALL({key}), NOT ISBLANK({key}) && {key} < __ByAnchor), {key}) " +
                $"RETURN IF(NOT ISBLANK(__ByAnchor) && NOT ISBLANK(__ByPrior), " +
                $"CALCULATE({render(reading.Operand)}, {key} = __ByPrior)))";
        }
        string Expression(MemberExpression expr) => Render(expr, null);
        string Render(MemberExpression expr, Dictionary<ChooseKeys, string>? scope, int? rowDepth = null)
        {
            string Visit(MemberExpression child) => Render(child, scope, rowDepth);
            bool Grouped(string key) => rowDepth is int depth
                ? report.Axes.Take(depth).Concat(report.Matrix!.Columns).Any(a => a.KeyAttributeId == key)
                : report.Axes.Any(a => a.KeyAttributeId == key);
            return expr switch
            {
                PreviousReading previous => Previous(previous, Visit),
                BoundReading or HeldReading => Context(expr, scope),
                PairCount n => $"(COUNTROWS({Pairs(n.Set)}) + 0)",
                PairReading p => $"CALCULATE({Measure(p.MeasureId)}, {Pairs(p.Set)})",
                MemberInteger n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                MemberDecimal d => d.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                MemberText t => Label(t.Value),
                MemberDate d => Day(d.Value),
                CalendarScalar d => CalendarExpression(d, Visit),
                MemberAttribute a => AttributeReading(Column(a.AttributeId),
                    model.TabularColumnList.Single(c => c.Id == a.AttributeId).DataTypeId),
                MemberInKeys k => InKeys(k, Column(k.KeyId)),
                GroupedRole g => Grouped(g.KeyId) ? "1" : "0",
                RoleFilter f when report.Selection(f.KeyId) != null => "1",
                RoleFilter { Scope: MemberScope.Selection } => "0",
                RoleFilter f => $"IF(CALCULATE(ISFILTERED({Column(f.KeyId)})), 1, 0)",
                LocalValue v => locals[v.Slot],
                LetValue v => Let(v.Slot, Visit(v.Argument), v.Body, Visit),
                LetMembers v => Let(v.Slot, Members(v.Argument, Visit), v.Body, Visit),
                MemberEmpty => "BLANK()",
                MemberChoice c => $"(VAR __ByCondition = {Visit(c.Test)} RETURN IF(NOT ISBLANK(__ByCondition), IF(__ByCondition <> 0, {Visit(c.Yes)}, {Visit(c.No)})))",
                MemberFunction f => ScalarExpression(f, Visit),
                SetReading s => ReadSet(s, Visit),
                PositionReading p => AtPosition(p),
                FamilyReading f => ReadFamily(f, Column, Measure, Population),
                SeriesReading s when report.Rows == null => ReadSeries(s, Column, Population),
                MemberArithmetic a => ArithmeticExpression(a, Visit),
                FixedMemberReading f => $"CALCULATE({Measure(f.MeasureId)}, " + string.Join(", ",
                    f.Coordinates.Select(c => FormattableString.Invariant($"{Column(c.KeyId)} = {c.Key}"))) + ")",
                OrderedWindowReading w => WindowReading(w, Column, Visit, report.DisplayKeys),
                ToDateReading t => Period(t),
                SampleReading s => StatisticReading(s, Column, Measure, Visit),
                NormalProbability p => NormalTail(Visit(p.Centre), Visit(p.Spread), Visit(p.Threshold), p.Above),
                NormalQuantile q => QuantileExpression(q, Visit),
                MemberReading { Scope: MemberScope.Current } m => Measure(m.MeasureId),
                MemberReading { Scope: MemberScope.Selection } m => $"CALCULATE({Measure(m.MeasureId)}, {selected})",
                MemberReading { Scope: MemberScope.EntireDomain } m => $"CALCULATE({Measure(m.MeasureId)}, ALL({axis}))",
                MemberRatio r => $"DIVIDE({Visit(r.Numerator)}, {Visit(r.Denominator)})",
                _ => throw new InvalidOperationException("Unsupported member calculation.")
            };
        }
        string Predicate(FilteredMembers p)
        {
            string Value(string id) => $"CALCULATE(SELECTEDVALUE({Column(id)}))";
            var rhs = p.Right switch
            {
                ComparedAttribute a => Value(a.Id),
                ComparedText t => Label(t.Value),
                ComparedDate d => Day(d.Value),
                ComparedBoolean b => b.Value ? "TRUE()" : "FALSE()",
                ComparedInteger n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                _ => throw new InvalidOperationException("Invalid comparison operand.")
            };
            var op = p.Operator switch
            {
                "!=" => "<>", "=" => "==", ">" or "<" or "<=" or ">=" => p.Operator,
                _ => throw new InvalidOperationException("Invalid comparison.")
            };
            return $"{Value(p.LeftId)} {op} {rhs}";
        }
        string Timeline(DatedMembers days, Func<MemberExpression, string> read)
        {
            var lower = days.Start == null ? "" : $"VAR __ByFrom = {read(days.Start)} ";
            var check = days.Start == null ? "" : "NOT ISBLANK(__ByFrom) && __ByStamp >= __ByFrom && ";
            return $"({lower}VAR __ByTo = {read(days.End)} RETURN FILTER(ALL({Column(days.KeyId)}), " +
                $"VAR __ByStamp = CALCULATE(SELECTEDVALUE({Column(days.DateId)})) " +
                $"RETURN {check}NOT ISBLANK(__ByTo) && NOT ISBLANK(__ByStamp) && __ByStamp <= __ByTo))";
        }
        string Members(MemberSet s, Func<MemberExpression, string>? score = null) => s switch
        {
            DatedMembers days => Timeline(days, score ?? Expression),
            MatchingMembers rows => $"FILTER({Members(rows.Source, score)}, {(score ?? Expression)(rows.Predicate)} = 1)",
            ReportRanking r => Ranked(r, (score ?? Expression)(r.Score)),
            SelectedMembers eligible => Pool(eligible.KeyId),
            TransferredMembers t => $"TREATAS({Members(t.Source, score)}, {Column(t.KeyId)})",
            LocalMembers local => locals[local.Slot],
            CurrentMembers active => $"CALCULATETABLE(VALUES({Column(active.KeyId)}))",
            AllMembers all => $"ALL({Column(all.KeyId)})",
            DomainMembers d => $"VALUES({Column(d.KeyId)})",
            SampledMembers sample => SampleRows(sample, Column, Population),
            ObservedMembers m => $"FILTER(VALUES({Column(m.KeyId)}), {Measure(m.CountId)} > 0)",
            LaterOccurrences r => Repeats(r),
            FilteredMembers f => $"FILTER({Members(f.Source)}, {Predicate(f)})",
            MemberCombination p when p.Left.KeyId != p.Right.KeyId => throw new InvalidOperationException("Set keys differ."),
            MemberIntersection i => $"INTERSECT({Members(i.Left, score)}, {Members(i.Right, score)})",
            MemberDifference d => $"EXCEPT({Members(d.Left, score)}, {Members(d.Right, score)})",
            MemberUnion u => $"DISTINCT(UNION({Members(u.Left, score)}, {Members(u.Right, score)}))",
            ReachableMembers r => Reachable(r.Graph, Column, Measure, Population),
            RelatedMembers r => $"FILTER(VALUES({Column(r.KeyId)}), CALCULATE({Measure(r.CountId)}, {Members(r.Source)}) > 0)",
            _ => throw new InvalidOperationException("Unsupported member set.")
        };
        var columns = new List<string> { $"{Label(report.Axis)}, {axis}" };
        var order = Identifier(report.Axis) + " ASC";
        if (report.DisplayKeys is { } screen)
        {
            rows = $"FILTER({rows}, NOT ISBLANK({DisplaySlot(axis, screen)}))";
            order = DisplaySlot(Identifier(report.Axis), screen) + " ASC";
        }
        if (report.RowSet is HierarchyRows layout)
        {
            var open = layout.Expanded == null ? null : Population(Members(layout.Expanded));
            (rows, order) = Outline(layout, Identifier(report.Axis), open, Column, Population);
        }
        if (report.DetailRows is { } detail)
            rows = $"FILTER({rows}, {Measure(detail.CountId)} > 0)";
        foreach (var other in report.Axes.Skip(1))
        {
            var across = Column(other.KeyAttributeId);
            rows = other.Population is { } candidates
                ? $"GENERATE({rows}, CALCULATETABLE({Members(candidates)}))"
                : $"CROSSJOIN({rows}, {Candidates(other.KeyAttributeId)})";
            columns.Add($"{Label(other.Name)}, {across}");
            order += ", " + Identifier(other.Name) + " ASC";
        }

        string Captured(ReportRanking rank, string value)
        {
            // Rank at the row key. The final read retains the column key.
            var score = $"CALCULATE({Expression(rank.Score)}, {Column(report.Across!.KeyAttributeId)} = __ByAt)";
            return $"VAR __ByAt = {axis} VAR __ByMembers = {Ranked(rank, score)} RETURN CALCULATE({value}, __ByMembers)";
        }

        foreach (var column in report.Columns)
        {
            var expression = column switch
            {
                MembershipColumn m => $"IF(CONTAINS({Population(Members(m.Set))}, {axis}, {axis}), 1, 0)",
                ExpressionColumn c => Expression(c.Expression),
                RoutedColumn m when m.TargetKeyId == report.KeyAttributeId => Measure(m.MeasureId),
                RoutedColumn { ReplaceRow: false } m => $"VAR __ByAt = {axis} RETURN CALCULATE({Measure(m.MeasureId)}, {Column(m.TargetKeyId)} = __ByAt)",
                RoutedColumn m => $"VAR __ByAt = {axis} RETURN CALCULATE({Measure(m.MeasureId)}, ALL({axis}), {Column(m.TargetKeyId)} = __ByAt)",
                ConditionalColumn m => $"IF({Test(m.Test, new(report.KeyAttributeId, report.Across!.KeyAttributeId))}, {Measure(m.MeasureId)}, BLANK())",
                MemberColumn member => $"CALCULATE(SELECTEDVALUE({Column(member.AttributeId)}))",
                DependencyNames d when d.Graph.KeyId == report.KeyAttributeId =>
                    DirectNames(d.Graph, Column, Measure, Population),
                RelatedKeyColumn r => $"CALCULATE(SELECTEDVALUE({Column(r.KeyId)}), " +
                    $"FILTER(VALUES({Column(r.KeyId)}), {Measure(r.CountId)} > 0))",
                MeasureColumn { EvaluateAtRow: { } rank } m => Captured(rank, Measure(m.MeasureId)),
                MeasureColumn m => Measure(m.MeasureId),
                _ => throw new InvalidOperationException("Unsupported report field.")
            };
            columns.Add($"{Label(column.Label)}, {expression}");
        }
        var result = $"SELECTCOLUMNS({rows},\n  {string.Join(",\n  ", columns)})";
        if (report.DetailRows is { } selection)
        {
            var filters = selection.Coordinates.Select(c => FormattableString.Invariant($"{Column(c.KeyId)} = {c.Key}"));
            result = $"CALCULATETABLE({result}, {string.Join(", ", filters)})";
        }
        // ORDER BY is outside EVALUATE and needs access to the same parent paths.
        var query = report.RowSet is HierarchyRows
            ? $"DEFINE\n{string.Join("\n", populations)}\nEVALUATE {result}" : Evaluate(result);
        return $"{query}\nORDER BY {order}";
    }
}
