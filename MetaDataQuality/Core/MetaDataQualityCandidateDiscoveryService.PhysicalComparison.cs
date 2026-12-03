using Bound = MetaTransformBinding;
using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private sealed class BindingEvidence
    {
        private readonly ILookup<(string ScriptId, string ReferenceId), Bound.TableSource> tableSources;
        private readonly ILookup<(string ScriptId, string ReferenceId), Bound.ColumnReference> columnReferences;
        private readonly ILookup<Bound.Rowset, Bound.ValidationSourceRowsetLink> sourceContracts;

        public BindingEvidence(Bound.MetaTransformBindingModel model)
        {
            var validated = model.ValidationList.Select(row => row.TransformBinding).ToHashSet();
            tableSources = model.TableSourceList.Where(row => validated.Contains(row.TransformBinding))
                .ToLookup(row => (row.TransformBinding.MetaTransformScriptTransformScriptId, row.MetaTransformScriptTableReferenceId));
            columnReferences = model.ColumnReferenceList.Where(row => validated.Contains(row.TransformBinding))
                .ToLookup(row => (row.TransformBinding.MetaTransformScriptTransformScriptId, row.MetaTransformScriptColumnReferenceId));
            sourceContracts = model.ValidationSourceRowsetLinkList
                .Where(link => link.Validation.TransformBinding == link.Rowset.TransformBinding)
                .ToLookup(link => link.Rowset);
        }

        public Bound.TableSource? FindTableSource(string scriptId, string referenceId)
            => Unique(tableSources[(scriptId, referenceId)]);

        public Bound.ColumnReference? FindColumnReference(string scriptId, string referenceId)
            => Unique(columnReferences[(scriptId, referenceId)]);

        public Bound.ValidationSourceRowsetLink? FindSourceContract(Bound.Rowset rowset)
            => Unique(sourceContracts[rowset]);

        private static T? Unique<T>(IEnumerable<T> rows) where T : class
        {
            using var enumerator = rows.GetEnumerator();
            if (!enumerator.MoveNext())
            {
                return null;
            }

            var row = enumerator.Current;
            return enumerator.MoveNext() ? null : row;
        }
    }

    private sealed partial class TransformScriptEvidenceExtractor
    {
        private string? TryResolvePhysicalComparison(
            string firstTableReferenceId,
            string secondTableReferenceId,
            string predicateId,
            ScriptScanResult scan,
            IReadOnlyList<EqualityPredicateEvidence> predicates,
            out IReadOnlyList<EqualityPredicateEvidence>? physicalPredicates)
        {
            physicalPredicates = null;
            if (firstTableReferenceId == secondTableReferenceId)
            {
                return "The join must refer to two distinct table occurrences.";
            }

            var first = GetPhysicalJoinInput(firstTableReferenceId, scan, out var firstReason);
            if (first is null)
            {
                return $"The first join input is unsupported. {firstReason}";
            }

            var second = GetPhysicalJoinInput(secondTableReferenceId, scan, out var secondReason);
            if (second is null)
            {
                return $"The second join input is unsupported. {secondReason}";
            }

            if (predicates.Count == 0 || !IsConjunctionOfEqualities(predicateId, new HashSet<string>(StringComparer.Ordinal)))
            {
                return "The complete join condition is not a conjunction of equality comparisons.";
            }

            var resolved = new List<EqualityPredicateEvidence>(predicates.Count);
            foreach (var predicate in predicates)
            {
                var firstOperand = ResolvePhysicalOperand(predicate.FirstExpressionId, first, second, scan);
                var secondOperand = ResolvePhysicalOperand(predicate.SecondExpressionId, first, second, scan);
                if (firstOperand is null || secondOperand is null || firstOperand.Input == secondOperand.Input)
                {
                    return "Each equality must compare two direct columns, one from each immediate join input.";
                }

                var left = firstOperand.Input == first ? firstOperand : secondOperand;
                var right = firstOperand.Input == second ? firstOperand : secondOperand;
                resolved.Add(predicate with
                {
                    FirstJoinInputColumnName = left.Column,
                    SecondJoinInputColumnName = right.Column,
                    FirstJoinInputObjectName = first.ObjectName,
                    SecondJoinInputObjectName = second.ObjectName,
                    FirstJoinInputObjectIdentifierParts = first.IdentifierParts,
                    SecondJoinInputObjectIdentifierParts = second.IdentifierParts,
                });
            }

            physicalPredicates = resolved;
            return null;
        }

        private PhysicalJoinInput? GetPhysicalJoinInput(
            string tableReferenceId,
            ScriptScanResult scan) => GetPhysicalJoinInput(tableReferenceId, scan, out _);

        private PhysicalJoinInput? GetPhysicalJoinInput(
            string tableReferenceId,
            ScriptScanResult scan,
            out string? unsupportedReason)
        {
            if (!TryResolveNamedTableReference(tableReferenceId, out var namedTableId, out _, out var objectName,
                    out var baseName, out var partCount, out var parts))
            {
                unsupportedReason = "The input is not a direct named SQL object.";
                return null;
            }

            if (partCount is < 1 or > 3
                || parts.Any(part => !IsSupportedIdentifier(part))
                || baseName.StartsWith('#'))
            {
                unsupportedReason = "The object identifier is unsupported for deployment.";
                return null;
            }

            if (sampledNamedTableIds.Contains(namedTableId)
                || hintedTableAliasIds.Contains(tableReferenceWithAliasByTableReferenceId[tableReferenceId].Id))
            {
                unsupportedReason = "The source has table sampling or hints that the check cannot preserve.";
                return null;
            }

            Bound.TableSource? boundSource = null;
            var deployedParts = parts;
            if (scan.BindingEvidence is not null)
            {
                boundSource = scan.BindingEvidence.FindTableSource(scan.ScriptId, tableReferenceId);
                if (boundSource?.Rowset.DerivationKind != "Source")
                {
                    unsupportedReason = "Binding does not identify this occurrence as a direct source rowset.";
                    return null;
                }

                if (boundSource.TransformBinding != boundSource.Rowset.TransformBinding
                    || !TransformScriptSqlIdentifier.TryParseParts(boundSource.Rowset.SqlIdentifier, out var boundParts)
                    || !parts.SequenceEqual(boundParts, StringComparer.Ordinal)
                    || scan.BindingEvidence.FindSourceContract(boundSource.Rowset) is not { } sourceContract
                    || !TransformScriptSqlIdentifier.TryParseParts(sourceContract.ResolvedSqlIdentifier, out var identityParts)
                    || identityParts.Count is not (2 or 3)
                    || identityParts.Any(part => !IsSupportedIdentifier(part)))
                {
                    unsupportedReason = "Binding does not provide a matching validated schema and object for this occurrence.";
                    return null;
                }

                objectName = FormatObjectName(identityParts);
                deployedParts = partCount == 3
                    ? [parts[0], identityParts[^2], identityParts[^1]]
                    : [identityParts[^2], identityParts[^1]];
            }
            else if (partCount == 1)
            {
                unsupportedReason = "A one-part name requires Binding to distinguish a direct source from a scoped rowset and resolve its schema.";
                return null;
            }

            var hasAlias = TryGetTableReferenceAlias(tableReferenceId, out var alias);
            unsupportedReason = null;
            return new PhysicalJoinInput(objectName, deployedParts, parts, hasAlias ? alias : null, boundSource);
        }

        private PhysicalOperand? ResolvePhysicalOperand(
            string scalarExpressionId,
            PhysicalJoinInput first,
            PhysicalJoinInput second,
            ScriptScanResult scan)
        {
            if (!primaryExpressionByScalarExpressionId.TryGetValue(scalarExpressionId, out var primaryExpression)
                || !columnReferenceByPrimaryExpressionId.TryGetValue(primaryExpression.Id, out var columnReference)
                || columnReference.ColumnType != "Regular"
                || !columnReferenceMultiPartByColumnReferenceId.TryGetValue(columnReference.Id, out var multiPartLink)
                || !TryGetMultiPartIdentifierValues(multiPartLink.MultiPartIdentifier.Id, out var parts)
                || parts.Length == 0)
            {
                return null;
            }

            if (scan.BindingEvidence is not null)
            {
                var boundColumn = scan.BindingEvidence.FindColumnReference(scan.ScriptId, columnReference.Id);
                if (boundColumn is null || boundColumn.Column.Rowset != boundColumn.TableSource.Rowset
                    || !IsSupportedIdentifier(boundColumn.Column.Name)
                    || !string.Equals(boundColumn.Column.Name, parts[^1], StringComparison.Ordinal))
                {
                    return null;
                }

                var boundInput = boundColumn.TableSource == first.BoundSource ? first
                    : boundColumn.TableSource == second.BoundSource ? second : null;
                return boundInput is null
                    || (parts.Length > 1 && !MatchesQualifier(boundInput, parts[..^1], StringComparer.OrdinalIgnoreCase))
                    ? null
                    : new PhysicalOperand(boundInput, boundColumn.Column.Name);
            }

            if (parts.Length < 2 || !IsSupportedIdentifier(parts[^1]))
            {
                return null;
            }

            var qualifier = parts[..^1];
            if (MatchesQualifier(first, qualifier, StringComparer.OrdinalIgnoreCase)
                == MatchesQualifier(second, qualifier, StringComparer.OrdinalIgnoreCase))
            {
                return null;
            }

            var input = MatchesQualifier(first, qualifier, StringComparer.Ordinal) ? first
                : MatchesQualifier(second, qualifier, StringComparer.Ordinal) ? second : null;
            return input is null ? null : new PhysicalOperand(input, parts[^1]);
        }

        private static bool MatchesQualifier(PhysicalJoinInput input, string[] qualifier, StringComparer comparer)
        {
            if (input.Alias is not null)
            {
                return qualifier.Length == 1 && comparer.Equals(input.Alias, qualifier[0]);
            }

            return qualifier.Length <= input.AuthoredIdentifierParts.Length
                && input.AuthoredIdentifierParts.TakeLast(qualifier.Length).SequenceEqual(qualifier, comparer);
        }

        private bool IsConjunctionOfEqualities(string predicateId, HashSet<string> visited)
        {
            if (!visited.Add(predicateId))
            {
                return false;
            }

            if (booleanComparisonByBooleanExpressionId.TryGetValue(predicateId, out var comparison))
            {
                return comparison.ComparisonType == "Equals"
                    && booleanComparisonFirstByOwnerId.ContainsKey(comparison.Id)
                    && booleanComparisonSecondByOwnerId.ContainsKey(comparison.Id);
            }

            if (TryGetParenthesizedBooleanExpressionId(predicateId, out var inner))
            {
                return IsConjunctionOfEqualities(inner, visited);
            }

            return booleanBinaryByBooleanExpressionId.TryGetValue(predicateId, out var binary)
                && binary.BinaryExpressionType == "And"
                && booleanBinaryFirstByOwnerId.TryGetValue(binary.Id, out var first)
                && booleanBinarySecondByOwnerId.TryGetValue(binary.Id, out var second)
                && IsConjunctionOfEqualities(first.BooleanExpression.Id, visited)
                && IsConjunctionOfEqualities(second.BooleanExpression.Id, visited);
        }

        private bool IsSimpleLiteral(string scalarExpressionId)
            => primaryExpressionByScalarExpressionId.TryGetValue(scalarExpressionId, out var primaryExpression)
                && literalByPrimaryExpressionId.ContainsKey(primaryExpression.Id);

        private static bool IsSupportedIdentifier(string value)
            => value.Length is > 0 and <= 128 && !string.IsNullOrWhiteSpace(value);
    }

    private sealed record PhysicalJoinInput(
        string ObjectName,
        string[] IdentifierParts,
        string[] AuthoredIdentifierParts,
        string? Alias,
        Bound.TableSource? BoundSource);

    private sealed record PhysicalOperand(PhysicalJoinInput Input, string Column);
}
