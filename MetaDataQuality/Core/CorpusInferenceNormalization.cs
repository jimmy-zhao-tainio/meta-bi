using System.Globalization;
using MetaTransformScript;

namespace MetaDataQuality.Core;

internal static class CorpusInferenceNormalization
{
    public static bool IsStrictSubset(
        IReadOnlySet<string> candidateSubset,
        IReadOnlySet<string> superset)
    {
        if (candidateSubset.Count >= superset.Count)
        {
            return false;
        }

        foreach (var value in candidateSubset)
        {
            if (!superset.Contains(value))
            {
                return false;
            }
        }

        return true;
    }

    public static string FormatIdentifierPart(string value) =>
        value.Trim().Length == value.Length
            ? TransformScriptSqlIdentifier.FormatParts([value])
            : "[" + value.Replace("]", "]]", StringComparison.Ordinal) + "]";

    public static string FormatRatio(double value) =>
        value.ToString("0.####", CultureInfo.InvariantCulture);

    public static int ParseOrdinalOrMax(string ordinal)
    {
        return int.TryParse(ordinal, out var parsed)
            ? parsed
            : int.MaxValue;
    }
}
