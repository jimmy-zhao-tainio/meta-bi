using System.Globalization;
using System.Text.RegularExpressions;
using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaTransform.Binding;

internal sealed partial class TransformBindingSession
{
    private RuntimeColumnDataType? TryResolveExpressionDataType(ScalarExpression expression)
    {
        var directColumnReference = navigator.TryGetDirectColumnReference(expression);
        if (directColumnReference is not null)
        {
            var boundColumnReference = boundColumnReferences
                .LastOrDefault(item => string.Equals(
                    item.SyntaxColumnReferenceId,
                    directColumnReference.Id,
                    StringComparison.Ordinal));
            return ApplyCurrentNullabilityRefinement(boundColumnReference);
        }

        var literal = navigator.TryGetLiteral(expression);
        if (literal is not null)
        {
            return CreateLiteralDataType(literal);
        }

        var parenthesisExpression = navigator.TryGetParenthesisExpression(expression);
        var parenthesizedExpression = parenthesisExpression is null
            ? null
            : navigator.TryGetParenthesisExpressionOperand(parenthesisExpression);
        if (parenthesizedExpression is not null)
        {
            return TryResolveExpressionDataType(parenthesizedExpression);
        }

        return TryCreateExplicitConversionDataType(expression) ??
               TryCreateOperatorDataType(expression) ??
               TryCreateFunctionDataType(expression) ??
               TryCreateSubqueryDataType(expression) ??
               TryCreateNullIfDataType(expression) ??
               TryCreateCoalesceDataType(expression) ??
               TryCreateCaseDataType(expression);
    }

    private RuntimeColumnDataType? TryCreateCoalesceDataType(ScalarExpression expression)
    {
        var coalesceExpression = navigator.TryGetCoalesceExpression(expression);
        if (coalesceExpression is null)
        {
            return null;
        }

        var resultDataTypes = navigator.GetCoalesceExpressions(coalesceExpression)
            .Select(TryResolveExpressionDataType)
            .ToArray();
        if (resultDataTypes.Length == 0 || resultDataTypes.Any(item => item is null))
        {
            return null;
        }

        var firstDataType = CommonResultDataType(resultDataTypes);
        if (firstDataType is null or { IsUntypedNull: true })
        {
            return null;
        }

        bool? isNullable = resultDataTypes.Any(item => item!.IsNullable == false)
            ? false
            : resultDataTypes.All(item => item!.IsNullable == true)
                ? true
                : null;

        return firstDataType with
        {
            IsNullable = isNullable,
            DisplayName = "COALESCE expression",
            IntegerLiteralPrecision = null,
            IsUntypedNull = false
        };
    }

    private RuntimeColumnDataType? TryCreateCaseDataType(ScalarExpression expression)
    {
        IReadOnlyList<(BooleanExpression? Condition, ScalarExpression? Result)> branches;
        ScalarExpression? elseExpression;

        if (navigator.TryGetSearchedCaseExpression(expression) is { } searchedCaseExpression)
        {
            branches = navigator.GetSearchedWhenClauses(searchedCaseExpression)
                .Select(clause => (navigator.TryGetSearchedWhenClauseCondition(clause),
                    navigator.TryGetWhenClauseThenExpression(clause)))
                .ToArray();
            elseExpression = navigator.TryGetCaseElseExpression(searchedCaseExpression);
        }
        else if (navigator.TryGetSimpleCaseExpression(expression) is { } simpleCaseExpression)
        {
            branches = navigator.GetSimpleWhenClauses(simpleCaseExpression)
                .Select(clause => ((BooleanExpression?)null, navigator.TryGetWhenClauseThenExpression(clause)))
                .ToArray();
            elseExpression = navigator.TryGetCaseElseExpression(simpleCaseExpression);
        }
        else if (navigator.TryGetIIfCall(expression) is { } iif)
        {
            branches = [(navigator.TryGetIIfPredicate(iif), navigator.TryGetIIfThenExpression(iif))];
            elseExpression = navigator.TryGetIIfElseExpression(iif);
            if (elseExpression is null) return null;
        }
        else
        {
            return null;
        }

        if (branches.Count == 0)
        {
            return null;
        }

        var resultDataTypes = new List<RuntimeColumnDataType?>();
        var precedingGuards = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (condition, result) in branches)
        {
            if (result is null) return null;
            var current = new HashSet<string>(precedingGuards, StringComparer.Ordinal);
            CollectConjunctiveNonNullableColumns(condition, current);
            resultDataTypes.Add(ResolveBranch(result, current));
            // Reaching a later WHEN or ELSE means an earlier direct IS NULL test did not match.
            CollectConjunctiveNonNullableColumns(condition, precedingGuards, whenTrue: false);
        }
        if (elseExpression is not null)
        {
            resultDataTypes.Add(ResolveBranch(elseExpression, precedingGuards));
        }

