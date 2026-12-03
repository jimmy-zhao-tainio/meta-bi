using MetaTransformScript;
using MetaTransformScript.Sql;
using Bound = MetaTransformBinding;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private enum ReductionOperator { RowNumber, CorrelatedTop, GroupedExtrema }
    private sealed record ReductionEvidence(string Site, string QueryId, string Input, string Population, ReductionOperator Operator, string? WithClauseSql);

    private static void MaterializeReductions(MetaDataQualityModel model, TransformScript script, IEnumerable<ReductionEvidence> sites)
    {
        foreach (var site in sites)
        {
            var reduction = new RowReduction
            {
                Id = $"{script.Id}/{site.Site}", MetaTransformScriptTransformScriptId = script.Id,
                TransformScriptName = script.Name, MetaTransformScriptQuerySpecificationId = site.QueryId,
                InputName = site.Input, PopulationQuerySql = site.Population, WithClauseSql = site.WithClauseSql
            };
            model.RowReductionList.Add(reduction);
            switch (site.Operator)
            {
                case ReductionOperator.RowNumber:
                    model.RankedRowReductionList.Add(new() { Id = reduction.Id, RowReduction = reduction, MetaTransformScriptFunctionCallId = site.Site });
                    break;
                case ReductionOperator.CorrelatedTop:
                    model.CorrelatedTopRowReductionList.Add(new() { Id = reduction.Id, RowReduction = reduction, MetaTransformScriptTopRowFilterId = site.Site });
                    break;
                case ReductionOperator.GroupedExtrema:
                    model.GroupedExtremaReductionList.Add(new() { Id = reduction.Id, RowReduction = reduction, MetaTransformScriptGroupByClauseId = site.Site });
                    break;
            }
            var forced = Candidate(CandidateKinds.ForcedUniqueness, "Shows input groups with more than one eligible row before reduction.");
            model.ForcedUniquenessList.Add(new() { Id = forced.Id, RowReduction = reduction, DataQualityCandidate = forced });
            if (site.Operator != ReductionOperator.GroupedExtrema)
            {
                var tie = Candidate(CandidateKinds.NonDeterministicRowSelection, "Counts keys with more than one possible first row and shows how many rows could win for each key.");
                model.NonDeterministicRowSelectionList.Add(new() { Id = tie.Id, RowReduction = reduction, DataQualityCandidate = tie });
            }
            else
            {
                var conflict = Candidate(CandidateKinds.ConflictingDiscardedValues, "Shows input groups where values supplied to MIN or MAX differ, including a mix of NULL and a value.");
                model.ConflictingDiscardedValuesList.Add(new() { Id = conflict.Id, RowReduction = reduction, DataQualityCandidate = conflict });
            }
            DataQualityCandidate Candidate(string kind, string rationale)
            {
                var id = $"{kind}/{reduction.Id}";
                var candidate = new DataQualityCandidate { Id = id, Name = $"{kind}:{script.Name}:{site.Site}", Rationale = rationale,
                    Status = CandidateStatuses.Discovered, Assumptions = "Evidence describes the input to the reduction. Multiple input rows may be intentional." };
                model.DataQualityCandidateList.Add(candidate);
                return candidate;
            }
        }
    }

    private sealed partial class TransformScriptEvidenceExtractor
    {
        private readonly TransformScriptNavigator navigation;
        private readonly HashSet<string> integerLiterals;
        private readonly HashSet<string> nullLiterals;
        private readonly HashSet<string> collatedExpressions;
        private readonly HashSet<string> namedWindows;

        private void ScanConsumedReductions(IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            var dependencies = scan.CteUses.ToLookup(edge => edge.Owner, edge => edge.Referenced, StringComparer.Ordinal);
            var reachable = new HashSet<string>(StringComparer.Ordinal) { string.Empty };
            var pending = new Queue<string>();
            pending.Enqueue(string.Empty);
            while (pending.TryDequeue(out var owner))
                foreach (var next in dependencies[owner])
                    if (reachable.Add(next)) pending.Enqueue(next);

            foreach (var (owner, query) in scan.ReductionQueries.Values)
                if (reachable.Contains(owner))
                    ScanReductions(query, GetOrderedFromTableReferenceIds(query.Id), definitions, scan);
        }

        private void ScanReductions(QuerySpecification query, IReadOnlyList<string> tables,
            IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            if (navigation.TryGetWhereSearchCondition(query) is { } where)
                FindRankFilter(where, null, definitions, scan);
            foreach (var table in tables) WalkJoin(rowsetTables[table]);
            if (tables.Count != 1) return;
            FindExtrema(query, tables[0], definitions, scan);
            foreach (var column in SelectBodies(query))
                if (navigation.TryGetScalarSubquery(Unwrap(column.Body)) is { } sub &&
                    navigation.TryGetScalarSubqueryQueryExpressionId(sub) is { } nested)
                    FindCorrelatedTop(nested, query, tables[0], definitions, scan);

            void WalkJoin(TableReference table)
            {
                if (navigation.TryGetJoinChildren(table) is not { First: { } left, Second: { } right }) return;
                var kind = navigation.TryGetJoinOperator(table);
                if (navigation.TryGetJoinSearchCondition(table) is { } condition && kind is "Inner" or "LeftOuter" or "RightOuter")
                {
                    // In an outer join a failed ON predicate still preserves the outer input.
                    var allowed = new HashSet<string>(StringComparer.Ordinal);
                    if (kind != "LeftOuter") allowed.Add(left.Id);
                    if (kind != "RightOuter") allowed.Add(right.Id);
                    FindRankFilter(condition, allowed, definitions, scan);
                }
                if (kind is "CrossApply" or "OuterApply" && tables.Count == 1 && tables[0] == table.Id &&
                    navigation.TryGetQueryDerivedTable(right) is { } derived && navigation.TryGetQueryDerivedTableQueryExpressionId(derived) is { } nested)
                    FindCorrelatedTop(nested, query, left.Id, definitions, scan);
                WalkJoin(left);
                WalkJoin(right);
            }
        }

        private void FindRankFilter(BooleanExpression predicate, HashSet<string>? allowed,
            IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            foreach (var term in Conjuncts(predicate))
            {
                var comparison = navigation.TryGetBooleanComparisonExpression(term);
                if (comparison?.ComparisonType != "Equals" ||
                    navigation.TryGetBooleanComparisonExpressionOperands(comparison) is not { First: { } first, Second: { } second }) continue;
                var operand = IsOne(first) ? second : IsOne(second) ? first : null;
                if (operand is null || BoundColumn(operand, scan) is not { } col ||
                    (allowed is not null && !allowed.Contains(col.TableSource.MetaTransformScriptTableReferenceId))) continue;
                var table = rowsetTables.GetValueOrDefault(col.TableSource.MetaTransformScriptTableReferenceId);
                if (table is null || navigation.GetTableReferenceColumnAliases(table).Count != 0) continue;
                string? queryId = null;
                if (col.TableSource.Rowset.DerivationKind == "CommonTableExpression" &&
                    definitions.TryGetValue(col.TableSource.Rowset.Name, out var cte) &&
                    navigation.GetCommonTableExpressionColumnAliases(rowsetCtes[cte.CteId]).Count == 0)
                    queryId = cte.QueryExpressionId;
                else if (navigation.TryGetQueryDerivedTable(table) is { } derived)
                    queryId = navigation.TryGetQueryDerivedTableQueryExpressionId(derived);
                if (queryId is null || navigation.TryGetQuerySpecification(queryId) is not { } producer) continue;
                foreach (var (select, body) in SelectBodies(producer))
                {
                    if (!string.Equals(navigation.TryGetSelectScalarExpressionAlias(select), col.Column.Name, StringComparison.Ordinal) ||
                        navigation.TryGetFunctionCall(Unwrap(body)) is not { } call || !IsFunction(call, "ROW_NUMBER") ||
                        navigation.TryGetFunctionCallOverClause(call) is not { } window ||
                        namedWindows.Contains(window.Id) ||
                        PlainInputTable(producer) is not { } tableId || navigation.TryGetGroupByClause(producer) is not null ||
                        navigation.TryGetTopRowFilter(producer) is not null ||
                        navigation.TryGetOverClauseOrderByClause(window) is not { } order) continue;
                    AddRankedReduction(call, producer, tableId, window, order, definitions, scan);
                }
            }
        }

        private void AddRankedReduction(FunctionCall call, QuerySpecification query, string tableId, OverClause window, OrderByClause order,
            IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            if (scan.Reductions.ContainsKey(call.Id)) return;
            try
            {
                var population = CompileRowsets([tableId], definitions, scan);
                var table = population.Tables[0];
                var roles = new Dictionary<Bound.TableSource, string>();
                foreach (var id in table.TableReferences)
                {
                    if (scan.BindingEvidence!.FindTableSource(scan.ScriptId, id) is not { } bound) continue;
                    var physical = GetPhysicalJoinInput(id, scan);
                    roles[bound] = physical is { Alias: null }
                        ? string.Join(".", physical.IdentifierParts.Select(Quote)) : Quote(bound.ExposedName);
                }

                string? ColumnSql(Bound.ColumnReference? col) =>
                    col is not null && col.Column.Rowset == col.TableSource.Rowset && roles.TryGetValue(col.TableSource, out var qualifier)
                        ? qualifier + "." + Quote(col.Column.Name) : null;

                var keys = new List<(string Name, string Sql)>();
                foreach (var expr in navigation.GetOverClausePartitions(window))
                {
                    var col = BoundColumn(expr, scan);
                    if (col is null || ColumnSql(col) is not { } sql) return;
                    keys.Add((col.Column.Name, sql));
                }
                var sort = Ordering(order, expr => ColumnSql(BoundColumn(expr, scan)));
                if (sort is null) return;
                var filter = "";
                if (navigation.TryGetWhereSearchCondition(query) is { } where &&
                    !TryPredicate(where, scan, ColumnSql, out filter)) return;
                var sharedNames = keys.GroupBy(k => k.Name).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
                var labeledKeys = keys.Select(k => (sharedNames.Contains(k.Name) ? k.Sql : k.Name, k.Sql)).ToArray();
                var inputName = GetPhysicalJoinInput(tableId, scan)?.ObjectName
                    ?? scan.BindingEvidence!.FindTableSource(scan.ScriptId, tableId)?.Rowset.Name
                    ?? "join (" + string.Join(", ", roles.Keys.Select(r => r.ExposedName).Distinct().Order(StringComparer.Ordinal)) + ")";
                AddReduction(ReductionOperator.RowNumber, call.Id, query, inputName, table.Sql, labeledKeys,
                    sort, [], filter, scan, population.WithClauseSql);
            }
            catch (Exception ex) when (ex is UnsupportedRowset or InvalidOperationException)
            {
                // A rowset that needs another execution context cannot supply a measured population.
            }
        }

        private void FindExtrema(QuerySpecification query, string tableId, IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            if (navigation.TryGetGroupByClause(query) is not { } group || navigation.IsGroupByAll(group) ||
                group.GroupByOption is not (null or "" or "None") ||
                navigation.TryGetQueryExpressionOffsetClause(query.QueryExpression.Id) is not null ||
                navigation.TryGetHavingSearchCondition(query) is not null || navigation.TryGetTopRowFilter(query) is not null ||
                CompileReductionInputs([tableId], definitions, scan) is not { } population) return;
            var input = population.Inputs[0];
            if (!TryFilter(query, input, scan, out var filter)) return;
            var keys = new List<string>();
            foreach (var part in navigation.GetGroupingSpecifications(group))
            {
                if (navigation.TryGetExpressionGroupingSpecification(part) is not { } expression ||
                    navigation.TryGetExpressionGroupingSpecificationExpression(expression) is not { } scalar ||
                    Column(scalar, input, scan) is not { } name) return;
                keys.Add(name);
            }
            if (keys.Count == 0) return;
            var values = new List<string>();
            foreach (var element in navigation.GetSelectElements(query))
            {
                if (navigation.TryGetSelectScalarExpression(element) is not { } select ||
                    navigation.TryGetSelectScalarExpressionBody(select) is not { } body) return;
                if (Column(body, input, scan) is { } key && keys.Contains(key)) continue;
                if (navigation.TryGetFunctionCall(body) is not { } fn || !(IsFunction(fn, "MIN") || IsFunction(fn, "MAX")) ||
                    navigation.HasFunctionCallOverClause(fn) || navigation.GetFunctionCallParameters(fn) is not [var arg] ||
                    Column(arg, input, scan) is not { } name) return;
                values.Add(name);
            }
            if (values.Count > 0)
                AddReduction(ReductionOperator.GroupedExtrema, group.Id, query, input.ObjectName, input.SourceSql, keys.Select(k => (k, Ref(input, k))).ToArray(),
                    null, values.Distinct().Select(v => Ref(input, v)).ToArray(), filter, scan, population.WithClauseSql);
        }

        private void FindCorrelatedTop(string nested, QuerySpecification parent, string driverId, IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            if (navigation.TryGetQuerySpecification(nested) is not { } inner || navigation.TryGetTopRowFilter(inner) is not { } top ||
                navigation.IsTopRowFilterWithTies(top) || top.Percent == "true" || top.WithApproximate == "true" ||
                navigation.TryGetTopRowFilterExpression(top) is not { } limit || !IsOne(limit) ||
                PlainInputTable(inner) is not { } innerId || navigation.TryGetGroupByClause(inner) is not null ||
                navigation.TryGetWhereSearchCondition(inner) is not { } where ||
                CompileReductionInputs([innerId, driverId], definitions, scan) is not { } population) return;
            var input = population.Inputs[0];
            var driver = population.Inputs[1];
            if (!TryFilter(parent, driver, scan, out var outerFilter)) return;
            var keys = new List<string>();
            var correlations = new List<string>();
            var filters = new List<string>();
            var driverAlias = input.Alias.Equals("dq_keys", StringComparison.OrdinalIgnoreCase) ? "dq_driver" : "dq_keys";
            foreach (var term in Conjuncts(where))
            {
                var eq = navigation.TryGetBooleanComparisonExpression(term);
                if (eq?.ComparisonType == "Equals" && navigation.TryGetBooleanComparisonExpressionOperands(eq) is { First: { } l, Second: { } r })
                {
                    if (Link(l, r) || Link(r, l)) continue;
                }
                if (!TryPredicate(term, input, scan, out var sql)) return;
                filters.Add(sql);
            }
            if (keys.Count == 0) return;
            var order = navigation.TryGetQueryExpressionOrderByClause(nested);
            var sort = order is null ? "(SELECT NULL)" : Ordering(order, expr => Column(expr, input, scan) is { } name ? Ref(input, name) : null);
            if (sort is null) return;
            // Partition by the driving value. SQL equality can match several distinct inner
            // values to one driver (for example integer 1 against varchar '01' and '1').
            var driverProjection = keys.Select((name, i) => $"{Ref(driver, name)} AS [d{i}]");
            var drivers = $"SELECT DISTINCT {string.Join(", ", driverProjection)} FROM {driver.SourceSql}" +
                (outerFilter.Length == 0 ? "" : " WHERE " + outerFilter);
            var source = $"{input.SourceSql} JOIN ({drivers}) AS [{driverAlias}] ON {string.Join(" AND ", correlations)}";
            var drivingKeys = keys.Select((name, i) => (name, $"[{driverAlias}].[d{i}]")).ToArray();
            AddReduction(ReductionOperator.CorrelatedTop, top.Id, inner, input.ObjectName, source, drivingKeys, sort, [],
                string.Join(" AND ", filters.Select(f => "(" + f + ")")), scan, population.WithClauseSql);

            bool Link(ScalarExpression local, ScalarExpression outer)
            {
                if (Column(local, input, scan) is not { } key || Column(outer, driver, scan) is not { } other ||
                    string.Equals(input.Alias, driver.Alias, StringComparison.OrdinalIgnoreCase)) return false;
                var index = keys.IndexOf(other);
                if (index < 0) { index = keys.Count; keys.Add(other); }
                correlations.Add($"{Ref(input, key)} = [{driverAlias}].[d{index}]");
                return true;
            }
        }

        private static void AddReduction(ReductionOperator operation, string site, QuerySpecification query, string inputName, string source,
            IReadOnlyList<(string Name, string Sql)> keys, string? order, IReadOnlyList<string> values,
            string filter, ScriptScanResult scan, string? withClauseSql)
        {
            if (scan.Reductions.ContainsKey(site)) return;
            var columns = keys.Select((k, i) => $"{k.Sql} AS [k{i}]").ToList();
            var group = string.Join(", ", keys.Select((_, i) => $"p.[k{i}]"));
            var keyDisplay = keys.Count == 0 ? "N'(all rows)'" : string.Join(" + N', ' + ", keys.Select((k, i) => DisplayKey(k.Name, $"p.[k{i}]")));
            if (order is not null)
            {
                var partition = keys.Count == 0 ? "" : $"PARTITION BY {string.Join(", ", keys.Select(k => k.Sql))} ";
                columns.Add($"RANK() OVER ({partition}ORDER BY {order}) AS [place]");
            }
            columns.AddRange(values.Select((v, i) => $"{v} AS [v{i}]"));
            var rows = $"SELECT {string.Join(", ", columns)} FROM {source}" + (filter.Length == 0 ? "" : " WHERE " + filter);
            var winners = order is null ? "CAST(NULL AS bigint)" : "COALESCE(SUM(CONVERT(bigint, CASE WHEN p.[place] = 1 THEN 1 ELSE 0 END)), CONVERT(bigint, 0))";
            var disagree = string.Join(" OR ", values.Select((_, i) => $"(MIN(p.[v{i}]) <> MAX(p.[v{i}]) OR (COUNT_BIG(p.[v{i}]) > 0 AND COUNT_BIG(p.[v{i}]) < COUNT_BIG(*)))"));
            var conflicts = values.Count == 0 ? "CAST(NULL AS bigint)" : $"CASE WHEN {disagree} THEN COUNT_BIG(*) ELSE CONVERT(bigint, 0) END";
            var grouping = keys.Count == 0 ? "" : " GROUP BY " + group;
            var sql = $"SELECT {keyDisplay} AS KeyValues, COUNT_BIG(*) AS InputRows, {winners} AS FirstPlaceRows, {conflicts} AS ConflictingRows FROM ({rows}) AS p{grouping}";
            scan.Reductions.Add(site, new(site, query.Id, inputName, sql, operation, withClauseSql));
        }

        private string? PlainInputTable(QuerySpecification query)
        {
            if (navigation.HasDistinctRowFilter(query) || navigation.TryGetHavingSearchCondition(query) is not null ||
                navigation.TryGetQueryExpressionOffsetClause(query.QueryExpression.Id) is not null) return null;
            return GetOrderedFromTableReferenceIds(query.Id) is [var table] ? table : null;
        }

        private sealed record ReductionInput(string ObjectName, string Alias, string SourceSql, Bound.TableSource BoundSource);
        private sealed record ReductionInputs(ReductionInput[] Inputs, string? WithClauseSql);

        private ReductionInputs? CompileReductionInputs(IReadOnlyList<string> tables, IReadOnlyDictionary<string, CteDefinition> definitions, ScriptScanResult scan)
        {
            var inputs = new ReductionInput[tables.Count];
            try
            {
                var sources = CompileRowsets(tables, definitions, scan);
                for (var i = 0; i < tables.Count; i++)
                {
                    if (scan.BindingEvidence!.FindTableSource(scan.ScriptId, tables[i]) is not { } bound) return null;
                    var physical = GetPhysicalJoinInput(tables[i], scan);
                    var alias = physical is null ? bound.ExposedName : physical.Alias ?? physical.IdentifierParts[^1];
                    inputs[i] = new(physical?.ObjectName ?? bound.Rowset.Name, alias, sources.Tables[i].Sql, bound);
                }
                return new(inputs, sources.WithClauseSql);
            }
            catch (Exception ex) when (ex is UnsupportedRowset or InvalidOperationException)
            {
                return null;
            }
        }

        private bool TryFilter(QuerySpecification query, ReductionInput input, ScriptScanResult scan, out string filter)
        {
            filter = "";
            return navigation.TryGetWhereSearchCondition(query) is not { } where || TryPredicate(where, input, scan, out filter);
        }

        private bool TryPredicate(BooleanExpression term, ReductionInput input, ScriptScanResult scan, out string sql) =>
            TryPredicate(term, scan, bound => bound is not null && bound.TableSource == input.BoundSource && bound.Column.Rowset == bound.TableSource.Rowset
                ? Ref(input, bound.Column.Name) : null, out sql);

        private bool TryPredicate(BooleanExpression term, ScriptScanResult scan, Func<Bound.ColumnReference?, string?> columnSql, out string sql)
        {
            sql = "";
            try
            {
                var fragment = fragments.Write(term, col =>
                {
                    var bound = scan.BindingEvidence!.FindColumnReference(scan.ScriptId, col.Id);
                    return columnSql(bound) ?? throw new UnsupportedRowset("Predicate references another input.");
                });
                if (fragment.ContextRequirement is not null || fragment.TableReferences.Count != 0) return false;
                sql = fragment.Sql;
                return true;
            }
            catch (Exception ex) when (ex is UnsupportedRowset or InvalidOperationException) { return false; }
        }

        private IEnumerable<BooleanExpression> Conjuncts(BooleanExpression term)
        {
            if (TryGetParenthesizedBooleanExpressionId(term.Id, out var inner))
                return Conjuncts(rowsetConditions[inner]);
            if (booleanBinaryByBooleanExpressionId.TryGetValue(term.Id, out var binary) && binary.BinaryExpressionType == "And")
                return Conjuncts(booleanBinaryFirstByOwnerId[binary.Id].BooleanExpression)
                    .Concat(Conjuncts(booleanBinarySecondByOwnerId[binary.Id].BooleanExpression));
            return [term];
        }

        private IEnumerable<(SelectScalarExpression Select, ScalarExpression Body)> SelectBodies(QuerySpecification query)
        {
            foreach (var el in navigation.GetSelectElements(query))
                if (navigation.TryGetSelectScalarExpression(el) is { } select && navigation.TryGetSelectScalarExpressionBody(select) is { } body)
                    yield return (select, body);
        }

        private ScalarExpression Unwrap(ScalarExpression expression)
        {
            while (!collatedExpressions.Contains(expression.Id) && navigation.TryGetParenthesisExpression(expression) is { } paren &&
                navigation.TryGetParenthesisExpressionOperand(paren) is { } inner) expression = inner;
            return expression;
        }

        private Literal? ReductionLiteral(ScalarExpression expr) => primaryExpressionByScalarExpressionId.TryGetValue(Unwrap(expr).Id, out var primary)
            ? literalByPrimaryExpressionId.GetValueOrDefault(primary.Id) : null;

        private bool IsOne(ScalarExpression expr) => ReductionLiteral(expr) is { Value: "1" } literal && integerLiterals.Contains(literal.Id);

        private bool IsFunction(FunctionCall call, string name) => !functionCallTargetByFunctionCallId.ContainsKey(call.Id) &&
            string.Equals(navigation.TryGetFunctionCallName(call), name, StringComparison.OrdinalIgnoreCase);

        private Bound.ColumnReference? BoundColumn(ScalarExpression expr, ScriptScanResult scan)
        {
            expr = Unwrap(expr);
            return !collatedExpressions.Contains(expr.Id) && navigation.TryGetDirectColumnReference(expr) is { } column
                ? scan.BindingEvidence!.FindColumnReference(scan.ScriptId, column.Id) : null;
        }

        private string? Column(ScalarExpression expr, ReductionInput input, ScriptScanResult scan) =>
            BoundColumn(expr, scan) is { } bound && bound.TableSource == input.BoundSource && bound.Column.Rowset == bound.TableSource.Rowset ? bound.Column.Name : null;

        private string? Ordering(OrderByClause order, Func<ScalarExpression, string?> columnSql)
        {
            var terms = new List<string>();
            foreach (var item in navigation.GetOrderByElements(order))
            {
                if (navigation.TryGetExpressionWithSortOrderExpression(item) is not { } expr) return null;
                // A fresh GUID chooses among rows still tied on the preceding terms.
                // Counting those contenders is repeatable even when the transform's choice is random.
                if (navigation.TryGetFunctionCall(Unwrap(expr)) is { } call && IsFunction(call, "NEWID") &&
                    navigation.GetFunctionCallParameters(call).Count == 0 && !navigation.HasFunctionCallOverClause(call))
                    return terms.Count == 0 ? "(SELECT NULL)" : string.Join(", ", terms);
                var term = columnSql(expr) ?? (ConstantNullOrder(expr) ? "(SELECT NULL)" : null);
                if (term is null) return null;
                terms.Add(term + (item.SortOrder == "Descending" ? " DESC" : " ASC"));
            }
            return terms.Count == 0 ? null : string.Join(", ", terms);
        }

        private bool ConstantNullOrder(ScalarExpression expr) =>
            navigation.TryGetScalarSubquery(Unwrap(expr)) is { } sub && navigation.TryGetScalarSubqueryQueryExpressionId(sub) is { } id &&
            navigation.TryGetQuerySpecification(id) is { } query && navigation.TryGetFromClause(query) is null &&
            SelectBodies(query).ToArray() is [var projection] && ReductionLiteral(projection.Body) is { } lit && nullLiterals.Contains(lit.Id);

        private static string Ref(ReductionInput input, string name) => Quote(input.Alias) + "." + Quote(name);
    }
}
