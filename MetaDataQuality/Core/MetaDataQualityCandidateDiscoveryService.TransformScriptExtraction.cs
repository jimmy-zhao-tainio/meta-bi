using MetaDataQuality;
using MetaTransformScript;
using Bound = MetaTransformBinding;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private static IReadOnlyList<ExtractedScriptEvidence> ExtractWorkspaceEvidence(
        MetaTransformScriptModel transformModel,
        IReadOnlySet<string>? includedTransformScriptIds,
        Bound.MetaTransformBindingModel? bindingModel)
    {
        var extractor = new TransformScriptEvidenceExtractor(transformModel);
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
        private readonly HashSet<string> sampledNamedTableIds;
        private readonly HashSet<string> hintedTableAliasIds;
        private readonly Dictionary<string, Identifier> identifierById;
        private readonly Dictionary<string, ScriptObjectScalarFunction> scalarFunctionByQualifiedName;
        private readonly Dictionary<string, ScriptObjectScalarFunction> scalarFunctionByUnqualifiedName;

        private readonly Dictionary<string, TableReferenceWithAlias> tableReferenceWithAliasByTableReferenceId;
        private readonly Dictionary<string, NamedTableReferenceSchemaObjectLink> namedTableSchemaObjectByNamedTableId;
        private readonly Dictionary<string, SchemaObjectName> schemaObjectById;
        private readonly Dictionary<string, MultiPartIdentifier> multiPartIdentifierById;
        private readonly Dictionary<string, List<MultiPartIdentifierIdentifiersItem>> multiPartIdentifierItemsByMultiPartId;
        private readonly Dictionary<string, PrimaryExpression> primaryExpressionByScalarExpressionId;
        private readonly Dictionary<string, ColumnReferenceExpression> columnReferenceByPrimaryExpressionId;
        private readonly Dictionary<string, ColumnReferenceExpressionMultiPartIdentifierLink> columnReferenceMultiPartByColumnReferenceId;
        private readonly Dictionary<string, IdentifierOrValueExpression> identifierOrValueByPrimaryExpressionId;
        private readonly Dictionary<string, IdentifierOrValueExpressionIdentifierLink> identifierOrValueIdentifierByOwnerId;
        private readonly Dictionary<string, Literal> literalByPrimaryExpressionId;
        private readonly Dictionary<string, StringLiteral> stringLiteralByLiteralId;
        private readonly Dictionary<string, FunctionCallCallTargetLink> functionCallTargetByFunctionCallId;
        private readonly Dictionary<string, MultiPartIdentifierCallTarget> multiPartCallTargetByCallTargetId;
        private readonly Dictionary<string, MultiPartIdentifierCallTargetMultiPartIdentifierLink> multiPartCallTargetIdentifierByOwnerId;

        public TransformScriptEvidenceExtractor(MetaTransformScriptModel model)
        {
            navigation = new TransformScriptNavigator(model);
            integerLiterals = model.IntegerLiteralList.Select(row => row.Literal.Id).ToHashSet(StringComparer.Ordinal);
            nullLiterals = model.NullLiteralList.Select(row => row.Literal.Id).ToHashSet(StringComparer.Ordinal);
            fragments = new(model);
            rowsetConditions = model.BooleanExpressionList.ToDictionary(row => row.Id, StringComparer.Ordinal);
            wildcardColumns = model.ColumnReferenceExpressionList.Where(row => row.ColumnType == "Wildcard")
                .Select(row => row.Id).ToHashSet(StringComparer.Ordinal);
            sampledNamedTableIds = model.NamedTableReferenceTableSampleClauseLinkList
                .Select(link => link.NamedTableReference.Id).ToHashSet(StringComparer.Ordinal);
            hintedTableAliasIds = model.TableReferenceWithAliasTableHintsItemList
                .Select(item => item.TableReferenceWithAlias.Id).ToHashSet(StringComparer.Ordinal);
            identifierById = ToFirstMap(model.IdentifierList, static item => item.Id);
            scalarFunctionByQualifiedName = model.ScriptObjectScalarFunctionList
                .Where(static item => !string.IsNullOrWhiteSpace(item.TransformScript.Name))
                .GroupBy(static item => NormalizeSqlIdentifierName(item.TransformScript.Name), StringComparer.OrdinalIgnoreCase)
                .Where(static group => !string.IsNullOrWhiteSpace(group.Key) && group.Count() == 1)
                .ToDictionary(static group => group.Key, static group => group.First(), StringComparer.OrdinalIgnoreCase);
            scalarFunctionByUnqualifiedName = model.ScriptObjectScalarFunctionList
                .Where(static item => !string.IsNullOrWhiteSpace(item.TransformScript.Name))
                .GroupBy(static item => NormalizeSqlIdentifierLeafName(item.TransformScript.Name), StringComparer.OrdinalIgnoreCase)
                .Where(static group => !string.IsNullOrWhiteSpace(group.Key) && group.Count() == 1)
                .ToDictionary(static group => group.Key, static group => group.First(), StringComparer.OrdinalIgnoreCase);

            tableReferenceWithAliasByTableReferenceId = ToFirstMap(model.TableReferenceWithAliasList, static item => item.TableReference.Id);
            namedTableSchemaObjectByNamedTableId = ToFirstMap(model.NamedTableReferenceSchemaObjectLinkList, static item => item.NamedTableReference.Id);
            schemaObjectById = ToFirstMap(model.SchemaObjectNameList, static item => item.Id);
            multiPartIdentifierById = ToFirstMap(model.MultiPartIdentifierList, static item => item.Id);
            multiPartIdentifierItemsByMultiPartId = GroupByKey(model.MultiPartIdentifierIdentifiersItemList, static item => item.MultiPartIdentifier.Id);
            primaryExpressionByScalarExpressionId = ToFirstMap(model.PrimaryExpressionList, static item => item.ScalarExpression.Id);
            columnReferenceByPrimaryExpressionId = ToFirstMap(model.ColumnReferenceExpressionList, static item => item.PrimaryExpression.Id);
            columnReferenceMultiPartByColumnReferenceId = ToFirstMap(model.ColumnReferenceExpressionMultiPartIdentifierLinkList, static item => item.ColumnReferenceExpression.Id);
            identifierOrValueByPrimaryExpressionId = ToFirstMap(model.IdentifierOrValueExpressionList, static item => item.Id);
            identifierOrValueIdentifierByOwnerId = ToFirstMap(model.IdentifierOrValueExpressionIdentifierLinkList, static item => item.IdentifierOrValueExpression.Id);
            literalByPrimaryExpressionId = ToFirstMap(model.LiteralList, static item => item.ValueExpression.PrimaryExpression.Id);
            stringLiteralByLiteralId = ToFirstMap(model.StringLiteralList, static item => item.Literal.Id);
            functionCallTargetByFunctionCallId = ToFirstMap(model.FunctionCallCallTargetLinkList, static item => item.FunctionCall.Id);
            multiPartCallTargetByCallTargetId = ToFirstMap(model.MultiPartIdentifierCallTargetList, static item => item.CallTarget.Id);
            multiPartCallTargetIdentifierByOwnerId = ToFirstMap(model.MultiPartIdentifierCallTargetMultiPartIdentifierLinkList, static item => item.MultiPartIdentifierCallTarget.Id);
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

            if (navigation.TryGetWhereSearchCondition(querySpecification) is { } condition)
            {
                ScanBooleanExpression(condition, scope.WithPathSegment("Where"), cteDefinitionsByName, result,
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

                if (TryResolveKnownScalarFunction(function, out var scalarFunction) &&
                    visitedScalarFunctionScriptIds.Add(scalarFunction.TransformScript.Id))
                    Scan(scalarFunction.ScalarExpression, scope.WithPathSegment($"ScalarFunction:{scalarFunction.TransformScript.Name}"));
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

            if (navigation.TryGetBooleanComparisonExpression(expression) is { } comparison &&
                navigation.TryGetBooleanComparisonExpressionOperands(comparison) is { } operands)
            {
                Scan(operands.First, "ComparisonLeft");
                Scan(operands.Second, "ComparisonRight");
            }
            else if (navigation.TryGetBooleanIsNullExpression(expression) is { } isNull)
                Scan(navigation.TryGetBooleanIsNullExpressionOperand(isNull), "IsNullExpression");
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
            else
            {
                foreach (var (child, path) in PredicateChildren(expression))
                    ScanBooleanExpression(child, scope.WithPathSegment(path), cteDefinitionsByName, result,
                        visitedQueryExpressionIds, visitedQuerySpecificationIds, visitedTableReferenceIds,
                        visitedBooleanExpressionIds, visitedScalarExpressionIds, visitedScalarFunctionScriptIds);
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
                        firstTableReferenceId,
                        scope.WithPathSegment("JoinFirstInput"),
                        cteDefinitionsByName,
                        baseTables);
                    ResolveJoinInputBaseTables(
                        secondTableReferenceId,
                        scope.WithPathSegment("JoinSecondInput"),
                        cteDefinitionsByName,
                        baseTables);

                    var equalityPredicates = CollectEqualityPredicates(join.SearchCondition);
                    var unsupportedReason = TryResolvePhysicalComparison(
                        firstTableReferenceId,
                        secondTableReferenceId,
                        searchConditionBooleanExpressionId,
                        result,
                        equalityPredicates,
                        out var physicalPredicates);
                    RowsetJoinComparison? rowset = null;
                    if (unsupportedReason is not null && result.BindingEvidence is not null)
                        rowset = CompileRowsetJoin(firstTableReferenceId, secondTableReferenceId,
                            searchConditionBooleanExpressionId, cteDefinitionsByName, result, ref unsupportedReason);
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
                        EqualityPredicateCount = equalityPredicates.Count,
                        EqualityPredicates = physicalPredicates ?? equalityPredicates,
                        Rowset = rowset,
                        UnsupportedReason = rowset is null ? unsupportedReason : null,
                        FirstTableReferenceId = firstTableReferenceId,
                        SecondTableReferenceId = secondTableReferenceId,
                        ContainsEqualityPredicate = equalityPredicates.Count > 0,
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

            if (TryGetDerivedQueryExpression(tableReferenceId, out var derivedQueryExpressionId, out var aliasName))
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
            string joinInputTableReferenceId,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            List<BaseTableEvidence> baseTables)
        {
            if (string.IsNullOrWhiteSpace(joinInputTableReferenceId))
            {
                return;
            }

            ResolveBaseTables(
                joinInputTableReferenceId,
                joinInputTableReferenceId,
                scope,
                cteDefinitionsByName,
                baseTables,
                new HashSet<string>(StringComparer.Ordinal),
                new HashSet<string>(StringComparer.Ordinal),
                new HashSet<string>(StringComparer.Ordinal),
                depth: 0);
        }

        private void ResolveJoinChildBaseTables(
            string childTableReferenceId,
            string joinInputTableReferenceId,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            List<BaseTableEvidence> results,
            HashSet<string> visitedTableReferenceIds,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedCteIds,
            int depth)
        {
            if (string.IsNullOrWhiteSpace(childTableReferenceId))
            {
                return;
            }

            ResolveBaseTables(
                childTableReferenceId,
                joinInputTableReferenceId,
                scope,
                cteDefinitionsByName,
                results,
                visitedTableReferenceIds,
                visitedQueryExpressionIds,
                visitedCteIds,
                depth);
        }

        private void ResolveBaseTables(
            string tableReferenceId,
            string joinInputTableReferenceId,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            List<BaseTableEvidence> results,
            HashSet<string> visitedTableReferenceIds,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedCteIds,
            int depth)
        {
            if (string.IsNullOrWhiteSpace(tableReferenceId) || !visitedTableReferenceIds.Add(tableReferenceId))
            {
                return;
            }

            if (navigation.TryGetTableReference(tableReferenceId) is not { } table) return;
            if (navigation.TryGetJoinParenthesisInnerJoinReference(table) is { } inner)
            {
                ResolveBaseTables(
                    inner.Id,
                    joinInputTableReferenceId,
                    scope.WithPathSegment("JoinParenthesis"),
                    cteDefinitionsByName,
                    results,
                    visitedTableReferenceIds,
                    visitedQueryExpressionIds,
                    visitedCteIds,
                    depth + 1);
                return;
            }

            if (navigation.TryGetJoin(table) is { } join)
            {
                ResolveJoinChildBaseTables(
                    join.First.Id,
                    joinInputTableReferenceId,
                    scope.WithPathSegment("JoinFirst"),
                    cteDefinitionsByName,
                    results,
                    visitedTableReferenceIds,
                    visitedQueryExpressionIds,
                    visitedCteIds,
                    depth + 1);

                ResolveJoinChildBaseTables(
                    join.Second.Id,
                    joinInputTableReferenceId,
                    scope.WithPathSegment("JoinSecond"),
                    cteDefinitionsByName,
                    results,
                    visitedTableReferenceIds,
                    visitedQueryExpressionIds,
                    visitedCteIds,
                    depth + 1);

                return;
            }

            if (TryResolveNamedTableReference(
                    tableReferenceId,
                    out var namedTableReferenceId,
                    out var schemaObjectNameId,
                    out var objectName,
                    out var objectBaseName,
                    out var objectPartCount,
                    out var objectIdentifierParts))
            {
                if (objectPartCount == 1
                    && cteDefinitionsByName.TryGetValue(objectBaseName, out var cteDefinition)
                    && !string.IsNullOrWhiteSpace(cteDefinition.QueryExpressionId)
                    && visitedCteIds.Add(cteDefinition.CteId))
                {
                    ResolveBaseTablesFromQueryExpression(
                        cteDefinition.QueryExpressionId,
                        joinInputTableReferenceId,
                        scope.WithPathSegment($"RefCTE:{cteDefinition.Name}").WithCte(cteDefinition.CteId, cteDefinition.Name),
                        cteDefinitionsByName,
                        results,
                        visitedTableReferenceIds,
                        visitedQueryExpressionIds,
                        visitedCteIds,
                        depth + 1);
                    return;
                }

                results.Add(new BaseTableEvidence
                {
                    JoinInputTableReferenceId = joinInputTableReferenceId,
                    BaseTableReferenceId = tableReferenceId,
                    BaseNamedTableReferenceId = namedTableReferenceId,
                    BaseSchemaObjectNameId = schemaObjectNameId,
                    BaseObjectName = objectName,
                    BaseObjectIdentifierParts = objectIdentifierParts,
                    ReferenceName = TryGetTableReferenceAlias(tableReferenceId, out var referenceName)
                        ? referenceName
                        : objectBaseName,
                    ResolutionDepth = depth,
                    ResolutionPath = scope.Path,
                    ResolvedInCteId = scope.CteId,
                    ResolvedInCteName = scope.CteName,
                });
                return;
            }

            if (TryGetDerivedQueryExpression(tableReferenceId, out var derivedQueryExpressionId, out var aliasName))
            {
                ResolveBaseTablesFromQueryExpression(
                    derivedQueryExpressionId,
                    joinInputTableReferenceId,
                    WithDerivedScope(scope, aliasName),
                    cteDefinitionsByName,
                    results,
                    visitedTableReferenceIds,
                    visitedQueryExpressionIds,
                    visitedCteIds,
                    depth + 1);
            }
        }

        private void ResolveBaseTablesFromQueryExpression(
            string queryExpressionId,
            string joinInputTableReferenceId,
            QueryScope scope,
            IReadOnlyDictionary<string, CteDefinition> cteDefinitionsByName,
            List<BaseTableEvidence> results,
            HashSet<string> visitedTableReferenceIds,
            HashSet<string> visitedQueryExpressionIds,
            HashSet<string> visitedCteIds,
            int depth)
        {
            if (string.IsNullOrWhiteSpace(queryExpressionId) || !visitedQueryExpressionIds.Add(queryExpressionId))
            {
                return;
            }

            if (navigation.TryGetQuerySpecification(queryExpressionId) is { } querySpecification)
            {
                foreach (var table in FromTables(querySpecification))
                {
                    ResolveBaseTables(
                        table.Id,
                        joinInputTableReferenceId,
                        scope.WithPathSegment("From"),
                        cteDefinitionsByName,
                        results,
                        visitedTableReferenceIds,
                        visitedQueryExpressionIds,
                        visitedCteIds,
                        depth + 1);
                }
            }

            if (navigation.TryGetBinaryQueryExpression(queryExpressionId) is { } binary)
            {
                var (first, second) = navigation.GetBinaryQueryOperands(binary);
                if (first is not null) ResolveChild(first.Id, "BinaryFirst");
                if (second is not null) ResolveChild(second.Id, "BinarySecond");
            }

            if (navigation.TryGetQueryParenthesisExpression(queryExpressionId) is { } wrapper &&
                navigation.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper) is { } innerQueryId)
                ResolveChild(innerQueryId, "QueryParenthesis");

            void ResolveChild(string childId, string segment) =>
                ResolveBaseTablesFromQueryExpression(childId, joinInputTableReferenceId, scope.WithPathSegment(segment),
                    cteDefinitionsByName, results, visitedTableReferenceIds, visitedQueryExpressionIds, visitedCteIds, depth + 1);
        }

        private bool TryResolveNamedTableReference(
            string tableReferenceId,
            out string namedTableReferenceId,
            out string schemaObjectNameId,
            out string objectName,
            out string objectBaseName,
            out int objectPartCount,
            out string[] objectIdentifierParts)
        {
            namedTableReferenceId = string.Empty;
            schemaObjectNameId = string.Empty;
            objectName = string.Empty;
            objectBaseName = string.Empty;
            objectPartCount = 0;
            objectIdentifierParts = [];

            if (navigation.TryGetTableReference(tableReferenceId) is not { } table ||
                navigation.TryGetNamedTableReference(table) is not { } namedTable)
            {
                return false;
            }

            if (!namedTableSchemaObjectByNamedTableId.TryGetValue(namedTable.Id, out var schemaObjectLink))
            {
                return false;
            }

            if (!ResolveSchemaObjectName(
                    schemaObjectLink.SchemaObjectName.Id,
                    out objectName,
                    out objectBaseName,
                    out objectPartCount,
                    out objectIdentifierParts))
            {
                return false;
            }

            namedTableReferenceId = namedTable.Id;
            schemaObjectNameId = schemaObjectLink.SchemaObjectName.Id;
            return true;
        }

        private bool ResolveSchemaObjectName(
            string schemaObjectNameId,
            out string fullName,
            out string baseName,
            out int partCount,
            out string[] identifierParts)
        {
            fullName = string.Empty;
            baseName = string.Empty;
            partCount = 0;
            identifierParts = [];

            if (!schemaObjectById.TryGetValue(schemaObjectNameId, out var schemaObject))
            {
                return false;
            }

            if (!multiPartIdentifierById.TryGetValue(schemaObject.MultiPartIdentifier.Id, out var multiPartIdentifier))
            {
                return false;
            }

            if (!TryGetMultiPartIdentifierValues(multiPartIdentifier.Id, out var parts))
            {
                return false;
            }
            if (parts.Length == 0)
            {
                return false;
            }

            fullName = FormatObjectName(parts);
            baseName = parts[^1];
            partCount = parts.Length;
            identifierParts = parts;
            return true;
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

                if (primaryExpressionByScalarExpressionId.TryGetValue(current.Id, out var primary) &&
                    TryResolvePrimaryExpressionDisplay(primary.Id, out var primaryDisplay))
                    return primaryDisplay;

                if (navigation.TryGetParenthesisExpressionOperand(current) is { } parenthesized)
                {
                    var inner = Display(parenthesized);
                    if (!string.IsNullOrWhiteSpace(inner))
                        return $"({inner})";
                }

                return current.Id;
            }
        }

        private bool TryResolvePrimaryExpressionDisplay(
            string primaryExpressionId,
            out string display)
        {
            display = string.Empty;
            if (literalByPrimaryExpressionId.TryGetValue(primaryExpressionId, out var literal)
                && TryFormatFilterLiteral(literal, out display))
            {
                return true;
            }

            if (columnReferenceByPrimaryExpressionId.TryGetValue(primaryExpressionId, out var columnReference)
                && columnReferenceMultiPartByColumnReferenceId.TryGetValue(columnReference.Id, out var multiPartLink))
            {
                var columnName = ResolveMultiPartIdentifierDisplay(multiPartLink.MultiPartIdentifier.Id);
                if (!string.IsNullOrWhiteSpace(columnName))
                {
                    display = columnName;
                    return true;
                }
            }

            if (identifierOrValueByPrimaryExpressionId.TryGetValue(primaryExpressionId, out var identifierOrValue))
            {
                if (identifierOrValueIdentifierByOwnerId.TryGetValue(identifierOrValue.Id, out var identifierLink)
                    && identifierById.TryGetValue(identifierLink.Identifier.Id, out var identifier)
                    && !string.IsNullOrWhiteSpace(identifier.Value))
                {
                    display = identifier.Value;
                    return true;
                }

                if (!string.IsNullOrWhiteSpace(identifierOrValue.Value))
                {
                    display = identifierOrValue.Value;
                    return true;
                }
            }

            return false;
        }

        private string ResolveMultiPartIdentifierDisplay(string multiPartIdentifierId)
        {
            if (string.IsNullOrWhiteSpace(multiPartIdentifierId))
            {
                return string.Empty;
            }

            if (!TryGetMultiPartIdentifierValues(multiPartIdentifierId, out var parts))
            {
                return string.Empty;
            }
            return parts.Length == 0
                ? string.Empty
                : TransformScriptSqlIdentifier.FormatParts(parts);
        }

        private bool TryGetMultiPartIdentifierValues(
            string multiPartIdentifierId,
            out string[] parts)
        {
            parts = [];
            if (!multiPartIdentifierById.TryGetValue(multiPartIdentifierId, out var identifier)
                || !multiPartIdentifierItemsByMultiPartId.TryGetValue(multiPartIdentifierId, out var items)
                || !int.TryParse(identifier.Count, out var count)
                || count != items.Count)
            {
                return false;
            }

            var values = new string[count];
            foreach (var item in items)
            {
                if (!int.TryParse(item.Ordinal, out var ordinal) || ordinal < 0 || ordinal >= count
                    || values[ordinal] is not null
                    || !identifierById.TryGetValue(item.Identifier.Id, out var part)
                    || part.Value is not { Length: > 0 } value)
                {
                    return false;
                }

                values[ordinal] = value;
            }

            parts = values;
            return true;
        }

        private bool TryResolveKnownScalarFunction(
            FunctionCall functionCall,
            out ScriptObjectScalarFunction scalarFunction)
        {
            scalarFunction = null!;
            var name = navigation.TryGetFunctionCallName(functionCall);
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var nameParts = GetFunctionCallCallTargetParts(functionCall).Concat([name]).ToArray();
            var qualifiedName = NormalizeSqlIdentifierPath(nameParts);
            if (!string.IsNullOrWhiteSpace(qualifiedName) &&
                scalarFunctionByQualifiedName.TryGetValue(qualifiedName, out var qualifiedFunction))
            {
                scalarFunction = qualifiedFunction;
                return true;
            }

            var unqualifiedName = NormalizeSqlIdentifierPart(name);
            if (!string.IsNullOrWhiteSpace(unqualifiedName) &&
                scalarFunctionByUnqualifiedName.TryGetValue(unqualifiedName, out var unqualifiedFunction))
            {
                scalarFunction = unqualifiedFunction;
                return true;
            }

            return false;
        }

        private IReadOnlyList<string> GetFunctionCallCallTargetParts(FunctionCall functionCall)
        {
            if (!functionCallTargetByFunctionCallId.TryGetValue(functionCall.Id, out var callTargetLink) ||
                !multiPartCallTargetByCallTargetId.TryGetValue(callTargetLink.CallTarget.Id, out var multiPartCallTarget) ||
                !multiPartCallTargetIdentifierByOwnerId.TryGetValue(multiPartCallTarget.Id, out var multiPartIdentifierLink) ||
                !TryGetMultiPartIdentifierValues(multiPartIdentifierLink.MultiPartIdentifier.Id, out var parts))
            {
                return [];
            }

            return parts;
        }

        private static string NormalizeSqlIdentifierName(string name)
        {
            return NormalizeSqlIdentifierPath(SplitSqlIdentifierName(name));
        }

        private static string NormalizeSqlIdentifierLeafName(string name)
        {
            var parts = SplitSqlIdentifierName(name);
            return parts.Length == 0
                ? string.Empty
                : NormalizeSqlIdentifierPart(parts[^1]);
        }

        private static string[] SplitSqlIdentifierName(string name)
        {
            return TransformScriptSqlIdentifier.TryParseParts(name, out var parts)
                ? parts
                    .Select(NormalizeSqlIdentifierPart)
                    .Where(static part => !string.IsNullOrWhiteSpace(part))
                    .ToArray()
                : [];
        }

        private static string NormalizeSqlIdentifierPath(IEnumerable<string> parts)
        {
            return TransformScriptSqlIdentifier.FormatParts(
                parts
                    .Select(NormalizeSqlIdentifierPart)
                    .Where(static part => !string.IsNullOrWhiteSpace(part)));
        }

        private static string NormalizeSqlIdentifierPart(string part)
        {
            var trimmed = part.Trim();
            if (trimmed.Length >= 2)
            {
                if ((trimmed[0] == '[' && trimmed[^1] == ']') ||
                    (trimmed[0] == '"' && trimmed[^1] == '"'))
                {
                    trimmed = trimmed[1..^1];
                }
            }

            return trimmed;
        }

        private bool TryGetDerivedQueryExpression(string tableReferenceId, out string queryExpressionId, out string aliasName)
        {
            queryExpressionId = aliasName = string.Empty;
            if (navigation.TryGetTableReference(tableReferenceId) is not { } table ||
                navigation.TryGetQueryDerivedTable(table) is not { } derived)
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
                            FirstExpressionId = first.Id,
                            SecondExpressionId = second.Id,
                            FirstExpressionDisplay = ResolveScalarExpressionDisplay(first),
                            SecondExpressionDisplay = ResolveScalarExpressionDisplay(second),
                        });
                    }

                    return;
                }

                foreach (var (child, _) in PredicateChildren(predicate))
                    Collect(child);
            }
        }

        // Evidence records the authored path, including predicates under OR and NOT.
        private IEnumerable<(BooleanExpression Child, string Path)> PredicateChildren(BooleanExpression expression)
        {
            if (navigation.TryGetBooleanBinaryExpression(expression) is { } binary &&
                navigation.TryGetBooleanBinaryExpressionChildren(binary) is { } children)
            {
                if (children.First is { } left) yield return (left, "BooleanLeft");
                if (children.Second is { } right) yield return (right, "BooleanRight");
            }
            else if (navigation.TryGetBooleanParenthesisExpression(expression) is { } wrapper &&
                     navigation.TryGetBooleanParenthesisExpressionOperand(wrapper) is { } inner)
                yield return (inner, "BooleanParenthesis");
            else if (navigation.TryGetBooleanNotExpression(expression) is { } negation &&
                     navigation.TryGetBooleanNotExpressionOperand(negation) is { } operand)
                yield return (operand, "BooleanNot");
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

        public int QualifiedJoinCount { get; private set; }

        public int QualifiedJoinWithEqualityCount { get; private set; }

        public int OuterJoinCount { get; private set; }

        public bool HasOuterJoin => OuterJoinCount > 0;

        public IReadOnlyList<JoinLocationEvidence> JoinLocations => joinEvidenceByQualifiedJoinId.Values.ToArray();

        public void AddJoinLocation(JoinLocationEvidence evidence)
        {
            if (string.IsNullOrWhiteSpace(evidence.QualifiedJoinId))
            {
                return;
            }

            if (joinEvidenceByQualifiedJoinId.ContainsKey(evidence.QualifiedJoinId))
            {
                return;
            }

            joinEvidenceByQualifiedJoinId.Add(evidence.QualifiedJoinId, evidence);
            QualifiedJoinCount++;
            if (evidence.ContainsEqualityPredicate)
            {
                QualifiedJoinWithEqualityCount++;
            }

            if (IsOuterJoin(evidence.QualifiedJoinType))
            {
                OuterJoinCount++;
            }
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

        public int EqualityPredicateCount { get; init; }

        public IReadOnlyList<EqualityPredicateEvidence> EqualityPredicates { get; init; } = [];

        public string? UnsupportedReason { get; init; }

        public bool HasReplayableComparison => IsPhysicalComparison || Rowset is not null;

        public string FirstTableReferenceId { get; init; } = string.Empty;

        public string SecondTableReferenceId { get; init; } = string.Empty;

        public bool ContainsEqualityPredicate { get; init; }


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

        public IReadOnlyList<string> BaseObjectIdentifierParts { get; init; } = [];

        public string ReferenceName { get; init; } = string.Empty;

        public int ResolutionDepth { get; init; }

        public string ResolutionPath { get; init; } = string.Empty;

        public string ResolvedInCteId { get; init; } = string.Empty;

        public string ResolvedInCteName { get; init; } = string.Empty;
    }

    private sealed record EqualityPredicateEvidence
    {
        public string BooleanComparisonExpressionId { get; init; } = string.Empty;

        public string FirstExpressionId { get; init; } = string.Empty;

        public string SecondExpressionId { get; init; } = string.Empty;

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

    private static Dictionary<string, T> ToFirstMap<T>(
        IEnumerable<T> rows,
        Func<T, string> keySelector)
    {
        return rows
            .Select(row => (Key: keySelector(row), Row: row))
            .Where(static item => !string.IsNullOrWhiteSpace(item.Key))
            .GroupBy(item => item.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Row, StringComparer.Ordinal);
    }

    private static Dictionary<string, List<T>> GroupByKey<T>(
        IEnumerable<T> rows,
        Func<T, string> keySelector)
    {
        return rows
            .Select(row => (Key: keySelector(row), Row: row))
            .Where(static item => !string.IsNullOrWhiteSpace(item.Key))
            .GroupBy(item => item.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(static item => item.Row).ToList(), StringComparer.Ordinal);
    }

    private static int ParseOrdinalOrMax(string? ordinal)
    {
        return int.TryParse(ordinal, out var parsed)
            ? parsed
            : int.MaxValue;
    }
}