        if (resultDataTypes.Any(item => item is null))
        {
            return null;
        }

        var firstDataType = CommonResultDataType(resultDataTypes);
        if (firstDataType is null or { IsUntypedNull: true })
        {
            return null;
        }

        bool? isNullable = elseExpression is null
            ? true
            : resultDataTypes.Any(item => item!.IsNullable == true)
                ? true
                : resultDataTypes.All(item => item!.IsNullable == false)
                    ? false
                    : null;

        return firstDataType with
        {
            IsNullable = isNullable,
            DisplayName = "CASE expression",
            IntegerLiteralPrecision = null,
            IsUntypedNull = false
        };

        RuntimeColumnDataType? ResolveBranch(ScalarExpression result, IReadOnlySet<string> nonNullable)
        {
            if (nonNullable.Count == 0) return TryResolveExpressionDataType(result);
            nonNullableColumnScopeStack.Push(nonNullable);
            try
            {
                return TryResolveExpressionDataType(result);
            }
            finally
            {
                nonNullableColumnScopeStack.Pop();
            }
        }
    }

    private static bool HasSameDataTypeContract(
        RuntimeColumnDataType first,
        RuntimeColumnDataType second)
    {
        return string.Equals(first.MetaDataTypeId, second.MetaDataTypeId, StringComparison.OrdinalIgnoreCase) &&
               first.Length == second.Length &&
               first.Precision == second.Precision &&
               first.Scale == second.Scale;
    }

    private RuntimeColumnDataType? TryCreateExplicitConversionDataType(ScalarExpression expression)
    {
        if (!navigator.TryGetExplicitConversion(
                expression,
                out var dataTypeReference,
                out var inputExpression,
                out var isTryConversion) ||
            navigator.TryGetSqlDataTypeReference(dataTypeReference) is not { } sqlDataTypeReference)
        {
            return null;
        }

        var typeOption = sqlDataTypeReference.SqlDataTypeOption;
        var typeName = MetaTransformScriptSqlServerDataTypes.RenderSqlName(typeOption);
        var parameters = navigator.GetSqlDataTypeParameters(sqlDataTypeReference).Select(p => p.Value).ToArray();
        return DeclaredSqlType(typeName, parameters, defaultLength: 30,
            isTryConversion ? true : TryResolveExpressionNullability(inputExpression), $"explicit {typeName} conversion");
    }

    private RuntimeColumnDataType? TryCreateXmlValueDataType(FunctionCall function, IReadOnlyList<ScalarExpression> arguments)
    {
        if (arguments.Count != 2 || navigator.TryGetLiteral(arguments[0])?.LiteralType != "String" ||
            navigator.TryGetLiteral(arguments[1]) is not { LiteralType: "String", Value: { } declaration })
            return null;

        var receiver = boundColumnReferences.LastOrDefault(r => r.SyntaxColumnReferenceId == $"{function.Id}:call-target");
        if (receiver?.ResolvedColumn.DataType is not { } type || SqlName(type) != "xml" ||
            navigator.TryResolveScalarFunctionTransformScript(function) is not null)
            return null;

        // The second literal contains a SQL type declaration, including its optional facets.
        var match = Regex.Match(declaration.Trim(), @"\A(?<name>[a-zA-Z0-9_]+)\s*(?:\(\s*(?<arg>[a-zA-Z0-9]+)\s*(?:,\s*(?<arg>[0-9]+)\s*)?\))?\z");
        var name = match.Groups["name"].Value.ToLowerInvariant();
        if (!match.Success || !MetaTransformScriptSqlServerDataTypes.TryMapSqlName(name, out var option) ||
            MetaTransformScriptSqlServerDataTypes.RenderSqlName(option) != name ||
            name is "xml" or "sql_variant" or "geography" or "geometry" or "hierarchyid")
            return null;

        var parameters = match.Groups["arg"].Captures.Select(c => c.Value).ToArray();
        return DeclaredSqlType(name, parameters, defaultLength: 1, true, "XML value expression");
    }

    private RuntimeColumnDataType? DeclaredSqlType(string name, IReadOnlyList<string?> parameters, int defaultLength,
        bool? nullable, string display)
    {
        if (IsText(name) || name is "binary" or "varbinary")
        {
            if (parameters.Count == 0) return SqlResult(name, nullable, display, length: defaultLength);
            if (parameters.Count != 1) return null;
            if (string.Equals(parameters[0], "max", StringComparison.OrdinalIgnoreCase))
                return name is "varchar" or "nvarchar" or "varbinary" ? SqlResult(name, nullable, display, length: -1) : null;
            var length = Parameter(0);
            var limit = name is "nvarchar" or "nchar" ? 4000 : 8000;
            return length > 0 && length <= limit ? SqlResult(name, nullable, display, length: length) : null;
        }
        if (IsDecimal(name))
        {
            var precision = parameters.Count == 0 ? 18 : Parameter(0);
            var scale = parameters.Count < 2 ? 0 : Parameter(1);
            return parameters.Count <= 2 && precision is >= 1 and <= 38 && scale >= 0 && scale <= precision
                ? SqlResult(name, nullable, display, precision: precision, scale: scale) : null;
        }
        if (name is "datetime2" or "datetimeoffset" or "time")
        {
            var precision = parameters.Count == 0 ? 7 : Parameter(0);
            return parameters.Count <= 1 && precision is >= 0 and <= 7
                ? SqlResult(name, nullable, display, precision: precision) : null;
        }
        if (name == "float" && parameters.Count == 1)
            return Parameter(0) switch
            {
                >= 1 and <= 24 => SqlResult("real", nullable, display),
                >= 25 and <= 53 => SqlResult("float", nullable, display),
                _ => null
            };
        return parameters.Count == 0 ? SqlResult(name, nullable, display) : null;

        int Parameter(int index) =>
            int.TryParse(parameters[index], NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : -1;
    }

    private bool? TryResolveExpressionNullability(ScalarExpression expression)
    {
        var directColumnReference = navigator.TryGetDirectColumnReference(expression);
        if (directColumnReference is not null)
        {
            var boundColumnReference = boundColumnReferences
                .LastOrDefault(item => string.Equals(
                    item.SyntaxColumnReferenceId,
                    directColumnReference.Id,
                    StringComparison.Ordinal));
            return ApplyCurrentNullabilityRefinement(boundColumnReference)?.IsNullable;
        }

        var literal = navigator.TryGetLiteral(expression);
        if (literal is not null)
        {
            return CreateLiteralDataType(literal)?.IsNullable;
        }

        var parenthesisExpression = navigator.TryGetParenthesisExpression(expression);
        var parenthesizedExpression = parenthesisExpression is null
            ? null
            : navigator.TryGetParenthesisExpressionOperand(parenthesisExpression);
        if (parenthesizedExpression is not null)
        {
            return TryResolveExpressionNullability(parenthesizedExpression);
        }

        if (navigator.TryGetExplicitConversion(
                expression,
                out _,
                out var convertedExpression,
                out var isTryConversion))
        {
            return isTryConversion ? true : TryResolveExpressionNullability(convertedExpression);
        }

        var binaryExpression = navigator.TryGetBinaryExpression(expression);
        var binaryOperands = binaryExpression is null
            ? null
            : navigator.TryGetBinaryExpressionOperands(binaryExpression);
        if (binaryOperands is not null)
        {
            return TryCreateOperatorDataType(expression)?.IsNullable ?? CombineNullPropagatingOperands(
                binaryOperands.Value.First,
                binaryOperands.Value.Second);
        }

        var unaryExpression = navigator.TryGetUnaryExpression(expression);
        var unaryOperand = unaryExpression is null
            ? null
            : navigator.TryGetUnaryExpressionOperand(unaryExpression);
        if (unaryOperand is not null)
        {
            return TryResolveExpressionNullability(unaryOperand);
        }

        var functionCall = navigator.TryGetFunctionCall(expression);
        if (functionCall is not null)
        {
            return TryCreateFunctionDataType(expression)?.IsNullable ?? TryResolveKnownFunctionNullability(functionCall);
        }

        var coalesceExpression = navigator.TryGetCoalesceExpression(expression);
        if (coalesceExpression is not null)
        {
            var nullabilities = navigator.GetCoalesceExpressions(coalesceExpression)
                .Select(TryResolveExpressionNullability)
                .ToArray();
            if (nullabilities.Any(item => item == false))
            {
                return false;
            }

            return nullabilities.Length > 0 && nullabilities.All(item => item == true)
                ? true
                : null;
        }

        return TryCreateSubqueryDataType(expression)?.IsNullable ??
               TryCreateNullIfDataType(expression)?.IsNullable ??
               TryCreateCaseDataType(expression)?.IsNullable;
    }

    private bool? TryResolveKnownFunctionNullability(FunctionCall functionCall)
    {
        var functionName = navigator.TryGetFunctionCallName(functionCall)?.Trim();
        var parameters = navigator.GetFunctionCallParameters(functionCall);

        if (string.Equals(functionName, "DATALENGTH", StringComparison.OrdinalIgnoreCase) &&
            parameters.Count == 1)
        {
            return TryResolveExpressionNullability(parameters[0]);
        }

        if (string.Equals(functionName, "HASHBYTES", StringComparison.OrdinalIgnoreCase) &&
            parameters.Count == 2)
        {
            return CombineNullPropagatingOperands(parameters[0], parameters[1]);
        }

        if (string.Equals(functionName, "SESSION_CONTEXT", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return null;
    }

    private bool? CombineNullPropagatingOperands(
        ScalarExpression? first,
        ScalarExpression? second)
    {
        if (first is null || second is null)
        {
            return null;
        }

        var firstNullability = TryResolveExpressionNullability(first);
        var secondNullability = TryResolveExpressionNullability(second);
        if (firstNullability == true || secondNullability == true)
        {
            return true;
        }

        return firstNullability == false && secondNullability == false
            ? false
            : null;
    }

    private RuntimeColumnDataType? ApplyCurrentNullabilityRefinement(RuntimeColumnReference? boundColumnReference)
    {
        var dataType = boundColumnReference?.ResolvedColumn.DataType;
        if (dataType is null || boundColumnReference is null)
        {
            return dataType;
        }

        var identity = GetColumnReferenceIdentity(boundColumnReference.ResolvedColumn, boundColumnReference.ResolvedTableSource);
        var isSubtotalKey = projectionGroupingContext is { MayNullExtendKeys: true } grouping &&
            grouping.GroupingKeyColumnIdentities.Contains(identity);
        return dataType with
        {
            IsNullable = isSubtotalKey ? true : nonNullableColumnScopeStack.Any(scope => scope.Contains(identity)) ? false : dataType.IsNullable,
            IntegerLiteralPrecision = null,
            IsUntypedNull = false
        };
    }

    private RuntimeColumnDataType? CreateLiteralDataType(Literal literal)
    {
        var value = literal.Value ?? string.Empty;
        var literalType = literal.LiteralType?.Trim() ?? string.Empty;
        return literalType.ToUpperInvariant() switch
        {
            "STRING" => new RuntimeColumnDataType(
                typeValidator.ResolveSqlTypeName(navigator.IsNationalStringLiteral(literal) ? "nvarchar" : "varchar"),
                IsNullable: false,
                Length: value.Length,
                Precision: null,
                Scale: null,
                DisplayName: "string literal"),
            "INTEGER" => CreateIntegerLiteralDataType(value),
            "NUMERIC" => CreateNumericLiteralDataType(value),
            "REAL" => new RuntimeColumnDataType(
                typeValidator.ResolveSqlTypeName("float"),
                IsNullable: false,
                Length: null,
                Precision: null,
                Scale: null,
                DisplayName: "real literal"),
            "BINARY" => new RuntimeColumnDataType(
                typeValidator.ResolveSqlTypeName("varbinary"),
                IsNullable: false,
                Length: Math.Max(0, (value.Length - 2) / 2),
                Precision: null,
                Scale: null,
                DisplayName: "binary literal"),
            "NULL" => SqlResult("int", true, "NULL literal") with { IsUntypedNull = true },
            _ => null
        };
    }

    private RuntimeColumnDataType? CreateIntegerLiteralDataType(string value)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            return SqlResult("int", false, "integer literal") with { IntegerLiteralPrecision = Math.Max(1, value.TrimStart('+', '-').TrimStart('0').Length) };
        var digits = value.TrimStart('+', '-').TrimStart('0');
        return digits.Length is > 0 and <= 38 && digits.All(char.IsDigit)
            ? SqlResult("numeric", false, "integer literal", precision: digits.Length, scale: 0)
            : null;
    }

    private RuntimeColumnDataType? CreateNumericLiteralDataType(string value)
    {
        var normalized = value.Trim();
        if (normalized.StartsWith('+') || normalized.StartsWith('-'))
        {
            normalized = normalized[1..];
        }

        var parts = normalized.Split('.', StringSplitOptions.None);
        if (parts.Length != 2 || normalized == "." || parts.Any(static item => item.Any(static character => !char.IsDigit(character))))
        {
            return null;
        }

        var precision = Math.Max(1, parts[0].TrimStart('0').Length + parts[1].Length);
        return new RuntimeColumnDataType(
            typeValidator.ResolveSqlTypeName("numeric"),
            IsNullable: false,
            Length: null,
            Precision: precision,
            Scale: parts[1].Length,
            DisplayName: "numeric literal");
    }
}
