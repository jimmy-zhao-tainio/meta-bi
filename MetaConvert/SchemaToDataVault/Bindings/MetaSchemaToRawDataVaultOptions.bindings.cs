// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaSchemaToRawDataVaultOptions;
public sealed class MetaSchemaToRawDataVaultOptionsWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaSchemaToRawDataVaultOptions.MetaSchemaToRawDataVaultOptionsModel>
{
    public global::MetaSchemaToRawDataVaultOptions.MetaSchemaToRawDataVaultOptionsModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaSchemaToRawDataVaultOptions", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaSchemaToRawDataVaultOptions' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaSchemaToRawDataVaultOptions.MetaSchemaToRawDataVaultOptionsModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaSchemaToRawDataVaultOptions.ConversionOptions>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConversionOptions"))
        {
            var row = new global::MetaSchemaToRawDataVaultOptions.ConversionOptions
            {
                Id = source.Id
            };
            typed.ConversionOptionsList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaSchemaToRawDataVaultOptions.IgnoredFieldName>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredFieldName"))
        {
            var row = new global::MetaSchemaToRawDataVaultOptions.IgnoredFieldName
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.IgnoredFieldNameList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaSchemaToRawDataVaultOptions.IgnoredFieldSuffix>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredFieldSuffix"))
        {
            var row = new global::MetaSchemaToRawDataVaultOptions.IgnoredFieldSuffix
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.IgnoredFieldSuffixList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaSchemaToRawDataVaultOptions.IncludeViewsOption>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IncludeViewsOption"))
        {
            var row = new global::MetaSchemaToRawDataVaultOptions.IncludeViewsOption
            {
                Id = source.Id
            };
            typed.IncludeViewsOptionList.Add(row);
            index3.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredFieldName"))
        {
            var row = index1[source.Id];
            row.ConversionOptions = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConversionOptionsId", index0);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredFieldSuffix"))
        {
            var row = index2[source.Id];
            row.ConversionOptions = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConversionOptionsId", index0);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IncludeViewsOption"))
        {
            var row = index3[source.Id];
            row.ConversionOptions = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConversionOptionsId", index0);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaSchemaToRawDataVaultOptions.MetaSchemaToRawDataVaultOptionsModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaSchemaToRawDataVaultOptions"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConversionOptionsList, row => row.Id, "ConversionOptions");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IgnoredFieldNameList, row => row.Id, "IgnoredFieldName");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IgnoredFieldSuffixList, row => row.Id, "IgnoredFieldSuffix");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IncludeViewsOptionList, row => row.Id, "IncludeViewsOption");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ConversionOptions").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.ConversionOptions is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConversionOptions, row.ConversionOptions.Id, index0, "IgnoredFieldName.ConversionOptions");
                target.RelationshipIds.Add("ConversionOptionsId", row.ConversionOptions.Id);
            }

            instance.GetOrCreateEntityRecords("IgnoredFieldName").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.ConversionOptions is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConversionOptions, row.ConversionOptions.Id, index0, "IgnoredFieldSuffix.ConversionOptions");
                target.RelationshipIds.Add("ConversionOptionsId", row.ConversionOptions.Id);
            }

            instance.GetOrCreateEntityRecords("IgnoredFieldSuffix").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConversionOptions is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConversionOptions, row.ConversionOptions.Id, index0, "IncludeViewsOption.ConversionOptions");
                target.RelationshipIds.Add("ConversionOptionsId", row.ConversionOptions.Id);
            }

            instance.GetOrCreateEntityRecords("IncludeViewsOption").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}