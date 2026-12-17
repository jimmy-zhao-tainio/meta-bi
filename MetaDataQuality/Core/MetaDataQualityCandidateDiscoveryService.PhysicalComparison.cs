using Bound = MetaTransformBinding;
using MetaTransformScript;

namespace MetaDataQuality.Core;

public sealed partial class MetaDataQualityCandidateDiscoveryService
{
    private sealed class BindingEvidence
    {
        public Bound.MetaTransformBindingModel Model { get; }
        public IReadOnlySet<string> ValidatedScripts { get; }
        private readonly HashSet<(string ScriptId, string Name)> referencedCtes;
        private readonly ILookup<(string ScriptId, string ReferenceId), Bound.TableSource> tableSources;
        private readonly ILookup<(string ScriptId, string ReferenceId), Bound.ColumnReference> columnReferences;
        private readonly ILookup<Bound.Rowset, Bound.ValidationSourceRowsetLink> sourceContracts;

        public BindingEvidence(Bound.MetaTransformBindingModel model)
        {
            Model = model;
            var validated = model.ValidationList.Select(row => row.TransformBinding).ToHashSet();
            ValidatedScripts = validated.Select(row => row.MetaTransformScriptTransformScriptId).ToHashSet(StringComparer.Ordinal);
            // Binding resolves declarations on demand, including dependencies of other CTEs.
            referencedCtes = model.RowsetList
                .Where(row => row.DerivationKind == "CommonTableExpression" && validated.Contains(row.TransformBinding))
                .Select(row => (row.TransformBinding.MetaTransformScriptTransformScriptId, row.Name)).ToHashSet();
            tableSources = model.TableSourceList.Where(row => validated.Contains(row.TransformBinding))
                .ToLookup(row => (row.TransformBinding.MetaTransformScriptTransformScriptId, row.MetaTransformScriptTableReferenceId));
            columnReferences = model.ColumnReferenceList.Where(row => validated.Contains(row.TransformBinding))
                .ToLookup(row => (row.TransformBinding.MetaTransformScriptTransformScriptId, row.MetaTransformScriptColumnReferenceId));
            sourceContracts = model.ValidationSourceRowsetLinkList
                .Where(link => link.Validation.TransformBinding == link.Rowset.TransformBinding)
                .ToLookup(link => link.Rowset);
        }

