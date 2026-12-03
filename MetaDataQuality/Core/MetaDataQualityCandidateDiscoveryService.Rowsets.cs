using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private sealed partial class TransformScriptEvidenceExtractor
    {
        private readonly TransformScriptSqlFragmentWriter fragments;
        private readonly Dictionary<string, TableReference> rowsetTables;
        private readonly Dictionary<string, BooleanExpression> rowsetConditions;
        private readonly Dictionary<string, CommonTableExpression> rowsetCtes;
        private readonly HashSet<string> wildcardColumns;
        private readonly HashSet<string> xmlNamespaces;

        private RowsetJoinComparison? CompileRowsetJoin(string leftId, string rightId, string conditionId,
            IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan, ref string? reason)
        {
            var binding = scan.BindingEvidence!;
            var neededCtes = new HashSet<string>(StringComparer.Ordinal);
            try
            {
                var statement = scriptStatementByScriptId[scan.ScriptId].TSqlStatement;
                var owner = statementWithCtesBySqlStatementId[statement.Id];
                if (withCtesLinkByStatementWithCtesId.TryGetValue(owner.Id, out var withClause)
                    && xmlNamespaces.Contains(withClause.WithCtesAndXmlNamespaces.Id))
                    throw new UnsupportedRowset("The comparison requires the enclosing XML namespace scope.");
                if (!rowsetTables.TryGetValue(leftId, out var leftTable) || !rowsetTables.TryGetValue(rightId, out var rightTable)
                    || !rowsetConditions.TryGetValue(conditionId, out var predicate))
                    throw new UnsupportedRowset("A join input or its condition is missing.");

                var left = fragments.Write(leftTable, ResolveNamedSource);
                var right = fragments.Write(rightTable, ResolveNamedSource);
                VerifyScope(left);
                VerifyScope(right);
                var leftColumns = new Dictionary<ProjectedColumn, string>();
                var rightColumns = new Dictionary<ProjectedColumn, string>();
                var condition = fragments.Write(predicate, ProjectColumn);
                VerifyReplayable(condition);
                if (condition.TableReferences.Count != 0 || leftColumns.Count == 0 || rightColumns.Count == 0)
                    throw new UnsupportedRowset("The condition must bind columns from both inputs without an additional query or session input.");

                // Walk dependencies from last to first, then emit the reachable CTEs in declaration order.
                var ctes = new List<string>();
                if (withClause is not null && cteItemsByWithCtesId.TryGetValue(withClause.WithCtesAndXmlNamespaces.Id, out var declared))
                {
                    foreach (var item in declared.OrderByDescending(row => ParseOrdinalOrMax(row.Ordinal)))
                    {
                        if (!neededCtes.Remove(item.CommonTableExpression.Id)) continue;
                        var cte = fragments.Write(rowsetCtes[item.CommonTableExpression.Id], ResolveNamedSource);
                        VerifyScope(cte);
                        ctes.Add(cte.Sql);
                    }
                }
                if (neededCtes.Count != 0)
                    throw new UnsupportedRowset("A recursive or out-of-scope CTE requires its enclosing execution context.");
                ctes.Reverse();

                var first = new ProjectedInput("dq_left", left.Sql, leftColumns);
                var second = new ProjectedInput("dq_right", right.Sql, rightColumns);
                return new RowsetJoinComparison
                {
                    FirstInputName = RoleName(leftId, leftColumns),
                    SecondInputName = RoleName(rightId, rightColumns),
                    FirstMatchQuerySql = MatchCounts(first, second, condition.Sql),
                    SecondMatchQuerySql = MatchCounts(second, first, condition.Sql),
                    WithClauseSql = ctes.Count == 0 ? null : "WITH " + string.Join(",\n", ctes),
                };

                string ProjectColumn(ColumnReferenceExpression expression)
                {
                    var column = binding.FindColumnReference(scan.ScriptId, expression.Id);
                    if (column is null || column.Column.Rowset != column.TableSource.Rowset || expression.ColumnType != "Regular"
                        || !columnReferenceMultiPartByColumnReferenceId.TryGetValue(expression.Id, out var link)
                        || !TryGetMultiPartIdentifierValues(link.MultiPartIdentifier.Id, out var parts) || parts.Length == 0
                        || !string.Equals(parts[^1], column.Column.Name, StringComparison.Ordinal))
                        throw new UnsupportedRowset("A predicate column has no unique bound source.");
                    var id = column.TableSource.MetaTransformScriptTableReferenceId;
                    var onLeft = left.TableReferences.Contains(id);
                    if (onLeft == right.TableReferences.Contains(id))
                        throw new UnsupportedRowset("A predicate column belongs outside the two immediate inputs.");
                    var columns = onLeft ? leftColumns : rightColumns;
                    var alias = column.TableSource.ExposedName;
                    var physical = GetPhysicalJoinInput(id, scan);
                    if (parts.Length > 1 && !(physical is null
                        ? parts.Length == 2 && string.Equals(parts[0], alias, StringComparison.OrdinalIgnoreCase)
                        : MatchesQualifier(physical, parts[..^1], StringComparer.OrdinalIgnoreCase)))
                        throw new UnsupportedRowset("The authored qualifier disagrees with the bound input.");
                    var qualifier = physical is { Alias: null }
                        ? string.Join(".", physical.IdentifierParts.Select(Quote)) : Quote(alias);
                    var key = new ProjectedColumn(alias, column.Column.Name, qualifier);
                    if (!columns.TryGetValue(key, out var projected))
                        columns.Add(key, projected = $"k{columns.Count + 1}");
                    return (onLeft ? "[dq_left]." : "[dq_right].") + Quote(projected);
                }
            }
            catch (Exception ex) when (ex is UnsupportedRowset or InvalidOperationException)
            {
                reason = "The join cannot be evaluated independently. " + ex.Message;
                return null;
            }

            string? ResolveNamedSource(NamedTableReference named)
            {
                var id = named.TableReferenceWithAlias.TableReference.Id;
                var bound = binding.FindTableSource(scan.ScriptId, id);
                if (sampledNamedTableIds.Contains(named.Id) || hintedTableAliasIds.Contains(named.TableReferenceWithAlias.Id))
                    throw new UnsupportedRowset("The source uses table sampling or hints.");
                if (bound?.Rowset.DerivationKind == "CommonTableExpression"
                    && TryResolveNamedTableReference(id, out _, out _, out _, out var name, out var count, out _)
                    && count == 1 && definitions.TryGetValue(name, out var definition)
                    && string.Equals(definition.Name, bound.Rowset.Name, StringComparison.Ordinal))
                {
                    neededCtes.Add(definition.CteId);
                    return null;
                }
                var physical = GetPhysicalJoinInput(id, scan, out var failure);
                if (physical is null) throw new UnsupportedRowset(failure ?? "A physical source is unresolved.");
                return string.Join(".", physical.IdentifierParts.Select(Quote));
            }

            void VerifyScope(TransformScriptSqlFragment fragment)
            {
                VerifyReplayable(fragment);
                foreach (var id in fragment.TableReferences)
                {
                    if (joinByTableReferenceId.ContainsKey(id) || joinParenthesisByTableReferenceId.ContainsKey(id)) continue;
                    var source = binding.FindTableSource(scan.ScriptId, id);
                    if (source is null || !tableReferenceWithAliasByTableReferenceId.TryGetValue(id, out var alias)
                        || !(namedTableByAliasId.ContainsKey(alias.Id) || tableReferenceWithAliasAndColumnsByAliasId.TryGetValue(alias.Id, out var aliasColumns)
                            && queryDerivedByAliasAndColumnsId.ContainsKey(aliasColumns.Id)))
                        throw new UnsupportedRowset("A table expression lacks a supported independent binding.");
                    if (TryGetTableReferenceAlias(id, out var authoredAlias)
                        && !string.Equals(authoredAlias, source.ExposedName, StringComparison.Ordinal))
                        throw new UnsupportedRowset("The table alias disagrees with its validated binding.");
                }
                foreach (var id in fragment.ColumnReferences)
                {
                    if (wildcardColumns.Contains(id) && !columnReferenceMultiPartByColumnReferenceId.ContainsKey(id)) continue;
                    var column = binding.FindColumnReference(scan.ScriptId, id);
                    if (column is null || !fragment.TableReferences.Contains(column.TableSource.MetaTransformScriptTableReferenceId))
                        throw new UnsupportedRowset("An input column requires a source outside its rowset.");
                }
            }

            string RoleName(string id, Dictionary<ProjectedColumn, string> columns) =>
                binding.FindTableSource(scan.ScriptId, id)?.ExposedName
                ?? "join input (" + string.Join(", ", columns.Keys.Select(k => k.Alias).Distinct(StringComparer.Ordinal)) + ")";
        }

        private static void VerifyReplayable(TransformScriptSqlFragment fragment)
        {
            if (fragment.ContextRequirement is { } requirement) throw new UnsupportedRowset(requirement);
            foreach (var function in fragment.Functions)
                if (!ReplayableFunctions.Contains(function))
                    throw new UnsupportedRowset($"Independent execution of function '{function}' has not been established.");
        }

        private static readonly HashSet<string> ReplayableFunctions = new(StringComparer.OrdinalIgnoreCase)
        {
            "ABS", "AVG", "CEILING", "CONCAT", "CONCAT_WS", "COUNT", "COUNT_BIG", "DENSE_RANK",
            "FLOOR", "HASHBYTES", "ISNULL", "LAG", "LEAD", "LEFT", "LEN", "LOWER", "LTRIM", "MAX",
            "MIN", "NULLIF", "RANK", "REPLACE", "RIGHT", "ROUND", "ROW_NUMBER", "RTRIM", "SIGN",
            "STRING_AGG", "SUBSTRING", "SUM", "TRIM", "UPPER",
        };

        private sealed class UnsupportedRowset(string message) : Exception(message);
        private static string Quote(string value) => "[" + value.Replace("]", "]]", StringComparison.Ordinal) + "]";
        private sealed record ProjectedColumn(string Alias, string Name, string QualifierSql);
        private sealed record ProjectedInput(string Role, string Source, Dictionary<ProjectedColumn, string> Columns)
        {
            public string Sql => "(SELECT " + string.Join(", ", Columns.Select(c =>
                $"{c.Key.QualifierSql}.{Quote(c.Key.Name)} AS {Quote(c.Value)}")) + "\nFROM " + Source + ") AS " + Quote(Role);

            public string KeyValues => string.Join(" + N', ' + ", Columns.Select(c =>
            {
                var value = Quote(Role) + "." + Quote(c.Value);
                var label = (c.Key.Alias + "." + c.Key.Name).Replace("'", "''", StringComparison.Ordinal);
                // SQL Server formats each native value, including binary keys and Unicode text.
                // Only the detail label is serialized. All comparisons retain their original types.
                return $"N'{label}=' + CASE WHEN {value} IS NULL THEN N'<NULL>' ELSE "
                    + $"(SELECT {value} AS [text()] FOR XML PATH(''), BINARY BASE64) END";
            }));
        }

        private static string MatchCounts(ProjectedInput input, ProjectedInput lookup, string predicate) => $"""
            SELECT {input.KeyValues} AS [KeyValues],
                   (SELECT COUNT_BIG(*) FROM {lookup.Sql} WHERE {predicate}) AS [Matches]
            FROM {input.Sql}
            """;
    }
}
