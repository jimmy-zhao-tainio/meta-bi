// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaTransformBinding;
public sealed class MetaTransformBindingWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaTransformBinding.MetaTransformBindingModel>
{
    public global::MetaTransformBinding.MetaTransformBindingModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaTransformBinding", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaTransformBinding' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaTransformBinding.MetaTransformBindingModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.AnalysisSourceSchema>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSourceSchema"))
        {
            var row = new global::MetaTransformBinding.AnalysisSourceSchema
            {
                Id = source.Id
            };
            row.Fingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Fingerprint");
            row.Workspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Workspace");
            typed.AnalysisSourceSchemaList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.AssessmentObservation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AssessmentObservation"))
        {
            var row = new global::MetaTransformBinding.AssessmentObservation
            {
                Id = source.Id
            };
            row.DiagnosticCode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DiagnosticCode");
            row.Explanation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Explanation");
            row.MetaSchemaFieldId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "MetaSchemaFieldId");
            row.MetaSchemaSchemaObjectId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "MetaSchemaSchemaObjectId");
            row.MetaTransformScriptEntityId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "MetaTransformScriptEntityId");
            row.SiteId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SiteId");
            typed.AssessmentObservationList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.BindingAnalysis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BindingAnalysis"))
        {
            var row = new global::MetaTransformBinding.BindingAnalysis
            {
                Id = source.Id
            };
            row.DataTypeFingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DataTypeFingerprint");
            row.DataTypeWorkspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DataTypeWorkspace");
            row.DefaultSchemaName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DefaultSchemaName");
            row.ExecuteSystemName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ExecuteSystemName");
            row.TargetSchemaFingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetSchemaFingerprint");
            row.TargetSchemaWorkspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetSchemaWorkspace");
            row.TransformFingerprint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformFingerprint");
            row.TransformWorkspace = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformWorkspace");
            typed.BindingAnalysisList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.BindingLimitation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BindingLimitation"))
        {
            var row = new global::MetaTransformBinding.BindingLimitation
            {
                Id = source.Id
            };
            typed.BindingLimitationList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.Column>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Column"))
        {
            var row = new global::MetaTransformBinding.Column
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.ColumnList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ColumnReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReference"))
        {
            var row = new global::MetaTransformBinding.ColumnReference
            {
                Id = source.Id
            };
            row.MetaTransformScriptColumnReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptColumnReferenceId");
            typed.ColumnReferenceList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.Delete>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Delete"))
        {
            var row = new global::MetaTransformBinding.Delete
            {
                Id = source.Id
            };
            row.MetaTransformScriptDeleteStatementId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptDeleteStatementId");
            typed.DeleteList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.DuplicateWriteMapping>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DuplicateWriteMapping"))
        {
            var row = new global::MetaTransformBinding.DuplicateWriteMapping
            {
                Id = source.Id
            };
            typed.DuplicateWriteMappingList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.IgnoredTargetFieldName>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredTargetFieldName"))
        {
            var row = new global::MetaTransformBinding.IgnoredTargetFieldName
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.IgnoredTargetFieldNameList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.IgnoredTargetFieldNameIfPresent>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredTargetFieldNameIfPresent"))
        {
            var row = new global::MetaTransformBinding.IgnoredTargetFieldNameIfPresent
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.IgnoredTargetFieldNameIfPresentList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.InsertQueryWrite>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertQueryWrite"))
        {
            var row = new global::MetaTransformBinding.InsertQueryWrite
            {
                Id = source.Id
            };
            row.MetaTransformScriptQueryExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptQueryExpressionId");
            typed.InsertQueryWriteList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.InsertValuesWrite>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertValuesWrite"))
        {
            var row = new global::MetaTransformBinding.InsertValuesWrite
            {
                Id = source.Id
            };
            row.MetaTransformScriptRowValueId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptRowValueId");
            typed.InsertValuesWriteList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.MergeDelete>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeDelete"))
        {
            var row = new global::MetaTransformBinding.MergeDelete
            {
                Id = source.Id
            };
            row.MetaTransformScriptMergeDeleteActionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptMergeDeleteActionId");
            typed.MergeDeleteList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.MergeInsertWrite>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertWrite"))
        {
            var row = new global::MetaTransformBinding.MergeInsertWrite
            {
                Id = source.Id
            };
            row.MetaTransformScriptMergeInsertActionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptMergeInsertActionId");
            typed.MergeInsertWriteList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.MergeUpdateWrite>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeUpdateWrite"))
        {
            var row = new global::MetaTransformBinding.MergeUpdateWrite
            {
                Id = source.Id
            };
            row.MetaTransformScriptMergeUpdateActionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptMergeUpdateActionId");
            typed.MergeUpdateWriteList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.MissingRequiredTargetField>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingRequiredTargetField"))
        {
            var row = new global::MetaTransformBinding.MissingRequiredTargetField
            {
                Id = source.Id
            };
            typed.MissingRequiredTargetFieldList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.OutputRowset>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputRowset"))
        {
            var row = new global::MetaTransformBinding.OutputRowset
            {
                Id = source.Id
            };
            typed.OutputRowsetList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ReadOnlyWriteTarget>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadOnlyWriteTarget"))
        {
            var row = new global::MetaTransformBinding.ReadOnlyWriteTarget
            {
                Id = source.Id
            };
            typed.ReadOnlyWriteTargetList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.Rowset>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Rowset"))
        {
            var row = new global::MetaTransformBinding.Rowset
            {
                Id = source.Id
            };
            row.DerivationKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DerivationKind");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.SqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SqlIdentifier");
            typed.RowsetList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.SourceTarget>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SourceTarget"))
        {
            var row = new global::MetaTransformBinding.SourceTarget
            {
                Id = source.Id
            };
            row.InputRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "InputRole");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.SourceTargetList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.StoredProcedureOperationBinding>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureOperationBinding"))
        {
            var row = new global::MetaTransformBinding.StoredProcedureOperationBinding
            {
                Id = source.Id
            };
            row.MetaTransformScriptStoredProcedureContractOperationId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptStoredProcedureContractOperationId");
            typed.StoredProcedureOperationBindingList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TableSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSource"))
        {
            var row = new global::MetaTransformBinding.TableSource
            {
                Id = source.Id
            };
            row.ExposedName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ExposedName");
            row.MetaTransformScriptTableReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTableReferenceId");
            typed.TableSourceList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetColumnCountExceeded>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetColumnCountExceeded"))
        {
            var row = new global::MetaTransformBinding.TargetColumnCountExceeded
            {
                Id = source.Id
            };
            row.WritableColumnCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "WritableColumnCount");
            row.WriteColumnCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "WriteColumnCount");
            typed.TargetColumnCountExceededList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetColumnReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetColumnReference"))
        {
            var row = new global::MetaTransformBinding.TargetColumnReference
            {
                Id = source.Id
            };
            row.MetaSchemaFieldId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaFieldId");
            row.MetaTransformScriptColumnReferenceId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptColumnReferenceId");
            typed.TargetColumnReferenceList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetContractViolation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetContractViolation"))
        {
            var row = new global::MetaTransformBinding.TargetContractViolation
            {
                Id = source.Id
            };
            typed.TargetContractViolationList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetLengthExceeded>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetLengthExceeded"))
        {
            var row = new global::MetaTransformBinding.TargetLengthExceeded
            {
                Id = source.Id
            };
            row.InferredLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "InferredLength");
            row.TargetLength = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetLength");
            typed.TargetLengthExceededList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetNullabilityMismatch>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetNullabilityMismatch"))
        {
            var row = new global::MetaTransformBinding.TargetNullabilityMismatch
            {
                Id = source.Id
            };
            typed.TargetNullabilityMismatchList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetPrecisionExceeded>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetPrecisionExceeded"))
        {
            var row = new global::MetaTransformBinding.TargetPrecisionExceeded
            {
                Id = source.Id
            };
            row.InferredPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "InferredPrecision");
            row.TargetPrecision = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetPrecision");
            typed.TargetPrecisionExceededList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetScaleExceeded>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetScaleExceeded"))
        {
            var row = new global::MetaTransformBinding.TargetScaleExceeded
            {
                Id = source.Id
            };
            row.InferredScale = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "InferredScale");
            row.TargetScale = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetScale");
            typed.TargetScaleExceededList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TargetTypeMismatch>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetTypeMismatch"))
        {
            var row = new global::MetaTransformBinding.TargetTypeMismatch
            {
                Id = source.Id
            };
            row.ExpectedMetaDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ExpectedMetaDataTypeId");
            row.InferredMetaDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "InferredMetaDataTypeId");
            typed.TargetTypeMismatchList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TransformAssessment>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformAssessment"))
        {
            var row = new global::MetaTransformBinding.TransformAssessment
            {
                Id = source.Id
            };
            row.MetaTransformScriptTransformScriptId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTransformScriptId");
            row.TransformScriptName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TransformScriptName");
            typed.TransformAssessmentList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TransformBinding>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformBinding"))
        {
            var row = new global::MetaTransformBinding.TransformBinding
            {
                Id = source.Id
            };
            row.MetaTransformScriptTransformScriptId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTransformScriptId");
            row.TransformScriptName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TransformScriptName");
            typed.TransformBindingList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.TransformBindingTarget>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformBindingTarget"))
        {
            var row = new global::MetaTransformBinding.TransformBindingTarget
            {
                Id = source.Id
            };
            row.SqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SqlIdentifier");
            typed.TransformBindingTargetList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.Truncate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Truncate"))
        {
            var row = new global::MetaTransformBinding.Truncate
            {
                Id = source.Id
            };
            row.MetaTransformScriptTruncateStatementId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptTruncateStatementId");
            typed.TruncateList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.UnmappedWriteColumn>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnmappedWriteColumn"))
        {
            var row = new global::MetaTransformBinding.UnmappedWriteColumn
            {
                Id = source.Id
            };
            row.OutputName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OutputName");
            typed.UnmappedWriteColumnList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.UnresolvedWriteType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnresolvedWriteType"))
        {
            var row = new global::MetaTransformBinding.UnresolvedWriteType
            {
                Id = source.Id
            };
            row.ExpectedMetaDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ExpectedMetaDataTypeId");
            typed.UnresolvedWriteTypeList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.UpdateWrite>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateWrite"))
        {
            var row = new global::MetaTransformBinding.UpdateWrite
            {
                Id = source.Id
            };
            row.MetaTransformScriptSetClauseId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptSetClauseId");
            typed.UpdateWriteList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.Validation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Validation"))
        {
            var row = new global::MetaTransformBinding.Validation
            {
                Id = source.Id
            };
            typed.ValidationList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationLimitation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationLimitation"))
        {
            var row = new global::MetaTransformBinding.ValidationLimitation
            {
                Id = source.Id
            };
            typed.ValidationLimitationList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationSourceColumnLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationSourceColumnLink"))
        {
            var row = new global::MetaTransformBinding.ValidationSourceColumnLink
            {
                Id = source.Id
            };
            row.MetaSchemaFieldId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaFieldId");
            typed.ValidationSourceColumnLinkList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationSourceRowsetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationSourceRowsetLink"))
        {
            var row = new global::MetaTransformBinding.ValidationSourceRowsetLink
            {
                Id = source.Id
            };
            row.MetaSchemaTableId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaTableId");
            row.ResolvedSqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ResolvedSqlIdentifier");
            typed.ValidationSourceRowsetLinkList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationStoredProcedureOperationLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationStoredProcedureOperationLink"))
        {
            var row = new global::MetaTransformBinding.ValidationStoredProcedureOperationLink
            {
                Id = source.Id
            };
            row.MetaSchemaTableId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaTableId");
            row.ResolvedSqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ResolvedSqlIdentifier");
            typed.ValidationStoredProcedureOperationLinkList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationTargetColumnLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetColumnLink"))
        {
            var row = new global::MetaTransformBinding.ValidationTargetColumnLink
            {
                Id = source.Id
            };
            row.MetaSchemaFieldId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaFieldId");
            typed.ValidationTargetColumnLinkList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationTargetColumnTypeExact>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetColumnTypeExact"))
        {
            var row = new global::MetaTransformBinding.ValidationTargetColumnTypeExact
            {
                Id = source.Id
            };
            row.SourceMetaDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SourceMetaDataTypeId");
            row.TargetMetaDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetMetaDataTypeId");
            typed.ValidationTargetColumnTypeExactList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationTargetIgnoredColumn>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetIgnoredColumn"))
        {
            var row = new global::MetaTransformBinding.ValidationTargetIgnoredColumn
            {
                Id = source.Id
            };
            row.MetaSchemaFieldId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaFieldId");
            typed.ValidationTargetIgnoredColumnList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.ValidationTargetRowsetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetRowsetLink"))
        {
            var row = new global::MetaTransformBinding.ValidationTargetRowsetLink
            {
                Id = source.Id
            };
            row.MetaSchemaTableId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaSchemaTableId");
            row.ResolvedSqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ResolvedSqlIdentifier");
            typed.ValidationTargetRowsetLinkList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.Write>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Write"))
        {
            var row = new global::MetaTransformBinding.Write
            {
                Id = source.Id
            };
            typed.WriteList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.WriteValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WriteValue"))
        {
            var row = new global::MetaTransformBinding.WriteValue
            {
                Id = source.Id
            };
            typed.WriteValueList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformBinding.WriteValueScalarExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WriteValueScalarExpression"))
        {
            var row = new global::MetaTransformBinding.WriteValueScalarExpression
            {
                Id = source.Id
            };
            row.MetaTransformScriptScalarExpressionId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MetaTransformScriptScalarExpressionId");
            typed.WriteValueScalarExpressionList.Add(row);
            index48.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSourceSchema"))
        {
            var row = index0[source.Id];
            row.BindingAnalysis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BindingAnalysisId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AssessmentObservation"))
        {
            var row = index1[source.Id];
            row.TransformAssessment = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformAssessmentId", index30);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BindingLimitation"))
        {
            var row = index3[source.Id];
            row.AssessmentObservation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AssessmentObservationId", index1);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Column"))
        {
            var row = index4[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index18);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReference"))
        {
            var row = index5[source.Id];
            row.Column = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnId", index4);
            row.TableSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableSourceId", index21);
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Delete"))
        {
            var row = index6[source.Id];
            row.ValidationTargetRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetRowsetLinkId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DuplicateWriteMapping"))
        {
            var row = index7[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredTargetFieldName"))
        {
            var row = index8[source.Id];
            row.BindingAnalysis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BindingAnalysisId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IgnoredTargetFieldNameIfPresent"))
        {
            var row = index9[source.Id];
            row.BindingAnalysis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BindingAnalysisId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertQueryWrite"))
        {
            var row = index10[source.Id];
            row.Write = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertValuesWrite"))
        {
            var row = index11[source.Id];
            row.Write = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeDelete"))
        {
            var row = index12[source.Id];
            row.ValidationTargetRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetRowsetLinkId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertWrite"))
        {
            var row = index13[source.Id];
            row.Write = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeUpdateWrite"))
        {
            var row = index14[source.Id];
            row.Write = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingRequiredTargetField"))
        {
            var row = index15[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputRowset"))
        {
            var row = index16[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index18);
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadOnlyWriteTarget"))
        {
            var row = index17[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Rowset"))
        {
            var row = index18[source.Id];
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SourceTarget"))
        {
            var row = index19[source.Id];
            row.Source = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceId", index18);
            row.Target = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetId", index18);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureOperationBinding"))
        {
            var row = index20[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index18);
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSource"))
        {
            var row = index21[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index18);
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetColumnCountExceeded"))
        {
            var row = index22[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetColumnReference"))
        {
            var row = index23[source.Id];
            row.Column = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnId", index4);
            row.TransformBindingTarget = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingTargetId", index32);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetContractViolation"))
        {
            var row = index24[source.Id];
            row.AssessmentObservation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AssessmentObservationId", index1);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetLengthExceeded"))
        {
            var row = index25[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetNullabilityMismatch"))
        {
            var row = index26[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetPrecisionExceeded"))
        {
            var row = index27[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetScaleExceeded"))
        {
            var row = index28[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TargetTypeMismatch"))
        {
            var row = index29[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformAssessment"))
        {
            var row = index30[source.Id];
            row.BindingAnalysis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BindingAnalysisId", index2);
            row.Validation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ValidationId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformBindingTarget"))
        {
            var row = index32[source.Id];
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Truncate"))
        {
            var row = index33[source.Id];
            row.ValidationTargetRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetRowsetLinkId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnmappedWriteColumn"))
        {
            var row = index34[source.Id];
            row.TargetContractViolation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetContractViolationId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnresolvedWriteType"))
        {
            var row = index35[source.Id];
            row.ValidationLimitation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationLimitationId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateWrite"))
        {
            var row = index36[source.Id];
            row.Write = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Validation"))
        {
            var row = index37[source.Id];
            row.TransformBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationLimitation"))
        {
            var row = index38[source.Id];
            row.AssessmentObservation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AssessmentObservationId", index1);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationSourceColumnLink"))
        {
            var row = index39[source.Id];
            row.Column = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnId", index4);
            row.ValidationSourceRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationSourceRowsetLinkId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationSourceRowsetLink"))
        {
            var row = index40[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index18);
            row.Validation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationStoredProcedureOperationLink"))
        {
            var row = index41[source.Id];
            row.StoredProcedureOperationBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StoredProcedureOperationBindingId", index20);
            row.Validation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetColumnLink"))
        {
            var row = index42[source.Id];
            row.Column = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnId", index4);
            row.ValidationTargetRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetRowsetLinkId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetColumnTypeExact"))
        {
            var row = index43[source.Id];
            row.ValidationTargetColumnLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetColumnLinkId", index42);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetIgnoredColumn"))
        {
            var row = index44[source.Id];
            row.ValidationTargetRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetRowsetLinkId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValidationTargetRowsetLink"))
        {
            var row = index45[source.Id];
            row.Rowset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsetId", index18);
            row.TransformBindingTarget = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformBindingTargetId", index32);
            row.Validation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Write"))
        {
            var row = index46[source.Id];
            row.ValidationTargetRowsetLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetRowsetLinkId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WriteValue"))
        {
            var row = index47[source.Id];
            row.ValidationTargetColumnLink = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValidationTargetColumnLinkId", index42);
            row.Write = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteId", index46);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WriteValueScalarExpression"))
        {
            var row = index48[source.Id];
            row.WriteValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WriteValueId", index47);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaTransformBinding.MetaTransformBindingModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaTransformBinding"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisSourceSchemaList, row => row.Id, "AnalysisSourceSchema");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AssessmentObservationList, row => row.Id, "AssessmentObservation");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BindingAnalysisList, row => row.Id, "BindingAnalysis");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BindingLimitationList, row => row.Id, "BindingLimitation");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnList, row => row.Id, "Column");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnReferenceList, row => row.Id, "ColumnReference");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DeleteList, row => row.Id, "Delete");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DuplicateWriteMappingList, row => row.Id, "DuplicateWriteMapping");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IgnoredTargetFieldNameList, row => row.Id, "IgnoredTargetFieldName");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IgnoredTargetFieldNameIfPresentList, row => row.Id, "IgnoredTargetFieldNameIfPresent");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertQueryWriteList, row => row.Id, "InsertQueryWrite");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertValuesWriteList, row => row.Id, "InsertValuesWrite");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeDeleteList, row => row.Id, "MergeDelete");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeInsertWriteList, row => row.Id, "MergeInsertWrite");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeUpdateWriteList, row => row.Id, "MergeUpdateWrite");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MissingRequiredTargetFieldList, row => row.Id, "MissingRequiredTargetField");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OutputRowsetList, row => row.Id, "OutputRowset");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadOnlyWriteTargetList, row => row.Id, "ReadOnlyWriteTarget");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowsetList, row => row.Id, "Rowset");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SourceTargetList, row => row.Id, "SourceTarget");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StoredProcedureOperationBindingList, row => row.Id, "StoredProcedureOperationBinding");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableSourceList, row => row.Id, "TableSource");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetColumnCountExceededList, row => row.Id, "TargetColumnCountExceeded");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetColumnReferenceList, row => row.Id, "TargetColumnReference");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetContractViolationList, row => row.Id, "TargetContractViolation");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetLengthExceededList, row => row.Id, "TargetLengthExceeded");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetNullabilityMismatchList, row => row.Id, "TargetNullabilityMismatch");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetPrecisionExceededList, row => row.Id, "TargetPrecisionExceeded");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetScaleExceededList, row => row.Id, "TargetScaleExceeded");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TargetTypeMismatchList, row => row.Id, "TargetTypeMismatch");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformAssessmentList, row => row.Id, "TransformAssessment");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformBindingList, row => row.Id, "TransformBinding");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformBindingTargetList, row => row.Id, "TransformBindingTarget");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TruncateList, row => row.Id, "Truncate");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnmappedWriteColumnList, row => row.Id, "UnmappedWriteColumn");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnresolvedWriteTypeList, row => row.Id, "UnresolvedWriteType");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateWriteList, row => row.Id, "UpdateWrite");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationList, row => row.Id, "Validation");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationLimitationList, row => row.Id, "ValidationLimitation");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationSourceColumnLinkList, row => row.Id, "ValidationSourceColumnLink");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationSourceRowsetLinkList, row => row.Id, "ValidationSourceRowsetLink");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationStoredProcedureOperationLinkList, row => row.Id, "ValidationStoredProcedureOperationLink");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationTargetColumnLinkList, row => row.Id, "ValidationTargetColumnLink");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationTargetColumnTypeExactList, row => row.Id, "ValidationTargetColumnTypeExact");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationTargetIgnoredColumnList, row => row.Id, "ValidationTargetIgnoredColumn");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValidationTargetRowsetLinkList, row => row.Id, "ValidationTargetRowsetLink");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WriteList, row => row.Id, "Write");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WriteValueList, row => row.Id, "WriteValue");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WriteValueScalarExpressionList, row => row.Id, "WriteValueScalarExpression");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Fingerprint is not null)
                target.Values.Add("Fingerprint", row.Fingerprint);
            if (row.Workspace is not null)
                target.Values.Add("Workspace", row.Workspace);
            if (row.BindingAnalysis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BindingAnalysis, row.BindingAnalysis.Id, index2, "AnalysisSourceSchema.BindingAnalysis");
                target.RelationshipIds.Add("BindingAnalysisId", row.BindingAnalysis.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisSourceSchema").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DiagnosticCode is not null)
                target.Values.Add("DiagnosticCode", row.DiagnosticCode);
            if (row.Explanation is not null)
                target.Values.Add("Explanation", row.Explanation);
            if (row.MetaSchemaFieldId is not null)
                target.Values.Add("MetaSchemaFieldId", row.MetaSchemaFieldId);
            if (row.MetaSchemaSchemaObjectId is not null)
                target.Values.Add("MetaSchemaSchemaObjectId", row.MetaSchemaSchemaObjectId);
            if (row.MetaTransformScriptEntityId is not null)
                target.Values.Add("MetaTransformScriptEntityId", row.MetaTransformScriptEntityId);
            if (row.SiteId is not null)
                target.Values.Add("SiteId", row.SiteId);
            if (row.TransformAssessment is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformAssessment, row.TransformAssessment.Id, index30, "AssessmentObservation.TransformAssessment");
                target.RelationshipIds.Add("TransformAssessmentId", row.TransformAssessment.Id);
            }

            instance.GetOrCreateEntityRecords("AssessmentObservation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeFingerprint is not null)
                target.Values.Add("DataTypeFingerprint", row.DataTypeFingerprint);
            if (row.DataTypeWorkspace is not null)
                target.Values.Add("DataTypeWorkspace", row.DataTypeWorkspace);
            if (row.DefaultSchemaName is not null)
                target.Values.Add("DefaultSchemaName", row.DefaultSchemaName);
            if (row.ExecuteSystemName is not null)
                target.Values.Add("ExecuteSystemName", row.ExecuteSystemName);
            if (row.TargetSchemaFingerprint is not null)
                target.Values.Add("TargetSchemaFingerprint", row.TargetSchemaFingerprint);
            if (row.TargetSchemaWorkspace is not null)
                target.Values.Add("TargetSchemaWorkspace", row.TargetSchemaWorkspace);
            if (row.TransformFingerprint is not null)
                target.Values.Add("TransformFingerprint", row.TransformFingerprint);
            if (row.TransformWorkspace is not null)
                target.Values.Add("TransformWorkspace", row.TransformWorkspace);
            instance.GetOrCreateEntityRecords("BindingAnalysis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AssessmentObservation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AssessmentObservation, row.AssessmentObservation.Id, index1, "BindingLimitation.AssessmentObservation");
                target.RelationshipIds.Add("AssessmentObservationId", row.AssessmentObservation.Id);
            }

            instance.GetOrCreateEntityRecords("BindingLimitation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index18, "Column.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            instance.GetOrCreateEntityRecords("Column").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptColumnReferenceId is not null)
                target.Values.Add("MetaTransformScriptColumnReferenceId", row.MetaTransformScriptColumnReferenceId);
            if (row.Column is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Column, row.Column.Id, index4, "ColumnReference.Column");
                target.RelationshipIds.Add("ColumnId", row.Column.Id);
            }

            if (row.TableSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableSource, row.TableSource.Id, index21, "ColumnReference.TableSource");
                target.RelationshipIds.Add("TableSourceId", row.TableSource.Id);
            }

            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "ColumnReference.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptDeleteStatementId is not null)
                target.Values.Add("MetaTransformScriptDeleteStatementId", row.MetaTransformScriptDeleteStatementId);
            if (row.ValidationTargetRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetRowsetLink, row.ValidationTargetRowsetLink.Id, index45, "Delete.ValidationTargetRowsetLink");
                target.RelationshipIds.Add("ValidationTargetRowsetLinkId", row.ValidationTargetRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("Delete").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "DuplicateWriteMapping.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("DuplicateWriteMapping").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.BindingAnalysis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BindingAnalysis, row.BindingAnalysis.Id, index2, "IgnoredTargetFieldName.BindingAnalysis");
                target.RelationshipIds.Add("BindingAnalysisId", row.BindingAnalysis.Id);
            }

            instance.GetOrCreateEntityRecords("IgnoredTargetFieldName").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.BindingAnalysis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BindingAnalysis, row.BindingAnalysis.Id, index2, "IgnoredTargetFieldNameIfPresent.BindingAnalysis");
                target.RelationshipIds.Add("BindingAnalysisId", row.BindingAnalysis.Id);
            }

            instance.GetOrCreateEntityRecords("IgnoredTargetFieldNameIfPresent").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptQueryExpressionId is not null)
                target.Values.Add("MetaTransformScriptQueryExpressionId", row.MetaTransformScriptQueryExpressionId);
            if (row.Write is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Write, row.Write.Id, index46, "InsertQueryWrite.Write");
                target.RelationshipIds.Add("WriteId", row.Write.Id);
            }

            instance.GetOrCreateEntityRecords("InsertQueryWrite").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptRowValueId is not null)
                target.Values.Add("MetaTransformScriptRowValueId", row.MetaTransformScriptRowValueId);
            if (row.Write is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Write, row.Write.Id, index46, "InsertValuesWrite.Write");
                target.RelationshipIds.Add("WriteId", row.Write.Id);
            }

            instance.GetOrCreateEntityRecords("InsertValuesWrite").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptMergeDeleteActionId is not null)
                target.Values.Add("MetaTransformScriptMergeDeleteActionId", row.MetaTransformScriptMergeDeleteActionId);
            if (row.ValidationTargetRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetRowsetLink, row.ValidationTargetRowsetLink.Id, index45, "MergeDelete.ValidationTargetRowsetLink");
                target.RelationshipIds.Add("ValidationTargetRowsetLinkId", row.ValidationTargetRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("MergeDelete").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptMergeInsertActionId is not null)
                target.Values.Add("MetaTransformScriptMergeInsertActionId", row.MetaTransformScriptMergeInsertActionId);
            if (row.Write is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Write, row.Write.Id, index46, "MergeInsertWrite.Write");
                target.RelationshipIds.Add("WriteId", row.Write.Id);
            }

            instance.GetOrCreateEntityRecords("MergeInsertWrite").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptMergeUpdateActionId is not null)
                target.Values.Add("MetaTransformScriptMergeUpdateActionId", row.MetaTransformScriptMergeUpdateActionId);
            if (row.Write is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Write, row.Write.Id, index46, "MergeUpdateWrite.Write");
                target.RelationshipIds.Add("WriteId", row.Write.Id);
            }

            instance.GetOrCreateEntityRecords("MergeUpdateWrite").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "MissingRequiredTargetField.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("MissingRequiredTargetField").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index18, "OutputRowset.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "OutputRowset.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("OutputRowset").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "ReadOnlyWriteTarget.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("ReadOnlyWriteTarget").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DerivationKind is not null)
                target.Values.Add("DerivationKind", row.DerivationKind);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.SqlIdentifier is not null)
                target.Values.Add("SqlIdentifier", row.SqlIdentifier);
            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "Rowset.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("Rowset").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InputRole is not null)
                target.Values.Add("InputRole", row.InputRole);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Source is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Source, row.Source.Id, index18, "SourceTarget.Source");
                target.RelationshipIds.Add("SourceId", row.Source.Id);
            }

            if (row.Target is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Target, row.Target.Id, index18, "SourceTarget.Target");
                target.RelationshipIds.Add("TargetId", row.Target.Id);
            }

            instance.GetOrCreateEntityRecords("SourceTarget").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptStoredProcedureContractOperationId is not null)
                target.Values.Add("MetaTransformScriptStoredProcedureContractOperationId", row.MetaTransformScriptStoredProcedureContractOperationId);
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index18, "StoredProcedureOperationBinding.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "StoredProcedureOperationBinding.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("StoredProcedureOperationBinding").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExposedName is not null)
                target.Values.Add("ExposedName", row.ExposedName);
            if (row.MetaTransformScriptTableReferenceId is not null)
                target.Values.Add("MetaTransformScriptTableReferenceId", row.MetaTransformScriptTableReferenceId);
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index18, "TableSource.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "TableSource.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("TableSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WritableColumnCount is not null)
                target.Values.Add("WritableColumnCount", row.WritableColumnCount);
            if (row.WriteColumnCount is not null)
                target.Values.Add("WriteColumnCount", row.WriteColumnCount);
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "TargetColumnCountExceeded.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetColumnCountExceeded").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaFieldId is not null)
                target.Values.Add("MetaSchemaFieldId", row.MetaSchemaFieldId);
            if (row.MetaTransformScriptColumnReferenceId is not null)
                target.Values.Add("MetaTransformScriptColumnReferenceId", row.MetaTransformScriptColumnReferenceId);
            if (row.Column is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Column, row.Column.Id, index4, "TargetColumnReference.Column");
                target.RelationshipIds.Add("ColumnId", row.Column.Id);
            }

            if (row.TransformBindingTarget is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBindingTarget, row.TransformBindingTarget.Id, index32, "TargetColumnReference.TransformBindingTarget");
                target.RelationshipIds.Add("TransformBindingTargetId", row.TransformBindingTarget.Id);
            }

            instance.GetOrCreateEntityRecords("TargetColumnReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AssessmentObservation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AssessmentObservation, row.AssessmentObservation.Id, index1, "TargetContractViolation.AssessmentObservation");
                target.RelationshipIds.Add("AssessmentObservationId", row.AssessmentObservation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetContractViolation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InferredLength is not null)
                target.Values.Add("InferredLength", row.InferredLength);
            if (row.TargetLength is not null)
                target.Values.Add("TargetLength", row.TargetLength);
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "TargetLengthExceeded.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetLengthExceeded").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "TargetNullabilityMismatch.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetNullabilityMismatch").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InferredPrecision is not null)
                target.Values.Add("InferredPrecision", row.InferredPrecision);
            if (row.TargetPrecision is not null)
                target.Values.Add("TargetPrecision", row.TargetPrecision);
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "TargetPrecisionExceeded.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetPrecisionExceeded").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InferredScale is not null)
                target.Values.Add("InferredScale", row.InferredScale);
            if (row.TargetScale is not null)
                target.Values.Add("TargetScale", row.TargetScale);
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "TargetScaleExceeded.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetScaleExceeded").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExpectedMetaDataTypeId is not null)
                target.Values.Add("ExpectedMetaDataTypeId", row.ExpectedMetaDataTypeId);
            if (row.InferredMetaDataTypeId is not null)
                target.Values.Add("InferredMetaDataTypeId", row.InferredMetaDataTypeId);
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "TargetTypeMismatch.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("TargetTypeMismatch").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptTransformScriptId is not null)
                target.Values.Add("MetaTransformScriptTransformScriptId", row.MetaTransformScriptTransformScriptId);
            if (row.TransformScriptName is not null)
                target.Values.Add("TransformScriptName", row.TransformScriptName);
            if (row.BindingAnalysis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BindingAnalysis, row.BindingAnalysis.Id, index2, "TransformAssessment.BindingAnalysis");
                target.RelationshipIds.Add("BindingAnalysisId", row.BindingAnalysis.Id);
            }

            if (row.Validation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Validation, row.Validation.Id, index37, "TransformAssessment.Validation");
                target.RelationshipIds.Add("ValidationId", row.Validation.Id);
            }

            instance.GetOrCreateEntityRecords("TransformAssessment").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptTransformScriptId is not null)
                target.Values.Add("MetaTransformScriptTransformScriptId", row.MetaTransformScriptTransformScriptId);
            if (row.TransformScriptName is not null)
                target.Values.Add("TransformScriptName", row.TransformScriptName);
            instance.GetOrCreateEntityRecords("TransformBinding").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SqlIdentifier is not null)
                target.Values.Add("SqlIdentifier", row.SqlIdentifier);
            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "TransformBindingTarget.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("TransformBindingTarget").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptTruncateStatementId is not null)
                target.Values.Add("MetaTransformScriptTruncateStatementId", row.MetaTransformScriptTruncateStatementId);
            if (row.ValidationTargetRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetRowsetLink, row.ValidationTargetRowsetLink.Id, index45, "Truncate.ValidationTargetRowsetLink");
                target.RelationshipIds.Add("ValidationTargetRowsetLinkId", row.ValidationTargetRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("Truncate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OutputName is not null)
                target.Values.Add("OutputName", row.OutputName);
            if (row.TargetContractViolation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TargetContractViolation, row.TargetContractViolation.Id, index24, "UnmappedWriteColumn.TargetContractViolation");
                target.RelationshipIds.Add("TargetContractViolationId", row.TargetContractViolation.Id);
            }

            instance.GetOrCreateEntityRecords("UnmappedWriteColumn").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExpectedMetaDataTypeId is not null)
                target.Values.Add("ExpectedMetaDataTypeId", row.ExpectedMetaDataTypeId);
            if (row.ValidationLimitation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationLimitation, row.ValidationLimitation.Id, index38, "UnresolvedWriteType.ValidationLimitation");
                target.RelationshipIds.Add("ValidationLimitationId", row.ValidationLimitation.Id);
            }

            instance.GetOrCreateEntityRecords("UnresolvedWriteType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptSetClauseId is not null)
                target.Values.Add("MetaTransformScriptSetClauseId", row.MetaTransformScriptSetClauseId);
            if (row.Write is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Write, row.Write.Id, index46, "UpdateWrite.Write");
                target.RelationshipIds.Add("WriteId", row.Write.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateWrite").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TransformBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBinding, row.TransformBinding.Id, index31, "Validation.TransformBinding");
                target.RelationshipIds.Add("TransformBindingId", row.TransformBinding.Id);
            }

            instance.GetOrCreateEntityRecords("Validation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AssessmentObservation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AssessmentObservation, row.AssessmentObservation.Id, index1, "ValidationLimitation.AssessmentObservation");
                target.RelationshipIds.Add("AssessmentObservationId", row.AssessmentObservation.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationLimitation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaFieldId is not null)
                target.Values.Add("MetaSchemaFieldId", row.MetaSchemaFieldId);
            if (row.Column is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Column, row.Column.Id, index4, "ValidationSourceColumnLink.Column");
                target.RelationshipIds.Add("ColumnId", row.Column.Id);
            }

            if (row.ValidationSourceRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationSourceRowsetLink, row.ValidationSourceRowsetLink.Id, index40, "ValidationSourceColumnLink.ValidationSourceRowsetLink");
                target.RelationshipIds.Add("ValidationSourceRowsetLinkId", row.ValidationSourceRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationSourceColumnLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaTableId is not null)
                target.Values.Add("MetaSchemaTableId", row.MetaSchemaTableId);
            if (row.ResolvedSqlIdentifier is not null)
                target.Values.Add("ResolvedSqlIdentifier", row.ResolvedSqlIdentifier);
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index18, "ValidationSourceRowsetLink.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.Validation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Validation, row.Validation.Id, index37, "ValidationSourceRowsetLink.Validation");
                target.RelationshipIds.Add("ValidationId", row.Validation.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationSourceRowsetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaTableId is not null)
                target.Values.Add("MetaSchemaTableId", row.MetaSchemaTableId);
            if (row.ResolvedSqlIdentifier is not null)
                target.Values.Add("ResolvedSqlIdentifier", row.ResolvedSqlIdentifier);
            if (row.StoredProcedureOperationBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StoredProcedureOperationBinding, row.StoredProcedureOperationBinding.Id, index20, "ValidationStoredProcedureOperationLink.StoredProcedureOperationBinding");
                target.RelationshipIds.Add("StoredProcedureOperationBindingId", row.StoredProcedureOperationBinding.Id);
            }

            if (row.Validation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Validation, row.Validation.Id, index37, "ValidationStoredProcedureOperationLink.Validation");
                target.RelationshipIds.Add("ValidationId", row.Validation.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationStoredProcedureOperationLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaFieldId is not null)
                target.Values.Add("MetaSchemaFieldId", row.MetaSchemaFieldId);
            if (row.Column is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Column, row.Column.Id, index4, "ValidationTargetColumnLink.Column");
                target.RelationshipIds.Add("ColumnId", row.Column.Id);
            }

            if (row.ValidationTargetRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetRowsetLink, row.ValidationTargetRowsetLink.Id, index45, "ValidationTargetColumnLink.ValidationTargetRowsetLink");
                target.RelationshipIds.Add("ValidationTargetRowsetLinkId", row.ValidationTargetRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationTargetColumnLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SourceMetaDataTypeId is not null)
                target.Values.Add("SourceMetaDataTypeId", row.SourceMetaDataTypeId);
            if (row.TargetMetaDataTypeId is not null)
                target.Values.Add("TargetMetaDataTypeId", row.TargetMetaDataTypeId);
            if (row.ValidationTargetColumnLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetColumnLink, row.ValidationTargetColumnLink.Id, index42, "ValidationTargetColumnTypeExact.ValidationTargetColumnLink");
                target.RelationshipIds.Add("ValidationTargetColumnLinkId", row.ValidationTargetColumnLink.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationTargetColumnTypeExact").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaFieldId is not null)
                target.Values.Add("MetaSchemaFieldId", row.MetaSchemaFieldId);
            if (row.ValidationTargetRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetRowsetLink, row.ValidationTargetRowsetLink.Id, index45, "ValidationTargetIgnoredColumn.ValidationTargetRowsetLink");
                target.RelationshipIds.Add("ValidationTargetRowsetLinkId", row.ValidationTargetRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationTargetIgnoredColumn").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaSchemaTableId is not null)
                target.Values.Add("MetaSchemaTableId", row.MetaSchemaTableId);
            if (row.ResolvedSqlIdentifier is not null)
                target.Values.Add("ResolvedSqlIdentifier", row.ResolvedSqlIdentifier);
            if (row.Rowset is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rowset, row.Rowset.Id, index18, "ValidationTargetRowsetLink.Rowset");
                target.RelationshipIds.Add("RowsetId", row.Rowset.Id);
            }

            if (row.TransformBindingTarget is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformBindingTarget, row.TransformBindingTarget.Id, index32, "ValidationTargetRowsetLink.TransformBindingTarget");
                target.RelationshipIds.Add("TransformBindingTargetId", row.TransformBindingTarget.Id);
            }

            if (row.Validation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Validation, row.Validation.Id, index37, "ValidationTargetRowsetLink.Validation");
                target.RelationshipIds.Add("ValidationId", row.Validation.Id);
            }

            instance.GetOrCreateEntityRecords("ValidationTargetRowsetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValidationTargetRowsetLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetRowsetLink, row.ValidationTargetRowsetLink.Id, index45, "Write.ValidationTargetRowsetLink");
                target.RelationshipIds.Add("ValidationTargetRowsetLinkId", row.ValidationTargetRowsetLink.Id);
            }

            instance.GetOrCreateEntityRecords("Write").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ValidationTargetColumnLink is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValidationTargetColumnLink, row.ValidationTargetColumnLink.Id, index42, "WriteValue.ValidationTargetColumnLink");
                target.RelationshipIds.Add("ValidationTargetColumnLinkId", row.ValidationTargetColumnLink.Id);
            }

            if (row.Write is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Write, row.Write.Id, index46, "WriteValue.Write");
                target.RelationshipIds.Add("WriteId", row.Write.Id);
            }

            instance.GetOrCreateEntityRecords("WriteValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetaTransformScriptScalarExpressionId is not null)
                target.Values.Add("MetaTransformScriptScalarExpressionId", row.MetaTransformScriptScalarExpressionId);
            if (row.WriteValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WriteValue, row.WriteValue.Id, index47, "WriteValueScalarExpression.WriteValue");
                target.RelationshipIds.Add("WriteValueId", row.WriteValue.Id);
            }

            instance.GetOrCreateEntityRecords("WriteValueScalarExpression").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}