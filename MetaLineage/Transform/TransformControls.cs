using MetaLineage.Core;
using S = MetaTransformScript;
using Field = MetaTransformBinding.ValidationSourceColumnLink;
using Input = MetaTransformBinding.ValidationSourceRowsetLink;

namespace MetaLineage.Transform;

internal sealed record TransformCondition(ConditionRole Kind, string Entity, string Record,
    IReadOnlyList<Field> Fields, IReadOnlyList<string> TargetFields);

internal static class TransformControls
{
    // EXISTS reads have no projection edge to the outer query. Select only table occurrences
    // under a guard of this statement or this MERGE action, never every read of the validation.
    public static IEnumerable<S.TableReference> GuardTables(
        S.TransformScriptNavigator syntax, S.TransformScript script, WriteAction action)
    {
        var guards = new List<S.TableReference>();
        switch (action.Operation)
        {
            case WriteOperation.InsertQuery:
                Query(action.Id, false);
                break;
            case WriteOperation.Update:
                Predicate(syntax.TryGetUpdateStatementSearchCondition(script));
                break;
            case WriteOperation.MergeInsert:
            case WriteOperation.MergeUpdate:
                if (syntax.TryGetMergeStatementSourceTableReference(script) is { } source) Table(source, false);
                Predicate(syntax.TryGetMergeStatementSearchCondition(script));
                if (action.When != null) Predicate(syntax.TryGetMergeWhenClauseSearchCondition(action.When));
                break;
        }
        return guards;

        void Query(string? id, bool guard)
        {
            if (id == null) return;
            if (syntax.TryGetQueryParenthesisExpression(id) is { } wrapper)
                Query(syntax.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper), guard);
            if (syntax.TryGetQuerySpecification(id) is not { } query) return;
            if (syntax.TryGetFromClause(query) is { } from)
                foreach (var table in syntax.GetTableReferences(from)) Table(table, guard);
            Predicate(syntax.TryGetWhereSearchCondition(query));
        }

        void Table(S.TableReference table, bool guard)
        {
            if (syntax.TryGetJoinParenthesisInnerJoinReference(table) is { } inner) Table(inner, guard);
            else if (syntax.TryGetJoinChildren(table) is { First: { } left, Second: { } right })
            {
                Table(left, guard);
                Table(right, guard);
                Predicate(syntax.TryGetJoinSearchCondition(table));
            }
            else if (syntax.TryGetQueryDerivedTable(table) is { } derived)
                Query(syntax.TryGetQueryDerivedTableQueryExpressionId(derived), guard);
            else if (guard) guards.Add(table);
        }

