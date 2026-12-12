// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaTransformPatternInstance;
public sealed class MetaTransformPatternInstanceWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaTransformPatternInstance.MetaTransformPatternInstanceModel>
{
    public global::MetaTransformPatternInstance.MetaTransformPatternInstanceModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaTransformPatternInstance", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaTransformPatternInstance' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaTransformPatternInstance.MetaTransformPatternInstanceModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformPatternInstance.TransformPatternInstance>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformPatternInstance"))
        {
            var row = new global::MetaTransformPatternInstance.TransformPatternInstance
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.TransformPatternId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformPatternId");
            typed.TransformPatternInstanceList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformPatternInstance.TransformPatternInstancePlaceholder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformPatternInstancePlaceholder"))
        {
            var row = new global::MetaTransformPatternInstance.TransformPatternInstancePlaceholder
            {
                Id = source.Id
            };
            row.SqlText = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SqlText");
            row.TransformPatternPlaceholderId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformPatternPlaceholderId");
            typed.TransformPatternInstancePlaceholderList.Add(row);
            index1.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformPatternInstancePlaceholder"))
        {
            var row = index1[source.Id];
            row.TransformPatternInstance = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformPatternInstanceId", index0);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaTransformPatternInstance.MetaTransformPatternInstanceModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaTransformPatternInstance"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformPatternInstanceList, row => row.Id, "TransformPatternInstance");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformPatternInstancePlaceholderList, row => row.Id, "TransformPatternInstancePlaceholder");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.TransformPatternId is not null)
                target.Values.Add("TransformPatternId", row.TransformPatternId);
            instance.GetOrCreateEntityRecords("TransformPatternInstance").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SqlText is not null)
                target.Values.Add("SqlText", row.SqlText);
            if (row.TransformPatternPlaceholderId is not null)
                target.Values.Add("TransformPatternPlaceholderId", row.TransformPatternPlaceholderId);
            if (row.TransformPatternInstance is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformPatternInstance, row.TransformPatternInstance.Id, index0, "TransformPatternInstancePlaceholder.TransformPatternInstance");
                target.RelationshipIds.Add("TransformPatternInstanceId", row.TransformPatternInstance.Id);
            }

            instance.GetOrCreateEntityRecords("TransformPatternInstancePlaceholder").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}