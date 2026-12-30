using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal sealed partial class AnalysisBinder
{
    // Reject contradictions where the author has supplied the shape. A named
    // external type can still expose properties only its host knows.
    private void ValidateProperty(Property property)
    {
        Term term = property.Subject;
        var seen = new HashSet<AnalysisSymbol>();
        if (term is Symbol name && links.TryGetValue(name, out var bound))
        {
            var calendar = rows.AnalysisCalendarList.Find(c => c.AnalysisSymbol == bound);
            if (calendar != null && !ScriptCalendar.Levels(source, calendar.Hierarchy).Any(l => l.Name == property.Name))
                throw Error($"Unknown level '{name.Name}.{property.Name}'.");
        }
        while (term is Symbol or Call)
        {
            if (term is Call { Operation: "record" } record)
            {
                if (record.Arguments.All(a => a.Name != null) && !record.Arguments.Any(a => a.Name == property.Name))
                    throw Error($"Unknown field '{property.Name}'.");
                return;
            }
            AnalysisSymbol? symbol;
            if (!links.TryGetValue(term, out symbol))
            {
                if (term is not Symbol alias || !globals.TryGetValue(alias.Name, out symbol)) return;
            }
            if (!seen.Add(symbol) || declarations.GetValueOrDefault(symbol) is not { Kind: Kind.Definition } d) return;
            if (d.Parameters.Count != 0 && d.Body is not Call { Operation: "record" }) return;
            term = d.Body;
        }
    }

    private void ValidateArguments(Call call)
    {
        var (op, args) = call;
        for (int i = 0; i < args.Count; i++)
        {
            if (args[i].Name is not { } name) continue;
            bool allowed = op switch
            {
                "record" or "show" => true,
                "scope" => i > 0,
                "ordered" => name == "within" && i == args.Count - 1,
                "sample" => i >= 2 && name is "replacement" or "stratifiedBy" or "seed",
                "approximate" => i == 1 && name == "within" || i == 2 && name == "confidence",
                "presentValue" => i == 1 && name == "rate" || i == 2 && name == "basis",
                "convert" => i == 2 && name == "at",
                _ => false
            };
            if (!allowed) throw Error($"Unexpected argument '{name}' for '{op}'.");
        }

        if (op is "sample" or "top" or "bottom" && Literal(args[0].Value) is decimal count &&
            (count <= 0 || count != decimal.Truncate(count)))
            throw Error($"'{op}' requires a positive whole number.");
        if (op == "percentile") CheckFraction(args[1].Value, true);
        if (op == "confidence") CheckFraction(args[1].Value, false);
        if (op == "approximate")
        {
            if (Literal(args[1].Value) is <= 0) throw Error("The requested tolerance must be positive.");
            CheckFraction(args[2].Value, false);
        }
        if (op is "top" or "bottom" && args.Count == 4 && args[3].Value is not Symbol { Name: "ties" })
            throw Error($"Invalid tie policy for '{op}'.");
        if (op == "over" && args[2].Value is not Symbol
            { Name: "first" or "last" or "firstKnown" or "lastKnown" or "sum" or "mean" or "min" or "max" })
            throw Error("Unknown aggregation method.");

        void CheckFraction(Term term, bool inclusive)
        {
            if (Literal(term) is not { } value) return;
            if (value is < 0 or > 1 || !inclusive && value is 0 or 1)
                throw Error($"Out of range probability for '{op}'.");
        }
    }

    private static decimal? Literal(Term term) => term switch
    {
        Number n when decimal.TryParse(n.Value, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var value) => value,
        Call { Operation: "percent", Arguments: [var a] } => Literal(a.Value) / 100,
        Call { Operation: "-", Arguments: [var a] } => -Literal(a.Value),
        Call { Operation: "+", Arguments: [var a] } => Literal(a.Value),
        _ => null
    };
}
