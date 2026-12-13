using System.Globalization;
using MetaCli.Core;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.Core.Rules;

internal sealed partial class MetaDataQualityCommandHandlers
{
    public void EditRules(MetaCliInvocation invocation)
    {
        try
        {
            var root = ApplicationRoot(invocation.Optional("application"));
            var listing = invocation.Command.Name == "rule-list";
            var guided = invocation.Command.Name == "rule-add";
            if (guided && (Console.IsInputRedirected || Console.IsOutputRedirected))
                throw new InvalidOperationException("For an interactive prompt, run meta-data-quality rule add in a terminal. " +
                    "Or run meta-data-quality rule set --name Volume --table Events --row-count --warn-at 5%.");
            using var operationLock = listing ? null : LockApplication(root);
            var settings = ApplicationSettings.Load(Path.Combine(root, ApplicationSetup.Configuration));
            var selected = invocation.Optional("database");
            var systems = settings.Systems.Where(s => s.GenerateDataQuality)
                .Select(s => (System: s, Database: ApplicationTools.DatabaseName(s)))
                .Where(s => selected is null || selected.Equals(s.Database, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (systems.Count == 0)
                throw new InvalidOperationException("Select a configured database with check generation enabled.");
            if (guided && systems.Count > 1)
            {
                var index = ChooseDatabase(systems.Select(s => s.Database).ToArray());
                if (index is null) return;
                systems = [systems[index.Value]];
            }
            if (!listing && systems.Count != 1)
                throw new InvalidOperationException("Select --database from " + string.Join(", ", systems.Select(s => s.Database)) + ".");

            foreach (var (system, database) in systems)
            {
                var path = Path.Combine(root, "Rules", system.Key);
                var set = Directory.Exists(path) ? RuleSet.Load(path) : new RuleSet(database, []);
                if (!database.Equals(set.DatabaseName, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"The rules in {path} belong to {set.DatabaseName}, not {database}.");
                if (listing)
                {
                    presenter.WriteInfo($"{database}  |  {set.Rules.Count} {(set.Rules.Count == 1 ? "rule" : "rules")}");
                    if (set.Rules.Count == 0) presenter.WriteInfo("  Start with meta-data-quality rule add");
                    foreach (var rule in set.Rules.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase))
                        presenter.WriteInfo($"  {rule.Name}  |  {Describe(rule)}");
                    continue;
                }

                var added = guided ? GuidedRule(set, system.DefaultSchema, root, path,
                    message => presenter.WriteInfo(message), PromptRule) : null;
                if (guided && added is null)
                {
                    presenter.WriteInfo("Cancelled. No rule saved.");
                    return;
                }
                var name = added?.Name ?? invocation.Required("name");
                var existing = set.Rules.SingleOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                var rules = set.Rules.Where(r => r != existing).ToList();
                var remove = invocation.Command.Name == "rule-remove";
                if (remove && existing is null)
                    throw new InvalidOperationException($"No rule named '{name}' in {database}.");
                if (added is not null)
                    rules.Add(added);
                else if (!remove)
                {
                    var edited = ReadRule(invocation, existing, name, system.DefaultSchema, root, path);
                    if (invocation.Flag("reset-baseline"))
                    {
                        if (existing is not TableRule before || edited is not TableRule after ||
                            before.Population != after.Population || before.Expectation != after.Expectation ||
                            after.Expectation is not (FixedTable or RowCountChange { Reference: CountReference.InitialCount }))
                            throw new InvalidOperationException("Use --reset-baseline with an existing fixed table or baseline row count.");
                        edited = edited with { Id = Guid.NewGuid().ToString("N") };
                    }
                    rules.Add(edited);
                }

                // Keep an empty workspace after removing the last rule so a rules-only
                // source can publish an empty catalog on its next refresh.
                var updated = set with { Rules = rules };
                updated.Save(path, Path.Combine(AppContext.BaseDirectory, "DataQuality", "MetaDataQualityRule"));
                presenter.WriteInfo($"{(remove ? "Removed" : "Saved")} '{name}' for {database}. Applies on the next nightly refresh.");
                if (!remove && !guided) presenter.WriteInfo(Describe(rules[^1]));
            }
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, $"run meta-data-quality help rule {invocation.Command.Token} for options.", 4);
        }
    }

    private static BusinessRule ReadRule(MetaCliInvocation invocation, BusinessRule? existing, string name, string defaultSchema,
        string root, string workspace)
    {
        var id = existing?.Id ?? Guid.NewGuid().ToString("N");
        var prior = existing as TableRule;
        var warning = invocation.IsPresent("warn-at") ? Limit(invocation.Required("warn-at")) : existing?.Warning;
        var critical = invocation.IsPresent("critical-at") ? Limit(invocation.Required("critical-at")) : existing?.Critical;
        if (warning is null && critical is null && (invocation.IsPresent("warn-at") || invocation.IsPresent("critical-at")))
            throw new InvalidOperationException("Keep at least one alarm. Use --critical-at 1 to flag the first violation.");
        string[] tableOptions = ["table", "schema", "when", "equals", "clear-filter", "required", "unique", "start", "end",
            "column", "min", "max", "allow", "fixed", "row-count", "compare-to", "direction"];
        var hasTableOptions = tableOptions.Any(invocation.IsPresent);
        if (!hasTableOptions && !invocation.IsPresent("query") && existing is ViolationQuery saved)
            return saved with { Warning = warning, Critical = critical };
        if (invocation.Optional("query") is { } file)
        {
            if (hasTableOptions)
                throw new InvalidOperationException("Use --query alone. Define the population and condition in the SELECT.");
            var query = new ViolationQuery(id, name, QueryPath(file, root), warning, critical);
            query.ReadSelect(workspace);
            return query;
        }
        var table = invocation.Optional("table") ?? prior?.Population.ObjectName
            ?? throw new InvalidOperationException("Supply --table or --query. For guided setup use meta-data-quality rule add.");
        if (invocation.Flag("clear-filter") && (invocation.IsPresent("when") || invocation.IsPresent("equals")))
            throw new InvalidOperationException("Choose --clear-filter or supply a replacement filter.");
        var filter = (invocation.Optional("when"), invocation.Optional("equals")) switch
        {
            (null, null) => invocation.Flag("clear-filter") ? null : prior?.Population.Filter,
            ({ } column, { } value) => new EqualityFilter(column, value),
            _ => throw new InvalidOperationException("Use --when and --equals together.")
        };
        var population = new Population(invocation.Optional("schema") ?? prior?.Population.Schema ?? defaultSchema, table, filter);
        return new TableRule(id, name, population, ReadExpectation(invocation, prior?.Expectation), warning, critical);
    }

    private static string QueryPath(string file, string root) =>
        Path.GetRelativePath(Path.Combine(root, "Rules"), Path.GetFullPath(file, root)).Replace('\\', '/');

    private static Expectation ReadExpectation(MetaCliInvocation invocation, Expectation? prior)
    {
        var choices = new List<Expectation>();
        if (invocation.Flag("fixed")) choices.Add(new FixedTable());
        if (invocation.Flag("row-count") || invocation.IsPresent("compare-to") || invocation.IsPresent("direction"))
        {
            if (!invocation.Flag("row-count") && prior is not RowCountChange)
                throw new InvalidOperationException("--compare-to and --direction require --row-count.");
            var previous = prior as RowCountChange ?? new RowCountChange();
            var reference = invocation.Optional("compare-to")?.ToLowerInvariant() switch
            {
                null => previous.Reference,
                "refresh" => CountReference.PreviousRefresh,
                "run" => CountReference.PreviousRun,
                "baseline" => CountReference.InitialCount,
                _ => throw new InvalidOperationException("Use --compare-to refresh, run or baseline.")
            };
            choices.Add(invocation.Optional("direction")?.ToLowerInvariant() switch
            {
                null => previous with { Reference = reference },
                "growth" => new RowCountChange(reference, CheckShrinkage: false),
                "shrinkage" => new RowCountChange(reference, CheckGrowth: false),
                "both" => new RowCountChange(reference),
                _ => throw new InvalidOperationException("Use --direction growth, shrinkage or both.")
            });
        }
        if (invocation.Optional("required") is { } required) choices.Add(new RequiredValue(required));
        if (invocation.Values("unique") is { Count: > 0 } key) choices.Add(new UniqueKey(key));
        if (invocation.IsPresent("start") || invocation.IsPresent("end"))
            choices.Add(new OrderedPair(invocation.Required("start"), invocation.Required("end")));
        if (invocation.IsPresent("min") || invocation.IsPresent("max"))
        {
            var range = prior as ValueRange;
            var column = invocation.Optional("column") ?? range?.Column ?? invocation.Required("column");
            if (column != range?.Column) range = null;
            choices.Add(new ValueRange(column, invocation.Optional("min") ?? range?.Minimum, invocation.Optional("max") ?? range?.Maximum));
        }
        if (invocation.Values("allow") is { Count: > 0 } permitted)
            choices.Add(new PermittedValues(invocation.Required("column"), permitted));
        if (choices.Count == 0 && prior is not null && !invocation.IsPresent("column")) return prior;
        if (choices.Count != 1 || invocation.IsPresent("column") && choices[0] is not (ValueRange or PermittedValues))
            throw new InvalidOperationException("Choose one of --row-count, --fixed, --required, --unique, --start with --end, or --column with --min/--max or --allow.");
        return choices[0];
    }

    private static Threshold? Limit(string? value)
    {
        if (value is null || value.Equals("off", StringComparison.OrdinalIgnoreCase)) return null;
        if (value.EndsWith('%') && decimal.TryParse(value[..^1], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var rate))
            return new Percentage(rate);
        if (long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var count))
            return new RowCount(count);
        throw new InvalidOperationException("Use a row count or a percentage, for example 10 or 0.5%.");
    }

