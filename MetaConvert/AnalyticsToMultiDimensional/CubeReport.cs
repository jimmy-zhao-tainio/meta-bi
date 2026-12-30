using MetaAnalytics.Script;
using MetaMultiDimensional;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static class CubeReport
{
    public static string Write(MetaMultiDimensionalModel model, MeasureReport report)
    {
        static string Identifier(string name) => "[" + name.Replace("]", "]]") + "]";
        static string Member(string name) => "[Measures]." + Identifier(name);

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
        string Define(string label, string expression)
        {
            string target = Member(label);
            if (!string.Equals(target, expression, StringComparison.OrdinalIgnoreCase))
            {
                int suffix = 0;
                while (!reserved.Add(target)) target = Member(label + " " + ++suffix);
                definitions.Add($"MEMBER {target} AS {expression}");
            }
            return target;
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
        if (report.Rows == null)
        {
            foreach (var column in report.Columns)
            {
                var expression = column switch
                {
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
        var axis = report.KeyAttributeId;
        var set = report.RestrictRows is { } cut ? Ranked(cut, measures[cut.ScoreId]) : Members(axis);
        var rows = $"Order({set}, {Current(axis)}, BASC)";
        outputs.Add(Define(report.Axis, Current(axis)));
        if (report.Across is { } other)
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
                RoutedColumn m when m.TargetKeyId == axis => measures[m.MeasureId],
                RoutedColumn { ReplaceRow: false } m => $"({measures[m.MeasureId]}, LinkMember({Hierarchy(axis)}.CurrentMember, {Hierarchy(m.TargetKeyId)}))",
                RoutedColumn m => $"({measures[m.MeasureId]}, {Hierarchy(axis)}.DefaultMember, LinkMember({Hierarchy(axis)}.CurrentMember, {Hierarchy(m.TargetKeyId)}))",
                ConditionalColumn m => $"IIF({Test(m.Test)}, {measures[m.MeasureId]}, NULL)",
                MemberColumn member => Current(member.AttributeId),
                MeasureColumn { EvaluateAtRow: { } rank } m => Captured(rank, m.MeasureId),
                MeasureColumn m => measures[m.MeasureId],
                _ => throw new InvalidOperationException("Unsupported report field.")
            };
            outputs.Add(Define(column.Label, expression));
        }
        return "WITH\n" + string.Join("\n", definitions) +
            "\nSELECT {" + string.Join(", ", outputs) + "} ON 0,\n" +
            $"{rows} ON 1\nFROM {Identifier(cube.Name)}";
    }
}
