using MetaTransformScript;

namespace MetaTransform.Binding;

internal sealed partial class TransformBindingSession
{
    // SQL Server expression semantics, independent of authored source-to-destination mappings.
    // https://learn.microsoft.com/sql/t-sql/data-types/precision-scale-and-length-transact-sql
    private RuntimeColumnDataType SqlResult(string name, bool? nullable, string display,
        int? length = null, int? precision = null, int? scale = null) =>
        new(typeValidator.ResolveSqlTypeName(name), nullable, length, precision, scale, display);

    private string SqlName(RuntimeColumnDataType type) =>
        typeValidator.Resolve(type.MetaDataTypeId, type.DisplayName).Name.ToLowerInvariant();

    private static bool IsDecimal(string name) => name is "decimal" or "numeric";
    private static bool IsNumeric(string name) => name is "tinyint" or "smallint" or "int" or "bigint" or
        "decimal" or "numeric" or "money" or "smallmoney" or "real" or "float";
    private static bool IsText(string name) => name is "char" or "varchar" or "nchar" or "nvarchar";
    private static int TemporalPrecedence(string name) => name switch
    {
        "datetimeoffset" => 6, "datetime2" => 5, "datetime" => 4, "smalldatetime" => 3,
        "date" => 2, "time" => 1, _ => 0
    };

    private static bool IsTemporal(string name) => TemporalPrecedence(name) > 0;

    private static string CommonTextName(string first, string second)
    {
        var unicode = first is "nchar" or "nvarchar" || second is "nchar" or "nvarchar";
        var variable = first is "varchar" or "nvarchar" || second is "varchar" or "nvarchar";
        return unicode ? variable ? "nvarchar" : "nchar" : variable ? "varchar" : "char";
    }

    private static bool? NullableUnion(params RuntimeColumnDataType[] types) =>
        types.Any(t => t.IsNullable == true) ? true : types.All(t => t.IsNullable == false) ? false : null;

    private (int Precision, int Scale)? DecimalShape(RuntimeColumnDataType type) => SqlName(type) switch
    {
        "tinyint" => (3, 0), "smallint" => (5, 0), "int" => (type.IntegerLiteralPrecision ?? 10, 0), "bigint" => (19, 0),
        "money" => (19, 4), "smallmoney" => (10, 4),
        "decimal" or "numeric" when type.Precision.HasValue && type.Scale.HasValue => (type.Precision.Value, type.Scale.Value),
        _ => null
    };

