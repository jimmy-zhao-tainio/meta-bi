using System.Globalization;
using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    private V Contextual(Call c, Frame f)
    {
        Expr X(int i) => Cell(Eval(c.Arguments[i].Value, f));
        return c.Operation switch
        {
            "hierarchy" => ReadTree(c, f),
            "ancestors" or "descendants" or "siblings" => Relatives(c, f),
            "toDate" => Elapsed(c.Arguments[0].Value, f),
            "shifted" => Shift(c, f),
            "upper" => S(new Expr(Op.Upper, X(0))),
            "trim" => S(new Expr(Op.Trim, X(0))),
            "text" => S(new Expr(Op.Text, X(0))),
            "round" => S(new Expr(Op.Round, X(0), X(1))),
            "today" => data.Constants.TryGetValue("today", out var date) && date is DateOnly
                ? S(AnalysisData.Cell(date)) : throw Fail("Supply today's date explicitly."),
            "years" => S(CompletedYears(X(0), X(1))),
            "date" => S(LocalDay(X(0), X(1))),
            "convert" when c.Arguments is [_, _, { Name: "at" }] => S(X(0) * Rate(X(1), X(2), f)),
            _ => throw Fail($"Unsupported context for '{c.Operation}'.")
        };
    }

    private sealed record Tree(Bag Nodes, string Parent, int Height) : V;

    private Tree ReadTree(Call c, Frame f)
    {
        if (c.Arguments is not [{ Value: Symbol role }, { Value: Property { Subject: Symbol axis } link }]
            || role.Name != axis.Name)
            throw Fail("A hierarchy needs a parent property on its role.");
        var nodes = Domain(role.Name, f, false);
        var parents = nodes.Rows.ToDictionary(r => Cell(r.Value).Literal!,
            r => Cell(Field(r.Value, link.Name)).Literal);
        // Validate the supplied forest and bound the number of steps. A native
        // comparison still decides every edge and which nodes are reachable.
        int height = 0;
        foreach (var key in parents.Keys)
        {
            HashSet<object> path = [];
            for (object? node = key; node != null; node = parents[node])
            {
                if (!parents.ContainsKey(node)) throw Fail($"Unknown parent '{node}' on '{role.Name}'.");
                if (!path.Add(node)) throw Fail($"Circular hierarchy on '{role.Name}'.");
            }
            height = Math.Max(height, path.Count - 1);
        }
        return new(nodes, link.Name, height);
    }

    private Bag Relatives(Call c, Frame f)
    {
        var generation = c.Generation();
        if (c.Arguments[0].Value is not Symbol role || !f.Members.TryGetValue(role.Name, out var member))
            throw Fail("Hierarchy navigation requires a current member.");
        var trees = defs.Values.Where(d => d.Parameters.Count == 0).Select(d => d.Body).OfType<Call>()
            .Where(t => t.Operation == "hierarchy" && t.Arguments[0].Value is Symbol a && a.Name == role.Name).ToArray();
        if (trees.Length != 1) throw Fail($"Expected one hierarchy for '{role.Name}'.");
        var (nodes, parent, height) = ReadTree(trees[0], f);
        var rows = nodes.Rows;
        Expr Parent(V v) => Cell(Field(v, parent));
        if (c.Operation == "siblings")
        {
            var link = Parent(member);
            return Where(nodes, r => link == Null || Parent(r.Value) == Null ? False :
                Parent(r.Value).Eq(link).And(Matches(member, r.Value).Not()));
        }

        if (generation > height) return nodes with { Rows = [] };
        var frontier = rows.Select(r => Matches(r.Value, member)).ToArray();
        var reached = Enumerable.Repeat(False, rows.Length).ToArray();
        var links = rows.Select(child => rows.Select(candidate => Parent(child.Value) == Null
            ? False : Parent(child.Value).Eq(Cell(candidate.Value))).ToArray()).ToArray();
        for (int step = 1; step <= (generation ?? height); step++)
        {
            var next = new Expr[rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                next[i] = Any(frontier.Select((here, j) =>
                    here.And(c.Operation == "ancestors" ? links[j][i] : links[i][j])));
                // A specified distance exposes only the final frontier.
                if (generation == null) reached[i] = reached[i].Or(next[i]);
            }
            frontier = next;
        }
        var selected = generation == null ? reached : frontier;
        return nodes with { Rows = rows.Select((r, i) => r with { Keep = selected[i] }).ToArray() };
    }

    private (Bag Days, string Level) CalendarLevel(Term term, Frame f)
    {
        if (term is not Property { Subject: Symbol calendar } level ||
            !data.Calendars.TryGetValue(calendar.Name, out var day))
            throw Fail("Bind the calendar to a day role and name a level.");
        var days = Domain(day, f, false);
        if (days.Rows.Any(r => Cell(Field(r.Value, level.Name)) == Null))
            throw Fail($"Calendar level '{level.Name}' has missing keys.");
        return (days, level.Name);
    }

    private Bag Elapsed(Term term, Frame f)
    {
        var (days, level) = CalendarLevel(term, f);
        if (!f.Members.TryGetValue(days.Axis!, out var anchor))
            throw Fail("A to-date selection requires a current day.");
        var period = Field(anchor, level);
        return Where(days, r => Matches(Field(r.Value, level), period).And(Cell(r.Value).Gt(Cell(anchor)).Not()));
    }

    private Bag Shift(Call c, Frame f)
    {
        var a = c.Arguments;
        if (a.Count < 4) throw Fail("Shifting a selection requires explicit matching keys.");
        var source = Many(Eval(a[0].Value, f));
        var offset = Cell(Eval(a[1].Value, f));
        var (days, level) = CalendarLevel(a[2].Value, f);
        if (source.Axis != days.Axis) throw Fail("Shift days within the same calendar.");
        Expr Period(Item r) => Cell(Field(r.Value, level));
        var keys = days.Rows.Select(Period).DistinctBy(x => x.Literal).ToArray();
        // Count earlier period keys so a gap in the key numbers does not
        // consume an offset. Each matching expression is evaluated at its day.
        Expr Index(Item r) => Plus(keys.Select(k => k.Lt(Period(r))));
        Expr[] MatchAt(Item r) => a.Skip(3).Select(arg => Cell(Eval(arg.Value, f.Enter(days, r)))).ToArray();
        var origins = source.Rows.Select(r => (r.Keep, Target: Index(r) + offset, Match: MatchAt(r))).ToArray();
        return Where(days, r =>
        {
            var index = Index(r);
            var match = MatchAt(r);
            return Any(origins.Select(o => o.Match.Zip(match, (x, y) => x.Eq(y))
                .Aggregate(o.Keep.And(o.Target.Eq(index)), (keep, same) => keep.And(same))));
        });
    }

    private static Expr Floor(Expr x) => new(Op.Floor, x);

    private static Expr CompletedYears(Expr from, Expr to)
    {
        // DateOnly day numbers start on 1 January 1. Count Gregorian cycles
        // from 1 March 0 so an extra leap day falls at the end of each year.
        static (Expr Year, Expr Anniversary) Parts(Expr day)
        {
            var era = Floor((day + 306) / 146097);
            var d = day + 306 - era * 146097;
            var y = Floor((d - Floor(d / 1460) + Floor(d / 36524) - Floor(d / 146096)) / 365);
            var within = d - (y * 365 + Floor(y / 4) - Floor(y / 100));
            var janFeb = within.Lt(306).Not();
            return (era * 400 + y + janFeb, If(janFeb, within - 306, within + 60));
        }
        var start = Parts(from);
        var end = Parts(to);
        return end.Year - start.Year - end.Anniversary.Lt(start.Anniversary);
    }

    private static Expr LocalDay(Expr instant, Expr offsetMinutes)
    {
        if (instant.Literal is not string text ||
            !DateTimeOffset.TryParseExact(text, "yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var utc))
            throw Fail("Supply a UTC timestamp in yyyy-MM-ddTHH:mm:ssZ form.");
        return DateOnly.FromDateTime(utc.UtcDateTime).DayNumber + Floor((utc.TimeOfDay.TotalMinutes + offsetMinutes) / 1440);
    }

    private Expr Rate(Expr currency, Expr day, Frame f)
    {
        var rate = Null;
        HashSet<(object, object)> keys = [];
        foreach (var row in Table("rates", f, unfiltered: true).Rows)
        {
            var code = Cell(Field(row.Value, "currency"));
            var date = Cell(Field(row.Value, "day"));
            if (code.Literal == null || date.Literal == null || !keys.Add((code.Literal, date.Literal)))
                throw Fail("Rates require a unique currency and day.");
            rate = If(code.Eq(currency).And(date.Eq(day)), Cell(Field(row.Value, "rate")), rate);
        }
        return rate;
    }
}
