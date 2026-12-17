using MetaDataQuality;
using MetaTransformScript;
using MetaTransformScript.Sql;
using Bound = MetaTransformBinding;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private static IReadOnlyList<ExtractedScriptEvidence> ExtractWorkspaceEvidence(
        MetaTransformScriptModel transformModel,
        TransformScriptNavigator navigation,
        IReadOnlySet<string>? includedTransformScriptIds,
        Bound.MetaTransformBindingModel? bindingModel)
    {
        var extractor = new TransformScriptEvidenceExtractor(navigation, new TransformScriptSqlFragmentWriter(transformModel));
        var bindingEvidence = bindingModel is null ? null : new BindingEvidence(bindingModel);
        return transformModel.TransformScriptList
            .Where(script => includedTransformScriptIds is null || includedTransformScriptIds.Contains(script.Id))
            .OrderBy(static item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Select(script => new ExtractedScriptEvidence
            {
                TransformScript = script,
                Scan = extractor.ScanScript(script, bindingEvidence),
            })
            .ToArray();
    }

    private sealed partial class TransformScriptEvidenceExtractor
    {
        private static readonly IReadOnlyDictionary<string, CteDefinition> NoCtes =
            System.Collections.Frozen.FrozenDictionary<string, CteDefinition>.Empty;
        private readonly TransformScriptNavigator navigation;
        private readonly TransformScriptSqlFragmentWriter fragments;

        public TransformScriptEvidenceExtractor(TransformScriptNavigator navigation, TransformScriptSqlFragmentWriter fragments)
        {
            this.navigation = navigation;
            this.fragments = fragments;
        }

        public ScriptScanResult ScanScript(TransformScript script, BindingEvidence? bindingEvidence)
        {
            if (navigation.TryGetStatementWithCtes(script) is not { } statementWithCtes)
            {
                return new ScriptScanResult(script.Id, bindingEvidence);
            }

            var result = new ScriptScanResult(script.Id, bindingEvidence)
            {
                DeclaredCtes = navigation.GetCommonTableExpressions(statementWithCtes),
                HasXmlNamespaces = navigation.HasXmlNamespaces(statementWithCtes),
            };
            var cteDefinitionsByName = BuildCteDefinitionsByName(result.DeclaredCtes);

            if (navigation.TryGetSelectStatement(script) is { } select &&
                navigation.TryGetSelectStatementQueryExpressionId(select) is { } selectQueryId)
            {
                ScanQueryExpression(
                    selectQueryId,
                    QueryScope.Main(),
                    cteDefinitionsByName,
                    result,
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal));
            }
            else if (navigation.TryGetInsertStatementQueryExpressionId(script) is { } insertQueryExpressionId)
            {
                ScanQueryExpression(
                    insertQueryExpressionId,
                    QueryScope.Main().WithPathSegment("InsertSource"),
                    cteDefinitionsByName,
                    result,
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal));
            }
            else if (navigation.TryGetUpdateStatementFromClause(script) is { } updateFrom)
            {
                ScanFromClause(
                    $"{statementWithCtes.Id}.UpdateFrom",
                    updateFrom,
                    QueryScope.Main().WithPathSegment("UpdateFrom"),
                    cteDefinitionsByName,
                    result);
            }
            else if (navigation.TryGetDeleteStatementFromClause(script) is { } deleteFrom)
            {
                ScanFromClause(
                    $"{statementWithCtes.Id}.DeleteFrom",
                    deleteFrom,
                    QueryScope.Main().WithPathSegment("DeleteFrom"),
                    cteDefinitionsByName,
                    result);
            }
            else if (navigation.TryGetMergeStatementSourceTableReference(script) is { } mergeSource)
            {
                ScanTableReference(
                    $"{statementWithCtes.Id}.MergeSource",
                    null,
                    mergeSource.Id,
                    QueryScope.Main().WithPathSegment("MergeSource"),
                    cteDefinitionsByName,
                    result,
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal));
            }

            foreach (var cteDefinition in cteDefinitionsByName.Values
                         .OrderBy(static item => item.Name, StringComparer.OrdinalIgnoreCase))
            {
                ScanQueryExpression(
                    cteDefinition.QueryExpressionId,
                    QueryScope.ForCte(cteDefinition.CteId, cteDefinition.Name),
                    cteDefinitionsByName,
                    result,
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal));
            }

            if (bindingEvidence is not null)
                ScanConsumedReductions(cteDefinitionsByName, result);
            return result;
        }

        private IReadOnlyDictionary<string, CteDefinition> BuildCteDefinitionsByName(IReadOnlyList<CommonTableExpression> declarations)
        {
            var map = new Dictionary<string, CteDefinition>(StringComparer.OrdinalIgnoreCase);
            foreach (var declaration in declarations)
            {
                var name = navigation.TryGetCommonTableExpressionName(declaration);
                if (!string.IsNullOrWhiteSpace(name) &&
                    navigation.TryGetCommonTableExpressionQueryExpressionId(declaration) is { } queryId)
                {
                    map.TryAdd(name, new CteDefinition(declaration, name, queryId));
                }
            }

            return map;
        }

        private IReadOnlyList<TableReference> FromTables(QuerySpecification query) =>
            navigation.TryGetFromClause(query) is { } from ? navigation.GetTableReferences(from) : [];

        private static QueryScope WithDerivedScope(QueryScope scope, string aliasName)
        {
            return scope.WithPathSegment(
                string.IsNullOrWhiteSpace(aliasName)
                    ? "DerivedQuery"
                    : $"DerivedQuery:{aliasName}");
        }

        private void ScanQueryExpression(
            string queryExpressionId,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            ScriptScanResult result,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedQuerySpecificationIds,
            HashSet<string> visitedTableReferenceIds,
            bool consumesProjection = true)
        {
            if (string.IsNullOrWhiteSpace(queryExpressionId) || !visitedQueryExpressionIds.Add(queryExpressionId))
                return;

            if (navigation.TryGetQuerySpecification(queryExpressionId) is { } query)
                ScanQuerySpecification(queryExpressionId, query, scope, cteDefinitionsByName, result,
                    visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds, consumesProjection);

            if (navigation.TryGetBinaryQueryExpression(queryExpressionId) is { } binary)
            {
                // EXISTS ignores output values, but INTERSECT and EXCEPT use them to determine membership.
                var needsValues = consumesProjection || binary.BinaryQueryExpressionType is "Intersect" or "Except";
                var (first, second) = navigation.GetBinaryQueryOperands(binary);
                if (first is not null)
                    ScanQueryExpression(first.Id, scope, cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds, needsValues);
                if (second is not null)
                    ScanQueryExpression(second.Id, scope, cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds, needsValues);
            }

            if (navigation.TryGetQueryParenthesisExpression(queryExpressionId) is { } wrapper &&
                navigation.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper) is { } innerQueryId)
                ScanQueryExpression(innerQueryId, scope.WithPathSegment("QueryParenthesis"), cteDefinitionsByName, result,
                    visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds, consumesProjection);
        }

        private void ScanQuerySpecification(
            string queryExpressionId,
            QuerySpecification querySpecification,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            ScriptScanResult result,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedQuerySpecificationIds,
            HashSet<string> visitedTableReferenceIds,
            bool consumesProjection)
        {
            if (!visitedQuerySpecificationIds.Add(querySpecification.Id))
            {
                return;
            }

            if (result.BindingEvidence is not null)
                result.ReductionQueries.TryAdd(querySpecification.Id, (scope.CteId, querySpecification, consumesProjection));
            foreach (var table in FromTables(querySpecification))
            {
                ScanTableReference(
                    queryExpressionId,
                    querySpecification,
                    table.Id,
                    scope.WithPathSegment("From"),
                    cteDefinitionsByName,
                    result,
                    visitedQueryExpressionIds,
                    visitedQuerySpecificationIds,
                    visitedTableReferenceIds);
            }

            if (consumesProjection)
            {
                foreach (var (_, body) in SelectBodies(querySpecification))
                    ScanScalarExpression(body, scope.WithPathSegment("Select"), cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                        new(StringComparer.Ordinal), new(StringComparer.Ordinal));
            }

            ScanFilter(navigation.TryGetWhereSearchCondition(querySpecification), "Where");
            ScanFilter(navigation.TryGetHavingSearchCondition(querySpecification), "Having");

            void ScanFilter(BooleanExpression? condition, string path)
            {
                if (condition is null) return;
                ScanBooleanExpression(condition, scope.WithPathSegment(path), cteDefinitionsByName, result,
                    visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                    new(StringComparer.Ordinal), new(StringComparer.Ordinal), new(StringComparer.Ordinal));
            }
        }

        private void ScanScalarExpression(
            ScalarExpression expression,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            ScriptScanResult result,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedQuerySpecificationIds,
            HashSet<string> visitedTableReferenceIds,
            HashSet<string> visitedScalarExpressionIds,
            HashSet<string> visitedScalarFunctionScriptIds)
        {
            if (string.IsNullOrWhiteSpace(expression.Id) || !visitedScalarExpressionIds.Add(expression.Id))
                return;

            void Scan(ScalarExpression? child, QueryScope childScope)
            {
                if (child is not null)
                    ScanScalarExpression(child, childScope, cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                        visitedScalarExpressionIds, visitedScalarFunctionScriptIds);
            }

            if (navigation.TryGetUnaryExpression(expression) is { } unary)
                Scan(navigation.TryGetUnaryExpressionOperand(unary), scope.WithPathSegment("UnaryExpression"));
            else if (navigation.TryGetBinaryExpression(expression) is { } binary &&
                     navigation.TryGetBinaryExpressionOperands(binary) is { } operands)
            {
                Scan(operands.First, scope.WithPathSegment("BinaryLeft"));
                Scan(operands.Second, scope.WithPathSegment("BinaryRight"));
            }
            else if (navigation.TryGetParenthesisExpressionOperand(expression) is { } inner)
                Scan(inner, scope.WithPathSegment("ParenthesizedExpression"));
            else if (navigation.TryGetScalarSubquery(expression) is { } subquery &&
                     navigation.TryGetScalarSubqueryQueryExpressionId(subquery) is { } queryId)
            {
                ScanQueryExpression(queryId, scope.WithPathSegment("ScalarSubquery"), cteDefinitionsByName, result,
                    visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds);
            }
            else if (navigation.TryGetCoalesceExpression(expression) is { } coalesce)
            {
                foreach (var alternative in navigation.GetCoalesceExpressions(coalesce))
                    Scan(alternative, scope.WithPathSegment("CoalesceExpression"));
            }
            else if (navigation.TryGetIntrinsicArguments(expression) is { } arguments)
            {
                foreach (var argument in arguments)
                    Scan(argument, scope.WithPathSegment("FunctionArgument"));
            }
            else if (navigation.TryGetConditional(expression) is { } choice)
            {
                var iif = choice.Kind == ConditionalKind.IIf;
                var root = scope.WithPathSegment(iif ? "IIF" : "CaseExpression");
                var branches = choice.Kind switch
                {
                    ConditionalKind.SimpleCase => root.WithPathSegment("SimpleCase"),
                    ConditionalKind.SearchedCase => root.WithPathSegment("SearchedCase"),
                    _ => root
                };
                if (choice.Input is { } input)
                    Scan(input, branches.WithPathSegment("Input"));
                foreach (var branch in choice.Branches)
                {
                    if (branch.Predicate is { } predicate)
                        ScanBooleanExpression(predicate, branches.WithPathSegment(iif ? "Predicate" : "When"),
                            cteDefinitionsByName, result, visitedQueryExpressionIds, visitedQuerySpecificationIds,
                            visitedTableReferenceIds, new(StringComparer.Ordinal),
                            visitedScalarExpressionIds, visitedScalarFunctionScriptIds);
                    if (branch.Match is { } match)
                        Scan(match, branches.WithPathSegment("When"));
                    Scan(branch.Result, branches.WithPathSegment("Then"));
                }
                Scan(choice.ElseExpression, root.WithPathSegment("Else"));
            }
            else if (navigation.TryGetFunctionCall(expression) is { } function)
            {
                foreach (var argument in navigation.GetFunctionCallParameters(function))
                    Scan(argument, scope.WithPathSegment("FunctionArgument"));

                if (navigation.TryResolveScalarFunction(function) is { } scalarFunction &&
                    visitedScalarFunctionScriptIds.Add(scalarFunction.TransformScript.Id))
                {
                    // The arguments belong to the caller. The function body cannot see the caller's CTEs.
                    var bodyScope = scope.WithPathSegment($"ScalarFunction:{scalarFunction.TransformScript.Name}");
                    ScanScalarExpression(scalarFunction.ScalarExpression, bodyScope, NoCtes, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                        visitedScalarExpressionIds, visitedScalarFunctionScriptIds);
                }
            }
        }

        private void ScanBooleanExpression(
            BooleanExpression expression,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            ScriptScanResult result,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedQuerySpecificationIds,
            HashSet<string> visitedTableReferenceIds,
            HashSet<string> visitedBooleanExpressionIds,
            HashSet<string> visitedScalarExpressionIds,
            HashSet<string> visitedScalarFunctionScriptIds)
        {
            if (string.IsNullOrWhiteSpace(expression.Id) || !visitedBooleanExpressionIds.Add(expression.Id))
                return;

            void Scan(ScalarExpression? operand, string path)
            {
                if (operand is not null)
                    ScanScalarExpression(operand, scope.WithPathSegment(path), cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                        visitedScalarExpressionIds, visitedScalarFunctionScriptIds);
            }

            // The nested query owns its comparisons. Never collect them as keys of the outer join.
            void ScanSubquery(ScalarSubquery? subquery, string path, bool consumesProjection = true)
            {
                if (subquery is not null && navigation.TryGetScalarSubqueryQueryExpressionId(subquery) is { } queryId)
                    ScanQueryExpression(queryId, scope.WithPathSegment(path), cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds, consumesProjection);
            }

            // Evidence records the authored path, including predicates under OR and NOT.
            void ScanPredicate(BooleanExpression? child, string path)
            {
                if (child is not null)
                    ScanBooleanExpression(child, scope.WithPathSegment(path), cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                        visitedBooleanExpressionIds, visitedScalarExpressionIds, visitedScalarFunctionScriptIds);
            }

            if (navigation.TryGetPredicateGroup(expression) is { } group)
            {
                ScanPredicate(group.First, group.Kind switch
                {
                    PredicateGroupKind.Parentheses => "BooleanParenthesis",
                    PredicateGroupKind.Not => "BooleanNot",
                    _ => "BooleanLeft"
                });
                if (group.IsBinary) ScanPredicate(group.Second, "BooleanRight");
            }
            else if (navigation.TryGetComparisonOperands(expression) is { } operands)
            {
                Scan(operands.First, "ComparisonLeft");
                Scan(operands.Second, "ComparisonRight");
                Scan(operands.Third, "ComparisonThird");
            }
            else if (navigation.TryGetBooleanIsNullExpression(expression) is { } isNull)
                Scan(navigation.TryGetBooleanIsNullExpressionOperand(isNull), "IsNullExpression");
            else if (navigation.TryGetFullTextPredicate(expression) is { } fullText)
                Scan(navigation.TryGetFullTextPredicateValueExpression(fullText), "FullTextPredicate");
            else if (navigation.TryGetExistsPredicate(expression) is { } exists)
                ScanSubquery(navigation.TryGetExistsPredicateSubquery(exists), nameof(ExistsPredicate), consumesProjection: false);
            else if (navigation.TryGetInPredicate(expression) is { } membership)
            {
                Scan(navigation.TryGetInPredicateExpression(membership), "InExpression");
                foreach (var value in navigation.GetInPredicateValues(membership))
                    Scan(value, "InValue");
                ScanSubquery(navigation.TryGetInPredicateSubquery(membership), nameof(InPredicate));
            }
            else if (navigation.TryGetSubqueryComparisonPredicate(expression) is { } quantified)
            {
                Scan(navigation.TryGetSubqueryComparisonPredicateExpression(quantified), "ComparisonLeft");
                ScanSubquery(navigation.TryGetSubqueryComparisonPredicateSubquery(quantified), nameof(SubqueryComparisonPredicate));
            }
        }

        private void ScanFromClause(
            string queryExpressionId,
            FromClause fromClause,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            ScriptScanResult result)
        {
            foreach (var table in navigation.GetTableReferences(fromClause))
            {
                ScanTableReference(
                    queryExpressionId,
                    null,
                    table.Id,
                    scope,
                    cteDefinitionsByName,
                    result,
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal));
            }
        }

        private void ScanTableReference(
            string queryExpressionId,
            QuerySpecification? query,
            string tableReferenceId,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            ScriptScanResult result,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedQuerySpecificationIds,
            HashSet<string> visitedTableReferenceIds)
        {
            if (string.IsNullOrWhiteSpace(tableReferenceId) || !visitedTableReferenceIds.Add(tableReferenceId))
            {
                return;
            }

            if (result.BindingEvidence?.FindTableSource(result.ScriptId, tableReferenceId)?.Rowset is { DerivationKind: "CommonTableExpression" } cteRowset &&
                cteDefinitionsByName.TryGetValue(cteRowset.Name, out var referenced))
                result.CteUses.Add((scope.CteId, referenced.CteId));

            if (navigation.TryGetTableReference(tableReferenceId) is not { } table) return;
            if (navigation.TryGetJoinParenthesisInnerJoinReference(table) is { } inner)
            {
                ScanTableReference(
                    queryExpressionId,
                    query,
                    inner.Id,
                    scope.WithPathSegment("JoinParenthesis"),
                    cteDefinitionsByName,
                    result,
                    visitedQueryExpressionIds,
                    visitedQuerySpecificationIds,
                    visitedTableReferenceIds);
                return;
            }

            if (navigation.TryGetJoin(table) is { } join)
            {
                var firstTableReferenceId = join.First.Id;
                var secondTableReferenceId = join.Second.Id;

                if (join.Qualified is { } qualifiedJoin)
                {
                    var searchConditionBooleanExpressionId = join.SearchCondition?.Id ?? string.Empty;
                    if (join.SearchCondition is { } condition)
                    {
                        ScanBooleanExpression(condition, scope.WithPathSegment("JoinPredicate"), cteDefinitionsByName,
                            result, visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                            new(StringComparer.Ordinal), new(StringComparer.Ordinal), new(StringComparer.Ordinal));
                    }

                    var baseTables = new List<BaseTableEvidence>();
                    ResolveJoinInputBaseTables(
                        join.First,
                        scope.WithPathSegment("JoinFirstInput"),
                        cteDefinitionsByName,
                        baseTables);
                    ResolveJoinInputBaseTables(
                        join.Second,
                        scope.WithPathSegment("JoinSecondInput"),
                        cteDefinitionsByName,
                        baseTables);

                    var equalityPredicates = CollectEqualityPredicates(join.SearchCondition);
                    var unsupportedReason = TryResolvePhysicalComparison(join, result, equalityPredicates, out var physicalPredicates);
                    RowsetJoinComparison? rowset = null;
                    if (unsupportedReason is not null && result.BindingEvidence is not null)
                        rowset = CompileRowsetJoin(join, cteDefinitionsByName, result, ref unsupportedReason);
                    var filters = unsupportedReason is null
                        ? CollectQueryFilterPredicates(query, join, result)
                        : new QueryFilterEvidence([], false);

                    result.AddJoinLocation(new JoinLocationEvidence
                    {
                        QueryExpressionId = queryExpressionId,
                        QuerySpecificationId = query?.Id ?? queryExpressionId,
                        JoinTableReferenceId = join.Reference.Id,
                        QualifiedJoinId = qualifiedJoin.Id,
                        QualifiedJoinType = qualifiedJoin.QualifiedJoinType ?? string.Empty,
                        SearchConditionBooleanExpressionId = searchConditionBooleanExpressionId,
                        EqualityPredicates = physicalPredicates ?? equalityPredicates,
                        Rowset = rowset,
                        UnsupportedReason = rowset is null ? unsupportedReason : null,
                        FirstTableReferenceId = firstTableReferenceId,
                        SecondTableReferenceId = secondTableReferenceId,
                        ScopePath = scope.Path,
                        CteId = scope.CteId,
                        CteName = scope.CteName,
                        BaseTables = baseTables,
                        FilterPredicates = filters.Predicates,
                        HasCompleteFilterEvidence = filters.IsComplete,
                    });
                }

                ScanTableReference(
                    queryExpressionId,
                    query,
                    firstTableReferenceId,
                    scope.WithPathSegment("JoinFirst"),
                    cteDefinitionsByName,
                    result,
                    visitedQueryExpressionIds,
                    visitedQuerySpecificationIds,
                    visitedTableReferenceIds);
                ScanTableReference(
                    queryExpressionId,
                    query,
                    secondTableReferenceId,
                    scope.WithPathSegment("JoinSecond"),
                    cteDefinitionsByName,
                    result,
                    visitedQueryExpressionIds,
                    visitedQuerySpecificationIds,
                    visitedTableReferenceIds);

                return;
            }

            if (TryGetDerivedQueryExpression(table, out var derivedQueryExpressionId, out var aliasName))
            {
                ScanQueryExpression(
                    derivedQueryExpressionId,
                    WithDerivedScope(scope, aliasName),
                    cteDefinitionsByName,
                    result,
                    visitedQueryExpressionIds,
                    visitedQuerySpecificationIds,
                    visitedTableReferenceIds);
            }
        }

        private bool TryGetTableReferenceAlias(string tableReferenceId, out string aliasName)
        {
            aliasName = navigation.TryGetTableReference(tableReferenceId) is { } table
                ? navigation.TryGetTableAlias(table) ?? string.Empty
                : string.Empty;
            return !string.IsNullOrWhiteSpace(aliasName);
        }

        private void ResolveJoinInputBaseTables(
            TableReference input,
            QueryScope inputScope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            List<BaseTableEvidence> results)
        {
            // Each join input owns its evidence. Expand a shared query once per input.
            var visitedTables = new HashSet<string>(StringComparer.Ordinal);
            var visitedQueries = new HashSet<string>(StringComparer.Ordinal);
            VisitTable(input, inputScope, 0);

            void VisitTable(TableReference table, QueryScope scope, int depth)
            {
                if (!visitedTables.Add(table.Id)) return;

                if (navigation.TryGetJoinParenthesisInnerJoinReference(table) is { } inner)
                {
                    VisitTable(inner, scope.WithPathSegment("JoinParenthesis"), depth + 1);
                    return;
                }

                if (navigation.TryGetJoin(table) is { } join)
                {
                    VisitTable(join.First, scope.WithPathSegment("JoinFirst"), depth + 1);
                    VisitTable(join.Second, scope.WithPathSegment("JoinSecond"), depth + 1);
                    return;
                }

                if (TryGetDerivedQueryExpression(table, out var queryId, out var alias))
                {
                    VisitQuery(queryId, WithDerivedScope(scope, alias), depth + 1);
                    return;
                }

                if (navigation.TryGetNamedTableReference(table) is not { } named ||
                    navigation.TryGetNamedTableSchemaObjectName(named) is not { } schemaObject ||
                    !navigation.TryGetNamedTableNameParts(named, out var parts) || parts.Length == 0)
                    return;

                if (parts is [var name] && cteDefinitionsByName.TryGetValue(name, out var cte))
                {
                    var cteScope = scope.WithPathSegment($"RefCTE:{cte.Name}").WithCte(cte.CteId, cte.Name);
                    VisitQuery(cte.QueryExpressionId, cteScope, depth + 1);
                    return;
                }

                results.Add(new BaseTableEvidence
                {
                    JoinInputTableReferenceId = input.Id,
                    BaseTableReferenceId = table.Id,
                    BaseNamedTableReferenceId = named.Id,
                    BaseSchemaObjectNameId = schemaObject.Id,
                    BaseObjectName = FormatObjectName(parts),
                    ResolutionDepth = depth,
                    ResolutionPath = scope.Path,
                    ResolvedInCteId = scope.CteId,
                    ResolvedInCteName = scope.CteName,
                });
            }

            void VisitQuery(string queryId, QueryScope scope, int depth)
            {
                if (!visitedQueries.Add(queryId)) return;

                if (navigation.TryGetQuerySpecification(queryId) is { } query)
                {
                    foreach (var table in FromTables(query))
                        VisitTable(table, scope.WithPathSegment("From"), depth + 1);
                }
                else if (navigation.TryGetBinaryQueryExpression(queryId) is { } binary)
                {
                    var (first, second) = navigation.GetBinaryQueryOperands(binary);
                    if (first is not null) VisitQuery(first.Id, scope.WithPathSegment("BinaryFirst"), depth + 1);
                    if (second is not null) VisitQuery(second.Id, scope.WithPathSegment("BinarySecond"), depth + 1);
                }
                else if (navigation.TryGetQueryParenthesisExpression(queryId) is { } wrapper &&
                         navigation.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper) is { } inner)
                    VisitQuery(inner, scope.WithPathSegment("QueryParenthesis"), depth + 1);
            }
        }

        private static string FormatObjectName(IEnumerable<string> parts) =>
            string.Join(".", parts.Select(CorpusInferenceNormalization.FormatIdentifierPart));

        private string ResolveScalarExpressionDisplay(ScalarExpression expression)
        {
            var visited = new HashSet<string>(StringComparer.Ordinal);
            return Display(expression);

            string Display(ScalarExpression current)
            {
                if (string.IsNullOrWhiteSpace(current.Id) || !visited.Add(current.Id))
                    return current.Id;

                if (navigation.TryGetUnaryExpression(current) is { } unary &&
                    navigation.TryGetUnaryExpressionOperand(unary) is { } operand)
                {
                    var inner = Display(operand);
                    if (!string.IsNullOrWhiteSpace(inner))
                        return string.IsNullOrWhiteSpace(unary.UnaryExpressionType)
                            ? inner
                            : $"{unary.UnaryExpressionType} {inner}";
                }

                if (navigation.TryGetBinaryExpression(current) is { } binary &&
                    navigation.TryGetBinaryExpressionOperands(binary) is { First: { } first, Second: { } second })
                {
                    var left = Display(first);
                    var right = Display(second);
                    if (!string.IsNullOrWhiteSpace(left) && !string.IsNullOrWhiteSpace(right))
                        return $"{left} {binary.BinaryExpressionType} {right}".Trim();
                }

                if (navigation.TryGetLiteral(current) is { } literal && TryFormatFilterLiteral(literal, out var display))
                    return display;

                if (navigation.TryGetDirectColumnReference(current) is { } column &&
                    navigation.TryGetColumnNameParts(column, out var parts) && parts.Length > 0)
                    return TransformScriptSqlIdentifier.FormatParts(parts);

                if (navigation.TryGetParenthesisExpressionOperand(current) is { } parenthesized)
                {
                    var inner = Display(parenthesized);
                    if (!string.IsNullOrWhiteSpace(inner))
                        return $"({inner})";
                }

                return current.Id;
            }
        }

        private bool TryGetDerivedQueryExpression(TableReference table, out string queryExpressionId, out string aliasName)
        {
            queryExpressionId = aliasName = string.Empty;
            if (navigation.TryGetQueryDerivedTable(table) is not { } derived)
                return false;

            aliasName = navigation.TryGetTableAlias(table) ?? string.Empty;
            queryExpressionId = navigation.TryGetQueryDerivedTableQueryExpressionId(derived) ?? string.Empty;
            return !string.IsNullOrWhiteSpace(queryExpressionId);
        }

        private List<EqualityPredicateEvidence> CollectEqualityPredicates(BooleanExpression? condition)
        {
            var result = new List<EqualityPredicateEvidence>();
            var visited = new HashSet<string>(StringComparer.Ordinal);
            if (condition is not null) Collect(condition);
            return result;

            void Collect(BooleanExpression predicate)
            {
                if (!visited.Add(predicate.Id)) return;

                if (navigation.TryGetBooleanComparisonExpression(predicate) is { } comparison)
                {
                    if (string.Equals(comparison.ComparisonType, "Equals", StringComparison.OrdinalIgnoreCase) &&
                        navigation.TryGetBooleanComparisonExpressionOperands(comparison) is { First: { } first, Second: { } second })
                    {
                        result.Add(new EqualityPredicateEvidence
                        {
                            BooleanComparisonExpressionId = comparison.Id,
                            FirstExpression = first,
                            SecondExpression = second,
                            FirstExpressionDisplay = ResolveScalarExpressionDisplay(first),
                            SecondExpressionDisplay = ResolveScalarExpressionDisplay(second),
                        });
                    }

                    return;
                }

                if (navigation.TryGetPredicateGroup(predicate) is { } group)
                {
                    if (group.First is { } left) Collect(left);
                    if (group.Second is { } right) Collect(right);
                }
            }
        }
    }

    private sealed class ScriptScanResult(string scriptId, BindingEvidence? bindingEvidence)
    {
        public string ScriptId { get; } = scriptId;
        public IReadOnlyList<CommonTableExpression> DeclaredCtes { get; init; } = [];
        public bool HasXmlNamespaces { get; init; }

        public BindingEvidence? BindingEvidence { get; } = bindingEvidence;
        public Dictionary<string, (string Owner, QuerySpecification Query, bool ConsumesProjection)> ReductionQueries { get; } = new(StringComparer.Ordinal);
        public HashSet<(string Owner, string Referenced)> CteUses { get; } = new();
        public Dictionary<string, ReductionEvidence> Reductions { get; } = new(StringComparer.Ordinal);

        private readonly Dictionary<string, JoinLocationEvidence> joinEvidenceByQualifiedJoinId =
            new(StringComparer.Ordinal);

        public IReadOnlyCollection<JoinLocationEvidence> JoinLocations => joinEvidenceByQualifiedJoinId.Values;

        public void AddJoinLocation(JoinLocationEvidence evidence)
        {
            if (!string.IsNullOrWhiteSpace(evidence.QualifiedJoinId))
                joinEvidenceByQualifiedJoinId.TryAdd(evidence.QualifiedJoinId, evidence);
        }
    }

    private sealed class ExtractedScriptEvidence
    {
        public TransformScript TransformScript { get; init; } = null!;

        public ScriptScanResult Scan { get; init; } = null!;
    }

    private sealed class JoinLocationEvidence
    {
        public RowsetJoinComparison? Rowset { get; init; }
        public bool IsPhysicalComparison => Rowset is null && UnsupportedReason is null;
        public string QueryExpressionId { get; init; } = string.Empty;

        public string QuerySpecificationId { get; init; } = string.Empty;

        public string JoinTableReferenceId { get; init; } = string.Empty;

        public string QualifiedJoinId { get; init; } = string.Empty;

        public string QualifiedJoinType { get; init; } = string.Empty;

        public string SearchConditionBooleanExpressionId { get; init; } = string.Empty;

        public IReadOnlyList<EqualityPredicateEvidence> EqualityPredicates { get; init; } = [];

        public string? UnsupportedReason { get; init; }

        public bool HasReplayableComparison => IsPhysicalComparison || Rowset is not null;

        public string FirstTableReferenceId { get; init; } = string.Empty;

        public string SecondTableReferenceId { get; init; } = string.Empty;

        public string ScopePath { get; init; } = string.Empty;

        public string CteId { get; init; } = string.Empty;

        public string CteName { get; init; } = string.Empty;

        public IReadOnlyList<BaseTableEvidence> BaseTables { get; init; } = [];

        public IReadOnlyList<FilterPredicateEvidence> FilterPredicates { get; init; } = [];

        public bool HasCompleteFilterEvidence { get; init; }
    }

    private sealed class BaseTableEvidence
    {
        public string JoinInputTableReferenceId { get; init; } = string.Empty;

        public string BaseTableReferenceId { get; init; } = string.Empty;

        public string BaseNamedTableReferenceId { get; init; } = string.Empty;

        public string BaseSchemaObjectNameId { get; init; } = string.Empty;

        public string BaseObjectName { get; init; } = string.Empty;

        public int ResolutionDepth { get; init; }

        public string ResolutionPath { get; init; } = string.Empty;

        public string ResolvedInCteId { get; init; } = string.Empty;

        public string ResolvedInCteName { get; init; } = string.Empty;
    }

    private sealed record EqualityPredicateEvidence
    {
        public string BooleanComparisonExpressionId { get; init; } = string.Empty;

        public required ScalarExpression FirstExpression { get; init; }

        public required ScalarExpression SecondExpression { get; init; }

        public string FirstExpressionDisplay { get; init; } = string.Empty;

        public string SecondExpressionDisplay { get; init; } = string.Empty;

        public string FirstJoinInputColumnName { get; init; } = string.Empty;

        public string SecondJoinInputColumnName { get; init; } = string.Empty;

        public string FirstJoinInputObjectName { get; init; } = string.Empty;

        public string SecondJoinInputObjectName { get; init; } = string.Empty;

        public IReadOnlyList<string> FirstJoinInputObjectIdentifierParts { get; init; } = [];

        public IReadOnlyList<string> SecondJoinInputObjectIdentifierParts { get; init; } = [];
    }

    private sealed class FilterPredicateEvidence
    {
        public string BaseObjectName { get; init; } = string.Empty;

        public string PredicateSignature { get; init; } = string.Empty;

        public string PredicateDisplay { get; init; } = string.Empty;
    }

    private sealed record CteDefinition(CommonTableExpression Declaration, string Name, string QueryExpressionId)
    {
        public string CteId => Declaration.Id;
    }

    private readonly record struct QueryScope(
        string Path,
        string CteId,
        string CteName)
    {
        public static QueryScope Main() => new("MainQuery", string.Empty, string.Empty);

        public static QueryScope ForCte(string cteId, string cteName)
        {
            var label = string.IsNullOrWhiteSpace(cteName)
                ? $"CTE:{cteId}"
                : $"CTE:{cteName}";
            return new QueryScope(label, cteId, cteName);
        }

        public QueryScope WithPathSegment(string segment)
        {
            var trimmed = segment?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return this;
            }

            return string.IsNullOrWhiteSpace(Path)
                ? this with { Path = trimmed }
                : this with { Path = $"{Path} > {trimmed}" };
        }

        public QueryScope WithCte(string cteId, string cteName) =>
            this with
            {
                CteId = cteId ?? string.Empty,
                CteName = cteName ?? string.Empty,
            };
    }
}
