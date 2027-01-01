using MetaAnalytics.Script.Analysis;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder
{
    // An input table describes a supplied relation. The same relation can be
    // observed directly and furnish members to any number of other readings.
    internal void ApplyTables(Plan body)
    {
        if (model.AnalyticsModelList.Count != 0 || model.TableList.Count != 0)
            throw schema.Name.Error("Import a complete model into an empty workspace.");

        owner = Add(model.AnalyticsModelList, new AnalyticsModel
            { Id = "model:" + Escape(schema.Name.Text), Name = schema.Name.Text }, x => x.Id);
        var kind = Add(model.TableKindList, new TableKind { Id = owner.Id + ":input" }, x => x.Id);
        Add(model.InputTableList, new InputTable { Id = kind.Id + ":type", TableKind = kind }, x => x.Id);
        var sources = new Dictionary<string, Source>(StringComparer.Ordinal);
        foreach (var source in schema.Sources.OrderBy(s => s.Name.Text, StringComparer.Ordinal))
        {
            var name = source.Name;
            if (IsScalar(name.Text) || !sources.TryAdd(name.Text, source))
                throw name.Error($"Duplicate table or scalar type name '{name.Text}'.");
            if (source.Fields.Count(f => f.Key) > 1)
                throw name.Error("Only one key column is supported per table.");
            tables.Add(name.Text, Add(model.TableList, new Table
            {
                Id = owner.Id + ":table:" + Escape(name.Text),
                Name = name.Text, AnalyticsModel = owner, TableKind = kind
            }, t => t.Id));
        }

        // Resolve against all declarations, including forward references.
        // Each reference is its own coordinate with a strict saved route.
        var roles = new List<Declaration>();
        foreach (var source in schema.Sources.OrderBy(s => s.Name.Text, StringComparer.Ordinal))
        {
            var name = source.Name.Text;
            foreach (var field in source.Fields)
            {
                var type = field.Type;
                if (sources.TryGetValue(type.Text, out var catalogue))
                {
                    if (field.Nullable || field.Key)
                        throw field.Name.Error("A reference requires a non-null field distinct from the table key.");
                    var key = catalogue.Fields.SingleOrDefault(f => f.Key);
                    if (key == null || key.Nullable || !IsScalar(key.Type.Text))
                        throw type.Error($"Referenced table '{type.Text}' needs one non-null scalar key.");
                    var role = TableModel.Qualified(name, field.Name.Text);
                    roles.Add(new(Kind.Role, role, [], new Symbol(type.Text)));
                    body.Choices.Add(new(role, type.Text, RoleUse.Associated, [new(name, field.Name.Text, null)]));
                    type = key.Type;
                }
                AddColumn(tables[name], field.Name, TypeId(type), field.Key, field.Nullable);
            }
        }
        body.Declarations.InsertRange(0, roles);
        foreach (var addition in additions) addition.Insert();
        try
        {
            if (body.Declarations.Count != 0 || body.Choices.Count != 0)
                AnalysisBinder.Attach(model, body);
        }
        catch
        {
            for (int i = additions.Count - 1; i >= 0; --i) additions[i].Undo();
            throw;
        }
    }
}
