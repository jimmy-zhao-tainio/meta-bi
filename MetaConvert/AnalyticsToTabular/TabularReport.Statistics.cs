using System.Globalization;
using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToTabular;

public static partial class TabularReport
{
    private static string StatisticReading(SampleReading reading, Func<string, string> column,
        Func<string, string> measure, Func<MemberExpression, string> expression)
    {
        var key = column(reading.KeyId);
        // The fit uses the whole sample even on a detail row. Only the
        // prediction input or probability threshold uses the display context.
        string Observation(string id) =>
            $"VAR __ByKey = {key} RETURN CALCULATE({measure(id)}, {key} = __ByKey)";
        var fields = $"\"@ByY\", {Observation(reading.ValueId)}";
        var keep = "NOT ISBLANK([@ByY])";
        if (reading.PredictorId is { } predictor)
        {
            fields += $", \"@ByX\", {Observation(predictor)}";
            keep += " && NOT ISBLANK([@ByX])";
        }
        var vars = reading.At is { } at ? $"VAR __ByAt = {expression(at)} " : "";
        vars += $"VAR __BySample = FILTER(ADDCOLUMNS(ALL({key}), {fields}), {keep}) " +
            "VAR __ByN = COUNTROWS(__BySample) ";
        string Result(string value) => $"({vars}RETURN {value})";

        if (reading.Statistic == SampleStatistic.Percentile)
        {
            if (reading.Parameter is not (>= 0 and <= 1)) return "BLANK()";
            var p = reading.Parameter.Value.ToString("R", CultureInfo.InvariantCulture);
            return reading.Parameter switch
            {
                0 => Result("MINX(__BySample, [@ByY])"),
                1 => Result("MAXX(__BySample, [@ByY])"),
                _ => Result($"IF(__ByN > 1, PERCENTILEX.INC(__BySample, [@ByY], {p}), MINX(__BySample, [@ByY]))")
            };
        }

        // Equal inputs can have a rounded mean. Keep constant samples exact.
        static string Squares(string axis) =>
            $"IF(MINX(__BySample, [@By{axis}]) == MAXX(__BySample, [@By{axis}]), 0, " +
            $"SUMX(__BySample, VAR __ByD = [@By{axis}] - __ByMean{axis} RETURN __ByD * __ByD))";
        vars += "VAR __ByMeanY = AVERAGEX(__BySample, [@ByY]) ";
        if (reading.Statistic == SampleStatistic.Mean) return Result("__ByMeanY");
        if (reading.PredictorId != null)
        {
            vars += "VAR __ByMeanX = AVERAGEX(__BySample, [@ByX]) " +
                $"VAR __ByXX = {Squares("X")} " +
                "VAR __ByXY = SUMX(__BySample, ([@ByX] - __ByMeanX) * ([@ByY] - __ByMeanY)) " +
                "VAR __BySlope = DIVIDE(__ByXY, __ByXX) ";
            var fit = reading.Statistic switch
            {
                SampleStatistic.Slope => "__BySlope",
                SampleStatistic.Intercept => "__ByMeanY - __BySlope * __ByMeanX",
                SampleStatistic.RSquared => $"DIVIDE(__ByXY * __ByXY, __ByXX * {Squares("Y")})",
                SampleStatistic.Prediction when reading.At != null =>
                    "IF(NOT ISBLANK(__ByAt), __ByMeanY + __BySlope * (__ByAt - __ByMeanX))",
                _ => throw new InvalidOperationException("Unsupported regression reading.")
            };
            return Result($"IF(__ByN > 1 && __ByXX > 0, {fit})");
        }

        vars += $"VAR __BySD = IF(__ByN > 1, SQRT(DIVIDE({Squares("Y")}, __ByN - 1))) ";
        if (reading.Statistic == SampleStatistic.Deviation) return Result("__BySD");
        if (reading.Statistic == SampleStatistic.ProbabilityAbove && reading.At != null)
            return Result(NormalTail("__ByMeanY", "__BySD", "__ByAt", true));
        if (reading.Statistic is SampleStatistic.LowerBound or SampleStatistic.UpperBound)
        {
            if (reading.Parameter is not (> 0 and < 1)) return "BLANK()";
            var level = reading.Parameter.Value.ToString("R", CultureInfo.InvariantCulture);
            var sign = reading.Statistic == SampleStatistic.LowerBound ? "-" : "+";
            vars += $"VAR __ByCritical = -NORM.S.INV((1 - {level}) / 2) ";
            return Result($"IF(__ByN > 1, __ByMeanY {sign} __ByCritical * DIVIDE(__BySD, SQRT(__ByN)))");
        }
        throw new InvalidOperationException("Unsupported sample reading.");
    }

    private static string QuantileExpression(NormalQuantile q, Func<MemberExpression, string> read) =>
        $"(VAR __ByCentre = {read(q.Centre)} VAR __BySpread = {read(q.Spread)} " +
        $"VAR __ByP = {read(q.Probability)} " +
        "VAR __ByValid = NOT ISBLANK(__ByCentre) && __BySpread > 0 && __ByP > 0 && __ByP < 1 " +
        "RETURN IF(__ByValid, __ByCentre + __BySpread * NORM.S.INV(IF(__ByValid, __ByP, 0.5)), BLANK()))";

    private static string NormalTail(string centre, string spread, string threshold, bool above)
    {
        // Reflect the upper tail so small probabilities use the CDF directly.
        var delta = above ? "__ByCentre - __ByThreshold" : "__ByThreshold - __ByCentre";
        return $"(VAR __ByCentre = {centre} VAR __BySpread = {spread} VAR __ByThreshold = {threshold} " +
            "RETURN IF(ISBLANK(__ByCentre) || ISBLANK(__BySpread) || __BySpread <= 0 || ISBLANK(__ByThreshold), " +
            $"BLANK(), NORM.S.DIST(DIVIDE({delta}, __BySpread), TRUE())))";
    }
}
