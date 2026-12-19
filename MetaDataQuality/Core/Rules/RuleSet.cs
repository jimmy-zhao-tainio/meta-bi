using Meta.Integration;

namespace MetaDataQuality.Core.Rules;

public sealed record EqualityFilter(string Column, string Value);
public sealed record Population(string Schema, string ObjectName, EqualityFilter? Filter = null);

public abstract record Expectation;
public sealed record FixedTable : Expectation
{
    public FixedTable() : this([]) { }

    public FixedTable(IEnumerable<string> ignoredColumns) =>
        IgnoredColumns = ignoredColumns.Order(StringComparer.Ordinal).ToArray();

    public IReadOnlyList<string> IgnoredColumns { get; }
}
public enum CountReference { PreviousRefresh, PreviousRun, InitialCount }
public sealed record RowCountChange(CountReference Reference = CountReference.PreviousRefresh,
    bool CheckGrowth = true, bool CheckShrinkage = true) : Expectation;
public sealed record RequiredValue(string Column) : Expectation;
public sealed record UniqueKey(IReadOnlyList<string> Columns) : Expectation;
public sealed record OrderedPair(string StartColumn, string EndColumn) : Expectation;
public sealed record ValueRange(string Column, string? Minimum, string? Maximum) : Expectation;
public sealed record PermittedValues(string Column, IReadOnlyList<string> Values) : Expectation;

public abstract record Threshold
{
    public static void Validate(Threshold? warning, Threshold? critical)
    {
        static void ValidateLimit(Threshold? limit)
        {
            if (limit is RowCount { Count: <= 0 })
                throw new InvalidOperationException("Row thresholds must be positive integers.");
            if (limit is Percentage rate && (rate.Percent is <= 0 or > 100 || decimal.Round(rate.Percent, 6) != rate.Percent))
                throw new InvalidOperationException("Percentage thresholds must be above 0 and at most 100, with up to six decimal places.");
        }

        ValidateLimit(warning);
        ValidateLimit(critical);
        if (warning is null || critical is null) return;
        switch (warning, critical)
        {
            case (RowCount a, RowCount b) when a.Count < b.Count:
            case (Percentage low, Percentage high) when low.Percent < high.Percent:
                return;
            case (RowCount, Percentage):
                throw new InvalidOperationException("Use a row count for both thresholds.");
            case (Percentage, RowCount):
                throw new InvalidOperationException("Use a percentage for both thresholds.");
            default:
                throw new InvalidOperationException("Set the critical threshold above the warning threshold.");
        }
    }
}
public sealed record RowCount(long Count) : Threshold;
public sealed record Percentage(decimal Percent) : Threshold;

public abstract record BusinessRule(string Id, string Name, Threshold? Warning, Threshold? Critical)
{
    public Threshold? EffectiveCritical => Critical ??
        (Warning is null && this is not TableRule { Expectation: FixedTable } ? new RowCount(1) : null);
}
public sealed record TableRule(string Id, string Name, Population Population, Expectation Expectation,
    Threshold? Warning = null, Threshold? Critical = null) : BusinessRule(Id, Name, Warning, Critical);

public sealed record RuleSet(string DatabaseName, IReadOnlyList<BusinessRule> Rules)
{
    public static RuleSet Load(string path, string? database = null)
    {
        var rules = TypedWorkspaceModelMapper.Load(path, new RuleSetBinding());
        if (database != null && !database.Equals(rules.DatabaseName, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"The rules in {path} belong to {rules.DatabaseName}, not {database}.");
        return rules;
    }

    public void Save(string path, string template)
    {
        if (File.Exists(Path.Combine(path, "workspace.meta")))
            TypedWorkspaceModelMapper.Save(this, path, new RuleSetBinding());
        else
        {
            var contract = TypedWorkspaceModelMapper.LoadStateAsync(template).GetAwaiter().GetResult().Model;
            TypedWorkspaceModelMapper.Create(this, contract, new RuleSetBinding(), path, "xml");
        }
    }

    public void Validate()
    {
        static void Identifier(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 128 || name.Any(char.IsControl) || name != name.Trim())
                throw new InvalidOperationException($"Invalid name '{name}'. Use 1 to 128 characters without surrounding whitespace.");
        }

        static void Literal(string value)
        {
            if (value.Length > 4000 || value.Any(char.IsControl))
                throw new InvalidOperationException("Use a single-line comparison value of up to 4000 characters.");
        }

        Identifier(DatabaseName);
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var definition in Rules)
        {
            Identifier(definition.Name);
            if (definition.Id.Length is 0 or > 100 || definition.Id.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')) ||
                !ids.Add(definition.Id) || !names.Add(definition.Name))
                throw new InvalidOperationException($"Invalid or duplicate rule ID or name for '{definition.Name}'.");
            Threshold.Validate(definition.Warning, definition.Critical);
            if (definition is ViolationQuery query)
                query.Validate();
            if (definition is not TableRule rule) continue;
            Identifier(rule.Population.Schema);
            Identifier(rule.Population.ObjectName);
            if (rule.Population.Filter is { } filter)
            {
                Identifier(filter.Column);
                Literal(filter.Value);
            }
            switch (rule.Expectation)
            {
                case FixedTable fixedTable:
                    if (rule.Population.Filter is not null || rule.Warning is not null || rule.Critical is not null)
                        throw new InvalidOperationException("A fixed table covers the whole table and alerts on any change. Omit filters and thresholds.");
                    foreach (var column in fixedTable.IgnoredColumns) Identifier(column);
                    if (fixedTable.IgnoredColumns.Distinct(StringComparer.Ordinal).Count() != fixedTable.IgnoredColumns.Count)
                        throw new InvalidOperationException("Specify each ignored column only once.");
                    break;
                case RowCountChange change:
                    if (!change.CheckGrowth && !change.CheckShrinkage)
                        throw new InvalidOperationException("Monitor growth, shrinkage or both.");
                    if (rule.Population.Filter is not null)
                        throw new InvalidOperationException("Row-count metadata covers the entire table. Omit --when and --equals.");
                    break;
                case ValueRange range:
                    Identifier(range.Column);
                    if (range.Minimum is null && range.Maximum is null)
                        throw new InvalidOperationException("A range requires a minimum, a maximum or both.");
                    if (range.Minimum is not null) Literal(range.Minimum);
                    if (range.Maximum is not null) Literal(range.Maximum);
                    break;
                case PermittedValues allowed:
                    Identifier(allowed.Column);
                    if (allowed.Values.Count == 0 || allowed.Values.Distinct(StringComparer.Ordinal).Count() != allowed.Values.Count)
                        throw new InvalidOperationException("Supply one or more distinct permitted values.");
                    foreach (var value in allowed.Values) Literal(value);
                    break;
                case RequiredValue required:
                    Identifier(required.Column);
                    break;
                case UniqueKey key:
                    if (key.Columns.Count == 0 || key.Columns.Distinct(StringComparer.OrdinalIgnoreCase).Count() != key.Columns.Count)
                        throw new InvalidOperationException("A unique key requires one or more distinct columns.");
                    foreach (var column in key.Columns) Identifier(column);
                    break;
                case OrderedPair order:
                    Identifier(order.StartColumn);
                    Identifier(order.EndColumn);
                    if (StringComparer.OrdinalIgnoreCase.Equals(order.StartColumn, order.EndColumn))
                        throw new InvalidOperationException("Select two different columns for the comparison.");
                    break;
                default:
                    throw new InvalidOperationException($"Missing or unsupported expectation for '{rule.Name}'.");
            }
        }
    }
}
