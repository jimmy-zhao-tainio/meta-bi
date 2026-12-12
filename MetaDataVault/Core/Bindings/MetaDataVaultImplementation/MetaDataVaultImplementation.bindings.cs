// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaDataVaultImplementation;
public sealed class MetaDataVaultImplementationWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaDataVaultImplementation.MetaDataVaultImplementationModel>
{
    public global::MetaDataVaultImplementation.MetaDataVaultImplementationModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaDataVaultImplementation", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaDataVaultImplementation' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaDataVaultImplementation.MetaDataVaultImplementationModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessBridgeImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessBridgeImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessBridgeImplementation
            {
                Id = source.Id
            };
            row.AnchorHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AnchorHubForeignKeyNamePattern");
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.DepthColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DepthColumnName");
            row.DepthDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DepthDataTypeId");
            row.EffectiveFromColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "EffectiveFromColumnName");
            row.EffectiveFromDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "EffectiveFromDataTypeId");
            row.EffectiveFromPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "EffectiveFromPrecision");
            row.EffectiveToColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "EffectiveToColumnName");
            row.EffectiveToDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "EffectiveToDataTypeId");
            row.EffectiveToPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "EffectiveToPrecision");
            row.PathColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "PathColumnName");
            row.PathDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "PathDataTypeId");
            row.PathLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "PathLength");
            row.RelatedHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RelatedHashKeyColumnName");
            row.RelatedHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RelatedHashKeyDataTypeId");
            row.RelatedHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RelatedHashKeyLength");
            row.RelatedHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RelatedHubForeignKeyNamePattern");
            row.RootHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RootHashKeyColumnName");
            row.RootHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RootHashKeyDataTypeId");
            row.RootHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RootHashKeyLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessBridgeImplementationList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessHierarchicalLinkImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessHierarchicalLinkImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessHierarchicalLinkImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.ChildHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ChildHashKeyColumnName");
            row.ChildHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ChildHubForeignKeyNamePattern");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHubForeignKeyNamePattern");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessHierarchicalLinkImplementationList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessHierarchicalLinkSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessHierarchicalLinkSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessHierarchicalLinkSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessHierarchicalLinkSatelliteImplementationList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessHubImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessHubImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessHubImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessHubImplementationList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessHubSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessHubSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessHubSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessHubSatelliteImplementationList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessLinkImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessLinkImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessLinkImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.EndHashKeyColumnPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EndHashKeyColumnPattern");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.HubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HubForeignKeyNamePattern");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessLinkImplementationList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessLinkSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessLinkSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessLinkSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessLinkSatelliteImplementationList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessPointInTimeImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessPointInTimeImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessPointInTimeImplementation
            {
                Id = source.Id
            };
            row.AnchorHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AnchorHubForeignKeyNamePattern");
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.SatelliteReferenceColumnNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SatelliteReferenceColumnNamePattern");
            row.SatelliteReferenceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SatelliteReferenceDataTypeId");
            row.SatelliteReferencePrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SatelliteReferencePrecision");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.SnapshotTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SnapshotTimestampColumnName");
            row.SnapshotTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SnapshotTimestampDataTypeId");
            row.SnapshotTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SnapshotTimestampPrecision");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessPointInTimeImplementationList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessReferenceImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessReferenceImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessReferenceImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessReferenceImplementationList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessReferenceSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessReferenceSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessReferenceSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessReferenceSatelliteImplementationList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessSameAsLinkImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessSameAsLinkImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessSameAsLinkImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.EquivalentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EquivalentHashKeyColumnName");
            row.EquivalentHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EquivalentHubForeignKeyNamePattern");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.PrimaryHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryHashKeyColumnName");
            row.PrimaryHubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryHubForeignKeyNamePattern");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessSameAsLinkImplementationList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.BusinessSameAsLinkSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BusinessSameAsLinkSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.BusinessSameAsLinkSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.BusinessSameAsLinkSatelliteImplementationList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.RawHubImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RawHubImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.RawHubImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampPrecision");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.RawHubImplementationList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.RawHubSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RawHubSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.RawHubSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.RawHubSatelliteImplementationList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.RawLinkImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RawLinkImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.RawLinkImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.EndHashKeyColumnPattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "EndHashKeyColumnPattern");
            row.HashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyColumnName");
            row.HashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyDataTypeId");
            row.HashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashKeyLength");
            row.HubForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HubForeignKeyNamePattern");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampPrecision");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.RawLinkImplementationList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaDataVaultImplementation.RawLinkSatelliteImplementation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RawLinkSatelliteImplementation"))
        {
            var row = new global::MetaDataVaultImplementation.RawLinkSatelliteImplementation
            {
                Id = source.Id
            };
            row.AuditIdColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdColumnName");
            row.AuditIdDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AuditIdDataTypeId");
            row.AuditIdDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AuditIdDefaultExpressionSql");
            row.HashDiffColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashDiffColumnName");
            row.HashDiffDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashDiffDataTypeId");
            row.HashDiffLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "HashDiffLength");
            row.LoadTimestampColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampColumnName");
            row.LoadTimestampDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampDataTypeId");
            row.LoadTimestampDefaultExpressionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LoadTimestampDefaultExpressionSql");
            row.LoadTimestampPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "LoadTimestampPrecision");
            row.ParentForeignKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentForeignKeyNamePattern");
            row.ParentHashKeyColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyColumnName");
            row.ParentHashKeyDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyDataTypeId");
            row.ParentHashKeyLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ParentHashKeyLength");
            row.PrimaryKeyNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "PrimaryKeyNamePattern");
            row.RecordSourceColumnName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceColumnName");
            row.RecordSourceDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceDataTypeId");
            row.RecordSourceLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "RecordSourceLength");
            row.SchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SchemaName");
            row.TableNamePattern = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TableNamePattern");
            typed.RawLinkSatelliteImplementationList.Add(row);
            index15.Add(source.Id, row);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaDataVaultImplementation.MetaDataVaultImplementationModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaDataVaultImplementation"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessBridgeImplementationList, row => row.Id, "BusinessBridgeImplementation");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessHierarchicalLinkImplementationList, row => row.Id, "BusinessHierarchicalLinkImplementation");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessHierarchicalLinkSatelliteImplementationList, row => row.Id, "BusinessHierarchicalLinkSatelliteImplementation");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessHubImplementationList, row => row.Id, "BusinessHubImplementation");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessHubSatelliteImplementationList, row => row.Id, "BusinessHubSatelliteImplementation");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessLinkImplementationList, row => row.Id, "BusinessLinkImplementation");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessLinkSatelliteImplementationList, row => row.Id, "BusinessLinkSatelliteImplementation");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessPointInTimeImplementationList, row => row.Id, "BusinessPointInTimeImplementation");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessReferenceImplementationList, row => row.Id, "BusinessReferenceImplementation");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessReferenceSatelliteImplementationList, row => row.Id, "BusinessReferenceSatelliteImplementation");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessSameAsLinkImplementationList, row => row.Id, "BusinessSameAsLinkImplementation");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BusinessSameAsLinkSatelliteImplementationList, row => row.Id, "BusinessSameAsLinkSatelliteImplementation");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RawHubImplementationList, row => row.Id, "RawHubImplementation");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RawHubSatelliteImplementationList, row => row.Id, "RawHubSatelliteImplementation");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RawLinkImplementationList, row => row.Id, "RawLinkImplementation");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RawLinkSatelliteImplementationList, row => row.Id, "RawLinkSatelliteImplementation");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnchorHubForeignKeyNamePattern is not null)
                target.Values.Add("AnchorHubForeignKeyNamePattern", row.AnchorHubForeignKeyNamePattern);
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.DepthColumnName is not null)
                target.Values.Add("DepthColumnName", row.DepthColumnName);
            if (row.DepthDataTypeId is not null)
                target.Values.Add("DepthDataTypeId", row.DepthDataTypeId);
            if (row.EffectiveFromColumnName is not null)
                target.Values.Add("EffectiveFromColumnName", row.EffectiveFromColumnName);
            if (row.EffectiveFromDataTypeId is not null)
                target.Values.Add("EffectiveFromDataTypeId", row.EffectiveFromDataTypeId);
            if (row.EffectiveFromPrecision is not null)
                target.Values.Add("EffectiveFromPrecision", row.EffectiveFromPrecision);
            if (row.EffectiveToColumnName is not null)
                target.Values.Add("EffectiveToColumnName", row.EffectiveToColumnName);
            if (row.EffectiveToDataTypeId is not null)
                target.Values.Add("EffectiveToDataTypeId", row.EffectiveToDataTypeId);
            if (row.EffectiveToPrecision is not null)
                target.Values.Add("EffectiveToPrecision", row.EffectiveToPrecision);
            if (row.PathColumnName is not null)
                target.Values.Add("PathColumnName", row.PathColumnName);
            if (row.PathDataTypeId is not null)
                target.Values.Add("PathDataTypeId", row.PathDataTypeId);
            if (row.PathLength is not null)
                target.Values.Add("PathLength", row.PathLength);
            if (row.RelatedHashKeyColumnName is not null)
                target.Values.Add("RelatedHashKeyColumnName", row.RelatedHashKeyColumnName);
            if (row.RelatedHashKeyDataTypeId is not null)
                target.Values.Add("RelatedHashKeyDataTypeId", row.RelatedHashKeyDataTypeId);
            if (row.RelatedHashKeyLength is not null)
                target.Values.Add("RelatedHashKeyLength", row.RelatedHashKeyLength);
            if (row.RelatedHubForeignKeyNamePattern is not null)
                target.Values.Add("RelatedHubForeignKeyNamePattern", row.RelatedHubForeignKeyNamePattern);
            if (row.RootHashKeyColumnName is not null)
                target.Values.Add("RootHashKeyColumnName", row.RootHashKeyColumnName);
            if (row.RootHashKeyDataTypeId is not null)
                target.Values.Add("RootHashKeyDataTypeId", row.RootHashKeyDataTypeId);
            if (row.RootHashKeyLength is not null)
                target.Values.Add("RootHashKeyLength", row.RootHashKeyLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessBridgeImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.ChildHashKeyColumnName is not null)
                target.Values.Add("ChildHashKeyColumnName", row.ChildHashKeyColumnName);
            if (row.ChildHubForeignKeyNamePattern is not null)
                target.Values.Add("ChildHubForeignKeyNamePattern", row.ChildHubForeignKeyNamePattern);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHubForeignKeyNamePattern is not null)
                target.Values.Add("ParentHubForeignKeyNamePattern", row.ParentHubForeignKeyNamePattern);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessHierarchicalLinkImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessHierarchicalLinkSatelliteImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessHubImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessHubSatelliteImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.EndHashKeyColumnPattern is not null)
                target.Values.Add("EndHashKeyColumnPattern", row.EndHashKeyColumnPattern);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.HubForeignKeyNamePattern is not null)
                target.Values.Add("HubForeignKeyNamePattern", row.HubForeignKeyNamePattern);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessLinkImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessLinkSatelliteImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnchorHubForeignKeyNamePattern is not null)
                target.Values.Add("AnchorHubForeignKeyNamePattern", row.AnchorHubForeignKeyNamePattern);
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.SatelliteReferenceColumnNamePattern is not null)
                target.Values.Add("SatelliteReferenceColumnNamePattern", row.SatelliteReferenceColumnNamePattern);
            if (row.SatelliteReferenceDataTypeId is not null)
                target.Values.Add("SatelliteReferenceDataTypeId", row.SatelliteReferenceDataTypeId);
            if (row.SatelliteReferencePrecision is not null)
                target.Values.Add("SatelliteReferencePrecision", row.SatelliteReferencePrecision);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.SnapshotTimestampColumnName is not null)
                target.Values.Add("SnapshotTimestampColumnName", row.SnapshotTimestampColumnName);
            if (row.SnapshotTimestampDataTypeId is not null)
                target.Values.Add("SnapshotTimestampDataTypeId", row.SnapshotTimestampDataTypeId);
            if (row.SnapshotTimestampPrecision is not null)
                target.Values.Add("SnapshotTimestampPrecision", row.SnapshotTimestampPrecision);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessPointInTimeImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessReferenceImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessReferenceSatelliteImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.EquivalentHashKeyColumnName is not null)
                target.Values.Add("EquivalentHashKeyColumnName", row.EquivalentHashKeyColumnName);
            if (row.EquivalentHubForeignKeyNamePattern is not null)
                target.Values.Add("EquivalentHubForeignKeyNamePattern", row.EquivalentHubForeignKeyNamePattern);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.PrimaryHashKeyColumnName is not null)
                target.Values.Add("PrimaryHashKeyColumnName", row.PrimaryHashKeyColumnName);
            if (row.PrimaryHubForeignKeyNamePattern is not null)
                target.Values.Add("PrimaryHubForeignKeyNamePattern", row.PrimaryHubForeignKeyNamePattern);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessSameAsLinkImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("BusinessSameAsLinkSatelliteImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("RawHubImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("RawHubSatelliteImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.EndHashKeyColumnPattern is not null)
                target.Values.Add("EndHashKeyColumnPattern", row.EndHashKeyColumnPattern);
            if (row.HashKeyColumnName is not null)
                target.Values.Add("HashKeyColumnName", row.HashKeyColumnName);
            if (row.HashKeyDataTypeId is not null)
                target.Values.Add("HashKeyDataTypeId", row.HashKeyDataTypeId);
            if (row.HashKeyLength is not null)
                target.Values.Add("HashKeyLength", row.HashKeyLength);
            if (row.HubForeignKeyNamePattern is not null)
                target.Values.Add("HubForeignKeyNamePattern", row.HubForeignKeyNamePattern);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("RawLinkImplementation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AuditIdColumnName is not null)
                target.Values.Add("AuditIdColumnName", row.AuditIdColumnName);
            if (row.AuditIdDataTypeId is not null)
                target.Values.Add("AuditIdDataTypeId", row.AuditIdDataTypeId);
            if (row.AuditIdDefaultExpressionSql is not null)
                target.Values.Add("AuditIdDefaultExpressionSql", row.AuditIdDefaultExpressionSql);
            if (row.HashDiffColumnName is not null)
                target.Values.Add("HashDiffColumnName", row.HashDiffColumnName);
            if (row.HashDiffDataTypeId is not null)
                target.Values.Add("HashDiffDataTypeId", row.HashDiffDataTypeId);
            if (row.HashDiffLength is not null)
                target.Values.Add("HashDiffLength", row.HashDiffLength);
            if (row.LoadTimestampColumnName is not null)
                target.Values.Add("LoadTimestampColumnName", row.LoadTimestampColumnName);
            if (row.LoadTimestampDataTypeId is not null)
                target.Values.Add("LoadTimestampDataTypeId", row.LoadTimestampDataTypeId);
            if (row.LoadTimestampDefaultExpressionSql is not null)
                target.Values.Add("LoadTimestampDefaultExpressionSql", row.LoadTimestampDefaultExpressionSql);
            if (row.LoadTimestampPrecision is not null)
                target.Values.Add("LoadTimestampPrecision", row.LoadTimestampPrecision);
            if (row.ParentForeignKeyNamePattern is not null)
                target.Values.Add("ParentForeignKeyNamePattern", row.ParentForeignKeyNamePattern);
            if (row.ParentHashKeyColumnName is not null)
                target.Values.Add("ParentHashKeyColumnName", row.ParentHashKeyColumnName);
            if (row.ParentHashKeyDataTypeId is not null)
                target.Values.Add("ParentHashKeyDataTypeId", row.ParentHashKeyDataTypeId);
            if (row.ParentHashKeyLength is not null)
                target.Values.Add("ParentHashKeyLength", row.ParentHashKeyLength);
            if (row.PrimaryKeyNamePattern is not null)
                target.Values.Add("PrimaryKeyNamePattern", row.PrimaryKeyNamePattern);
            if (row.RecordSourceColumnName is not null)
                target.Values.Add("RecordSourceColumnName", row.RecordSourceColumnName);
            if (row.RecordSourceDataTypeId is not null)
                target.Values.Add("RecordSourceDataTypeId", row.RecordSourceDataTypeId);
            if (row.RecordSourceLength is not null)
                target.Values.Add("RecordSourceLength", row.RecordSourceLength);
            if (row.SchemaName is not null)
                target.Values.Add("SchemaName", row.SchemaName);
            if (row.TableNamePattern is not null)
                target.Values.Add("TableNamePattern", row.TableNamePattern);
            instance.GetOrCreateEntityRecords("RawLinkSatelliteImplementation").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}