    private RuntimeColumnDataType? TryCreateFunctionDataType(ScalarExpression expression)
    {
        var function = navigator.TryGetFunctionCall(expression);
        if (function is null) return null;
        var functionName = navigator.TryGetFunctionCallName(function);
        var parameters = navigator.GetFunctionCallParameters(function);
        if (navigator.HasFunctionCallCallTarget(function))
        {
            if (functionName is null) return null;
            if (boundColumnReferences.Any(r => r.SyntaxColumnReferenceId == $"{function.Id}:call-target"))
                return functionName == "value" ? TryCreateXmlValueDataType(function, parameters) : null;
            var parts = navigator.GetFunctionCallCallTargetParts(function);
            if (parts.Count == 0) return null;
            if (FindSourceFunction([.. parts, functionName]) is { } routine) return routine.ScalarReturnType;
            if (navigator.TryResolveScalarFunctionTransformScript(function) is not { } script ||
                navigator.TryGetDeclaredScalarReturnType(script) is not { } declared) return null;
            return DeclaredSqlType(MetaTransformScript.Sql.MetaTransformScriptSqlServerDataTypes.RenderSqlName(declared.SqlDataTypeOption),
                navigator.GetSqlDataTypeParameters(declared).Select(p => p.Value).ToArray(), 1, true, $"{functionName} return type");
        }
        var name = functionName?.ToUpperInvariant();
        var display = $"{name} expression";

        if (name == "EOMONTH" && parameters.Count is 1 or 2)
            return SqlResult("date", true, display);
        if (name is "DATEPART" or "DATEDIFF" or "DATEADD" &&
            parameters.Count == (name == "DATEPART" ? 2 : 3) && IsDatePartArgument(parameters[0]))
        {
            if (name == "DATEPART")
            {
                // A temporal input already carries the nullability of its particular rowset occurrence.
                var input = TryResolveExpressionDataType(parameters[1]);
                return SqlResult("int", input != null && IsTemporal(SqlName(input)) ? input.IsNullable : true, display);
            }
            if (name == "DATEDIFF") return SqlResult("int", true, display);
            var date = TryResolveExpressionDataType(parameters[2]);
            if (date is null) return null;
            var dateType = SqlName(date);
            if (IsText(dateType) || date.IsUntypedNull) return SqlResult("datetime", true, display);
            return IsTemporal(dateType) ? date with { IsNullable = true, DisplayName = display } : null;
        }

        if (name == "NEWID" && parameters.Count == 0) return SqlResult("uniqueidentifier", true, display);
        if (name is "YEAR" or "MONTH" or "DAY" && parameters.Count == 1) return SqlResult("int", true, display);
        if (name == "CHAR" && parameters.Count == 1) return SqlResult("char", true, display, length: 1);
        if (name == "FORMAT" && parameters.Count is 2 or 3) return SqlResult("nvarchar", true, display, length: 4000);
        if (name == "DATETIMEFROMPARTS" && parameters.Count == 7)
        {
            var parts = parameters.Select(TryResolveExpressionNullability).ToArray();
            bool? nullable = parts.Contains(true) ? true : parts.All(p => p == false) ? false : null;
            return SqlResult("datetime", nullable, display);
        }
        if (parameters.Count == 1 && name is "COUNT" or "COUNT_BIG" or "APPROX_COUNT_DISTINCT" or
            "MIN" or "MAX" or "SUM" or "AVG" or "STDEV" or "STDEVP" or "VAR" or "VARP")
            return AggregateResultType(name, TryResolveExpressionDataType(parameters[0]));
        if (name is "GROUPING" or "GROUPING_ID" && parameters.Count > 0)
            return SqlResult(name == "GROUPING" ? "tinyint" : "int", false, display);
        if ((name is "RANK" or "DENSE_RANK" or "ROW_NUMBER" && parameters.Count == 0 || name == "NTILE" && parameters.Count == 1) && navigator.HasFunctionCallOverClause(function))
            return SqlResult("bigint", false, display);

        if (name == "CONCAT" && parameters.Count >= 2)
        {
            var inputs = parameters.Select(TryResolveExpressionDataType).ToArray();
            // Nontext argument formatting is not yet modeled here.
            if (inputs.Any(t => t is null || !IsText(SqlName(t)))) return null;
            var unicode = inputs.Any(t => SqlName(t!) is "nvarchar" or "nchar");
            int? length = inputs.Any(t => t!.Length == -1) ? -1 : inputs.Any(t => !t!.Length.HasValue) ? null :
                Math.Min(unicode ? 4000 : 8000, inputs.Sum(t => t!.Length!.Value));
            return SqlResult(unicode ? "nvarchar" : "varchar", false, display, length);
        }

        var first = parameters.Count > 0 ? TryResolveExpressionDataType(parameters[0]) : null;
        if (first is null) return null;
        var firstName = SqlName(first);
        if (name is "LEAD" or "LAG" && parameters.Count is >= 1 and <= 3 && navigator.HasFunctionCallOverClause(function))
            return first with { IsNullable = true, DisplayName = display, IntegerLiteralPrecision = null, IsUntypedNull = false };
        if (name == "REPLACE" && parameters.Count == 3)
        {
            var inputs = parameters.Select(TryResolveExpressionDataType).ToArray();
            if (inputs.Any(t => t is null || !(IsText(SqlName(t)) || t.IsUntypedNull))) return null;
            var unicode = inputs.Any(t => SqlName(t!) is "nchar" or "nvarchar");
            int? length = first.Length == -1 ? -1 : first.Length.HasValue || first.IsUntypedNull ? (unicode ? 4000 : 8000) : null;
            return SqlResult(unicode ? "nvarchar" : "varchar", true, display, length);
        }
        if (name == "ROUND" && parameters.Count is 2 or 3 && IsNumeric(firstName!))
        {
            var operands = parameters.Select((parameter, i) => i == 0 ? first : TryResolveExpressionDataType(parameter)).ToArray();
            if (operands.Any(t => t is null)) return null;
            var nullable = NullableUnion(operands.Select(t => t!).ToArray());
            return firstName switch
            {
                "tinyint" or "smallint" => SqlResult("int", nullable, display),
                "real" => SqlResult("float", nullable, display),
                "smallmoney" => SqlResult("money", nullable, display),
                _ => first with { IsNullable = nullable, DisplayName = display }
            };
        }
        if (name == "ISNULL" && parameters.Count == 2)
        {
            var replacement = TryResolveExpressionDataType(parameters[1]);
            var result = first.IsUntypedNull ? replacement : first;
            if (result is null) return null;
            var replacementNullable = replacement?.IsNullable ?? TryResolveExpressionNullability(parameters[1]);
            bool? nullable = first.IsNullable == false || replacementNullable == false ? false :
                first.IsNullable == true && replacementNullable == true ? true : null;
            return result with { IsNullable = nullable, DisplayName = display, IntegerLiteralPrecision = null, IsUntypedNull = false };
        }
        if (name == "SUBSTRING" && parameters.Count == 3 && IsText(firstName!))
        {
            int? length = first.Length;
            if (first.Length != -1 && TryIntegerLiteral(parameters[2]) is int requested && requested >= 0)
                length = first.Length is int finite ? Math.Min(finite, requested) : null;
            var operands = parameters.Select((parameter, i) => i == 0 ? first : TryResolveExpressionDataType(parameter)).ToArray();
            return SqlResult(firstName is "nchar" or "nvarchar" ? "nvarchar" : "varchar", operands.Any(t => t is null) ? null : NullableUnion(operands.Select(t => t!).ToArray()), display, length);
        }
        if (name is "LTRIM" or "RTRIM" or "TRIM" or "LOWER" or "UPPER" && parameters.Count == 1 && IsText(firstName!))
            return SqlResult(firstName is "nchar" or "nvarchar" ? "nvarchar" : "varchar", first.IsNullable, display, first.Length);
        if (name == "ABS" && parameters.Count == 1 && IsNumeric(firstName!))
            return IsDecimal(firstName!) ? SqlResult(firstName!, first.IsNullable, display, precision: 38, scale: first.Scale) :
                SqlResult(firstName is "smallint" or "tinyint" ? "int" : firstName == "smallmoney" ? "money" : firstName == "real" ? "float" : firstName!, first.IsNullable, display);
        return null;
    }

