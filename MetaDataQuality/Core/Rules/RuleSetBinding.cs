using System.Globalization;
using Meta.Operations.Domain;
using Meta.TypedModels;

namespace MetaDataQuality.Core.Rules;

internal sealed class RuleSetBinding : ITypedWorkspaceBinding<RuleSet>
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public RuleSet Read(InMemoryWorkspace state)
    {
        RequireContract(state.Model);
        IReadOnlyList<GenericRecord> Rows(string entity) => state.Instance.RecordsByEntity.GetValueOrDefault(entity) ?? [];
        if (Rows("RuleSet") is not [var owner])
            throw new InvalidOperationException("The rules workspace must identify exactly one database.");

        var filters = Rows("EqualityFilter").ToDictionary(r => r.Id,
            r => new EqualityFilter(r.Values["ColumnName"], r.Values["Value"]), MetaIdentity.Comparer);
        var populations = Rows("Population").ToDictionary(r => r.Id, r => new Population(
            r.Values["SchemaName"], r.Values["ObjectName"],
            r.RelationshipIds.TryGetValue("EqualityFilterId", out var id) ? filters[id] : null), MetaIdentity.Comparer);
        var thresholds = new Dictionary<string, Threshold>(MetaIdentity.Comparer);
        foreach (var row in Rows("Percentage"))
            thresholds.Add(row.RelationshipIds["ThresholdId"], new Percentage(decimal.Parse(row.Values["Percent"], NumberStyles.AllowDecimalPoint, Invariant)));
        foreach (var row in Rows("RowCount"))
            thresholds.Add(row.RelationshipIds["ThresholdId"], new RowCount(long.Parse(row.Values["Count"], NumberStyles.None, Invariant)));
        if (Rows("Threshold").Any(t => !thresholds.ContainsKey(t.Id)))
            throw new InvalidOperationException("Each threshold requires a row count or a percentage.");

        var expectations = new Dictionary<string, Expectation>(MetaIdentity.Comparer);
        var ignored = Rows("IgnoredColumn").ToLookup(r => r.RelationshipIds["FixedTableId"], r => r.Values["ColumnName"], MetaIdentity.Comparer);
        foreach (var row in Rows("FixedTable"))
            expectations.Add(row.RelationshipIds["TableRuleId"], new FixedTable(ignored[row.Id]));
        var references = new Dictionary<string, CountReference>(MetaIdentity.Comparer);
        foreach (var reference in new[] { CountReference.PreviousRefresh, CountReference.PreviousRun, CountReference.InitialCount })
            foreach (var row in Rows(reference.ToString()))
                references.Add(row.RelationshipIds["RowCountChangeId"], reference);
        foreach (var row in Rows("RowCountChange"))
        {
            if (!references.TryGetValue(row.Id, out var reference))
                throw new InvalidOperationException("Choose a reference count for each row-count rule.");
            expectations.Add(row.RelationshipIds["TableRuleId"], new RowCountChange(reference,
                bool.Parse(row.Values["CheckGrowth"]), bool.Parse(row.Values["CheckShrinkage"])));
        }
        foreach (var row in Rows("ValueRange"))
            expectations.Add(row.RelationshipIds["TableRuleId"], new ValueRange(row.Values["ColumnName"],
                row.Values.GetValueOrDefault("Minimum"), row.Values.GetValueOrDefault("Maximum")));
        var permitted = Rows("PermittedValue").ToLookup(r => r.RelationshipIds["ValueSetId"], r => r.Values["Value"], MetaIdentity.Comparer);
        foreach (var row in Rows("ValueSet"))
            expectations.Add(row.RelationshipIds["TableRuleId"], new PermittedValues(row.Values["ColumnName"],
                permitted[row.Id].Order(StringComparer.Ordinal).ToArray()));
        foreach (var row in Rows("RequiredValue"))
            expectations.Add(row.RelationshipIds["TableRuleId"], new RequiredValue(row.Values["ColumnName"]));
        foreach (var row in Rows("OrderedPair"))
            expectations.Add(row.RelationshipIds["TableRuleId"], new OrderedPair(row.Values["StartColumn"], row.Values["EndColumn"]));
        var parts = Rows("KeyPart").ToLookup(p => p.RelationshipIds["UniqueKeyId"], MetaIdentity.Comparer);
        foreach (var key in Rows("UniqueKey"))
        {
            var next = parts[key.Id].ToDictionary(p => p.RelationshipIds.GetValueOrDefault("PreviousPartId", ""), MetaIdentity.Comparer);
            var columns = new List<string>();
            var previous = "";
            while (next.Remove(previous, out var part))
            {
                columns.Add(part.Values["ColumnName"]);
                previous = part.Id;
            }
            if (next.Count != 0)
                throw new InvalidOperationException($"Disconnected key parts for '{key.Id}'.");
            expectations.Add(key.RelationshipIds["TableRuleId"], new UniqueKey(columns));
        }

        var tables = Rows("TableRule").ToDictionary(r => r.RelationshipIds["RuleId"], MetaIdentity.Comparer);
        var queries = Rows("ViolationQuery").ToDictionary(r => r.RelationshipIds["RuleId"], MetaIdentity.Comparer);
        var rules = new List<BusinessRule>();
        foreach (var row in Rows("Rule"))
        {
            var name = row.Values["Name"];
            var warning = row.RelationshipIds.TryGetValue("WarningId", out var w) ? thresholds[w] : null;
            var critical = row.RelationshipIds.TryGetValue("CriticalId", out var c) ? thresholds[c] : null;
            var table = tables.GetValueOrDefault(row.Id);
            var query = queries.GetValueOrDefault(row.Id);
            if (query is not null && table is null)
                rules.Add(new ViolationQuery(row.Id, name, query.Values["RelativePath"], warning, critical));
            else if (table is not null && query is null && expectations.TryGetValue(table.Id, out var expectation))
                rules.Add(new TableRule(row.Id, name, populations[table.RelationshipIds["PopulationId"]], expectation, warning, critical));
            else
                throw new InvalidOperationException($"Rule '{name}' needs exactly one table expectation or violation query.");
        }
        var result = new RuleSet(owner.Values["DatabaseName"], rules);
        result.Validate();
        return result;
    }

    public InMemoryWorkspace Write(RuleSet model, GenericModel contract)
    {
        RequireContract(contract);
        model.Validate();
        var instance = new GenericInstance { ModelName = contract.Name };
        GenericRecord Add(string entity, string id, string? parent = null, string? parentId = null)
        {
            var row = new GenericRecord { Id = id };
            if (parent is not null) row.RelationshipIds.Add(parent, parentId!);
            instance.GetOrCreateEntityRecords(entity).Add(row);
            return row;
        }

        void SetLimit(GenericRecord rule, string role, Threshold? limit)
        {
            if (limit is null) return;
            var id = rule.Id + ":" + role;
            Add("Threshold", id);
            rule.RelationshipIds.Add(role + "Id", id);
            switch (limit)
            {
                case RowCount count:
                    Add("RowCount", id, "ThresholdId", id).Values.Add("Count", count.Count.ToString(Invariant));
                    break;
                case Percentage rate:
                    Add("Percentage", id, "ThresholdId", id).Values.Add("Percent", rate.Percent.ToString("0.######", Invariant));
                    break;
                default: throw new InvalidOperationException("Unsupported threshold.");
            }
        }

        var owner = Add("RuleSet", "default");
        owner.Values.Add("DatabaseName", model.DatabaseName);
        foreach (var definition in model.Rules)
        {
            var row = Add("Rule", definition.Id, "RuleSetId", owner.Id);
            row.Values.Add("Name", definition.Name);
            SetLimit(row, "Warning", definition.Warning);
            SetLimit(row, "Critical", definition.EffectiveCritical);
            if (definition is ViolationQuery query)
            {
                Add("ViolationQuery", row.Id, "RuleId", row.Id).Values.Add("RelativePath", query.RelativePath);
                continue;
            }
            var rule = (TableRule)definition;
            var population = Add("Population", rule.Id);
            population.Values.Add("SchemaName", rule.Population.Schema);
            population.Values.Add("ObjectName", rule.Population.ObjectName);
            if (rule.Population.Filter is { } filter)
            {
                var condition = Add("EqualityFilter", rule.Id);
                condition.Values.Add("ColumnName", filter.Column);
                condition.Values.Add("Value", filter.Value);
                population.RelationshipIds.Add("EqualityFilterId", condition.Id);
            }
            var table = Add("TableRule", rule.Id, "RuleId", row.Id);
            table.RelationshipIds.Add("PopulationId", population.Id);
            switch (rule.Expectation)
            {
                case FixedTable fixedTable:
                    var snapshot = Add("FixedTable", rule.Id, "TableRuleId", table.Id);
                    for (var i = 0; i < fixedTable.IgnoredColumns.Count; i++)
                        Add("IgnoredColumn", $"{rule.Id}:{i + 1}", "FixedTableId", snapshot.Id)
                            .Values.Add("ColumnName", fixedTable.IgnoredColumns[i]);
                    break;
                case RowCountChange change:
                    var comparison = Add("RowCountChange", rule.Id, "TableRuleId", table.Id);
                    comparison.Values.Add("CheckGrowth", change.CheckGrowth ? "true" : "false");
                    comparison.Values.Add("CheckShrinkage", change.CheckShrinkage ? "true" : "false");
                    Add(change.Reference.ToString(), rule.Id, "RowCountChangeId", comparison.Id);
                    break;
                case ValueRange range:
                    var bounds = Add("ValueRange", rule.Id, "TableRuleId", table.Id);
                    bounds.Values.Add("ColumnName", range.Column);
                    if (range.Minimum is not null) bounds.Values.Add("Minimum", range.Minimum);
                    if (range.Maximum is not null) bounds.Values.Add("Maximum", range.Maximum);
                    break;
                case PermittedValues allowed:
                    var set = Add("ValueSet", rule.Id, "TableRuleId", table.Id);
                    set.Values.Add("ColumnName", allowed.Column);
                    var index = 0;
                    foreach (var value in allowed.Values.Order(StringComparer.Ordinal))
                        Add("PermittedValue", $"{rule.Id}:{++index}", "ValueSetId", set.Id).Values.Add("Value", value);
                    break;
                case RequiredValue required:
                    Add("RequiredValue", rule.Id, "TableRuleId", table.Id).Values.Add("ColumnName", required.Column);
                    break;
                case OrderedPair order:
                    var pair = Add("OrderedPair", rule.Id, "TableRuleId", table.Id);
                    pair.Values.Add("StartColumn", order.StartColumn);
                    pair.Values.Add("EndColumn", order.EndColumn);
                    break;
                case UniqueKey key:
                    var unique = Add("UniqueKey", rule.Id, "TableRuleId", table.Id);
                    string? previous = null;
                    foreach (var column in key.Columns)
                    {
                        var part = Add("KeyPart", rule.Id + ":" + column, "UniqueKeyId", unique.Id);
                        part.Values.Add("ColumnName", column);
                        if (previous is not null) part.RelationshipIds.Add("PreviousPartId", previous);
                        previous = part.Id;
                    }
                    break;
            }
        }
        return new InMemoryWorkspace(contract, instance);
    }

    private static void RequireContract(GenericModel contract)
    {
        if (contract.Name != "MetaDataQualityRule")
            throw new InvalidOperationException("Select a MetaDataQualityRule workspace.");
    }
}
