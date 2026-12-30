using MetaAnalytics.Script;
using MetaTabular;

namespace MetaConvert.AnalyticsToTabular;

public static class TabularReport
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
                CardinalityColumn n => $"COUNTROWS({Pairs(n.Set)}) + 0",
                SetMeasureColumn m => $"CALCULATE({Measure(m.MeasureId)}, {Pairs(m.Set)})",
                MeasureColumn { EvaluateAtRow: null } m => Measure(m.MeasureId),
                _ => throw new InvalidOperationException("Unsupported summary column.")
            };
            return "EVALUATE ROW(\n  " + string.Join(",\n  ", report.Columns.Select(c => $"{Label(c.Label)}, {Summary(c)}")) + ")";
        }
        var axis = Column(report.KeyAttributeId);
        var rows = report.RestrictRows is { } cut ? Ranked(cut, Measure(cut.ScoreId)) : $"VALUES({axis})";
        string selected = $"ALL({axis})";
        if (report.SelectedKeys is { } keys)
        {
            if (report.RestrictRows != null || report.Across != null)
                throw new InvalidOperationException("Explicit member selections require one unranked axis.");
            var literals = string.Join(", ", keys.Distinct().Select(k => k.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            rows = selected = keys.Count == 0 ? $"FILTER(ALL({axis}), FALSE())"
                : $"FILTER(ALL({axis}), {axis} IN {{{literals}}})";
        }
        string Expression(MemberExpression expr) => expr switch
        {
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
            FilteredMembers f => $"FILTER({Members(f.Source)}, {Predicate(f)})",
            MemberIntersection i => $"INTERSECT({Members(i.Left)}, {Members(i.Right)})",
            RelatedMembers r => $"FILTER(VALUES({Column(r.KeyId)}), CALCULATE({Measure(r.CountId)}, {Members(r.Source)}) > 0)",
            _ => throw new InvalidOperationException("Unsupported member set.")
        };
        var columns = new List<string> { $"{Label(report.Axis)}, {axis}" };
        var order = Identifier(report.Axis) + " ASC";
        if (report.Across is { } other)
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
                MembershipColumn m => $"IF(CONTAINS({Members(m.Set)}, {axis}, {axis}), 1, 0)",
                ExpressionColumn c => Expression(c.Expression),
                RoutedColumn m when m.TargetKeyId == report.KeyAttributeId => Measure(m.MeasureId),
                RoutedColumn { ReplaceRow: false } m => $"VAR __ByAt = {axis} RETURN CALCULATE({Measure(m.MeasureId)}, {Column(m.TargetKeyId)} = __ByAt)",
                RoutedColumn m => $"VAR __ByAt = {axis} RETURN CALCULATE({Measure(m.MeasureId)}, ALL({axis}), {Column(m.TargetKeyId)} = __ByAt)",
                ConditionalColumn m => $"IF({Test(m.Test, new(report.KeyAttributeId, report.Across!.KeyAttributeId))}, {Measure(m.MeasureId)}, BLANK())",
                MemberColumn member => $"CALCULATE(SELECTEDVALUE({Column(member.AttributeId)}))",
                MeasureColumn { EvaluateAtRow: { } rank } m => Captured(rank, Measure(m.MeasureId)),
                MeasureColumn m => Measure(m.MeasureId),
                _ => throw new InvalidOperationException("Unsupported report field.")
            };
            columns.Add($"{Label(column.Label)}, {expression}");
        }
        return $"EVALUATE SELECTCOLUMNS({rows},\n  {string.Join(",\n  ", columns)})\nORDER BY {order}";
    }
}
