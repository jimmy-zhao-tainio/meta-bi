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