    private RuntimeColumnDataType? AggregateResultType(string name, RuntimeColumnDataType? first)
    {
        var display = $"{name} expression";
        if (name is "COUNT" or "COUNT_BIG" or "APPROX_COUNT_DISTINCT")
            return SqlResult(name == "COUNT" ? "int" : "bigint", true, display);
        if (first is null) return null;
        var firstName = SqlName(first);
        if (name is "MIN" or "MAX" && (IsNumeric(firstName) || IsText(firstName) || firstName is "date" or "datetime" or "datetime2" or "datetimeoffset" or "smalldatetime" or "time" or "uniqueidentifier"))
            return first with { IsNullable = true, DisplayName = display };
        if (name is "SUM" or "AVG")
        {
            if (IsDecimal(firstName))
                return first.Scale is int scale ? SqlResult(firstName, true, display, precision: 38, scale: name == "AVG" ? Math.Max(6, scale) : scale) : null;
            var resultName = firstName switch
            {
                "tinyint" or "smallint" or "int" => "int", "bigint" => "bigint",
                "money" or "smallmoney" => "money", "float" or "real" => "float", _ => null
            };
            return resultName is null ? null : SqlResult(resultName, true, display);
        }
        if (name is "STDEV" or "STDEVP" or "VAR" or "VARP")
            return IsNumeric(firstName) ? SqlResult("float", true, display) : null;
        return null;
    }

