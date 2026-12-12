using System.Globalization;
using MetaLineage.Core;
using MetaTransformScript.Sql;
using B = MetaTransformBinding;
using S = MetaTransformScript;

namespace MetaLineage.Transform;

internal sealed record SessionRead(string Key, string FunctionId);

internal sealed record TransformValueTrace(
    IReadOnlyList<string> Expressions,
    IReadOnlyList<B.ValidationSourceColumnLink> Contributors,
    IReadOnlyList<B.ValidationSourceColumnLink> Conditions,
    IReadOnlyList<B.ValidationSourceColumnLink> WindowInputs,
    IReadOnlyList<SessionRead> SessionInputs,
    LineageMethod Method,
    string? Limitation);

/// <summary>Follows a write's scalar expression to validated source occurrences.</summary>
internal sealed class TransformValueLineage(B.MetaTransformBindingModel binding, S.MetaTransformScriptModel scripts)
{
    public S.TransformScriptNavigator Navigator { get; } = new(scripts);

    private readonly Dictionary<B.WriteValue, string> assignments = binding.WriteValueScalarExpressionList
        .ToDictionary(e => e.WriteValue, e => e.MetaTransformScriptScalarExpressionId);
    private readonly Dictionary<B.Write, string> inserts = binding.InsertQueryWriteList
        .ToDictionary(e => e.Write, e => e.MetaTransformScriptQueryExpressionId);
    private readonly ILookup<(B.TransformBinding, string), B.ColumnReference> references = binding.ColumnReferenceList
        .ToLookup(r => (r.TransformBinding, r.MetaTransformScriptColumnReferenceId));
    private readonly ILookup<(B.TransformBindingTarget, string), B.TargetColumnReference> targets = binding.TargetColumnReferenceList
        .ToLookup(r => (r.TransformBindingTarget, r.MetaTransformScriptColumnReferenceId));
    private readonly HashSet<(B.TransformBindingTarget, B.Rowset)> targetRows = binding.ValidationTargetRowsetLinkList
        .Where(r => r.Validation.TransformBinding == r.TransformBindingTarget.TransformBinding)
        .Select(r => (r.TransformBindingTarget, r.Rowset)).ToHashSet();
    private readonly ILookup<(B.TransformBinding, string), B.TableSource> occurrences = binding.TableSourceList
        .ToLookup(t => (t.TransformBinding, t.MetaTransformScriptTableReferenceId));
    private readonly Dictionary<B.Column, B.ValidationSourceColumnLink> columns = binding.ValidationSourceColumnLinkList
        .ToDictionary(c => c.Column);
    private readonly Dictionary<string, S.TableReference> tables = scripts.TableReferenceList.ToDictionary(t => t.Id);
    private readonly Dictionary<string, S.TransformScript> transforms = scripts.TransformScriptList.ToDictionary(t => t.Id);
    private readonly Dictionary<string, S.ScalarExpression> scalars = scripts.ScalarExpressionList.ToDictionary(e => e.Id);
    private readonly HashSet<S.OverClause> namedWindows = scripts.OverClauseWindowNameLinkList.Select(l => l.OverClause).ToHashSet();

    public TransformValueTrace Trace(B.WriteValue value)
    {
        var transform = value.Write.ValidationTargetRowsetLink.Validation.TransformBinding;
        var walk = new ExpressionWalk(this, transform);
        if (assignments.TryGetValue(value, out var expression))
            walk.Visit(scalars.GetValueOrDefault(expression));
        else if (inserts.TryGetValue(value.Write, out var query))
            walk.Visit(Projection(query, value.ValidationTargetColumnLink.Column));
        else
            walk.Visit(null);
        return walk.Result();
    }

    public TransformValueTrace TraceScalar(B.TransformBinding transform, S.ScalarExpression expression)
    {
        var walk = new ExpressionWalk(this, transform, control: true);
        walk.Visit(expression);
        return walk.Result();
    }

    public B.TargetColumnReference? Target(B.TransformBindingTarget target, string columnReferenceId) =>
        targets[(target, columnReferenceId)].ToArray() is [var reference] &&
        reference.Column.Rowset.TransformBinding == target.TransformBinding &&
        targetRows.Contains((target, reference.Column.Rowset)) ? reference : null;

    // Even a single-column conversion can change which values match a key.
    public B.ValidationSourceColumnLink? Source(B.TransformBinding transform, string columnReferenceId)
    {
        var walk = new ExpressionWalk(this, transform);
        walk.Column(columnReferenceId, condition: false);
        var result = walk.Result();
        return result.Method == LineageMethod.DirectCopy ? result.Contributors.Single() : null;
    }

