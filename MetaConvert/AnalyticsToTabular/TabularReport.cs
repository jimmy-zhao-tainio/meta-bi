using MetaAnalytics.Script;
using MetaTabular;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    // Iterate the role keys even when every value at a coordinate is blank.
    public static string Write(MetaTabularModel model, MeasureReport report)
    {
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
        if (report.Matrix is { } matrix) return WriteMatrix(report, matrix, Column, Measure, Label, Identifier);

        string Ranked(ReportRanking rank, string score) =>
            $"TOPN({rank.Count}, VALUES({Column(rank.KeyAttributeId)}), IF(ISBLANK({score}), 1, 0), ASC, {score}, DESC" +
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
            PairDifference p => $"EXCEPT({Pairs(p.Left)}, {Pairs(p.Right)})",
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
        string AtSet(MemberSet source, string body) => report.Rows == null ? body :
            $"CALCULATE({body}, ALL({Column(source.KeyId)}))";
        string ReadSet(SetReading reading)
        {
            var members = Members(reading.Source);
            if (reading.Operation == SetOperation.Count && reading.Operand == null)
            {
                if (reading.DistinctAttributeId is { } attribute)
                    members = $"CALCULATETABLE(VALUES({Column(attribute)}), {members})";
                return AtSet(reading.Source, $"COUNTROWS({members}) + 0");
            }
            if (reading.Operand == null || reading.DistinctAttributeId != null)
                throw new InvalidOperationException("Expected one measure for a set reduction.");
            var fold = reading.Operation switch
            {
                SetOperation.Sum => "SUMX", SetOperation.Mean => "AVERAGEX",
                _ => throw new InvalidOperationException("Unsupported set reduction.")
            };
            var cells = $"ADDCOLUMNS({members}, \"@ByCell\", {Expression(reading.Operand)})";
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
        var rows = report.RestrictRows is { } cut ? Ranked(cut, Measure(cut.ScoreId)) : $"VALUES({axis})";
        if (report.RowSet != null) rows = selected = Population(Members(report.RowSet));
        if (report.SelectedKeys is { } keys)
        {
            if (report.RestrictRows != null || report.Across != null || report.AdditionalRows.Count > 0)
                throw new InvalidOperationException("Explicit member selections require one unranked axis.");
            var literals = string.Join(", ", keys.Distinct().Select(k => k.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            rows = selected = keys.Count == 0 ? $"FILTER(ALL({axis}), FALSE())"
                : $"FILTER(ALL({axis}), {axis} IN {{{literals}}})";
        }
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
        string ArithmeticExpression(MemberArithmetic a)
        {
            var op = a.Operator switch { MemberOperator.Add => "+", MemberOperator.Subtract => "-",
                MemberOperator.Multiply => "*", _ => throw new InvalidOperationException() };
            return $"(VAR __ByLeft = {Expression(a.Left)} VAR __ByRight = {Expression(a.Right)} " +
                $"RETURN IF(ISBLANK(__ByLeft) || ISBLANK(__ByRight), BLANK(), __ByLeft {op} __ByRight))";
        }
        string Expression(MemberExpression expr) => expr switch
        {
            MemberInteger n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            MemberDecimal d => d.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
            MemberText t => Label(t.Value),
            MemberDate d => Day(d.Value),
            MemberAttribute a => AttributeReading(Column(a.AttributeId),
                model.TabularColumnList.Single(c => c.Id == a.AttributeId).DataTypeId),
            MemberInKeys k => InKeys(k, Column(k.KeyId)),
            MemberFunction f => ScalarExpression(f, Expression),
            SetReading s => ReadSet(s),
            PositionReading p => AtPosition(p),
            FamilyReading f => ReadFamily(f, Column, Measure, Population),
            SeriesReading s when report.Rows == null => ReadSeries(s, Column, Population),
            MemberArithmetic a => ArithmeticExpression(a),
            FixedMemberReading f => $"CALCULATE({Measure(f.MeasureId)}, " + string.Join(", ",
                f.Coordinates.Select(c => FormattableString.Invariant($"{Column(c.KeyId)} = {c.Key}"))) + ")",
            OrderedWindowReading w => WindowReading(w, Column, Measure, Expression),
            ToDateReading t => Period(t),
            SampleReading s => StatisticReading(s, Column, Measure, Expression),
            NormalProbability p => NormalTail(Expression(p.Centre), Expression(p.Spread), Expression(p.Threshold), p.Above),
            MemberReading { Scope: MemberScope.Current } m => Measure(m.MeasureId),
            MemberReading { Scope: MemberScope.Selection } m => $"CALCULATE({Measure(m.MeasureId)}, {selected})",
            MemberReading { Scope: MemberScope.EntireDomain } m => $"CALCULATE({Measure(m.MeasureId)}, ALL({axis}))",
            MemberRatio r => $"DIVIDE({Expression(r.Numerator)}, {Expression(r.Denominator)})",
            _ => throw new InvalidOperationException("Unsupported member calculation.")
        };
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
        string Members(MemberSet s) => s switch
        {
            DomainMembers d => $"VALUES({Column(d.KeyId)})",
            SampledMembers sample => SampleRows(sample, Column, Population),
            ObservedMembers m => $"FILTER(VALUES({Column(m.KeyId)}), {Measure(m.CountId)} > 0)",
            LaterOccurrences r => Repeats(r),
            FilteredMembers f => $"FILTER({Members(f.Source)}, {Predicate(f)})",
            MemberIntersection i => $"INTERSECT({Members(i.Left)}, {Members(i.Right)})",
            MemberDifference d when d.Left.KeyId == d.Right.KeyId => $"EXCEPT({Members(d.Left)}, {Members(d.Right)})",
            ReachableMembers r => Reachable(r.Graph, Column, Measure, Population),
            RelatedMembers r => $"FILTER(VALUES({Column(r.KeyId)}), CALCULATE({Measure(r.CountId)}, {Members(r.Source)}) > 0)",
            _ => throw new InvalidOperationException("Unsupported member set.")
        };
        var columns = new List<string> { $"{Label(report.Axis)}, {axis}" };
        var order = Identifier(report.Axis) + " ASC";
        if (report.DetailRows is { } detail)
            rows = $"FILTER({rows}, {Measure(detail.CountId)} > 0)";
        foreach (var other in report.Axes.Skip(1))
        {
            var across = Column(other.KeyAttributeId);
            rows = $"CROSSJOIN({rows}, VALUES({across}))";
            columns.Add($"{Label(other.Name)}, {across}");
            order += ", " + Identifier(other.Name) + " ASC";
        }

        string Captured(ReportRanking rank, string value)
        {
            // Rank at the row key. The final read retains the column key.
            var score = $"CALCULATE({Measure(rank.ScoreId)}, {Column(report.Across!.KeyAttributeId)} = __ByAt)";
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
        return $"{Evaluate(result)}\nORDER BY {order}";
    }
}
