using System;
using System.Linq;

namespace MetaTransformScript;

public sealed partial class TransformScriptNavigator
{
    public OrderByClause? TryGetFunctionCallWithinGroupOrderByClause(FunctionCall functionCall)
    {
        var link = model.FunctionCallWithinGroupOrderByClauseLinkList
            .FirstOrDefault(item => string.Equals(item.FunctionCall.Id, functionCall.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.OrderByClauseList.FirstOrDefault(item => string.Equals(item.Id, link.OrderByClause.Id, StringComparison.Ordinal));
    }

    public OverClause? TryGetFunctionCallOverClause(FunctionCall functionCall)
    {
        return functionCallOverClauseLinkByOwnerId.TryGetValue(functionCall.Id, out var link)
            ? model.OverClauseList.FirstOrDefault(item => string.Equals(item.Id, link.OverClause.Id, StringComparison.Ordinal))
            : null;
    }

    public WindowClause? TryGetWindowClause(QuerySpecification querySpecification)
    {
        var link = model.QuerySpecificationWindowClauseLinkList
            .FirstOrDefault(item => string.Equals(item.QuerySpecification.Id, querySpecification.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.WindowClauseList.FirstOrDefault(item => string.Equals(item.Id, link.WindowClause.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<WindowDefinition> GetWindowDefinitions(WindowClause windowClause)
    {
        return model.WindowClauseWindowDefinitionItemList
            .Where(item => string.Equals(item.WindowClause.Id, windowClause.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => model.WindowDefinitionList.FirstOrDefault(value => string.Equals(value.Id, item.WindowDefinition.Id, StringComparison.Ordinal)))
            .Where(item => item is not null)
            .Cast<WindowDefinition>()
            .ToArray();
    }

    public Identifier? TryGetOverClauseWindowName(OverClause overClause) =>
        windowNameByOverClauseId.GetValueOrDefault(overClause.Id);

    public IReadOnlyList<ScalarExpression> GetOverClausePartitions(OverClause overClause)
    {
        return model.OverClausePartitionsItemList
            .Where(item => string.Equals(item.OverClause.Id, overClause.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => scalarExpressionById.GetValueOrDefault(item.ScalarExpression.Id))
            .Where(item => item is not null)
            .Cast<ScalarExpression>()
            .ToArray();
    }

    public OrderByClause? TryGetOverClauseOrderByClause(OverClause overClause)
    {
        var link = model.OverClauseOrderByClauseLinkList
            .FirstOrDefault(item => string.Equals(item.OverClause.Id, overClause.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.OrderByClauseList.FirstOrDefault(item => string.Equals(item.Id, link.OrderByClause.Id, StringComparison.Ordinal));
    }

    public WindowFrameClause? TryGetOverClauseWindowFrameClause(OverClause overClause)
    {
        var link = model.OverClauseWindowFrameClauseLinkList
            .FirstOrDefault(item => string.Equals(item.OverClause.Id, overClause.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.WindowFrameClauseList.FirstOrDefault(item => string.Equals(item.Id, link.WindowFrameClause.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<ScalarExpression> GetWindowDefinitionPartitions(WindowDefinition windowDefinition)
    {
        return model.WindowDefinitionPartitionsItemList
            .Where(item => string.Equals(item.WindowDefinition.Id, windowDefinition.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => scalarExpressionById.GetValueOrDefault(item.ScalarExpression.Id))
            .Where(item => item is not null)
            .Cast<ScalarExpression>()
            .ToArray();
    }

    public OrderByClause? TryGetWindowDefinitionOrderByClause(WindowDefinition windowDefinition)
    {
        var link = model.WindowDefinitionOrderByClauseLinkList
            .FirstOrDefault(item => string.Equals(item.WindowDefinition.Id, windowDefinition.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.OrderByClauseList.FirstOrDefault(item => string.Equals(item.Id, link.OrderByClause.Id, StringComparison.Ordinal));
    }

    public WindowFrameClause? TryGetWindowDefinitionWindowFrameClause(WindowDefinition windowDefinition)
    {
        var link = model.WindowDefinitionWindowFrameClauseLinkList
            .FirstOrDefault(item => string.Equals(item.WindowDefinition.Id, windowDefinition.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.WindowFrameClauseList.FirstOrDefault(item => string.Equals(item.Id, link.WindowFrameClause.Id, StringComparison.Ordinal));
    }

    public IReadOnlyList<ExpressionWithSortOrder> GetOrderByElements(OrderByClause orderByClause)
    {
        return model.OrderByClauseOrderByElementsItemList
            .Where(item => string.Equals(item.OrderByClause.Id, orderByClause.Id, StringComparison.Ordinal))
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .Select(item => model.ExpressionWithSortOrderList.FirstOrDefault(value => string.Equals(value.Id, item.ExpressionWithSortOrder.Id, StringComparison.Ordinal)))
            .Where(item => item is not null)
            .Cast<ExpressionWithSortOrder>()
            .ToArray();
    }

    public ScalarExpression? TryGetExpressionWithSortOrderExpression(ExpressionWithSortOrder expressionWithSortOrder)
    {
        var link = model.ExpressionWithSortOrderExpressionLinkList
            .FirstOrDefault(item => string.Equals(item.ExpressionWithSortOrder.Id, expressionWithSortOrder.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id);
    }

    public WindowDelimiter? TryGetWindowFrameClauseTop(WindowFrameClause windowFrameClause)
    {
        var link = model.WindowFrameClauseTopLinkList
            .FirstOrDefault(item => string.Equals(item.WindowFrameClause.Id, windowFrameClause.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.WindowDelimiterList.FirstOrDefault(item => string.Equals(item.Id, link.WindowDelimiter.Id, StringComparison.Ordinal));
    }

    public WindowDelimiter? TryGetWindowFrameClauseBottom(WindowFrameClause windowFrameClause)
    {
        var link = model.WindowFrameClauseBottomLinkList
            .FirstOrDefault(item => string.Equals(item.WindowFrameClause.Id, windowFrameClause.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : model.WindowDelimiterList.FirstOrDefault(item => string.Equals(item.Id, link.WindowDelimiter.Id, StringComparison.Ordinal));
    }

    public ScalarExpression? TryGetWindowDelimiterOffsetValue(WindowDelimiter windowDelimiter)
    {
        var link = model.WindowDelimiterOffsetValueLinkList
            .FirstOrDefault(item => string.Equals(item.WindowDelimiter.Id, windowDelimiter.Id, StringComparison.Ordinal));
        return link is null
            ? null
            : scalarExpressionById.GetValueOrDefault(link.ScalarExpression.Id);
    }
}
