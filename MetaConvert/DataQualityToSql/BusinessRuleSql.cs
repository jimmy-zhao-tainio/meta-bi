using System.Globalization;
using System.Text;
using MetaDataQuality.Core.Rules;
using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaConvert.DataQualityToSql;

public sealed partial class DataQualityToSqlConverter
{
    private static CheckPlan AddBusinessRules(CheckPlan plan, RuleSet rules, string workspacePath)
    {
        var assessment = new StringBuilder(plan.Assessment);
        var checks = new List<RegisteredCheck>(plan.Checks);
        var number = plan.CandidateCount;
        foreach (var rule in rules.Rules.OrderBy(r => r.Id, StringComparer.Ordinal))
        {
            var id = "BusinessRule." + rule.Id;
            var sql = rule switch
            {
                TableRule table => Compile(table),
                ViolationQuery query => Compile(query, workspacePath),
                _ => throw new InvalidOperationException("Unsupported business rule.")
            };
            var kind = rule switch
            {
                TableRule { Expectation: FixedTable } => nameof(FixedTable),
                TableRule { Expectation: RowCountChange } => nameof(RowCountChange),
                _ => "BusinessRule"
            };
            // Thresholds classify an observation. Editing them never changes its identity.
            // A table baseline also survives formatting changes in the generated SQL.
            var hash = rule is TableRule { Expectation: FixedTable or RowCountChange }
                ? HashReviewDefinition([kind, id, sql.Source])
                : HashReviewDefinition(["Business rule", id, sql.Measurement]);
            checks.Add(new RegisteredCheck(id, rule.Name, id, "", sql.Measurement, sql.Detail,
                null, sql.Sample, sql.Expectation, false, [], CheckPurpose.Measurement, hash));

            number++;
            assessment.Append("INSERT [MetaDQ].dbo.AssessmentCandidate" +
                "(AssessmentId,CandidateNo,CandidateId,CheckName,Kind,GenerationOutcome,Rationale,ReviewDefinitionHash) " +
                $"VALUES(@assessment,{number},{SqlString(id)},{SqlString(rule.Name)},{SqlString(kind)},N'Generated measurement',{SqlString(sql.Expectation)},{SqlHash(hash)});\n");
            assessment.Append("INSERT [MetaDQ].dbo.AssessmentRule" +
                "(AssessmentId,CandidateNo,CandidateId,ObjectName,Expectation,IsUniqueKey,WarningRows,WarningPercent,CriticalRows,CriticalPercent) " +
                $"VALUES(@assessment,{number},{SqlString(id)},{SqlString(sql.Source)},{SqlString(sql.Expectation)},{(rule is TableRule { Expectation: UniqueKey } ? 1 : 0)}," +
                $"{LimitValues(rule.Warning)},{LimitValues(rule.EffectiveCritical)});\n");
            if (rule is TableRule { Expectation: RowCountChange change })
                assessment.Append("INSERT [MetaDQ].dbo.AssessmentCountRule" +
                    "(AssessmentId,CandidateId,ReferenceKind,CheckGrowth,CheckShrinkage) " +
                    $"VALUES(@assessment,{SqlString(id)},{SqlString(change.Reference.ToString())},{(change.CheckGrowth ? 1 : 0)},{(change.CheckShrinkage ? 1 : 0)});\n");
        }
        return plan with { Checks = checks.ToArray(), Assessment = assessment.ToString(), CandidateCount = number };
    }

    private static string LimitValues(Threshold? threshold) => threshold switch
    {
        RowCount count => count.Count.ToString(CultureInfo.InvariantCulture) + ",NULL",
        Percentage percentage => "NULL," + percentage.Percent.ToString("0.######", CultureInfo.InvariantCulture),
        null => "NULL,NULL",
        _ => throw new InvalidOperationException("Unsupported alarm threshold.")
    };

    private sealed record RuleSql(string Source, string Expectation, string Measurement, string Detail, string Sample);

    private static RuleSql Compile(ViolationQuery rule, string workspacePath)
    {
        var model = rule.ReadSelect(workspacePath);
        var select = model.SelectStatementList.Single();
        var navigator = new TransformScriptNavigator(model);
        var (prefix, body) = new TransformScriptSqlFragmentWriter(model).Write(select);
        var root = navigator.TryGetSelectStatementQueryExpressionId(select)!;
        // SQL Server requires TOP or OFFSET for a sorted derived table. Keep the
        // original order and all rows when no row limit was specified.
        var offset = navigator.TryGetQueryExpressionOrderByClause(root) is not null &&
                     navigator.TryGetQueryExpressionOffsetClause(root) is null &&
                     !(navigator.TryGetQuerySpecification(root) is { } spec && navigator.TryGetTopRowFilter(spec) is not null)
            ? " OFFSET 0 ROWS" : "";
        var aliases = DerivedColumnNames(navigator, root);
        var count = $"""
            {prefix}SELECT CAST(NULL AS bigint) AS CheckedRows, COUNT_BIG(*) AS FindingGroups, COUNT_BIG(*) AS ViolatingRows
            FROM ({body}{offset}) AS violations{aliases}
            """;
        var detail = prefix + body;
        return new RuleSql(rule.RelativePath, "Each row returned by the query is a violation.", count, detail,
            $"SET ROWCOUNT 20;\n{detail};\nSET ROWCOUNT 0;");
    }

