using MetaDataQuality.Core.Rules;

internal sealed partial class MetaDataQualityCommandHandlers
{
    private static string? PromptRule()
    {
        Console.Write("> ");
        return Console.ReadLine();
    }

    private int? ChooseDatabase(string[] names)
    {
        presenter.WriteInfo("Which database?");
        for (var i = 0; i < names.Length; i++)
            presenter.WriteInfo($"  {i + 1}  {names[i]}");
        while (PromptRule() is { } choice && choice != ":q")
        {
            if (int.TryParse(choice, out var number) && number >= 1 && number <= names.Length)
                return number - 1;
            presenter.WriteInfo("Enter a number or :q to cancel.");
        }
        return null;
    }

    internal static BusinessRule? GuidedRule(RuleSet set, string schema, string root, string workspace,
        Action<string> write, Func<string?> read)
    {
        string Ask(string question, string? suggestion = null)
        {
            write(suggestion is null ? question : $"{question} [{suggestion}]");
            while (true)
            {
                var value = read()?.Trim();
                if (value is null or ":q") throw new OperationCanceledException();
                if (value.Length > 0) return value;
                if (suggestion is not null) return suggestion;
                write("Enter a value or :q to cancel.");
            }
        }

        int Choose(string question, int count, string? suggestion = null)
        {
            while (true)
            {
                if (int.TryParse(Ask(question, suggestion), out var choice) && choice >= 1 && choice <= count)
                    return choice;
                write($"Choose 1 to {count}.");
            }
        }

        Threshold? AskLimit(string question, string suggestion, bool query, Threshold? warning = null)
        {
            while (true)
            {
                try
                {
                    var value = Limit(Ask(question, suggestion));
                    if (value is Percentage && query)
                    {
                        write("A query returns exceptions only. Use a row count.");
                        continue;
                    }
                    Threshold.Validate(warning, value);
                    return value;
                }
                catch (InvalidOperationException ex) { write(ex.Message); }
            }
        }

        try
        {
            write($"{set.DatabaseName}  |  Enter accepts a suggestion. :q cancels.");
            write("1  Table contents changed (full scan)    2  Row count changed (metadata)");
            write("3  Missing value    4  Duplicate key    5  Dates or values out of order");
            write("6  Outside range    7  Unexpected value    8  SQL returns exceptions");
            var type = Choose("What should trigger a finding?", 8);
            var id = Guid.NewGuid().ToString("N");
            BusinessRule rule;
            if (type == 8)
            {
                var path = Ask("SQL file under Rules, for example Rules/Balance.sql");
                var query = new ViolationQuery(id, Path.GetFileNameWithoutExtension(path), QueryPath(path, root));
                query.ReadSelect(workspace);
                rule = query;
            }
            else
            {
                var table = Ask($"Table name or schema.table [{schema} schema]");
                var parts = table.Split('.', 2, StringSplitOptions.TrimEntries);
                var population = new Population(parts.Length == 2 ? parts[0] : schema, parts[^1]);
                string? Bound(string question)
                {
                    var value = Ask(question, "none");
                    return value == "none" ? null : value;
                }
                string[] Parts(string question) => Ask(question).Split(',', StringSplitOptions.TrimEntries);
                Expectation expectation = type switch
                {
                    1 => new FixedTable(),
                    2 => new RowCountChange(Choose("Compare with  1 Last whole-source refresh  2 Last run  3 First count", 3, "1") switch
                    {
                        1 => CountReference.PreviousRefresh,
                        2 => CountReference.PreviousRun,
                        _ => CountReference.InitialCount
                    }),
                    3 => new RequiredValue(Ask("Required column")),
                    4 => new UniqueKey(Parts("Key columns, separated by commas")),
                    5 => new OrderedPair(Ask("Start column"), Ask("End column")),
                    6 => new ValueRange(Ask("Column"), Bound("Minimum, inclusive"), Bound("Maximum, inclusive")),
                    _ => new PermittedValues(Ask("Column"), Parts("Permitted values, separated by commas"))
                };
                if (expectation is RowCountChange change)
                {
                    var direction = Choose("Watch  1 Both directions  2 Growth  3 Shrinkage", 3, "1");
                    expectation = change with { CheckGrowth = direction != 3, CheckShrinkage = direction != 2 };
                }
                var label = type switch
                {
                    1 => "contents", 2 => "volume", 3 => "required value", 4 => "key",
                    5 => "order", 6 => "range", _ => "values"
                };
                rule = new TableRule(id, $"{population.ObjectName} {label}", population, expectation);
            }

            if (type != 1)
            {
                write(type == 8 ? "Enter a row count or off." : "Enter a count, a percentage such as 5%, or off.");
                while (true)
                {
                    var warning = AskLimit("Warn at", "off", type == 8);
                    var critical = AskLimit("Critical at", warning is null ? "1" : "off", type == 8, warning);
                    if (warning is not null || critical is not null)
                    {
                        rule = rule with { Warning = warning, Critical = critical };
                        break;
                    }
                    write("Choose at least one alarm.");
                }
            }

            do
            {
                rule = rule with { Name = Ask("Rule name", rule.Name) };
                if (!set.Rules.Any(r => r.Name.Equals(rule.Name, StringComparison.OrdinalIgnoreCase))) break;
                write("That name is already in use. Choose another or use rule set to edit it.");
            } while (true);
            new RuleSet(set.DatabaseName, [rule]).Validate();
            write($"{rule.Name}  |  {Describe(rule)}");
            return Ask("Save for the next nightly refresh? (y/n)", "n").ToLowerInvariant() is "y" or "yes" ? rule : null;
        }
        catch (OperationCanceledException) { return null; }
    }
}
