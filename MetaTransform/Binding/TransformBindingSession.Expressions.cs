using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaTransform.Binding;

internal sealed partial class TransformBindingSession
{
    private void BindScalarExpression(
        ScalarExpression scalarExpression,
        BindingScope scope,
        RuntimeRowset? inputRowset,
        RuntimeGroupingContext? groupingContext,
        bool withinAggregate)
    {
        var binaryExpression = navigator.TryGetBinaryExpression(scalarExpression);
        if (binaryExpression is not null)
        {
            var operands = navigator.TryGetBinaryExpressionOperands(binaryExpression);
            if (operands is not null)
            {
                if (operands.Value.First is not null)
                {
                    BindScalarExpression(operands.Value.First, scope, inputRowset, groupingContext, withinAggregate);
                }

                if (operands.Value.Second is not null)
                {
                    BindScalarExpression(operands.Value.Second, scope, inputRowset, groupingContext, withinAggregate);
                }
            }

            return;
        }

        var unaryExpression = navigator.TryGetUnaryExpression(scalarExpression);
        if (unaryExpression is not null)
        {
            var operand = navigator.TryGetUnaryExpressionOperand(unaryExpression);
            if (operand is not null)
            {
                BindScalarExpression(operand, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        var directColumnReference = navigator.TryGetDirectColumnReference(scalarExpression);
        if (directColumnReference is not null)
        {
            var boundColumnReference = BindColumnReference(directColumnReference, scope, groupingContext, withinAggregate);
            if (boundColumnReference is not null)
            {
                boundColumnReferences.Add(boundColumnReference);
            }

            return;
        }

        var parenthesisExpression = navigator.TryGetParenthesisExpression(scalarExpression);
        if (parenthesisExpression is not null)
        {
            var operand = navigator.TryGetParenthesisExpressionOperand(parenthesisExpression);
            if (operand is not null)
            {
                BindScalarExpression(operand, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        var scalarSubquery = navigator.TryGetScalarSubquery(scalarExpression);
        if (scalarSubquery is not null)
        {
            BindScalarSubquery(scalarSubquery, scope, inputRowset);
            return;
        }

        var functionCall = navigator.TryGetFunctionCall(scalarExpression);
        if (functionCall is not null)
        {
            var isAggregate = IsAggregateFunctionCall(functionCall);
            if (navigator.HasFunctionCallCallTarget(functionCall))
            {
                var callTargetParts = navigator.GetFunctionCallCallTargetParts(functionCall);
                if (callTargetParts.Count == 0)
                {
                    issues.Add(new TransformBindingIssue(
                        "UnsupportedFunctionCallTargetShape",
                        $"Function call '{functionCall.Id}' uses a call target shape that is not yet supported by binding.",
                        functionCall.Id));
                }
                else if (ShouldBindFunctionCallTarget(callTargetParts, scope))
                {
                    var boundCallTarget = BindColumnReferenceFromIdentifierParts(
                        callTargetParts,
                        $"{functionCall.Id}:call-target",
                        scope,
                        groupingContext,
                        withinAggregate || isAggregate);
                    if (boundCallTarget is not null)
                    {
                        boundColumnReferences.Add(boundCallTarget);
                    }
                }
            }

            var functionParameters = navigator.GetFunctionCallParameters(functionCall);
            for (var parameterOrdinal = 0; parameterOrdinal < functionParameters.Count; parameterOrdinal++)
            {
                var parameter = functionParameters[parameterOrdinal];
                if (ShouldSkipFunctionCallParameterBinding(functionCall, parameter, parameterOrdinal))
                {
                    continue;
                }

                BindScalarExpression(parameter, scope, inputRowset, groupingContext, withinAggregate || isAggregate);
            }

            BindFunctionCallWindowClauses(functionCall, scope, inputRowset, groupingContext);
            BindKnownScalarFunctionBody(functionCall);

            return;
        }

        if (navigator.TryGetParameterlessCall(scalarExpression) is not null)
        {
            return;
        }

        if (navigator.TryGetNextValueForExpression(scalarExpression) is not null)
        {
            return;
        }

        if (navigator.IsValueExpression(scalarExpression))
        {
            return;
        }

        var coalesceExpression = navigator.TryGetCoalesceExpression(scalarExpression);
        if (coalesceExpression is not null)
        {
            foreach (var expression in navigator.GetCoalesceExpressions(coalesceExpression))
            {
                BindScalarExpression(expression, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        if (navigator.TryGetIntrinsicArguments(scalarExpression) is { } arguments)
        {
            foreach (var argument in arguments)
                BindScalarExpression(argument, scope, inputRowset, groupingContext, withinAggregate);
            return;
        }

        if (navigator.TryGetConditional(scalarExpression) is { } choice)
        {
            BindValue(choice.Input);
            foreach (var branch in choice.Branches)
            {
                if (branch.Predicate is { } predicate)
                    BindBooleanExpression(predicate, scope, inputRowset, groupingContext, withinAggregate);
                BindValue(branch.Match);
                BindValue(branch.Result);
            }
            BindValue(choice.ElseExpression);
            return;

            void BindValue(ScalarExpression? value)
            {
                if (value is not null)
                    BindScalarExpression(value, scope, inputRowset, groupingContext, withinAggregate);
            }
        }

        issues.Add(new TransformBindingIssue(
            "UnsupportedScalarExpressionShape",
            $"ScalarExpression '{scalarExpression.Id}' is not yet supported by binding traversal.",
            scalarExpression.Id));
    }

    private void BindBooleanExpression(
        BooleanExpression booleanExpression,
        BindingScope scope,
        RuntimeRowset? inputRowset,
        RuntimeGroupingContext? groupingContext,
        bool withinAggregate = false)
    {
        var booleanBinaryExpression = navigator.TryGetBooleanBinaryExpression(booleanExpression);
        if (booleanBinaryExpression is not null)
        {
            var children = navigator.TryGetBooleanBinaryExpressionChildren(booleanBinaryExpression);
            if (children is not null)
            {
                if (children.Value.First is not null)
                {
                    BindBooleanExpression(children.Value.First, scope, inputRowset, groupingContext, withinAggregate);
                }

                if (children.Value.Second is not null)
                {
                    BindBooleanExpression(children.Value.Second, scope, inputRowset, groupingContext, withinAggregate);
                }
            }

            return;
        }

        var booleanNotExpression = navigator.TryGetBooleanNotExpression(booleanExpression);
        if (booleanNotExpression is not null)
        {
            var operand = navigator.TryGetBooleanNotExpressionOperand(booleanNotExpression);
            if (operand is not null)
            {
                BindBooleanExpression(operand, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        var booleanParenthesisExpression = navigator.TryGetBooleanParenthesisExpression(booleanExpression);
        if (booleanParenthesisExpression is not null)
        {
            var operand = navigator.TryGetBooleanParenthesisExpressionOperand(booleanParenthesisExpression);
            if (operand is not null)
            {
                BindBooleanExpression(operand, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        if (navigator.TryGetComparisonOperands(booleanExpression) is { } operands)
        {
            if (operands.First is { } first)
                BindScalarExpression(first, scope, inputRowset, groupingContext, withinAggregate);
            if (operands.Second is { } second)
                BindScalarExpression(second, scope, inputRowset, groupingContext, withinAggregate);
            if (operands.Third is { } third)
                BindScalarExpression(third, scope, inputRowset, groupingContext, withinAggregate);
            return;
        }

        var booleanIsNullExpression = navigator.TryGetBooleanIsNullExpression(booleanExpression);
        if (booleanIsNullExpression is not null)
        {
            var operand = navigator.TryGetBooleanIsNullExpressionOperand(booleanIsNullExpression);
            if (operand is not null)
            {
                BindScalarExpression(operand, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        var fullTextPredicate = navigator.TryGetFullTextPredicate(booleanExpression);
        if (fullTextPredicate is not null)
        {
            foreach (var column in navigator.GetFullTextPredicateColumns(fullTextPredicate))
            {
                var boundColumnReference = BindColumnReference(column, scope, groupingContext, withinAggregate);
                if (boundColumnReference is not null)
                {
                    boundColumnReferences.Add(boundColumnReference);
                }
            }

            var valueExpression = navigator.TryGetFullTextPredicateValueExpression(fullTextPredicate);
            if (valueExpression is not null)
            {
                BindScalarExpression(valueExpression, scope, inputRowset, groupingContext, withinAggregate);
            }

            return;
        }

        var existsPredicate = navigator.TryGetExistsPredicate(booleanExpression);
        if (existsPredicate is not null)
        {
            var subquery = navigator.TryGetExistsPredicateSubquery(existsPredicate);
            if (subquery is not null)
            {
                BindPredicateSubquery(subquery, scope, inputRowset, existsPredicate.Id, requireSingleColumn: false);
            }

            return;
        }

        var inPredicate = navigator.TryGetInPredicate(booleanExpression);
        if (inPredicate is not null)
        {
            var expression = navigator.TryGetInPredicateExpression(inPredicate);
            if (expression is not null)
            {
                BindScalarExpression(expression, scope, inputRowset, groupingContext, withinAggregate);
            }

            foreach (var value in navigator.GetInPredicateValues(inPredicate))
            {
                BindScalarExpression(value, scope, inputRowset, groupingContext, withinAggregate);
            }

            var subquery = navigator.TryGetInPredicateSubquery(inPredicate);
            if (subquery is not null)
            {
                BindPredicateSubquery(subquery, scope, inputRowset, inPredicate.Id, requireSingleColumn: true);
            }

            return;
        }

        var subqueryComparisonPredicate = navigator.TryGetSubqueryComparisonPredicate(booleanExpression);
        if (subqueryComparisonPredicate is not null)
        {
            var expression = navigator.TryGetSubqueryComparisonPredicateExpression(subqueryComparisonPredicate);
            if (expression is not null)
            {
                BindScalarExpression(expression, scope, inputRowset, groupingContext, withinAggregate);
            }

            var subquery = navigator.TryGetSubqueryComparisonPredicateSubquery(subqueryComparisonPredicate);
            if (subquery is not null)
            {
                BindPredicateSubquery(subquery, scope, inputRowset, subqueryComparisonPredicate.Id, requireSingleColumn: true);
            }

            return;
        }

        issues.Add(new TransformBindingIssue(
            "UnsupportedBooleanExpressionShape",
            $"BooleanExpression '{booleanExpression.Id}' is not yet supported by binding traversal.",
            booleanExpression.Id));
    }

    private bool IsAggregateFunctionCall(FunctionCall functionCall)
    {
        if (navigator.HasFunctionCallCallTarget(functionCall) || navigator.HasFunctionCallOverClause(functionCall))
        {
            return false;
        }

        var functionName = navigator.TryGetFunctionCallName(functionCall);
        if (string.IsNullOrWhiteSpace(functionName))
        {
            return false;
        }

        return functionName.Trim().ToUpperInvariant() switch
        {
            "APPROX_COUNT_DISTINCT" => true,
            "AVG" => true,
            "CHECKSUM_AGG" => true,
            "COUNT" => true,
            "COUNT_BIG" => true,
            "GROUPING" => true,
            "GROUPING_ID" => true,
            "MAX" => true,
            "MIN" => true,
            "STDEV" => true,
            "STDEVP" => true,
            "STDDEV_SAMP" => true,
            "STDDEV_POP" => true,
            "STRING_AGG" => true,
            "SUM" => true,
            "VAR" => true,
            "VARP" => true,
            "VAR_SAMP" => true,
            "VAR_POP" => true,
            _ => false
        };
    }

    private void BindKnownScalarFunctionBody(FunctionCall functionCall)
    {
        var scalarFunctionScript = navigator.TryResolveScalarFunctionTransformScript(functionCall);
        if (scalarFunctionScript is null ||
            !boundScalarFunctionBodyScriptIds.Add(scalarFunctionScript.Id))
        {
            return;
        }

        var returnExpression = navigator.TryGetScalarFunctionReturnExpression(scalarFunctionScript);
        if (returnExpression is null)
        {
            issues.Add(new TransformBindingIssue(
                "ScalarFunctionReturnExpressionMissing",
                $"Scalar function transform script '{scalarFunctionScript.Name}' is missing its modeled return expression.",
                scalarFunctionScript.Id));
            return;
        }

        var caller = scriptScope;
        try
        {
            scriptScope = new ScriptScope(navigator.GetTransformScriptFunctionParameterNames(scalarFunctionScript));
            BindScalarExpression(returnExpression, BindingScope.Empty, inputRowset: null, groupingContext: null, withinAggregate: false);
        }
        finally
        {
            scriptScope = caller;
        }
    }

    private bool ShouldBindFunctionCallTarget(IReadOnlyList<string> callTargetParts, BindingScope scope)
    {
        if (callTargetParts.Count == 0)
        {
            return false;
        }

        var visibleSources = scope.VisibleTableSources;

        if (callTargetParts.Count == 1)
        {
            return visibleSources
                .SelectMany(source => source.Rowset.Columns)
                .Any(column => string.Equals(column.Name, callTargetParts[0], StringComparison.OrdinalIgnoreCase));
        }

        return visibleSources
            .Any(source => string.Equals(source.ExposedName, callTargetParts[0], StringComparison.OrdinalIgnoreCase));
    }

    private bool ShouldSkipFunctionCallParameterBinding(FunctionCall functionCall, ScalarExpression parameter, int parameterOrdinal)
    {
        var directColumnReference = navigator.TryGetDirectColumnReference(parameter);
        if (directColumnReference is null || navigator.HasFunctionCallCallTarget(functionCall))
        {
            return false;
        }

        var functionName = navigator.TryGetFunctionCallName(functionCall);
        if (string.IsNullOrWhiteSpace(functionName))
        {
            return false;
        }

        var normalizedFunctionName = functionName.Trim().ToUpperInvariant();
        var parts = navigator.GetColumnReferenceParts(directColumnReference);

        if (parameterOrdinal == 0 &&
            SqlServerDatePart.IsFunction(normalizedFunctionName) && IsDatePartIdentifier(parts))
        {
            return true;
        }

        if (parts.Count != 0)
        {
            return false;
        }

        return normalizedFunctionName switch
        {
            "COUNT" => true,
            "COUNT_BIG" => true,
            _ => false
        };
    }

    private bool IsDatePartArgument(ScalarExpression parameter) =>
        navigator.TryGetDirectColumnReference(parameter) is { } reference &&
        IsDatePartIdentifier(navigator.GetColumnReferenceParts(reference));

    private static bool IsDatePartIdentifier(IReadOnlyList<string> parts) =>
        parts.Count == 1 && SqlServerDatePart.IsKeyword(parts[0]);

    private void BindScalarSubquery(
        ScalarSubquery scalarSubquery,
        BindingScope scope,
        RuntimeRowset? inputRowset)
    {
        BindPredicateSubquery(scalarSubquery, scope, inputRowset, scalarSubquery.Id, requireSingleColumn: true);
    }

    private void BindPredicateSubquery(
        ScalarSubquery scalarSubquery,
        BindingScope scope,
        RuntimeRowset? inputRowset,
        string syntaxId,
        bool requireSingleColumn)
    {
        var queryExpressionId = navigator.TryGetScalarSubqueryQueryExpressionId(scalarSubquery);
        if (string.IsNullOrWhiteSpace(queryExpressionId))
        {
            issues.Add(new TransformBindingIssue(
                "ScalarSubqueryQueryExpressionMissing",
                $"ScalarSubquery '{scalarSubquery.Id}' is missing its inner query expression.",
                syntaxId));
            return;
        }

        var subqueryBinding = BindQueryExpression(
            queryExpressionId,
            $"{queryExpressionId}:output-rowset",
            $"Subquery:{scalarSubquery.Id}",
            null,
            int.MaxValue,
            scope,
            inputRowset,
            ["Value"]);

        if (subqueryBinding is null)
        {
            return;
        }

        if (requireSingleColumn && subqueryBinding.OutputRowset.Columns.Count != 1)
        {
            issues.Add(new TransformBindingIssue(
                "SubqueryOutputColumnCountMismatch",
                $"Subquery '{scalarSubquery.Id}' produces {subqueryBinding.OutputRowset.Columns.Count} columns where binding currently requires exactly one.",
                syntaxId));
        }
    }
}
