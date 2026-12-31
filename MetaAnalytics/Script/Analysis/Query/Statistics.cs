using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal enum FlowBasis { Actual365, Periodic }

// All observations, eligibility decisions and iterations are native cell expressions.
internal static class Statistics
{
    private static Expr Sum(IEnumerable<Expr> terms) =>
        terms.DefaultIfEmpty(False).Aggregate((x, y) => x + y);

    private static Expr Abs(Expr x) => new(Op.Abs, x);
    private static Expr Sqrt(Expr x) => new(Op.Sqrt, x);
    private static Expr Exp(Expr x) => new(Op.Exp, x);
    private static Expr Log(Expr x) => new(Op.Log, x);
    private static Expr Square(Expr x) => x * x;
    private static Expr Present(Expr x) => x.Missing().Not();

    // Inclusive linear interpolation. Give equal observations consecutive indices.
    // The triangular weights select just the two neighbours of (n - 1) p.
    internal static Expr Percentile(Expr[] values, Expr p)
    {
        if (values.Length == 0) return Null;
        var keep = values.Select(Present).ToArray();
        var count = Sum(keep);
        var index = (count - 1) * p;
        var ranks = Enumerable.Repeat(False, values.Length).ToArray();
        for (int i = 0; i < values.Length; i++)
            for (int j = 0; j < i; j++)
            {
                var pair = keep[i].And(keep[j]);
                var before = values[i].Lt(values[j]);
                ranks[i] += If(pair, before.Not(), False);
                ranks[j] += If(pair, before, False);
            }

        var weighted = values.Select((v, i) =>
        {
            var distance = Abs(ranks[i] - index);
            return If(keep[i].And(distance.Lt(1)), v * (1 - distance), 0);
        });
        var valid = count.Gt(0).And(Present(p)).And(p.Lt(0).Or(p.Gt(1)).Not());
        return If(valid, Sum(weighted), Null);
    }

    private static Expr Mean(Expr[] values, Expr[] keep, Expr count) =>
        Sum(values.Select((v, i) => If(keep[i], v, 0))) / count;

    private static (Expr Count, Expr Variance) Sample(Expr[] values)
    {
        var keep = values.Select(Present).ToArray();
        var count = Sum(keep);
        var mean = Mean(values, keep, count);
        var squares = Sum(values.Select((v, i) => If(keep[i], Square(v - mean), 0)));
        return (count, squares / (count - 1));
    }

    internal static Expr Deviation(Expr[] values)
    {
        if (values.Length < 2) return Null;
        var (n, variance) = Sample(values);
        return If(n.Gt(1), Sqrt(variance), Null);
    }

    internal static Expr Confidence(Expr[] values, Expr level)
    {
        if (values.Length < 2) return Null;
        var (n, variance) = Sample(values);
        var valid = n.Gt(1).And(level.Gt(0)).And(level.Lt(1));
        return If(valid, CriticalValue(level) * Sqrt(variance / n), Null);
    }

    private static Expr Polynomial(Expr x, params double[] coefficients)
    {
        Expr y = coefficients[0];
        for (int i = 1; i < coefficients.Length; i++)
            y = y * x + coefficients[i];
        return y;
    }

    internal static Expr Quantile(Expr mean, Expr sd, Expr probability)
    {
        var valid = Present(mean).And(sd.Gt(0)).And(probability.Gt(0)).And(probability.Lt(1));
        var p = If(valid, probability, 0.5);
        var lower = p.Lt(0.5);
        var z = NormalMagnitude(Abs(p - 0.5), If(lower, p, 1 - p));
        return If(valid, mean + sd * If(lower, -z, z), Null);
    }

    private static Expr CriticalValue(Expr level) =>
        NormalMagnitude(level / 2, (1 - level) / 2, level.Literal is double c ? c <= 0.9515 : null);

    // Acklam's rational approximation to the inverse normal CDF. Supply the
    // smaller tail directly so 1 - (1 - p) cannot round tiny inputs to zero.
    private static Expr NormalMagnitude(Expr half, Expr tail, bool? centralOnly = null)
    {
        var r = Square(half);
        var central = half * Polynomial(r, -39.69683028665376, 220.9460984245205, -275.9285104469687,
            138.3577518672690, -30.66479806614716, 2.506628277459239) /
            Polynomial(r, -54.47609879822406, 161.5858368580409, -155.6989798598866,
                66.80131188771972, -13.28068155288572, 1);
        if (centralOnly == true) return central;
        var q = Sqrt(-2 * Log(tail));
        var outer = -Polynomial(q, -0.007784894002430293, -0.3223964580411365, -2.400758277161838,
            -2.549732539343734, 4.374664141464968, 2.938163982698783) /
            Polynomial(q, 0.007784695709041462, 0.3224671290700398, 2.445134137142996,
                3.754408661907416, 1);
        return centralOnly == false ? outer : If(tail.Lt(0.02425), outer, central);
    }

