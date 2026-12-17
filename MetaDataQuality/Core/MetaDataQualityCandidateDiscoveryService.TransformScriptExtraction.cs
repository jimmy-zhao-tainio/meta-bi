using MetaDataQuality;
using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private sealed record ExtractedScriptEvidence(TransformScript Script,
        IReadOnlyCollection<JoinLocationEvidence> Joins, IReadOnlyCollection<ReductionEvidence> Reductions);

    // One traversal per script. Workspace indexes are shared, visits and evidence are local to the caller.
    private sealed partial class TransformScriptEvidenceExtractor(TransformScriptNavigator navigation,
        TransformScriptSqlFragmentWriter fragments, TransformScript script, BindingEvidence? bindingEvidence)
    {
        private static readonly IReadOnlyDictionary<string, CteDefinition> NoCtes =
            System.Collections.Frozen.FrozenDictionary<string, CteDefinition>.Empty;
        private readonly HashSet<string> visitedQueries = new(StringComparer.Ordinal);
        private readonly HashSet<TableReference> visitedTables = [];
        private readonly HashSet<ScalarExpression> visitedScalars = [];
        private readonly HashSet<BooleanExpression> visitedPredicates = [];
        private readonly List<JoinLocationEvidence> joins = [];
        private readonly Dictionary<string, ReductionEvidence> reductions = new(StringComparer.Ordinal);
        private readonly List<(QueryScope Scope, QuerySpecification Query, bool ConsumesProjection)> reductionQueries = [];
        private readonly HashSet<(string Owner, string Referenced)> cteUses = [];
        private readonly IReadOnlyList<CommonTableExpression> declaredCtes = navigation.GetCommonTableExpressions(script);

        public ExtractedScriptEvidence Extract()
        {
            if (navigation.TryGetStatementWithCtes(script) is not { } statement)
                return new(script, [], []);

            var definitions = BuildCteDefinitionsByName(declaredCtes);
            var main = new QueryScope("MainQuery", string.Empty, string.Empty, definitions);
            if (navigation.TryGetSelectStatement(script) is { } select &&
                navigation.TryGetSelectStatementQueryExpressionId(select) is { } selectQueryId)
                ScanQueryExpression(selectQueryId, main);
            else if (navigation.TryGetInsertStatementQueryExpressionId(script) is { } insertQueryId)
                ScanQueryExpression(insertQueryId, main.WithPathSegment("InsertSource"));
            else if (navigation.TryGetUpdateStatementFromClause(script) is { } update)
                ScanFromClause(update, "UpdateFrom");
            else if (navigation.TryGetDeleteStatementFromClause(script) is { } delete)
                ScanFromClause(delete, "DeleteFrom");
            else if (navigation.TryGetMergeStatementSourceTableReference(script) is { } merge)
                ScanTableReference($"{statement.Id}.MergeSource", null, merge, main.WithPathSegment("MergeSource"));

            foreach (var cte in definitions.Values.OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase))
                ScanQueryExpression(cte.QueryExpressionId, new QueryScope($"CTE:{cte.Name}", cte.CteId, cte.Name, definitions));

            if (bindingEvidence is not null)
                ScanConsumedReductions();
            return new(script, joins, reductions.Values);

            void ScanFromClause(FromClause from, string path)
            {
                foreach (var table in navigation.GetTableReferences(from))
                    ScanTableReference($"{statement.Id}.{path}", null, table, main.WithPathSegment(path));
            }
        }

        private IReadOnlyDictionary<string, CteDefinition> BuildCteDefinitionsByName(IReadOnlyList<CommonTableExpression> declarations)
        {
            if (declarations.Count == 0) return NoCtes;
            var map = new Dictionary<string, CteDefinition>(StringComparer.OrdinalIgnoreCase);
            foreach (var declaration in declarations)
            {
                var name = navigation.TryGetCommonTableExpressionName(declaration);
                if (!string.IsNullOrWhiteSpace(name) && bindingEvidence?.UsesCte(script.Id, name) != false &&
                    navigation.TryGetCommonTableExpressionQueryExpressionId(declaration) is { } queryId)
                    map.TryAdd(name, new CteDefinition(declaration, name, queryId));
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

        private void ScanQueryExpression(string queryId, QueryScope scope, bool consumesProjection = true)
        {
            if (!visitedQueries.Add(queryId)) return;
            if (navigation.TryGetQuerySpecification(queryId) is { } query)
            {
                if (bindingEvidence is not null)
                    reductionQueries.Add((scope, query, consumesProjection));
                foreach (var table in FromTables(query))
                    ScanTableReference(queryId, query, table, scope.WithPathSegment("From"));

                if (consumesProjection)
                    foreach (var (_, body) in SelectBodies(query))
                        ScanScalarExpression(body, scope.WithPathSegment("Select"));
                if (navigation.TryGetWhereSearchCondition(query) is { } where)
                    ScanBooleanExpression(where, scope.WithPathSegment("Where"));
                if (navigation.TryGetHavingSearchCondition(query) is { } having)
                    ScanBooleanExpression(having, scope.WithPathSegment("Having"));
            }
            else if (navigation.TryGetBinaryQueryExpression(queryId) is { } binary)
            {
                // EXISTS ignores output values, but INTERSECT and EXCEPT use them to determine membership.
                var needsValues = consumesProjection || binary.BinaryQueryExpressionType is "Intersect" or "Except";
                var (first, second) = navigation.GetBinaryQueryOperands(binary);
                if (first is not null) ScanQueryExpression(first.Id, scope, needsValues);
                if (second is not null) ScanQueryExpression(second.Id, scope, needsValues);
            }
            else if (navigation.TryGetQueryParenthesisExpression(queryId) is { } wrapper &&
                     navigation.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper) is { } inner)
                ScanQueryExpression(inner, scope.WithPathSegment("QueryParenthesis"), consumesProjection);
        }

        private void ScanScalarExpression(ScalarExpression? expression, QueryScope scope)
        {
            if (expression is null || !visitedScalars.Add(expression)) return;

            if (navigation.TryGetUnaryExpression(expression) is { } unary)
                ScanScalarExpression(navigation.TryGetUnaryExpressionOperand(unary), scope.WithPathSegment("UnaryExpression"));
            else if (navigation.TryGetBinaryExpression(expression) is { } binary &&
                     navigation.TryGetBinaryExpressionOperands(binary) is { } operands)
            {
                ScanScalarExpression(operands.First, scope.WithPathSegment("BinaryLeft"));
                ScanScalarExpression(operands.Second, scope.WithPathSegment("BinaryRight"));
            }
            else if (navigation.TryGetParenthesisExpressionOperand(expression) is { } inner)
                ScanScalarExpression(inner, scope.WithPathSegment("ParenthesizedExpression"));
            else if (navigation.TryGetScalarSubquery(expression) is { } subquery &&
                     navigation.TryGetScalarSubqueryQueryExpressionId(subquery) is { } queryId)
            {
                ScanQueryExpression(queryId, scope.WithPathSegment("ScalarSubquery"));
            }
            else if (navigation.TryGetCoalesceExpression(expression) is { } coalesce)
            {
                foreach (var alternative in navigation.GetCoalesceExpressions(coalesce))
                    ScanScalarExpression(alternative, scope.WithPathSegment("CoalesceExpression"));
            }
            else if (navigation.TryGetIntrinsicArguments(expression) is { } arguments)
            {
                foreach (var argument in arguments)
                    ScanScalarExpression(argument, scope.WithPathSegment("FunctionArgument"));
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
                    ScanScalarExpression(input, branches.WithPathSegment("Input"));
                foreach (var branch in choice.Branches)
                {
                    if (branch.Predicate is { } predicate)
                        ScanBooleanExpression(predicate, branches.WithPathSegment(iif ? "Predicate" : "When"));
                    if (branch.Match is { } match)
                        ScanScalarExpression(match, branches.WithPathSegment("When"));
                    ScanScalarExpression(branch.Result, branches.WithPathSegment("Then"));
                }
                ScanScalarExpression(choice.ElseExpression, root.WithPathSegment("Else"));
            }
            else if (navigation.TryGetFunctionCall(expression) is { } function)
            {
                foreach (var argument in navigation.GetFunctionCallParameters(function))
                    ScanScalarExpression(argument, scope.WithPathSegment("FunctionArgument"));

                if (navigation.TryResolveScalarFunction(function) is { } scalarFunction)
                {
                    // The arguments belong to the caller. The function body cannot see the caller's CTEs.
                    var bodyScope = scope.WithPathSegment($"ScalarFunction:{scalarFunction.TransformScript.Name}");
                    ScanScalarExpression(scalarFunction.ScalarExpression, bodyScope with { Ctes = NoCtes });
                }
            }
        }

        private void ScanBooleanExpression(BooleanExpression expression, QueryScope scope)
        {
            if (!visitedPredicates.Add(expression)) return;

            void Scan(ScalarExpression? operand, string path)
            {
                if (operand is not null)
                    ScanScalarExpression(operand, scope.WithPathSegment(path));
            }

            // The nested query owns its comparisons. Never collect them as keys of the outer join.
            void ScanSubquery(ScalarSubquery? subquery, string path, bool consumesProjection = true)
            {
                if (subquery is not null && navigation.TryGetScalarSubqueryQueryExpressionId(subquery) is { } queryId)
                    ScanQueryExpression(queryId, scope.WithPathSegment(path), consumesProjection);
            }

            // Evidence records the authored path, including predicates under OR and NOT.
            void ScanPredicate(BooleanExpression? child, string path)
            {
                if (child is not null)
                    ScanBooleanExpression(child, scope.WithPathSegment(path));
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

        private void ScanTableReference(string queryId, QuerySpecification? query, TableReference table, QueryScope scope)
        {
            if (!visitedTables.Add(table)) return;
            if (bindingEvidence?.FindTableSource(script.Id, table.Id)?.Rowset is { DerivationKind: "CommonTableExpression" } rowset &&
                scope.Ctes.TryGetValue(rowset.Name, out var referenced))
                cteUses.Add((scope.CteId, referenced.CteId));

            if (TryGetWrappedTable(table) is { } wrapped)
                ScanTableReference(queryId, query, wrapped.Input, scope.WithPathSegment(wrapped.Path));
            else if (navigation.TryGetJoin(table) is { } join)
            {
                if (join.Qualified is { } qualified)
                {
                    if (join.SearchCondition is { } condition)
                        ScanBooleanExpression(condition, scope.WithPathSegment("JoinPredicate"));

                    var baseTables = new List<BaseTableEvidence>();
                    ResolveJoinInputBaseTables(join.First, scope.WithPathSegment("JoinFirstInput"), baseTables);
                    ResolveJoinInputBaseTables(join.Second, scope.WithPathSegment("JoinSecondInput"), baseTables);
                    var equalityPredicates = CollectEqualityPredicates(join.SearchCondition);
                    var unsupportedReason = TryResolvePhysicalComparison(join, equalityPredicates, out var physicalPredicates);
                    RowsetJoinComparison? rowsetComparison = null;
                    if (unsupportedReason is not null && bindingEvidence is not null)
                        rowsetComparison = CompileRowsetJoin(join, scope.Ctes, ref unsupportedReason);
                    var filters = unsupportedReason is null
                        ? CollectQueryFilterPredicates(query, join)
                        : new QueryFilterEvidence([], false);

                    joins.Add(new JoinLocationEvidence
                    {
                        QueryExpressionId = queryId,
                        QuerySpecificationId = query?.Id ?? queryId,
                        JoinTableReferenceId = join.Reference.Id,
                        QualifiedJoinId = qualified.Id,
                        QualifiedJoinType = qualified.QualifiedJoinType ?? string.Empty,
                        SearchConditionBooleanExpressionId = join.SearchCondition?.Id ?? string.Empty,
                        EqualityPredicates = physicalPredicates ?? equalityPredicates,
                        Rowset = rowsetComparison,
                        UnsupportedReason = rowsetComparison is null ? unsupportedReason : null,
                        FirstTableReferenceId = join.First.Id,
                        SecondTableReferenceId = join.Second.Id,
                        ScopePath = scope.Path,
                        CteId = scope.CteId,
                        CteName = scope.CteName,
                        BaseTables = baseTables,
                        FilterPredicates = filters.Predicates,
                        HasCompleteFilterEvidence = filters.IsComplete,
                    });
                }

                ScanTableReference(queryId, query, join.First, scope.WithPathSegment("JoinFirst"));
                ScanTableReference(queryId, query, join.Second, scope.WithPathSegment("JoinSecond"));
            }
            else if (TryGetDerivedQueryExpression(table, out var derivedQueryId, out var alias))
                ScanQueryExpression(derivedQueryId, WithDerivedScope(scope, alias));
        }

        private (TableReference Input, string Path)? TryGetWrappedTable(TableReference table)
        {
            if (navigation.TryGetJoinParenthesisInnerJoinReference(table) is { } inner)
                return (inner, "JoinParenthesis");
            if (navigation.TryGetPivotedTableReference(table) is { } pivot &&
                navigation.TryGetPivotedTableReferenceSourceTableReference(pivot) is { } pivotSource)
                return (pivotSource, "Pivot");
            if (navigation.TryGetUnpivotedTableReference(table) is { } unpivot &&
                navigation.TryGetUnpivotedTableReferenceSourceTableReference(unpivot) is { } unpivotSource)
                return (unpivotSource, "Unpivot");
            return null;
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
            List<BaseTableEvidence> results)
        {
            // Each join input owns its evidence. Expand a shared query once per input.
            var inputTables = new HashSet<string>(StringComparer.Ordinal);
            var inputQueries = new HashSet<string>(StringComparer.Ordinal);
            VisitTable(input, inputScope, 0);

            void VisitTable(TableReference table, QueryScope scope, int depth)
            {
                if (!inputTables.Add(table.Id)) return;

                if (TryGetWrappedTable(table) is { } wrapped)
                {
                    VisitTable(wrapped.Input, scope.WithPathSegment(wrapped.Path), depth + 1);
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

                if (parts is [var name] && scope.Ctes.TryGetValue(name, out var cte))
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
                if (!inputQueries.Add(queryId)) return;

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
        string CteName,
        IReadOnlyDictionary<string, CteDefinition> Ctes)
    {
        public QueryScope WithPathSegment(string segment) => this with { Path = $"{Path} > {segment}" };

        public QueryScope WithCte(string cteId, string cteName) => this with { CteId = cteId, CteName = cteName };
    }
}