    private S.ScalarExpression? Projection(string? query, B.Column column)
    {
        if (!int.TryParse(column.Ordinal, NumberStyles.None, CultureInfo.InvariantCulture, out var ordinal))
            return null;

        var wrappers = new HashSet<string>();
        while (query != null && Navigator.TryGetQueryParenthesisExpression(query) is { } wrapper)
        {
            if (!wrappers.Add(query)) return null;
            query = Navigator.TryGetQueryParenthesisExpressionInnerQueryExpressionId(wrapper);
        }
        if (query == null || Navigator.TryGetQuerySpecification(query) is not { } spec) return null;
        var elements = Navigator.GetSelectElements(spec);
        // A star expands to a variable number of fields. Its position and later positions are unsafe.
        if (ordinal >= elements.Count || elements.Take(ordinal).Any(e => Navigator.TryGetSelectStarExpression(e) != null))
            return null;
        return Navigator.TryGetSelectScalarExpression(elements[ordinal]) is { } scalar
            ? Navigator.TryGetSelectScalarExpressionBody(scalar) : null;
    }

    public string? InnerQuery(B.TransformBinding transform, string tableReferenceId) =>
        occurrences[(transform, tableReferenceId)].ToArray() is [var occurrence] ? InnerQuery(occurrence) : null;

    private string? InnerQuery(B.TableSource occurrence)
    {
        if (!tables.TryGetValue(occurrence.MetaTransformScriptTableReferenceId, out var table)) return null;
        if (occurrence.Rowset.DerivationKind == "DerivedTable" && Navigator.TryGetQueryDerivedTable(table) is { } derived)
            return Navigator.TryGetQueryDerivedTableQueryExpressionId(derived);
        if (occurrence.Rowset.DerivationKind != "CommonTableExpression" ||
            Navigator.TryGetNamedTableReference(table) is not { } named ||
            Navigator.GetNamedTableReferenceParts(named) is not [var name] ||
            !transforms.TryGetValue(occurrence.TransformBinding.MetaTransformScriptTransformScriptId, out var script))
            return null;

        // Binding resolves a one-part CTE reference in the enclosing statement, before aliasing.
        var definition = Navigator.GetCommonTableExpressions(script).SingleOrDefault(c =>
            string.Equals(Navigator.TryGetCommonTableExpressionName(c), name, StringComparison.OrdinalIgnoreCase));
        return definition == null ? null : Navigator.TryGetCommonTableExpressionQueryExpressionId(definition);
    }

    private sealed class ExpressionWalk(TransformValueLineage owner, B.TransformBinding transform, bool control = false)
    {
        private S.TransformScriptNavigator Syntax => owner.Navigator;
        private readonly HashSet<string> expressions = [];
        private readonly HashSet<string> active = [];
        private readonly HashSet<(string, bool, bool)> visited = [];
        private readonly HashSet<B.ValidationSourceColumnLink> contributors = [];
        private readonly HashSet<B.ValidationSourceColumnLink> conditions = [];
        private readonly HashSet<B.ValidationSourceColumnLink> windowInputs = [];
        private readonly HashSet<SessionRead> sessionInputs = [];
        private bool inWindow;
        private bool calculated;
        private bool converted;
        private string? limitation;

        public TransformValueTrace Result()
        {
            var method = limitation != null || windowInputs.Count > 0 ? LineageMethod.Unspecified
                : conditions.Count > 0 ? LineageMethod.ConditionalSelection
                : contributors.Count == 0 && sessionInputs.Count > 0 ? LineageMethod.SessionContext
                : contributors.Count == 0 ? LineageMethod.GeneratedValue
                : calculated || sessionInputs.Count > 0 ? LineageMethod.Calculation
                : converted ? LineageMethod.Conversion
                : LineageMethod.DirectCopy;
            return new([.. expressions], [.. contributors], [.. conditions], [.. windowInputs], [.. sessionInputs],
                method, limitation);
        }

        public void Column(string id, bool condition)
        {
            if (owner.references[(transform, id)].ToArray() is not [var reference] ||
                reference.TableSource.TransformBinding != transform ||
                reference.Column.Rowset != reference.TableSource.Rowset ||
                reference.Column.Rowset.TransformBinding != transform)
            {
                limitation ??= "Column reference has no matching bound source occurrence.";
                return;
            }
            if (owner.columns.TryGetValue(reference.Column, out var source) &&
                source.ValidationSourceRowsetLink.Validation.TransformBinding == transform &&
                source.ValidationSourceRowsetLink.Rowset == reference.Column.Rowset)
                (inWindow ? windowInputs : condition ? conditions : contributors).Add(source);
            else
                Visit(owner.Projection(owner.InnerQuery(reference.TableSource), reference.Column), condition);
        }