    // Hart's normal-tail approximation with the continued fraction from
    // West (2005), https://s2.smu.edu/~aleskovs/emis/sqc2/accuratecumnorm.pdf
    internal static Expr ProbabilityAbove(Expr mean, Expr sd, Expr threshold)
    {
        var valid = Present(mean).And(Present(threshold)).And(sd.Gt(0));
        var z = (threshold - mean) / sd;
        var x = Abs(z);
        var central = Polynomial(x, 0.0352624965998911, 0.700383064443688, 6.37396220353165,
            33.912866078383, 112.079291497871, 221.213596169931, 220.206867912376) /
            Polynomial(x, 0.0883883476483184, 1.75566716318264, 16.064177579207, 86.7807322029461,
                296.564248779674, 637.333633378831, 793.826512519948, 440.413735824752);
        var denominator = x + 0.65;
        for (int k = 4; k >= 1; k--) denominator = x + k / denominator;
        var outer = 0.3989422804014327 / denominator;
        var tail = If(x.Gt(38.5), 0, Exp(-0.5 * Square(x)) * If(x.Lt(7.07106781186547), central, outer));
        return If(valid, If(z.Lt(0), 1 - tail, tail), Null);
    }

    internal static (Expr Slope, Expr Intercept, Expr R2) Regress(Expr[] x, Expr[] y)
    {
        if (x.Length != y.Length) throw new ArgumentException("Regression requires paired observations.");
        if (x.Length < 2) return (Null, Null, Null);
        var keep = x.Select((v, i) => Present(v).And(Present(y[i]))).ToArray();
        var n = Sum(keep);
        var mx = Mean(x, keep, n);
        var my = Mean(y, keep, n);
        var dx = x.Select((v, i) => If(keep[i], v - mx, 0)).ToArray();
        var dy = y.Select((v, i) => If(keep[i], v - my, 0)).ToArray();
        var xx = Sum(dx.Select(Square));
        var yy = Sum(dy.Select(Square));
        var xy = Sum(dx.Select((v, i) => v * dy[i]));
        var valid = n.Gt(1).And(xx.Gt(0));
        var slope = xy / xx;
        return (If(valid, slope, Null), If(valid, my - slope * mx, Null),
            If(valid.And(yy.Gt(0)), Square(xy) / (xx * yy), Null));
    }

    // Both valuation and solving use the same clock. A deployed schedule is
    // packed in its declared input order. In a finite query a filter can leave
    // holes, so the period is the number of earlier admitted payments.
    private static ((Expr Time, Expr Amount, Expr Keep)[] Flows, Expr Units)
        Schedule((Expr Date, Expr Amount, Expr Keep)[] source, FlowBasis basis, bool packed)
    {
        if (basis == FlowBasis.Actual365) return (source, 365);
        if (basis != FlowBasis.Periodic) throw new ArgumentOutOfRangeException(nameof(basis));
        var flows = new (Expr, Expr, Expr)[source.Length];
        Expr period = 0;
        for (int i = 0; i < source.Length; i++)
        {
            var (_, amount, keep) = source[i];
            flows[i] = (packed ? (Expr)i : period, amount, keep);
            if (!packed) period += If(keep, 1, 0);
        }
        return (flows, 1);
    }

    private static (Expr Time, Expr Amount) First((Expr Time, Expr Amount, Expr Keep)[] flows)
    {
        Expr time = Null, amount = Null;
        foreach (var flow in flows.Reverse())
        {
            time = If(flow.Keep, flow.Time, time);
            amount = If(flow.Keep, flow.Amount, amount);
        }
        return (time, amount);
    }

    internal static Expr PresentValue((Expr Date, Expr Amount, Expr Keep)[] source, Expr rate,
        FlowBasis clock, bool packed = false)
    {
        var (flows, basis) = Schedule(source, clock, packed);
        if (flows.Length == 0) return Null;
        var (origin, _) = First(flows);
        var valid = basis.Gt(0).And(Present(origin)).And(rate.Gt(-1));
        var factor = If(rate.Gt(-1), 1 + rate, 1);
        var terms = new List<Expr>();
        foreach (var (time, amount, keep) in flows)
        {
            valid = valid.And(If(keep, Present(time).And(Present(amount)), True));
            terms.Add(If(keep, amount / factor.Pow((time - origin) / basis), 0));
        }
        return If(valid, Sum(terms), Null);
    }

