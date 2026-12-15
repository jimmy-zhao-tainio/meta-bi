using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private sealed record QueryFilterEvidence(IReadOnlyList<FilterPredicateEvidence> Predicates, bool IsComplete);

    private sealed partial class TransformScriptEvidenceExtractor
    {
        private QueryFilterEvidence CollectQueryFilterPredicates(
            QuerySpecification? query,
            JoinSyntax join,
            ScriptScanResult scan)
        {
            if (query is null || FromTables(query) is not [var table] ||
                navigation.TryGetJoin(table)?.Reference != join.Reference)
            {
                return new QueryFilterEvidence([], false);
            }

            var first = GetPhysicalJoinInput(join.First.Id, scan);
            var second = GetPhysicalJoinInput(join.Second.Id, scan);
            if (first is null || second is null || string.Equals(first.ObjectName, second.ObjectName, StringComparison.OrdinalIgnoreCase))
            {
                return new QueryFilterEvidence([], false);
            }

            if (!navigation.HasWhereClause(query))
            {
                return new QueryFilterEvidence([], true);
            }

            if (navigation.TryGetWhereSearchCondition(query) is not { } condition ||
                !rowsetConditions.ContainsKey(condition.Id))
            {
                return new QueryFilterEvidence([], false);
            }

            var observations = new List<FilterPredicateEvidence>();
            var complete = true;
            var visited = new HashSet<string>(StringComparer.Ordinal);
            foreach (var term in navigation.GetConjuncts(condition))
            {
                if (visited.Add(term.Id) && ResolveFilterConjunct(term, first, second, scan) is { } observation)
                    observations.Add(observation);
                else
                    complete = false;
            }
            return new QueryFilterEvidence(observations, complete);
        }

        private FilterPredicateEvidence? ResolveFilterConjunct(
            BooleanExpression predicate,
            PhysicalJoinInput first,
            PhysicalJoinInput second,
            ScriptScanResult scan)
        {
            if (navigation.TryGetBooleanIsNullExpression(predicate) is { } isNull
                && navigation.TryGetBooleanIsNullExpressionOperand(isNull) is { } value)
            {
                var operand = ResolvePhysicalOperand(value.Id, first, second, scan);
                if (operand is not null)
                {
                    var operation = string.Equals(isNull.IsNot, "true", StringComparison.OrdinalIgnoreCase)
                        ? "IS NOT NULL" : "IS NULL";
                    return new FilterPredicateEvidence
                    {
                        BaseObjectName = operand.Input.ObjectName,
                        PredicateSignature = SignaturePart(operand.Column) + operation,
                        PredicateDisplay = ResolveScalarExpressionDisplay(value) + " " + operation,
                    };
                }

                return null;
            }

            if (navigation.TryGetBooleanComparisonExpression(predicate) is not { } comparison
                || navigation.TryGetBooleanComparisonExpressionOperands(comparison) is not { First: { } left, Second: { } right })
            {
                return null;
            }

            return ResolveColumnLiteralFilter(left, comparison.ComparisonType, right, first, second, scan)
                ?? ResolveColumnLiteralFilter(right, ReverseComparison(comparison.ComparisonType), left, first, second, scan);
        }

        private FilterPredicateEvidence? ResolveColumnLiteralFilter(
            ScalarExpression columnExpression,
            string? comparison,
            ScalarExpression literalExpression,
            PhysicalJoinInput first,
            PhysicalJoinInput second,
            ScriptScanResult scan)
        {
            var operation = comparison switch
            {
                "Equals" => "=",
                "GreaterThan" => ">",
                "GreaterThanOrEqualTo" => ">=",
                "LessThan" => "<",
                "LessThanOrEqualTo" => "<=",
                "NotEqualToBrackets" => "<>",
                _ => null,
            };
            if (operation is null
                || !primaryExpressionByScalarExpressionId.TryGetValue(literalExpression.Id, out var primary)
                || !literalByPrimaryExpressionId.TryGetValue(primary.Id, out var literal)
                || !TryFormatFilterLiteral(literal, out var literalDisplay))
            {
                return null;
            }

            var operand = ResolvePhysicalOperand(columnExpression.Id, first, second, scan);
            return operand is null ? null : new FilterPredicateEvidence
            {
                BaseObjectName = operand.Input.ObjectName,
                PredicateSignature = SignaturePart(operand.Column) + SignaturePart(operation) + SignaturePart(literalDisplay),
                PredicateDisplay = $"{ResolveScalarExpressionDisplay(columnExpression)} {operation} {literalDisplay}",
            };
        }

        private static string? ReverseComparison(string? comparison) => comparison switch
        {
            "GreaterThan" => "LessThan",
            "GreaterThanOrEqualTo" => "LessThanOrEqualTo",
            "LessThan" => "GreaterThan",
            "LessThanOrEqualTo" => "GreaterThanOrEqualTo",
            _ => comparison,
        };

        private bool TryFormatFilterLiteral(Literal literal, out string display)
        {
            if (literal.LiteralType == "String" && stringLiteralByLiteralId.TryGetValue(literal.Id, out var shape))
            {
                var prefix = string.Equals(shape.IsNational, "true", StringComparison.OrdinalIgnoreCase) ? "N" : string.Empty;
                display = prefix + "'" + (literal.Value ?? string.Empty).Replace("'", "''", StringComparison.Ordinal) + "'";
                return true;
            }

            if (literal.LiteralType is "Integer" or "Numeric" or "Real" && literal.Value is { Length: > 0 } number)
            {
                display = number;
                return true;
            }

            display = string.Empty;
            return false;
        }
    }
}
