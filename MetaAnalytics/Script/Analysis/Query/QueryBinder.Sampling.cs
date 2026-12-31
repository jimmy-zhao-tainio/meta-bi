using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private readonly Dictionary<(string Role, string? Stratum, string? Column, int Size, int Seed), Bag> draws = new();

    private V Sampling(Call c, Frame f)
    {
        var a = c.Arguments;
        if (c.Operation == "approximate")
        {
            // An exact count over the supplied finite population satisfies any
            // valid requested error bound without an estimator or a second draw.
            if (a is not [{ Value: Call { Operation: "count" } }, { Name: "within" }, { Name: "confidence" }] ||
                Percentage(a[1].Value) < 0 || Percentage(a[2].Value) is <= 0 or > 100)
                throw Fail("Expected a count with non-negative tolerance and a confidence in (0%, 100%].");
            return Eval(a[0].Value, f);
        }

        if (a[1].Value is not Symbol axis || !data.Roles.TryGetValue(axis.Name, out var role))
            throw Fail("Supply a finite role for sampling.");
        var options = a.Skip(2).ToDictionary(arg => arg.Name ?? throw Fail("Expected a named sampling option."), arg => arg.Value);
        if (options.Keys.Any(key => key is not ("seed" or "replacement" or "stratifiedBy")) ||
            options.GetValueOrDefault("replacement") is not Symbol { Name: "false" } ||
            !options.TryGetValue("seed", out var seedTerm))
            throw Fail("Specify sampling without replacement and a seed.");
        var size = IntegerInput(a[0].Value);
        var seed = IntegerInput(seedTerm);
        string? column = null, stratumRole = null;
        if (options.TryGetValue("stratifiedBy", out var level))
        {
            if (level is not Symbol strata || !data.Roles.TryGetValue(strata.Name, out var binding))
                throw Fail("Specify a grouping role for stratified sampling.");
            column = RoleColumn(role.Table, strata.Name, binding, f)
                ?? throw Fail($"Independent role '{strata.Name}' cannot supply strata.");
            ValidatePath(role.Table, strata.Name, column);
            stratumRole = strata.Name;
        }
        var key = (axis.Name, stratumRole, column, size, seed);
        if (draws.TryGetValue(key, out var cached)) return cached;
        var bag = Domain(axis.Name, f);
        var rows = bag.Rows.ToArray();
        if (rows.Any(r => r.Keep != True))
            throw Fail("Bind the eligible sampling frame as an unfiltered role.");
        if (size > rows.Length) throw Fail("Requested more observations than available without replacement.");
        if (size == rows.Length) return bag;

        object Stratum(int i) => column == null ? 0 :
            ReferenceKey(role.Table, stratumRole!, column, Cell(Field(rows[i].Value, column))).Literal
            ?? throw Fail($"Missing stratum in '{column}'.");
        var groups = Enumerable.Range(0, rows.Length).GroupBy(Stratum).Select(g => g.ToArray()).ToArray();
        var plan = SamplingPlan.Draw(groups.Select(g => g.Length).ToArray(), size, seed);
        foreach (var (group, draw) in groups.Zip(plan))
            for (int j = 0; j < group.Length; j++)
                rows[group[j]] = rows[group[j]] with { Keep = ((Expr)draw.Priorities[j]).Lt(draw.Quota) };
        return draws[key] = bag with { Rows = rows };

        double Percentage(Term term) =>
            term is Call { Operation: "percent", Arguments: [var amount] } &&
            Cell(Eval(amount.Value, f)).Literal is double n ? n : throw Fail("Expected an explicit percentage.");
        int IntegerInput(Term term) => Cell(Eval(term, f)).Literal is double n &&
            n is >= 0 and <= int.MaxValue && n == Math.Truncate(n)
                ? (int)n : throw Fail("Sample size and seed require non-negative integers.");
    }
}