        public void Visit(S.ScalarExpression? expression, bool condition = false)
        {
            if (expression == null)
            {
                limitation ??= "No unambiguous scalar projection or source column is available.";
                return;
            }
            if (!active.Add(expression.Id))
            {
                limitation ??= "The value depends on a recursive projection.";
                return;
            }
            // The same CTE output may supply a result and independently control a branch.
            if (visited.Add((expression.Id, condition, inWindow)))
            {
                expressions.Add(expression.Id);
                Scalar(expression, condition);
            }
            active.Remove(expression.Id);
        }

        private void Scalar(S.ScalarExpression e, bool condition)
        {
            if (Syntax.TryGetDirectColumnReference(e) is { } column)
                Column(column.Id, condition);
            else if (Syntax.TryGetParenthesisExpression(e) is { } wrapper)
                Visit(Syntax.TryGetParenthesisExpressionOperand(wrapper), condition);
            else if (Syntax.TryGetExplicitConversion(e, out _, out var operand))
            {
                var style = Syntax.TryGetConvertCall(e) is { } convert ? Syntax.TryGetConvertCallStyle(convert)
                    : Syntax.TryGetTryConvertCall(e) is { } attempt ? Syntax.TryGetTryConvertCallStyle(attempt) : null;
                if (style != null && Syntax.TryGetLiteral(style) == null)
                    limitation ??= "The conversion uses a nonliteral style.";
                converted = true;
                Visit(operand, condition);
            }
            else if (Syntax.TryGetBinaryExpression(e) is { } binary &&
                     Syntax.TryGetBinaryExpressionOperands(binary) is { } operands)
            {
                calculated = true;
                Visit(operands.First, condition);
                Visit(operands.Second, condition);
            }
            else if (Syntax.TryGetUnaryExpression(e) is { } unary)
            {
                calculated = true;
                Visit(Syntax.TryGetUnaryExpressionOperand(unary), condition);
            }
            else if (Syntax.TryGetCoalesceExpression(e) is { } coalesce)
            {
                calculated = true;
                foreach (var alternative in Syntax.GetCoalesceExpressions(coalesce))
                    Visit(alternative, condition);
            }
            else if (Syntax.TryGetSearchedCaseExpression(e) is { } searched)
            {
                calculated = true;
                foreach (var clause in Syntax.GetSearchedWhenClauses(searched))
                {
                    Predicate(Syntax.TryGetSearchedWhenClauseCondition(clause));
                    Visit(Syntax.TryGetWhenClauseThenExpression(clause), condition);
                }
                if (Syntax.TryGetCaseElseExpression(searched) is { } fallback) Visit(fallback, condition);
            }
            else if (Syntax.TryGetSimpleCaseExpression(e) is { } simple)
            {
                calculated = true;
                Visit(Syntax.TryGetSimpleCaseInputExpression(simple), true);
                foreach (var clause in Syntax.GetSimpleWhenClauses(simple))
                {
                    Visit(Syntax.TryGetSimpleWhenClauseWhenExpression(clause), true);
                    Visit(Syntax.TryGetWhenClauseThenExpression(clause), condition);
                }
                if (Syntax.TryGetCaseElseExpression(simple) is { } fallback) Visit(fallback, condition);
            }
            else if (Syntax.TryGetIIfCall(e) is { } choice)
            {
                calculated = true;
                Predicate(Syntax.TryGetIIfPredicate(choice));
                Visit(Syntax.TryGetIIfThenExpression(choice), condition);
                Visit(Syntax.TryGetIIfElseExpression(choice), condition);
            }
            else if (Syntax.TryGetFunctionCall(e) is { } function)
                Function(function, condition);
            else if (Syntax.TryGetLiteral(e) == null && Syntax.TryGetParameterlessCall(e) == null &&
                     Syntax.TryGetNextValueForExpression(e) == null)
                limitation ??= "The scalar expression has no supported value lineage.";
        }