    private RuntimeColumnDataType? TryCreateOperatorDataType(ScalarExpression expression)
    {
        if (navigator.TryGetUnaryExpression(expression) is { } unary &&
            navigator.TryGetUnaryExpressionOperand(unary) is { } operand &&
            TryResolveExpressionDataType(operand) is { } operandType)
        {
            var name = SqlName(operandType);
            if (unary.UnaryExpressionType == "BitwiseNot" && name is not ("tinyint" or "smallint" or "int" or "bigint")) return null;
            if (!IsNumeric(name)) return null;
            return name == "tinyint" && unary.UnaryExpressionType == "Negative"
                ? SqlResult("smallint", operandType.IsNullable, "unary expression")
                : operandType with { DisplayName = "unary expression" };
        }
        if (navigator.TryGetBinaryExpression(expression) is not { } binary ||
            navigator.TryGetBinaryExpressionOperands(binary) is not { First: { } left, Second: { } right } ||
            TryResolveExpressionDataType(left) is not { } first ||
            TryResolveExpressionDataType(right) is not { } second) return null;

        var firstName = SqlName(first);
        var secondName = SqlName(second);
        var operation = binary.BinaryExpressionType;
        var nullable = NullableUnion(first, second);
        var binaryConcat = firstName is "binary" or "varbinary" && secondName is "binary" or "varbinary";
        if (operation == "Add" && (binaryConcat || IsText(firstName) && IsText(secondName)))
        {
            var name = binaryConcat
                ? firstName == "binary" && secondName == "binary" ? "binary" : "varbinary"
                : CommonTextName(firstName, secondName);
            int? length = first.Length == -1 || second.Length == -1 ? -1 :
                first.Length is int a && second.Length is int b ? Math.Min(name is "nchar" or "nvarchar" ? 4000 : 8000, a + b) : null;
            return SqlResult(name, nullable, "concatenation", length);
        }
        if (operation is "Add" or "Subtract" &&
            (firstName is "datetime" or "smalldatetime" || secondName is "datetime" or "smalldatetime"))
        {
            static bool IsLegacyOperand(string name) =>
                name is "datetime" or "smalldatetime" or "bit" || IsNumeric(name) || IsText(name);
            if (!IsLegacyOperand(firstName) || !IsLegacyOperand(secondName)) return null;
            return SqlResult(firstName == "datetime" || secondName == "datetime" ? "datetime" : "smalldatetime",
                true, "legacy datetime arithmetic");
        }
        if (!IsNumeric(firstName) || !IsNumeric(secondName)) return null;
        if (operation is not ("Add" or "Subtract" or "Multiply" or "Divide" or "Modulo")) return null;
        if (operation == "Modulo" && (firstName is "real" or "float" || secondName is "real" or "float")) return null;
        var result = CommonDataType(first, second);
        if (result is null) return null;
        if (!IsDecimal(SqlName(result))) return result with { IsNullable = nullable, DisplayName = "arithmetic expression" };
        if (DecimalOperandShape(first, left) is not { } x || DecimalOperandShape(second, right) is not { } y) return null;
        var (p1, s1) = x;
        var (p2, s2) = y;
        var (precision, scale) = operation switch
        {
            "Add" or "Subtract" => (Math.Max(s1, s2) + Math.Max(p1 - s1, p2 - s2) + 1, Math.Max(s1, s2)),
            "Multiply" => (p1 + p2 + 1, s1 + s2),
            "Divide" => (p1 - s1 + s2 + Math.Max(6, s1 + p2 + 1), Math.Max(6, s1 + p2 + 1)),
            "Modulo" => (Math.Min(p1 - s1, p2 - s2) + Math.Max(s1, s2), Math.Max(s1, s2)),
            _ => (0, 0)
        };
        if (precision == 0) return null;
        if (precision > 38)
        {
            var integral = precision - scale;
            // Addition/subtraction reserve the operands' integral digits; the
            // extra carry digit in the nominal precision does not consume scale.
            scale = operation is "Add" or "Subtract"
                ? Math.Min(scale, Math.Max(0, 38 - Math.Max(p1 - s1, p2 - s2)))
                : operation is "Multiply" or "Divide" && integral > 32
                ? Math.Min(scale, 6)
                : Math.Max(0, Math.Min(scale, 38 - integral));
            precision = 38;
        }
        return SqlResult(firstName == "numeric" || secondName == "numeric" ? "numeric" : "decimal", nullable, "decimal arithmetic expression", precision: precision, scale: scale);
    }

    private RuntimeColumnDataType? TryCreateNullIfDataType(ScalarExpression expression)
    {
        if (navigator.TryGetNullIfExpression(expression) is not { } nullIf ||
            navigator.TryGetNullIfExpressionOperands(nullIf)?.First is not { } first) return null;
        return TryResolveExpressionDataType(first) is { } type ? type with { IsNullable = true, DisplayName = "NULLIF expression" } : null;
    }

    private RuntimeColumnDataType? TryCreateSubqueryDataType(ScalarExpression expression)
    {
        if (navigator.TryGetScalarSubquery(expression) is not { } subquery ||
            navigator.TryGetScalarSubqueryQueryExpressionId(subquery) is not { } queryId) return null;
        var rowset = boundRowsets.LastOrDefault(r => r.Id == $"{queryId}:output-rowset");
        return rowset?.Columns.Count == 1 && rowset.Columns[0].DataType is { } type
            ? type with { IsNullable = true, DisplayName = "scalar subquery" } : null;
    }

