using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string TextExpression(MemberFunction f, Func<MemberExpression, string> read)
    {
        var variables = $"VAR __ByInput = {read(f.Operand)} ";
        var missing = "ISBLANK(__ByInput)";
        if (f.Other != null)
        {
            variables += $"VAR __ByOtherText = {read(f.Other)} ";
            if (f.Function != ScalarFunction.ParseInteger) missing += " || ISBLANK(__ByOtherText)";
        }
        var value = f.Function switch
        {
            ScalarFunction.ExactText when f.Other != null => "IF(EXACT(__ByInput, __ByOtherText), 1, 0)",
            // Fold both strings then use literal FIND. SEARCH interprets * and ? as wildcards.
            ScalarFunction.FindText when f.Other != null =>
                "(VAR __ByFound = FIND(UPPER(__ByInput), UPPER(__ByOtherText), 1, 0) " +
                "RETURN IF(LEN(__ByInput) > 0 && __ByFound > 0, __ByFound))",
            // Both directions use printable ASCII, independent of the server code page.
            ScalarFunction.CharacterCode when f.Other == null =>
                "IF(LEN(__ByInput) > 0, (VAR __ByCode = UNICODE(__ByInput) " +
                "RETURN IF(__ByCode >= 32 && __ByCode <= 126, __ByCode)))",
            ScalarFunction.Character when f.Other == null =>
                "IF(__ByInput >= 32 && __ByInput <= 126, UNICHAR(__ByInput))",
            ScalarFunction.ParseInteger => ParseInteger(f.Other == null ? "BLANK()" : "__ByOtherText"),
            _ => throw new InvalidOperationException("Invalid text operation.")
        };
        return $"({variables}RETURN IF({missing}, BLANK(), {value}))";
    }

    // Validate before conversion. An optional sign and 1..15 ASCII digits
    // give a locale-independent integer exactly representable on both servers.
    private static string ParseInteger(string invalid) =>
        "(VAR __ByLength = LEN(__ByInput) " +
        "VAR __ByDigits = __ByLength - IF(LEFT(__ByInput, 1) IN {\"+\", \"-\"}, 1, 0) " +
        "VAR __ByBad = FILTER(GENERATESERIES(1, MIN(16, __ByLength)), " +
        "FIND(MID(__ByInput, [Value], 1), IF([Value] = 1, \"+-0123456789\", \"0123456789\"), 1, 0) = 0) " +
        $"RETURN IF(__ByDigits >= 1 && __ByDigits <= 15 && ISEMPTY(__ByBad), VALUE(__ByInput), {invalid}))";
}
