namespace MetaTransformScript;

public sealed partial class TransformScriptNavigator
{
    public bool HasCollation(ScalarExpression expression) => collatedScalarExpressions.Contains(expression.Id);

    public BooleanExpression UnwrapParentheses(BooleanExpression expression)
    {
        var remaining = booleanParenthesisExpressionByBaseId.Count;
        while (TryGetBooleanParenthesisExpression(expression) is { } wrapper &&
               TryGetBooleanParenthesisExpressionOperand(wrapper) is { } inner)
        {
            if (remaining-- == 0)
                throw new InvalidOperationException($"Boolean expression '{expression.Id}' has a cycle in its parentheses.");
            expression = inner;
        }
        return expression;
    }

    public ScalarExpression? TryGetParenthesisExpressionOperand(ScalarExpression expression) =>
        TryGetParenthesisExpression(expression) is { } wrapper ? TryGetParenthesisExpressionOperand(wrapper) : null;

    /// <summary>Remove plain grouping only. A COLLATE clause belongs to the enclosing expression.</summary>
    public ScalarExpression UnwrapParentheses(ScalarExpression expression)
    {
        var remaining = parenthesisExpressionByPrimaryExpressionId.Count;
        while (!HasCollation(expression) && TryGetParenthesisExpressionOperand(expression) is { } inner)
        {
            if (remaining-- == 0)
                throw new InvalidOperationException($"Scalar expression '{expression.Id}' has a cycle in its parentheses.");
            expression = inner;
        }
        return expression;
    }

    /// <summary>Follow grouping to one SELECT. Callers that need each wrapper's query modifiers must visit them individually.</summary>
    public QuerySpecification? TryGetUnwrappedQuerySpecification(string? queryExpressionId)
    {
        var remaining = queryParenthesisExpressionByQueryExpressionId.Count;
        while (queryExpressionId != null && TryGetQueryParenthesisExpression(queryExpressionId) is { } wrapper)
        {
            if (remaining-- == 0) return null;
            queryExpressionId = TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper);
        }
        return queryExpressionId == null ? null : TryGetQuerySpecification(queryExpressionId);
    }

    public QueryParenthesisExpression? TryGetQueryParenthesisExpression(string queryExpressionId) =>
        queryParenthesisExpressionByQueryExpressionId.GetValueOrDefault(queryExpressionId);

    public string? TryGetQueryParenthesisExpressionInnerQueryExpressionId(QueryParenthesisExpression queryParenthesisExpression)
    {
        return queryParenthesisExpressionQueryExpressionLinkByOwnerId.TryGetValue(queryParenthesisExpression.Id, out var link)
            ? link.QueryExpression.Id
            : null;
    }

    public TableReference? TryGetJoinParenthesisInnerJoinReference(TableReference tableReference)
    {
        if (!joinParenthesisTableReferenceByTableReferenceId.TryGetValue(tableReference.Id, out var joinParenthesis))
        {
            return null;
        }

        return joinParenthesisTableReferenceJoinLinkByOwnerId.TryGetValue(joinParenthesis.Id, out var link)
            ? tableReferenceById.GetValueOrDefault(link.TableReference.Id)
            : null;
    }
}