    private int? TryIntegerLiteral(ScalarExpression expression) => navigator.TryGetLiteral(expression) is { LiteralType: "Integer", Value: { } value } &&
        int.TryParse(value, out var number) ? number : null;

    // SQL Server uses an integer constant's minimum decimal precision when combining it with decimal.
    private (int Precision, int Scale)? DecimalOperandShape(RuntimeColumnDataType type, ScalarExpression expression) =>
        TryIntegerLiteral(expression) is int n ? (Math.Max(1, n.ToString(System.Globalization.CultureInfo.InvariantCulture).TrimStart('-').Length), 0) : DecimalShape(type);

    private RuntimeColumnDataType? CommonResultDataType(IReadOnlyList<RuntimeColumnDataType?> types)
    {
        if (types.Count == 0 || types.Any(t => t is null)) return null;
        // SQL Server selects the result type across all alternatives. Combining date
        // and time first would reject a valid third alternative such as datetime2.
        var first = types.Count > 2
            ? types.MaxBy(t => TemporalPrecedence(SqlName(t!)))
            : types[0];
        var result = first!;
        foreach (var type in types)
        {
            if (ReferenceEquals(first, type)) continue;
            result = CommonDataType(result, type!);
            if (result is null) return null;
        }
        return result;
    }

    private RuntimeColumnDataType? CommonDataType(RuntimeColumnDataType first, RuntimeColumnDataType second)
    {
        var firstName = SqlName(first);
        var secondName = SqlName(second);
        var nullable = NullableUnion(first, second);
        if (first.IsUntypedNull) return second with { IsNullable = nullable };
        if (second.IsUntypedNull) return first with { IsNullable = nullable };
        if ((IsTemporal(firstName) || IsNumeric(firstName) || firstName == "bit") && IsText(secondName)) return first with { IsNullable = nullable };
        if (IsText(firstName) && (IsTemporal(secondName) || IsNumeric(secondName) || secondName == "bit")) return second with { IsNullable = nullable };
        if (HasSameDataTypeContract(first, second)) return first with
        {
            IsNullable = nullable,
            IntegerLiteralPrecision = first.IntegerLiteralPrecision is int a && second.IntegerLiteralPrecision is int b ? Math.Max(a, b) : null
        };
        if (IsTemporal(firstName) && IsTemporal(secondName))
        {
            if ((firstName, secondName) is ("date", "time") or ("time", "date")) return null;
            var name = TemporalPrecedence(firstName) >= TemporalPrecedence(secondName) ? firstName : secondName;
            int? precision = null;
            if (name is "datetimeoffset" or "datetime2" or "time" &&
                TemporalPrecision(firstName, first) is int p && TemporalPrecision(secondName, second) is int q)
                precision = Math.Max(p, q);
            return SqlResult(name, nullable, "common temporal type", precision: precision);
        }
        if (IsNumeric(firstName) && IsNumeric(secondName))
        {
            string[] precedence = ["float", "real", "decimal", "money", "smallmoney", "bigint", "int", "smallint", "tinyint"];
            var higher = Array.IndexOf(precedence, IsDecimal(firstName) ? "decimal" : firstName) <= Array.IndexOf(precedence, IsDecimal(secondName) ? "decimal" : secondName) ? first : second;
            if (!IsDecimal(SqlName(higher))) return higher with { IsNullable = nullable };
            if (DecimalShape(first) is not { } x || DecimalShape(second) is not { } y) return null;
            var scale = Math.Max(x.Scale, y.Scale);
            var integral = Math.Max(x.Precision - x.Scale, y.Precision - y.Scale);
            return SqlResult(SqlName(higher), nullable, "common decimal type", precision: Math.Min(38, integral + scale), scale: Math.Min(scale, 38 - integral));
        }
        if (IsText(firstName) && IsText(secondName))
        {
            var name = CommonTextName(firstName, secondName);
            int? length = first.Length == -1 || second.Length == -1 ? -1 :
                first.Length is int a && second.Length is int b ? Math.Min(name is "nchar" or "nvarchar" ? 4000 : 8000, Math.Max(a, b)) : null;
            return SqlResult(name, nullable, "common string type", length);
        }
        return null;
    }

    private static int? TemporalPrecision(string name, RuntimeColumnDataType type) => name switch
    {
        "datetime" => 3,
        "smalldatetime" or "date" => 0,
        _ => type.Precision
    };
}
