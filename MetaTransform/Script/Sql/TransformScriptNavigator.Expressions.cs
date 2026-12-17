using System;
using System.Linq;

namespace MetaTransformScript;

public enum ConditionalKind { SearchedCase, SimpleCase, IIf }

// Simple CASE compares Input to each Match. Searched CASE and IIF test a Predicate.
public readonly record struct ConditionalBranch(
    BooleanExpression? Predicate,
    ScalarExpression? Match,
    ScalarExpression? Result);

public readonly record struct ConditionalSyntax(
    ConditionalKind Kind,
    ScalarExpression? Input,
    IReadOnlyList<ConditionalBranch> Branches,
    ScalarExpression? ElseExpression);

public enum PredicateGroupKind { And, Or, Not, Parentheses, OtherBinary }

public readonly record struct PredicateGroup(
    PredicateGroupKind Kind,
    BooleanExpression? First,
    BooleanExpression? Second = null)
{
    public bool IsBinary => Kind is PredicateGroupKind.And or PredicateGroupKind.Or or PredicateGroupKind.OtherBinary;
    public bool MissingBinaryOperands => IsBinary && First is null && Second is null;
    public bool PreservesConjunction => Kind is PredicateGroupKind.And or PredicateGroupKind.Parentheses;
}

public sealed partial class TransformScriptNavigator
{
    public ScalarExpression? TryGetScalarExpression(string id) => scalarExpressionById.GetValueOrDefault(id);

    public GroupByClause? TryGetGroupByClause(QuerySpecification querySpecification)
    {
        if (!groupByClauseLinkByOwnerId.TryGetValue(querySpecification.Id, out var link))
        {
            return null;
        }

        return groupByClauseById.GetValueOrDefault(link.GroupByClause.Id);
    }

