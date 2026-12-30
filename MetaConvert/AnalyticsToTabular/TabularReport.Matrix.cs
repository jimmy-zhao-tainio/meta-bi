using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string WriteMatrix(MeasureReport report, MatrixLayout matrix,
        Func<string, string> column, Func<string, string> measure,
        Func<string, string> label, Func<string, string> identifier)
    {
        if (report.Rows == null || report.Across != null || report.SelectedKeys != null ||
            report.DetailRows != null || report.RestrictRows != null)
            throw new InvalidOperationException("Incompatible matrix selection.");
        var axes = report.Axes.ToArray();
        int rowCount = axes.Length - matrix.Columns.Count;
        var measures = report.Columns.Cast<MeasureColumn>().ToArray();

        string Members(ReportAxis axis)
        {
            var key = column(axis.KeyAttributeId);
            return matrix.Range is { } range && range.KeyId == axis.KeyAttributeId
                ? FormattableString.Invariant($"FILTER(VALUES({key}), {key} >= {range.Low} && {key} <= {range.High})")
                : $"VALUES({key})";
        }

        // Re-evaluate each total with only the retained row keys and column
        // coordinates in context. KEEP affects detail, including for ratios.
        string AtDepth(int depth)
        {
            var fields = axes.Select((axis, i) =>
                $"{label(axis.Name)}, {(i >= depth && i < rowCount ? "BLANK()" : column(axis.KeyAttributeId))}");
            var projection = string.Join(",\n    ", fields.Concat(measures.Select(m => $"{label(m.Label)}, {measure(m.MeasureId)}")));
            var domains = axes.Take(depth).Concat(matrix.Columns).Select(Members).ToArray();
            if (domains.Length == 0) return $"ROW(\n    {projection})";
            var cells = domains.Length == 1 ? domains[0] : $"CROSSJOIN({string.Join(", ", domains)})";
            if (depth == rowCount && matrix.Keep is { } test)
            {
                var op = test.Operator switch
                {
                    "=" => "==", "!=" => "<>", ">" or ">=" or "<" or "<=" => test.Operator,
                    _ => throw new InvalidOperationException("Unsupported matrix comparison.")
                };
                var keep = FormattableString.Invariant($"NOT ISBLANK(__ByKeep) && __ByKeep {op} {test.Value}");
                cells = $"FILTER({cells}, VAR __ByKeep = {measure(test.MeasureId)} RETURN {keep})";
            }
            return $"SELECTCOLUMNS({cells},\n    {projection})";
        }

        var sections = matrix.TotalDepths.Prepend(rowCount).Select(AtDepth).ToArray();
        var result = sections.Length == 1 ? sections[0] : $"UNION(\n  {string.Join(",\n  ", sections)})";
        var order = new List<string>();
        for (int i = 0; i < rowCount; i++)
        {
            var key = identifier(axes[i].Name);
            // A blank child key sorts after every column of its siblings.
            if (matrix.TotalDepths.Contains(i)) order.Add($"IF(ISBLANK({key}), 1, 0) ASC");
            if (i < rowCount - 1 || matrix.Order == null) order.Add($"{key} ASC");
        }
        order.AddRange(matrix.Columns.Select(c => $"{identifier(c.Name)} ASC"));
        if (matrix.Order is { } sort)
        {
            var score = identifier(measures.First(m => m.MeasureId == sort.MeasureId).Label);
            var inner = axes[rowCount - 1];
            order.Add($"IF(ISBLANK({score}), 1, 0) ASC");
            order.Add($"{score} {(sort.Descending ? "DESC" : "ASC")}");
            order.Add($"LOOKUPVALUE({column(sort.InputOrderId)}, {column(inner.KeyAttributeId)}, {identifier(inner.Name)}) ASC");
        }
        return $"EVALUATE {result}\nORDER BY {string.Join(", ", order)}";
    }
}