        public bool UsesCte(string scriptId, string name) => referencedCtes.Contains((scriptId, name));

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
            JoinSyntax join,
            IReadOnlyList<EqualityPredicateEvidence> predicates,
            out IReadOnlyList<EqualityPredicateEvidence>? physicalPredicates)
        {
            physicalPredicates = null;
            if (join.First.Id == join.Second.Id)
            {
                return "The join must refer to two distinct table occurrences.";
            }

            var first = GetPhysicalJoinInput(join.First.Id, out var firstReason);
            if (first is null)
            {
                return $"The first join input is unsupported. {firstReason}";
            }

            var second = GetPhysicalJoinInput(join.Second.Id, out var secondReason);
            if (second is null)
            {
                return $"The second join input is unsupported. {secondReason}";
            }

            if (predicates.Count == 0 || join.SearchCondition is null || !IsConjunctionOfEqualities(join.SearchCondition))
            {
                return "The complete join condition is not a conjunction of equality comparisons.";
            }

            var resolved = new List<EqualityPredicateEvidence>(predicates.Count);
            foreach (var predicate in predicates)
            {
                var firstOperand = ResolvePhysicalOperand(predicate.FirstExpression, first, second);
                var secondOperand = ResolvePhysicalOperand(predicate.SecondExpression, first, second);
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

        private PhysicalJoinInput? GetPhysicalJoinInput(string tableReferenceId) => GetPhysicalJoinInput(tableReferenceId, out _);

        private PhysicalJoinInput? GetPhysicalJoinInput(
            string tableReferenceId,
            out string? unsupportedReason)
        {
            if (navigation.TryGetTableReference(tableReferenceId) is not { } table ||
                navigation.TryGetNamedTableReference(table) is not { } named ||
                !navigation.TryGetNamedTableNameParts(named, out var parts) || parts.Length == 0)
            {
                unsupportedReason = "The input is not a direct named SQL object.";
                return null;
            }

            if (parts.Length > 3
                || parts.Any(part => !IsSupportedIdentifier(part))
                || parts[^1].StartsWith('#'))
            {
                unsupportedReason = "The object identifier is unsupported for deployment.";
                return null;
            }

            if (navigation.HasTableSample(named) || navigation.HasTableHints(named.TableReferenceWithAlias))
            {
                unsupportedReason = "The source has table sampling or hints that the check cannot preserve.";
                return null;
            }

            Bound.TableSource? boundSource = null;
            var objectName = FormatObjectName(parts);
            var deployedParts = parts;
            if (bindingEvidence is not null)
            {
                boundSource = bindingEvidence.FindTableSource(script.Id, tableReferenceId);
                if (boundSource?.Rowset.DerivationKind != "Source")
                {
                    unsupportedReason = "Binding does not identify this occurrence as a direct source rowset.";
                    return null;
                }

                if (boundSource.TransformBinding != boundSource.Rowset.TransformBinding
                    || !TransformScriptSqlIdentifier.TryParseParts(boundSource.Rowset.SqlIdentifier, out var boundParts)
                    || !parts.SequenceEqual(boundParts, StringComparer.Ordinal)
                    || bindingEvidence.FindSourceContract(boundSource.Rowset) is not { } sourceContract
                    || !TransformScriptSqlIdentifier.TryParseParts(sourceContract.ResolvedSqlIdentifier, out var identityParts)
                    || identityParts.Count is not (2 or 3)
                    || identityParts.Any(part => !IsSupportedIdentifier(part)))
                {
                    unsupportedReason = "Binding does not provide a matching validated schema and object for this occurrence.";
                    return null;
                }

                objectName = FormatObjectName(identityParts);
                deployedParts = parts.Length == 3
                    ? [parts[0], identityParts[^2], identityParts[^1]]
                    : [identityParts[^2], identityParts[^1]];
            }
            else if (parts.Length == 1)
            {
                unsupportedReason = "A one-part name requires Binding to distinguish a direct source from a scoped rowset and resolve its schema.";
                return null;
            }

            var hasAlias = TryGetTableReferenceAlias(tableReferenceId, out var alias);
            unsupportedReason = null;
            return new PhysicalJoinInput(objectName, deployedParts, parts, hasAlias ? alias : null, boundSource);
        }

        private PhysicalOperand? ResolvePhysicalOperand(
            ScalarExpression expression,
            PhysicalJoinInput first,
            PhysicalJoinInput second)
        {
            // Physical keys replay plain column equality. COLLATE needs the complete bound predicate.
            if (navigation.HasCollation(expression)
                || navigation.TryGetDirectColumnReference(expression) is not { ColumnType: "Regular" } columnReference
                || !navigation.TryGetColumnNameParts(columnReference, out var parts)
                || parts.Length == 0)
            {
                return null;
            }

            if (bindingEvidence is not null)
            {
                var boundColumn = bindingEvidence.FindColumnReference(script.Id, columnReference.Id);
                if (boundColumn is null || boundColumn.Column.Rowset != boundColumn.TableSource.Rowset
                    || !IsSupportedIdentifier(parts[^1])
                    || !string.Equals(boundColumn.Column.Name, parts[^1], StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                var boundInput = boundColumn.TableSource == first.BoundSource ? first
                    : boundColumn.TableSource == second.BoundSource ? second : null;
                return boundInput is null
                    || (parts.Length > 1 && !MatchesQualifier(boundInput, parts[..^1], StringComparer.OrdinalIgnoreCase))
                    ? null
                    : new PhysicalOperand(boundInput, parts[^1]);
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

        private bool IsConjunctionOfEqualities(BooleanExpression predicate)
        {
            var visited = new HashSet<string>(StringComparer.Ordinal);
            return navigation.GetConjuncts(predicate).All(term =>
                visited.Add(term.Id) &&
                navigation.TryGetBooleanComparisonExpression(term) is { ComparisonType: "Equals" } comparison &&
                navigation.TryGetBooleanComparisonExpressionOperands(comparison) is { First: not null, Second: not null });
        }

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