    private static string Describe(BusinessRule definition)
    {
        static string LimitText(string level, Threshold? limit) => limit switch
        {
            RowCount rows => $"  |  {level} at {rows.Count} {(rows.Count == 1 ? "row" : "rows")}",
            Percentage rate => $"  |  {level} at {rate.Percent.ToString(CultureInfo.InvariantCulture)}%",
            _ => ""
        };
        var limits = LimitText("warning", definition.Warning) + LimitText("critical", definition.EffectiveCritical);
        if (definition is ViolationQuery query)
            return $"Rules/{query.RelativePath}  |  expected zero rows" + limits;
        var rule = (TableRule)definition;
        var population = rule.Population;
        if (rule.Expectation is FixedTable)
            return $"{population.Schema}.{population.ObjectName}  |  fixed table (full scan)  |  critical on change";
        if (rule.Expectation is RowCountChange count)
        {
            var reference = count.Reference switch
            {
                CountReference.PreviousRefresh => "previous whole-source refresh",
                CountReference.PreviousRun => "previous run including manual checks",
                CountReference.InitialCount => "fixed baseline",
                _ => throw new InvalidOperationException("Unknown reference.")
            };
            var direction = count.CheckGrowth && count.CheckShrinkage ? "growth and shrinkage" : count.CheckGrowth ? "growth" : "shrinkage";
            return $"{population.Schema}.{population.ObjectName}  |  estimated rows, {direction} vs {reference}" + limits;
        }
        var condition = population.Filter is { } filter ? $" where {filter.Column} = '{filter.Value.Replace("'", "''")}'" : "";
        var expectation = rule.Expectation switch
        {
            RequiredValue required => $"{required.Column} must be present",
            ValueRange { Minimum: not null, Maximum: not null } range => $"{range.Minimum} <= {range.Column} <= {range.Maximum}",
            ValueRange { Minimum: not null } range => $"{range.Column} >= {range.Minimum}",
            ValueRange range => $"{range.Column} <= {range.Maximum}",
            PermittedValues set => $"{set.Column} in ({string.Join(", ", set.Values.Select(v => "'" + v.Replace("'", "''") + "'"))})",
            OrderedPair pair => $"{pair.StartColumn} <= {pair.EndColumn} when both present",
            UniqueKey key => $"unique ({string.Join(", ", key.Columns)})",
            _ => throw new InvalidOperationException("Unsupported expectation.")
        };
        return $"{population.Schema}.{population.ObjectName}{condition}  |  {expectation}" + limits;
    }
}