    // The count must also work for SELECT 1 and for repeated output names.
    // Preserve the actual projection names in the detail and sample queries.
    private static string DerivedColumnNames(TransformScriptNavigator navigator, string id)
    {
        while (true)
        {
            if (navigator.TryGetQuerySpecification(id) is { } projection)
            {
                var columns = navigator.GetSelectElements(projection);
                if (columns.Any(c => navigator.TryGetSelectStarExpression(c) is not null)) return "";
                return "(" + string.Join(", ", Enumerable.Range(1, columns.Count).Select(i => $"c{i}")) + ")";
            }
            if (navigator.TryGetBinaryQueryExpression(id) is { } binary &&
                navigator.TryGetBinaryQueryExpressionChildren(binary) is { } children)
                id = children.FirstQueryExpressionId;
            else if (navigator.TryGetQueryParenthesisExpression(id) is { } parent &&
                     navigator.TryGetQueryParenthesisExpressionInnerQueryExpressionId(parent) is { } child)
                id = child;
            else throw new InvalidOperationException("Cannot resolve the rule query projection.");
        }
    }

    private static RuleSql Compile(TableRule rule)
    {
        var population = rule.Population;
        var source = QuoteIdentifier(population.Schema) + "." + QuoteIdentifier(population.ObjectName);
        var filter = population.Filter is { } condition
            ? $"{QuoteIdentifier(condition.Column)} = {SqlString(condition.Value)}" : null;
        var from = "FROM " + source + (filter is null ? "" : " WHERE " + filter);
        var and = filter is null ? " WHERE " : " AND ";
        RuleSql Table(string expectation, string measurement, string detail) =>
            new(source, $"{expectation} in {source}" + (filter is null ? "." : $" where {filter}."),
                measurement, detail, $"SELECT TOP (20) * FROM ({detail}) AS violations;");

        RuleSql Rows(string expectation, string violation, string input, string conjunction) =>
            Table(expectation,
                $"""
                SELECT COUNT_BIG(*) AS CheckedRows,
                       COUNT_BIG(CASE WHEN {violation} THEN 1 END) AS FindingGroups,
                       COUNT_BIG(CASE WHEN {violation} THEN 1 END) AS ViolatingRows
                {input}
                """,
                $"SELECT * {input}{conjunction}{violation}");

        switch (rule.Expectation)
        {
            case FixedTable or RowCountChange:
                return CompileTableChange(rule, source);
            case ValueRange range:
                var field = QuoteIdentifier(range.Column);
                var bounds = new List<string>();
                if (range.Minimum is not null) bounds.Add($"{field} >= {SqlString(range.Minimum)}");
                if (range.Maximum is not null) bounds.Add($"{field} <= {SqlString(range.Maximum)}");
                var permitted = string.Join(" AND ", bounds);
                return Rows($"Expected {permitted}", $"NOT ({permitted})", $"{from}{and}{field} IS NOT NULL", " AND ");
            case PermittedValues allowed:
                var name = QuoteIdentifier(allowed.Column);
                var values = string.Join(", ", allowed.Values.Select(SqlString));
                return Rows($"{name} must be one of ({values})", $"{name} NOT IN ({values})",
                    $"{from}{and}{name} IS NOT NULL", " AND ");
            case RequiredValue required:
                var column = QuoteIdentifier(required.Column);
                return Rows($"{column} must be present", $"{column} IS NULL", from, and);
            case OrderedPair ordered:
                var start = QuoteIdentifier(ordered.StartColumn);
                var end = QuoteIdentifier(ordered.EndColumn);
                return Rows($"{start} must not exceed {end} when both are present",
                    $"{start} > {end}", $"{from}{and}{start} IS NOT NULL AND {end} IS NOT NULL", " AND ");
            case UniqueKey key:
                var columns = string.Join(", ", key.Columns.Select(QuoteIdentifier));
                var groups = $"{from} GROUP BY {columns}";
                var countName = "GroupSize";
                while (key.Columns.Contains(countName, StringComparer.OrdinalIgnoreCase)) countName += "_";
                return Table($"Each key ({columns}) must occur once",
                    $"""
                    SELECT COALESCE(SUM(n), 0) AS CheckedRows,
                           COUNT_BIG(CASE WHEN n > 1 THEN 1 END) AS FindingGroups,
                           COALESCE(SUM(CASE WHEN n > 1 THEN n END), 0) AS ViolatingRows
                    FROM (SELECT COUNT_BIG(*) AS n {groups}) AS keysInScope
                    """,
                    $"SELECT {columns}, COUNT_BIG(*) AS {QuoteIdentifier(countName)} {groups} HAVING COUNT_BIG(*) > 1");
            default:
                throw new InvalidOperationException("Unsupported business rule.");
        }
    }
}
