using System.Globalization;
using MetaAnalytics.Script;

namespace MetaConvert.AnalyticsToMultiDimensional;

public static partial class CubeReport
{
    private static string StatisticReading(SampleReading reading, Func<string, string> members,
        Func<string, string> measure, Func<MemberExpression, string> expression, Func<string, string, string> define)
    {
        var y = measure(reading.ValueId);
        var present = $"NonEmpty({members(reading.KeyId)}, {{{y}}})";
        if (reading.PredictorId is { } predictor)
        {
            var x = measure(predictor);
            var pairs = $"NonEmpty({present}, {{{x}}})";
            var valid = $"Count({pairs}) > 1 AND Max({pairs}, {x}) > Min({pairs}, {x})";
            var args = $"{pairs}, {y}, {x}";
            var at = reading.At == null ? null : expression(reading.At);
            if (at != null) valid += $" AND NOT IsEmpty({at})";
            if (reading.Statistic == SampleStatistic.RSquared)
                valid += $" AND Max({pairs}, {y}) > Min({pairs}, {y})";
            var fit = reading.Statistic switch
            {
                SampleStatistic.Slope => $"LinRegSlope({args})",
                SampleStatistic.Intercept => $"LinRegIntercept({args})",
                SampleStatistic.RSquared => $"LinRegR2({args})",
                SampleStatistic.Prediction when at != null => $"LinRegPoint({at}, {args})",
                _ => throw new InvalidOperationException("Unsupported regression reading.")
            };
            return $"IIF({valid}, {fit} HINT STRICT, NULL)";
        }

        string Bind(string name, string body) => define("__By" + name, body);
        var n = Bind("N", $"Count({present})");
        if (reading.Statistic == SampleStatistic.Percentile)
        {
            if (reading.Parameter is not (>= 0 and <= 1)) return "NULL";
            var p = reading.Parameter.Value.ToString("R", CultureInfo.InvariantCulture);
            var position = Bind("Position", $"({n} - 1) * {p}");
            var fraction = Bind("Fraction", $"{position} - VBA!Int({position})");
            var ordered = $"Order({present}, {y}, BASC)";
            string At(int offset) => $"Sum(Tail(Head({ordered}, VBA!Int({position}) + {offset}), 1), {y})";
            return $"IIF({n} > 0, ({At(1)} * (1 - {fraction}) + {At(2)} * {fraction}) HINT STRICT, NULL)";
        }

        var mean = Bind("Mean", $"Avg({present}, {y})");
        if (reading.Statistic == SampleStatistic.Mean) return mean;
        var sd = Bind("Deviation", $"IIF({n} > 1, Stdev({present}, {y}) HINT STRICT, NULL)");
        if (reading.Statistic == SampleStatistic.Deviation) return sd;
        if (reading.Statistic == SampleStatistic.ProbabilityAbove && reading.At != null)
            return NormalTail(mean, sd, expression(reading.At), true, define);
        if (reading.Statistic is SampleStatistic.LowerBound or SampleStatistic.UpperBound)
        {
            if (reading.Parameter is not (> 0 and < 1)) return "NULL";
            var critical = CriticalValue(reading.Parameter.Value).ToString("R", CultureInfo.InvariantCulture);
            var sign = reading.Statistic == SampleStatistic.LowerBound ? "-" : "+";
            return $"IIF({n} > 1, ({mean} {sign} {critical} * {sd} / VBA!Sqr({n})) HINT STRICT, NULL)";
        }
        throw new InvalidOperationException("Unsupported sample reading.");
    }

    private static string NormalTail(string centre, string spread, string threshold, bool above,
        Func<string, string, string> define)
    {
        var mean = define("__ByCentre", centre);
        var sd = define("__BySpread", spread);
        var at = define("__ByThreshold", threshold);
        var delta = above ? $"{mean} - {at}" : $"{at} - {mean}";
        var z = define("__ByZ", $"Divide({delta}, {sd})");
        var distance = define("__ByDistance", $"VBA!Abs({z})");
        var tail = define("__ByTail", TailExpression(distance));
        // TailExpression gives the smaller tail. Complement only the larger one.
        var valid = $"NOT IsEmpty({mean}) AND NOT IsEmpty({sd}) AND {sd} > 0 AND NOT IsEmpty({at})";
        return $"IIF({valid}, IIF({z} > 0, 1 - {tail}, {tail}) HINT STRICT, NULL)";
    }

    // SSAS Multidimensional has no Excel normal quantile. Only the authored
    // confidence level is constant. The fitted tail runs on the server using
    // the same Hart / West approximation as Analysis.Query.Statistics.
    private static ReadOnlySpan<double> Numerator =>
        [0.0352624965998911, 0.700383064443688, 6.37396220353165, 33.912866078383,
         112.079291497871, 221.213596169931, 220.206867912376];
    private static ReadOnlySpan<double> Denominator =>
        [0.0883883476483184, 1.75566716318264, 16.064177579207, 86.7807322029461,
         296.564248779674, 637.333633378831, 793.826512519948, 440.413735824752];

    private static string TailExpression(string x)
    {
        string Polynomial(ReadOnlySpan<double> coefficients)
        {
            var result = coefficients[0].ToString("R", CultureInfo.InvariantCulture);
            foreach (var c in coefficients[1..])
                result = FormattableString.Invariant($"({result} * {x} + {c:R})");
            return result;
        }
        var d = $"({x} + 0.65)";
        for (int k = 4; k >= 1; k--) d = $"({x} + {k} / {d})";
        return $"IIF({x} > 38.5, 0, VBA!Exp(-0.5 * {x} * {x}) * IIF({x} < 7.07106781186547, " +
            $"{Polynomial(Numerator)} / {Polynomial(Denominator)}, 0.3989422804014327 / {d}))";
    }

    private static double CriticalValue(double confidence)
    {
        static double Polynomial(ReadOnlySpan<double> coefficients, double x)
        {
            double result = 0;
            foreach (var c in coefficients) result = result * x + c;
            return result;
        }
        double low = 0, high = 9;
        for (int i = 0; i < 60; i++)
        {
            double x = (low + high) / 2;
            double d = x + .65;
            for (int k = 4; k >= 1; k--) d = x + k / d;
            var tail = Math.Exp(-.5 * x * x) * (x < 7.07106781186547
                ? Polynomial(Numerator, x) / Polynomial(Denominator, x) : .3989422804014327 / d);
            if (tail > (1 - confidence) / 2) low = x;
            else high = x;
        }
        return (low + high) / 2;
    }
}
