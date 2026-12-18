using System.Globalization;
using MetaCli.Core;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.Core.Application;
using MetaDataQuality.Core.Rules;
using MetaDataQuality.SqlServer;

internal sealed partial class MetaDataQualityCommandHandlers
{
    public void EditRules(MetaCliInvocation invocation)
    {
        try
        {
            var root = ApplicationRoot(invocation.Optional("application"));
            var listing = invocation.Command.Name == "rule-list";
            using var operationLock = listing ? null : LockApplication(root);
            var settings = DataQualityApplication.LoadSettings(root);
            var selected = invocation.Optional("database");
            var systems = settings.Systems.Where(s => s.GenerateDataQuality)
                .Select(s => (System: s, Database: SqlCheckSource.DatabaseName(s)))
                .Where(s => selected is null || selected.Equals(s.Database, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (systems.Count == 0)
                throw new InvalidOperationException(selected is null
                    ? "No database is configured for checks."
                    : $"'{selected}' is not configured for checks.");
            if (!listing && systems.Count != 1)
                throw new InvalidOperationException("Select --database from " + string.Join(", ", systems.Select(s => s.Database)) + ".");

            var anyRules = false;
            foreach (var (system, database) in systems)
            {
                var path = Path.Combine(root, "Rules", system.Key);
                var set = Directory.Exists(path) ? RuleSet.Load(path) : new RuleSet(database, []);
                if (!database.Equals(set.DatabaseName, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"The rules in {path} belong to {set.DatabaseName}, not {database}.");
                if (listing)
                {
                    if (set.Rules.Count == 0)
                        presenter.WriteInfo($"{database}: No rules yet.");
                    foreach (var rule in set.Rules.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase))
                    {
                        if (anyRules) presenter.WriteInfo("");
                        presenter.WriteKeyValueBlock($"{rule.Name} ({database})", Describe(rule));
                        anyRules = true;
                    }
                    continue;
                }

                var name = invocation.Required("name");
                var existing = set.Rules.SingleOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (existing is null && invocation.Command.Name is "rule-remove" or "rule-update" or "rule-reset-baseline")
                    throw new InvalidOperationException($"No rule named '{name}' in {database}.");

                var edited = invocation.Command.Name switch
                {
                    "rule-remove" => null,
                    "rule-reset-baseline" => ResetBaseline(existing!),
                    "rule-update" => UpdateRule(invocation, existing!),
                    _ => AddRule(invocation, existing, name, system.DefaultSchema, root, path)
                };
                var changedColumns = existing is TableRule { Expectation: FixedTable before }
                    && edited is TableRule { Expectation: FixedTable after }
                    && !before.IgnoredColumns.SequenceEqual(after.IgnoredColumns);
                var rules = set.Rules.Where(r => r != existing).ToList();
                if (edited is not null) rules.Add(edited);
                // Keep an empty workspace so the next refresh can retire the last rule.
                var updated = set with { Rules = rules };
                updated.Save(path, Path.Combine(AppContext.BaseDirectory, "DataQuality", "MetaDataQualityRule"));
                if (edited is null)
                    presenter.WriteOk();
                else if (invocation.Command.Name != "rule-reset-baseline")
                    presenter.WriteKeyValueBlock($"Saved '{name}' for {database}", Describe(edited));
                if (changedColumns || invocation.Command.Name == "rule-reset-baseline")
                    presenter.WriteInfo($"The next successful check sets the baseline for '{name}'.");
            }
            if (listing && !anyRules) presenter.WriteNext("meta-data-quality rule add");
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, $"meta-data-quality help {invocation.CommandRoute}", 4);
        }
    }

    private static BusinessRule ResetBaseline(BusinessRule rule)
    {
        if (rule is not TableRule { Expectation: FixedTable or RowCountChange { Reference: CountReference.InitialCount } })
            throw new InvalidOperationException("Only a fixed table or a row count compared to a baseline can be reset.");
        return rule with { Id = Guid.NewGuid().ToString("N") };
    }

    private static BusinessRule AddRule(MetaCliInvocation command, BusinessRule? prior, string name,
        string defaultSchema, string root, string workspace)
    {
        var type = command.Command.Token;
        if (prior is not null && RuleType(prior) != type)
            throw new InvalidOperationException($"'{name}' is a {RuleType(prior)} rule. Choose another name or remove the existing rule first.");

        var id = prior?.Id ?? Guid.NewGuid().ToString("N");
        if (type == "query")
        {
            var file = Path.GetFullPath(command.Required("file"), root);
            var relative = Path.GetRelativePath(Path.Combine(root, "Rules"), file).Replace('\\', '/');
            var query = new ViolationQuery(id, name, relative);
            query.ReadSelect(workspace);
            return WithLimits(command, query, prior);
        }

        var table = prior as TableRule;
        var schema = command.Optional("schema") ?? table?.Population.Schema ?? defaultSchema;
        var filter = type is "fixed-table" or "row-count" ? null : ReadFilter(command, table?.Population.Filter);
        var population = new Population(schema, command.Required("table"), filter);
        Expectation expectation = type switch
        {
            "fixed-table" => command.IsPresent("ignore-column")
                ? new FixedTable(command.Values("ignore-column"))
                : table?.Expectation as FixedTable ?? new FixedTable(),
            "row-count" => ReadCount(command, table?.Expectation as RowCountChange ?? new RowCountChange()),
            "missing-value" => new RequiredValue(command.Required("column")),
            "duplicate-key" => new UniqueKey(command.Values("column")),
            "ordered-pair" => new OrderedPair(command.Required("start"), command.Required("end")),
            "range" => ReadRange(command, table?.Expectation as ValueRange),
            "permitted-values" => new PermittedValues(command.Required("column"), command.Values("allow").Order(StringComparer.Ordinal).ToArray()),
            _ => throw new InvalidOperationException($"Unknown rule '{type}'.")
        };
        var rule = new TableRule(id, name, population, expectation);
        return expectation is FixedTable ? rule : WithLimits(command, rule, prior);
    }

    private static BusinessRule UpdateRule(MetaCliInvocation command, BusinessRule rule)
    {
        var filter = command.IsPresent("when") || command.IsPresent("equals");
        var clear = command.Flag("clear-filter");
        var count = command.IsPresent("direction") || command.IsPresent("compare-to");
        var limits = command.IsPresent("warn-at") || command.IsPresent("critical-at");
        var ignore = command.IsPresent("ignore-column");
        var clearIgnored = command.Flag("clear-ignored-columns");
        if (!filter && !clear && !count && !limits && !ignore && !clearIgnored)
            throw new InvalidOperationException("Specify an alarm, filter, ignored columns or row-count setting to change.");
        if (ignore && clearIgnored)
            throw new InvalidOperationException("Choose --clear-ignored-columns or supply the replacement list with --ignore-column.");
        if (filter && clear)
            throw new InvalidOperationException("Choose --clear-filter or supply a replacement filter.");
        if (filter || clear)
        {
            if (rule is not TableRule { Expectation: not (FixedTable or RowCountChange) } table)
                throw new InvalidOperationException("This rule does not support filters.");
            rule = table with { Population = table.Population with { Filter = clear ? null : ReadFilter(command, null) } };
        }
        if (count)
        {
            if (rule is not TableRule { Expectation: RowCountChange previous } table)
                throw new InvalidOperationException("Only row-count rules support --direction and --compare-to.");
            rule = table with { Expectation = ReadCount(command, previous) };
        }
        if (rule is TableRule { Expectation: FixedTable } fixedRule)
        {
            if (limits) throw new InvalidOperationException("A fixed table always raises a critical alarm on change.");
            return fixedRule with { Expectation = new FixedTable(command.Values("ignore-column")) };
        }
        if (ignore || clearIgnored)
            throw new InvalidOperationException("Only fixed-table rules support ignored columns.");
        return WithLimits(command, rule, rule);
    }

    private static BusinessRule WithLimits(MetaCliInvocation command, BusinessRule rule, BusinessRule? prior)
    {
        var warning = command.IsPresent("warn-at") ? Limit(command.Required("warn-at")) : prior?.Warning;
        var critical = command.IsPresent("critical-at") ? Limit(command.Required("critical-at")) : prior?.Critical;
        if (warning is null && critical is null && (command.IsPresent("warn-at") || command.IsPresent("critical-at")))
            throw new InvalidOperationException("Keep at least one alarm. Use --critical-at 1 to flag the first violation.");
        return rule with { Warning = warning, Critical = critical };
    }

    private static EqualityFilter? ReadFilter(MetaCliInvocation command, EqualityFilter? prior) =>
        (command.Optional("when"), command.Optional("equals")) switch
        {
            (null, null) => prior,
            ({ } column, { } value) => new EqualityFilter(column, value),
            _ => throw new InvalidOperationException("Use --when and --equals together.")
        };

    private static ValueRange ReadRange(MetaCliInvocation command, ValueRange? prior)
    {
        var column = command.Required("column");
        if (prior?.Column != column) prior = null;
        return new ValueRange(column, command.Optional("min") ?? prior?.Minimum, command.Optional("max") ?? prior?.Maximum);
    }

    private static RowCountChange ReadCount(MetaCliInvocation command, RowCountChange previous)
    {
        var reference = command.Optional("compare-to") switch
        {
            null => previous.Reference,
            "refresh" => CountReference.PreviousRefresh,
            "run" => CountReference.PreviousRun,
            "baseline" => CountReference.InitialCount,
            _ => throw new InvalidOperationException("Use --compare-to refresh, run or baseline.")
        };
        return command.Optional("direction") switch
        {
            null => previous with { Reference = reference },
            "growth" => new RowCountChange(reference, CheckShrinkage: false),
            "shrinkage" => new RowCountChange(reference, CheckGrowth: false),
            "both" => new RowCountChange(reference),
            _ => throw new InvalidOperationException("Use --direction growth, shrinkage or both.")
        };
    }

    private static Threshold? Limit(string value)
    {
        if (value.Equals("off", StringComparison.OrdinalIgnoreCase)) return null;
        if (value.EndsWith('%') && decimal.TryParse(value[..^1], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var rate))
            return new Percentage(rate);
        if (long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var count))
            return new RowCount(count);
        throw new InvalidOperationException("Use a row count or a percentage, for example 10 or 0.5%.");
    }