        void Predicate(S.BooleanExpression? test)
        {
            if (test == null) return;
            if (syntax.TryGetBooleanParenthesisExpression(test) is { } wrapper)
                Predicate(syntax.TryGetBooleanParenthesisExpressionOperand(wrapper));
            else if (syntax.TryGetBooleanNotExpression(test) is { } negation)
                Predicate(syntax.TryGetBooleanNotExpressionOperand(negation));
            else if (syntax.TryGetBooleanBinaryExpression(test) is { } binary &&
                     syntax.TryGetBooleanBinaryExpressionChildren(binary) is { } pair)
            {
                Predicate(pair.First);
                Predicate(pair.Second);
            }
            else if (syntax.TryGetExistsPredicate(test) is { } exists &&
                     syntax.TryGetExistsPredicateSubquery(exists) is { } subquery)
                Query(syntax.TryGetScalarSubqueryQueryExpressionId(subquery), true);
        }
    }

    private sealed class Operands
    {
        public HashSet<Field> Fields { get; } = [];
        public HashSet<string> Targets { get; } = new(StringComparer.Ordinal);

        public TransformCondition Condition(ConditionRole kind, string entity, string id) =>
            new(kind, entity, id, [.. Fields], [.. Targets]);
    }

    private sealed record JoinSides(HashSet<Input> Left, HashSet<Input> Right)
    {
        public bool Opposite(Field a, Field b) =>
            Left.Contains(a.ValidationSourceRowsetLink) && !Right.Contains(a.ValidationSourceRowsetLink) &&
            Right.Contains(b.ValidationSourceRowsetLink) && !Left.Contains(b.ValidationSourceRowsetLink);
    }

    public static void Collect(TransformWriter writer, TransformValueLineage expressions,
        Action<Field, Field> match, Action<Field> filter, Action<Field> grouping, Action<string> limitation,
        Action<TransformCondition> condition)
    {
        var syntax = expressions.Navigator;
        var inputs = writer.Reads.ToDictionary(r => r.Occurrence.MetaTransformScriptTableReferenceId, r => r.Link);
        var available = inputs.Values.ToHashSet();
        var queries = new Dictionary<string, HashSet<Input>>(StringComparer.Ordinal);

        switch (writer.Action.Operation)
        {
            case WriteOperation.InsertQuery:
                Query(writer.Action.Id);
                break;
            case WriteOperation.Update:
                From(syntax.TryGetUpdateStatementFromClause(writer.Script));
                if (syntax.TryGetUpdateStatementSearchCondition(writer.Script) is { } where)
                    Capture(ConditionRole.Filter, where);
                break;
            case WriteOperation.MergeInsert:
            case WriteOperation.MergeUpdate:
                if (syntax.TryGetMergeStatementSourceTableReference(writer.Script) is { } source) Table(source);
                if (syntax.TryGetMergeStatementSearchCondition(writer.Script) is { } on)
                    Capture(ConditionRole.TargetMatch, on);
                else limitation("The MERGE target match has no bound predicate.");
                if (writer.Action.When is not { } clause)
                    limitation("The MERGE action has no unambiguous WHEN clause.");
                else if (syntax.TryGetMergeWhenClauseSearchCondition(clause) is { } guard)
                    Capture(ConditionRole.Action, guard);
                else condition(new(ConditionRole.Action, nameof(S.MergeWhenClause), clause.Id, [], []));
                break;
        }

        HashSet<Input> Query(string? id, Operands? exists = null)
        {
            if (id == null) return [];
            if (queries.TryGetValue(id, out var previous)) return previous;
            // A CTE can be used repeatedly. Collect the controls of its definition once.
            queries[id] = [];
            if (syntax.TryGetQueryParenthesisExpression(id) is { } wrapper)
                return queries[id] = Query(syntax.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper), exists);
            if (syntax.TryGetQuerySpecification(id) is not { } query)
            {
                limitation("Row controls for this query expression are not supported.");
                return [];
            }

            var reads = From(syntax.TryGetFromClause(query));
            if (syntax.TryGetWhereSearchCondition(query) is { } where)
            {
                // In an EXISTS, predicate columns control the outer condition. The SELECT list does not.
                if (exists == null) Capture(ConditionRole.Filter, where);
                else Predicate(where, exists, null);
            }
            if (syntax.TryGetGroupByClause(query) is { } group)
            {
                foreach (var spec in syntax.GetGroupingSpecifications(group))
                {
                    if (syntax.TryGetExpressionGroupingSpecification(spec) is { } key &&
                        syntax.TryGetExpressionGroupingSpecificationExpression(key) is { } term &&
                        syntax.TryGetDirectColumnReference(term) is { } reference &&
                        expressions.Source(writer.Transform, reference.Id) is { } column &&
                        available.Contains(column.ValidationSourceRowsetLink))
                        grouping(column);
                    else limitation("A grouping key could not be traced to a source column.");
                }
            }
            if (syntax.HasDistinctRowFilter(query) && exists == null)
            {
                var operands = new Operands();
                foreach (var element in syntax.GetSelectElements(query))
                {
                    if (syntax.TryGetSelectScalarExpression(element) is { } scalar)
                        Scalar(syntax.TryGetSelectScalarExpressionBody(scalar), operands);
                    else limitation("The DISTINCT projection has no explicit scalar expression.");
                }
                condition(operands.Condition(ConditionRole.Distinct, nameof(S.QuerySpecification), query.Id));
            }
            if (syntax.TryGetHavingSearchCondition(query) != null)
                limitation("HAVING conditions are not represented.");
            if (syntax.TryGetTopRowFilter(query) != null || syntax.TryGetQueryExpressionOffsetClause(id) != null)
                limitation("A row limit affects the input population.");
            return queries[id] = reads;
        }

        HashSet<Input> From(S.FromClause? from) =>
            from == null ? [] : syntax.GetTableReferences(from).SelectMany(Table).ToHashSet();

        HashSet<Input> Table(S.TableReference table)
        {
            if (inputs.TryGetValue(table.Id, out var input)) return [input];
            if (syntax.TryGetJoinParenthesisInnerJoinReference(table) is { } parenthesis) return Table(parenthesis);
            if (syntax.TryGetJoinChildren(table) is { First: { } first, Second: { } second })
            {
                var left = Table(first);
                var right = Table(second);
                if (syntax.TryGetJoinSearchCondition(table) is { } on)
                    Capture(ConditionRole.Join, on, new(left, right));
                return [.. left, .. right];
            }
            if (expressions.InnerQuery(writer.Transform, table.Id) is { } inner) return Query(inner);
            if (syntax.TryGetInlineDerivedTable(table) == null)
                limitation($"Controls for table reference '{table.Id}' could not be traced.");
            return [];
        }

        Field? Scalar(S.ScalarExpression? value, Operands operands)
        {
            if (value == null)
            {
                limitation("A row condition has a missing operand.");
                return null;
            }
            if (syntax.TryGetDirectColumnReference(value) is { } reference &&
                expressions.Target(writer.Target.TransformBindingTarget, reference.Id) is { } target)
            {
                if (target.Column.Rowset == writer.Target.Rowset) operands.Targets.Add(target.MetaSchemaFieldId);
                else limitation("The predicate refers to a different write target.");
                return null;
            }

            var trace = expressions.TraceScalar(writer.Transform, value);
            if (trace.Limitation != null) limitation(trace.Limitation);
            foreach (var field in trace.Contributors.Concat(trace.Conditions).Concat(trace.WindowInputs))
            {
                if (available.Contains(field.ValidationSourceRowsetLink)) operands.Fields.Add(field);
                else limitation("A predicate column belongs to an input outside this write.");
            }
            return trace.Method == LineageMethod.DirectCopy && trace.Contributors is [var direct] &&
                   available.Contains(direct.ValidationSourceRowsetLink) ? direct : null;
        }

        void Capture(ConditionRole kind, S.BooleanExpression root, JoinSides? join = null)
        {
            var operands = new Operands();
            Predicate(root, operands, join);
            condition(operands.Condition(kind, nameof(S.BooleanExpression), root.Id));
            if (kind == ConditionRole.Filter)
                foreach (var field in operands.Fields) filter(field);
        }

        void Predicate(S.BooleanExpression? test, Operands operands, JoinSides? join)
        {
            if (test == null) limitation("The predicate is missing an operand.");
            else if (syntax.TryGetBooleanParenthesisExpression(test) is { } wrapper)
                Predicate(syntax.TryGetBooleanParenthesisExpressionOperand(wrapper), operands, join);
            else if (syntax.TryGetBooleanBinaryExpression(test) is { } binary &&
                     syntax.TryGetBooleanBinaryExpressionChildren(binary) is { } children)
            {
                // OR terms influence the decision but neither branch proves an unconditional key match.
                var sides = binary.BinaryExpressionType == "And" ? join : null;
                Predicate(children.First, operands, sides);
                Predicate(children.Second, operands, sides);
            }
            else if (syntax.TryGetBooleanNotExpression(test) is { } negation)
                Predicate(syntax.TryGetBooleanNotExpressionOperand(negation), operands, null);
            else if (syntax.TryGetBooleanIsNullExpression(test) is { } isNull)
                Scalar(syntax.TryGetBooleanIsNullExpressionOperand(isNull), operands);
            else if (syntax.TryGetBooleanComparisonExpression(test) is { } comparison &&
                     syntax.TryGetBooleanComparisonExpressionOperands(comparison) is { } pair)
            {
                var a = Scalar(pair.First, operands);
                var b = Scalar(pair.Second, operands);
                if (join != null && comparison.ComparisonType == "Equals" && a != null && b != null)
                {
                    if (join.Opposite(a, b)) match(a, b);
                    else if (join.Opposite(b, a)) match(b, a);
                }
            }
            else if (syntax.TryGetExistsPredicate(test) is { } exists &&
                     syntax.TryGetExistsPredicateSubquery(exists) is { } subquery &&
                     syntax.TryGetScalarSubqueryQueryExpressionId(subquery) is { } inner)
                Query(inner, operands);
            else limitation($"Row condition '{test.Id}' has unsupported predicate syntax.");
        }
    }
}
