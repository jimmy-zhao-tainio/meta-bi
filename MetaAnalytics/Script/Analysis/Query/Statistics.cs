using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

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

    // Acklam's rational approximation to the inverse normal CDF, specialised
    // to the upper endpoint of a central interval. Keep the small tail explicit.
    private static Expr CriticalValue(Expr level)
    {
        var half = level / 2;
        var r = Square(half);
        var central = half * Polynomial(r, -39.69683028665376, 220.9460984245205, -275.9285104469687,
            138.3577518672690, -30.66479806614716, 2.506628277459239) /
            Polynomial(r, -54.47609879822406, 161.5858368580409, -155.6989798598866,
                66.80131188771972, -13.28068155288572, 1);
        var tail = (1 - level) / 2;
        if (level.Literal is double c && c <= 0.9515) return central;
        var q = Sqrt(-2 * Log(tail));
        var outer = -Polynomial(q, -0.007784894002430293, -0.3223964580411365, -2.400758277161838,
            -2.549732539343734, 4.374664141464968, 2.938163982698783) /
            Polynomial(q, 0.007784695709041462, 0.3224671290700398, 2.445134137142996,
                3.754408661907416, 1);
        return level.Literal is double ? outer : If(tail.Lt(0.02425), outer, central);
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

    private static (Expr Date, Expr Amount) First((Expr Date, Expr Amount, Expr Keep)[] flows)
    {
        Expr date = Null, amount = Null;
        foreach (var flow in flows.Reverse())
        {
            date = If(flow.Keep, flow.Date, date);
            amount = If(flow.Keep, flow.Amount, amount);
        }
        return (date, amount);
    }

    internal static Expr PresentValue((Expr Date, Expr Amount, Expr Keep)[] flows, Expr rate, Expr basis)
    {
        if (flows.Length == 0) return Null;
        var (origin, _) = First(flows);
        var valid = basis.Gt(0).And(Present(origin)).And(rate.Gt(-1));
        var factor = If(rate.Gt(-1), 1 + rate, 1);
        var terms = new List<Expr>();
        foreach (var (date, amount, keep) in flows)
        {
            valid = valid.And(If(keep, Present(date).And(Present(amount)), True));
            terms.Add(If(keep, amount / factor.Pow((date - origin) / basis), 0));
        }
        return If(valid, Sum(terms), Null);
    }

    // Three equally spaced flows reduce to a*x^2 + b*x + c = 0 where
    // x=(1+rate)^(spacing/basis). Keep distinct positive factors, applying
    // any By predicate only after conversion to annual rates.
    internal static Expr[] Rates((Expr Date, Expr Amount, Expr Keep)[] flows, Expr basis, bool packed = false)
    {
        var conventional = Rate(flows, basis);
        if (flows.Length != 3 && (!packed || flows.Length < 3)) return [conventional];
        var (a, b, c) = (flows[0].Amount, flows[1].Amount, flows[2].Amount);
        var spacing = flows[1].Date - flows[0].Date;
        // Packed native positions are consecutive. The fourth position
        // distinguishes three real payments from a longer schedule.
        var three = flows.Take(3).Aggregate(True, (valid, f) =>
            valid.And(f.Keep).And(Present(f.Amount)).And(Present(f.Date)));
        if (flows.Length > 3) three = three.And(flows[3].Keep.Not());
        // A missing third date must never turn the choice of solver into
        // an unknown predicate for a valid two-payment schedule.
        var regular = If(three, spacing.Gt(0).And((flows[2].Date - flows[1].Date).Eq(spacing)), False);
        var discriminant = Square(b) - 4 * a * c;
        var real = discriminant.Lt(0).Not();
        var root = Sqrt(If(real, discriminant, 0));
        // Compute the second root via their product to avoid cancellation.
        var q = (If(b.Lt(0), root, -root) - b) / 2;
        var linear = a.Eq(0);
        var first = If(linear, -c / b, q / a);
        var second = If(linear.Or(discriminant.Eq(0)), Null, c / q);
        Expr Annual(Expr factor) => If(real.And(factor.Gt(0)),
            If(factor.Gt(0), factor, 1).Pow(basis / If(spacing.Gt(0), spacing, 1)) - 1, Null);
        return [If(regular, Annual(first), conventional), If(regular, Annual(second), Null)];
    }

    // For one negative outlay and strictly later positive receipts, discounted
    // receipts are strictly decreasing and convex in u = ln(1 + rate).
    // This gives one real root in u. Apply any sign filter to the result.
    private static Expr Rate((Expr Date, Expr Amount, Expr Keep)[] flows, Expr basis)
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
            valid = valid.And(If(active, f.Date.Gt(origin).And(f.Amount.Gt(0)), True));
            receipts.Add((If(active, (f.Date - origin) / basis, 0), If(active, f.Amount, 0)));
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