        private void Function(S.FunctionCall function, bool condition)
        {
            var name = Syntax.TryGetFunctionCallName(function)?.ToUpperInvariant();
            if (Syntax.HasFunctionCallCallTarget(function) || Syntax.TryGetFunctionCallWithinGroupOrderByClause(function) != null)
            {
                limitation ??= $"Value lineage for function '{name}' is not supported.";
                return;
            }
            var arguments = Syntax.GetFunctionCallParameters(function);
            if (Syntax.HasFunctionCallOverClause(function))
            {
                if (control && !inWindow && name == "ROW_NUMBER" && arguments.Count == 0 &&
                    Syntax.TryGetFunctionCallOverClause(function) is { } over)
                    RowNumber(over);
                else
                    limitation ??= $"Value lineage for window function '{name}' is not supported.";
                return;
            }
            if (arguments.Count == 0 && name is "GETDATE" or "GETUTCDATE" or "SYSDATETIME" or "SYSUTCDATETIME" or "NEWID")
                return;
            if (name == "SESSION_CONTEXT")
            {
                if (arguments is not [var argument] || Syntax.TryGetLiteral(argument) is not { LiteralType: "String", Value: { } key })
                    limitation ??= "SESSION_CONTEXT requires one literal string key for lineage.";
                else
                {
                    expressions.Add(argument.Id);
                    if (condition || control)
                        limitation ??= "SESSION_CONTEXT is used as a control whose dependency is not represented.";
                    else
                        sessionInputs.Add(new(key, function.Id));
                }
                return;
            }
            if (SqlServerDatePart.IsFunction(name))
            {
                // Binding treats the first argument as a date unit even though its syntax is a column reference.
                var arity = name is "DATEADD" or "DATEDIFF" or "DATEDIFF_BIG" ? 3 : 2;
                if (arguments.Count != arity || Syntax.TryGetDirectColumnReference(arguments[0]) is not { } unit ||
                    Syntax.GetColumnReferenceParts(unit) is not [var keyword] || !SqlServerDatePart.IsKeyword(keyword))
                {
                    limitation ??= $"Function '{name}' has an unsupported date unit or argument list.";
                    return;
                }
                calculated = true;
                expressions.Add(arguments[0].Id);
                foreach (var operand in arguments.Skip(1)) Visit(operand, condition);
                return;
            }
            if (arguments.Count > 0 && name is "ABS" or "LOWER" or "UPPER" or "LTRIM" or "RTRIM" or
                "LEN" or "CONCAT" or "DATALENGTH" or "HASHBYTES")
            {
                calculated = true;
                foreach (var argument in arguments) Visit(argument, condition);
                return;
            }
            limitation ??= $"Value lineage for function '{name}' is not supported.";
        }

        private void RowNumber(S.OverClause over)
        {
            if (owner.namedWindows.Contains(over) || Syntax.TryGetOverClauseWindowFrameClause(over) != null ||
                Syntax.TryGetOverClauseOrderByClause(over) is not { } order ||
                Syntax.GetOrderByElements(order) is not { Count: > 0 } elements)
            {
                limitation ??= "ROW_NUMBER requires a directly modeled window ordering for lineage.";
                return;
            }
            // These columns control which row wins. They never supply the projected rank as a value.
            inWindow = true;
            foreach (var partition in Syntax.GetOverClausePartitions(over)) Visit(partition);
            foreach (var element in elements) Visit(Syntax.TryGetExpressionWithSortOrderExpression(element));
            inWindow = false;
            if (windowInputs.Count == 0) limitation ??= "ROW_NUMBER has no traceable window columns.";
        }

        private void Predicate(S.BooleanExpression? test)
        {
            if (test == null)
                limitation ??= "The selection predicate is missing.";
            else if (Syntax.TryGetBooleanComparisonExpression(test) is { } comparison &&
                     Syntax.TryGetBooleanComparisonExpressionOperands(comparison) is { } operands)
            {
                Visit(operands.First, true);
                Visit(operands.Second, true);
            }
            else if (Syntax.TryGetBooleanIsNullExpression(test) is { } isNull)
                Visit(Syntax.TryGetBooleanIsNullExpressionOperand(isNull), true);
            else if (Syntax.TryGetBooleanBinaryExpression(test) is { } binary &&
                     Syntax.TryGetBooleanBinaryExpressionChildren(binary) is { } children)
            {
                Predicate(children.First);
                Predicate(children.Second);
            }
            else if (Syntax.TryGetBooleanParenthesisExpression(test) is { } wrapper)
                Predicate(Syntax.TryGetBooleanParenthesisExpressionOperand(wrapper));
            else if (Syntax.TryGetBooleanNotExpression(test) is { } negation)
                Predicate(Syntax.TryGetBooleanNotExpressionOperand(negation));
            else
                limitation ??= "The selection predicate has no supported lineage.";
        }
    }
}
