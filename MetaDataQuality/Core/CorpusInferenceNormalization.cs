using System.Globalization;
using MetaTransformScript;

namespace MetaDataQuality.Core;

internal static class CorpusInferenceNormalization
{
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
