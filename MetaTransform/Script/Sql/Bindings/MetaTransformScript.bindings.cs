// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaTransformScript;
public sealed class MetaTransformScriptWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaTransformScript.MetaTransformScriptModel>
{
    public global::MetaTransformScript.MetaTransformScriptModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaTransformScript", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaTransformScript' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaTransformScript.MetaTransformScriptModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.AtTimeZoneCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AtTimeZoneCall"))
        {
            var row = new global::MetaTransformScript.AtTimeZoneCall
            {
                Id = source.Id
            };
            typed.AtTimeZoneCallList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.AtTimeZoneCallDateValueLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AtTimeZoneCallDateValueLink"))
        {
            var row = new global::MetaTransformScript.AtTimeZoneCallDateValueLink
            {
                Id = source.Id
            };
            typed.AtTimeZoneCallDateValueLinkList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.AtTimeZoneCallTimeZoneLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AtTimeZoneCallTimeZoneLink"))
        {
            var row = new global::MetaTransformScript.AtTimeZoneCallTimeZoneLink
            {
                Id = source.Id
            };
            typed.AtTimeZoneCallTimeZoneLinkList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryExpression"))
        {
            var row = new global::MetaTransformScript.BinaryExpression
            {
                Id = source.Id
            };
            row.BinaryExpressionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "BinaryExpressionType");
            typed.BinaryExpressionList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryExpressionFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.BinaryExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.BinaryExpressionFirstExpressionLinkList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryExpressionSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.BinaryExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.BinaryExpressionSecondExpressionLinkList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryLiteral"))
        {
            var row = new global::MetaTransformScript.BinaryLiteral
            {
                Id = source.Id
            };
            row.IsLargeObject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsLargeObject");
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.BinaryLiteralList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryQueryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpression"))
        {
            var row = new global::MetaTransformScript.BinaryQueryExpression
            {
                Id = source.Id
            };
            row.All = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "All");
            row.BinaryQueryExpressionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "BinaryQueryExpressionType");
            typed.BinaryQueryExpressionList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryQueryExpressionFirstQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionFirstQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.BinaryQueryExpressionFirstQueryExpressionLink
            {
                Id = source.Id
            };
            typed.BinaryQueryExpressionFirstQueryExpressionLinkList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BinaryQueryExpressionSecondQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionSecondQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.BinaryQueryExpressionSecondQueryExpressionLink
            {
                Id = source.Id
            };
            typed.BinaryQueryExpressionSecondQueryExpressionLinkList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanBinaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpression"))
        {
            var row = new global::MetaTransformScript.BooleanBinaryExpression
            {
                Id = source.Id
            };
            row.BinaryExpressionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "BinaryExpressionType");
            typed.BooleanBinaryExpressionList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanBinaryExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanBinaryExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanBinaryExpressionFirstExpressionLinkList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanBinaryExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanBinaryExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanBinaryExpressionSecondExpressionLinkList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanComparisonExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpression"))
        {
            var row = new global::MetaTransformScript.BooleanComparisonExpression
            {
                Id = source.Id
            };
            row.ComparisonType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ComparisonType");
            typed.BooleanComparisonExpressionList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanComparisonExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanComparisonExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanComparisonExpressionFirstExpressionLinkList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanComparisonExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanComparisonExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanComparisonExpressionSecondExpressionLinkList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanExpression"))
        {
            var row = new global::MetaTransformScript.BooleanExpression
            {
                Id = source.Id
            };
            typed.BooleanExpressionList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanIsNullExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpression"))
        {
            var row = new global::MetaTransformScript.BooleanIsNullExpression
            {
                Id = source.Id
            };
            row.IsNot = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsNot");
            typed.BooleanIsNullExpressionList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanIsNullExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpressionExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanIsNullExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanIsNullExpressionExpressionLinkList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanNotExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpression"))
        {
            var row = new global::MetaTransformScript.BooleanNotExpression
            {
                Id = source.Id
            };
            typed.BooleanNotExpressionList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanNotExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpressionExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanNotExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanNotExpressionExpressionLinkList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanParenthesisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpression"))
        {
            var row = new global::MetaTransformScript.BooleanParenthesisExpression
            {
                Id = source.Id
            };
            typed.BooleanParenthesisExpressionList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanParenthesisExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpressionExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanParenthesisExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanParenthesisExpressionExpressionLinkList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanTernaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpression"))
        {
            var row = new global::MetaTransformScript.BooleanTernaryExpression
            {
                Id = source.Id
            };
            row.TernaryExpressionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TernaryExpressionType");
            typed.BooleanTernaryExpressionList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanTernaryExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpressionFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanTernaryExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanTernaryExpressionFirstExpressionLinkList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanTernaryExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpressionSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanTernaryExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanTernaryExpressionSecondExpressionLinkList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.BooleanTernaryExpressionThirdExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpressionThirdExpressionLink"))
        {
            var row = new global::MetaTransformScript.BooleanTernaryExpressionThirdExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanTernaryExpressionThirdExpressionLinkList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CallTarget>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CallTarget"))
        {
            var row = new global::MetaTransformScript.CallTarget
            {
                Id = source.Id
            };
            typed.CallTargetList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CaseExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpression"))
        {
            var row = new global::MetaTransformScript.CaseExpression
            {
                Id = source.Id
            };
            typed.CaseExpressionList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CaseExpressionElseExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpressionElseExpressionLink"))
        {
            var row = new global::MetaTransformScript.CaseExpressionElseExpressionLink
            {
                Id = source.Id
            };
            typed.CaseExpressionElseExpressionLinkList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CastCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CastCall"))
        {
            var row = new global::MetaTransformScript.CastCall
            {
                Id = source.Id
            };
            typed.CastCallList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CastCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CastCallDataTypeLink"))
        {
            var row = new global::MetaTransformScript.CastCallDataTypeLink
            {
                Id = source.Id
            };
            typed.CastCallDataTypeLinkList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CastCallParameterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CastCallParameterLink"))
        {
            var row = new global::MetaTransformScript.CastCallParameterLink
            {
                Id = source.Id
            };
            typed.CastCallParameterLinkList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CoalesceExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpression"))
        {
            var row = new global::MetaTransformScript.CoalesceExpression
            {
                Id = source.Id
            };
            typed.CoalesceExpressionList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CoalesceExpressionExpressionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpressionExpressionsItem"))
        {
            var row = new global::MetaTransformScript.CoalesceExpressionExpressionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.CoalesceExpressionExpressionsItemList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ColumnReferenceExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpression"))
        {
            var row = new global::MetaTransformScript.ColumnReferenceExpression
            {
                Id = source.Id
            };
            row.ColumnType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ColumnType");
            typed.ColumnReferenceExpressionList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ColumnReferenceExpressionMultiPartIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpressionMultiPartIdentifierLink"))
        {
            var row = new global::MetaTransformScript.ColumnReferenceExpressionMultiPartIdentifierLink
            {
                Id = source.Id
            };
            typed.ColumnReferenceExpressionMultiPartIdentifierLinkList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CommonTableExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpression"))
        {
            var row = new global::MetaTransformScript.CommonTableExpression
            {
                Id = source.Id
            };
            typed.CommonTableExpressionList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CommonTableExpressionColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionColumnsItem"))
        {
            var row = new global::MetaTransformScript.CommonTableExpressionColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.CommonTableExpressionColumnsItemList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CommonTableExpressionExpressionNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionExpressionNameLink"))
        {
            var row = new global::MetaTransformScript.CommonTableExpressionExpressionNameLink
            {
                Id = source.Id
            };
            typed.CommonTableExpressionExpressionNameLinkList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CommonTableExpressionQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.CommonTableExpressionQueryExpressionLink
            {
                Id = source.Id
            };
            typed.CommonTableExpressionQueryExpressionLinkList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CompositeGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CompositeGroupingSpecification"))
        {
            var row = new global::MetaTransformScript.CompositeGroupingSpecification
            {
                Id = source.Id
            };
            typed.CompositeGroupingSpecificationList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CompositeGroupingSpecificationItemsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CompositeGroupingSpecificationItemsItem"))
        {
            var row = new global::MetaTransformScript.CompositeGroupingSpecificationItemsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.CompositeGroupingSpecificationItemsItemList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ConvertCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCall"))
        {
            var row = new global::MetaTransformScript.ConvertCall
            {
                Id = source.Id
            };
            typed.ConvertCallList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ConvertCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCallDataTypeLink"))
        {
            var row = new global::MetaTransformScript.ConvertCallDataTypeLink
            {
                Id = source.Id
            };
            typed.ConvertCallDataTypeLinkList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ConvertCallParameterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCallParameterLink"))
        {
            var row = new global::MetaTransformScript.ConvertCallParameterLink
            {
                Id = source.Id
            };
            typed.ConvertCallParameterLinkList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ConvertCallStyleLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCallStyleLink"))
        {
            var row = new global::MetaTransformScript.ConvertCallStyleLink
            {
                Id = source.Id
            };
            typed.ConvertCallStyleLinkList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CubeGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeGroupingSpecification"))
        {
            var row = new global::MetaTransformScript.CubeGroupingSpecification
            {
                Id = source.Id
            };
            typed.CubeGroupingSpecificationList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.CubeGroupingSpecificationArgumentsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeGroupingSpecificationArgumentsItem"))
        {
            var row = new global::MetaTransformScript.CubeGroupingSpecificationArgumentsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.CubeGroupingSpecificationArgumentsItemList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DataTypeReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataTypeReference"))
        {
            var row = new global::MetaTransformScript.DataTypeReference
            {
                Id = source.Id
            };
            typed.DataTypeReferenceList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DataTypeReferenceNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataTypeReferenceNameLink"))
        {
            var row = new global::MetaTransformScript.DataTypeReferenceNameLink
            {
                Id = source.Id
            };
            typed.DataTypeReferenceNameLinkList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DeleteStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatement"))
        {
            var row = new global::MetaTransformScript.DeleteStatement
            {
                Id = source.Id
            };
            typed.DeleteStatementList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DeleteStatementFromClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatementFromClauseLink"))
        {
            var row = new global::MetaTransformScript.DeleteStatementFromClauseLink
            {
                Id = source.Id
            };
            typed.DeleteStatementFromClauseLinkList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DeleteStatementTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatementTargetLink"))
        {
            var row = new global::MetaTransformScript.DeleteStatementTargetLink
            {
                Id = source.Id
            };
            typed.DeleteStatementTargetLinkList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DeleteStatementWhereClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatementWhereClauseLink"))
        {
            var row = new global::MetaTransformScript.DeleteStatementWhereClauseLink
            {
                Id = source.Id
            };
            typed.DeleteStatementWhereClauseLinkList.Add(row);
            index54.Add(source.Id, row);
        }

        var index55 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DistinctPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctPredicate"))
        {
            var row = new global::MetaTransformScript.DistinctPredicate
            {
                Id = source.Id
            };
            row.IsNot = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsNot");
            typed.DistinctPredicateList.Add(row);
            index55.Add(source.Id, row);
        }

        var index56 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DistinctPredicateFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctPredicateFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.DistinctPredicateFirstExpressionLink
            {
                Id = source.Id
            };
            typed.DistinctPredicateFirstExpressionLinkList.Add(row);
            index56.Add(source.Id, row);
        }

        var index57 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.DistinctPredicateSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctPredicateSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.DistinctPredicateSecondExpressionLink
            {
                Id = source.Id
            };
            typed.DistinctPredicateSecondExpressionLinkList.Add(row);
            index57.Add(source.Id, row);
        }

        var index58 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ExistsPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicate"))
        {
            var row = new global::MetaTransformScript.ExistsPredicate
            {
                Id = source.Id
            };
            typed.ExistsPredicateList.Add(row);
            index58.Add(source.Id, row);
        }

        var index59 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ExistsPredicateSubqueryLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicateSubqueryLink"))
        {
            var row = new global::MetaTransformScript.ExistsPredicateSubqueryLink
            {
                Id = source.Id
            };
            typed.ExistsPredicateSubqueryLinkList.Add(row);
            index59.Add(source.Id, row);
        }

        var index60 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ExpressionGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecification"))
        {
            var row = new global::MetaTransformScript.ExpressionGroupingSpecification
            {
                Id = source.Id
            };
            row.DistributedAggregation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DistributedAggregation");
            typed.ExpressionGroupingSpecificationList.Add(row);
            index60.Add(source.Id, row);
        }

        var index61 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ExpressionGroupingSpecificationExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecificationExpressionLink"))
        {
            var row = new global::MetaTransformScript.ExpressionGroupingSpecificationExpressionLink
            {
                Id = source.Id
            };
            typed.ExpressionGroupingSpecificationExpressionLinkList.Add(row);
            index61.Add(source.Id, row);
        }

        var index62 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ExpressionWithSortOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionWithSortOrder"))
        {
            var row = new global::MetaTransformScript.ExpressionWithSortOrder
            {
                Id = source.Id
            };
            row.SortOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SortOrder");
            typed.ExpressionWithSortOrderList.Add(row);
            index62.Add(source.Id, row);
        }

        var index63 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ExpressionWithSortOrderExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionWithSortOrderExpressionLink"))
        {
            var row = new global::MetaTransformScript.ExpressionWithSortOrderExpressionLink
            {
                Id = source.Id
            };
            typed.ExpressionWithSortOrderExpressionLinkList.Add(row);
            index63.Add(source.Id, row);
        }

        var index64 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FromClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FromClause"))
        {
            var row = new global::MetaTransformScript.FromClause
            {
                Id = source.Id
            };
            typed.FromClauseList.Add(row);
            index64.Add(source.Id, row);
        }

        var index65 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FromClauseTableReferencesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FromClauseTableReferencesItem"))
        {
            var row = new global::MetaTransformScript.FromClauseTableReferencesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.FromClauseTableReferencesItemList.Add(row);
            index65.Add(source.Id, row);
        }

        var index66 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextPredicate"))
        {
            var row = new global::MetaTransformScript.FullTextPredicate
            {
                Id = source.Id
            };
            row.FullTextFunctionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FullTextFunctionType");
            typed.FullTextPredicateList.Add(row);
            index66.Add(source.Id, row);
        }

        var index67 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextPredicateColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextPredicateColumnsItem"))
        {
            var row = new global::MetaTransformScript.FullTextPredicateColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.FullTextPredicateColumnsItemList.Add(row);
            index67.Add(source.Id, row);
        }

        var index68 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextPredicateValueLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextPredicateValueLink"))
        {
            var row = new global::MetaTransformScript.FullTextPredicateValueLink
            {
                Id = source.Id
            };
            typed.FullTextPredicateValueLinkList.Add(row);
            index68.Add(source.Id, row);
        }

        var index69 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReference"))
        {
            var row = new global::MetaTransformScript.FullTextTableReference
            {
                Id = source.Id
            };
            row.FullTextFunctionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FullTextFunctionType");
            typed.FullTextTableReferenceList.Add(row);
            index69.Add(source.Id, row);
        }

        var index70 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextTableReferenceColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReferenceColumnsItem"))
        {
            var row = new global::MetaTransformScript.FullTextTableReferenceColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.FullTextTableReferenceColumnsItemList.Add(row);
            index70.Add(source.Id, row);
        }

        var index71 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextTableReferenceSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReferenceSearchConditionLink"))
        {
            var row = new global::MetaTransformScript.FullTextTableReferenceSearchConditionLink
            {
                Id = source.Id
            };
            typed.FullTextTableReferenceSearchConditionLinkList.Add(row);
            index71.Add(source.Id, row);
        }

        var index72 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FullTextTableReferenceTableNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReferenceTableNameLink"))
        {
            var row = new global::MetaTransformScript.FullTextTableReferenceTableNameLink
            {
                Id = source.Id
            };
            typed.FullTextTableReferenceTableNameLinkList.Add(row);
            index72.Add(source.Id, row);
        }

        var index73 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FunctionCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = new global::MetaTransformScript.FunctionCall
            {
                Id = source.Id
            };
            row.UniqueRowFilter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UniqueRowFilter");
            row.WithArrayWrapper = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WithArrayWrapper");
            typed.FunctionCallList.Add(row);
            index73.Add(source.Id, row);
        }

        var index74 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FunctionCallCallTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallCallTargetLink"))
        {
            var row = new global::MetaTransformScript.FunctionCallCallTargetLink
            {
                Id = source.Id
            };
            typed.FunctionCallCallTargetLinkList.Add(row);
            index74.Add(source.Id, row);
        }

        var index75 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FunctionCallFunctionNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallFunctionNameLink"))
        {
            var row = new global::MetaTransformScript.FunctionCallFunctionNameLink
            {
                Id = source.Id
            };
            typed.FunctionCallFunctionNameLinkList.Add(row);
            index75.Add(source.Id, row);
        }

        var index76 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FunctionCallOverClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallOverClauseLink"))
        {
            var row = new global::MetaTransformScript.FunctionCallOverClauseLink
            {
                Id = source.Id
            };
            typed.FunctionCallOverClauseLinkList.Add(row);
            index76.Add(source.Id, row);
        }

        var index77 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FunctionCallParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallParametersItem"))
        {
            var row = new global::MetaTransformScript.FunctionCallParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.FunctionCallParametersItemList.Add(row);
            index77.Add(source.Id, row);
        }

        var index78 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.FunctionCallWithinGroupOrderByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallWithinGroupOrderByClauseLink"))
        {
            var row = new global::MetaTransformScript.FunctionCallWithinGroupOrderByClauseLink
            {
                Id = source.Id
            };
            typed.FunctionCallWithinGroupOrderByClauseLinkList.Add(row);
            index78.Add(source.Id, row);
        }

        var index79 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GlobalFunctionTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReference"))
        {
            var row = new global::MetaTransformScript.GlobalFunctionTableReference
            {
                Id = source.Id
            };
            typed.GlobalFunctionTableReferenceList.Add(row);
            index79.Add(source.Id, row);
        }

        var index80 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GlobalFunctionTableReferenceNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceNameLink"))
        {
            var row = new global::MetaTransformScript.GlobalFunctionTableReferenceNameLink
            {
                Id = source.Id
            };
            typed.GlobalFunctionTableReferenceNameLinkList.Add(row);
            index80.Add(source.Id, row);
        }

        var index81 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GlobalFunctionTableReferenceParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceParametersItem"))
        {
            var row = new global::MetaTransformScript.GlobalFunctionTableReferenceParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.GlobalFunctionTableReferenceParametersItemList.Add(row);
            index81.Add(source.Id, row);
        }

        var index82 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GlobalVariableExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalVariableExpression"))
        {
            var row = new global::MetaTransformScript.GlobalVariableExpression
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Name");
            typed.GlobalVariableExpressionList.Add(row);
            index82.Add(source.Id, row);
        }

        var index83 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GrandTotalGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GrandTotalGroupingSpecification"))
        {
            var row = new global::MetaTransformScript.GrandTotalGroupingSpecification
            {
                Id = source.Id
            };
            typed.GrandTotalGroupingSpecificationList.Add(row);
            index83.Add(source.Id, row);
        }

        var index84 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GroupByClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupByClause"))
        {
            var row = new global::MetaTransformScript.GroupByClause
            {
                Id = source.Id
            };
            row.All = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "All");
            row.GroupByOption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "GroupByOption");
            typed.GroupByClauseList.Add(row);
            index84.Add(source.Id, row);
        }

        var index85 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GroupByClauseGroupingSpecificationsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupByClauseGroupingSpecificationsItem"))
        {
            var row = new global::MetaTransformScript.GroupByClauseGroupingSpecificationsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.GroupByClauseGroupingSpecificationsItemList.Add(row);
            index85.Add(source.Id, row);
        }

        var index86 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GroupingSetsGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingSetsGroupingSpecification"))
        {
            var row = new global::MetaTransformScript.GroupingSetsGroupingSpecification
            {
                Id = source.Id
            };
            typed.GroupingSetsGroupingSpecificationList.Add(row);
            index86.Add(source.Id, row);
        }

        var index87 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GroupingSetsGroupingSpecificationSetsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingSetsGroupingSpecificationSetsItem"))
        {
            var row = new global::MetaTransformScript.GroupingSetsGroupingSpecificationSetsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.GroupingSetsGroupingSpecificationSetsItemList.Add(row);
            index87.Add(source.Id, row);
        }

        var index88 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.GroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingSpecification"))
        {
            var row = new global::MetaTransformScript.GroupingSpecification
            {
                Id = source.Id
            };
            typed.GroupingSpecificationList.Add(row);
            index88.Add(source.Id, row);
        }

        var index89 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.HavingClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HavingClause"))
        {
            var row = new global::MetaTransformScript.HavingClause
            {
                Id = source.Id
            };
            typed.HavingClauseList.Add(row);
            index89.Add(source.Id, row);
        }

        var index90 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.HavingClauseSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HavingClauseSearchConditionLink"))
        {
            var row = new global::MetaTransformScript.HavingClauseSearchConditionLink
            {
                Id = source.Id
            };
            typed.HavingClauseSearchConditionLinkList.Add(row);
            index90.Add(source.Id, row);
        }

        var index91 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.Identifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Identifier"))
        {
            var row = new global::MetaTransformScript.Identifier
            {
                Id = source.Id
            };
            row.QuoteType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "QuoteType");
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Value");
            typed.IdentifierList.Add(row);
            index91.Add(source.Id, row);
        }

        var index92 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IdentifierOrValueExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IdentifierOrValueExpression"))
        {
            var row = new global::MetaTransformScript.IdentifierOrValueExpression
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Value");
            typed.IdentifierOrValueExpressionList.Add(row);
            index92.Add(source.Id, row);
        }

        var index93 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IdentifierOrValueExpressionIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IdentifierOrValueExpressionIdentifierLink"))
        {
            var row = new global::MetaTransformScript.IdentifierOrValueExpressionIdentifierLink
            {
                Id = source.Id
            };
            typed.IdentifierOrValueExpressionIdentifierLinkList.Add(row);
            index93.Add(source.Id, row);
        }

        var index94 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IIfCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCall"))
        {
            var row = new global::MetaTransformScript.IIfCall
            {
                Id = source.Id
            };
            typed.IIfCallList.Add(row);
            index94.Add(source.Id, row);
        }

        var index95 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IIfCallElseExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallElseExpressionLink"))
        {
            var row = new global::MetaTransformScript.IIfCallElseExpressionLink
            {
                Id = source.Id
            };
            typed.IIfCallElseExpressionLinkList.Add(row);
            index95.Add(source.Id, row);
        }

        var index96 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IIfCallPredicateLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallPredicateLink"))
        {
            var row = new global::MetaTransformScript.IIfCallPredicateLink
            {
                Id = source.Id
            };
            typed.IIfCallPredicateLinkList.Add(row);
            index96.Add(source.Id, row);
        }

        var index97 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IIfCallThenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallThenExpressionLink"))
        {
            var row = new global::MetaTransformScript.IIfCallThenExpressionLink
            {
                Id = source.Id
            };
            typed.IIfCallThenExpressionLinkList.Add(row);
            index97.Add(source.Id, row);
        }

        var index98 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InlineDerivedTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTable"))
        {
            var row = new global::MetaTransformScript.InlineDerivedTable
            {
                Id = source.Id
            };
            typed.InlineDerivedTableList.Add(row);
            index98.Add(source.Id, row);
        }

        var index99 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InlineDerivedTableRowValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTableRowValuesItem"))
        {
            var row = new global::MetaTransformScript.InlineDerivedTableRowValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.InlineDerivedTableRowValuesItemList.Add(row);
            index99.Add(source.Id, row);
        }

        var index100 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicate"))
        {
            var row = new global::MetaTransformScript.InPredicate
            {
                Id = source.Id
            };
            row.NotDefined = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "NotDefined");
            typed.InPredicateList.Add(row);
            index100.Add(source.Id, row);
        }

        var index101 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InPredicateExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateExpressionLink"))
        {
            var row = new global::MetaTransformScript.InPredicateExpressionLink
            {
                Id = source.Id
            };
            typed.InPredicateExpressionLinkList.Add(row);
            index101.Add(source.Id, row);
        }

        var index102 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InPredicateSubqueryLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateSubqueryLink"))
        {
            var row = new global::MetaTransformScript.InPredicateSubqueryLink
            {
                Id = source.Id
            };
            typed.InPredicateSubqueryLinkList.Add(row);
            index102.Add(source.Id, row);
        }

        var index103 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InPredicateValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateValuesItem"))
        {
            var row = new global::MetaTransformScript.InPredicateValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.InPredicateValuesItemList.Add(row);
            index103.Add(source.Id, row);
        }

        var index104 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertQuerySource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertQuerySource"))
        {
            var row = new global::MetaTransformScript.InsertQuerySource
            {
                Id = source.Id
            };
            typed.InsertQuerySourceList.Add(row);
            index104.Add(source.Id, row);
        }

        var index105 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertQuerySourceQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertQuerySourceQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.InsertQuerySourceQueryExpressionLink
            {
                Id = source.Id
            };
            typed.InsertQuerySourceQueryExpressionLinkList.Add(row);
            index105.Add(source.Id, row);
        }

        var index106 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertSource"))
        {
            var row = new global::MetaTransformScript.InsertSource
            {
                Id = source.Id
            };
            typed.InsertSourceList.Add(row);
            index106.Add(source.Id, row);
        }

        var index107 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatement"))
        {
            var row = new global::MetaTransformScript.InsertStatement
            {
                Id = source.Id
            };
            typed.InsertStatementList.Add(row);
            index107.Add(source.Id, row);
        }

        var index108 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertStatementColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatementColumnsItem"))
        {
            var row = new global::MetaTransformScript.InsertStatementColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.InsertStatementColumnsItemList.Add(row);
            index108.Add(source.Id, row);
        }

        var index109 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertStatementSourceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatementSourceLink"))
        {
            var row = new global::MetaTransformScript.InsertStatementSourceLink
            {
                Id = source.Id
            };
            typed.InsertStatementSourceLinkList.Add(row);
            index109.Add(source.Id, row);
        }

        var index110 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertStatementTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatementTargetLink"))
        {
            var row = new global::MetaTransformScript.InsertStatementTargetLink
            {
                Id = source.Id
            };
            typed.InsertStatementTargetLinkList.Add(row);
            index110.Add(source.Id, row);
        }

        var index111 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertValuesSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertValuesSource"))
        {
            var row = new global::MetaTransformScript.InsertValuesSource
            {
                Id = source.Id
            };
            typed.InsertValuesSourceList.Add(row);
            index111.Add(source.Id, row);
        }

        var index112 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.InsertValuesSourceRowValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertValuesSourceRowValuesItem"))
        {
            var row = new global::MetaTransformScript.InsertValuesSourceRowValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.InsertValuesSourceRowValuesItemList.Add(row);
            index112.Add(source.Id, row);
        }

        var index113 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.IntegerLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IntegerLiteral"))
        {
            var row = new global::MetaTransformScript.IntegerLiteral
            {
                Id = source.Id
            };
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.IntegerLiteralList.Add(row);
            index113.Add(source.Id, row);
        }

        var index114 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.JoinParenthesisTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinParenthesisTableReference"))
        {
            var row = new global::MetaTransformScript.JoinParenthesisTableReference
            {
                Id = source.Id
            };
            typed.JoinParenthesisTableReferenceList.Add(row);
            index114.Add(source.Id, row);
        }

        var index115 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.JoinParenthesisTableReferenceJoinLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinParenthesisTableReferenceJoinLink"))
        {
            var row = new global::MetaTransformScript.JoinParenthesisTableReferenceJoinLink
            {
                Id = source.Id
            };
            typed.JoinParenthesisTableReferenceJoinLinkList.Add(row);
            index115.Add(source.Id, row);
        }

        var index116 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.JoinTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReference"))
        {
            var row = new global::MetaTransformScript.JoinTableReference
            {
                Id = source.Id
            };
            typed.JoinTableReferenceList.Add(row);
            index116.Add(source.Id, row);
        }

        var index117 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.JoinTableReferenceFirstTableReferenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceFirstTableReferenceLink"))
        {
            var row = new global::MetaTransformScript.JoinTableReferenceFirstTableReferenceLink
            {
                Id = source.Id
            };
            typed.JoinTableReferenceFirstTableReferenceLinkList.Add(row);
            index117.Add(source.Id, row);
        }

        var index118 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.JoinTableReferenceSecondTableReferenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceSecondTableReferenceLink"))
        {
            var row = new global::MetaTransformScript.JoinTableReferenceSecondTableReferenceLink
            {
                Id = source.Id
            };
            typed.JoinTableReferenceSecondTableReferenceLinkList.Add(row);
            index118.Add(source.Id, row);
        }

        var index119 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.LeftFunctionCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LeftFunctionCall"))
        {
            var row = new global::MetaTransformScript.LeftFunctionCall
            {
                Id = source.Id
            };
            typed.LeftFunctionCallList.Add(row);
            index119.Add(source.Id, row);
        }

        var index120 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.LeftFunctionCallParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LeftFunctionCallParametersItem"))
        {
            var row = new global::MetaTransformScript.LeftFunctionCallParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.LeftFunctionCallParametersItemList.Add(row);
            index120.Add(source.Id, row);
        }

        var index121 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.LikePredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicate"))
        {
            var row = new global::MetaTransformScript.LikePredicate
            {
                Id = source.Id
            };
            row.NotDefined = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "NotDefined");
            row.OdbcEscape = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "OdbcEscape");
            typed.LikePredicateList.Add(row);
            index121.Add(source.Id, row);
        }

        var index122 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.LikePredicateEscapeExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateEscapeExpressionLink"))
        {
            var row = new global::MetaTransformScript.LikePredicateEscapeExpressionLink
            {
                Id = source.Id
            };
            typed.LikePredicateEscapeExpressionLinkList.Add(row);
            index122.Add(source.Id, row);
        }

        var index123 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.LikePredicateFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.LikePredicateFirstExpressionLink
            {
                Id = source.Id
            };
            typed.LikePredicateFirstExpressionLinkList.Add(row);
            index123.Add(source.Id, row);
        }

        var index124 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.LikePredicateSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.LikePredicateSecondExpressionLink
            {
                Id = source.Id
            };
            typed.LikePredicateSecondExpressionLinkList.Add(row);
            index124.Add(source.Id, row);
        }

        var index125 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.Literal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Literal"))
        {
            var row = new global::MetaTransformScript.Literal
            {
                Id = source.Id
            };
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Value");
            typed.LiteralList.Add(row);
            index125.Add(source.Id, row);
        }

        var index126 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MaxLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaxLiteral"))
        {
            var row = new global::MetaTransformScript.MaxLiteral
            {
                Id = source.Id
            };
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.MaxLiteralList.Add(row);
            index126.Add(source.Id, row);
        }

        var index127 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeAction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeAction"))
        {
            var row = new global::MetaTransformScript.MergeAction
            {
                Id = source.Id
            };
            typed.MergeActionList.Add(row);
            index127.Add(source.Id, row);
        }

        var index128 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeDeleteAction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeDeleteAction"))
        {
            var row = new global::MetaTransformScript.MergeDeleteAction
            {
                Id = source.Id
            };
            typed.MergeDeleteActionList.Add(row);
            index128.Add(source.Id, row);
        }

        var index129 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeInsertAction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertAction"))
        {
            var row = new global::MetaTransformScript.MergeInsertAction
            {
                Id = source.Id
            };
            typed.MergeInsertActionList.Add(row);
            index129.Add(source.Id, row);
        }

        var index130 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeInsertActionColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertActionColumnsItem"))
        {
            var row = new global::MetaTransformScript.MergeInsertActionColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.MergeInsertActionColumnsItemList.Add(row);
            index130.Add(source.Id, row);
        }

        var index131 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeInsertActionValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertActionValuesItem"))
        {
            var row = new global::MetaTransformScript.MergeInsertActionValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.MergeInsertActionValuesItemList.Add(row);
            index131.Add(source.Id, row);
        }

        var index132 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeMatchedWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeMatchedWhenClause"))
        {
            var row = new global::MetaTransformScript.MergeMatchedWhenClause
            {
                Id = source.Id
            };
            typed.MergeMatchedWhenClauseList.Add(row);
            index132.Add(source.Id, row);
        }

        var index133 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeNotMatchedBySourceWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeNotMatchedBySourceWhenClause"))
        {
            var row = new global::MetaTransformScript.MergeNotMatchedBySourceWhenClause
            {
                Id = source.Id
            };
            typed.MergeNotMatchedBySourceWhenClauseList.Add(row);
            index133.Add(source.Id, row);
        }

        var index134 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeNotMatchedByTargetWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeNotMatchedByTargetWhenClause"))
        {
            var row = new global::MetaTransformScript.MergeNotMatchedByTargetWhenClause
            {
                Id = source.Id
            };
            typed.MergeNotMatchedByTargetWhenClauseList.Add(row);
            index134.Add(source.Id, row);
        }

        var index135 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatement"))
        {
            var row = new global::MetaTransformScript.MergeStatement
            {
                Id = source.Id
            };
            typed.MergeStatementList.Add(row);
            index135.Add(source.Id, row);
        }

        var index136 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementOptionClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementOptionClauseLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementOptionClauseLink
            {
                Id = source.Id
            };
            typed.MergeStatementOptionClauseLinkList.Add(row);
            index136.Add(source.Id, row);
        }

        var index137 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementOutputClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementOutputClauseLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementOutputClauseLink
            {
                Id = source.Id
            };
            typed.MergeStatementOutputClauseLinkList.Add(row);
            index137.Add(source.Id, row);
        }

        var index138 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementSearchConditionLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementSearchConditionLink
            {
                Id = source.Id
            };
            typed.MergeStatementSearchConditionLinkList.Add(row);
            index138.Add(source.Id, row);
        }

        var index139 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementSourceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementSourceLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementSourceLink
            {
                Id = source.Id
            };
            typed.MergeStatementSourceLinkList.Add(row);
            index139.Add(source.Id, row);
        }

        var index140 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementTargetAliasLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTargetAliasLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementTargetAliasLink
            {
                Id = source.Id
            };
            typed.MergeStatementTargetAliasLinkList.Add(row);
            index140.Add(source.Id, row);
        }

        var index141 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementTargetHintsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTargetHintsItem"))
        {
            var row = new global::MetaTransformScript.MergeStatementTargetHintsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.MergeStatementTargetHintsItemList.Add(row);
            index141.Add(source.Id, row);
        }

        var index142 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTargetLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementTargetLink
            {
                Id = source.Id
            };
            typed.MergeStatementTargetLinkList.Add(row);
            index142.Add(source.Id, row);
        }

        var index143 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementTopRowFilterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTopRowFilterLink"))
        {
            var row = new global::MetaTransformScript.MergeStatementTopRowFilterLink
            {
                Id = source.Id
            };
            typed.MergeStatementTopRowFilterLinkList.Add(row);
            index143.Add(source.Id, row);
        }

        var index144 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeStatementWhenClausesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementWhenClausesItem"))
        {
            var row = new global::MetaTransformScript.MergeStatementWhenClausesItem
            {
                Id = source.Id
            };
            typed.MergeStatementWhenClausesItemList.Add(row);
            index144.Add(source.Id, row);
        }

        var index145 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeUpdateAction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeUpdateAction"))
        {
            var row = new global::MetaTransformScript.MergeUpdateAction
            {
                Id = source.Id
            };
            typed.MergeUpdateActionList.Add(row);
            index145.Add(source.Id, row);
        }

        var index146 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeUpdateActionSetClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeUpdateActionSetClauseLink"))
        {
            var row = new global::MetaTransformScript.MergeUpdateActionSetClauseLink
            {
                Id = source.Id
            };
            typed.MergeUpdateActionSetClauseLinkList.Add(row);
            index146.Add(source.Id, row);
        }

        var index147 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeWhenClause"))
        {
            var row = new global::MetaTransformScript.MergeWhenClause
            {
                Id = source.Id
            };
            typed.MergeWhenClauseList.Add(row);
            index147.Add(source.Id, row);
        }

        var index148 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeWhenClauseActionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeWhenClauseActionLink"))
        {
            var row = new global::MetaTransformScript.MergeWhenClauseActionLink
            {
                Id = source.Id
            };
            typed.MergeWhenClauseActionLinkList.Add(row);
            index148.Add(source.Id, row);
        }

        var index149 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MergeWhenClauseSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeWhenClauseSearchConditionLink"))
        {
            var row = new global::MetaTransformScript.MergeWhenClauseSearchConditionLink
            {
                Id = source.Id
            };
            typed.MergeWhenClauseSearchConditionLinkList.Add(row);
            index149.Add(source.Id, row);
        }

        var index150 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MultiPartIdentifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifier"))
        {
            var row = new global::MetaTransformScript.MultiPartIdentifier
            {
                Id = source.Id
            };
            row.Count = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Count");
            typed.MultiPartIdentifierList.Add(row);
            index150.Add(source.Id, row);
        }

        var index151 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MultiPartIdentifierCallTarget>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierCallTarget"))
        {
            var row = new global::MetaTransformScript.MultiPartIdentifierCallTarget
            {
                Id = source.Id
            };
            typed.MultiPartIdentifierCallTargetList.Add(row);
            index151.Add(source.Id, row);
        }

        var index152 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MultiPartIdentifierCallTargetMultiPartIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierCallTargetMultiPartIdentifierLink"))
        {
            var row = new global::MetaTransformScript.MultiPartIdentifierCallTargetMultiPartIdentifierLink
            {
                Id = source.Id
            };
            typed.MultiPartIdentifierCallTargetMultiPartIdentifierLinkList.Add(row);
            index152.Add(source.Id, row);
        }

        var index153 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.MultiPartIdentifierIdentifiersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierIdentifiersItem"))
        {
            var row = new global::MetaTransformScript.MultiPartIdentifierIdentifiersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.MultiPartIdentifierIdentifiersItemList.Add(row);
            index153.Add(source.Id, row);
        }

        var index154 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NamedTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReference"))
        {
            var row = new global::MetaTransformScript.NamedTableReference
            {
                Id = source.Id
            };
            typed.NamedTableReferenceList.Add(row);
            index154.Add(source.Id, row);
        }

        var index155 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NamedTableReferenceSchemaObjectLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReferenceSchemaObjectLink"))
        {
            var row = new global::MetaTransformScript.NamedTableReferenceSchemaObjectLink
            {
                Id = source.Id
            };
            typed.NamedTableReferenceSchemaObjectLinkList.Add(row);
            index155.Add(source.Id, row);
        }

        var index156 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NamedTableReferenceTableSampleClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReferenceTableSampleClauseLink"))
        {
            var row = new global::MetaTransformScript.NamedTableReferenceTableSampleClauseLink
            {
                Id = source.Id
            };
            typed.NamedTableReferenceTableSampleClauseLinkList.Add(row);
            index156.Add(source.Id, row);
        }

        var index157 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NextValueForExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NextValueForExpression"))
        {
            var row = new global::MetaTransformScript.NextValueForExpression
            {
                Id = source.Id
            };
            typed.NextValueForExpressionList.Add(row);
            index157.Add(source.Id, row);
        }

        var index158 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NextValueForExpressionSequenceNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NextValueForExpressionSequenceNameLink"))
        {
            var row = new global::MetaTransformScript.NextValueForExpressionSequenceNameLink
            {
                Id = source.Id
            };
            typed.NextValueForExpressionSequenceNameLinkList.Add(row);
            index158.Add(source.Id, row);
        }

        var index159 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NullIfExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpression"))
        {
            var row = new global::MetaTransformScript.NullIfExpression
            {
                Id = source.Id
            };
            typed.NullIfExpressionList.Add(row);
            index159.Add(source.Id, row);
        }

        var index160 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NullIfExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionFirstExpressionLink"))
        {
            var row = new global::MetaTransformScript.NullIfExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.NullIfExpressionFirstExpressionLinkList.Add(row);
            index160.Add(source.Id, row);
        }

        var index161 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NullIfExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionSecondExpressionLink"))
        {
            var row = new global::MetaTransformScript.NullIfExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.NullIfExpressionSecondExpressionLinkList.Add(row);
            index161.Add(source.Id, row);
        }

        var index162 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NullLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullLiteral"))
        {
            var row = new global::MetaTransformScript.NullLiteral
            {
                Id = source.Id
            };
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.NullLiteralList.Add(row);
            index162.Add(source.Id, row);
        }

        var index163 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.NumericLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLiteral"))
        {
            var row = new global::MetaTransformScript.NumericLiteral
            {
                Id = source.Id
            };
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.NumericLiteralList.Add(row);
            index163.Add(source.Id, row);
        }

        var index164 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OffsetClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OffsetClause"))
        {
            var row = new global::MetaTransformScript.OffsetClause
            {
                Id = source.Id
            };
            row.WithApproximate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WithApproximate");
            typed.OffsetClauseList.Add(row);
            index164.Add(source.Id, row);
        }

        var index165 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OffsetClauseFetchExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OffsetClauseFetchExpressionLink"))
        {
            var row = new global::MetaTransformScript.OffsetClauseFetchExpressionLink
            {
                Id = source.Id
            };
            typed.OffsetClauseFetchExpressionLinkList.Add(row);
            index165.Add(source.Id, row);
        }

        var index166 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OffsetClauseOffsetExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OffsetClauseOffsetExpressionLink"))
        {
            var row = new global::MetaTransformScript.OffsetClauseOffsetExpressionLink
            {
                Id = source.Id
            };
            typed.OffsetClauseOffsetExpressionLinkList.Add(row);
            index166.Add(source.Id, row);
        }

        var index167 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OptionClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OptionClause"))
        {
            var row = new global::MetaTransformScript.OptionClause
            {
                Id = source.Id
            };
            typed.OptionClauseList.Add(row);
            index167.Add(source.Id, row);
        }

        var index168 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OptionClauseQueryHintsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OptionClauseQueryHintsItem"))
        {
            var row = new global::MetaTransformScript.OptionClauseQueryHintsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OptionClauseQueryHintsItemList.Add(row);
            index168.Add(source.Id, row);
        }

        var index169 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OrderByClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderByClause"))
        {
            var row = new global::MetaTransformScript.OrderByClause
            {
                Id = source.Id
            };
            typed.OrderByClauseList.Add(row);
            index169.Add(source.Id, row);
        }

        var index170 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OrderByClauseOrderByElementsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderByClauseOrderByElementsItem"))
        {
            var row = new global::MetaTransformScript.OrderByClauseOrderByElementsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OrderByClauseOrderByElementsItemList.Add(row);
            index170.Add(source.Id, row);
        }

        var index171 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OutputClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClause"))
        {
            var row = new global::MetaTransformScript.OutputClause
            {
                Id = source.Id
            };
            typed.OutputClauseList.Add(row);
            index171.Add(source.Id, row);
        }

        var index172 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OutputClauseIntoColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClauseIntoColumnsItem"))
        {
            var row = new global::MetaTransformScript.OutputClauseIntoColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OutputClauseIntoColumnsItemList.Add(row);
            index172.Add(source.Id, row);
        }

        var index173 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OutputClauseIntoTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClauseIntoTargetLink"))
        {
            var row = new global::MetaTransformScript.OutputClauseIntoTargetLink
            {
                Id = source.Id
            };
            typed.OutputClauseIntoTargetLinkList.Add(row);
            index173.Add(source.Id, row);
        }

        var index174 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OutputClauseSelectElementsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClauseSelectElementsItem"))
        {
            var row = new global::MetaTransformScript.OutputClauseSelectElementsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OutputClauseSelectElementsItemList.Add(row);
            index174.Add(source.Id, row);
        }

        var index175 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OverClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClause"))
        {
            var row = new global::MetaTransformScript.OverClause
            {
                Id = source.Id
            };
            typed.OverClauseList.Add(row);
            index175.Add(source.Id, row);
        }

        var index176 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OverClauseOrderByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseOrderByClauseLink"))
        {
            var row = new global::MetaTransformScript.OverClauseOrderByClauseLink
            {
                Id = source.Id
            };
            typed.OverClauseOrderByClauseLinkList.Add(row);
            index176.Add(source.Id, row);
        }

        var index177 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OverClausePartitionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClausePartitionsItem"))
        {
            var row = new global::MetaTransformScript.OverClausePartitionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OverClausePartitionsItemList.Add(row);
            index177.Add(source.Id, row);
        }

        var index178 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OverClauseWindowFrameClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseWindowFrameClauseLink"))
        {
            var row = new global::MetaTransformScript.OverClauseWindowFrameClauseLink
            {
                Id = source.Id
            };
            typed.OverClauseWindowFrameClauseLinkList.Add(row);
            index178.Add(source.Id, row);
        }

        var index179 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.OverClauseWindowNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseWindowNameLink"))
        {
            var row = new global::MetaTransformScript.OverClauseWindowNameLink
            {
                Id = source.Id
            };
            typed.OverClauseWindowNameLinkList.Add(row);
            index179.Add(source.Id, row);
        }

        var index180 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParameterizedDataTypeReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterizedDataTypeReference"))
        {
            var row = new global::MetaTransformScript.ParameterizedDataTypeReference
            {
                Id = source.Id
            };
            typed.ParameterizedDataTypeReferenceList.Add(row);
            index180.Add(source.Id, row);
        }

        var index181 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParameterizedDataTypeReferenceParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterizedDataTypeReferenceParametersItem"))
        {
            var row = new global::MetaTransformScript.ParameterizedDataTypeReferenceParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.ParameterizedDataTypeReferenceParametersItemList.Add(row);
            index181.Add(source.Id, row);
        }

        var index182 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParameterlessCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterlessCall"))
        {
            var row = new global::MetaTransformScript.ParameterlessCall
            {
                Id = source.Id
            };
            row.ParameterlessCallType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ParameterlessCallType");
            typed.ParameterlessCallList.Add(row);
            index182.Add(source.Id, row);
        }

        var index183 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParenthesisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpression"))
        {
            var row = new global::MetaTransformScript.ParenthesisExpression
            {
                Id = source.Id
            };
            typed.ParenthesisExpressionList.Add(row);
            index183.Add(source.Id, row);
        }

        var index184 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParenthesisExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpressionExpressionLink"))
        {
            var row = new global::MetaTransformScript.ParenthesisExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.ParenthesisExpressionExpressionLinkList.Add(row);
            index184.Add(source.Id, row);
        }

        var index185 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParseCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCall"))
        {
            var row = new global::MetaTransformScript.ParseCall
            {
                Id = source.Id
            };
            typed.ParseCallList.Add(row);
            index185.Add(source.Id, row);
        }

        var index186 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParseCallCultureLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCallCultureLink"))
        {
            var row = new global::MetaTransformScript.ParseCallCultureLink
            {
                Id = source.Id
            };
            typed.ParseCallCultureLinkList.Add(row);
            index186.Add(source.Id, row);
        }

        var index187 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParseCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCallDataTypeLink"))
        {
            var row = new global::MetaTransformScript.ParseCallDataTypeLink
            {
                Id = source.Id
            };
            typed.ParseCallDataTypeLinkList.Add(row);
            index187.Add(source.Id, row);
        }

        var index188 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ParseCallStringValueLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCallStringValueLink"))
        {
            var row = new global::MetaTransformScript.ParseCallStringValueLink
            {
                Id = source.Id
            };
            typed.ParseCallStringValueLinkList.Add(row);
            index188.Add(source.Id, row);
        }

        var index189 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PivotedTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReference"))
        {
            var row = new global::MetaTransformScript.PivotedTableReference
            {
                Id = source.Id
            };
            typed.PivotedTableReferenceList.Add(row);
            index189.Add(source.Id, row);
        }

        var index190 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PivotedTableReferenceAggregateFunctionIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceAggregateFunctionIdentifierLink"))
        {
            var row = new global::MetaTransformScript.PivotedTableReferenceAggregateFunctionIdentifierLink
            {
                Id = source.Id
            };
            typed.PivotedTableReferenceAggregateFunctionIdentifierLinkList.Add(row);
            index190.Add(source.Id, row);
        }

        var index191 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PivotedTableReferenceInColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceInColumnsItem"))
        {
            var row = new global::MetaTransformScript.PivotedTableReferenceInColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.PivotedTableReferenceInColumnsItemList.Add(row);
            index191.Add(source.Id, row);
        }

        var index192 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PivotedTableReferencePivotColumnLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferencePivotColumnLink"))
        {
            var row = new global::MetaTransformScript.PivotedTableReferencePivotColumnLink
            {
                Id = source.Id
            };
            typed.PivotedTableReferencePivotColumnLinkList.Add(row);
            index192.Add(source.Id, row);
        }

        var index193 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PivotedTableReferenceTableReferenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceTableReferenceLink"))
        {
            var row = new global::MetaTransformScript.PivotedTableReferenceTableReferenceLink
            {
                Id = source.Id
            };
            typed.PivotedTableReferenceTableReferenceLinkList.Add(row);
            index193.Add(source.Id, row);
        }

        var index194 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PivotedTableReferenceValueColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceValueColumnsItem"))
        {
            var row = new global::MetaTransformScript.PivotedTableReferenceValueColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.PivotedTableReferenceValueColumnsItemList.Add(row);
            index194.Add(source.Id, row);
        }

        var index195 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PrimaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PrimaryExpression"))
        {
            var row = new global::MetaTransformScript.PrimaryExpression
            {
                Id = source.Id
            };
            typed.PrimaryExpressionList.Add(row);
            index195.Add(source.Id, row);
        }

        var index196 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.PrimaryExpressionCollationLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PrimaryExpressionCollationLink"))
        {
            var row = new global::MetaTransformScript.PrimaryExpressionCollationLink
            {
                Id = source.Id
            };
            typed.PrimaryExpressionCollationLinkList.Add(row);
            index196.Add(source.Id, row);
        }

        var index197 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QualifiedJoin>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoin"))
        {
            var row = new global::MetaTransformScript.QualifiedJoin
            {
                Id = source.Id
            };
            row.JoinHint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "JoinHint");
            row.QualifiedJoinType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "QualifiedJoinType");
            typed.QualifiedJoinList.Add(row);
            index197.Add(source.Id, row);
        }

        var index198 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QualifiedJoinSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoinSearchConditionLink"))
        {
            var row = new global::MetaTransformScript.QualifiedJoinSearchConditionLink
            {
                Id = source.Id
            };
            typed.QualifiedJoinSearchConditionLinkList.Add(row);
            index198.Add(source.Id, row);
        }

        var index199 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryDerivedTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTable"))
        {
            var row = new global::MetaTransformScript.QueryDerivedTable
            {
                Id = source.Id
            };
            typed.QueryDerivedTableList.Add(row);
            index199.Add(source.Id, row);
        }

        var index200 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryDerivedTableQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTableQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.QueryDerivedTableQueryExpressionLink
            {
                Id = source.Id
            };
            typed.QueryDerivedTableQueryExpressionLinkList.Add(row);
            index200.Add(source.Id, row);
        }

        var index201 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryExpression"))
        {
            var row = new global::MetaTransformScript.QueryExpression
            {
                Id = source.Id
            };
            typed.QueryExpressionList.Add(row);
            index201.Add(source.Id, row);
        }

        var index202 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryExpressionOffsetClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryExpressionOffsetClauseLink"))
        {
            var row = new global::MetaTransformScript.QueryExpressionOffsetClauseLink
            {
                Id = source.Id
            };
            typed.QueryExpressionOffsetClauseLinkList.Add(row);
            index202.Add(source.Id, row);
        }

        var index203 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryExpressionOrderByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryExpressionOrderByClauseLink"))
        {
            var row = new global::MetaTransformScript.QueryExpressionOrderByClauseLink
            {
                Id = source.Id
            };
            typed.QueryExpressionOrderByClauseLinkList.Add(row);
            index203.Add(source.Id, row);
        }

        var index204 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryParenthesisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpression"))
        {
            var row = new global::MetaTransformScript.QueryParenthesisExpression
            {
                Id = source.Id
            };
            typed.QueryParenthesisExpressionList.Add(row);
            index204.Add(source.Id, row);
        }

        var index205 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QueryParenthesisExpressionQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpressionQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.QueryParenthesisExpressionQueryExpressionLink
            {
                Id = source.Id
            };
            typed.QueryParenthesisExpressionQueryExpressionLinkList.Add(row);
            index205.Add(source.Id, row);
        }

        var index206 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecification"))
        {
            var row = new global::MetaTransformScript.QuerySpecification
            {
                Id = source.Id
            };
            row.UniqueRowFilter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UniqueRowFilter");
            typed.QuerySpecificationList.Add(row);
            index206.Add(source.Id, row);
        }

        var index207 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationFromClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationFromClauseLink"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationFromClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationFromClauseLinkList.Add(row);
            index207.Add(source.Id, row);
        }

        var index208 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationGroupByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationGroupByClauseLink"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationGroupByClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationGroupByClauseLinkList.Add(row);
            index208.Add(source.Id, row);
        }

        var index209 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationHavingClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationHavingClauseLink"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationHavingClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationHavingClauseLinkList.Add(row);
            index209.Add(source.Id, row);
        }

        var index210 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationSelectElementsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationSelectElementsItem"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationSelectElementsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.QuerySpecificationSelectElementsItemList.Add(row);
            index210.Add(source.Id, row);
        }

        var index211 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationTopRowFilterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationTopRowFilterLink"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationTopRowFilterLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationTopRowFilterLinkList.Add(row);
            index211.Add(source.Id, row);
        }

        var index212 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationWhereClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationWhereClauseLink"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationWhereClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationWhereClauseLinkList.Add(row);
            index212.Add(source.Id, row);
        }

        var index213 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.QuerySpecificationWindowClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationWindowClauseLink"))
        {
            var row = new global::MetaTransformScript.QuerySpecificationWindowClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationWindowClauseLinkList.Add(row);
            index213.Add(source.Id, row);
        }

        var index214 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RealLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RealLiteral"))
        {
            var row = new global::MetaTransformScript.RealLiteral
            {
                Id = source.Id
            };
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.RealLiteralList.Add(row);
            index214.Add(source.Id, row);
        }

        var index215 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RightFunctionCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RightFunctionCall"))
        {
            var row = new global::MetaTransformScript.RightFunctionCall
            {
                Id = source.Id
            };
            typed.RightFunctionCallList.Add(row);
            index215.Add(source.Id, row);
        }

        var index216 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RightFunctionCallParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RightFunctionCallParametersItem"))
        {
            var row = new global::MetaTransformScript.RightFunctionCallParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.RightFunctionCallParametersItemList.Add(row);
            index216.Add(source.Id, row);
        }

        var index217 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RollupGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RollupGroupingSpecification"))
        {
            var row = new global::MetaTransformScript.RollupGroupingSpecification
            {
                Id = source.Id
            };
            typed.RollupGroupingSpecificationList.Add(row);
            index217.Add(source.Id, row);
        }

        var index218 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RollupGroupingSpecificationArgumentsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RollupGroupingSpecificationArgumentsItem"))
        {
            var row = new global::MetaTransformScript.RollupGroupingSpecificationArgumentsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.RollupGroupingSpecificationArgumentsItemList.Add(row);
            index218.Add(source.Id, row);
        }

        var index219 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RowValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowValue"))
        {
            var row = new global::MetaTransformScript.RowValue
            {
                Id = source.Id
            };
            typed.RowValueList.Add(row);
            index219.Add(source.Id, row);
        }

        var index220 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.RowValueColumnValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowValueColumnValuesItem"))
        {
            var row = new global::MetaTransformScript.RowValueColumnValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.RowValueColumnValuesItemList.Add(row);
            index220.Add(source.Id, row);
        }

        var index221 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScalarExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarExpression"))
        {
            var row = new global::MetaTransformScript.ScalarExpression
            {
                Id = source.Id
            };
            typed.ScalarExpressionList.Add(row);
            index221.Add(source.Id, row);
        }

        var index222 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScalarSubquery>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubquery"))
        {
            var row = new global::MetaTransformScript.ScalarSubquery
            {
                Id = source.Id
            };
            typed.ScalarSubqueryList.Add(row);
            index222.Add(source.Id, row);
        }

        var index223 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScalarSubqueryQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubqueryQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.ScalarSubqueryQueryExpressionLink
            {
                Id = source.Id
            };
            typed.ScalarSubqueryQueryExpressionLinkList.Add(row);
            index223.Add(source.Id, row);
        }

        var index224 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SchemaObjectFunctionTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectFunctionTableReference"))
        {
            var row = new global::MetaTransformScript.SchemaObjectFunctionTableReference
            {
                Id = source.Id
            };
            typed.SchemaObjectFunctionTableReferenceList.Add(row);
            index224.Add(source.Id, row);
        }

        var index225 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SchemaObjectFunctionTableReferenceParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectFunctionTableReferenceParametersItem"))
        {
            var row = new global::MetaTransformScript.SchemaObjectFunctionTableReferenceParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SchemaObjectFunctionTableReferenceParametersItemList.Add(row);
            index225.Add(source.Id, row);
        }

        var index226 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SchemaObjectFunctionTableReferenceSchemaObjectLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectFunctionTableReferenceSchemaObjectLink"))
        {
            var row = new global::MetaTransformScript.SchemaObjectFunctionTableReferenceSchemaObjectLink
            {
                Id = source.Id
            };
            typed.SchemaObjectFunctionTableReferenceSchemaObjectLinkList.Add(row);
            index226.Add(source.Id, row);
        }

        var index227 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SchemaObjectName>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectName"))
        {
            var row = new global::MetaTransformScript.SchemaObjectName
            {
                Id = source.Id
            };
            typed.SchemaObjectNameList.Add(row);
            index227.Add(source.Id, row);
        }

        var index228 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SchemaObjectNameBaseIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectNameBaseIdentifierLink"))
        {
            var row = new global::MetaTransformScript.SchemaObjectNameBaseIdentifierLink
            {
                Id = source.Id
            };
            typed.SchemaObjectNameBaseIdentifierLinkList.Add(row);
            index228.Add(source.Id, row);
        }

        var index229 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SchemaObjectNameSchemaIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectNameSchemaIdentifierLink"))
        {
            var row = new global::MetaTransformScript.SchemaObjectNameSchemaIdentifierLink
            {
                Id = source.Id
            };
            typed.SchemaObjectNameSchemaIdentifierLinkList.Add(row);
            index229.Add(source.Id, row);
        }

        var index230 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScriptObjectScalarFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectScalarFunction"))
        {
            var row = new global::MetaTransformScript.ScriptObjectScalarFunction
            {
                Id = source.Id
            };
            typed.ScriptObjectScalarFunctionList.Add(row);
            index230.Add(source.Id, row);
        }

        var index231 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScriptObjectStoredProcedure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectStoredProcedure"))
        {
            var row = new global::MetaTransformScript.ScriptObjectStoredProcedure
            {
                Id = source.Id
            };
            row.DefinitionSql = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DefinitionSql");
            typed.ScriptObjectStoredProcedureList.Add(row);
            index231.Add(source.Id, row);
        }

        var index232 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScriptObjectTVF>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectTVF"))
        {
            var row = new global::MetaTransformScript.ScriptObjectTVF
            {
                Id = source.Id
            };
            typed.ScriptObjectTVFList.Add(row);
            index232.Add(source.Id, row);
        }

        var index233 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ScriptObjectView>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectView"))
        {
            var row = new global::MetaTransformScript.ScriptObjectView
            {
                Id = source.Id
            };
            row.TargetSqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetSqlIdentifier");
            typed.ScriptObjectViewList.Add(row);
            index233.Add(source.Id, row);
        }

        var index234 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SearchedCaseExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpression"))
        {
            var row = new global::MetaTransformScript.SearchedCaseExpression
            {
                Id = source.Id
            };
            typed.SearchedCaseExpressionList.Add(row);
            index234.Add(source.Id, row);
        }

        var index235 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SearchedCaseExpressionWhenClausesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpressionWhenClausesItem"))
        {
            var row = new global::MetaTransformScript.SearchedCaseExpressionWhenClausesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SearchedCaseExpressionWhenClausesItemList.Add(row);
            index235.Add(source.Id, row);
        }

        var index236 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SearchedWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClause"))
        {
            var row = new global::MetaTransformScript.SearchedWhenClause
            {
                Id = source.Id
            };
            typed.SearchedWhenClauseList.Add(row);
            index236.Add(source.Id, row);
        }

        var index237 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SearchedWhenClauseWhenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClauseWhenExpressionLink"))
        {
            var row = new global::MetaTransformScript.SearchedWhenClauseWhenExpressionLink
            {
                Id = source.Id
            };
            typed.SearchedWhenClauseWhenExpressionLinkList.Add(row);
            index237.Add(source.Id, row);
        }

        var index238 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectElement"))
        {
            var row = new global::MetaTransformScript.SelectElement
            {
                Id = source.Id
            };
            typed.SelectElementList.Add(row);
            index238.Add(source.Id, row);
        }

        var index239 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectScalarExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpression"))
        {
            var row = new global::MetaTransformScript.SelectScalarExpression
            {
                Id = source.Id
            };
            typed.SelectScalarExpressionList.Add(row);
            index239.Add(source.Id, row);
        }

        var index240 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectScalarExpressionColumnNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionColumnNameLink"))
        {
            var row = new global::MetaTransformScript.SelectScalarExpressionColumnNameLink
            {
                Id = source.Id
            };
            typed.SelectScalarExpressionColumnNameLinkList.Add(row);
            index240.Add(source.Id, row);
        }

        var index241 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectScalarExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionExpressionLink"))
        {
            var row = new global::MetaTransformScript.SelectScalarExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.SelectScalarExpressionExpressionLinkList.Add(row);
            index241.Add(source.Id, row);
        }

        var index242 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectStarExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStarExpression"))
        {
            var row = new global::MetaTransformScript.SelectStarExpression
            {
                Id = source.Id
            };
            typed.SelectStarExpressionList.Add(row);
            index242.Add(source.Id, row);
        }

        var index243 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectStarExpressionQualifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStarExpressionQualifierLink"))
        {
            var row = new global::MetaTransformScript.SelectStarExpressionQualifierLink
            {
                Id = source.Id
            };
            typed.SelectStarExpressionQualifierLinkList.Add(row);
            index243.Add(source.Id, row);
        }

        var index244 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatement"))
        {
            var row = new global::MetaTransformScript.SelectStatement
            {
                Id = source.Id
            };
            typed.SelectStatementList.Add(row);
            index244.Add(source.Id, row);
        }

        var index245 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SelectStatementQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatementQueryExpressionLink"))
        {
            var row = new global::MetaTransformScript.SelectStatementQueryExpressionLink
            {
                Id = source.Id
            };
            typed.SelectStatementQueryExpressionLinkList.Add(row);
            index245.Add(source.Id, row);
        }

        var index246 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SetAssignment>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetAssignment"))
        {
            var row = new global::MetaTransformScript.SetAssignment
            {
                Id = source.Id
            };
            typed.SetAssignmentList.Add(row);
            index246.Add(source.Id, row);
        }

        var index247 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SetAssignmentTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetAssignmentTargetLink"))
        {
            var row = new global::MetaTransformScript.SetAssignmentTargetLink
            {
                Id = source.Id
            };
            typed.SetAssignmentTargetLinkList.Add(row);
            index247.Add(source.Id, row);
        }

        var index248 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SetAssignmentValueLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetAssignmentValueLink"))
        {
            var row = new global::MetaTransformScript.SetAssignmentValueLink
            {
                Id = source.Id
            };
            typed.SetAssignmentValueLinkList.Add(row);
            index248.Add(source.Id, row);
        }

        var index249 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SetClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetClause"))
        {
            var row = new global::MetaTransformScript.SetClause
            {
                Id = source.Id
            };
            typed.SetClauseList.Add(row);
            index249.Add(source.Id, row);
        }

        var index250 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SetClauseAssignmentsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetClauseAssignmentsItem"))
        {
            var row = new global::MetaTransformScript.SetClauseAssignmentsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SetClauseAssignmentsItemList.Add(row);
            index250.Add(source.Id, row);
        }

        var index251 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SimpleCaseExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleCaseExpression"))
        {
            var row = new global::MetaTransformScript.SimpleCaseExpression
            {
                Id = source.Id
            };
            typed.SimpleCaseExpressionList.Add(row);
            index251.Add(source.Id, row);
        }

        var index252 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SimpleCaseExpressionInputExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleCaseExpressionInputExpressionLink"))
        {
            var row = new global::MetaTransformScript.SimpleCaseExpressionInputExpressionLink
            {
                Id = source.Id
            };
            typed.SimpleCaseExpressionInputExpressionLinkList.Add(row);
            index252.Add(source.Id, row);
        }

        var index253 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SimpleCaseExpressionWhenClausesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleCaseExpressionWhenClausesItem"))
        {
            var row = new global::MetaTransformScript.SimpleCaseExpressionWhenClausesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SimpleCaseExpressionWhenClausesItemList.Add(row);
            index253.Add(source.Id, row);
        }

        var index254 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SimpleWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleWhenClause"))
        {
            var row = new global::MetaTransformScript.SimpleWhenClause
            {
                Id = source.Id
            };
            typed.SimpleWhenClauseList.Add(row);
            index254.Add(source.Id, row);
        }

        var index255 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SimpleWhenClauseWhenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleWhenClauseWhenExpressionLink"))
        {
            var row = new global::MetaTransformScript.SimpleWhenClauseWhenExpressionLink
            {
                Id = source.Id
            };
            typed.SimpleWhenClauseWhenExpressionLinkList.Add(row);
            index255.Add(source.Id, row);
        }

        var index256 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SqlDataTypeReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlDataTypeReference"))
        {
            var row = new global::MetaTransformScript.SqlDataTypeReference
            {
                Id = source.Id
            };
            row.SqlDataTypeOption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SqlDataTypeOption");
            typed.SqlDataTypeReferenceList.Add(row);
            index256.Add(source.Id, row);
        }

        var index257 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SqlHint>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlHint"))
        {
            var row = new global::MetaTransformScript.SqlHint
            {
                Id = source.Id
            };
            row.ArgumentStyle = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ArgumentStyle");
            typed.SqlHintList.Add(row);
            index257.Add(source.Id, row);
        }

        var index258 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SqlHintArgumentsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlHintArgumentsItem"))
        {
            var row = new global::MetaTransformScript.SqlHintArgumentsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SqlHintArgumentsItemList.Add(row);
            index258.Add(source.Id, row);
        }

        var index259 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SqlHintKeywordsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlHintKeywordsItem"))
        {
            var row = new global::MetaTransformScript.SqlHintKeywordsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SqlHintKeywordsItemList.Add(row);
            index259.Add(source.Id, row);
        }

        var index260 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StatementWithCtesAndXmlNamespaces>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtesAndXmlNamespaces"))
        {
            var row = new global::MetaTransformScript.StatementWithCtesAndXmlNamespaces
            {
                Id = source.Id
            };
            typed.StatementWithCtesAndXmlNamespacesList.Add(row);
            index260.Add(source.Id, row);
        }

        var index261 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink"))
        {
            var row = new global::MetaTransformScript.StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink
            {
                Id = source.Id
            };
            typed.StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLinkList.Add(row);
            index261.Add(source.Id, row);
        }

        var index262 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StoredProcedureContract>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureContract"))
        {
            var row = new global::MetaTransformScript.StoredProcedureContract
            {
                Id = source.Id
            };
            row.Notes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Notes");
            typed.StoredProcedureContractList.Add(row);
            index262.Add(source.Id, row);
        }

        var index263 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StoredProcedureContractOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureContractOperation"))
        {
            var row = new global::MetaTransformScript.StoredProcedureContractOperation
            {
                Id = source.Id
            };
            row.AccessRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AccessRole");
            row.Notes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Notes");
            row.OperationKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "OperationKind");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            row.SqlIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "SqlIdentifier");
            typed.StoredProcedureContractOperationList.Add(row);
            index263.Add(source.Id, row);
        }

        var index264 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StoredProcedureResultColumnItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureResultColumnItem"))
        {
            var row = new global::MetaTransformScript.StoredProcedureResultColumnItem
            {
                Id = source.Id
            };
            row.IsNullable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsNullable");
            row.MetaDataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "MetaDataTypeId");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.StoredProcedureResultColumnItemList.Add(row);
            index264.Add(source.Id, row);
        }

        var index265 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StoredProcedureResultRowsetItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureResultRowsetItem"))
        {
            var row = new global::MetaTransformScript.StoredProcedureResultRowsetItem
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.StoredProcedureResultRowsetItemList.Add(row);
            index265.Add(source.Id, row);
        }

        var index266 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.StringLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StringLiteral"))
        {
            var row = new global::MetaTransformScript.StringLiteral
            {
                Id = source.Id
            };
            row.IsLargeObject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsLargeObject");
            row.IsNational = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsNational");
            row.LiteralType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LiteralType");
            typed.StringLiteralList.Add(row);
            index266.Add(source.Id, row);
        }

        var index267 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SubqueryComparisonPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SubqueryComparisonPredicate"))
        {
            var row = new global::MetaTransformScript.SubqueryComparisonPredicate
            {
                Id = source.Id
            };
            row.ComparisonType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ComparisonType");
            row.SubqueryComparisonPredicateType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SubqueryComparisonPredicateType");
            typed.SubqueryComparisonPredicateList.Add(row);
            index267.Add(source.Id, row);
        }

        var index268 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SubqueryComparisonPredicateExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SubqueryComparisonPredicateExpressionLink"))
        {
            var row = new global::MetaTransformScript.SubqueryComparisonPredicateExpressionLink
            {
                Id = source.Id
            };
            typed.SubqueryComparisonPredicateExpressionLinkList.Add(row);
            index268.Add(source.Id, row);
        }

        var index269 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.SubqueryComparisonPredicateSubqueryLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SubqueryComparisonPredicateSubqueryLink"))
        {
            var row = new global::MetaTransformScript.SubqueryComparisonPredicateSubqueryLink
            {
                Id = source.Id
            };
            typed.SubqueryComparisonPredicateSubqueryLinkList.Add(row);
            index269.Add(source.Id, row);
        }

        var index270 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReference"))
        {
            var row = new global::MetaTransformScript.TableReference
            {
                Id = source.Id
            };
            typed.TableReferenceList.Add(row);
            index270.Add(source.Id, row);
        }

        var index271 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableReferenceWithAlias>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAlias"))
        {
            var row = new global::MetaTransformScript.TableReferenceWithAlias
            {
                Id = source.Id
            };
            row.ForPath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ForPath");
            typed.TableReferenceWithAliasList.Add(row);
            index271.Add(source.Id, row);
        }

        var index272 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableReferenceWithAliasAliasLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAliasLink"))
        {
            var row = new global::MetaTransformScript.TableReferenceWithAliasAliasLink
            {
                Id = source.Id
            };
            typed.TableReferenceWithAliasAliasLinkList.Add(row);
            index272.Add(source.Id, row);
        }

        var index273 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableReferenceWithAliasAndColumns>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumns"))
        {
            var row = new global::MetaTransformScript.TableReferenceWithAliasAndColumns
            {
                Id = source.Id
            };
            typed.TableReferenceWithAliasAndColumnsList.Add(row);
            index273.Add(source.Id, row);
        }

        var index274 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableReferenceWithAliasAndColumnsColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumnsColumnsItem"))
        {
            var row = new global::MetaTransformScript.TableReferenceWithAliasAndColumnsColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.TableReferenceWithAliasAndColumnsColumnsItemList.Add(row);
            index274.Add(source.Id, row);
        }

        var index275 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableReferenceWithAliasTableHintsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasTableHintsItem"))
        {
            var row = new global::MetaTransformScript.TableReferenceWithAliasTableHintsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.TableReferenceWithAliasTableHintsItemList.Add(row);
            index275.Add(source.Id, row);
        }

        var index276 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableSampleClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSampleClause"))
        {
            var row = new global::MetaTransformScript.TableSampleClause
            {
                Id = source.Id
            };
            row.System = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "System");
            row.TableSampleClauseOption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TableSampleClauseOption");
            typed.TableSampleClauseList.Add(row);
            index276.Add(source.Id, row);
        }

        var index277 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableSampleClauseRepeatSeedLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSampleClauseRepeatSeedLink"))
        {
            var row = new global::MetaTransformScript.TableSampleClauseRepeatSeedLink
            {
                Id = source.Id
            };
            typed.TableSampleClauseRepeatSeedLinkList.Add(row);
            index277.Add(source.Id, row);
        }

        var index278 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TableSampleClauseSampleNumberLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSampleClauseSampleNumberLink"))
        {
            var row = new global::MetaTransformScript.TableSampleClauseSampleNumberLink
            {
                Id = source.Id
            };
            typed.TableSampleClauseSampleNumberLinkList.Add(row);
            index278.Add(source.Id, row);
        }

        var index279 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TopRowFilter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TopRowFilter"))
        {
            var row = new global::MetaTransformScript.TopRowFilter
            {
                Id = source.Id
            };
            row.Percent = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Percent");
            row.WithApproximate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WithApproximate");
            row.WithTies = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WithTies");
            typed.TopRowFilterList.Add(row);
            index279.Add(source.Id, row);
        }

        var index280 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TopRowFilterExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TopRowFilterExpressionLink"))
        {
            var row = new global::MetaTransformScript.TopRowFilterExpressionLink
            {
                Id = source.Id
            };
            typed.TopRowFilterExpressionLinkList.Add(row);
            index280.Add(source.Id, row);
        }

        var index281 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TransformScript>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScript"))
        {
            var row = new global::MetaTransformScript.TransformScript
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.SourcePath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourcePath");
            typed.TransformScriptList.Add(row);
            index281.Add(source.Id, row);
        }

        var index282 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TransformScriptFunctionParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptFunctionParametersItem"))
        {
            var row = new global::MetaTransformScript.TransformScriptFunctionParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.TransformScriptFunctionParametersItemList.Add(row);
            index282.Add(source.Id, row);
        }

        var index283 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TransformScriptObjectIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptObjectIdentifierLink"))
        {
            var row = new global::MetaTransformScript.TransformScriptObjectIdentifierLink
            {
                Id = source.Id
            };
            typed.TransformScriptObjectIdentifierLinkList.Add(row);
            index283.Add(source.Id, row);
        }

        var index284 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TransformScriptSchemaIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptSchemaIdentifierLink"))
        {
            var row = new global::MetaTransformScript.TransformScriptSchemaIdentifierLink
            {
                Id = source.Id
            };
            typed.TransformScriptSchemaIdentifierLinkList.Add(row);
            index284.Add(source.Id, row);
        }

        var index285 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TransformScriptStatementLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptStatementLink"))
        {
            var row = new global::MetaTransformScript.TransformScriptStatementLink
            {
                Id = source.Id
            };
            typed.TransformScriptStatementLinkList.Add(row);
            index285.Add(source.Id, row);
        }

        var index286 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TransformScriptViewColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptViewColumnsItem"))
        {
            var row = new global::MetaTransformScript.TransformScriptViewColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.TransformScriptViewColumnsItemList.Add(row);
            index286.Add(source.Id, row);
        }

        var index287 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TruncateStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TruncateStatement"))
        {
            var row = new global::MetaTransformScript.TruncateStatement
            {
                Id = source.Id
            };
            typed.TruncateStatementList.Add(row);
            index287.Add(source.Id, row);
        }

        var index288 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TruncateStatementTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TruncateStatementTargetLink"))
        {
            var row = new global::MetaTransformScript.TruncateStatementTargetLink
            {
                Id = source.Id
            };
            typed.TruncateStatementTargetLinkList.Add(row);
            index288.Add(source.Id, row);
        }

        var index289 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryCastCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryCastCall"))
        {
            var row = new global::MetaTransformScript.TryCastCall
            {
                Id = source.Id
            };
            typed.TryCastCallList.Add(row);
            index289.Add(source.Id, row);
        }

        var index290 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryCastCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryCastCallDataTypeLink"))
        {
            var row = new global::MetaTransformScript.TryCastCallDataTypeLink
            {
                Id = source.Id
            };
            typed.TryCastCallDataTypeLinkList.Add(row);
            index290.Add(source.Id, row);
        }

        var index291 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryCastCallParameterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryCastCallParameterLink"))
        {
            var row = new global::MetaTransformScript.TryCastCallParameterLink
            {
                Id = source.Id
            };
            typed.TryCastCallParameterLinkList.Add(row);
            index291.Add(source.Id, row);
        }

        var index292 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryConvertCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCall"))
        {
            var row = new global::MetaTransformScript.TryConvertCall
            {
                Id = source.Id
            };
            typed.TryConvertCallList.Add(row);
            index292.Add(source.Id, row);
        }

        var index293 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryConvertCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallDataTypeLink"))
        {
            var row = new global::MetaTransformScript.TryConvertCallDataTypeLink
            {
                Id = source.Id
            };
            typed.TryConvertCallDataTypeLinkList.Add(row);
            index293.Add(source.Id, row);
        }

        var index294 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryConvertCallParameterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallParameterLink"))
        {
            var row = new global::MetaTransformScript.TryConvertCallParameterLink
            {
                Id = source.Id
            };
            typed.TryConvertCallParameterLinkList.Add(row);
            index294.Add(source.Id, row);
        }

        var index295 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryConvertCallStyleLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallStyleLink"))
        {
            var row = new global::MetaTransformScript.TryConvertCallStyleLink
            {
                Id = source.Id
            };
            typed.TryConvertCallStyleLinkList.Add(row);
            index295.Add(source.Id, row);
        }

        var index296 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryParseCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCall"))
        {
            var row = new global::MetaTransformScript.TryParseCall
            {
                Id = source.Id
            };
            typed.TryParseCallList.Add(row);
            index296.Add(source.Id, row);
        }

        var index297 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryParseCallCultureLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCallCultureLink"))
        {
            var row = new global::MetaTransformScript.TryParseCallCultureLink
            {
                Id = source.Id
            };
            typed.TryParseCallCultureLinkList.Add(row);
            index297.Add(source.Id, row);
        }

        var index298 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryParseCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCallDataTypeLink"))
        {
            var row = new global::MetaTransformScript.TryParseCallDataTypeLink
            {
                Id = source.Id
            };
            typed.TryParseCallDataTypeLinkList.Add(row);
            index298.Add(source.Id, row);
        }

        var index299 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TryParseCallStringValueLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCallStringValueLink"))
        {
            var row = new global::MetaTransformScript.TryParseCallStringValueLink
            {
                Id = source.Id
            };
            typed.TryParseCallStringValueLinkList.Add(row);
            index299.Add(source.Id, row);
        }

        var index300 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.TSqlStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TSqlStatement"))
        {
            var row = new global::MetaTransformScript.TSqlStatement
            {
                Id = source.Id
            };
            typed.TSqlStatementList.Add(row);
            index300.Add(source.Id, row);
        }

        var index301 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryExpression"))
        {
            var row = new global::MetaTransformScript.UnaryExpression
            {
                Id = source.Id
            };
            row.UnaryExpressionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UnaryExpressionType");
            typed.UnaryExpressionList.Add(row);
            index301.Add(source.Id, row);
        }

        var index302 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnaryExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryExpressionExpressionLink"))
        {
            var row = new global::MetaTransformScript.UnaryExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.UnaryExpressionExpressionLinkList.Add(row);
            index302.Add(source.Id, row);
        }

        var index303 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnpivotedTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReference"))
        {
            var row = new global::MetaTransformScript.UnpivotedTableReference
            {
                Id = source.Id
            };
            typed.UnpivotedTableReferenceList.Add(row);
            index303.Add(source.Id, row);
        }

        var index304 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnpivotedTableReferenceInColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferenceInColumnsItem"))
        {
            var row = new global::MetaTransformScript.UnpivotedTableReferenceInColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.UnpivotedTableReferenceInColumnsItemList.Add(row);
            index304.Add(source.Id, row);
        }

        var index305 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnpivotedTableReferencePivotColumnLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferencePivotColumnLink"))
        {
            var row = new global::MetaTransformScript.UnpivotedTableReferencePivotColumnLink
            {
                Id = source.Id
            };
            typed.UnpivotedTableReferencePivotColumnLinkList.Add(row);
            index305.Add(source.Id, row);
        }

        var index306 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnpivotedTableReferenceTableReferenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferenceTableReferenceLink"))
        {
            var row = new global::MetaTransformScript.UnpivotedTableReferenceTableReferenceLink
            {
                Id = source.Id
            };
            typed.UnpivotedTableReferenceTableReferenceLinkList.Add(row);
            index306.Add(source.Id, row);
        }

        var index307 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnpivotedTableReferenceValueColumnLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferenceValueColumnLink"))
        {
            var row = new global::MetaTransformScript.UnpivotedTableReferenceValueColumnLink
            {
                Id = source.Id
            };
            typed.UnpivotedTableReferenceValueColumnLinkList.Add(row);
            index307.Add(source.Id, row);
        }

        var index308 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UnqualifiedJoin>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnqualifiedJoin"))
        {
            var row = new global::MetaTransformScript.UnqualifiedJoin
            {
                Id = source.Id
            };
            row.UnqualifiedJoinType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UnqualifiedJoinType");
            typed.UnqualifiedJoinList.Add(row);
            index308.Add(source.Id, row);
        }

        var index309 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UpdateStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatement"))
        {
            var row = new global::MetaTransformScript.UpdateStatement
            {
                Id = source.Id
            };
            typed.UpdateStatementList.Add(row);
            index309.Add(source.Id, row);
        }

        var index310 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UpdateStatementFromClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementFromClauseLink"))
        {
            var row = new global::MetaTransformScript.UpdateStatementFromClauseLink
            {
                Id = source.Id
            };
            typed.UpdateStatementFromClauseLinkList.Add(row);
            index310.Add(source.Id, row);
        }

        var index311 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UpdateStatementSetClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementSetClauseLink"))
        {
            var row = new global::MetaTransformScript.UpdateStatementSetClauseLink
            {
                Id = source.Id
            };
            typed.UpdateStatementSetClauseLinkList.Add(row);
            index311.Add(source.Id, row);
        }

        var index312 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UpdateStatementTargetAliasLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementTargetAliasLink"))
        {
            var row = new global::MetaTransformScript.UpdateStatementTargetAliasLink
            {
                Id = source.Id
            };
            typed.UpdateStatementTargetAliasLinkList.Add(row);
            index312.Add(source.Id, row);
        }

        var index313 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UpdateStatementTargetLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementTargetLink"))
        {
            var row = new global::MetaTransformScript.UpdateStatementTargetLink
            {
                Id = source.Id
            };
            typed.UpdateStatementTargetLinkList.Add(row);
            index313.Add(source.Id, row);
        }

        var index314 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.UpdateStatementWhereClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementWhereClauseLink"))
        {
            var row = new global::MetaTransformScript.UpdateStatementWhereClauseLink
            {
                Id = source.Id
            };
            typed.UpdateStatementWhereClauseLinkList.Add(row);
            index314.Add(source.Id, row);
        }

        var index315 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.ValueExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueExpression"))
        {
            var row = new global::MetaTransformScript.ValueExpression
            {
                Id = source.Id
            };
            typed.ValueExpressionList.Add(row);
            index315.Add(source.Id, row);
        }

        var index316 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClause"))
        {
            var row = new global::MetaTransformScript.WhenClause
            {
                Id = source.Id
            };
            typed.WhenClauseList.Add(row);
            index316.Add(source.Id, row);
        }

        var index317 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WhenClauseThenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClauseThenExpressionLink"))
        {
            var row = new global::MetaTransformScript.WhenClauseThenExpressionLink
            {
                Id = source.Id
            };
            typed.WhenClauseThenExpressionLinkList.Add(row);
            index317.Add(source.Id, row);
        }

        var index318 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WhereClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhereClause"))
        {
            var row = new global::MetaTransformScript.WhereClause
            {
                Id = source.Id
            };
            typed.WhereClauseList.Add(row);
            index318.Add(source.Id, row);
        }

        var index319 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WhereClauseSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhereClauseSearchConditionLink"))
        {
            var row = new global::MetaTransformScript.WhereClauseSearchConditionLink
            {
                Id = source.Id
            };
            typed.WhereClauseSearchConditionLinkList.Add(row);
            index319.Add(source.Id, row);
        }

        var index320 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowClause"))
        {
            var row = new global::MetaTransformScript.WindowClause
            {
                Id = source.Id
            };
            typed.WindowClauseList.Add(row);
            index320.Add(source.Id, row);
        }

        var index321 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowClauseWindowDefinitionItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowClauseWindowDefinitionItem"))
        {
            var row = new global::MetaTransformScript.WindowClauseWindowDefinitionItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.WindowClauseWindowDefinitionItemList.Add(row);
            index321.Add(source.Id, row);
        }

        var index322 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinition"))
        {
            var row = new global::MetaTransformScript.WindowDefinition
            {
                Id = source.Id
            };
            typed.WindowDefinitionList.Add(row);
            index322.Add(source.Id, row);
        }

        var index323 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDefinitionOrderByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionOrderByClauseLink"))
        {
            var row = new global::MetaTransformScript.WindowDefinitionOrderByClauseLink
            {
                Id = source.Id
            };
            typed.WindowDefinitionOrderByClauseLinkList.Add(row);
            index323.Add(source.Id, row);
        }

        var index324 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDefinitionPartitionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionPartitionsItem"))
        {
            var row = new global::MetaTransformScript.WindowDefinitionPartitionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.WindowDefinitionPartitionsItemList.Add(row);
            index324.Add(source.Id, row);
        }

        var index325 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDefinitionRefWindowNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionRefWindowNameLink"))
        {
            var row = new global::MetaTransformScript.WindowDefinitionRefWindowNameLink
            {
                Id = source.Id
            };
            typed.WindowDefinitionRefWindowNameLinkList.Add(row);
            index325.Add(source.Id, row);
        }

        var index326 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDefinitionWindowFrameClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionWindowFrameClauseLink"))
        {
            var row = new global::MetaTransformScript.WindowDefinitionWindowFrameClauseLink
            {
                Id = source.Id
            };
            typed.WindowDefinitionWindowFrameClauseLinkList.Add(row);
            index326.Add(source.Id, row);
        }

        var index327 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDefinitionWindowNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionWindowNameLink"))
        {
            var row = new global::MetaTransformScript.WindowDefinitionWindowNameLink
            {
                Id = source.Id
            };
            typed.WindowDefinitionWindowNameLinkList.Add(row);
            index327.Add(source.Id, row);
        }

        var index328 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDelimiter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDelimiter"))
        {
            var row = new global::MetaTransformScript.WindowDelimiter
            {
                Id = source.Id
            };
            row.WindowDelimiterType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WindowDelimiterType");
            typed.WindowDelimiterList.Add(row);
            index328.Add(source.Id, row);
        }

        var index329 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowDelimiterOffsetValueLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDelimiterOffsetValueLink"))
        {
            var row = new global::MetaTransformScript.WindowDelimiterOffsetValueLink
            {
                Id = source.Id
            };
            typed.WindowDelimiterOffsetValueLinkList.Add(row);
            index329.Add(source.Id, row);
        }

        var index330 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowFrameClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowFrameClause"))
        {
            var row = new global::MetaTransformScript.WindowFrameClause
            {
                Id = source.Id
            };
            row.WindowFrameType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "WindowFrameType");
            typed.WindowFrameClauseList.Add(row);
            index330.Add(source.Id, row);
        }

        var index331 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowFrameClauseBottomLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowFrameClauseBottomLink"))
        {
            var row = new global::MetaTransformScript.WindowFrameClauseBottomLink
            {
                Id = source.Id
            };
            typed.WindowFrameClauseBottomLinkList.Add(row);
            index331.Add(source.Id, row);
        }

        var index332 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WindowFrameClauseTopLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowFrameClauseTopLink"))
        {
            var row = new global::MetaTransformScript.WindowFrameClauseTopLink
            {
                Id = source.Id
            };
            typed.WindowFrameClauseTopLinkList.Add(row);
            index332.Add(source.Id, row);
        }

        var index333 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WithCtesAndXmlNamespaces>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesAndXmlNamespaces"))
        {
            var row = new global::MetaTransformScript.WithCtesAndXmlNamespaces
            {
                Id = source.Id
            };
            typed.WithCtesAndXmlNamespacesList.Add(row);
            index333.Add(source.Id, row);
        }

        var index334 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WithCtesAndXmlNamespacesCommonTableExpressionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesAndXmlNamespacesCommonTableExpressionsItem"))
        {
            var row = new global::MetaTransformScript.WithCtesAndXmlNamespacesCommonTableExpressionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.WithCtesAndXmlNamespacesCommonTableExpressionsItemList.Add(row);
            index334.Add(source.Id, row);
        }

        var index335 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.WithCtesAndXmlNamespacesXmlNamespacesLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesAndXmlNamespacesXmlNamespacesLink"))
        {
            var row = new global::MetaTransformScript.WithCtesAndXmlNamespacesXmlNamespacesLink
            {
                Id = source.Id
            };
            typed.WithCtesAndXmlNamespacesXmlNamespacesLinkList.Add(row);
            index335.Add(source.Id, row);
        }

        var index336 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespaces>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespaces"))
        {
            var row = new global::MetaTransformScript.XmlNamespaces
            {
                Id = source.Id
            };
            typed.XmlNamespacesList.Add(row);
            index336.Add(source.Id, row);
        }

        var index337 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespacesAliasElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesAliasElement"))
        {
            var row = new global::MetaTransformScript.XmlNamespacesAliasElement
            {
                Id = source.Id
            };
            typed.XmlNamespacesAliasElementList.Add(row);
            index337.Add(source.Id, row);
        }

        var index338 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespacesAliasElementIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesAliasElementIdentifierLink"))
        {
            var row = new global::MetaTransformScript.XmlNamespacesAliasElementIdentifierLink
            {
                Id = source.Id
            };
            typed.XmlNamespacesAliasElementIdentifierLinkList.Add(row);
            index338.Add(source.Id, row);
        }

        var index339 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespacesDefaultElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesDefaultElement"))
        {
            var row = new global::MetaTransformScript.XmlNamespacesDefaultElement
            {
                Id = source.Id
            };
            typed.XmlNamespacesDefaultElementList.Add(row);
            index339.Add(source.Id, row);
        }

        var index340 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespacesElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesElement"))
        {
            var row = new global::MetaTransformScript.XmlNamespacesElement
            {
                Id = source.Id
            };
            typed.XmlNamespacesElementList.Add(row);
            index340.Add(source.Id, row);
        }

        var index341 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespacesElementStringLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesElementStringLink"))
        {
            var row = new global::MetaTransformScript.XmlNamespacesElementStringLink
            {
                Id = source.Id
            };
            typed.XmlNamespacesElementStringLinkList.Add(row);
            index341.Add(source.Id, row);
        }

        var index342 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNamespacesXmlNamespacesElementsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesXmlNamespacesElementsItem"))
        {
            var row = new global::MetaTransformScript.XmlNamespacesXmlNamespacesElementsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.XmlNamespacesXmlNamespacesElementsItemList.Add(row);
            index342.Add(source.Id, row);
        }

        var index343 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNodesTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNodesTableReference"))
        {
            var row = new global::MetaTransformScript.XmlNodesTableReference
            {
                Id = source.Id
            };
            typed.XmlNodesTableReferenceList.Add(row);
            index343.Add(source.Id, row);
        }

        var index344 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNodesTableReferenceTargetExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNodesTableReferenceTargetExpressionLink"))
        {
            var row = new global::MetaTransformScript.XmlNodesTableReferenceTargetExpressionLink
            {
                Id = source.Id
            };
            typed.XmlNodesTableReferenceTargetExpressionLinkList.Add(row);
            index344.Add(source.Id, row);
        }

        var index345 = new global::System.Collections.Generic.Dictionary<string, global::MetaTransformScript.XmlNodesTableReferenceXQueryStringLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNodesTableReferenceXQueryStringLink"))
        {
            var row = new global::MetaTransformScript.XmlNodesTableReferenceXQueryStringLink
            {
                Id = source.Id
            };
            typed.XmlNodesTableReferenceXQueryStringLinkList.Add(row);
            index345.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AtTimeZoneCall"))
        {
            var row = index0[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AtTimeZoneCallDateValueLink"))
        {
            var row = index1[source.Id];
            row.AtTimeZoneCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AtTimeZoneCallId", index0);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AtTimeZoneCallTimeZoneLink"))
        {
            var row = index2[source.Id];
            row.AtTimeZoneCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AtTimeZoneCallId", index0);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryExpression"))
        {
            var row = index3[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryExpressionFirstExpressionLink"))
        {
            var row = index4[source.Id];
            row.BinaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryExpressionId", index3);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryExpressionSecondExpressionLink"))
        {
            var row = index5[source.Id];
            row.BinaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryExpressionId", index3);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryLiteral"))
        {
            var row = index6[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpression"))
        {
            var row = index7[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionFirstQueryExpressionLink"))
        {
            var row = index8[source.Id];
            row.BinaryQueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryQueryExpressionId", index7);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionSecondQueryExpressionLink"))
        {
            var row = index9[source.Id];
            row.BinaryQueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryQueryExpressionId", index7);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpression"))
        {
            var row = index10[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionFirstExpressionLink"))
        {
            var row = index11[source.Id];
            row.BooleanBinaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanBinaryExpressionId", index10);
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionSecondExpressionLink"))
        {
            var row = index12[source.Id];
            row.BooleanBinaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanBinaryExpressionId", index10);
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpression"))
        {
            var row = index13[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionFirstExpressionLink"))
        {
            var row = index14[source.Id];
            row.BooleanComparisonExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanComparisonExpressionId", index13);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionSecondExpressionLink"))
        {
            var row = index15[source.Id];
            row.BooleanComparisonExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanComparisonExpressionId", index13);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpression"))
        {
            var row = index17[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpressionExpressionLink"))
        {
            var row = index18[source.Id];
            row.BooleanIsNullExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanIsNullExpressionId", index17);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpression"))
        {
            var row = index19[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpressionExpressionLink"))
        {
            var row = index20[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.BooleanNotExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanNotExpressionId", index19);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpression"))
        {
            var row = index21[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpressionExpressionLink"))
        {
            var row = index22[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.BooleanParenthesisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanParenthesisExpressionId", index21);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpression"))
        {
            var row = index23[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpressionFirstExpressionLink"))
        {
            var row = index24[source.Id];
            row.BooleanTernaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanTernaryExpressionId", index23);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpressionSecondExpressionLink"))
        {
            var row = index25[source.Id];
            row.BooleanTernaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanTernaryExpressionId", index23);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanTernaryExpressionThirdExpressionLink"))
        {
            var row = index26[source.Id];
            row.BooleanTernaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanTernaryExpressionId", index23);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpression"))
        {
            var row = index28[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpressionElseExpressionLink"))
        {
            var row = index29[source.Id];
            row.CaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CaseExpressionId", index28);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CastCall"))
        {
            var row = index30[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CastCallDataTypeLink"))
        {
            var row = index31[source.Id];
            row.CastCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CastCallId", index30);
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CastCallParameterLink"))
        {
            var row = index32[source.Id];
            row.CastCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CastCallId", index30);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpression"))
        {
            var row = index33[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpressionExpressionsItem"))
        {
            var row = index34[source.Id];
            row.CoalesceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CoalesceExpressionId", index33);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpression"))
        {
            var row = index35[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpressionMultiPartIdentifierLink"))
        {
            var row = index36[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index150);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionColumnsItem"))
        {
            var row = index38[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index37);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionExpressionNameLink"))
        {
            var row = index39[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index37);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionQueryExpressionLink"))
        {
            var row = index40[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index37);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CompositeGroupingSpecification"))
        {
            var row = index41[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CompositeGroupingSpecificationItemsItem"))
        {
            var row = index42[source.Id];
            row.CompositeGroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CompositeGroupingSpecificationId", index41);
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCall"))
        {
            var row = index43[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCallDataTypeLink"))
        {
            var row = index44[source.Id];
            row.ConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConvertCallId", index43);
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCallParameterLink"))
        {
            var row = index45[source.Id];
            row.ConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConvertCallId", index43);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConvertCallStyleLink"))
        {
            var row = index46[source.Id];
            row.ConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConvertCallId", index43);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeGroupingSpecification"))
        {
            var row = index47[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeGroupingSpecificationArgumentsItem"))
        {
            var row = index48[source.Id];
            row.CubeGroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeGroupingSpecificationId", index47);
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataTypeReferenceNameLink"))
        {
            var row = index50[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatement"))
        {
            var row = index51[source.Id];
            row.StatementWithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesAndXmlNamespacesId", index260);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatementFromClauseLink"))
        {
            var row = index52[source.Id];
            row.DeleteStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DeleteStatementId", index51);
            row.FromClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromClauseId", index64);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatementTargetLink"))
        {
            var row = index53[source.Id];
            row.DeleteStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DeleteStatementId", index51);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DeleteStatementWhereClauseLink"))
        {
            var row = index54[source.Id];
            row.DeleteStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DeleteStatementId", index51);
            row.WhereClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhereClauseId", index318);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctPredicate"))
        {
            var row = index55[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctPredicateFirstExpressionLink"))
        {
            var row = index56[source.Id];
            row.DistinctPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DistinctPredicateId", index55);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctPredicateSecondExpressionLink"))
        {
            var row = index57[source.Id];
            row.DistinctPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DistinctPredicateId", index55);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicate"))
        {
            var row = index58[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicateSubqueryLink"))
        {
            var row = index59[source.Id];
            row.ExistsPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExistsPredicateId", index58);
            row.ScalarSubquery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarSubqueryId", index222);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecification"))
        {
            var row = index60[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecificationExpressionLink"))
        {
            var row = index61[source.Id];
            row.ExpressionGroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionGroupingSpecificationId", index60);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionWithSortOrderExpressionLink"))
        {
            var row = index63[source.Id];
            row.ExpressionWithSortOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionWithSortOrderId", index62);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FromClauseTableReferencesItem"))
        {
            var row = index65[source.Id];
            row.FromClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromClauseId", index64);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextPredicate"))
        {
            var row = index66[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextPredicateColumnsItem"))
        {
            var row = index67[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.FullTextPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FullTextPredicateId", index66);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextPredicateValueLink"))
        {
            var row = index68[source.Id];
            row.FullTextPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FullTextPredicateId", index66);
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueExpressionId", index315);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReference"))
        {
            var row = index69[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReferenceColumnsItem"))
        {
            var row = index70[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.FullTextTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FullTextTableReferenceId", index69);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReferenceSearchConditionLink"))
        {
            var row = index71[source.Id];
            row.FullTextTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FullTextTableReferenceId", index69);
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueExpressionId", index315);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FullTextTableReferenceTableNameLink"))
        {
            var row = index72[source.Id];
            row.FullTextTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FullTextTableReferenceId", index69);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = index73[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallCallTargetLink"))
        {
            var row = index74[source.Id];
            row.CallTarget = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CallTargetId", index27);
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index73);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallFunctionNameLink"))
        {
            var row = index75[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index73);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallOverClauseLink"))
        {
            var row = index76[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index73);
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index175);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallParametersItem"))
        {
            var row = index77[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index73);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallWithinGroupOrderByClauseLink"))
        {
            var row = index78[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index73);
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReference"))
        {
            var row = index79[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceNameLink"))
        {
            var row = index80[source.Id];
            row.GlobalFunctionTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GlobalFunctionTableReferenceId", index79);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceParametersItem"))
        {
            var row = index81[source.Id];
            row.GlobalFunctionTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GlobalFunctionTableReferenceId", index79);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalVariableExpression"))
        {
            var row = index82[source.Id];
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueExpressionId", index315);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GrandTotalGroupingSpecification"))
        {
            var row = index83[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupByClauseGroupingSpecificationsItem"))
        {
            var row = index85[source.Id];
            row.GroupByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupByClauseId", index84);
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingSetsGroupingSpecification"))
        {
            var row = index86[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingSetsGroupingSpecificationSetsItem"))
        {
            var row = index87[source.Id];
            row.GroupingSetsGroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSetsGroupingSpecificationId", index86);
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HavingClauseSearchConditionLink"))
        {
            var row = index90[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.HavingClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HavingClauseId", index89);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IdentifierOrValueExpressionIdentifierLink"))
        {
            var row = index93[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.IdentifierOrValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierOrValueExpressionId", index92);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCall"))
        {
            var row = index94[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallElseExpressionLink"))
        {
            var row = index95[source.Id];
            row.IIfCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IIfCallId", index94);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallPredicateLink"))
        {
            var row = index96[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.IIfCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IIfCallId", index94);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallThenExpressionLink"))
        {
            var row = index97[source.Id];
            row.IIfCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IIfCallId", index94);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTable"))
        {
            var row = index98[source.Id];
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index273);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTableRowValuesItem"))
        {
            var row = index99[source.Id];
            row.InlineDerivedTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InlineDerivedTableId", index98);
            row.RowValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowValueId", index219);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicate"))
        {
            var row = index100[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateExpressionLink"))
        {
            var row = index101[source.Id];
            row.InPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InPredicateId", index100);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateSubqueryLink"))
        {
            var row = index102[source.Id];
            row.InPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InPredicateId", index100);
            row.ScalarSubquery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarSubqueryId", index222);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateValuesItem"))
        {
            var row = index103[source.Id];
            row.InPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InPredicateId", index100);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertQuerySource"))
        {
            var row = index104[source.Id];
            row.InsertSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertSourceId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertQuerySourceQueryExpressionLink"))
        {
            var row = index105[source.Id];
            row.InsertQuerySource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertQuerySourceId", index104);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatement"))
        {
            var row = index107[source.Id];
            row.StatementWithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesAndXmlNamespacesId", index260);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatementColumnsItem"))
        {
            var row = index108[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.InsertStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertStatementId", index107);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatementSourceLink"))
        {
            var row = index109[source.Id];
            row.InsertSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertSourceId", index106);
            row.InsertStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertStatementId", index107);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertStatementTargetLink"))
        {
            var row = index110[source.Id];
            row.InsertStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertStatementId", index107);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertValuesSource"))
        {
            var row = index111[source.Id];
            row.InsertSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertSourceId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InsertValuesSourceRowValuesItem"))
        {
            var row = index112[source.Id];
            row.InsertValuesSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InsertValuesSourceId", index111);
            row.RowValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowValueId", index219);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IntegerLiteral"))
        {
            var row = index113[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinParenthesisTableReference"))
        {
            var row = index114[source.Id];
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinParenthesisTableReferenceJoinLink"))
        {
            var row = index115[source.Id];
            row.JoinParenthesisTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinParenthesisTableReferenceId", index114);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReference"))
        {
            var row = index116[source.Id];
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceFirstTableReferenceLink"))
        {
            var row = index117[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index116);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceSecondTableReferenceLink"))
        {
            var row = index118[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index116);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LeftFunctionCall"))
        {
            var row = index119[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LeftFunctionCallParametersItem"))
        {
            var row = index120[source.Id];
            row.LeftFunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftFunctionCallId", index119);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicate"))
        {
            var row = index121[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateEscapeExpressionLink"))
        {
            var row = index122[source.Id];
            row.LikePredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LikePredicateId", index121);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateFirstExpressionLink"))
        {
            var row = index123[source.Id];
            row.LikePredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LikePredicateId", index121);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateSecondExpressionLink"))
        {
            var row = index124[source.Id];
            row.LikePredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LikePredicateId", index121);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Literal"))
        {
            var row = index125[source.Id];
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueExpressionId", index315);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaxLiteral"))
        {
            var row = index126[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeDeleteAction"))
        {
            var row = index128[source.Id];
            row.MergeAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeActionId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertAction"))
        {
            var row = index129[source.Id];
            row.MergeAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeActionId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertActionColumnsItem"))
        {
            var row = index130[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.MergeInsertAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeInsertActionId", index129);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeInsertActionValuesItem"))
        {
            var row = index131[source.Id];
            row.MergeInsertAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeInsertActionId", index129);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeMatchedWhenClause"))
        {
            var row = index132[source.Id];
            row.MergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeWhenClauseId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeNotMatchedBySourceWhenClause"))
        {
            var row = index133[source.Id];
            row.MergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeWhenClauseId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeNotMatchedByTargetWhenClause"))
        {
            var row = index134[source.Id];
            row.MergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeWhenClauseId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatement"))
        {
            var row = index135[source.Id];
            row.StatementWithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesAndXmlNamespacesId", index260);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementOptionClauseLink"))
        {
            var row = index136[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.OptionClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OptionClauseId", index167);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementOutputClauseLink"))
        {
            var row = index137[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.OutputClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutputClauseId", index171);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementSearchConditionLink"))
        {
            var row = index138[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementSourceLink"))
        {
            var row = index139[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTargetAliasLink"))
        {
            var row = index140[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTargetHintsItem"))
        {
            var row = index141[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.SqlHint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SqlHintId", index257);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTargetLink"))
        {
            var row = index142[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementTopRowFilterLink"))
        {
            var row = index143[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.TopRowFilter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TopRowFilterId", index279);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeStatementWhenClausesItem"))
        {
            var row = index144[source.Id];
            row.MergeStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeStatementId", index135);
            row.MergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeWhenClauseId", index147);
            row.PreviousMergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousMergeWhenClauseId", index144);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeUpdateAction"))
        {
            var row = index145[source.Id];
            row.MergeAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeActionId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeUpdateActionSetClauseLink"))
        {
            var row = index146[source.Id];
            row.MergeUpdateAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeUpdateActionId", index145);
            row.SetClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetClauseId", index249);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeWhenClauseActionLink"))
        {
            var row = index148[source.Id];
            row.MergeAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeActionId", index127);
            row.MergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeWhenClauseId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MergeWhenClauseSearchConditionLink"))
        {
            var row = index149[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.MergeWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MergeWhenClauseId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierCallTarget"))
        {
            var row = index151[source.Id];
            row.CallTarget = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CallTargetId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierCallTargetMultiPartIdentifierLink"))
        {
            var row = index152[source.Id];
            row.MultiPartIdentifierCallTarget = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierCallTargetId", index151);
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index150);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierIdentifiersItem"))
        {
            var row = index153[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index150);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReference"))
        {
            var row = index154[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReferenceSchemaObjectLink"))
        {
            var row = index155[source.Id];
            row.NamedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NamedTableReferenceId", index154);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReferenceTableSampleClauseLink"))
        {
            var row = index156[source.Id];
            row.NamedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NamedTableReferenceId", index154);
            row.TableSampleClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableSampleClauseId", index276);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NextValueForExpression"))
        {
            var row = index157[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NextValueForExpressionSequenceNameLink"))
        {
            var row = index158[source.Id];
            row.NextValueForExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NextValueForExpressionId", index157);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpression"))
        {
            var row = index159[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionFirstExpressionLink"))
        {
            var row = index160[source.Id];
            row.NullIfExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NullIfExpressionId", index159);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionSecondExpressionLink"))
        {
            var row = index161[source.Id];
            row.NullIfExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NullIfExpressionId", index159);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullLiteral"))
        {
            var row = index162[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLiteral"))
        {
            var row = index163[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OffsetClauseFetchExpressionLink"))
        {
            var row = index165[source.Id];
            row.OffsetClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OffsetClauseId", index164);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OffsetClauseOffsetExpressionLink"))
        {
            var row = index166[source.Id];
            row.OffsetClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OffsetClauseId", index164);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OptionClauseQueryHintsItem"))
        {
            var row = index168[source.Id];
            row.OptionClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OptionClauseId", index167);
            row.SqlHint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SqlHintId", index257);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderByClauseOrderByElementsItem"))
        {
            var row = index170[source.Id];
            row.ExpressionWithSortOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionWithSortOrderId", index62);
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClauseIntoColumnsItem"))
        {
            var row = index172[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.OutputClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutputClauseId", index171);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClauseIntoTargetLink"))
        {
            var row = index173[source.Id];
            row.OutputClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutputClauseId", index171);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OutputClauseSelectElementsItem"))
        {
            var row = index174[source.Id];
            row.OutputClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OutputClauseId", index171);
            row.SelectElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectElementId", index238);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseOrderByClauseLink"))
        {
            var row = index176[source.Id];
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index169);
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index175);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClausePartitionsItem"))
        {
            var row = index177[source.Id];
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index175);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseWindowFrameClauseLink"))
        {
            var row = index178[source.Id];
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index175);
            row.WindowFrameClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowFrameClauseId", index330);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseWindowNameLink"))
        {
            var row = index179[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index175);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterizedDataTypeReference"))
        {
            var row = index180[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterizedDataTypeReferenceParametersItem"))
        {
            var row = index181[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
            row.ParameterizedDataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParameterizedDataTypeReferenceId", index180);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterlessCall"))
        {
            var row = index182[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpression"))
        {
            var row = index183[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpressionExpressionLink"))
        {
            var row = index184[source.Id];
            row.ParenthesisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParenthesisExpressionId", index183);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCall"))
        {
            var row = index185[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCallCultureLink"))
        {
            var row = index186[source.Id];
            row.ParseCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParseCallId", index185);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCallDataTypeLink"))
        {
            var row = index187[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.ParseCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParseCallId", index185);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParseCallStringValueLink"))
        {
            var row = index188[source.Id];
            row.ParseCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParseCallId", index185);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReference"))
        {
            var row = index189[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceAggregateFunctionIdentifierLink"))
        {
            var row = index190[source.Id];
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index150);
            row.PivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PivotedTableReferenceId", index189);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceInColumnsItem"))
        {
            var row = index191[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.PivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PivotedTableReferenceId", index189);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferencePivotColumnLink"))
        {
            var row = index192[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.PivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PivotedTableReferenceId", index189);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceTableReferenceLink"))
        {
            var row = index193[source.Id];
            row.PivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PivotedTableReferenceId", index189);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PivotedTableReferenceValueColumnsItem"))
        {
            var row = index194[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.PivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PivotedTableReferenceId", index189);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PrimaryExpression"))
        {
            var row = index195[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PrimaryExpressionCollationLink"))
        {
            var row = index196[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoin"))
        {
            var row = index197[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoinSearchConditionLink"))
        {
            var row = index198[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.QualifiedJoin = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QualifiedJoinId", index197);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTable"))
        {
            var row = index199[source.Id];
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index273);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTableQueryExpressionLink"))
        {
            var row = index200[source.Id];
            row.QueryDerivedTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryDerivedTableId", index199);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryExpressionOffsetClauseLink"))
        {
            var row = index202[source.Id];
            row.OffsetClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OffsetClauseId", index164);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryExpressionOrderByClauseLink"))
        {
            var row = index203[source.Id];
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index169);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpression"))
        {
            var row = index204[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpressionQueryExpressionLink"))
        {
            var row = index205[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
            row.QueryParenthesisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryParenthesisExpressionId", index204);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecification"))
        {
            var row = index206[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationFromClauseLink"))
        {
            var row = index207[source.Id];
            row.FromClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromClauseId", index64);
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationGroupByClauseLink"))
        {
            var row = index208[source.Id];
            row.GroupByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupByClauseId", index84);
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationHavingClauseLink"))
        {
            var row = index209[source.Id];
            row.HavingClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HavingClauseId", index89);
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationSelectElementsItem"))
        {
            var row = index210[source.Id];
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
            row.SelectElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectElementId", index238);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationTopRowFilterLink"))
        {
            var row = index211[source.Id];
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
            row.TopRowFilter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TopRowFilterId", index279);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationWhereClauseLink"))
        {
            var row = index212[source.Id];
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
            row.WhereClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhereClauseId", index318);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationWindowClauseLink"))
        {
            var row = index213[source.Id];
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index206);
            row.WindowClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowClauseId", index320);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RealLiteral"))
        {
            var row = index214[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RightFunctionCall"))
        {
            var row = index215[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RightFunctionCallParametersItem"))
        {
            var row = index216[source.Id];
            row.RightFunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightFunctionCallId", index215);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RollupGroupingSpecification"))
        {
            var row = index217[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RollupGroupingSpecificationArgumentsItem"))
        {
            var row = index218[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index88);
            row.RollupGroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RollupGroupingSpecificationId", index217);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowValueColumnValuesItem"))
        {
            var row = index220[source.Id];
            row.RowValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowValueId", index219);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubquery"))
        {
            var row = index222[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubqueryQueryExpressionLink"))
        {
            var row = index223[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
            row.ScalarSubquery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarSubqueryId", index222);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectFunctionTableReference"))
        {
            var row = index224[source.Id];
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index273);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectFunctionTableReferenceParametersItem"))
        {
            var row = index225[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SchemaObjectFunctionTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectFunctionTableReferenceId", index224);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectFunctionTableReferenceSchemaObjectLink"))
        {
            var row = index226[source.Id];
            row.SchemaObjectFunctionTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectFunctionTableReferenceId", index224);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectName"))
        {
            var row = index227[source.Id];
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index150);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectNameBaseIdentifierLink"))
        {
            var row = index228[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectNameSchemaIdentifierLink"))
        {
            var row = index229[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectScalarFunction"))
        {
            var row = index230[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectStoredProcedure"))
        {
            var row = index231[source.Id];
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectTVF"))
        {
            var row = index232[source.Id];
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptObjectView"))
        {
            var row = index233[source.Id];
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpression"))
        {
            var row = index234[source.Id];
            row.CaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CaseExpressionId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpressionWhenClausesItem"))
        {
            var row = index235[source.Id];
            row.SearchedCaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SearchedCaseExpressionId", index234);
            row.SearchedWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SearchedWhenClauseId", index236);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClause"))
        {
            var row = index236[source.Id];
            row.WhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenClauseId", index316);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClauseWhenExpressionLink"))
        {
            var row = index237[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.SearchedWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SearchedWhenClauseId", index236);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpression"))
        {
            var row = index239[source.Id];
            row.SelectElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectElementId", index238);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionColumnNameLink"))
        {
            var row = index240[source.Id];
            row.IdentifierOrValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierOrValueExpressionId", index92);
            row.SelectScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectScalarExpressionId", index239);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionExpressionLink"))
        {
            var row = index241[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SelectScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectScalarExpressionId", index239);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStarExpression"))
        {
            var row = index242[source.Id];
            row.SelectElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectElementId", index238);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStarExpressionQualifierLink"))
        {
            var row = index243[source.Id];
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index150);
            row.SelectStarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectStarExpressionId", index242);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatement"))
        {
            var row = index244[source.Id];
            row.StatementWithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesAndXmlNamespacesId", index260);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatementQueryExpressionLink"))
        {
            var row = index245[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index201);
            row.SelectStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectStatementId", index244);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetAssignmentTargetLink"))
        {
            var row = index247[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.SetAssignment = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetAssignmentId", index246);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetAssignmentValueLink"))
        {
            var row = index248[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SetAssignment = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetAssignmentId", index246);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetClauseAssignmentsItem"))
        {
            var row = index250[source.Id];
            row.SetAssignment = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetAssignmentId", index246);
            row.SetClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetClauseId", index249);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleCaseExpression"))
        {
            var row = index251[source.Id];
            row.CaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CaseExpressionId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleCaseExpressionInputExpressionLink"))
        {
            var row = index252[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SimpleCaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SimpleCaseExpressionId", index251);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleCaseExpressionWhenClausesItem"))
        {
            var row = index253[source.Id];
            row.SimpleCaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SimpleCaseExpressionId", index251);
            row.SimpleWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SimpleWhenClauseId", index254);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleWhenClause"))
        {
            var row = index254[source.Id];
            row.WhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenClauseId", index316);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SimpleWhenClauseWhenExpressionLink"))
        {
            var row = index255[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SimpleWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SimpleWhenClauseId", index254);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlDataTypeReference"))
        {
            var row = index256[source.Id];
            row.ParameterizedDataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParameterizedDataTypeReferenceId", index180);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlHintArgumentsItem"))
        {
            var row = index258[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SqlHint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SqlHintId", index257);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlHintKeywordsItem"))
        {
            var row = index259[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.SqlHint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SqlHintId", index257);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtesAndXmlNamespaces"))
        {
            var row = index260[source.Id];
            row.TSqlStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TSqlStatementId", index300);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink"))
        {
            var row = index261[source.Id];
            row.StatementWithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesAndXmlNamespacesId", index260);
            row.WithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WithCtesAndXmlNamespacesId", index333);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureContract"))
        {
            var row = index262[source.Id];
            row.ScriptObjectStoredProcedure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScriptObjectStoredProcedureId", index231);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureContractOperation"))
        {
            var row = index263[source.Id];
            row.StoredProcedureContract = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StoredProcedureContractId", index262);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureResultColumnItem"))
        {
            var row = index264[source.Id];
            row.StoredProcedureResultRowsetItem = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StoredProcedureResultRowsetItemId", index265);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StoredProcedureResultRowsetItem"))
        {
            var row = index265[source.Id];
            row.StoredProcedureContract = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StoredProcedureContractId", index262);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StringLiteral"))
        {
            var row = index266[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SubqueryComparisonPredicate"))
        {
            var row = index267[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SubqueryComparisonPredicateExpressionLink"))
        {
            var row = index268[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.SubqueryComparisonPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubqueryComparisonPredicateId", index267);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SubqueryComparisonPredicateSubqueryLink"))
        {
            var row = index269[source.Id];
            row.ScalarSubquery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarSubqueryId", index222);
            row.SubqueryComparisonPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubqueryComparisonPredicateId", index267);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAlias"))
        {
            var row = index271[source.Id];
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAliasLink"))
        {
            var row = index272[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumns"))
        {
            var row = index273[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumnsColumnsItem"))
        {
            var row = index274[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index273);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasTableHintsItem"))
        {
            var row = index275[source.Id];
            row.SqlHint = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SqlHintId", index257);
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSampleClauseRepeatSeedLink"))
        {
            var row = index277[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TableSampleClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableSampleClauseId", index276);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableSampleClauseSampleNumberLink"))
        {
            var row = index278[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TableSampleClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableSampleClauseId", index276);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TopRowFilterExpressionLink"))
        {
            var row = index280[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TopRowFilter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TopRowFilterId", index279);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptFunctionParametersItem"))
        {
            var row = index282[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptObjectIdentifierLink"))
        {
            var row = index283[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptSchemaIdentifierLink"))
        {
            var row = index284[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptStatementLink"))
        {
            var row = index285[source.Id];
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
            row.TSqlStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TSqlStatementId", index300);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TransformScriptViewColumnsItem"))
        {
            var row = index286[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.TransformScript = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TransformScriptId", index281);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TruncateStatement"))
        {
            var row = index287[source.Id];
            row.TSqlStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TSqlStatementId", index300);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TruncateStatementTargetLink"))
        {
            var row = index288[source.Id];
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
            row.TruncateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TruncateStatementId", index287);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryCastCall"))
        {
            var row = index289[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryCastCallDataTypeLink"))
        {
            var row = index290[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.TryCastCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryCastCallId", index289);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryCastCallParameterLink"))
        {
            var row = index291[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TryCastCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryCastCallId", index289);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCall"))
        {
            var row = index292[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallDataTypeLink"))
        {
            var row = index293[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.TryConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryConvertCallId", index292);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallParameterLink"))
        {
            var row = index294[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TryConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryConvertCallId", index292);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallStyleLink"))
        {
            var row = index295[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TryConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryConvertCallId", index292);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCall"))
        {
            var row = index296[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCallCultureLink"))
        {
            var row = index297[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TryParseCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryParseCallId", index296);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCallDataTypeLink"))
        {
            var row = index298[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index49);
            row.TryParseCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryParseCallId", index296);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryParseCallStringValueLink"))
        {
            var row = index299[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.TryParseCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryParseCallId", index296);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryExpression"))
        {
            var row = index301[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryExpressionExpressionLink"))
        {
            var row = index302[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.UnaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryExpressionId", index301);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReference"))
        {
            var row = index303[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index271);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferenceInColumnsItem"))
        {
            var row = index304[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index35);
            row.UnpivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnpivotedTableReferenceId", index303);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferencePivotColumnLink"))
        {
            var row = index305[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.UnpivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnpivotedTableReferenceId", index303);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferenceTableReferenceLink"))
        {
            var row = index306[source.Id];
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index270);
            row.UnpivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnpivotedTableReferenceId", index303);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnpivotedTableReferenceValueColumnLink"))
        {
            var row = index307[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.UnpivotedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnpivotedTableReferenceId", index303);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnqualifiedJoin"))
        {
            var row = index308[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatement"))
        {
            var row = index309[source.Id];
            row.StatementWithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesAndXmlNamespacesId", index260);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementFromClauseLink"))
        {
            var row = index310[source.Id];
            row.FromClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromClauseId", index64);
            row.UpdateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UpdateStatementId", index309);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementSetClauseLink"))
        {
            var row = index311[source.Id];
            row.SetClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetClauseId", index249);
            row.UpdateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UpdateStatementId", index309);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementTargetAliasLink"))
        {
            var row = index312[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.UpdateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UpdateStatementId", index309);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementTargetLink"))
        {
            var row = index313[source.Id];
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index227);
            row.UpdateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UpdateStatementId", index309);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UpdateStatementWhereClauseLink"))
        {
            var row = index314[source.Id];
            row.UpdateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UpdateStatementId", index309);
            row.WhereClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhereClauseId", index318);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueExpression"))
        {
            var row = index315[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index195);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClauseThenExpressionLink"))
        {
            var row = index317[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.WhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenClauseId", index316);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhereClauseSearchConditionLink"))
        {
            var row = index319[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index16);
            row.WhereClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhereClauseId", index318);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowClauseWindowDefinitionItem"))
        {
            var row = index321[source.Id];
            row.WindowClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowClauseId", index320);
            row.WindowDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDefinitionId", index322);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionOrderByClauseLink"))
        {
            var row = index323[source.Id];
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index169);
            row.WindowDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDefinitionId", index322);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionPartitionsItem"))
        {
            var row = index324[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.WindowDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDefinitionId", index322);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionRefWindowNameLink"))
        {
            var row = index325[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.WindowDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDefinitionId", index322);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionWindowFrameClauseLink"))
        {
            var row = index326[source.Id];
            row.WindowDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDefinitionId", index322);
            row.WindowFrameClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowFrameClauseId", index330);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDefinitionWindowNameLink"))
        {
            var row = index327[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.WindowDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDefinitionId", index322);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowDelimiterOffsetValueLink"))
        {
            var row = index329[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.WindowDelimiter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDelimiterId", index328);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowFrameClauseBottomLink"))
        {
            var row = index331[source.Id];
            row.WindowDelimiter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDelimiterId", index328);
            row.WindowFrameClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowFrameClauseId", index330);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowFrameClauseTopLink"))
        {
            var row = index332[source.Id];
            row.WindowDelimiter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowDelimiterId", index328);
            row.WindowFrameClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WindowFrameClauseId", index330);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesAndXmlNamespacesCommonTableExpressionsItem"))
        {
            var row = index334[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index37);
            row.WithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WithCtesAndXmlNamespacesId", index333);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesAndXmlNamespacesXmlNamespacesLink"))
        {
            var row = index335[source.Id];
            row.WithCtesAndXmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WithCtesAndXmlNamespacesId", index333);
            row.XmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesId", index336);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesAliasElement"))
        {
            var row = index337[source.Id];
            row.XmlNamespacesElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesElementId", index340);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesAliasElementIdentifierLink"))
        {
            var row = index338[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index91);
            row.XmlNamespacesAliasElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesAliasElementId", index337);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesDefaultElement"))
        {
            var row = index339[source.Id];
            row.XmlNamespacesElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesElementId", index340);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesElementStringLink"))
        {
            var row = index341[source.Id];
            row.StringLiteral = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StringLiteralId", index266);
            row.XmlNamespacesElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesElementId", index340);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNamespacesXmlNamespacesElementsItem"))
        {
            var row = index342[source.Id];
            row.XmlNamespacesElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesElementId", index340);
            row.XmlNamespaces = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNamespacesId", index336);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNodesTableReference"))
        {
            var row = index343[source.Id];
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index273);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNodesTableReferenceTargetExpressionLink"))
        {
            var row = index344[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index221);
            row.XmlNodesTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNodesTableReferenceId", index343);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XmlNodesTableReferenceXQueryStringLink"))
        {
            var row = index345[source.Id];
            row.StringLiteral = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StringLiteralId", index266);
            row.XmlNodesTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "XmlNodesTableReferenceId", index343);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaTransformScript.MetaTransformScriptModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaTransformScript"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AtTimeZoneCallList, row => row.Id, "AtTimeZoneCall");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AtTimeZoneCallDateValueLinkList, row => row.Id, "AtTimeZoneCallDateValueLink");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AtTimeZoneCallTimeZoneLinkList, row => row.Id, "AtTimeZoneCallTimeZoneLink");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryExpressionList, row => row.Id, "BinaryExpression");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryExpressionFirstExpressionLinkList, row => row.Id, "BinaryExpressionFirstExpressionLink");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryExpressionSecondExpressionLinkList, row => row.Id, "BinaryExpressionSecondExpressionLink");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryLiteralList, row => row.Id, "BinaryLiteral");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryQueryExpressionList, row => row.Id, "BinaryQueryExpression");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryQueryExpressionFirstQueryExpressionLinkList, row => row.Id, "BinaryQueryExpressionFirstQueryExpressionLink");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryQueryExpressionSecondQueryExpressionLinkList, row => row.Id, "BinaryQueryExpressionSecondQueryExpressionLink");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanBinaryExpressionList, row => row.Id, "BooleanBinaryExpression");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanBinaryExpressionFirstExpressionLinkList, row => row.Id, "BooleanBinaryExpressionFirstExpressionLink");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanBinaryExpressionSecondExpressionLinkList, row => row.Id, "BooleanBinaryExpressionSecondExpressionLink");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanComparisonExpressionList, row => row.Id, "BooleanComparisonExpression");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanComparisonExpressionFirstExpressionLinkList, row => row.Id, "BooleanComparisonExpressionFirstExpressionLink");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanComparisonExpressionSecondExpressionLinkList, row => row.Id, "BooleanComparisonExpressionSecondExpressionLink");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanExpressionList, row => row.Id, "BooleanExpression");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanIsNullExpressionList, row => row.Id, "BooleanIsNullExpression");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanIsNullExpressionExpressionLinkList, row => row.Id, "BooleanIsNullExpressionExpressionLink");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanNotExpressionList, row => row.Id, "BooleanNotExpression");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanNotExpressionExpressionLinkList, row => row.Id, "BooleanNotExpressionExpressionLink");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanParenthesisExpressionList, row => row.Id, "BooleanParenthesisExpression");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanParenthesisExpressionExpressionLinkList, row => row.Id, "BooleanParenthesisExpressionExpressionLink");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanTernaryExpressionList, row => row.Id, "BooleanTernaryExpression");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanTernaryExpressionFirstExpressionLinkList, row => row.Id, "BooleanTernaryExpressionFirstExpressionLink");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanTernaryExpressionSecondExpressionLinkList, row => row.Id, "BooleanTernaryExpressionSecondExpressionLink");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanTernaryExpressionThirdExpressionLinkList, row => row.Id, "BooleanTernaryExpressionThirdExpressionLink");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CallTargetList, row => row.Id, "CallTarget");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CaseExpressionList, row => row.Id, "CaseExpression");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CaseExpressionElseExpressionLinkList, row => row.Id, "CaseExpressionElseExpressionLink");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CastCallList, row => row.Id, "CastCall");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CastCallDataTypeLinkList, row => row.Id, "CastCallDataTypeLink");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CastCallParameterLinkList, row => row.Id, "CastCallParameterLink");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CoalesceExpressionList, row => row.Id, "CoalesceExpression");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CoalesceExpressionExpressionsItemList, row => row.Id, "CoalesceExpressionExpressionsItem");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnReferenceExpressionList, row => row.Id, "ColumnReferenceExpression");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnReferenceExpressionMultiPartIdentifierLinkList, row => row.Id, "ColumnReferenceExpressionMultiPartIdentifierLink");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionList, row => row.Id, "CommonTableExpression");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionColumnsItemList, row => row.Id, "CommonTableExpressionColumnsItem");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionExpressionNameLinkList, row => row.Id, "CommonTableExpressionExpressionNameLink");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionQueryExpressionLinkList, row => row.Id, "CommonTableExpressionQueryExpressionLink");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CompositeGroupingSpecificationList, row => row.Id, "CompositeGroupingSpecification");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CompositeGroupingSpecificationItemsItemList, row => row.Id, "CompositeGroupingSpecificationItemsItem");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConvertCallList, row => row.Id, "ConvertCall");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConvertCallDataTypeLinkList, row => row.Id, "ConvertCallDataTypeLink");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConvertCallParameterLinkList, row => row.Id, "ConvertCallParameterLink");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConvertCallStyleLinkList, row => row.Id, "ConvertCallStyleLink");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeGroupingSpecificationList, row => row.Id, "CubeGroupingSpecification");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeGroupingSpecificationArgumentsItemList, row => row.Id, "CubeGroupingSpecificationArgumentsItem");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataTypeReferenceList, row => row.Id, "DataTypeReference");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataTypeReferenceNameLinkList, row => row.Id, "DataTypeReferenceNameLink");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DeleteStatementList, row => row.Id, "DeleteStatement");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DeleteStatementFromClauseLinkList, row => row.Id, "DeleteStatementFromClauseLink");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DeleteStatementTargetLinkList, row => row.Id, "DeleteStatementTargetLink");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DeleteStatementWhereClauseLinkList, row => row.Id, "DeleteStatementWhereClauseLink");
        var index55 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DistinctPredicateList, row => row.Id, "DistinctPredicate");
        var index56 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DistinctPredicateFirstExpressionLinkList, row => row.Id, "DistinctPredicateFirstExpressionLink");
        var index57 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DistinctPredicateSecondExpressionLinkList, row => row.Id, "DistinctPredicateSecondExpressionLink");
        var index58 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExistsPredicateList, row => row.Id, "ExistsPredicate");
        var index59 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExistsPredicateSubqueryLinkList, row => row.Id, "ExistsPredicateSubqueryLink");
        var index60 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionGroupingSpecificationList, row => row.Id, "ExpressionGroupingSpecification");
        var index61 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionGroupingSpecificationExpressionLinkList, row => row.Id, "ExpressionGroupingSpecificationExpressionLink");
        var index62 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionWithSortOrderList, row => row.Id, "ExpressionWithSortOrder");
        var index63 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionWithSortOrderExpressionLinkList, row => row.Id, "ExpressionWithSortOrderExpressionLink");
        var index64 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FromClauseList, row => row.Id, "FromClause");
        var index65 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FromClauseTableReferencesItemList, row => row.Id, "FromClauseTableReferencesItem");
        var index66 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextPredicateList, row => row.Id, "FullTextPredicate");
        var index67 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextPredicateColumnsItemList, row => row.Id, "FullTextPredicateColumnsItem");
        var index68 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextPredicateValueLinkList, row => row.Id, "FullTextPredicateValueLink");
        var index69 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextTableReferenceList, row => row.Id, "FullTextTableReference");
        var index70 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextTableReferenceColumnsItemList, row => row.Id, "FullTextTableReferenceColumnsItem");
        var index71 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextTableReferenceSearchConditionLinkList, row => row.Id, "FullTextTableReferenceSearchConditionLink");
        var index72 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FullTextTableReferenceTableNameLinkList, row => row.Id, "FullTextTableReferenceTableNameLink");
        var index73 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallList, row => row.Id, "FunctionCall");
        var index74 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallCallTargetLinkList, row => row.Id, "FunctionCallCallTargetLink");
        var index75 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallFunctionNameLinkList, row => row.Id, "FunctionCallFunctionNameLink");
        var index76 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallOverClauseLinkList, row => row.Id, "FunctionCallOverClauseLink");
        var index77 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallParametersItemList, row => row.Id, "FunctionCallParametersItem");
        var index78 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallWithinGroupOrderByClauseLinkList, row => row.Id, "FunctionCallWithinGroupOrderByClauseLink");
        var index79 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalFunctionTableReferenceList, row => row.Id, "GlobalFunctionTableReference");
        var index80 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalFunctionTableReferenceNameLinkList, row => row.Id, "GlobalFunctionTableReferenceNameLink");
        var index81 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalFunctionTableReferenceParametersItemList, row => row.Id, "GlobalFunctionTableReferenceParametersItem");
        var index82 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalVariableExpressionList, row => row.Id, "GlobalVariableExpression");
        var index83 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GrandTotalGroupingSpecificationList, row => row.Id, "GrandTotalGroupingSpecification");
        var index84 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupByClauseList, row => row.Id, "GroupByClause");
        var index85 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupByClauseGroupingSpecificationsItemList, row => row.Id, "GroupByClauseGroupingSpecificationsItem");
        var index86 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupingSetsGroupingSpecificationList, row => row.Id, "GroupingSetsGroupingSpecification");
        var index87 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupingSetsGroupingSpecificationSetsItemList, row => row.Id, "GroupingSetsGroupingSpecificationSetsItem");
        var index88 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupingSpecificationList, row => row.Id, "GroupingSpecification");
        var index89 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HavingClauseList, row => row.Id, "HavingClause");
        var index90 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HavingClauseSearchConditionLinkList, row => row.Id, "HavingClauseSearchConditionLink");
        var index91 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierList, row => row.Id, "Identifier");
        var index92 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierOrValueExpressionList, row => row.Id, "IdentifierOrValueExpression");
        var index93 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierOrValueExpressionIdentifierLinkList, row => row.Id, "IdentifierOrValueExpressionIdentifierLink");
        var index94 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallList, row => row.Id, "IIfCall");
        var index95 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallElseExpressionLinkList, row => row.Id, "IIfCallElseExpressionLink");
        var index96 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallPredicateLinkList, row => row.Id, "IIfCallPredicateLink");
        var index97 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallThenExpressionLinkList, row => row.Id, "IIfCallThenExpressionLink");
        var index98 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InlineDerivedTableList, row => row.Id, "InlineDerivedTable");
        var index99 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InlineDerivedTableRowValuesItemList, row => row.Id, "InlineDerivedTableRowValuesItem");
        var index100 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateList, row => row.Id, "InPredicate");
        var index101 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateExpressionLinkList, row => row.Id, "InPredicateExpressionLink");
        var index102 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateSubqueryLinkList, row => row.Id, "InPredicateSubqueryLink");
        var index103 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateValuesItemList, row => row.Id, "InPredicateValuesItem");
        var index104 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertQuerySourceList, row => row.Id, "InsertQuerySource");
        var index105 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertQuerySourceQueryExpressionLinkList, row => row.Id, "InsertQuerySourceQueryExpressionLink");
        var index106 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertSourceList, row => row.Id, "InsertSource");
        var index107 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertStatementList, row => row.Id, "InsertStatement");
        var index108 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertStatementColumnsItemList, row => row.Id, "InsertStatementColumnsItem");
        var index109 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertStatementSourceLinkList, row => row.Id, "InsertStatementSourceLink");
        var index110 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertStatementTargetLinkList, row => row.Id, "InsertStatementTargetLink");
        var index111 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertValuesSourceList, row => row.Id, "InsertValuesSource");
        var index112 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InsertValuesSourceRowValuesItemList, row => row.Id, "InsertValuesSourceRowValuesItem");
        var index113 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IntegerLiteralList, row => row.Id, "IntegerLiteral");
        var index114 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinParenthesisTableReferenceList, row => row.Id, "JoinParenthesisTableReference");
        var index115 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinParenthesisTableReferenceJoinLinkList, row => row.Id, "JoinParenthesisTableReferenceJoinLink");
        var index116 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinTableReferenceList, row => row.Id, "JoinTableReference");
        var index117 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinTableReferenceFirstTableReferenceLinkList, row => row.Id, "JoinTableReferenceFirstTableReferenceLink");
        var index118 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinTableReferenceSecondTableReferenceLinkList, row => row.Id, "JoinTableReferenceSecondTableReferenceLink");
        var index119 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LeftFunctionCallList, row => row.Id, "LeftFunctionCall");
        var index120 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LeftFunctionCallParametersItemList, row => row.Id, "LeftFunctionCallParametersItem");
        var index121 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateList, row => row.Id, "LikePredicate");
        var index122 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateEscapeExpressionLinkList, row => row.Id, "LikePredicateEscapeExpressionLink");
        var index123 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateFirstExpressionLinkList, row => row.Id, "LikePredicateFirstExpressionLink");
        var index124 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateSecondExpressionLinkList, row => row.Id, "LikePredicateSecondExpressionLink");
        var index125 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LiteralList, row => row.Id, "Literal");
        var index126 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MaxLiteralList, row => row.Id, "MaxLiteral");
        var index127 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeActionList, row => row.Id, "MergeAction");
        var index128 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeDeleteActionList, row => row.Id, "MergeDeleteAction");
        var index129 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeInsertActionList, row => row.Id, "MergeInsertAction");
        var index130 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeInsertActionColumnsItemList, row => row.Id, "MergeInsertActionColumnsItem");
        var index131 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeInsertActionValuesItemList, row => row.Id, "MergeInsertActionValuesItem");
        var index132 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeMatchedWhenClauseList, row => row.Id, "MergeMatchedWhenClause");
        var index133 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeNotMatchedBySourceWhenClauseList, row => row.Id, "MergeNotMatchedBySourceWhenClause");
        var index134 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeNotMatchedByTargetWhenClauseList, row => row.Id, "MergeNotMatchedByTargetWhenClause");
        var index135 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementList, row => row.Id, "MergeStatement");
        var index136 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementOptionClauseLinkList, row => row.Id, "MergeStatementOptionClauseLink");
        var index137 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementOutputClauseLinkList, row => row.Id, "MergeStatementOutputClauseLink");
        var index138 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementSearchConditionLinkList, row => row.Id, "MergeStatementSearchConditionLink");
        var index139 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementSourceLinkList, row => row.Id, "MergeStatementSourceLink");
        var index140 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementTargetAliasLinkList, row => row.Id, "MergeStatementTargetAliasLink");
        var index141 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementTargetHintsItemList, row => row.Id, "MergeStatementTargetHintsItem");
        var index142 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementTargetLinkList, row => row.Id, "MergeStatementTargetLink");
        var index143 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementTopRowFilterLinkList, row => row.Id, "MergeStatementTopRowFilterLink");
        var index144 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeStatementWhenClausesItemList, row => row.Id, "MergeStatementWhenClausesItem");
        var index145 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeUpdateActionList, row => row.Id, "MergeUpdateAction");
        var index146 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeUpdateActionSetClauseLinkList, row => row.Id, "MergeUpdateActionSetClauseLink");
        var index147 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeWhenClauseList, row => row.Id, "MergeWhenClause");
        var index148 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeWhenClauseActionLinkList, row => row.Id, "MergeWhenClauseActionLink");
        var index149 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MergeWhenClauseSearchConditionLinkList, row => row.Id, "MergeWhenClauseSearchConditionLink");
        var index150 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiPartIdentifierList, row => row.Id, "MultiPartIdentifier");
        var index151 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiPartIdentifierCallTargetList, row => row.Id, "MultiPartIdentifierCallTarget");
        var index152 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiPartIdentifierCallTargetMultiPartIdentifierLinkList, row => row.Id, "MultiPartIdentifierCallTargetMultiPartIdentifierLink");
        var index153 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiPartIdentifierIdentifiersItemList, row => row.Id, "MultiPartIdentifierIdentifiersItem");
        var index154 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedTableReferenceList, row => row.Id, "NamedTableReference");
        var index155 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedTableReferenceSchemaObjectLinkList, row => row.Id, "NamedTableReferenceSchemaObjectLink");
        var index156 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedTableReferenceTableSampleClauseLinkList, row => row.Id, "NamedTableReferenceTableSampleClauseLink");
        var index157 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NextValueForExpressionList, row => row.Id, "NextValueForExpression");
        var index158 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NextValueForExpressionSequenceNameLinkList, row => row.Id, "NextValueForExpressionSequenceNameLink");
        var index159 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullIfExpressionList, row => row.Id, "NullIfExpression");
        var index160 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullIfExpressionFirstExpressionLinkList, row => row.Id, "NullIfExpressionFirstExpressionLink");
        var index161 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullIfExpressionSecondExpressionLinkList, row => row.Id, "NullIfExpressionSecondExpressionLink");
        var index162 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullLiteralList, row => row.Id, "NullLiteral");
        var index163 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericLiteralList, row => row.Id, "NumericLiteral");
        var index164 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OffsetClauseList, row => row.Id, "OffsetClause");
        var index165 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OffsetClauseFetchExpressionLinkList, row => row.Id, "OffsetClauseFetchExpressionLink");
        var index166 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OffsetClauseOffsetExpressionLinkList, row => row.Id, "OffsetClauseOffsetExpressionLink");
        var index167 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OptionClauseList, row => row.Id, "OptionClause");
        var index168 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OptionClauseQueryHintsItemList, row => row.Id, "OptionClauseQueryHintsItem");
        var index169 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OrderByClauseList, row => row.Id, "OrderByClause");
        var index170 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OrderByClauseOrderByElementsItemList, row => row.Id, "OrderByClauseOrderByElementsItem");
        var index171 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OutputClauseList, row => row.Id, "OutputClause");
        var index172 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OutputClauseIntoColumnsItemList, row => row.Id, "OutputClauseIntoColumnsItem");
        var index173 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OutputClauseIntoTargetLinkList, row => row.Id, "OutputClauseIntoTargetLink");
        var index174 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OutputClauseSelectElementsItemList, row => row.Id, "OutputClauseSelectElementsItem");
        var index175 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClauseList, row => row.Id, "OverClause");
        var index176 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClauseOrderByClauseLinkList, row => row.Id, "OverClauseOrderByClauseLink");
        var index177 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClausePartitionsItemList, row => row.Id, "OverClausePartitionsItem");
        var index178 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClauseWindowFrameClauseLinkList, row => row.Id, "OverClauseWindowFrameClauseLink");
        var index179 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClauseWindowNameLinkList, row => row.Id, "OverClauseWindowNameLink");
        var index180 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParameterizedDataTypeReferenceList, row => row.Id, "ParameterizedDataTypeReference");
        var index181 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParameterizedDataTypeReferenceParametersItemList, row => row.Id, "ParameterizedDataTypeReferenceParametersItem");
        var index182 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParameterlessCallList, row => row.Id, "ParameterlessCall");
        var index183 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParenthesisExpressionList, row => row.Id, "ParenthesisExpression");
        var index184 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParenthesisExpressionExpressionLinkList, row => row.Id, "ParenthesisExpressionExpressionLink");
        var index185 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParseCallList, row => row.Id, "ParseCall");
        var index186 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParseCallCultureLinkList, row => row.Id, "ParseCallCultureLink");
        var index187 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParseCallDataTypeLinkList, row => row.Id, "ParseCallDataTypeLink");
        var index188 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParseCallStringValueLinkList, row => row.Id, "ParseCallStringValueLink");
        var index189 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PivotedTableReferenceList, row => row.Id, "PivotedTableReference");
        var index190 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PivotedTableReferenceAggregateFunctionIdentifierLinkList, row => row.Id, "PivotedTableReferenceAggregateFunctionIdentifierLink");
        var index191 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PivotedTableReferenceInColumnsItemList, row => row.Id, "PivotedTableReferenceInColumnsItem");
        var index192 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PivotedTableReferencePivotColumnLinkList, row => row.Id, "PivotedTableReferencePivotColumnLink");
        var index193 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PivotedTableReferenceTableReferenceLinkList, row => row.Id, "PivotedTableReferenceTableReferenceLink");
        var index194 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PivotedTableReferenceValueColumnsItemList, row => row.Id, "PivotedTableReferenceValueColumnsItem");
        var index195 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PrimaryExpressionList, row => row.Id, "PrimaryExpression");
        var index196 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PrimaryExpressionCollationLinkList, row => row.Id, "PrimaryExpressionCollationLink");
        var index197 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QualifiedJoinList, row => row.Id, "QualifiedJoin");
        var index198 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QualifiedJoinSearchConditionLinkList, row => row.Id, "QualifiedJoinSearchConditionLink");
        var index199 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryDerivedTableList, row => row.Id, "QueryDerivedTable");
        var index200 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryDerivedTableQueryExpressionLinkList, row => row.Id, "QueryDerivedTableQueryExpressionLink");
        var index201 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryExpressionList, row => row.Id, "QueryExpression");
        var index202 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryExpressionOffsetClauseLinkList, row => row.Id, "QueryExpressionOffsetClauseLink");
        var index203 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryExpressionOrderByClauseLinkList, row => row.Id, "QueryExpressionOrderByClauseLink");
        var index204 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryParenthesisExpressionList, row => row.Id, "QueryParenthesisExpression");
        var index205 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryParenthesisExpressionQueryExpressionLinkList, row => row.Id, "QueryParenthesisExpressionQueryExpressionLink");
        var index206 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationList, row => row.Id, "QuerySpecification");
        var index207 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationFromClauseLinkList, row => row.Id, "QuerySpecificationFromClauseLink");
        var index208 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationGroupByClauseLinkList, row => row.Id, "QuerySpecificationGroupByClauseLink");
        var index209 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationHavingClauseLinkList, row => row.Id, "QuerySpecificationHavingClauseLink");
        var index210 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationSelectElementsItemList, row => row.Id, "QuerySpecificationSelectElementsItem");
        var index211 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationTopRowFilterLinkList, row => row.Id, "QuerySpecificationTopRowFilterLink");
        var index212 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationWhereClauseLinkList, row => row.Id, "QuerySpecificationWhereClauseLink");
        var index213 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationWindowClauseLinkList, row => row.Id, "QuerySpecificationWindowClauseLink");
        var index214 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RealLiteralList, row => row.Id, "RealLiteral");
        var index215 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RightFunctionCallList, row => row.Id, "RightFunctionCall");
        var index216 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RightFunctionCallParametersItemList, row => row.Id, "RightFunctionCallParametersItem");
        var index217 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RollupGroupingSpecificationList, row => row.Id, "RollupGroupingSpecification");
        var index218 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RollupGroupingSpecificationArgumentsItemList, row => row.Id, "RollupGroupingSpecificationArgumentsItem");
        var index219 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowValueList, row => row.Id, "RowValue");
        var index220 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowValueColumnValuesItemList, row => row.Id, "RowValueColumnValuesItem");
        var index221 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScalarExpressionList, row => row.Id, "ScalarExpression");
        var index222 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScalarSubqueryList, row => row.Id, "ScalarSubquery");
        var index223 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScalarSubqueryQueryExpressionLinkList, row => row.Id, "ScalarSubqueryQueryExpressionLink");
        var index224 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectFunctionTableReferenceList, row => row.Id, "SchemaObjectFunctionTableReference");
        var index225 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectFunctionTableReferenceParametersItemList, row => row.Id, "SchemaObjectFunctionTableReferenceParametersItem");
        var index226 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectFunctionTableReferenceSchemaObjectLinkList, row => row.Id, "SchemaObjectFunctionTableReferenceSchemaObjectLink");
        var index227 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectNameList, row => row.Id, "SchemaObjectName");
        var index228 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectNameBaseIdentifierLinkList, row => row.Id, "SchemaObjectNameBaseIdentifierLink");
        var index229 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectNameSchemaIdentifierLinkList, row => row.Id, "SchemaObjectNameSchemaIdentifierLink");
        var index230 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScriptObjectScalarFunctionList, row => row.Id, "ScriptObjectScalarFunction");
        var index231 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScriptObjectStoredProcedureList, row => row.Id, "ScriptObjectStoredProcedure");
        var index232 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScriptObjectTVFList, row => row.Id, "ScriptObjectTVF");
        var index233 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScriptObjectViewList, row => row.Id, "ScriptObjectView");
        var index234 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedCaseExpressionList, row => row.Id, "SearchedCaseExpression");
        var index235 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedCaseExpressionWhenClausesItemList, row => row.Id, "SearchedCaseExpressionWhenClausesItem");
        var index236 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedWhenClauseList, row => row.Id, "SearchedWhenClause");
        var index237 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedWhenClauseWhenExpressionLinkList, row => row.Id, "SearchedWhenClauseWhenExpressionLink");
        var index238 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectElementList, row => row.Id, "SelectElement");
        var index239 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectScalarExpressionList, row => row.Id, "SelectScalarExpression");
        var index240 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectScalarExpressionColumnNameLinkList, row => row.Id, "SelectScalarExpressionColumnNameLink");
        var index241 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectScalarExpressionExpressionLinkList, row => row.Id, "SelectScalarExpressionExpressionLink");
        var index242 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectStarExpressionList, row => row.Id, "SelectStarExpression");
        var index243 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectStarExpressionQualifierLinkList, row => row.Id, "SelectStarExpressionQualifierLink");
        var index244 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectStatementList, row => row.Id, "SelectStatement");
        var index245 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectStatementQueryExpressionLinkList, row => row.Id, "SelectStatementQueryExpressionLink");
        var index246 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetAssignmentList, row => row.Id, "SetAssignment");
        var index247 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetAssignmentTargetLinkList, row => row.Id, "SetAssignmentTargetLink");
        var index248 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetAssignmentValueLinkList, row => row.Id, "SetAssignmentValueLink");
        var index249 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetClauseList, row => row.Id, "SetClause");
        var index250 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetClauseAssignmentsItemList, row => row.Id, "SetClauseAssignmentsItem");
        var index251 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SimpleCaseExpressionList, row => row.Id, "SimpleCaseExpression");
        var index252 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SimpleCaseExpressionInputExpressionLinkList, row => row.Id, "SimpleCaseExpressionInputExpressionLink");
        var index253 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SimpleCaseExpressionWhenClausesItemList, row => row.Id, "SimpleCaseExpressionWhenClausesItem");
        var index254 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SimpleWhenClauseList, row => row.Id, "SimpleWhenClause");
        var index255 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SimpleWhenClauseWhenExpressionLinkList, row => row.Id, "SimpleWhenClauseWhenExpressionLink");
        var index256 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SqlDataTypeReferenceList, row => row.Id, "SqlDataTypeReference");
        var index257 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SqlHintList, row => row.Id, "SqlHint");
        var index258 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SqlHintArgumentsItemList, row => row.Id, "SqlHintArgumentsItem");
        var index259 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SqlHintKeywordsItemList, row => row.Id, "SqlHintKeywordsItem");
        var index260 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StatementWithCtesAndXmlNamespacesList, row => row.Id, "StatementWithCtesAndXmlNamespaces");
        var index261 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLinkList, row => row.Id, "StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink");
        var index262 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StoredProcedureContractList, row => row.Id, "StoredProcedureContract");
        var index263 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StoredProcedureContractOperationList, row => row.Id, "StoredProcedureContractOperation");
        var index264 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StoredProcedureResultColumnItemList, row => row.Id, "StoredProcedureResultColumnItem");
        var index265 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StoredProcedureResultRowsetItemList, row => row.Id, "StoredProcedureResultRowsetItem");
        var index266 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StringLiteralList, row => row.Id, "StringLiteral");
        var index267 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubqueryComparisonPredicateList, row => row.Id, "SubqueryComparisonPredicate");
        var index268 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubqueryComparisonPredicateExpressionLinkList, row => row.Id, "SubqueryComparisonPredicateExpressionLink");
        var index269 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubqueryComparisonPredicateSubqueryLinkList, row => row.Id, "SubqueryComparisonPredicateSubqueryLink");
        var index270 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceList, row => row.Id, "TableReference");
        var index271 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasList, row => row.Id, "TableReferenceWithAlias");
        var index272 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasAliasLinkList, row => row.Id, "TableReferenceWithAliasAliasLink");
        var index273 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasAndColumnsList, row => row.Id, "TableReferenceWithAliasAndColumns");
        var index274 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasAndColumnsColumnsItemList, row => row.Id, "TableReferenceWithAliasAndColumnsColumnsItem");
        var index275 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasTableHintsItemList, row => row.Id, "TableReferenceWithAliasTableHintsItem");
        var index276 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableSampleClauseList, row => row.Id, "TableSampleClause");
        var index277 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableSampleClauseRepeatSeedLinkList, row => row.Id, "TableSampleClauseRepeatSeedLink");
        var index278 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableSampleClauseSampleNumberLinkList, row => row.Id, "TableSampleClauseSampleNumberLink");
        var index279 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TopRowFilterList, row => row.Id, "TopRowFilter");
        var index280 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TopRowFilterExpressionLinkList, row => row.Id, "TopRowFilterExpressionLink");
        var index281 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformScriptList, row => row.Id, "TransformScript");
        var index282 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformScriptFunctionParametersItemList, row => row.Id, "TransformScriptFunctionParametersItem");
        var index283 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformScriptObjectIdentifierLinkList, row => row.Id, "TransformScriptObjectIdentifierLink");
        var index284 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformScriptSchemaIdentifierLinkList, row => row.Id, "TransformScriptSchemaIdentifierLink");
        var index285 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformScriptStatementLinkList, row => row.Id, "TransformScriptStatementLink");
        var index286 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformScriptViewColumnsItemList, row => row.Id, "TransformScriptViewColumnsItem");
        var index287 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TruncateStatementList, row => row.Id, "TruncateStatement");
        var index288 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TruncateStatementTargetLinkList, row => row.Id, "TruncateStatementTargetLink");
        var index289 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryCastCallList, row => row.Id, "TryCastCall");
        var index290 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryCastCallDataTypeLinkList, row => row.Id, "TryCastCallDataTypeLink");
        var index291 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryCastCallParameterLinkList, row => row.Id, "TryCastCallParameterLink");
        var index292 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallList, row => row.Id, "TryConvertCall");
        var index293 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallDataTypeLinkList, row => row.Id, "TryConvertCallDataTypeLink");
        var index294 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallParameterLinkList, row => row.Id, "TryConvertCallParameterLink");
        var index295 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallStyleLinkList, row => row.Id, "TryConvertCallStyleLink");
        var index296 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryParseCallList, row => row.Id, "TryParseCall");
        var index297 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryParseCallCultureLinkList, row => row.Id, "TryParseCallCultureLink");
        var index298 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryParseCallDataTypeLinkList, row => row.Id, "TryParseCallDataTypeLink");
        var index299 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryParseCallStringValueLinkList, row => row.Id, "TryParseCallStringValueLink");
        var index300 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TSqlStatementList, row => row.Id, "TSqlStatement");
        var index301 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnaryExpressionList, row => row.Id, "UnaryExpression");
        var index302 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnaryExpressionExpressionLinkList, row => row.Id, "UnaryExpressionExpressionLink");
        var index303 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnpivotedTableReferenceList, row => row.Id, "UnpivotedTableReference");
        var index304 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnpivotedTableReferenceInColumnsItemList, row => row.Id, "UnpivotedTableReferenceInColumnsItem");
        var index305 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnpivotedTableReferencePivotColumnLinkList, row => row.Id, "UnpivotedTableReferencePivotColumnLink");
        var index306 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnpivotedTableReferenceTableReferenceLinkList, row => row.Id, "UnpivotedTableReferenceTableReferenceLink");
        var index307 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnpivotedTableReferenceValueColumnLinkList, row => row.Id, "UnpivotedTableReferenceValueColumnLink");
        var index308 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnqualifiedJoinList, row => row.Id, "UnqualifiedJoin");
        var index309 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateStatementList, row => row.Id, "UpdateStatement");
        var index310 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateStatementFromClauseLinkList, row => row.Id, "UpdateStatementFromClauseLink");
        var index311 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateStatementSetClauseLinkList, row => row.Id, "UpdateStatementSetClauseLink");
        var index312 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateStatementTargetAliasLinkList, row => row.Id, "UpdateStatementTargetAliasLink");
        var index313 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateStatementTargetLinkList, row => row.Id, "UpdateStatementTargetLink");
        var index314 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UpdateStatementWhereClauseLinkList, row => row.Id, "UpdateStatementWhereClauseLink");
        var index315 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueExpressionList, row => row.Id, "ValueExpression");
        var index316 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhenClauseList, row => row.Id, "WhenClause");
        var index317 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhenClauseThenExpressionLinkList, row => row.Id, "WhenClauseThenExpressionLink");
        var index318 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhereClauseList, row => row.Id, "WhereClause");
        var index319 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhereClauseSearchConditionLinkList, row => row.Id, "WhereClauseSearchConditionLink");
        var index320 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowClauseList, row => row.Id, "WindowClause");
        var index321 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowClauseWindowDefinitionItemList, row => row.Id, "WindowClauseWindowDefinitionItem");
        var index322 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDefinitionList, row => row.Id, "WindowDefinition");
        var index323 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDefinitionOrderByClauseLinkList, row => row.Id, "WindowDefinitionOrderByClauseLink");
        var index324 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDefinitionPartitionsItemList, row => row.Id, "WindowDefinitionPartitionsItem");
        var index325 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDefinitionRefWindowNameLinkList, row => row.Id, "WindowDefinitionRefWindowNameLink");
        var index326 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDefinitionWindowFrameClauseLinkList, row => row.Id, "WindowDefinitionWindowFrameClauseLink");
        var index327 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDefinitionWindowNameLinkList, row => row.Id, "WindowDefinitionWindowNameLink");
        var index328 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDelimiterList, row => row.Id, "WindowDelimiter");
        var index329 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowDelimiterOffsetValueLinkList, row => row.Id, "WindowDelimiterOffsetValueLink");
        var index330 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowFrameClauseList, row => row.Id, "WindowFrameClause");
        var index331 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowFrameClauseBottomLinkList, row => row.Id, "WindowFrameClauseBottomLink");
        var index332 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowFrameClauseTopLinkList, row => row.Id, "WindowFrameClauseTopLink");
        var index333 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WithCtesAndXmlNamespacesList, row => row.Id, "WithCtesAndXmlNamespaces");
        var index334 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WithCtesAndXmlNamespacesCommonTableExpressionsItemList, row => row.Id, "WithCtesAndXmlNamespacesCommonTableExpressionsItem");
        var index335 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WithCtesAndXmlNamespacesXmlNamespacesLinkList, row => row.Id, "WithCtesAndXmlNamespacesXmlNamespacesLink");
        var index336 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesList, row => row.Id, "XmlNamespaces");
        var index337 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesAliasElementList, row => row.Id, "XmlNamespacesAliasElement");
        var index338 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesAliasElementIdentifierLinkList, row => row.Id, "XmlNamespacesAliasElementIdentifierLink");
        var index339 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesDefaultElementList, row => row.Id, "XmlNamespacesDefaultElement");
        var index340 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesElementList, row => row.Id, "XmlNamespacesElement");
        var index341 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesElementStringLinkList, row => row.Id, "XmlNamespacesElementStringLink");
        var index342 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNamespacesXmlNamespacesElementsItemList, row => row.Id, "XmlNamespacesXmlNamespacesElementsItem");
        var index343 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNodesTableReferenceList, row => row.Id, "XmlNodesTableReference");
        var index344 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNodesTableReferenceTargetExpressionLinkList, row => row.Id, "XmlNodesTableReferenceTargetExpressionLink");
        var index345 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XmlNodesTableReferenceXQueryStringLinkList, row => row.Id, "XmlNodesTableReferenceXQueryStringLink");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "AtTimeZoneCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("AtTimeZoneCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AtTimeZoneCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AtTimeZoneCall, row.AtTimeZoneCall.Id, index0, "AtTimeZoneCallDateValueLink.AtTimeZoneCall");
                target.RelationshipIds.Add("AtTimeZoneCallId", row.AtTimeZoneCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "AtTimeZoneCallDateValueLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("AtTimeZoneCallDateValueLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AtTimeZoneCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AtTimeZoneCall, row.AtTimeZoneCall.Id, index0, "AtTimeZoneCallTimeZoneLink.AtTimeZoneCall");
                target.RelationshipIds.Add("AtTimeZoneCallId", row.AtTimeZoneCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "AtTimeZoneCallTimeZoneLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("AtTimeZoneCallTimeZoneLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryExpressionType is not null)
                target.Values.Add("BinaryExpressionType", row.BinaryExpressionType);
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BinaryExpression.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryExpression, row.BinaryExpression.Id, index3, "BinaryExpressionFirstExpressionLink.BinaryExpression");
                target.RelationshipIds.Add("BinaryExpressionId", row.BinaryExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BinaryExpressionFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryExpression, row.BinaryExpression.Id, index3, "BinaryExpressionSecondExpressionLink.BinaryExpression");
                target.RelationshipIds.Add("BinaryExpressionId", row.BinaryExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BinaryExpressionSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IsLargeObject is not null)
                target.Values.Add("IsLargeObject", row.IsLargeObject);
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "BinaryLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.All is not null)
                target.Values.Add("All", row.All);
            if (row.BinaryQueryExpressionType is not null)
                target.Values.Add("BinaryQueryExpressionType", row.BinaryQueryExpressionType);
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "BinaryQueryExpression.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryQueryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryQueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryQueryExpression, row.BinaryQueryExpression.Id, index7, "BinaryQueryExpressionFirstQueryExpressionLink.BinaryQueryExpression");
                target.RelationshipIds.Add("BinaryQueryExpressionId", row.BinaryQueryExpression.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "BinaryQueryExpressionFirstQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryQueryExpressionFirstQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryQueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryQueryExpression, row.BinaryQueryExpression.Id, index7, "BinaryQueryExpressionSecondQueryExpressionLink.BinaryQueryExpression");
                target.RelationshipIds.Add("BinaryQueryExpressionId", row.BinaryQueryExpression.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "BinaryQueryExpressionSecondQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryQueryExpressionSecondQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryExpressionType is not null)
                target.Values.Add("BinaryExpressionType", row.BinaryExpressionType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanBinaryExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanBinaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanBinaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanBinaryExpression, row.BooleanBinaryExpression.Id, index10, "BooleanBinaryExpressionFirstExpressionLink.BooleanBinaryExpression");
                target.RelationshipIds.Add("BooleanBinaryExpressionId", row.BooleanBinaryExpression.Id);
            }

            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanBinaryExpressionFirstExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanBinaryExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanBinaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanBinaryExpression, row.BooleanBinaryExpression.Id, index10, "BooleanBinaryExpressionSecondExpressionLink.BooleanBinaryExpression");
                target.RelationshipIds.Add("BooleanBinaryExpressionId", row.BooleanBinaryExpression.Id);
            }

            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanBinaryExpressionSecondExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanBinaryExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonType is not null)
                target.Values.Add("ComparisonType", row.ComparisonType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanComparisonExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanComparisonExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanComparisonExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanComparisonExpression, row.BooleanComparisonExpression.Id, index13, "BooleanComparisonExpressionFirstExpressionLink.BooleanComparisonExpression");
                target.RelationshipIds.Add("BooleanComparisonExpressionId", row.BooleanComparisonExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BooleanComparisonExpressionFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanComparisonExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanComparisonExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanComparisonExpression, row.BooleanComparisonExpression.Id, index13, "BooleanComparisonExpressionSecondExpressionLink.BooleanComparisonExpression");
                target.RelationshipIds.Add("BooleanComparisonExpressionId", row.BooleanComparisonExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BooleanComparisonExpressionSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanComparisonExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("BooleanExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IsNot is not null)
                target.Values.Add("IsNot", row.IsNot);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanIsNullExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanIsNullExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanIsNullExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanIsNullExpression, row.BooleanIsNullExpression.Id, index17, "BooleanIsNullExpressionExpressionLink.BooleanIsNullExpression");
                target.RelationshipIds.Add("BooleanIsNullExpressionId", row.BooleanIsNullExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BooleanIsNullExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanIsNullExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanNotExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanNotExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanNotExpressionExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.BooleanNotExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanNotExpression, row.BooleanNotExpression.Id, index19, "BooleanNotExpressionExpressionLink.BooleanNotExpression");
                target.RelationshipIds.Add("BooleanNotExpressionId", row.BooleanNotExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanNotExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanParenthesisExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanParenthesisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanParenthesisExpressionExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.BooleanParenthesisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanParenthesisExpression, row.BooleanParenthesisExpression.Id, index21, "BooleanParenthesisExpressionExpressionLink.BooleanParenthesisExpression");
                target.RelationshipIds.Add("BooleanParenthesisExpressionId", row.BooleanParenthesisExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanParenthesisExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TernaryExpressionType is not null)
                target.Values.Add("TernaryExpressionType", row.TernaryExpressionType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "BooleanTernaryExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanTernaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanTernaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanTernaryExpression, row.BooleanTernaryExpression.Id, index23, "BooleanTernaryExpressionFirstExpressionLink.BooleanTernaryExpression");
                target.RelationshipIds.Add("BooleanTernaryExpressionId", row.BooleanTernaryExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BooleanTernaryExpressionFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanTernaryExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanTernaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanTernaryExpression, row.BooleanTernaryExpression.Id, index23, "BooleanTernaryExpressionSecondExpressionLink.BooleanTernaryExpression");
                target.RelationshipIds.Add("BooleanTernaryExpressionId", row.BooleanTernaryExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BooleanTernaryExpressionSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanTernaryExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanTernaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanTernaryExpression, row.BooleanTernaryExpression.Id, index23, "BooleanTernaryExpressionThirdExpressionLink.BooleanTernaryExpression");
                target.RelationshipIds.Add("BooleanTernaryExpressionId", row.BooleanTernaryExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "BooleanTernaryExpressionThirdExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanTernaryExpressionThirdExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CallTarget").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "CaseExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CaseExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CaseExpression, row.CaseExpression.Id, index28, "CaseExpressionElseExpressionLink.CaseExpression");
                target.RelationshipIds.Add("CaseExpressionId", row.CaseExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "CaseExpressionElseExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CaseExpressionElseExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "CastCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CastCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CastCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CastCall, row.CastCall.Id, index30, "CastCallDataTypeLink.CastCall");
                target.RelationshipIds.Add("CastCallId", row.CastCall.Id);
            }

            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "CastCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("CastCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CastCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CastCall, row.CastCall.Id, index30, "CastCallParameterLink.CastCall");
                target.RelationshipIds.Add("CastCallId", row.CastCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "CastCallParameterLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CastCallParameterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "CoalesceExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CoalesceExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CoalesceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CoalesceExpression, row.CoalesceExpression.Id, index33, "CoalesceExpressionExpressionsItem.CoalesceExpression");
                target.RelationshipIds.Add("CoalesceExpressionId", row.CoalesceExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "CoalesceExpressionExpressionsItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CoalesceExpressionExpressionsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnType is not null)
                target.Values.Add("ColumnType", row.ColumnType);
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ColumnReferenceExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnReferenceExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "ColumnReferenceExpressionMultiPartIdentifierLink.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index150, "ColumnReferenceExpressionMultiPartIdentifierLink.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnReferenceExpressionMultiPartIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CommonTableExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index37, "CommonTableExpressionColumnsItem.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "CommonTableExpressionColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("CommonTableExpressionColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index37, "CommonTableExpressionExpressionNameLink.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "CommonTableExpressionExpressionNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("CommonTableExpressionExpressionNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index37, "CommonTableExpressionQueryExpressionLink.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "CommonTableExpressionQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CommonTableExpressionQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "CompositeGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("CompositeGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CompositeGroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CompositeGroupingSpecification, row.CompositeGroupingSpecification.Id, index41, "CompositeGroupingSpecificationItemsItem.CompositeGroupingSpecification");
                target.RelationshipIds.Add("CompositeGroupingSpecificationId", row.CompositeGroupingSpecification.Id);
            }

            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "CompositeGroupingSpecificationItemsItem.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("CompositeGroupingSpecificationItemsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ConvertCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ConvertCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConvertCall, row.ConvertCall.Id, index43, "ConvertCallDataTypeLink.ConvertCall");
                target.RelationshipIds.Add("ConvertCallId", row.ConvertCall.Id);
            }

            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "ConvertCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("ConvertCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConvertCall, row.ConvertCall.Id, index43, "ConvertCallParameterLink.ConvertCall");
                target.RelationshipIds.Add("ConvertCallId", row.ConvertCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ConvertCallParameterLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ConvertCallParameterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConvertCall, row.ConvertCall.Id, index43, "ConvertCallStyleLink.ConvertCall");
                target.RelationshipIds.Add("ConvertCallId", row.ConvertCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ConvertCallStyleLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ConvertCallStyleLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "CubeGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("CubeGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CubeGroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CubeGroupingSpecification, row.CubeGroupingSpecification.Id, index47, "CubeGroupingSpecificationArgumentsItem.CubeGroupingSpecification");
                target.RelationshipIds.Add("CubeGroupingSpecificationId", row.CubeGroupingSpecification.Id);
            }

            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "CubeGroupingSpecificationArgumentsItem.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("CubeGroupingSpecificationArgumentsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("DataTypeReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "DataTypeReferenceNameLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "DataTypeReferenceNameLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("DataTypeReferenceNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtesAndXmlNamespaces, row.StatementWithCtesAndXmlNamespaces.Id, index260, "DeleteStatement.StatementWithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("StatementWithCtesAndXmlNamespacesId", row.StatementWithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("DeleteStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DeleteStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DeleteStatement, row.DeleteStatement.Id, index51, "DeleteStatementFromClauseLink.DeleteStatement");
                target.RelationshipIds.Add("DeleteStatementId", row.DeleteStatement.Id);
            }

            if (row.FromClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromClause, row.FromClause.Id, index64, "DeleteStatementFromClauseLink.FromClause");
                target.RelationshipIds.Add("FromClauseId", row.FromClause.Id);
            }

            instance.GetOrCreateEntityRecords("DeleteStatementFromClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DeleteStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DeleteStatement, row.DeleteStatement.Id, index51, "DeleteStatementTargetLink.DeleteStatement");
                target.RelationshipIds.Add("DeleteStatementId", row.DeleteStatement.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "DeleteStatementTargetLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("DeleteStatementTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DeleteStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DeleteStatement, row.DeleteStatement.Id, index51, "DeleteStatementWhereClauseLink.DeleteStatement");
                target.RelationshipIds.Add("DeleteStatementId", row.DeleteStatement.Id);
            }

            if (row.WhereClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhereClause, row.WhereClause.Id, index318, "DeleteStatementWhereClauseLink.WhereClause");
                target.RelationshipIds.Add("WhereClauseId", row.WhereClause.Id);
            }

            instance.GetOrCreateEntityRecords("DeleteStatementWhereClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index55))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IsNot is not null)
                target.Values.Add("IsNot", row.IsNot);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "DistinctPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("DistinctPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index56))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DistinctPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DistinctPredicate, row.DistinctPredicate.Id, index55, "DistinctPredicateFirstExpressionLink.DistinctPredicate");
                target.RelationshipIds.Add("DistinctPredicateId", row.DistinctPredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "DistinctPredicateFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("DistinctPredicateFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index57))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DistinctPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DistinctPredicate, row.DistinctPredicate.Id, index55, "DistinctPredicateSecondExpressionLink.DistinctPredicate");
                target.RelationshipIds.Add("DistinctPredicateId", row.DistinctPredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "DistinctPredicateSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("DistinctPredicateSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index58))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "ExistsPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ExistsPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index59))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExistsPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExistsPredicate, row.ExistsPredicate.Id, index58, "ExistsPredicateSubqueryLink.ExistsPredicate");
                target.RelationshipIds.Add("ExistsPredicateId", row.ExistsPredicate.Id);
            }

            if (row.ScalarSubquery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarSubquery, row.ScalarSubquery.Id, index222, "ExistsPredicateSubqueryLink.ScalarSubquery");
                target.RelationshipIds.Add("ScalarSubqueryId", row.ScalarSubquery.Id);
            }

            instance.GetOrCreateEntityRecords("ExistsPredicateSubqueryLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index60))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DistributedAggregation is not null)
                target.Values.Add("DistributedAggregation", row.DistributedAggregation);
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "ExpressionGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index61))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExpressionGroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExpressionGroupingSpecification, row.ExpressionGroupingSpecification.Id, index60, "ExpressionGroupingSpecificationExpressionLink.ExpressionGroupingSpecification");
                target.RelationshipIds.Add("ExpressionGroupingSpecificationId", row.ExpressionGroupingSpecification.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ExpressionGroupingSpecificationExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionGroupingSpecificationExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index62))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SortOrder is not null)
                target.Values.Add("SortOrder", row.SortOrder);
            instance.GetOrCreateEntityRecords("ExpressionWithSortOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index63))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExpressionWithSortOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExpressionWithSortOrder, row.ExpressionWithSortOrder.Id, index62, "ExpressionWithSortOrderExpressionLink.ExpressionWithSortOrder");
                target.RelationshipIds.Add("ExpressionWithSortOrderId", row.ExpressionWithSortOrder.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ExpressionWithSortOrderExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionWithSortOrderExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index64))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("FromClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index65))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.FromClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromClause, row.FromClause.Id, index64, "FromClauseTableReferencesItem.FromClause");
                target.RelationshipIds.Add("FromClauseId", row.FromClause.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "FromClauseTableReferencesItem.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("FromClauseTableReferencesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index66))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FullTextFunctionType is not null)
                target.Values.Add("FullTextFunctionType", row.FullTextFunctionType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "FullTextPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index67))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "FullTextPredicateColumnsItem.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.FullTextPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FullTextPredicate, row.FullTextPredicate.Id, index66, "FullTextPredicateColumnsItem.FullTextPredicate");
                target.RelationshipIds.Add("FullTextPredicateId", row.FullTextPredicate.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextPredicateColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index68))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FullTextPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FullTextPredicate, row.FullTextPredicate.Id, index66, "FullTextPredicateValueLink.FullTextPredicate");
                target.RelationshipIds.Add("FullTextPredicateId", row.FullTextPredicate.Id);
            }

            if (row.ValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueExpression, row.ValueExpression.Id, index315, "FullTextPredicateValueLink.ValueExpression");
                target.RelationshipIds.Add("ValueExpressionId", row.ValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextPredicateValueLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index69))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FullTextFunctionType is not null)
                target.Values.Add("FullTextFunctionType", row.FullTextFunctionType);
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "FullTextTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index70))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "FullTextTableReferenceColumnsItem.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.FullTextTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FullTextTableReference, row.FullTextTableReference.Id, index69, "FullTextTableReferenceColumnsItem.FullTextTableReference");
                target.RelationshipIds.Add("FullTextTableReferenceId", row.FullTextTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextTableReferenceColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index71))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FullTextTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FullTextTableReference, row.FullTextTableReference.Id, index69, "FullTextTableReferenceSearchConditionLink.FullTextTableReference");
                target.RelationshipIds.Add("FullTextTableReferenceId", row.FullTextTableReference.Id);
            }

            if (row.ValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueExpression, row.ValueExpression.Id, index315, "FullTextTableReferenceSearchConditionLink.ValueExpression");
                target.RelationshipIds.Add("ValueExpressionId", row.ValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextTableReferenceSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index72))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FullTextTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FullTextTableReference, row.FullTextTableReference.Id, index69, "FullTextTableReferenceTableNameLink.FullTextTableReference");
                target.RelationshipIds.Add("FullTextTableReferenceId", row.FullTextTableReference.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "FullTextTableReferenceTableNameLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("FullTextTableReferenceTableNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index73))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UniqueRowFilter is not null)
                target.Values.Add("UniqueRowFilter", row.UniqueRowFilter);
            if (row.WithArrayWrapper is not null)
                target.Values.Add("WithArrayWrapper", row.WithArrayWrapper);
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "FunctionCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index74))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CallTarget is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CallTarget, row.CallTarget.Id, index27, "FunctionCallCallTargetLink.CallTarget");
                target.RelationshipIds.Add("CallTargetId", row.CallTarget.Id);
            }

            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index73, "FunctionCallCallTargetLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallCallTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index75))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index73, "FunctionCallFunctionNameLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "FunctionCallFunctionNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallFunctionNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index76))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index73, "FunctionCallOverClauseLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index175, "FunctionCallOverClauseLink.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallOverClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index77))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index73, "FunctionCallParametersItem.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "FunctionCallParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index78))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index73, "FunctionCallWithinGroupOrderByClauseLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index169, "FunctionCallWithinGroupOrderByClauseLink.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallWithinGroupOrderByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index79))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "GlobalFunctionTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalFunctionTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index80))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GlobalFunctionTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GlobalFunctionTableReference, row.GlobalFunctionTableReference.Id, index79, "GlobalFunctionTableReferenceNameLink.GlobalFunctionTableReference");
                target.RelationshipIds.Add("GlobalFunctionTableReferenceId", row.GlobalFunctionTableReference.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "GlobalFunctionTableReferenceNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalFunctionTableReferenceNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index81))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.GlobalFunctionTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GlobalFunctionTableReference, row.GlobalFunctionTableReference.Id, index79, "GlobalFunctionTableReferenceParametersItem.GlobalFunctionTableReference");
                target.RelationshipIds.Add("GlobalFunctionTableReferenceId", row.GlobalFunctionTableReference.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "GlobalFunctionTableReferenceParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalFunctionTableReferenceParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index82))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.ValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueExpression, row.ValueExpression.Id, index315, "GlobalVariableExpression.ValueExpression");
                target.RelationshipIds.Add("ValueExpressionId", row.ValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalVariableExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index83))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "GrandTotalGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("GrandTotalGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index84))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.All is not null)
                target.Values.Add("All", row.All);
            if (row.GroupByOption is not null)
                target.Values.Add("GroupByOption", row.GroupByOption);
            instance.GetOrCreateEntityRecords("GroupByClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index85))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.GroupByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupByClause, row.GroupByClause.Id, index84, "GroupByClauseGroupingSpecificationsItem.GroupByClause");
                target.RelationshipIds.Add("GroupByClauseId", row.GroupByClause.Id);
            }

            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "GroupByClauseGroupingSpecificationsItem.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("GroupByClauseGroupingSpecificationsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index86))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "GroupingSetsGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("GroupingSetsGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index87))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.GroupingSetsGroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSetsGroupingSpecification, row.GroupingSetsGroupingSpecification.Id, index86, "GroupingSetsGroupingSpecificationSetsItem.GroupingSetsGroupingSpecification");
                target.RelationshipIds.Add("GroupingSetsGroupingSpecificationId", row.GroupingSetsGroupingSpecification.Id);
            }

            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "GroupingSetsGroupingSpecificationSetsItem.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("GroupingSetsGroupingSpecificationSetsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index88))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("GroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index89))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("HavingClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index90))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "HavingClauseSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.HavingClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HavingClause, row.HavingClause.Id, index89, "HavingClauseSearchConditionLink.HavingClause");
                target.RelationshipIds.Add("HavingClauseId", row.HavingClause.Id);
            }

            instance.GetOrCreateEntityRecords("HavingClauseSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index91))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QuoteType is not null)
                target.Values.Add("QuoteType", row.QuoteType);
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            instance.GetOrCreateEntityRecords("Identifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index92))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            instance.GetOrCreateEntityRecords("IdentifierOrValueExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index93))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "IdentifierOrValueExpressionIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.IdentifierOrValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IdentifierOrValueExpression, row.IdentifierOrValueExpression.Id, index92, "IdentifierOrValueExpressionIdentifierLink.IdentifierOrValueExpression");
                target.RelationshipIds.Add("IdentifierOrValueExpressionId", row.IdentifierOrValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IdentifierOrValueExpressionIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index94))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "IIfCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index95))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IIfCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IIfCall, row.IIfCall.Id, index94, "IIfCallElseExpressionLink.IIfCall");
                target.RelationshipIds.Add("IIfCallId", row.IIfCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "IIfCallElseExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCallElseExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index96))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "IIfCallPredicateLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.IIfCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IIfCall, row.IIfCall.Id, index94, "IIfCallPredicateLink.IIfCall");
                target.RelationshipIds.Add("IIfCallId", row.IIfCall.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCallPredicateLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index97))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IIfCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IIfCall, row.IIfCall.Id, index94, "IIfCallThenExpressionLink.IIfCall");
                target.RelationshipIds.Add("IIfCallId", row.IIfCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "IIfCallThenExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCallThenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index98))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index273, "InlineDerivedTable.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("InlineDerivedTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index99))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.InlineDerivedTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InlineDerivedTable, row.InlineDerivedTable.Id, index98, "InlineDerivedTableRowValuesItem.InlineDerivedTable");
                target.RelationshipIds.Add("InlineDerivedTableId", row.InlineDerivedTable.Id);
            }

            if (row.RowValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowValue, row.RowValue.Id, index219, "InlineDerivedTableRowValuesItem.RowValue");
                target.RelationshipIds.Add("RowValueId", row.RowValue.Id);
            }

            instance.GetOrCreateEntityRecords("InlineDerivedTableRowValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index100))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NotDefined is not null)
                target.Values.Add("NotDefined", row.NotDefined);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "InPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index101))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InPredicate, row.InPredicate.Id, index100, "InPredicateExpressionLink.InPredicate");
                target.RelationshipIds.Add("InPredicateId", row.InPredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "InPredicateExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicateExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index102))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InPredicate, row.InPredicate.Id, index100, "InPredicateSubqueryLink.InPredicate");
                target.RelationshipIds.Add("InPredicateId", row.InPredicate.Id);
            }

            if (row.ScalarSubquery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarSubquery, row.ScalarSubquery.Id, index222, "InPredicateSubqueryLink.ScalarSubquery");
                target.RelationshipIds.Add("ScalarSubqueryId", row.ScalarSubquery.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicateSubqueryLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index103))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.InPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InPredicate, row.InPredicate.Id, index100, "InPredicateValuesItem.InPredicate");
                target.RelationshipIds.Add("InPredicateId", row.InPredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "InPredicateValuesItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicateValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index104))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InsertSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertSource, row.InsertSource.Id, index106, "InsertQuerySource.InsertSource");
                target.RelationshipIds.Add("InsertSourceId", row.InsertSource.Id);
            }

            instance.GetOrCreateEntityRecords("InsertQuerySource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index105))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InsertQuerySource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertQuerySource, row.InsertQuerySource.Id, index104, "InsertQuerySourceQueryExpressionLink.InsertQuerySource");
                target.RelationshipIds.Add("InsertQuerySourceId", row.InsertQuerySource.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "InsertQuerySourceQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InsertQuerySourceQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index106))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("InsertSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index107))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtesAndXmlNamespaces, row.StatementWithCtesAndXmlNamespaces.Id, index260, "InsertStatement.StatementWithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("StatementWithCtesAndXmlNamespacesId", row.StatementWithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("InsertStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index108))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "InsertStatementColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.InsertStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertStatement, row.InsertStatement.Id, index107, "InsertStatementColumnsItem.InsertStatement");
                target.RelationshipIds.Add("InsertStatementId", row.InsertStatement.Id);
            }

            instance.GetOrCreateEntityRecords("InsertStatementColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index109))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InsertSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertSource, row.InsertSource.Id, index106, "InsertStatementSourceLink.InsertSource");
                target.RelationshipIds.Add("InsertSourceId", row.InsertSource.Id);
            }

            if (row.InsertStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertStatement, row.InsertStatement.Id, index107, "InsertStatementSourceLink.InsertStatement");
                target.RelationshipIds.Add("InsertStatementId", row.InsertStatement.Id);
            }

            instance.GetOrCreateEntityRecords("InsertStatementSourceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index110))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InsertStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertStatement, row.InsertStatement.Id, index107, "InsertStatementTargetLink.InsertStatement");
                target.RelationshipIds.Add("InsertStatementId", row.InsertStatement.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "InsertStatementTargetLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("InsertStatementTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index111))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InsertSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertSource, row.InsertSource.Id, index106, "InsertValuesSource.InsertSource");
                target.RelationshipIds.Add("InsertSourceId", row.InsertSource.Id);
            }

            instance.GetOrCreateEntityRecords("InsertValuesSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index112))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.InsertValuesSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InsertValuesSource, row.InsertValuesSource.Id, index111, "InsertValuesSourceRowValuesItem.InsertValuesSource");
                target.RelationshipIds.Add("InsertValuesSourceId", row.InsertValuesSource.Id);
            }

            if (row.RowValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowValue, row.RowValue.Id, index219, "InsertValuesSourceRowValuesItem.RowValue");
                target.RelationshipIds.Add("RowValueId", row.RowValue.Id);
            }

            instance.GetOrCreateEntityRecords("InsertValuesSourceRowValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index113))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "IntegerLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("IntegerLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index114))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "JoinParenthesisTableReference.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinParenthesisTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index115))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinParenthesisTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinParenthesisTableReference, row.JoinParenthesisTableReference.Id, index114, "JoinParenthesisTableReferenceJoinLink.JoinParenthesisTableReference");
                target.RelationshipIds.Add("JoinParenthesisTableReferenceId", row.JoinParenthesisTableReference.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "JoinParenthesisTableReferenceJoinLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinParenthesisTableReferenceJoinLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index116))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "JoinTableReference.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index117))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index116, "JoinTableReferenceFirstTableReferenceLink.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "JoinTableReferenceFirstTableReferenceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinTableReferenceFirstTableReferenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index118))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index116, "JoinTableReferenceSecondTableReferenceLink.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "JoinTableReferenceSecondTableReferenceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinTableReferenceSecondTableReferenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index119))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "LeftFunctionCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LeftFunctionCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index120))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.LeftFunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LeftFunctionCall, row.LeftFunctionCall.Id, index119, "LeftFunctionCallParametersItem.LeftFunctionCall");
                target.RelationshipIds.Add("LeftFunctionCallId", row.LeftFunctionCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "LeftFunctionCallParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LeftFunctionCallParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index121))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NotDefined is not null)
                target.Values.Add("NotDefined", row.NotDefined);
            if (row.OdbcEscape is not null)
                target.Values.Add("OdbcEscape", row.OdbcEscape);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "LikePredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index122))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LikePredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LikePredicate, row.LikePredicate.Id, index121, "LikePredicateEscapeExpressionLink.LikePredicate");
                target.RelationshipIds.Add("LikePredicateId", row.LikePredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "LikePredicateEscapeExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicateEscapeExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index123))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LikePredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LikePredicate, row.LikePredicate.Id, index121, "LikePredicateFirstExpressionLink.LikePredicate");
                target.RelationshipIds.Add("LikePredicateId", row.LikePredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "LikePredicateFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicateFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index124))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LikePredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LikePredicate, row.LikePredicate.Id, index121, "LikePredicateSecondExpressionLink.LikePredicate");
                target.RelationshipIds.Add("LikePredicateId", row.LikePredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "LikePredicateSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicateSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index125))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.ValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueExpression, row.ValueExpression.Id, index315, "Literal.ValueExpression");
                target.RelationshipIds.Add("ValueExpressionId", row.ValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("Literal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index126))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "MaxLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("MaxLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index127))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MergeAction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index128))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeAction, row.MergeAction.Id, index127, "MergeDeleteAction.MergeAction");
                target.RelationshipIds.Add("MergeActionId", row.MergeAction.Id);
            }

            instance.GetOrCreateEntityRecords("MergeDeleteAction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index129))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeAction, row.MergeAction.Id, index127, "MergeInsertAction.MergeAction");
                target.RelationshipIds.Add("MergeActionId", row.MergeAction.Id);
            }

            instance.GetOrCreateEntityRecords("MergeInsertAction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index130))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "MergeInsertActionColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.MergeInsertAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeInsertAction, row.MergeInsertAction.Id, index129, "MergeInsertActionColumnsItem.MergeInsertAction");
                target.RelationshipIds.Add("MergeInsertActionId", row.MergeInsertAction.Id);
            }

            instance.GetOrCreateEntityRecords("MergeInsertActionColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index131))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.MergeInsertAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeInsertAction, row.MergeInsertAction.Id, index129, "MergeInsertActionValuesItem.MergeInsertAction");
                target.RelationshipIds.Add("MergeInsertActionId", row.MergeInsertAction.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "MergeInsertActionValuesItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("MergeInsertActionValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index132))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeWhenClause, row.MergeWhenClause.Id, index147, "MergeMatchedWhenClause.MergeWhenClause");
                target.RelationshipIds.Add("MergeWhenClauseId", row.MergeWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeMatchedWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index133))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeWhenClause, row.MergeWhenClause.Id, index147, "MergeNotMatchedBySourceWhenClause.MergeWhenClause");
                target.RelationshipIds.Add("MergeWhenClauseId", row.MergeWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeNotMatchedBySourceWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index134))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeWhenClause, row.MergeWhenClause.Id, index147, "MergeNotMatchedByTargetWhenClause.MergeWhenClause");
                target.RelationshipIds.Add("MergeWhenClauseId", row.MergeWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeNotMatchedByTargetWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index135))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtesAndXmlNamespaces, row.StatementWithCtesAndXmlNamespaces.Id, index260, "MergeStatement.StatementWithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("StatementWithCtesAndXmlNamespacesId", row.StatementWithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index136))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementOptionClauseLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.OptionClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OptionClause, row.OptionClause.Id, index167, "MergeStatementOptionClauseLink.OptionClause");
                target.RelationshipIds.Add("OptionClauseId", row.OptionClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementOptionClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index137))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementOutputClauseLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.OutputClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutputClause, row.OutputClause.Id, index171, "MergeStatementOutputClauseLink.OutputClause");
                target.RelationshipIds.Add("OutputClauseId", row.OutputClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementOutputClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index138))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "MergeStatementSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementSearchConditionLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index139))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementSourceLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "MergeStatementSourceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementSourceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index140))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "MergeStatementTargetAliasLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementTargetAliasLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementTargetAliasLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index141))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementTargetHintsItem.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.SqlHint is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SqlHint, row.SqlHint.Id, index257, "MergeStatementTargetHintsItem.SqlHint");
                target.RelationshipIds.Add("SqlHintId", row.SqlHint.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementTargetHintsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index142))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementTargetLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "MergeStatementTargetLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index143))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementTopRowFilterLink.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.TopRowFilter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TopRowFilter, row.TopRowFilter.Id, index279, "MergeStatementTopRowFilterLink.TopRowFilter");
                target.RelationshipIds.Add("TopRowFilterId", row.TopRowFilter.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementTopRowFilterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index144))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeStatement, row.MergeStatement.Id, index135, "MergeStatementWhenClausesItem.MergeStatement");
                target.RelationshipIds.Add("MergeStatementId", row.MergeStatement.Id);
            }

            if (row.MergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeWhenClause, row.MergeWhenClause.Id, index147, "MergeStatementWhenClausesItem.MergeWhenClause");
                target.RelationshipIds.Add("MergeWhenClauseId", row.MergeWhenClause.Id);
            }

            if (row.PreviousMergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousMergeWhenClause, row.PreviousMergeWhenClause.Id, index144, "MergeStatementWhenClausesItem.PreviousMergeWhenClause");
                target.RelationshipIds.Add("PreviousMergeWhenClauseId", row.PreviousMergeWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeStatementWhenClausesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index145))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeAction, row.MergeAction.Id, index127, "MergeUpdateAction.MergeAction");
                target.RelationshipIds.Add("MergeActionId", row.MergeAction.Id);
            }

            instance.GetOrCreateEntityRecords("MergeUpdateAction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index146))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeUpdateAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeUpdateAction, row.MergeUpdateAction.Id, index145, "MergeUpdateActionSetClauseLink.MergeUpdateAction");
                target.RelationshipIds.Add("MergeUpdateActionId", row.MergeUpdateAction.Id);
            }

            if (row.SetClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetClause, row.SetClause.Id, index249, "MergeUpdateActionSetClauseLink.SetClause");
                target.RelationshipIds.Add("SetClauseId", row.SetClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeUpdateActionSetClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index147))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MergeWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index148))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MergeAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeAction, row.MergeAction.Id, index127, "MergeWhenClauseActionLink.MergeAction");
                target.RelationshipIds.Add("MergeActionId", row.MergeAction.Id);
            }

            if (row.MergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeWhenClause, row.MergeWhenClause.Id, index147, "MergeWhenClauseActionLink.MergeWhenClause");
                target.RelationshipIds.Add("MergeWhenClauseId", row.MergeWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeWhenClauseActionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index149))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "MergeWhenClauseSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.MergeWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MergeWhenClause, row.MergeWhenClause.Id, index147, "MergeWhenClauseSearchConditionLink.MergeWhenClause");
                target.RelationshipIds.Add("MergeWhenClauseId", row.MergeWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("MergeWhenClauseSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index150))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Count is not null)
                target.Values.Add("Count", row.Count);
            instance.GetOrCreateEntityRecords("MultiPartIdentifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index151))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CallTarget is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CallTarget, row.CallTarget.Id, index27, "MultiPartIdentifierCallTarget.CallTarget");
                target.RelationshipIds.Add("CallTargetId", row.CallTarget.Id);
            }

            instance.GetOrCreateEntityRecords("MultiPartIdentifierCallTarget").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index152))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MultiPartIdentifierCallTarget is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifierCallTarget, row.MultiPartIdentifierCallTarget.Id, index151, "MultiPartIdentifierCallTargetMultiPartIdentifierLink.MultiPartIdentifierCallTarget");
                target.RelationshipIds.Add("MultiPartIdentifierCallTargetId", row.MultiPartIdentifierCallTarget.Id);
            }

            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index150, "MultiPartIdentifierCallTargetMultiPartIdentifierLink.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("MultiPartIdentifierCallTargetMultiPartIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index153))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "MultiPartIdentifierIdentifiersItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index150, "MultiPartIdentifierIdentifiersItem.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("MultiPartIdentifierIdentifiersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index154))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "NamedTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("NamedTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index155))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NamedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NamedTableReference, row.NamedTableReference.Id, index154, "NamedTableReferenceSchemaObjectLink.NamedTableReference");
                target.RelationshipIds.Add("NamedTableReferenceId", row.NamedTableReference.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "NamedTableReferenceSchemaObjectLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("NamedTableReferenceSchemaObjectLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index156))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NamedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NamedTableReference, row.NamedTableReference.Id, index154, "NamedTableReferenceTableSampleClauseLink.NamedTableReference");
                target.RelationshipIds.Add("NamedTableReferenceId", row.NamedTableReference.Id);
            }

            if (row.TableSampleClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableSampleClause, row.TableSampleClause.Id, index276, "NamedTableReferenceTableSampleClauseLink.TableSampleClause");
                target.RelationshipIds.Add("TableSampleClauseId", row.TableSampleClause.Id);
            }

            instance.GetOrCreateEntityRecords("NamedTableReferenceTableSampleClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index157))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "NextValueForExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NextValueForExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index158))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NextValueForExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NextValueForExpression, row.NextValueForExpression.Id, index157, "NextValueForExpressionSequenceNameLink.NextValueForExpression");
                target.RelationshipIds.Add("NextValueForExpressionId", row.NextValueForExpression.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "NextValueForExpressionSequenceNameLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("NextValueForExpressionSequenceNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index159))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "NullIfExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NullIfExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index160))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NullIfExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NullIfExpression, row.NullIfExpression.Id, index159, "NullIfExpressionFirstExpressionLink.NullIfExpression");
                target.RelationshipIds.Add("NullIfExpressionId", row.NullIfExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "NullIfExpressionFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NullIfExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index161))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NullIfExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NullIfExpression, row.NullIfExpression.Id, index159, "NullIfExpressionSecondExpressionLink.NullIfExpression");
                target.RelationshipIds.Add("NullIfExpressionId", row.NullIfExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "NullIfExpressionSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NullIfExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index162))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "NullLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("NullLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index163))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "NumericLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("NumericLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index164))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WithApproximate is not null)
                target.Values.Add("WithApproximate", row.WithApproximate);
            instance.GetOrCreateEntityRecords("OffsetClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index165))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OffsetClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OffsetClause, row.OffsetClause.Id, index164, "OffsetClauseFetchExpressionLink.OffsetClause");
                target.RelationshipIds.Add("OffsetClauseId", row.OffsetClause.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "OffsetClauseFetchExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("OffsetClauseFetchExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index166))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OffsetClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OffsetClause, row.OffsetClause.Id, index164, "OffsetClauseOffsetExpressionLink.OffsetClause");
                target.RelationshipIds.Add("OffsetClauseId", row.OffsetClause.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "OffsetClauseOffsetExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("OffsetClauseOffsetExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index167))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OptionClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index168))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.OptionClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OptionClause, row.OptionClause.Id, index167, "OptionClauseQueryHintsItem.OptionClause");
                target.RelationshipIds.Add("OptionClauseId", row.OptionClause.Id);
            }

            if (row.SqlHint is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SqlHint, row.SqlHint.Id, index257, "OptionClauseQueryHintsItem.SqlHint");
                target.RelationshipIds.Add("SqlHintId", row.SqlHint.Id);
            }

            instance.GetOrCreateEntityRecords("OptionClauseQueryHintsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index169))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OrderByClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index170))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ExpressionWithSortOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExpressionWithSortOrder, row.ExpressionWithSortOrder.Id, index62, "OrderByClauseOrderByElementsItem.ExpressionWithSortOrder");
                target.RelationshipIds.Add("ExpressionWithSortOrderId", row.ExpressionWithSortOrder.Id);
            }

            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index169, "OrderByClauseOrderByElementsItem.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            instance.GetOrCreateEntityRecords("OrderByClauseOrderByElementsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index171))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OutputClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index172))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "OutputClauseIntoColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.OutputClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutputClause, row.OutputClause.Id, index171, "OutputClauseIntoColumnsItem.OutputClause");
                target.RelationshipIds.Add("OutputClauseId", row.OutputClause.Id);
            }

            instance.GetOrCreateEntityRecords("OutputClauseIntoColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index173))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OutputClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutputClause, row.OutputClause.Id, index171, "OutputClauseIntoTargetLink.OutputClause");
                target.RelationshipIds.Add("OutputClauseId", row.OutputClause.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "OutputClauseIntoTargetLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("OutputClauseIntoTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index174))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.OutputClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OutputClause, row.OutputClause.Id, index171, "OutputClauseSelectElementsItem.OutputClause");
                target.RelationshipIds.Add("OutputClauseId", row.OutputClause.Id);
            }

            if (row.SelectElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectElement, row.SelectElement.Id, index238, "OutputClauseSelectElementsItem.SelectElement");
                target.RelationshipIds.Add("SelectElementId", row.SelectElement.Id);
            }

            instance.GetOrCreateEntityRecords("OutputClauseSelectElementsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index175))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OverClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index176))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index169, "OverClauseOrderByClauseLink.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index175, "OverClauseOrderByClauseLink.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            instance.GetOrCreateEntityRecords("OverClauseOrderByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index177))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index175, "OverClausePartitionsItem.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "OverClausePartitionsItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("OverClausePartitionsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index178))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index175, "OverClauseWindowFrameClauseLink.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            if (row.WindowFrameClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowFrameClause, row.WindowFrameClause.Id, index330, "OverClauseWindowFrameClauseLink.WindowFrameClause");
                target.RelationshipIds.Add("WindowFrameClauseId", row.WindowFrameClause.Id);
            }

            instance.GetOrCreateEntityRecords("OverClauseWindowFrameClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index179))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "OverClauseWindowNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index175, "OverClauseWindowNameLink.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            instance.GetOrCreateEntityRecords("OverClauseWindowNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index180))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "ParameterizedDataTypeReference.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("ParameterizedDataTypeReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index181))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "ParameterizedDataTypeReferenceParametersItem.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            if (row.ParameterizedDataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParameterizedDataTypeReference, row.ParameterizedDataTypeReference.Id, index180, "ParameterizedDataTypeReferenceParametersItem.ParameterizedDataTypeReference");
                target.RelationshipIds.Add("ParameterizedDataTypeReferenceId", row.ParameterizedDataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("ParameterizedDataTypeReferenceParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index182))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ParameterlessCallType is not null)
                target.Values.Add("ParameterlessCallType", row.ParameterlessCallType);
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ParameterlessCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParameterlessCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index183))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ParenthesisExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParenthesisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index184))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ParenthesisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParenthesisExpression, row.ParenthesisExpression.Id, index183, "ParenthesisExpressionExpressionLink.ParenthesisExpression");
                target.RelationshipIds.Add("ParenthesisExpressionId", row.ParenthesisExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ParenthesisExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParenthesisExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index185))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ParseCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParseCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index186))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ParseCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParseCall, row.ParseCall.Id, index185, "ParseCallCultureLink.ParseCall");
                target.RelationshipIds.Add("ParseCallId", row.ParseCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ParseCallCultureLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParseCallCultureLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index187))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "ParseCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.ParseCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParseCall, row.ParseCall.Id, index185, "ParseCallDataTypeLink.ParseCall");
                target.RelationshipIds.Add("ParseCallId", row.ParseCall.Id);
            }

            instance.GetOrCreateEntityRecords("ParseCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index188))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ParseCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParseCall, row.ParseCall.Id, index185, "ParseCallStringValueLink.ParseCall");
                target.RelationshipIds.Add("ParseCallId", row.ParseCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ParseCallStringValueLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParseCallStringValueLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index189))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "PivotedTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("PivotedTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index190))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index150, "PivotedTableReferenceAggregateFunctionIdentifierLink.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            if (row.PivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PivotedTableReference, row.PivotedTableReference.Id, index189, "PivotedTableReferenceAggregateFunctionIdentifierLink.PivotedTableReference");
                target.RelationshipIds.Add("PivotedTableReferenceId", row.PivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("PivotedTableReferenceAggregateFunctionIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index191))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "PivotedTableReferenceInColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.PivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PivotedTableReference, row.PivotedTableReference.Id, index189, "PivotedTableReferenceInColumnsItem.PivotedTableReference");
                target.RelationshipIds.Add("PivotedTableReferenceId", row.PivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("PivotedTableReferenceInColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index192))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "PivotedTableReferencePivotColumnLink.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.PivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PivotedTableReference, row.PivotedTableReference.Id, index189, "PivotedTableReferencePivotColumnLink.PivotedTableReference");
                target.RelationshipIds.Add("PivotedTableReferenceId", row.PivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("PivotedTableReferencePivotColumnLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index193))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PivotedTableReference, row.PivotedTableReference.Id, index189, "PivotedTableReferenceTableReferenceLink.PivotedTableReference");
                target.RelationshipIds.Add("PivotedTableReferenceId", row.PivotedTableReference.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "PivotedTableReferenceTableReferenceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("PivotedTableReferenceTableReferenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index194))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "PivotedTableReferenceValueColumnsItem.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.PivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PivotedTableReference, row.PivotedTableReference.Id, index189, "PivotedTableReferenceValueColumnsItem.PivotedTableReference");
                target.RelationshipIds.Add("PivotedTableReferenceId", row.PivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("PivotedTableReferenceValueColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index195))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "PrimaryExpression.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("PrimaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index196))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "PrimaryExpressionCollationLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "PrimaryExpressionCollationLink.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("PrimaryExpressionCollationLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index197))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinHint is not null)
                target.Values.Add("JoinHint", row.JoinHint);
            if (row.QualifiedJoinType is not null)
                target.Values.Add("QualifiedJoinType", row.QualifiedJoinType);
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index116, "QualifiedJoin.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("QualifiedJoin").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index198))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "QualifiedJoinSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.QualifiedJoin is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QualifiedJoin, row.QualifiedJoin.Id, index197, "QualifiedJoinSearchConditionLink.QualifiedJoin");
                target.RelationshipIds.Add("QualifiedJoinId", row.QualifiedJoin.Id);
            }

            instance.GetOrCreateEntityRecords("QualifiedJoinSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index199))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index273, "QueryDerivedTable.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("QueryDerivedTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index200))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryDerivedTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryDerivedTable, row.QueryDerivedTable.Id, index199, "QueryDerivedTableQueryExpressionLink.QueryDerivedTable");
                target.RelationshipIds.Add("QueryDerivedTableId", row.QueryDerivedTable.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "QueryDerivedTableQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryDerivedTableQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index201))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("QueryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index202))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OffsetClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OffsetClause, row.OffsetClause.Id, index164, "QueryExpressionOffsetClauseLink.OffsetClause");
                target.RelationshipIds.Add("OffsetClauseId", row.OffsetClause.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "QueryExpressionOffsetClauseLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryExpressionOffsetClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index203))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index169, "QueryExpressionOrderByClauseLink.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "QueryExpressionOrderByClauseLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryExpressionOrderByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index204))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "QueryParenthesisExpression.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryParenthesisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index205))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "QueryParenthesisExpressionQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            if (row.QueryParenthesisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryParenthesisExpression, row.QueryParenthesisExpression.Id, index204, "QueryParenthesisExpressionQueryExpressionLink.QueryParenthesisExpression");
                target.RelationshipIds.Add("QueryParenthesisExpressionId", row.QueryParenthesisExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryParenthesisExpressionQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index206))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UniqueRowFilter is not null)
                target.Values.Add("UniqueRowFilter", row.UniqueRowFilter);
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "QuerySpecification.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index207))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FromClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromClause, row.FromClause.Id, index64, "QuerySpecificationFromClauseLink.FromClause");
                target.RelationshipIds.Add("FromClauseId", row.FromClause.Id);
            }

            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationFromClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationFromClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index208))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupByClause, row.GroupByClause.Id, index84, "QuerySpecificationGroupByClauseLink.GroupByClause");
                target.RelationshipIds.Add("GroupByClauseId", row.GroupByClause.Id);
            }

            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationGroupByClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationGroupByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index209))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HavingClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HavingClause, row.HavingClause.Id, index89, "QuerySpecificationHavingClauseLink.HavingClause");
                target.RelationshipIds.Add("HavingClauseId", row.HavingClause.Id);
            }

            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationHavingClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationHavingClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index210))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationSelectElementsItem.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            if (row.SelectElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectElement, row.SelectElement.Id, index238, "QuerySpecificationSelectElementsItem.SelectElement");
                target.RelationshipIds.Add("SelectElementId", row.SelectElement.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationSelectElementsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index211))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationTopRowFilterLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            if (row.TopRowFilter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TopRowFilter, row.TopRowFilter.Id, index279, "QuerySpecificationTopRowFilterLink.TopRowFilter");
                target.RelationshipIds.Add("TopRowFilterId", row.TopRowFilter.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationTopRowFilterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index212))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationWhereClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            if (row.WhereClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhereClause, row.WhereClause.Id, index318, "QuerySpecificationWhereClauseLink.WhereClause");
                target.RelationshipIds.Add("WhereClauseId", row.WhereClause.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationWhereClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index213))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index206, "QuerySpecificationWindowClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            if (row.WindowClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowClause, row.WindowClause.Id, index320, "QuerySpecificationWindowClauseLink.WindowClause");
                target.RelationshipIds.Add("WindowClauseId", row.WindowClause.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationWindowClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index214))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "RealLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("RealLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index215))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "RightFunctionCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("RightFunctionCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index216))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.RightFunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RightFunctionCall, row.RightFunctionCall.Id, index215, "RightFunctionCallParametersItem.RightFunctionCall");
                target.RelationshipIds.Add("RightFunctionCallId", row.RightFunctionCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "RightFunctionCallParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("RightFunctionCallParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index217))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "RollupGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("RollupGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index218))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index88, "RollupGroupingSpecificationArgumentsItem.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            if (row.RollupGroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RollupGroupingSpecification, row.RollupGroupingSpecification.Id, index217, "RollupGroupingSpecificationArgumentsItem.RollupGroupingSpecification");
                target.RelationshipIds.Add("RollupGroupingSpecificationId", row.RollupGroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("RollupGroupingSpecificationArgumentsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index219))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RowValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index220))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.RowValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowValue, row.RowValue.Id, index219, "RowValueColumnValuesItem.RowValue");
                target.RelationshipIds.Add("RowValueId", row.RowValue.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "RowValueColumnValuesItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("RowValueColumnValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index221))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ScalarExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index222))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ScalarSubquery.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ScalarSubquery").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index223))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "ScalarSubqueryQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            if (row.ScalarSubquery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarSubquery, row.ScalarSubquery.Id, index222, "ScalarSubqueryQueryExpressionLink.ScalarSubquery");
                target.RelationshipIds.Add("ScalarSubqueryId", row.ScalarSubquery.Id);
            }

            instance.GetOrCreateEntityRecords("ScalarSubqueryQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index224))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index273, "SchemaObjectFunctionTableReference.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectFunctionTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index225))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SchemaObjectFunctionTableReferenceParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SchemaObjectFunctionTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectFunctionTableReference, row.SchemaObjectFunctionTableReference.Id, index224, "SchemaObjectFunctionTableReferenceParametersItem.SchemaObjectFunctionTableReference");
                target.RelationshipIds.Add("SchemaObjectFunctionTableReferenceId", row.SchemaObjectFunctionTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectFunctionTableReferenceParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index226))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SchemaObjectFunctionTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectFunctionTableReference, row.SchemaObjectFunctionTableReference.Id, index224, "SchemaObjectFunctionTableReferenceSchemaObjectLink.SchemaObjectFunctionTableReference");
                target.RelationshipIds.Add("SchemaObjectFunctionTableReferenceId", row.SchemaObjectFunctionTableReference.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "SchemaObjectFunctionTableReferenceSchemaObjectLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectFunctionTableReferenceSchemaObjectLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index227))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index150, "SchemaObjectName.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectName").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index228))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "SchemaObjectNameBaseIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "SchemaObjectNameBaseIdentifierLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectNameBaseIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index229))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "SchemaObjectNameSchemaIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "SchemaObjectNameSchemaIdentifierLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectNameSchemaIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index230))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "ScriptObjectScalarFunction.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "ScriptObjectScalarFunction.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "ScriptObjectScalarFunction.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("ScriptObjectScalarFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index231))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefinitionSql is not null)
                target.Values.Add("DefinitionSql", row.DefinitionSql);
            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "ScriptObjectStoredProcedure.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("ScriptObjectStoredProcedure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index232))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "ScriptObjectTVF.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("ScriptObjectTVF").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index233))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetSqlIdentifier is not null)
                target.Values.Add("TargetSqlIdentifier", row.TargetSqlIdentifier);
            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "ScriptObjectView.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("ScriptObjectView").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index234))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CaseExpression, row.CaseExpression.Id, index28, "SearchedCaseExpression.CaseExpression");
                target.RelationshipIds.Add("CaseExpressionId", row.CaseExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedCaseExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index235))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SearchedCaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SearchedCaseExpression, row.SearchedCaseExpression.Id, index234, "SearchedCaseExpressionWhenClausesItem.SearchedCaseExpression");
                target.RelationshipIds.Add("SearchedCaseExpressionId", row.SearchedCaseExpression.Id);
            }

            if (row.SearchedWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SearchedWhenClause, row.SearchedWhenClause.Id, index236, "SearchedCaseExpressionWhenClausesItem.SearchedWhenClause");
                target.RelationshipIds.Add("SearchedWhenClauseId", row.SearchedWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedCaseExpressionWhenClausesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index236))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenClause, row.WhenClause.Id, index316, "SearchedWhenClause.WhenClause");
                target.RelationshipIds.Add("WhenClauseId", row.WhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index237))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "SearchedWhenClauseWhenExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.SearchedWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SearchedWhenClause, row.SearchedWhenClause.Id, index236, "SearchedWhenClauseWhenExpressionLink.SearchedWhenClause");
                target.RelationshipIds.Add("SearchedWhenClauseId", row.SearchedWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedWhenClauseWhenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index238))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("SelectElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index239))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SelectElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectElement, row.SelectElement.Id, index238, "SelectScalarExpression.SelectElement");
                target.RelationshipIds.Add("SelectElementId", row.SelectElement.Id);
            }

            instance.GetOrCreateEntityRecords("SelectScalarExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index240))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IdentifierOrValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IdentifierOrValueExpression, row.IdentifierOrValueExpression.Id, index92, "SelectScalarExpressionColumnNameLink.IdentifierOrValueExpression");
                target.RelationshipIds.Add("IdentifierOrValueExpressionId", row.IdentifierOrValueExpression.Id);
            }

            if (row.SelectScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectScalarExpression, row.SelectScalarExpression.Id, index239, "SelectScalarExpressionColumnNameLink.SelectScalarExpression");
                target.RelationshipIds.Add("SelectScalarExpressionId", row.SelectScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SelectScalarExpressionColumnNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index241))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SelectScalarExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SelectScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectScalarExpression, row.SelectScalarExpression.Id, index239, "SelectScalarExpressionExpressionLink.SelectScalarExpression");
                target.RelationshipIds.Add("SelectScalarExpressionId", row.SelectScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SelectScalarExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index242))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SelectElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectElement, row.SelectElement.Id, index238, "SelectStarExpression.SelectElement");
                target.RelationshipIds.Add("SelectElementId", row.SelectElement.Id);
            }

            instance.GetOrCreateEntityRecords("SelectStarExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index243))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index150, "SelectStarExpressionQualifierLink.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            if (row.SelectStarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectStarExpression, row.SelectStarExpression.Id, index242, "SelectStarExpressionQualifierLink.SelectStarExpression");
                target.RelationshipIds.Add("SelectStarExpressionId", row.SelectStarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SelectStarExpressionQualifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index244))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtesAndXmlNamespaces, row.StatementWithCtesAndXmlNamespaces.Id, index260, "SelectStatement.StatementWithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("StatementWithCtesAndXmlNamespacesId", row.StatementWithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("SelectStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index245))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index201, "SelectStatementQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            if (row.SelectStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectStatement, row.SelectStatement.Id, index244, "SelectStatementQueryExpressionLink.SelectStatement");
                target.RelationshipIds.Add("SelectStatementId", row.SelectStatement.Id);
            }

            instance.GetOrCreateEntityRecords("SelectStatementQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index246))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("SetAssignment").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index247))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "SetAssignmentTargetLink.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.SetAssignment is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetAssignment, row.SetAssignment.Id, index246, "SetAssignmentTargetLink.SetAssignment");
                target.RelationshipIds.Add("SetAssignmentId", row.SetAssignment.Id);
            }

            instance.GetOrCreateEntityRecords("SetAssignmentTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index248))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SetAssignmentValueLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SetAssignment is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetAssignment, row.SetAssignment.Id, index246, "SetAssignmentValueLink.SetAssignment");
                target.RelationshipIds.Add("SetAssignmentId", row.SetAssignment.Id);
            }

            instance.GetOrCreateEntityRecords("SetAssignmentValueLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index249))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("SetClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index250))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SetAssignment is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetAssignment, row.SetAssignment.Id, index246, "SetClauseAssignmentsItem.SetAssignment");
                target.RelationshipIds.Add("SetAssignmentId", row.SetAssignment.Id);
            }

            if (row.SetClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetClause, row.SetClause.Id, index249, "SetClauseAssignmentsItem.SetClause");
                target.RelationshipIds.Add("SetClauseId", row.SetClause.Id);
            }

            instance.GetOrCreateEntityRecords("SetClauseAssignmentsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index251))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CaseExpression, row.CaseExpression.Id, index28, "SimpleCaseExpression.CaseExpression");
                target.RelationshipIds.Add("CaseExpressionId", row.CaseExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SimpleCaseExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index252))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SimpleCaseExpressionInputExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SimpleCaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SimpleCaseExpression, row.SimpleCaseExpression.Id, index251, "SimpleCaseExpressionInputExpressionLink.SimpleCaseExpression");
                target.RelationshipIds.Add("SimpleCaseExpressionId", row.SimpleCaseExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SimpleCaseExpressionInputExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index253))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SimpleCaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SimpleCaseExpression, row.SimpleCaseExpression.Id, index251, "SimpleCaseExpressionWhenClausesItem.SimpleCaseExpression");
                target.RelationshipIds.Add("SimpleCaseExpressionId", row.SimpleCaseExpression.Id);
            }

            if (row.SimpleWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SimpleWhenClause, row.SimpleWhenClause.Id, index254, "SimpleCaseExpressionWhenClausesItem.SimpleWhenClause");
                target.RelationshipIds.Add("SimpleWhenClauseId", row.SimpleWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SimpleCaseExpressionWhenClausesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index254))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenClause, row.WhenClause.Id, index316, "SimpleWhenClause.WhenClause");
                target.RelationshipIds.Add("WhenClauseId", row.WhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SimpleWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index255))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SimpleWhenClauseWhenExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SimpleWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SimpleWhenClause, row.SimpleWhenClause.Id, index254, "SimpleWhenClauseWhenExpressionLink.SimpleWhenClause");
                target.RelationshipIds.Add("SimpleWhenClauseId", row.SimpleWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SimpleWhenClauseWhenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index256))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SqlDataTypeOption is not null)
                target.Values.Add("SqlDataTypeOption", row.SqlDataTypeOption);
            if (row.ParameterizedDataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParameterizedDataTypeReference, row.ParameterizedDataTypeReference.Id, index180, "SqlDataTypeReference.ParameterizedDataTypeReference");
                target.RelationshipIds.Add("ParameterizedDataTypeReferenceId", row.ParameterizedDataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("SqlDataTypeReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index257))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArgumentStyle is not null)
                target.Values.Add("ArgumentStyle", row.ArgumentStyle);
            instance.GetOrCreateEntityRecords("SqlHint").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index258))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SqlHintArgumentsItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SqlHint is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SqlHint, row.SqlHint.Id, index257, "SqlHintArgumentsItem.SqlHint");
                target.RelationshipIds.Add("SqlHintId", row.SqlHint.Id);
            }

            instance.GetOrCreateEntityRecords("SqlHintArgumentsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index259))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "SqlHintKeywordsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.SqlHint is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SqlHint, row.SqlHint.Id, index257, "SqlHintKeywordsItem.SqlHint");
                target.RelationshipIds.Add("SqlHintId", row.SqlHint.Id);
            }

            instance.GetOrCreateEntityRecords("SqlHintKeywordsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index260))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TSqlStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TSqlStatement, row.TSqlStatement.Id, index300, "StatementWithCtesAndXmlNamespaces.TSqlStatement");
                target.RelationshipIds.Add("TSqlStatementId", row.TSqlStatement.Id);
            }

            instance.GetOrCreateEntityRecords("StatementWithCtesAndXmlNamespaces").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index261))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtesAndXmlNamespaces, row.StatementWithCtesAndXmlNamespaces.Id, index260, "StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink.StatementWithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("StatementWithCtesAndXmlNamespacesId", row.StatementWithCtesAndXmlNamespaces.Id);
            }

            if (row.WithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WithCtesAndXmlNamespaces, row.WithCtesAndXmlNamespaces.Id, index333, "StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink.WithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("WithCtesAndXmlNamespacesId", row.WithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index262))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Notes is not null)
                target.Values.Add("Notes", row.Notes);
            if (row.ScriptObjectStoredProcedure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScriptObjectStoredProcedure, row.ScriptObjectStoredProcedure.Id, index231, "StoredProcedureContract.ScriptObjectStoredProcedure");
                target.RelationshipIds.Add("ScriptObjectStoredProcedureId", row.ScriptObjectStoredProcedure.Id);
            }

            instance.GetOrCreateEntityRecords("StoredProcedureContract").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index263))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AccessRole is not null)
                target.Values.Add("AccessRole", row.AccessRole);
            if (row.Notes is not null)
                target.Values.Add("Notes", row.Notes);
            if (row.OperationKind is not null)
                target.Values.Add("OperationKind", row.OperationKind);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SqlIdentifier is not null)
                target.Values.Add("SqlIdentifier", row.SqlIdentifier);
            if (row.StoredProcedureContract is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StoredProcedureContract, row.StoredProcedureContract.Id, index262, "StoredProcedureContractOperation.StoredProcedureContract");
                target.RelationshipIds.Add("StoredProcedureContractId", row.StoredProcedureContract.Id);
            }

            instance.GetOrCreateEntityRecords("StoredProcedureContractOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index264))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IsNullable is not null)
                target.Values.Add("IsNullable", row.IsNullable);
            if (row.MetaDataTypeId is not null)
                target.Values.Add("MetaDataTypeId", row.MetaDataTypeId);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.StoredProcedureResultRowsetItem is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StoredProcedureResultRowsetItem, row.StoredProcedureResultRowsetItem.Id, index265, "StoredProcedureResultColumnItem.StoredProcedureResultRowsetItem");
                target.RelationshipIds.Add("StoredProcedureResultRowsetItemId", row.StoredProcedureResultRowsetItem.Id);
            }

            instance.GetOrCreateEntityRecords("StoredProcedureResultColumnItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index265))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.StoredProcedureContract is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StoredProcedureContract, row.StoredProcedureContract.Id, index262, "StoredProcedureResultRowsetItem.StoredProcedureContract");
                target.RelationshipIds.Add("StoredProcedureContractId", row.StoredProcedureContract.Id);
            }

            instance.GetOrCreateEntityRecords("StoredProcedureResultRowsetItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index266))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IsLargeObject is not null)
                target.Values.Add("IsLargeObject", row.IsLargeObject);
            if (row.IsNational is not null)
                target.Values.Add("IsNational", row.IsNational);
            if (row.LiteralType is not null)
                target.Values.Add("LiteralType", row.LiteralType);
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index125, "StringLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("StringLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index267))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonType is not null)
                target.Values.Add("ComparisonType", row.ComparisonType);
            if (row.SubqueryComparisonPredicateType is not null)
                target.Values.Add("SubqueryComparisonPredicateType", row.SubqueryComparisonPredicateType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "SubqueryComparisonPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SubqueryComparisonPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index268))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "SubqueryComparisonPredicateExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SubqueryComparisonPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SubqueryComparisonPredicate, row.SubqueryComparisonPredicate.Id, index267, "SubqueryComparisonPredicateExpressionLink.SubqueryComparisonPredicate");
                target.RelationshipIds.Add("SubqueryComparisonPredicateId", row.SubqueryComparisonPredicate.Id);
            }

            instance.GetOrCreateEntityRecords("SubqueryComparisonPredicateExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index269))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarSubquery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarSubquery, row.ScalarSubquery.Id, index222, "SubqueryComparisonPredicateSubqueryLink.ScalarSubquery");
                target.RelationshipIds.Add("ScalarSubqueryId", row.ScalarSubquery.Id);
            }

            if (row.SubqueryComparisonPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SubqueryComparisonPredicate, row.SubqueryComparisonPredicate.Id, index267, "SubqueryComparisonPredicateSubqueryLink.SubqueryComparisonPredicate");
                target.RelationshipIds.Add("SubqueryComparisonPredicateId", row.SubqueryComparisonPredicate.Id);
            }

            instance.GetOrCreateEntityRecords("SubqueryComparisonPredicateSubqueryLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index270))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("TableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index271))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ForPath is not null)
                target.Values.Add("ForPath", row.ForPath);
            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "TableReferenceWithAlias.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAlias").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index272))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "TableReferenceWithAliasAliasLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "TableReferenceWithAliasAliasLink.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasAliasLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index273))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "TableReferenceWithAliasAndColumns.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasAndColumns").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index274))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "TableReferenceWithAliasAndColumnsColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index273, "TableReferenceWithAliasAndColumnsColumnsItem.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasAndColumnsColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index275))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SqlHint is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SqlHint, row.SqlHint.Id, index257, "TableReferenceWithAliasTableHintsItem.SqlHint");
                target.RelationshipIds.Add("SqlHintId", row.SqlHint.Id);
            }

            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "TableReferenceWithAliasTableHintsItem.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasTableHintsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index276))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.System is not null)
                target.Values.Add("System", row.System);
            if (row.TableSampleClauseOption is not null)
                target.Values.Add("TableSampleClauseOption", row.TableSampleClauseOption);
            instance.GetOrCreateEntityRecords("TableSampleClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index277))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TableSampleClauseRepeatSeedLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TableSampleClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableSampleClause, row.TableSampleClause.Id, index276, "TableSampleClauseRepeatSeedLink.TableSampleClause");
                target.RelationshipIds.Add("TableSampleClauseId", row.TableSampleClause.Id);
            }

            instance.GetOrCreateEntityRecords("TableSampleClauseRepeatSeedLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index278))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TableSampleClauseSampleNumberLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TableSampleClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableSampleClause, row.TableSampleClause.Id, index276, "TableSampleClauseSampleNumberLink.TableSampleClause");
                target.RelationshipIds.Add("TableSampleClauseId", row.TableSampleClause.Id);
            }

            instance.GetOrCreateEntityRecords("TableSampleClauseSampleNumberLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index279))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Percent is not null)
                target.Values.Add("Percent", row.Percent);
            if (row.WithApproximate is not null)
                target.Values.Add("WithApproximate", row.WithApproximate);
            if (row.WithTies is not null)
                target.Values.Add("WithTies", row.WithTies);
            instance.GetOrCreateEntityRecords("TopRowFilter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index280))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TopRowFilterExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TopRowFilter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TopRowFilter, row.TopRowFilter.Id, index279, "TopRowFilterExpressionLink.TopRowFilter");
                target.RelationshipIds.Add("TopRowFilterId", row.TopRowFilter.Id);
            }

            instance.GetOrCreateEntityRecords("TopRowFilterExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index281))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.SourcePath is not null)
                target.Values.Add("SourcePath", row.SourcePath);
            instance.GetOrCreateEntityRecords("TransformScript").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index282))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "TransformScriptFunctionParametersItem.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "TransformScriptFunctionParametersItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "TransformScriptFunctionParametersItem.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("TransformScriptFunctionParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index283))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "TransformScriptObjectIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "TransformScriptObjectIdentifierLink.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("TransformScriptObjectIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index284))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "TransformScriptSchemaIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "TransformScriptSchemaIdentifierLink.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("TransformScriptSchemaIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index285))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "TransformScriptStatementLink.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            if (row.TSqlStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TSqlStatement, row.TSqlStatement.Id, index300, "TransformScriptStatementLink.TSqlStatement");
                target.RelationshipIds.Add("TSqlStatementId", row.TSqlStatement.Id);
            }

            instance.GetOrCreateEntityRecords("TransformScriptStatementLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index286))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "TransformScriptViewColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TransformScript is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TransformScript, row.TransformScript.Id, index281, "TransformScriptViewColumnsItem.TransformScript");
                target.RelationshipIds.Add("TransformScriptId", row.TransformScript.Id);
            }

            instance.GetOrCreateEntityRecords("TransformScriptViewColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index287))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TSqlStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TSqlStatement, row.TSqlStatement.Id, index300, "TruncateStatement.TSqlStatement");
                target.RelationshipIds.Add("TSqlStatementId", row.TSqlStatement.Id);
            }

            instance.GetOrCreateEntityRecords("TruncateStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index288))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "TruncateStatementTargetLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            if (row.TruncateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TruncateStatement, row.TruncateStatement.Id, index287, "TruncateStatementTargetLink.TruncateStatement");
                target.RelationshipIds.Add("TruncateStatementId", row.TruncateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("TruncateStatementTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index289))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "TryCastCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("TryCastCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index290))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "TryCastCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.TryCastCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryCastCall, row.TryCastCall.Id, index289, "TryCastCallDataTypeLink.TryCastCall");
                target.RelationshipIds.Add("TryCastCallId", row.TryCastCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryCastCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index291))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TryCastCallParameterLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TryCastCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryCastCall, row.TryCastCall.Id, index289, "TryCastCallParameterLink.TryCastCall");
                target.RelationshipIds.Add("TryCastCallId", row.TryCastCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryCastCallParameterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index292))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "TryConvertCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index293))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "TryConvertCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.TryConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryConvertCall, row.TryConvertCall.Id, index292, "TryConvertCallDataTypeLink.TryConvertCall");
                target.RelationshipIds.Add("TryConvertCallId", row.TryConvertCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index294))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TryConvertCallParameterLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TryConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryConvertCall, row.TryConvertCall.Id, index292, "TryConvertCallParameterLink.TryConvertCall");
                target.RelationshipIds.Add("TryConvertCallId", row.TryConvertCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCallParameterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index295))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TryConvertCallStyleLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TryConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryConvertCall, row.TryConvertCall.Id, index292, "TryConvertCallStyleLink.TryConvertCall");
                target.RelationshipIds.Add("TryConvertCallId", row.TryConvertCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCallStyleLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index296))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "TryParseCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("TryParseCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index297))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TryParseCallCultureLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TryParseCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryParseCall, row.TryParseCall.Id, index296, "TryParseCallCultureLink.TryParseCall");
                target.RelationshipIds.Add("TryParseCallId", row.TryParseCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryParseCallCultureLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index298))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index49, "TryParseCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.TryParseCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryParseCall, row.TryParseCall.Id, index296, "TryParseCallDataTypeLink.TryParseCall");
                target.RelationshipIds.Add("TryParseCallId", row.TryParseCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryParseCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index299))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "TryParseCallStringValueLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TryParseCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryParseCall, row.TryParseCall.Id, index296, "TryParseCallStringValueLink.TryParseCall");
                target.RelationshipIds.Add("TryParseCallId", row.TryParseCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryParseCallStringValueLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index300))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("TSqlStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index301))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryExpressionType is not null)
                target.Values.Add("UnaryExpressionType", row.UnaryExpressionType);
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "UnaryExpression.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("UnaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index302))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "UnaryExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.UnaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryExpression, row.UnaryExpression.Id, index301, "UnaryExpressionExpressionLink.UnaryExpression");
                target.RelationshipIds.Add("UnaryExpressionId", row.UnaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("UnaryExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index303))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index271, "UnpivotedTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("UnpivotedTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index304))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index35, "UnpivotedTableReferenceInColumnsItem.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.UnpivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnpivotedTableReference, row.UnpivotedTableReference.Id, index303, "UnpivotedTableReferenceInColumnsItem.UnpivotedTableReference");
                target.RelationshipIds.Add("UnpivotedTableReferenceId", row.UnpivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("UnpivotedTableReferenceInColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index305))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "UnpivotedTableReferencePivotColumnLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.UnpivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnpivotedTableReference, row.UnpivotedTableReference.Id, index303, "UnpivotedTableReferencePivotColumnLink.UnpivotedTableReference");
                target.RelationshipIds.Add("UnpivotedTableReferenceId", row.UnpivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("UnpivotedTableReferencePivotColumnLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index306))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index270, "UnpivotedTableReferenceTableReferenceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            if (row.UnpivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnpivotedTableReference, row.UnpivotedTableReference.Id, index303, "UnpivotedTableReferenceTableReferenceLink.UnpivotedTableReference");
                target.RelationshipIds.Add("UnpivotedTableReferenceId", row.UnpivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("UnpivotedTableReferenceTableReferenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index307))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "UnpivotedTableReferenceValueColumnLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.UnpivotedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnpivotedTableReference, row.UnpivotedTableReference.Id, index303, "UnpivotedTableReferenceValueColumnLink.UnpivotedTableReference");
                target.RelationshipIds.Add("UnpivotedTableReferenceId", row.UnpivotedTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("UnpivotedTableReferenceValueColumnLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index308))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnqualifiedJoinType is not null)
                target.Values.Add("UnqualifiedJoinType", row.UnqualifiedJoinType);
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index116, "UnqualifiedJoin.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("UnqualifiedJoin").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index309))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtesAndXmlNamespaces, row.StatementWithCtesAndXmlNamespaces.Id, index260, "UpdateStatement.StatementWithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("StatementWithCtesAndXmlNamespacesId", row.StatementWithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index310))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FromClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromClause, row.FromClause.Id, index64, "UpdateStatementFromClauseLink.FromClause");
                target.RelationshipIds.Add("FromClauseId", row.FromClause.Id);
            }

            if (row.UpdateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UpdateStatement, row.UpdateStatement.Id, index309, "UpdateStatementFromClauseLink.UpdateStatement");
                target.RelationshipIds.Add("UpdateStatementId", row.UpdateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateStatementFromClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index311))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SetClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetClause, row.SetClause.Id, index249, "UpdateStatementSetClauseLink.SetClause");
                target.RelationshipIds.Add("SetClauseId", row.SetClause.Id);
            }

            if (row.UpdateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UpdateStatement, row.UpdateStatement.Id, index309, "UpdateStatementSetClauseLink.UpdateStatement");
                target.RelationshipIds.Add("UpdateStatementId", row.UpdateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateStatementSetClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index312))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "UpdateStatementTargetAliasLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.UpdateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UpdateStatement, row.UpdateStatement.Id, index309, "UpdateStatementTargetAliasLink.UpdateStatement");
                target.RelationshipIds.Add("UpdateStatementId", row.UpdateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateStatementTargetAliasLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index313))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index227, "UpdateStatementTargetLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            if (row.UpdateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UpdateStatement, row.UpdateStatement.Id, index309, "UpdateStatementTargetLink.UpdateStatement");
                target.RelationshipIds.Add("UpdateStatementId", row.UpdateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateStatementTargetLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index314))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UpdateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UpdateStatement, row.UpdateStatement.Id, index309, "UpdateStatementWhereClauseLink.UpdateStatement");
                target.RelationshipIds.Add("UpdateStatementId", row.UpdateStatement.Id);
            }

            if (row.WhereClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhereClause, row.WhereClause.Id, index318, "UpdateStatementWhereClauseLink.WhereClause");
                target.RelationshipIds.Add("WhereClauseId", row.WhereClause.Id);
            }

            instance.GetOrCreateEntityRecords("UpdateStatementWhereClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index315))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index195, "ValueExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ValueExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index316))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index317))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "WhenClauseThenExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.WhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenClause, row.WhenClause.Id, index316, "WhenClauseThenExpressionLink.WhenClause");
                target.RelationshipIds.Add("WhenClauseId", row.WhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("WhenClauseThenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index318))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WhereClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index319))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index16, "WhereClauseSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.WhereClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhereClause, row.WhereClause.Id, index318, "WhereClauseSearchConditionLink.WhereClause");
                target.RelationshipIds.Add("WhereClauseId", row.WhereClause.Id);
            }

            instance.GetOrCreateEntityRecords("WhereClauseSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index320))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WindowClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index321))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.WindowClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowClause, row.WindowClause.Id, index320, "WindowClauseWindowDefinitionItem.WindowClause");
                target.RelationshipIds.Add("WindowClauseId", row.WindowClause.Id);
            }

            if (row.WindowDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDefinition, row.WindowDefinition.Id, index322, "WindowClauseWindowDefinitionItem.WindowDefinition");
                target.RelationshipIds.Add("WindowDefinitionId", row.WindowDefinition.Id);
            }

            instance.GetOrCreateEntityRecords("WindowClauseWindowDefinitionItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index322))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WindowDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index323))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index169, "WindowDefinitionOrderByClauseLink.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            if (row.WindowDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDefinition, row.WindowDefinition.Id, index322, "WindowDefinitionOrderByClauseLink.WindowDefinition");
                target.RelationshipIds.Add("WindowDefinitionId", row.WindowDefinition.Id);
            }

            instance.GetOrCreateEntityRecords("WindowDefinitionOrderByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index324))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "WindowDefinitionPartitionsItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.WindowDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDefinition, row.WindowDefinition.Id, index322, "WindowDefinitionPartitionsItem.WindowDefinition");
                target.RelationshipIds.Add("WindowDefinitionId", row.WindowDefinition.Id);
            }

            instance.GetOrCreateEntityRecords("WindowDefinitionPartitionsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index325))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "WindowDefinitionRefWindowNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.WindowDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDefinition, row.WindowDefinition.Id, index322, "WindowDefinitionRefWindowNameLink.WindowDefinition");
                target.RelationshipIds.Add("WindowDefinitionId", row.WindowDefinition.Id);
            }

            instance.GetOrCreateEntityRecords("WindowDefinitionRefWindowNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index326))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WindowDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDefinition, row.WindowDefinition.Id, index322, "WindowDefinitionWindowFrameClauseLink.WindowDefinition");
                target.RelationshipIds.Add("WindowDefinitionId", row.WindowDefinition.Id);
            }

            if (row.WindowFrameClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowFrameClause, row.WindowFrameClause.Id, index330, "WindowDefinitionWindowFrameClauseLink.WindowFrameClause");
                target.RelationshipIds.Add("WindowFrameClauseId", row.WindowFrameClause.Id);
            }

            instance.GetOrCreateEntityRecords("WindowDefinitionWindowFrameClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index327))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "WindowDefinitionWindowNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.WindowDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDefinition, row.WindowDefinition.Id, index322, "WindowDefinitionWindowNameLink.WindowDefinition");
                target.RelationshipIds.Add("WindowDefinitionId", row.WindowDefinition.Id);
            }

            instance.GetOrCreateEntityRecords("WindowDefinitionWindowNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index328))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WindowDelimiterType is not null)
                target.Values.Add("WindowDelimiterType", row.WindowDelimiterType);
            instance.GetOrCreateEntityRecords("WindowDelimiter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index329))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "WindowDelimiterOffsetValueLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.WindowDelimiter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDelimiter, row.WindowDelimiter.Id, index328, "WindowDelimiterOffsetValueLink.WindowDelimiter");
                target.RelationshipIds.Add("WindowDelimiterId", row.WindowDelimiter.Id);
            }

            instance.GetOrCreateEntityRecords("WindowDelimiterOffsetValueLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index330))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WindowFrameType is not null)
                target.Values.Add("WindowFrameType", row.WindowFrameType);
            instance.GetOrCreateEntityRecords("WindowFrameClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index331))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WindowDelimiter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDelimiter, row.WindowDelimiter.Id, index328, "WindowFrameClauseBottomLink.WindowDelimiter");
                target.RelationshipIds.Add("WindowDelimiterId", row.WindowDelimiter.Id);
            }

            if (row.WindowFrameClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowFrameClause, row.WindowFrameClause.Id, index330, "WindowFrameClauseBottomLink.WindowFrameClause");
                target.RelationshipIds.Add("WindowFrameClauseId", row.WindowFrameClause.Id);
            }

            instance.GetOrCreateEntityRecords("WindowFrameClauseBottomLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index332))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WindowDelimiter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowDelimiter, row.WindowDelimiter.Id, index328, "WindowFrameClauseTopLink.WindowDelimiter");
                target.RelationshipIds.Add("WindowDelimiterId", row.WindowDelimiter.Id);
            }

            if (row.WindowFrameClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WindowFrameClause, row.WindowFrameClause.Id, index330, "WindowFrameClauseTopLink.WindowFrameClause");
                target.RelationshipIds.Add("WindowFrameClauseId", row.WindowFrameClause.Id);
            }

            instance.GetOrCreateEntityRecords("WindowFrameClauseTopLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index333))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WithCtesAndXmlNamespaces").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index334))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index37, "WithCtesAndXmlNamespacesCommonTableExpressionsItem.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.WithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WithCtesAndXmlNamespaces, row.WithCtesAndXmlNamespaces.Id, index333, "WithCtesAndXmlNamespacesCommonTableExpressionsItem.WithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("WithCtesAndXmlNamespacesId", row.WithCtesAndXmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("WithCtesAndXmlNamespacesCommonTableExpressionsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index335))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WithCtesAndXmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WithCtesAndXmlNamespaces, row.WithCtesAndXmlNamespaces.Id, index333, "WithCtesAndXmlNamespacesXmlNamespacesLink.WithCtesAndXmlNamespaces");
                target.RelationshipIds.Add("WithCtesAndXmlNamespacesId", row.WithCtesAndXmlNamespaces.Id);
            }

            if (row.XmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespaces, row.XmlNamespaces.Id, index336, "WithCtesAndXmlNamespacesXmlNamespacesLink.XmlNamespaces");
                target.RelationshipIds.Add("XmlNamespacesId", row.XmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("WithCtesAndXmlNamespacesXmlNamespacesLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index336))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("XmlNamespaces").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index337))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.XmlNamespacesElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespacesElement, row.XmlNamespacesElement.Id, index340, "XmlNamespacesAliasElement.XmlNamespacesElement");
                target.RelationshipIds.Add("XmlNamespacesElementId", row.XmlNamespacesElement.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNamespacesAliasElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index338))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index91, "XmlNamespacesAliasElementIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.XmlNamespacesAliasElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespacesAliasElement, row.XmlNamespacesAliasElement.Id, index337, "XmlNamespacesAliasElementIdentifierLink.XmlNamespacesAliasElement");
                target.RelationshipIds.Add("XmlNamespacesAliasElementId", row.XmlNamespacesAliasElement.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNamespacesAliasElementIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index339))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.XmlNamespacesElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespacesElement, row.XmlNamespacesElement.Id, index340, "XmlNamespacesDefaultElement.XmlNamespacesElement");
                target.RelationshipIds.Add("XmlNamespacesElementId", row.XmlNamespacesElement.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNamespacesDefaultElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index340))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("XmlNamespacesElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index341))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StringLiteral is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StringLiteral, row.StringLiteral.Id, index266, "XmlNamespacesElementStringLink.StringLiteral");
                target.RelationshipIds.Add("StringLiteralId", row.StringLiteral.Id);
            }

            if (row.XmlNamespacesElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespacesElement, row.XmlNamespacesElement.Id, index340, "XmlNamespacesElementStringLink.XmlNamespacesElement");
                target.RelationshipIds.Add("XmlNamespacesElementId", row.XmlNamespacesElement.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNamespacesElementStringLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index342))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.XmlNamespacesElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespacesElement, row.XmlNamespacesElement.Id, index340, "XmlNamespacesXmlNamespacesElementsItem.XmlNamespacesElement");
                target.RelationshipIds.Add("XmlNamespacesElementId", row.XmlNamespacesElement.Id);
            }

            if (row.XmlNamespaces is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNamespaces, row.XmlNamespaces.Id, index336, "XmlNamespacesXmlNamespacesElementsItem.XmlNamespaces");
                target.RelationshipIds.Add("XmlNamespacesId", row.XmlNamespaces.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNamespacesXmlNamespacesElementsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index343))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index273, "XmlNodesTableReference.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNodesTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index344))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index221, "XmlNodesTableReferenceTargetExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.XmlNodesTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNodesTableReference, row.XmlNodesTableReference.Id, index343, "XmlNodesTableReferenceTargetExpressionLink.XmlNodesTableReference");
                target.RelationshipIds.Add("XmlNodesTableReferenceId", row.XmlNodesTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNodesTableReferenceTargetExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index345))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StringLiteral is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StringLiteral, row.StringLiteral.Id, index266, "XmlNodesTableReferenceXQueryStringLink.StringLiteral");
                target.RelationshipIds.Add("StringLiteralId", row.StringLiteral.Id);
            }

            if (row.XmlNodesTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.XmlNodesTableReference, row.XmlNodesTableReference.Id, index343, "XmlNodesTableReferenceXQueryStringLink.XmlNodesTableReference");
                target.RelationshipIds.Add("XmlNodesTableReferenceId", row.XmlNodesTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("XmlNodesTableReferenceXQueryStringLink").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}