    // Three equally spaced flows reduce to a*x^2 + b*x + c = 0 where
    // x=(1+rate)^(spacing/basis). Keep distinct positive factors, applying
    // any By predicate only after conversion to the requested rate unit.
    internal static Expr[] Rates((Expr Date, Expr Amount, Expr Keep)[] source, FlowBasis clock, bool packed = false)
    {
        var (flows, basis) = Schedule(source, clock, packed);
        var conventional = Rate(flows, basis);
        if (flows.Length < 3) return [conventional];
        if (!packed && flows.Length > 3)
        {
            if (clock == FlowBasis.Actual365) return [conventional];
            // A filtered series can have exactly three payments at arbitrary
            // input positions. Resolve those three coefficients in the target.
            var threeKept = Sum(flows.Select(f => If(f.Keep, 1, 0))).Eq(3);
            Expr Coefficient(int period) => flows.Reverse().Aggregate(Null,
                (next,f) => If(f.Keep.And(f.Time.Eq(period)), f.Amount, next));
            flows = [(0, Coefficient(0), threeKept), (1, Coefficient(1), threeKept), (2, Coefficient(2), threeKept)];
        }
        var (a, b, c) = (flows[0].Amount, flows[1].Amount, flows[2].Amount);
        var spacing = flows[1].Time - flows[0].Time;
        // Packed native positions are consecutive. The fourth position
        // distinguishes three real payments from a longer schedule.
        var three = flows.Take(3).Aggregate(True, (valid, f) =>
            valid.And(f.Keep).And(Present(f.Amount)).And(Present(f.Time)));
        if (flows.Length > 3) three = three.And(flows[3].Keep.Not());
        // A missing third date must never turn the choice of solver into
        // an unknown predicate for a valid two-payment schedule.
        var regular = If(three, spacing.Gt(0).And((flows[2].Time - flows[1].Time).Eq(spacing)), False);
        var discriminant = Square(b) - 4 * a * c;
        var real = discriminant.Lt(0).Not();
        var root = Sqrt(If(real, discriminant, 0));
        // Compute the second root via their product to avoid cancellation.
        var q = (If(b.Lt(0), root, -root) - b) / 2;
        var linear = a.Eq(0);
        var first = If(linear, -c / b, q / a);
        var second = If(linear.Or(discriminant.Eq(0)), Null, c / q);
        Expr ToRate(Expr factor) => If(real.And(factor.Gt(0)),
            If(factor.Gt(0), factor, 1).Pow(basis / If(spacing.Gt(0), spacing, 1)) - 1, Null);
        return [If(regular, ToRate(first), conventional), If(regular, ToRate(second), Null)];
    }

    // For one negative outlay and strictly later positive receipts, discounted
    // receipts are strictly decreasing and convex in u = ln(1 + rate).
    // This gives one real root in u. Apply any sign filter to the result.
    private static Expr Rate((Expr Time, Expr Amount, Expr Keep)[] flows, Expr basis)
    {
        if (flows.Length < 2) return Null;
        var (origin, amount) = First(flows);
        var outlay = -amount;
        var valid = basis.Gt(0).And(Present(origin)).And(outlay.Gt(0));
        var receipts = new List<(Expr Time, Expr Amount)>();
        var seen = flows[0].Keep;
        foreach (var f in flows.Skip(1))
        {
            var active = seen.And(f.Keep);
            valid = valid.And(If(active, f.Time.Gt(origin).And(f.Amount.Gt(0)), True));
            receipts.Add((If(active, (f.Time - origin) / basis, 0), If(active, f.Amount, 0)));
            seen = seen.Or(f.Keep);
        }
        var total = Sum(receipts.Select(r => r.Amount));
        valid = valid.And(total.Gt(0));
        var meanTime = Sum(receipts.Select(r => r.Time * r.Amount)) / total;
        // Jensen's inequality gives a lower bound, exact for a single maturity.
        var u = Log(If(valid, total / outlay, 1)) / If(valid, meanTime, 1);
        var residual = Null;
        int iterations = receipts.Count == 1 ? 0 : 10;
        for (int i = 0; i <= iterations; i++)
        {
            var discounted = receipts.Select(r =>
            {
                var exponent = -u * r.Time;
                return r.Amount * Exp(If(exponent.Gt(700), Null, exponent));
            }).ToArray();
            residual = Sum(discounted) - outlay;
            if (i < iterations)
                u += If(valid, residual / Sum(discounted.Select((v, k) => v * receipts[k].Time)), 0);
        }
        var solved = valid.And(u.Lt(700)).And(Present(residual))
            .And(Abs(residual).Gt(outlay * 1e-10).Not());
        var rate = Exp(If(solved, u, 0)) - 1;
        return If(solved.And(rate.Gt(-1)), rate, Null);
    }
}
