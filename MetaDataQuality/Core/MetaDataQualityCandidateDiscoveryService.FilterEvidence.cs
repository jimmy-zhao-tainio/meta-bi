using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private sealed record QueryFilterEvidence(IReadOnlyList<FilterPredicateEvidence> Predicates, bool IsComplete);

    private sealed partial class TransformScriptEvidenceExtractor
    {
        private QueryFilterEvidence CollectQueryFilterPredicates(
            string querySpecificationId,
            string joinTableReferenceId,
            string firstTableReferenceId,
            string secondTableReferenceId,
            ScriptScanResult scan)
        {
            var from = GetOrderedFromTableReferenceIds(querySpecificationId);
            if (from.Count != 1 || from[0] != joinTableReferenceId)
            {
                return new QueryFilterEvidence([], false);
            }

            var first = GetPhysicalJoinInput(firstTableReferenceId, scan);
            var second = GetPhysicalJoinInput(secondTableReferenceId, scan);
            if (first is null || second is null || string.Equals(first.ObjectName, second.ObjectName, StringComparison.OrdinalIgnoreCase))
            {
                return new QueryFilterEvidence([], false);
            }

            if (!whereClauseLinkByQuerySpecificationId.ContainsKey(querySpecificationId))
            {
                return new QueryFilterEvidence([], true);
            }

            if (!TryResolveWhereBooleanExpressionId(querySpecificationId, out var conditionId))
            {
                return new QueryFilterEvidence([], false);
            }

            var observations = new List<FilterPredicateEvidence>();
            var complete = CollectFilterConjuncts(conditionId, first, second, scan,
                new HashSet<string>(StringComparer.Ordinal), observations);
            return new QueryFilterEvidence(observations, complete);
        }

        private bool TryResolveWhereBooleanExpressionId(string querySpecificationId, out string whereBooleanExpressionId)
        {
            whereBooleanExpressionId = string.Empty;
            if (!whereClauseLinkByQuerySpecificationId.TryGetValue(querySpecificationId, out var whereClause)
                || !whereClauseSearchConditionByWhereClauseId.TryGetValue(whereClause.WhereClause.Id, out var condition))
            {
                return false;
            }

            whereBooleanExpressionId = condition.BooleanExpression.Id;
            return !string.IsNullOrWhiteSpace(whereBooleanExpressionId);
        }

        private bool CollectFilterConjuncts(
            string predicateId,
            PhysicalJoinInput first,
            PhysicalJoinInput second,
            ScriptScanResult scan,
            HashSet<string> visited,
            List<FilterPredicateEvidence> observations)
        {
            if (!visited.Add(predicateId))
            {
                return false;
            }

            if (TryGetParenthesizedBooleanExpressionId(predicateId, out var inner))
            {
                return CollectFilterConjuncts(inner, first, second, scan, visited, observations);
            }

            if (booleanBinaryByBooleanExpressionId.TryGetValue(predicateId, out var binary)
                && binary.BinaryExpressionType == "And"
                && booleanBinaryFirstByOwnerId.TryGetValue(binary.Id, out var left)
                && booleanBinarySecondByOwnerId.TryGetValue(binary.Id, out var right))
            {
                var leftComplete = CollectFilterConjuncts(left.BooleanExpression.Id, first, second, scan, visited, observations);
                var rightComplete = CollectFilterConjuncts(right.BooleanExpression.Id, first, second, scan, visited, observations);
                return leftComplete && rightComplete;
            }

            var observation = ResolveFilterConjunct(predicateId, first, second, scan);
            if (observation is null)
            {
                return false;
            }

            observations.Add(observation);
            return true;
        }

        private FilterPredicateEvidence? ResolveFilterConjunct(
            string predicateId,
            PhysicalJoinInput first,
            PhysicalJoinInput second,
            ScriptScanResult scan)
        {
            if (booleanIsNullByBooleanExpressionId.TryGetValue(predicateId, out var isNull)
                && booleanIsNullExpressionLinkByOwnerId.TryGetValue(isNull.Id, out var link))
            {
                var operand = ResolvePhysicalOperand(link.ScalarExpression.Id, first, second, scan);
                if (operand is not null)
                {
                    var operation = string.Equals(isNull.IsNot, "true", StringComparison.OrdinalIgnoreCase)
                        ? "IS NOT NULL" : "IS NULL";
                    return new FilterPredicateEvidence
                    {
                        BaseObjectName = operand.Input.ObjectName,
                        PredicateSignature = SignaturePart(operand.Column) + operation,
                        PredicateDisplay = ResolveScalarExpressionDisplay(link.ScalarExpression.Id) + " " + operation,
                    };
                }

                return null;
            }

            if (!booleanComparisonByBooleanExpressionId.TryGetValue(predicateId, out var comparison)
                || !booleanComparisonFirstByOwnerId.TryGetValue(comparison.Id, out var left)
                || !booleanComparisonSecondByOwnerId.TryGetValue(comparison.Id, out var right))
            {
                return null;
            }

            var leftId = left.ScalarExpression.Id;
            var rightId = right.ScalarExpression.Id;
            return ResolveColumnLiteralFilter(leftId, comparison.ComparisonType, rightId, first, second, scan)
                ?? ResolveColumnLiteralFilter(rightId, ReverseComparison(comparison.ComparisonType), leftId, first, second, scan);
        }

        private FilterPredicateEvidence? ResolveColumnLiteralFilter(
            string columnExpressionId,
            string? comparison,
            string literalExpressionId,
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
                || !primaryExpressionByScalarExpressionId.TryGetValue(literalExpressionId, out var primary)
                || !literalByPrimaryExpressionId.TryGetValue(primary.Id, out var literal)
                || !TryFormatFilterLiteral(literal, out var literalDisplay))
            {
                return null;
            }

            var operand = ResolvePhysicalOperand(columnExpressionId, first, second, scan);
            return operand is null ? null : new FilterPredicateEvidence
            {
                BaseObjectName = operand.Input.ObjectName,
                PredicateSignature = SignaturePart(operand.Column) + SignaturePart(operation) + SignaturePart(literalDisplay),
                PredicateDisplay = $"{ResolveScalarExpressionDisplay(columnExpressionId)} {operation} {literalDisplay}",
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