    private static string RuleType(BusinessRule rule) => rule switch
    {
        ViolationQuery => "query",
        TableRule table => table.Expectation switch
        {
            FixedTable => "fixed-table",
            RowCountChange => "row-count",
            RequiredValue => "missing-value",
            UniqueKey => "duplicate-key",
            OrderedPair => "ordered-pair",
            ValueRange => "range",
            PermittedValues => "permitted-values",
            _ => throw new InvalidOperationException("Unsupported expectation.")
        },
        _ => throw new InvalidOperationException("Unsupported rule.")
    };

    private static IEnumerable<(string, string)> Describe(BusinessRule definition)
    {
        yield return ("Rule", RuleType(definition));
        var sign = "";
        if (definition is ViolationQuery query)
        {
            yield return ("File", $"Rules/{query.RelativePath}");
            yield return ("Description", "Each row returned is a violation.");
        }
        else if (definition is TableRule rule)
        {
            var population = rule.Population;
            yield return ("Table", $"{population.Schema}.{population.ObjectName}");
            if (population.Filter is { } filter)
                yield return ("Filter", $"{filter.Column} = '{filter.Value.Replace("'", "''")}'");
            if (rule.Expectation is FixedTable fixedTable)
            {
                yield return ("Description", "Compares every row with the baseline.");
                if (fixedTable.IgnoredColumns.Count > 0)
                    yield return ("Ignored columns", string.Join(", ", fixedTable.IgnoredColumns));
                yield return ("Critical", "Any change");
                yield break;
            }
            if (rule.Expectation is RowCountChange count)
            {
                var reference = count.Reference switch
                {
                    CountReference.PreviousRefresh => "the previous refresh",
                    CountReference.PreviousRun => "the previous check, including manual runs",
                    CountReference.InitialCount => "the fixed baseline",
                    _ => throw new InvalidOperationException("Unknown reference.")
                };
                yield return ("Description", $"Compares the estimated row count with {reference}.");
                sign = count.CheckGrowth && count.CheckShrinkage ? "+/- " : count.CheckGrowth ? "+" : "-";
            }
            else
                yield return ("Expected", Condition(rule.Expectation));
        }
        if (definition.Warning is { } warning)
            yield return ("Warning", sign + FormatLimit(warning));
        if (definition.EffectiveCritical is { } critical)
            yield return ("Critical", sign + FormatLimit(critical));
    }

    private static string FormatLimit(Threshold limit) => limit switch
    {
        RowCount rows => $"{rows.Count} {(rows.Count == 1 ? "row" : "rows")}",
        Percentage rate => $"{rate.Percent.ToString("0.######", CultureInfo.InvariantCulture)}%",
        _ => throw new InvalidOperationException("Unsupported alarm threshold.")
    };

    private static string Condition(Expectation expectation) => expectation switch
    {
        RequiredValue required => $"{required.Column} IS NOT NULL",
        ValueRange { Minimum: not null, Maximum: not null } range => $"{range.Minimum} <= {range.Column} <= {range.Maximum}",
        ValueRange { Minimum: not null } range => $"{range.Column} >= {range.Minimum}",
        ValueRange range => $"{range.Column} <= {range.Maximum}",
        PermittedValues set => $"{set.Column} in ({string.Join(", ", set.Values.Select(v => "'" + v.Replace("'", "''") + "'"))})",
        OrderedPair pair => $"{pair.StartColumn} <= {pair.EndColumn} when both present",
        UniqueKey key => $"unique ({string.Join(", ", key.Columns)})",
        _ => throw new InvalidOperationException("Unsupported expectation.")
    };
}