    public IReadOnlyList<GroupingSpecification> GetGroupingSpecifications(GroupByClause groupByClause)
    {
        if (!groupingSpecificationsByGroupByClauseOwnerId.TryGetValue(groupByClause.Id, out var items))
        {
            return [];
        }

        return items
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => groupingSpecificationById.GetValueOrDefault(item.GroupingSpecification.Id))
            .Where(item => item is not null)
            .Cast<GroupingSpecification>()
            .ToArray();
    }

    public bool IsGroupByAll(GroupByClause groupByClause) =>
        string.Equals(groupByClause.All, "true", StringComparison.OrdinalIgnoreCase);

    public ExpressionGroupingSpecification? TryGetExpressionGroupingSpecification(GroupingSpecification groupingSpecification) =>
        expressionGroupingSpecificationByBaseId.GetValueOrDefault(groupingSpecification.Id);

    public GroupingSetsGroupingSpecification? TryGetGroupingSetsGroupingSpecification(GroupingSpecification groupingSpecification)
    {
        return model.GroupingSetsGroupingSpecificationList
            .FirstOrDefault(item => string.Equals(item.GroupingSpecification.Id, groupingSpecification.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<GroupingSpecification> GetGroupingSets(GroupingSetsGroupingSpecification groupingSetsGroupingSpecification)
    {
        return model.GroupingSetsGroupingSpecificationSetsItemList
            .Where(item => string.Equals(item.GroupingSetsGroupingSpecification.Id, groupingSetsGroupingSpecification.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => groupingSpecificationById.GetValueOrDefault(item.GroupingSpecification.Id))
            .Where(item => item is not null)
            .Cast<GroupingSpecification>()
            .ToArray();
    }

    public RollupGroupingSpecification? TryGetRollupGroupingSpecification(GroupingSpecification groupingSpecification)
    {
        return model.RollupGroupingSpecificationList
            .FirstOrDefault(item => string.Equals(item.GroupingSpecification.Id, groupingSpecification.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<GroupingSpecification> GetRollupArguments(RollupGroupingSpecification rollupGroupingSpecification)
    {
        return model.RollupGroupingSpecificationArgumentsItemList
            .Where(item => string.Equals(item.RollupGroupingSpecification.Id, rollupGroupingSpecification.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => groupingSpecificationById.GetValueOrDefault(item.GroupingSpecification.Id))
            .Where(item => item is not null)
            .Cast<GroupingSpecification>()
            .ToArray();
    }

    public CubeGroupingSpecification? TryGetCubeGroupingSpecification(GroupingSpecification groupingSpecification)
    {
        return model.CubeGroupingSpecificationList
            .FirstOrDefault(item => string.Equals(item.GroupingSpecification.Id, groupingSpecification.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<GroupingSpecification> GetCubeArguments(CubeGroupingSpecification cubeGroupingSpecification)
    {
        return model.CubeGroupingSpecificationArgumentsItemList
            .Where(item => string.Equals(item.CubeGroupingSpecification.Id, cubeGroupingSpecification.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => groupingSpecificationById.GetValueOrDefault(item.GroupingSpecification.Id))
            .Where(item => item is not null)
            .Cast<GroupingSpecification>()
            .ToArray();
    }

    public CompositeGroupingSpecification? TryGetCompositeGroupingSpecification(GroupingSpecification groupingSpecification)
    {
        return model.CompositeGroupingSpecificationList
            .FirstOrDefault(item => string.Equals(item.GroupingSpecification.Id, groupingSpecification.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<GroupingSpecification> GetCompositeGroupingItems(CompositeGroupingSpecification compositeGroupingSpecification)
    {
        return model.CompositeGroupingSpecificationItemsItemList
            .Where(item => string.Equals(item.CompositeGroupingSpecification.Id, compositeGroupingSpecification.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => groupingSpecificationById.GetValueOrDefault(item.GroupingSpecification.Id))
            .Where(item => item is not null)
            .Cast<GroupingSpecification>()
            .ToArray();
    }

    public bool IsGrandTotalGroupingSpecification(GroupingSpecification groupingSpecification)
    {
        return model.GrandTotalGroupingSpecificationList
            .Any(item => string.Equals(item.GroupingSpecification.Id, groupingSpecification.Id, StringComparison.Ordinal));
    }

    public ScalarExpression? TryGetExpressionGroupingSpecificationExpression(ExpressionGroupingSpecification expressionGroupingSpecification)
    {
        return expressionGroupingSpecificationExpressionLinkByOwnerId.TryGetValue(expressionGroupingSpecification.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public bool HasWhereClause(QuerySpecification querySpecification) =>
        whereClauseLinkByOwnerId.ContainsKey(querySpecification.Id);

    public BooleanExpression? TryGetWhereSearchCondition(QuerySpecification querySpecification)
    {
        if (!whereClauseLinkByOwnerId.TryGetValue(querySpecification.Id, out var whereClauseLink))
        {
            return null;
        }

        if (!whereClauseById.TryGetValue(whereClauseLink.WhereClause.Id, out var whereClause))
        {
            return null;
        }

        return whereClauseSearchConditionLinkByOwnerId.TryGetValue(whereClause.Id, out var searchConditionLink)
            ? searchConditionLink.BooleanExpression
            : null;
    }

    public BooleanExpression? TryGetHavingSearchCondition(QuerySpecification querySpecification)
    {
        if (!havingClauseLinkByOwnerId.TryGetValue(querySpecification.Id, out var havingClauseLink))
        {
            return null;
        }

        if (!havingClauseById.TryGetValue(havingClauseLink.HavingClause.Id, out var havingClause))
        {
            return null;
        }

        return havingClauseSearchConditionLinkByOwnerId.TryGetValue(havingClause.Id, out var searchConditionLink)
            ? searchConditionLink.BooleanExpression
            : null;
    }

    public ScalarSubquery? TryGetScalarSubquery(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return scalarSubqueryByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public string? TryGetScalarSubqueryQueryExpressionId(ScalarSubquery scalarSubquery)
    {
        return scalarSubqueryQueryExpressionLinkByOwnerId.TryGetValue(scalarSubquery.Id, out var link)
            ? link.QueryExpression.Id
            : null;
    }

    public BinaryExpression? TryGetBinaryExpression(ScalarExpression scalarExpression) =>
        binaryExpressionByBaseId.GetValueOrDefault(scalarExpression.Id);

    public (ScalarExpression? First, ScalarExpression? Second)? TryGetBinaryExpressionOperands(BinaryExpression binaryExpression)
    {
        if (!binaryExpressionFirstExpressionLinkByOwnerId.TryGetValue(binaryExpression.Id, out var firstLink) ||
            !binaryExpressionSecondExpressionLinkByOwnerId.TryGetValue(binaryExpression.Id, out var secondLink))
        {
            return null;
        }

        return (
            scalarExpressionById.GetValueOrDefault(firstLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(secondLink.ScalarExpression.Id));
    }

    public UnaryExpression? TryGetUnaryExpression(ScalarExpression scalarExpression) =>
        unaryExpressionByBaseId.GetValueOrDefault(scalarExpression.Id);

    public ScalarExpression? TryGetUnaryExpressionOperand(UnaryExpression unaryExpression)
    {
        return unaryExpressionExpressionLinkByOwnerId.TryGetValue(unaryExpression.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ParenthesisExpression? TryGetParenthesisExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return parenthesisExpressionByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetParenthesisExpressionOperand(ParenthesisExpression parenthesisExpression)
    {
        return parenthesisExpressionExpressionLinkByOwnerId.TryGetValue(parenthesisExpression.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public FunctionCall? TryGetFunctionCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return functionCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public IReadOnlyList<ScalarExpression> GetFunctionCallParameters(FunctionCall functionCall)
    {
        return GetOrderedScalarExpressions(functionCallParametersByOwnerId, functionCall.Id,
            static item => item.Ordinal, static item => item.ScalarExpression);
    }

    public string? TryGetFunctionCallName(FunctionCall functionCall)
    {
        return functionCallFunctionNameLinkByOwnerId.TryGetValue(functionCall.Id, out var link)
            ? identifierById.GetValueOrDefault(link.Identifier.Id)?.Value
            : null;
    }

    private static IReadOnlyDictionary<string, MultiPartIdentifier?> IndexFunctionCallTargets(MetaTransformScriptModel model)
    {
        var names = new Dictionary<string, MultiPartIdentifier>(StringComparer.Ordinal);
        foreach (var link in model.MultiPartIdentifierCallTargetMultiPartIdentifierLinkList)
            names.TryAdd(link.MultiPartIdentifierCallTarget.Id, link.MultiPartIdentifier);

        var targets = new Dictionary<string, MultiPartIdentifier?>(StringComparer.Ordinal);
        foreach (var target in model.MultiPartIdentifierCallTargetList)
            targets.TryAdd(target.CallTarget.Id, names.GetValueOrDefault(target.Id));

        // A call can have a target even when it has no multipart name.
        var calls = new Dictionary<string, MultiPartIdentifier?>(StringComparer.Ordinal);
        foreach (var link in model.FunctionCallCallTargetLinkList)
            calls.TryAdd(link.FunctionCall.Id, targets.GetValueOrDefault(link.CallTarget.Id));
        return calls;
    }

    public bool HasFunctionCallCallTarget(FunctionCall functionCall) =>
        callTargetNameByFunctionCallId.ContainsKey(functionCall.Id);

    public IReadOnlyList<string> GetFunctionCallCallTargetParts(FunctionCall functionCall) =>
        callTargetNameByFunctionCallId.GetValueOrDefault(functionCall.Id) is { } name
            ? GetMultiPartIdentifierParts(name.Id)
            : [];

    public bool TryGetFunctionCallTargetParts(FunctionCall functionCall, out string[] parts) =>
        TryGetMultiPartIdentifierParts(callTargetNameByFunctionCallId.GetValueOrDefault(functionCall.Id)?.Id, out parts);

    public bool HasFunctionCallOverClause(FunctionCall functionCall) =>
        functionCallOverClauseLinkByOwnerId.ContainsKey(functionCall.Id);

    /// <summary>
    /// Ordered scalar inputs of built-ins with dedicated syntax. Ordinary function calls and
    /// conditional branches have their own binding rules and are traversed separately.
    /// </summary>
    public IReadOnlyList<ScalarExpression>? TryGetIntrinsicArguments(ScalarExpression expression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(expression.Id, out var primary))
            return null;

        if (leftFunctionCallByPrimaryExpressionId.TryGetValue(primary.Id, out var left))
            return GetLeftFunctionCallParameters(left);
        if (rightFunctionCallByPrimaryExpressionId.TryGetValue(primary.Id, out var right))
            return GetRightFunctionCallParameters(right);
        if (nullIfExpressionByPrimaryExpressionId.TryGetValue(primary.Id, out var nullIf))
        {
            var pair = TryGetNullIfExpressionOperands(nullIf);
            return Arguments(pair?.First, pair?.Second);
        }
        if (castCallByPrimaryExpressionId.TryGetValue(primary.Id, out var cast))
            return Arguments(TryGetCastCallParameter(cast));
        if (tryCastCallByPrimaryExpressionId.TryGetValue(primary.Id, out var tryCast))
            return Arguments(TryGetTryCastCallParameter(tryCast));
        if (convertCallByPrimaryExpressionId.TryGetValue(primary.Id, out var convert))
            return Arguments(TryGetConvertCallParameter(convert), TryGetConvertCallStyle(convert));
        if (tryConvertCallByPrimaryExpressionId.TryGetValue(primary.Id, out var tryConvert))
            return Arguments(TryGetTryConvertCallParameter(tryConvert), TryGetTryConvertCallStyle(tryConvert));
        if (parseCallByPrimaryExpressionId.TryGetValue(primary.Id, out var parse))
            return Arguments(TryGetParseCallStringValue(parse), TryGetParseCallCulture(parse));
        if (tryParseCallByPrimaryExpressionId.TryGetValue(primary.Id, out var tryParse))
            return Arguments(TryGetTryParseCallStringValue(tryParse), TryGetTryParseCallCulture(tryParse));
        if (atTimeZoneCallByPrimaryExpressionId.TryGetValue(primary.Id, out var zone))
            return Arguments(TryGetAtTimeZoneDateValue(zone), TryGetAtTimeZoneTimeZone(zone));
        return null;

        static IReadOnlyList<ScalarExpression> Arguments(ScalarExpression? first, ScalarExpression? second = null)
            => (first, second) switch
            {
                (null, null) => [],
                (null, _) => [second],
                (_, null) => [first],
                _ => [first, second]
            };
    }

    public LeftFunctionCall? TryGetLeftFunctionCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return leftFunctionCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public IReadOnlyList<ScalarExpression> GetLeftFunctionCallParameters(LeftFunctionCall leftFunctionCall)
    {
        return GetOrderedScalarExpressions(leftFunctionCallParametersByOwnerId, leftFunctionCall.Id,
            static item => item.Ordinal, static item => item.ScalarExpression);
    }

    public RightFunctionCall? TryGetRightFunctionCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return rightFunctionCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public IReadOnlyList<ScalarExpression> GetRightFunctionCallParameters(RightFunctionCall rightFunctionCall)
    {
        return GetOrderedScalarExpressions(rightFunctionCallParametersByOwnerId, rightFunctionCall.Id,
            static item => item.Ordinal, static item => item.ScalarExpression);
    }

    public ParameterlessCall? TryGetParameterlessCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return parameterlessCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public NextValueForExpression? TryGetNextValueForExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return model.NextValueForExpressionList
            .FirstOrDefault(item => string.Equals(item.PrimaryExpression.Id, primaryExpression.Id, StringComparison.Ordinal));
    }

    public bool IsValueExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return false;
        }

        return valueExpressionByPrimaryExpressionId.ContainsKey(primaryExpression.Id);
    }

    public CoalesceExpression? TryGetCoalesceExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return coalesceExpressionByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public IReadOnlyList<ScalarExpression> GetCoalesceExpressions(CoalesceExpression coalesceExpression)
    {
        return GetOrderedScalarExpressions(coalesceExpressionExpressionsByOwnerId, coalesceExpression.Id,
            static item => item.Ordinal, static item => item.ScalarExpression);
    }

    public NullIfExpression? TryGetNullIfExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return nullIfExpressionByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public (ScalarExpression? First, ScalarExpression? Second)? TryGetNullIfExpressionOperands(NullIfExpression nullIfExpression)
    {
        if (!nullIfExpressionFirstExpressionLinkByOwnerId.TryGetValue(nullIfExpression.Id, out var firstLink) ||
            !nullIfExpressionSecondExpressionLinkByOwnerId.TryGetValue(nullIfExpression.Id, out var secondLink))
        {
            return null;
        }

        return (
            scalarExpressionById.GetValueOrDefault(firstLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(secondLink.ScalarExpression.Id));
    }

    public ConditionalSyntax? TryGetConditional(ScalarExpression expression)
    {
        if (TryGetIIfCall(expression) is { } choice)
            return new(ConditionalKind.IIf, null,
                [new(TryGetIIfPredicate(choice), null, TryGetIIfThenExpression(choice))],
                TryGetIIfElseExpression(choice));

        if (TryGetSearchedCaseExpression(expression) is { } searched)
            return new(ConditionalKind.SearchedCase, null,
                GetSearchedWhenClauses(searched).Select(clause => new ConditionalBranch(
                    TryGetSearchedWhenClauseCondition(clause), null, TryGetWhenClauseThenExpression(clause))).ToArray(),
                TryGetCaseElseExpression(searched));

        if (TryGetSimpleCaseExpression(expression) is { } simple)
            return new(ConditionalKind.SimpleCase, TryGetSimpleCaseInputExpression(simple),
                GetSimpleWhenClauses(simple).Select(clause => new ConditionalBranch(
                    null, TryGetSimpleWhenClauseWhenExpression(clause), TryGetWhenClauseThenExpression(clause))).ToArray(),
                TryGetCaseElseExpression(simple));

        return null;
    }

    public IIfCall? TryGetIIfCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return iIfCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public BooleanExpression? TryGetIIfPredicate(IIfCall iIfCall)
    {
        return iIfCallPredicateLinkByOwnerId.TryGetValue(iIfCall.Id, out var link)
            ? link.BooleanExpression
            : null;
    }

    public ScalarExpression? TryGetIIfThenExpression(IIfCall iIfCall)
    {
        return iIfCallThenExpressionLinkByOwnerId.TryGetValue(iIfCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetIIfElseExpression(IIfCall iIfCall)
    {
        return iIfCallElseExpressionLinkByOwnerId.TryGetValue(iIfCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public SearchedCaseExpression? TryGetSearchedCaseExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        if (!caseExpressionByPrimaryExpressionId.TryGetValue(primaryExpression.Id, out var caseExpression))
        {
            return null;
        }

        return searchedCaseExpressionByCaseExpressionId.GetValueOrDefault(caseExpression.Id);
    }

    public IReadOnlyList<SearchedWhenClause> GetSearchedWhenClauses(SearchedCaseExpression searchedCaseExpression)
    {
        if (!searchedCaseExpressionWhenClausesByOwnerId.TryGetValue(searchedCaseExpression.Id, out var items))
        {
            return [];
        }

        return items
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => searchedWhenClauseById.GetValueOrDefault(item.SearchedWhenClause.Id))
            .Where(item => item is not null)
            .Cast<SearchedWhenClause>()
            .ToArray();
    }

    public BooleanExpression? TryGetSearchedWhenClauseCondition(SearchedWhenClause searchedWhenClause)
    {
        return searchedWhenClauseWhenExpressionLinkByOwnerId.TryGetValue(searchedWhenClause.Id, out var link)
            ? link.BooleanExpression
            : null;
    }

    public ScalarExpression? TryGetWhenClauseThenExpression(SearchedWhenClause whenClause)
    {
        return whenClauseThenExpressionLinkByOwnerId.TryGetValue(whenClause.WhenClause.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetCaseElseExpression(SearchedCaseExpression searchedCaseExpression)
    {
        return caseExpressionElseExpressionLinkByOwnerId.TryGetValue(searchedCaseExpression.CaseExpression.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public SimpleCaseExpression? TryGetSimpleCaseExpression(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        if (!caseExpressionByPrimaryExpressionId.TryGetValue(primaryExpression.Id, out var caseExpression))
        {
            return null;
        }

        return simpleCaseExpressionByCaseExpressionId.GetValueOrDefault(caseExpression.Id);
    }

    public ScalarExpression? TryGetSimpleCaseInputExpression(SimpleCaseExpression simpleCaseExpression)
    {
        return simpleCaseExpressionInputExpressionLinkByOwnerId.TryGetValue(simpleCaseExpression.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public IReadOnlyList<SimpleWhenClause> GetSimpleWhenClauses(SimpleCaseExpression simpleCaseExpression)
    {
        if (!simpleCaseExpressionWhenClausesByOwnerId.TryGetValue(simpleCaseExpression.Id, out var items))
        {
            return [];
        }

        return items
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => simpleWhenClauseById.GetValueOrDefault(item.SimpleWhenClause.Id))
            .Where(item => item is not null)
            .Cast<SimpleWhenClause>()
            .ToArray();
    }

    public ScalarExpression? TryGetSimpleWhenClauseWhenExpression(SimpleWhenClause simpleWhenClause)
    {
        return simpleWhenClauseWhenExpressionLinkByOwnerId.TryGetValue(simpleWhenClause.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetWhenClauseThenExpression(SimpleWhenClause whenClause)
    {
        return whenClauseThenExpressionLinkByOwnerId.TryGetValue(whenClause.WhenClause.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetCaseElseExpression(SimpleCaseExpression simpleCaseExpression)
    {
        return caseExpressionElseExpressionLinkByOwnerId.TryGetValue(simpleCaseExpression.CaseExpression.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public CastCall? TryGetCastCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return castCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetCastCallParameter(CastCall castCall)
    {
        return castCallParameterLinkByOwnerId.TryGetValue(castCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ConvertCall? TryGetConvertCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return convertCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetConvertCallParameter(ConvertCall convertCall)
    {
        return convertCallParameterLinkByOwnerId.TryGetValue(convertCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetConvertCallStyle(ConvertCall convertCall)
    {
        return convertCallStyleLinkByOwnerId.TryGetValue(convertCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public TryCastCall? TryGetTryCastCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return tryCastCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetTryCastCallParameter(TryCastCall tryCastCall)
    {
        return tryCastCallParameterLinkByOwnerId.TryGetValue(tryCastCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public TryConvertCall? TryGetTryConvertCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return tryConvertCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetTryConvertCallParameter(TryConvertCall tryConvertCall)
    {
        return tryConvertCallParameterLinkByOwnerId.TryGetValue(tryConvertCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetTryConvertCallStyle(TryConvertCall tryConvertCall)
    {
        return tryConvertCallStyleLinkByOwnerId.TryGetValue(tryConvertCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ParseCall? TryGetParseCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return parseCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetParseCallStringValue(ParseCall parseCall)
    {
        return parseCallStringValueLinkByOwnerId.TryGetValue(parseCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetParseCallCulture(ParseCall parseCall)
    {
        return parseCallCultureLinkByOwnerId.TryGetValue(parseCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public TryParseCall? TryGetTryParseCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return tryParseCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetTryParseCallStringValue(TryParseCall tryParseCall)
    {
        return tryParseCallStringValueLinkByOwnerId.TryGetValue(tryParseCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetTryParseCallCulture(TryParseCall tryParseCall)
    {
        return tryParseCallCultureLinkByOwnerId.TryGetValue(tryParseCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public AtTimeZoneCall? TryGetAtTimeZoneCall(ScalarExpression scalarExpression)
    {
        if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpression.Id, out var primaryExpression))
        {
            return null;
        }

        return atTimeZoneCallByPrimaryExpressionId.GetValueOrDefault(primaryExpression.Id);
    }

    public ScalarExpression? TryGetAtTimeZoneDateValue(AtTimeZoneCall atTimeZoneCall)
    {
        return atTimeZoneCallDateValueLinkByOwnerId.TryGetValue(atTimeZoneCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarExpression? TryGetAtTimeZoneTimeZone(AtTimeZoneCall atTimeZoneCall)
    {
        return atTimeZoneCallTimeZoneLinkByOwnerId.TryGetValue(atTimeZoneCall.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    /// <summary>Immediate predicate operands in source order, preserving parentheses and negation.</summary>
    public PredicateGroup? TryGetPredicateGroup(BooleanExpression expression)
    {
        if (TryGetBooleanBinaryExpression(expression) is { } binary)
        {
            var kind = binary.BinaryExpressionType switch
            {
                "And" => PredicateGroupKind.And,
                "Or" => PredicateGroupKind.Or,
                _ => PredicateGroupKind.OtherBinary
            };
            var children = TryGetBooleanBinaryExpressionChildren(binary);
            return new PredicateGroup(kind, children?.First, children?.Second);
        }
        if (TryGetBooleanNotExpression(expression) is { } negation)
            return new PredicateGroup(PredicateGroupKind.Not, TryGetBooleanNotExpressionOperand(negation));
        if (TryGetBooleanParenthesisExpression(expression) is { } wrapper)
            return new PredicateGroup(PredicateGroupKind.Parentheses, TryGetBooleanParenthesisExpressionOperand(wrapper));
        return null;
    }

    /// <summary>Visit mandatory terms in source order. OR and NOT remain intact.</summary>
    public IEnumerable<BooleanExpression> GetConjuncts(BooleanExpression predicate)
    {
        var pending = new Stack<(BooleanExpression Term, int Depth)>();
        pending.Push((predicate, 0));
        while (pending.TryPop(out var next))
        {
            var term = UnwrapParentheses(next.Term);
            if (TryGetBooleanBinaryExpression(term) is { } binary &&
                string.Equals(binary.BinaryExpressionType, "And", StringComparison.OrdinalIgnoreCase) &&
                TryGetBooleanBinaryExpressionChildren(binary) is { First: { } first, Second: { } second })
            {
                if (next.Depth >= booleanBinaryExpressionByBaseId.Count)
                    throw new InvalidOperationException($"Boolean expression '{term.Id}' has a cycle in its conjunction.");
                pending.Push((second, next.Depth + 1));
                pending.Push((first, next.Depth + 1));
            }
            else
            {
                yield return term;
            }
        }
    }

    public BooleanBinaryExpression? TryGetBooleanBinaryExpression(BooleanExpression booleanExpression) =>
        booleanBinaryExpressionByBaseId.GetValueOrDefault(booleanExpression.Id);

    public (BooleanExpression? First, BooleanExpression? Second)? TryGetBooleanBinaryExpressionChildren(BooleanBinaryExpression booleanBinaryExpression)
    {
        if (!booleanBinaryExpressionFirstExpressionLinkByOwnerId.TryGetValue(booleanBinaryExpression.Id, out var firstLink) ||
            !booleanBinaryExpressionSecondExpressionLinkByOwnerId.TryGetValue(booleanBinaryExpression.Id, out var secondLink))
        {
            return null;
        }

        return (firstLink.BooleanExpression, secondLink.BooleanExpression);
    }

    /// <summary>Scalar comparisons in source order, including BETWEEN bounds and LIKE ESCAPE.
    /// For join keys inspect the actual comparison operator instead.</summary>
    public (ScalarExpression? First, ScalarExpression? Second, ScalarExpression? Third)? TryGetComparisonOperands(
        BooleanExpression expression)
    {
        if (TryGetBooleanComparisonExpression(expression) is { } comparison)
        {
            var pair = TryGetBooleanComparisonExpressionOperands(comparison);
            return (pair?.First, pair?.Second, null);
        }
        if (TryGetBooleanTernaryExpression(expression) is { } between)
            return TryGetBooleanTernaryExpressionOperands(between) ?? (null, null, null);
        if (TryGetLikePredicate(expression) is { } like)
        {
            var pair = TryGetLikePredicateOperands(like);
            return (pair?.First, pair?.Second, TryGetLikePredicateEscapeExpression(like));
        }
        if (TryGetDistinctPredicate(expression) is { } distinct)
        {
            var pair = TryGetDistinctPredicateOperands(distinct);
            return (pair?.First, pair?.Second, null);
        }
        return null;
    }

    public BooleanComparisonExpression? TryGetBooleanComparisonExpression(BooleanExpression booleanExpression) =>
        booleanComparisonExpressionByBaseId.GetValueOrDefault(booleanExpression.Id);

    public (ScalarExpression? First, ScalarExpression? Second)? TryGetBooleanComparisonExpressionOperands(BooleanComparisonExpression booleanComparisonExpression)
    {
        if (!booleanComparisonExpressionFirstExpressionLinkByOwnerId.TryGetValue(booleanComparisonExpression.Id, out var firstLink) ||
            !booleanComparisonExpressionSecondExpressionLinkByOwnerId.TryGetValue(booleanComparisonExpression.Id, out var secondLink))
        {
            return null;
        }

        return (
            scalarExpressionById.GetValueOrDefault(firstLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(secondLink.ScalarExpression.Id));
    }

    public BooleanTernaryExpression? TryGetBooleanTernaryExpression(BooleanExpression booleanExpression)
    {
        return model.BooleanTernaryExpressionList
            .FirstOrDefault(item => string.Equals(item.BooleanExpression.Id, booleanExpression.Id, StringComparison.Ordinal));
    }

    public (ScalarExpression? First, ScalarExpression? Second, ScalarExpression? Third)? TryGetBooleanTernaryExpressionOperands(BooleanTernaryExpression booleanTernaryExpression)
    {
        var firstLink = model.BooleanTernaryExpressionFirstExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.BooleanTernaryExpression.Id, booleanTernaryExpression.Id, StringComparison.Ordinal));
        var secondLink = model.BooleanTernaryExpressionSecondExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.BooleanTernaryExpression.Id, booleanTernaryExpression.Id, StringComparison.Ordinal));
        var thirdLink = model.BooleanTernaryExpressionThirdExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.BooleanTernaryExpression.Id, booleanTernaryExpression.Id, StringComparison.Ordinal));

        if (firstLink is null || secondLink is null || thirdLink is null)
        {
            return null;
        }

        return (
            scalarExpressionById.GetValueOrDefault(firstLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(secondLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(thirdLink.ScalarExpression.Id));
    }

    public BooleanIsNullExpression? TryGetBooleanIsNullExpression(BooleanExpression booleanExpression) =>
        booleanIsNullExpressionByBaseId.GetValueOrDefault(booleanExpression.Id);

    public ScalarExpression? TryGetBooleanIsNullExpressionOperand(BooleanIsNullExpression booleanIsNullExpression) =>
        booleanIsNullOperandByOwnerId.TryGetValue(booleanIsNullExpression.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;

    public LikePredicate? TryGetLikePredicate(BooleanExpression booleanExpression)
    {
        return model.LikePredicateList
            .FirstOrDefault(item => string.Equals(item.BooleanExpression.Id, booleanExpression.Id, StringComparison.Ordinal));
    }

    public (ScalarExpression? First, ScalarExpression? Second)? TryGetLikePredicateOperands(LikePredicate likePredicate)
    {
        var firstLink = model.LikePredicateFirstExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.LikePredicate.Id, likePredicate.Id, StringComparison.Ordinal));
        var secondLink = model.LikePredicateSecondExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.LikePredicate.Id, likePredicate.Id, StringComparison.Ordinal));

        if (firstLink is null || secondLink is null)
        {
            return null;
        }

        return (
            scalarExpressionById.GetValueOrDefault(firstLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(secondLink.ScalarExpression.Id));
    }

    public ScalarExpression? TryGetLikePredicateEscapeExpression(LikePredicate likePredicate)
    {
        var link = model.LikePredicateEscapeExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.LikePredicate.Id, likePredicate.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id);
    }

    public DistinctPredicate? TryGetDistinctPredicate(BooleanExpression booleanExpression)
    {
        return model.DistinctPredicateList
            .FirstOrDefault(item => string.Equals(item.BooleanExpression.Id, booleanExpression.Id, StringComparison.Ordinal));
    }

    public (ScalarExpression? First, ScalarExpression? Second)? TryGetDistinctPredicateOperands(DistinctPredicate distinctPredicate)
    {
        var firstLink = model.DistinctPredicateFirstExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.DistinctPredicate.Id, distinctPredicate.Id, StringComparison.Ordinal));
        var secondLink = model.DistinctPredicateSecondExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.DistinctPredicate.Id, distinctPredicate.Id, StringComparison.Ordinal));

        if (firstLink is null || secondLink is null)
        {
            return null;
        }

        return (
            scalarExpressionById.GetValueOrDefault(firstLink.ScalarExpression.Id),
            scalarExpressionById.GetValueOrDefault(secondLink.ScalarExpression.Id));
    }

    public FullTextPredicate? TryGetFullTextPredicate(BooleanExpression booleanExpression)
    {
        return model.FullTextPredicateList
            .FirstOrDefault(item => string.Equals(item.BooleanExpression.Id, booleanExpression.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<ColumnReferenceExpression> GetFullTextPredicateColumns(FullTextPredicate fullTextPredicate)
    {
        return model.FullTextPredicateColumnsItemList
            .Where(item => string.Equals(item.FullTextPredicate.Id, fullTextPredicate.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => model.ColumnReferenceExpressionList
                .FirstOrDefault(column => string.Equals(column.Id, item.ColumnReferenceExpression.Id, StringComparison.Ordinal)))
            .Where(item => item is not null)
            .Cast<ColumnReferenceExpression>()
            .ToArray();
    }

    public ScalarExpression? TryGetFullTextPredicateValueExpression(FullTextPredicate fullTextPredicate)
    {
        var link = model.FullTextPredicateValueLinkList
            .FirstOrDefault(item => string.Equals(item.FullTextPredicate.Id, fullTextPredicate.Id, StringComparison.Ordinal));
        if (link is null)
        {
            return null;
        }

        return TryGetScalarExpressionFromValueExpressionId(link.ValueExpression.Id);
    }

    public BooleanNotExpression? TryGetBooleanNotExpression(BooleanExpression booleanExpression) =>
        booleanNotExpressionByBaseId.GetValueOrDefault(booleanExpression.Id);

    public BooleanExpression? TryGetBooleanNotExpressionOperand(BooleanNotExpression booleanNotExpression)
    {
        return booleanNotExpressionExpressionLinkByOwnerId.TryGetValue(booleanNotExpression.Id, out var link)
            ? link.BooleanExpression
            : null;
    }

    public BooleanParenthesisExpression? TryGetBooleanParenthesisExpression(BooleanExpression booleanExpression) =>
        booleanParenthesisExpressionByBaseId.GetValueOrDefault(booleanExpression.Id);

    public BooleanExpression? TryGetBooleanParenthesisExpressionOperand(BooleanParenthesisExpression booleanParenthesisExpression)
    {
        return booleanParenthesisExpressionExpressionLinkByOwnerId.TryGetValue(booleanParenthesisExpression.Id, out var link)
            ? link.BooleanExpression
            : null;
    }

    public ExistsPredicate? TryGetExistsPredicate(BooleanExpression booleanExpression) =>
        existsPredicateByBaseId.GetValueOrDefault(booleanExpression.Id);

    public ScalarSubquery? TryGetExistsPredicateSubquery(ExistsPredicate existsPredicate) =>
        existsPredicateSubqueryLinkByOwnerId.GetValueOrDefault(existsPredicate.Id)?.ScalarSubquery;

    public InPredicate? TryGetInPredicate(BooleanExpression booleanExpression) =>
        inPredicateByBaseId.GetValueOrDefault(booleanExpression.Id);

    public ScalarExpression? TryGetInPredicateExpression(InPredicate inPredicate)
    {
        return inPredicateExpressionLinkByOwnerId.TryGetValue(inPredicate.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarSubquery? TryGetInPredicateSubquery(InPredicate inPredicate) =>
        inPredicateSubqueryLinkByOwnerId.GetValueOrDefault(inPredicate.Id)?.ScalarSubquery;

    public IReadOnlyList<ScalarExpression> GetInPredicateValues(InPredicate inPredicate) =>
        GetOrderedScalarExpressions(inPredicateValuesByOwnerId, inPredicate.Id,
            static item => item.Ordinal, static item => item.ScalarExpression);

    public SubqueryComparisonPredicate? TryGetSubqueryComparisonPredicate(BooleanExpression booleanExpression) =>
        subqueryComparisonPredicateByBaseId.GetValueOrDefault(booleanExpression.Id);

    public ScalarExpression? TryGetSubqueryComparisonPredicateExpression(SubqueryComparisonPredicate subqueryComparisonPredicate)
    {
        return subqueryComparisonPredicateExpressionLinkByOwnerId.TryGetValue(subqueryComparisonPredicate.Id, out var link)
            ? scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id)
            : null;
    }

    public ScalarSubquery? TryGetSubqueryComparisonPredicateSubquery(SubqueryComparisonPredicate subqueryComparisonPredicate) =>
        subqueryComparisonPredicateSubqueryLinkByOwnerId.GetValueOrDefault(subqueryComparisonPredicate.Id)?.ScalarSubquery;

    private IReadOnlyList<ScalarExpression> GetOrderedScalarExpressions<T>(
        IReadOnlyDictionary<string, List<T>> itemsByOwnerId,
        string ownerId,
        Func<T, string?> ordinal,
        Func<T, ScalarExpression?> expression)
    {
        if (!itemsByOwnerId.TryGetValue(ownerId, out var items))
        {
            return [];
        }

        return items
            .OrderBy(item => ParseOrdinal(ordinal(item)))
            .Select(item =>
            {
                var scalarExpressionId = expression(item)?.Id;
                return string.IsNullOrWhiteSpace(scalarExpressionId)
                    ? null
                    : scalarExpressionById.GetValueOrDefault(scalarExpressionId);
            })
            .Where(item => item is not null)
            .Cast<ScalarExpression>()
            .ToArray();
    }

    private ScalarExpression? TryGetScalarExpressionFromValueExpressionId(string valueExpressionId)
    {
        var valueExpression = model.ValueExpressionList
            .FirstOrDefault(item => string.Equals(item.Id, valueExpressionId, StringComparison.Ordinal));
        if (valueExpression is null)
        {
            return null;
        }

        var primaryExpression = model.PrimaryExpressionList
            .FirstOrDefault(item => string.Equals(item.Id, valueExpression.PrimaryExpression.Id, StringComparison.Ordinal));
        if (primaryExpression is null)
        {
            return null;
        }

        return scalarExpressionById.GetValueOrDefault(primaryExpression.ScalarExpression.Id);
    }
}
