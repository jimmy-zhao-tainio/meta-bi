// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaAnalyticsMdx;
public sealed class MetaAnalyticsMdxWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaAnalyticsMdx.MetaAnalyticsMdxModel>
{
    public global::MetaAnalyticsMdx.MetaAnalyticsMdxModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaAnalyticsMdx", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaAnalyticsMdx' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaAnalyticsMdx.MetaAnalyticsMdxModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.AliasedExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AliasedExpression"))
        {
            var row = new global::MetaAnalyticsMdx.AliasedExpression
            {
                Id = source.Id
            };
            typed.AliasedExpressionList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.AndOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AndOperation"))
        {
            var row = new global::MetaAnalyticsMdx.AndOperation
            {
                Id = source.Id
            };
            typed.AndOperationList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Argument>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Argument"))
        {
            var row = new global::MetaAnalyticsMdx.Argument
            {
                Id = source.Id
            };
            typed.ArgumentList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Assignment>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Assignment"))
        {
            var row = new global::MetaAnalyticsMdx.Assignment
            {
                Id = source.Id
            };
            typed.AssignmentList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.AxisProperty>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AxisProperty"))
        {
            var row = new global::MetaAnalyticsMdx.AxisProperty
            {
                Id = source.Id
            };
            typed.AxisPropertyList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.BinaryOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryOperation"))
        {
            var row = new global::MetaAnalyticsMdx.BinaryOperation
            {
                Id = source.Id
            };
            typed.BinaryOperationList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.CalculateStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalculateStatement"))
        {
            var row = new global::MetaAnalyticsMdx.CalculateStatement
            {
                Id = source.Id
            };
            typed.CalculateStatementList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Calculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Calculation"))
        {
            var row = new global::MetaAnalyticsMdx.Calculation
            {
                Id = source.Id
            };
            typed.CalculationList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.CalculationProperty>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalculationProperty"))
        {
            var row = new global::MetaAnalyticsMdx.CalculationProperty
            {
                Id = source.Id
            };
            typed.CalculationPropertyList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.CaseExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpression"))
        {
            var row = new global::MetaAnalyticsMdx.CaseExpression
            {
                Id = source.Id
            };
            typed.CaseExpressionList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.CellProperty>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CellProperty"))
        {
            var row = new global::MetaAnalyticsMdx.CellProperty
            {
                Id = source.Id
            };
            typed.CellPropertyList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.CreateStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CreateStatement"))
        {
            var row = new global::MetaAnalyticsMdx.CreateStatement
            {
                Id = source.Id
            };
            typed.CreateStatementList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.CubeSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeSource"))
        {
            var row = new global::MetaAnalyticsMdx.CubeSource
            {
                Id = source.Id
            };
            typed.CubeSourceList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.DelimitedIdentifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DelimitedIdentifier"))
        {
            var row = new global::MetaAnalyticsMdx.DelimitedIdentifier
            {
                Id = source.Id
            };
            typed.DelimitedIdentifierList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.DivideOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DivideOperation"))
        {
            var row = new global::MetaAnalyticsMdx.DivideOperation
            {
                Id = source.Id
            };
            typed.DivideOperationList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Document>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Document"))
        {
            var row = new global::MetaAnalyticsMdx.Document
            {
                Id = source.Id
            };
            typed.DocumentList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.DynamicSet>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DynamicSet"))
        {
            var row = new global::MetaAnalyticsMdx.DynamicSet
            {
                Id = source.Id
            };
            typed.DynamicSetList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.EagerHint>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "EagerHint"))
        {
            var row = new global::MetaAnalyticsMdx.EagerHint
            {
                Id = source.Id
            };
            typed.EagerHintList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.EqualTo>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "EqualTo"))
        {
            var row = new global::MetaAnalyticsMdx.EqualTo
            {
                Id = source.Id
            };
            typed.EqualToList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.ExistingOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistingOperation"))
        {
            var row = new global::MetaAnalyticsMdx.ExistingOperation
            {
                Id = source.Id
            };
            typed.ExistingOperationList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Expression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Expression"))
        {
            var row = new global::MetaAnalyticsMdx.Expression
            {
                Id = source.Id
            };
            typed.ExpressionList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.ExpressionDocument>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionDocument"))
        {
            var row = new global::MetaAnalyticsMdx.ExpressionDocument
            {
                Id = source.Id
            };
            typed.ExpressionDocumentList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.FalseLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FalseLiteral"))
        {
            var row = new global::MetaAnalyticsMdx.FalseLiteral
            {
                Id = source.Id
            };
            typed.FalseLiteralList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.FreezeStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FreezeStatement"))
        {
            var row = new global::MetaAnalyticsMdx.FreezeStatement
            {
                Id = source.Id
            };
            typed.FreezeStatementList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.FunctionCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = new global::MetaAnalyticsMdx.FunctionCall
            {
                Id = source.Id
            };
            typed.FunctionCallList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.GreaterOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterOrEqual"))
        {
            var row = new global::MetaAnalyticsMdx.GreaterOrEqual
            {
                Id = source.Id
            };
            typed.GreaterOrEqualList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.GreaterThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterThan"))
        {
            var row = new global::MetaAnalyticsMdx.GreaterThan
            {
                Id = source.Id
            };
            typed.GreaterThanList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.HiddenCalculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HiddenCalculation"))
        {
            var row = new global::MetaAnalyticsMdx.HiddenCalculation
            {
                Id = source.Id
            };
            typed.HiddenCalculationList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Identifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Identifier"))
        {
            var row = new global::MetaAnalyticsMdx.Identifier
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.IdentifierList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.IsOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IsOperation"))
        {
            var row = new global::MetaAnalyticsMdx.IsOperation
            {
                Id = source.Id
            };
            typed.IsOperationList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.KeyAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyAccess"))
        {
            var row = new global::MetaAnalyticsMdx.KeyAccess
            {
                Id = source.Id
            };
            typed.KeyAccessList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.KeyComponent>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyComponent"))
        {
            var row = new global::MetaAnalyticsMdx.KeyComponent
            {
                Id = source.Id
            };
            row.KeyValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "KeyValue");
            typed.KeyComponentList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.LazyHint>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LazyHint"))
        {
            var row = new global::MetaAnalyticsMdx.LazyHint
            {
                Id = source.Id
            };
            typed.LazyHintList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.LessOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessOrEqual"))
        {
            var row = new global::MetaAnalyticsMdx.LessOrEqual
            {
                Id = source.Id
            };
            typed.LessOrEqualList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.LessThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessThan"))
        {
            var row = new global::MetaAnalyticsMdx.LessThan
            {
                Id = source.Id
            };
            typed.LessThanList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.LibraryAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LibraryAccess"))
        {
            var row = new global::MetaAnalyticsMdx.LibraryAccess
            {
                Id = source.Id
            };
            typed.LibraryAccessList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.MemberCalculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MemberCalculation"))
        {
            var row = new global::MetaAnalyticsMdx.MemberCalculation
            {
                Id = source.Id
            };
            typed.MemberCalculationList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.MinusOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinusOperation"))
        {
            var row = new global::MetaAnalyticsMdx.MinusOperation
            {
                Id = source.Id
            };
            typed.MinusOperationList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.MultiplyOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiplyOperation"))
        {
            var row = new global::MetaAnalyticsMdx.MultiplyOperation
            {
                Id = source.Id
            };
            typed.MultiplyOperationList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NamedAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedAxis"))
        {
            var row = new global::MetaAnalyticsMdx.NamedAxis
            {
                Id = source.Id
            };
            row.AxisName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AxisName");
            typed.NamedAxisList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NameReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NameReference"))
        {
            var row = new global::MetaAnalyticsMdx.NameReference
            {
                Id = source.Id
            };
            typed.NameReferenceList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NonEmptyAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NonEmptyAxis"))
        {
            var row = new global::MetaAnalyticsMdx.NonEmptyAxis
            {
                Id = source.Id
            };
            typed.NonEmptyAxisList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NonVisualSubselect>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NonVisualSubselect"))
        {
            var row = new global::MetaAnalyticsMdx.NonVisualSubselect
            {
                Id = source.Id
            };
            typed.NonVisualSubselectList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NotEqualTo>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NotEqualTo"))
        {
            var row = new global::MetaAnalyticsMdx.NotEqualTo
            {
                Id = source.Id
            };
            typed.NotEqualToList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NotOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NotOperation"))
        {
            var row = new global::MetaAnalyticsMdx.NotOperation
            {
                Id = source.Id
            };
            typed.NotOperationList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NullLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullLiteral"))
        {
            var row = new global::MetaAnalyticsMdx.NullLiteral
            {
                Id = source.Id
            };
            typed.NullLiteralList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NumberedAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumberedAxis"))
        {
            var row = new global::MetaAnalyticsMdx.NumberedAxis
            {
                Id = source.Id
            };
            row.AxisNumber = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "AxisNumber");
            typed.NumberedAxisList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.NumericLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLiteral"))
        {
            var row = new global::MetaAnalyticsMdx.NumericLiteral
            {
                Id = source.Id
            };
            row.NumberText = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "NumberText");
            typed.NumericLiteralList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.OrOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrOperation"))
        {
            var row = new global::MetaAnalyticsMdx.OrOperation
            {
                Id = source.Id
            };
            typed.OrOperationList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.ParenthesizedExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesizedExpression"))
        {
            var row = new global::MetaAnalyticsMdx.ParenthesizedExpression
            {
                Id = source.Id
            };
            typed.ParenthesizedExpressionList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.PlusOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PlusOperation"))
        {
            var row = new global::MetaAnalyticsMdx.PlusOperation
            {
                Id = source.Id
            };
            typed.PlusOperationList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.PowerOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PowerOperation"))
        {
            var row = new global::MetaAnalyticsMdx.PowerOperation
            {
                Id = source.Id
            };
            typed.PowerOperationList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.PropertyAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PropertyAccess"))
        {
            var row = new global::MetaAnalyticsMdx.PropertyAccess
            {
                Id = source.Id
            };
            typed.PropertyAccessList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Query>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Query"))
        {
            var row = new global::MetaAnalyticsMdx.Query
            {
                Id = source.Id
            };
            typed.QueryList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.QueryAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryAxis"))
        {
            var row = new global::MetaAnalyticsMdx.QueryAxis
            {
                Id = source.Id
            };
            typed.QueryAxisList.Add(row);
            index54.Add(source.Id, row);
        }

        var index55 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.QueryDocument>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDocument"))
        {
            var row = new global::MetaAnalyticsMdx.QueryDocument
            {
                Id = source.Id
            };
            typed.QueryDocumentList.Add(row);
            index55.Add(source.Id, row);
        }

        var index56 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.QuotedFormula>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuotedFormula"))
        {
            var row = new global::MetaAnalyticsMdx.QuotedFormula
            {
                Id = source.Id
            };
            typed.QuotedFormulaList.Add(row);
            index56.Add(source.Id, row);
        }

        var index57 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.RangeOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RangeOperation"))
        {
            var row = new global::MetaAnalyticsMdx.RangeOperation
            {
                Id = source.Id
            };
            typed.RangeOperationList.Add(row);
            index57.Add(source.Id, row);
        }

        var index58 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.ScopeStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScopeStatement"))
        {
            var row = new global::MetaAnalyticsMdx.ScopeStatement
            {
                Id = source.Id
            };
            typed.ScopeStatementList.Add(row);
            index58.Add(source.Id, row);
        }

        var index59 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.ScriptDocument>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptDocument"))
        {
            var row = new global::MetaAnalyticsMdx.ScriptDocument
            {
                Id = source.Id
            };
            typed.ScriptDocumentList.Add(row);
            index59.Add(source.Id, row);
        }

        var index60 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.SessionCalculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SessionCalculation"))
        {
            var row = new global::MetaAnalyticsMdx.SessionCalculation
            {
                Id = source.Id
            };
            typed.SessionCalculationList.Add(row);
            index60.Add(source.Id, row);
        }

        var index61 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.SetCalculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetCalculation"))
        {
            var row = new global::MetaAnalyticsMdx.SetCalculation
            {
                Id = source.Id
            };
            typed.SetCalculationList.Add(row);
            index61.Add(source.Id, row);
        }

        var index62 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.SetElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetElement"))
        {
            var row = new global::MetaAnalyticsMdx.SetElement
            {
                Id = source.Id
            };
            typed.SetElementList.Add(row);
            index62.Add(source.Id, row);
        }

        var index63 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.SetExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetExpression"))
        {
            var row = new global::MetaAnalyticsMdx.SetExpression
            {
                Id = source.Id
            };
            typed.SetExpressionList.Add(row);
            index63.Add(source.Id, row);
        }

        var index64 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.SingleQuotedLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SingleQuotedLiteral"))
        {
            var row = new global::MetaAnalyticsMdx.SingleQuotedLiteral
            {
                Id = source.Id
            };
            typed.SingleQuotedLiteralList.Add(row);
            index64.Add(source.Id, row);
        }

        var index65 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Statement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Statement"))
        {
            var row = new global::MetaAnalyticsMdx.Statement
            {
                Id = source.Id
            };
            typed.StatementList.Add(row);
            index65.Add(source.Id, row);
        }

        var index66 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.StatementBlock>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementBlock"))
        {
            var row = new global::MetaAnalyticsMdx.StatementBlock
            {
                Id = source.Id
            };
            typed.StatementBlockList.Add(row);
            index66.Add(source.Id, row);
        }

        var index67 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.StaticSet>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StaticSet"))
        {
            var row = new global::MetaAnalyticsMdx.StaticSet
            {
                Id = source.Id
            };
            typed.StaticSetList.Add(row);
            index67.Add(source.Id, row);
        }

        var index68 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.StrictHint>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StrictHint"))
        {
            var row = new global::MetaAnalyticsMdx.StrictHint
            {
                Id = source.Id
            };
            typed.StrictHintList.Add(row);
            index68.Add(source.Id, row);
        }

        var index69 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.StringLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StringLiteral"))
        {
            var row = new global::MetaAnalyticsMdx.StringLiteral
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.StringLiteralList.Add(row);
            index69.Add(source.Id, row);
        }

        var index70 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.Subselect>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subselect"))
        {
            var row = new global::MetaAnalyticsMdx.Subselect
            {
                Id = source.Id
            };
            typed.SubselectList.Add(row);
            index70.Add(source.Id, row);
        }

        var index71 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.ThisReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ThisReference"))
        {
            var row = new global::MetaAnalyticsMdx.ThisReference
            {
                Id = source.Id
            };
            typed.ThisReferenceList.Add(row);
            index71.Add(source.Id, row);
        }

        var index72 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.TrueLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TrueLiteral"))
        {
            var row = new global::MetaAnalyticsMdx.TrueLiteral
            {
                Id = source.Id
            };
            typed.TrueLiteralList.Add(row);
            index72.Add(source.Id, row);
        }

        var index73 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.TupleExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TupleExpression"))
        {
            var row = new global::MetaAnalyticsMdx.TupleExpression
            {
                Id = source.Id
            };
            typed.TupleExpressionList.Add(row);
            index73.Add(source.Id, row);
        }

        var index74 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.TupleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TupleMember"))
        {
            var row = new global::MetaAnalyticsMdx.TupleMember
            {
                Id = source.Id
            };
            typed.TupleMemberList.Add(row);
            index74.Add(source.Id, row);
        }

        var index75 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.UnaryMinus>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryMinus"))
        {
            var row = new global::MetaAnalyticsMdx.UnaryMinus
            {
                Id = source.Id
            };
            typed.UnaryMinusList.Add(row);
            index75.Add(source.Id, row);
        }

        var index76 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.UnaryOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryOperation"))
        {
            var row = new global::MetaAnalyticsMdx.UnaryOperation
            {
                Id = source.Id
            };
            typed.UnaryOperationList.Add(row);
            index76.Add(source.Id, row);
        }

        var index77 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.UnaryPlus>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryPlus"))
        {
            var row = new global::MetaAnalyticsMdx.UnaryPlus
            {
                Id = source.Id
            };
            typed.UnaryPlusList.Add(row);
            index77.Add(source.Id, row);
        }

        var index78 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.WhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClause"))
        {
            var row = new global::MetaAnalyticsMdx.WhenClause
            {
                Id = source.Id
            };
            typed.WhenClauseList.Add(row);
            index78.Add(source.Id, row);
        }

        var index79 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.WildcardSelection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WildcardSelection"))
        {
            var row = new global::MetaAnalyticsMdx.WildcardSelection
            {
                Id = source.Id
            };
            typed.WildcardSelectionList.Add(row);
            index79.Add(source.Id, row);
        }

        var index80 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.WithDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithDefinition"))
        {
            var row = new global::MetaAnalyticsMdx.WithDefinition
            {
                Id = source.Id
            };
            typed.WithDefinitionList.Add(row);
            index80.Add(source.Id, row);
        }

        var index81 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsMdx.XorOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XorOperation"))
        {
            var row = new global::MetaAnalyticsMdx.XorOperation
            {
                Id = source.Id
            };
            typed.XorOperationList.Add(row);
            index81.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AliasedExpression"))
        {
            var row = index0[source.Id];
            row.Alias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AliasId", index28);
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AndOperation"))
        {
            var row = index1[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Argument"))
        {
            var row = index2[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index24);
            row.PreviousArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousArgumentId", index2);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Assignment"))
        {
            var row = index3[source.Id];
            row.Statement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementId", index65);
            row.Target = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetId", index20);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AxisProperty"))
        {
            var row = index4[source.Id];
            row.PreviousProperty = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousPropertyId", index4);
            row.Property = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PropertyId", index20);
            row.QueryAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryAxisId", index54);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryOperation"))
        {
            var row = index5[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Left = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftId", index20);
            row.Right = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalculateStatement"))
        {
            var row = index6[source.Id];
            row.Statement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementId", index65);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Calculation"))
        {
            var row = index7[source.Id];
            row.Formula = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FormulaId", index20);
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NameId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalculationProperty"))
        {
            var row = index8[source.Id];
            row.Calculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalculationId", index7);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index28);
            row.PreviousProperty = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousPropertyId", index8);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpression"))
        {
            var row = index9[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Otherwise = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "OtherwiseId", index20);
            row.Selector = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "SelectorId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CellProperty"))
        {
            var row = index10[source.Id];
            row.PreviousProperty = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousPropertyId", index10);
            row.Property = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PropertyId", index20);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CreateStatement"))
        {
            var row = index11[source.Id];
            row.Calculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalculationId", index7);
            row.Statement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementId", index65);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeSource"))
        {
            var row = index12[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index28);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DelimitedIdentifier"))
        {
            var row = index13[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DivideOperation"))
        {
            var row = index14[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DynamicSet"))
        {
            var row = index16[source.Id];
            row.CreateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CreateStatementId", index11);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "EagerHint"))
        {
            var row = index17[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "EqualTo"))
        {
            var row = index18[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistingOperation"))
        {
            var row = index19[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index76);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionDocument"))
        {
            var row = index21[source.Id];
            row.Document = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentId", index15);
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FalseLiteral"))
        {
            var row = index22[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FreezeStatement"))
        {
            var row = index23[source.Id];
            row.Statement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementId", index65);
            row.Subcube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubcubeId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = index24[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Function = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterOrEqual"))
        {
            var row = index25[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterThan"))
        {
            var row = index26[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HiddenCalculation"))
        {
            var row = index27[source.Id];
            row.CreateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CreateStatementId", index11);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IsOperation"))
        {
            var row = index29[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyAccess"))
        {
            var row = index30[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Receiver = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ReceiverId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyComponent"))
        {
            var row = index31[source.Id];
            row.KeyAccess = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyAccessId", index30);
            row.PreviousComponent = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousComponentId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LazyHint"))
        {
            var row = index32[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessOrEqual"))
        {
            var row = index33[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessThan"))
        {
            var row = index34[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LibraryAccess"))
        {
            var row = index35[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index28);
            row.Library = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LibraryId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MemberCalculation"))
        {
            var row = index36[source.Id];
            row.Calculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalculationId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinusOperation"))
        {
            var row = index37[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiplyOperation"))
        {
            var row = index38[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedAxis"))
        {
            var row = index39[source.Id];
            row.QueryAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryAxisId", index54);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NameReference"))
        {
            var row = index40[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NonEmptyAxis"))
        {
            var row = index41[source.Id];
            row.QueryAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryAxisId", index54);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NonVisualSubselect"))
        {
            var row = index42[source.Id];
            row.Subselect = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubselectId", index70);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NotEqualTo"))
        {
            var row = index43[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NotOperation"))
        {
            var row = index44[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index76);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullLiteral"))
        {
            var row = index45[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumberedAxis"))
        {
            var row = index46[source.Id];
            row.QueryAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryAxisId", index54);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLiteral"))
        {
            var row = index47[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrOperation"))
        {
            var row = index48[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesizedExpression"))
        {
            var row = index49[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Inner = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InnerId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PlusOperation"))
        {
            var row = index50[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PowerOperation"))
        {
            var row = index51[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PropertyAccess"))
        {
            var row = index52[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index28);
            row.Receiver = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ReceiverId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Query"))
        {
            var row = index53[source.Id];
            row.Slicer = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "SlicerId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryAxis"))
        {
            var row = index54[source.Id];
            row.Members = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MembersId", index20);
            row.PreviousAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousAxisId", index54);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDocument"))
        {
            var row = index55[source.Id];
            row.Document = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentId", index15);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuotedFormula"))
        {
            var row = index56[source.Id];
            row.Calculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalculationId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RangeOperation"))
        {
            var row = index57[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScopeStatement"))
        {
            var row = index58[source.Id];
            row.Body = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BodyId", index66);
            row.Statement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementId", index65);
            row.Subcube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubcubeId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScriptDocument"))
        {
            var row = index59[source.Id];
            row.Document = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DocumentId", index15);
            row.StatementBlock = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementBlockId", index66);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SessionCalculation"))
        {
            var row = index60[source.Id];
            row.CreateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CreateStatementId", index11);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetCalculation"))
        {
            var row = index61[source.Id];
            row.Calculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalculationId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetElement"))
        {
            var row = index62[source.Id];
            row.Element = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ElementId", index20);
            row.PreviousElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousElementId", index62);
            row.SetExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SetExpressionId", index63);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SetExpression"))
        {
            var row = index63[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SingleQuotedLiteral"))
        {
            var row = index64[source.Id];
            row.StringLiteral = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StringLiteralId", index69);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Statement"))
        {
            var row = index65[source.Id];
            row.PreviousStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousStatementId", index65);
            row.StatementBlock = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementBlockId", index66);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StaticSet"))
        {
            var row = index67[source.Id];
            row.CreateStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CreateStatementId", index11);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StrictHint"))
        {
            var row = index68[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StringLiteral"))
        {
            var row = index69[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subselect"))
        {
            var row = index70[source.Id];
            row.InnerQuery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InnerQueryId", index53);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ThisReference"))
        {
            var row = index71[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TrueLiteral"))
        {
            var row = index72[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TupleExpression"))
        {
            var row = index73[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TupleMember"))
        {
            var row = index74[source.Id];
            row.Member = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MemberId", index20);
            row.PreviousMember = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousMemberId", index74);
            row.TupleExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TupleExpressionId", index73);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryMinus"))
        {
            var row = index75[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index76);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryOperation"))
        {
            var row = index76[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Operand = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OperandId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryPlus"))
        {
            var row = index77[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index76);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClause"))
        {
            var row = index78[source.Id];
            row.CaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CaseExpressionId", index9);
            row.Condition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionId", index20);
            row.PreviousClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousClauseId", index78);
            row.Result = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ResultId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WildcardSelection"))
        {
            var row = index79[source.Id];
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithDefinition"))
        {
            var row = index80[source.Id];
            row.Calculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalculationId", index7);
            row.PreviousDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousDefinitionId", index80);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "XorOperation"))
        {
            var row = index81[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index5);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaAnalyticsMdx.MetaAnalyticsMdxModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaAnalyticsMdx"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AliasedExpressionList, row => row.Id, "AliasedExpression");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AndOperationList, row => row.Id, "AndOperation");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ArgumentList, row => row.Id, "Argument");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AssignmentList, row => row.Id, "Assignment");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AxisPropertyList, row => row.Id, "AxisProperty");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryOperationList, row => row.Id, "BinaryOperation");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalculateStatementList, row => row.Id, "CalculateStatement");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalculationList, row => row.Id, "Calculation");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalculationPropertyList, row => row.Id, "CalculationProperty");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CaseExpressionList, row => row.Id, "CaseExpression");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CellPropertyList, row => row.Id, "CellProperty");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CreateStatementList, row => row.Id, "CreateStatement");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeSourceList, row => row.Id, "CubeSource");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DelimitedIdentifierList, row => row.Id, "DelimitedIdentifier");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DivideOperationList, row => row.Id, "DivideOperation");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DocumentList, row => row.Id, "Document");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DynamicSetList, row => row.Id, "DynamicSet");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.EagerHintList, row => row.Id, "EagerHint");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.EqualToList, row => row.Id, "EqualTo");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExistingOperationList, row => row.Id, "ExistingOperation");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionList, row => row.Id, "Expression");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionDocumentList, row => row.Id, "ExpressionDocument");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FalseLiteralList, row => row.Id, "FalseLiteral");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FreezeStatementList, row => row.Id, "FreezeStatement");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallList, row => row.Id, "FunctionCall");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GreaterOrEqualList, row => row.Id, "GreaterOrEqual");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GreaterThanList, row => row.Id, "GreaterThan");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HiddenCalculationList, row => row.Id, "HiddenCalculation");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierList, row => row.Id, "Identifier");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IsOperationList, row => row.Id, "IsOperation");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyAccessList, row => row.Id, "KeyAccess");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyComponentList, row => row.Id, "KeyComponent");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LazyHintList, row => row.Id, "LazyHint");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LessOrEqualList, row => row.Id, "LessOrEqual");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LessThanList, row => row.Id, "LessThan");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LibraryAccessList, row => row.Id, "LibraryAccess");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MemberCalculationList, row => row.Id, "MemberCalculation");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinusOperationList, row => row.Id, "MinusOperation");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiplyOperationList, row => row.Id, "MultiplyOperation");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedAxisList, row => row.Id, "NamedAxis");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NameReferenceList, row => row.Id, "NameReference");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NonEmptyAxisList, row => row.Id, "NonEmptyAxis");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NonVisualSubselectList, row => row.Id, "NonVisualSubselect");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NotEqualToList, row => row.Id, "NotEqualTo");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NotOperationList, row => row.Id, "NotOperation");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullLiteralList, row => row.Id, "NullLiteral");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumberedAxisList, row => row.Id, "NumberedAxis");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericLiteralList, row => row.Id, "NumericLiteral");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OrOperationList, row => row.Id, "OrOperation");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParenthesizedExpressionList, row => row.Id, "ParenthesizedExpression");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PlusOperationList, row => row.Id, "PlusOperation");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PowerOperationList, row => row.Id, "PowerOperation");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PropertyAccessList, row => row.Id, "PropertyAccess");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryList, row => row.Id, "Query");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryAxisList, row => row.Id, "QueryAxis");
        var index55 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryDocumentList, row => row.Id, "QueryDocument");
        var index56 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuotedFormulaList, row => row.Id, "QuotedFormula");
        var index57 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RangeOperationList, row => row.Id, "RangeOperation");
        var index58 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScopeStatementList, row => row.Id, "ScopeStatement");
        var index59 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScriptDocumentList, row => row.Id, "ScriptDocument");
        var index60 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SessionCalculationList, row => row.Id, "SessionCalculation");
        var index61 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetCalculationList, row => row.Id, "SetCalculation");
        var index62 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetElementList, row => row.Id, "SetElement");
        var index63 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SetExpressionList, row => row.Id, "SetExpression");
        var index64 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SingleQuotedLiteralList, row => row.Id, "SingleQuotedLiteral");
        var index65 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StatementList, row => row.Id, "Statement");
        var index66 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StatementBlockList, row => row.Id, "StatementBlock");
        var index67 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StaticSetList, row => row.Id, "StaticSet");
        var index68 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StrictHintList, row => row.Id, "StrictHint");
        var index69 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StringLiteralList, row => row.Id, "StringLiteral");
        var index70 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubselectList, row => row.Id, "Subselect");
        var index71 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ThisReferenceList, row => row.Id, "ThisReference");
        var index72 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TrueLiteralList, row => row.Id, "TrueLiteral");
        var index73 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TupleExpressionList, row => row.Id, "TupleExpression");
        var index74 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TupleMemberList, row => row.Id, "TupleMember");
        var index75 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnaryMinusList, row => row.Id, "UnaryMinus");
        var index76 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnaryOperationList, row => row.Id, "UnaryOperation");
        var index77 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnaryPlusList, row => row.Id, "UnaryPlus");
        var index78 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhenClauseList, row => row.Id, "WhenClause");
        var index79 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WildcardSelectionList, row => row.Id, "WildcardSelection");
        var index80 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WithDefinitionList, row => row.Id, "WithDefinition");
        var index81 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.XorOperationList, row => row.Id, "XorOperation");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Alias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Alias, row.Alias.Id, index28, "AliasedExpression.Alias");
                target.RelationshipIds.Add("AliasId", row.Alias.Id);
            }

            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "AliasedExpression.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "AliasedExpression.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("AliasedExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "AndOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("AndOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index24, "Argument.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.PreviousArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousArgument, row.PreviousArgument.Id, index2, "Argument.PreviousArgument");
                target.RelationshipIds.Add("PreviousArgumentId", row.PreviousArgument.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "Argument.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("Argument").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Statement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Statement, row.Statement.Id, index65, "Assignment.Statement");
                target.RelationshipIds.Add("StatementId", row.Statement.Id);
            }

            if (row.Target is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Target, row.Target.Id, index20, "Assignment.Target");
                target.RelationshipIds.Add("TargetId", row.Target.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "Assignment.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("Assignment").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousProperty is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousProperty, row.PreviousProperty.Id, index4, "AxisProperty.PreviousProperty");
                target.RelationshipIds.Add("PreviousPropertyId", row.PreviousProperty.Id);
            }

            if (row.Property is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Property, row.Property.Id, index20, "AxisProperty.Property");
                target.RelationshipIds.Add("PropertyId", row.Property.Id);
            }

            if (row.QueryAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryAxis, row.QueryAxis.Id, index54, "AxisProperty.QueryAxis");
                target.RelationshipIds.Add("QueryAxisId", row.QueryAxis.Id);
            }

            instance.GetOrCreateEntityRecords("AxisProperty").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "BinaryOperation.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Left is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Left, row.Left.Id, index20, "BinaryOperation.Left");
                target.RelationshipIds.Add("LeftId", row.Left.Id);
            }

            if (row.Right is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Right, row.Right.Id, index20, "BinaryOperation.Right");
                target.RelationshipIds.Add("RightId", row.Right.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Statement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Statement, row.Statement.Id, index65, "CalculateStatement.Statement");
                target.RelationshipIds.Add("StatementId", row.Statement.Id);
            }

            instance.GetOrCreateEntityRecords("CalculateStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Formula is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Formula, row.Formula.Id, index20, "Calculation.Formula");
                target.RelationshipIds.Add("FormulaId", row.Formula.Id);
            }

            if (row.Name is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Name, row.Name.Id, index20, "Calculation.Name");
                target.RelationshipIds.Add("NameId", row.Name.Id);
            }

            instance.GetOrCreateEntityRecords("Calculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Calculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Calculation, row.Calculation.Id, index7, "CalculationProperty.Calculation");
                target.RelationshipIds.Add("CalculationId", row.Calculation.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index28, "CalculationProperty.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.PreviousProperty is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousProperty, row.PreviousProperty.Id, index8, "CalculationProperty.PreviousProperty");
                target.RelationshipIds.Add("PreviousPropertyId", row.PreviousProperty.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "CalculationProperty.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("CalculationProperty").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "CaseExpression.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Otherwise is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Otherwise, row.Otherwise.Id, index20, "CaseExpression.Otherwise");
                target.RelationshipIds.Add("OtherwiseId", row.Otherwise.Id);
            }

            if (row.Selector is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Selector, row.Selector.Id, index20, "CaseExpression.Selector");
                target.RelationshipIds.Add("SelectorId", row.Selector.Id);
            }

            instance.GetOrCreateEntityRecords("CaseExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousProperty is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousProperty, row.PreviousProperty.Id, index10, "CellProperty.PreviousProperty");
                target.RelationshipIds.Add("PreviousPropertyId", row.PreviousProperty.Id);
            }

            if (row.Property is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Property, row.Property.Id, index20, "CellProperty.Property");
                target.RelationshipIds.Add("PropertyId", row.Property.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "CellProperty.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("CellProperty").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Calculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Calculation, row.Calculation.Id, index7, "CreateStatement.Calculation");
                target.RelationshipIds.Add("CalculationId", row.Calculation.Id);
            }

            if (row.Statement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Statement, row.Statement.Id, index65, "CreateStatement.Statement");
                target.RelationshipIds.Add("StatementId", row.Statement.Id);
            }

            instance.GetOrCreateEntityRecords("CreateStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index28, "CubeSource.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "CubeSource.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("CubeSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index28, "DelimitedIdentifier.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("DelimitedIdentifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "DivideOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("DivideOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("Document").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CreateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CreateStatement, row.CreateStatement.Id, index11, "DynamicSet.CreateStatement");
                target.RelationshipIds.Add("CreateStatementId", row.CreateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("DynamicSet").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "EagerHint.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("EagerHint").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "EqualTo.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("EqualTo").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index76, "ExistingOperation.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("ExistingOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("Expression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Document is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Document, row.Document.Id, index15, "ExpressionDocument.Document");
                target.RelationshipIds.Add("DocumentId", row.Document.Id);
            }

            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "ExpressionDocument.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionDocument").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "FalseLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("FalseLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Statement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Statement, row.Statement.Id, index65, "FreezeStatement.Statement");
                target.RelationshipIds.Add("StatementId", row.Statement.Id);
            }

            if (row.Subcube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Subcube, row.Subcube.Id, index20, "FreezeStatement.Subcube");
                target.RelationshipIds.Add("SubcubeId", row.Subcube.Id);
            }

            instance.GetOrCreateEntityRecords("FreezeStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "FunctionCall.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Function is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Function, row.Function.Id, index20, "FunctionCall.Function");
                target.RelationshipIds.Add("FunctionId", row.Function.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "GreaterOrEqual.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("GreaterOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "GreaterThan.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("GreaterThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CreateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CreateStatement, row.CreateStatement.Id, index11, "HiddenCalculation.CreateStatement");
                target.RelationshipIds.Add("CreateStatementId", row.CreateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("HiddenCalculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("Identifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "IsOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("IsOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "KeyAccess.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Receiver is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Receiver, row.Receiver.Id, index20, "KeyAccess.Receiver");
                target.RelationshipIds.Add("ReceiverId", row.Receiver.Id);
            }

            instance.GetOrCreateEntityRecords("KeyAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyValue is not null)
                target.Values.Add("KeyValue", row.KeyValue);
            if (row.KeyAccess is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyAccess, row.KeyAccess.Id, index30, "KeyComponent.KeyAccess");
                target.RelationshipIds.Add("KeyAccessId", row.KeyAccess.Id);
            }

            if (row.PreviousComponent is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousComponent, row.PreviousComponent.Id, index31, "KeyComponent.PreviousComponent");
                target.RelationshipIds.Add("PreviousComponentId", row.PreviousComponent.Id);
            }

            instance.GetOrCreateEntityRecords("KeyComponent").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "LazyHint.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("LazyHint").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "LessOrEqual.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("LessOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "LessThan.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("LessThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "LibraryAccess.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index28, "LibraryAccess.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.Library is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Library, row.Library.Id, index20, "LibraryAccess.Library");
                target.RelationshipIds.Add("LibraryId", row.Library.Id);
            }

            instance.GetOrCreateEntityRecords("LibraryAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Calculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Calculation, row.Calculation.Id, index7, "MemberCalculation.Calculation");
                target.RelationshipIds.Add("CalculationId", row.Calculation.Id);
            }

            instance.GetOrCreateEntityRecords("MemberCalculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "MinusOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("MinusOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "MultiplyOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("MultiplyOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AxisName is not null)
                target.Values.Add("AxisName", row.AxisName);
            if (row.QueryAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryAxis, row.QueryAxis.Id, index54, "NamedAxis.QueryAxis");
                target.RelationshipIds.Add("QueryAxisId", row.QueryAxis.Id);
            }

            instance.GetOrCreateEntityRecords("NamedAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "NameReference.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index28, "NameReference.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("NameReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryAxis, row.QueryAxis.Id, index54, "NonEmptyAxis.QueryAxis");
                target.RelationshipIds.Add("QueryAxisId", row.QueryAxis.Id);
            }

            instance.GetOrCreateEntityRecords("NonEmptyAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Subselect is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Subselect, row.Subselect.Id, index70, "NonVisualSubselect.Subselect");
                target.RelationshipIds.Add("SubselectId", row.Subselect.Id);
            }

            instance.GetOrCreateEntityRecords("NonVisualSubselect").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "NotEqualTo.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("NotEqualTo").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index76, "NotOperation.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("NotOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "NullLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("NullLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AxisNumber is not null)
                target.Values.Add("AxisNumber", row.AxisNumber);
            if (row.QueryAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryAxis, row.QueryAxis.Id, index54, "NumberedAxis.QueryAxis");
                target.RelationshipIds.Add("QueryAxisId", row.QueryAxis.Id);
            }

            instance.GetOrCreateEntityRecords("NumberedAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NumberText is not null)
                target.Values.Add("NumberText", row.NumberText);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "NumericLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("NumericLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "OrOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("OrOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "ParenthesizedExpression.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Inner is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Inner, row.Inner.Id, index20, "ParenthesizedExpression.Inner");
                target.RelationshipIds.Add("InnerId", row.Inner.Id);
            }

            instance.GetOrCreateEntityRecords("ParenthesizedExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "PlusOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("PlusOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "PowerOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("PowerOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "PropertyAccess.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index28, "PropertyAccess.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.Receiver is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Receiver, row.Receiver.Id, index20, "PropertyAccess.Receiver");
                target.RelationshipIds.Add("ReceiverId", row.Receiver.Id);
            }

            instance.GetOrCreateEntityRecords("PropertyAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Slicer is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Slicer, row.Slicer.Id, index20, "Query.Slicer");
                target.RelationshipIds.Add("SlicerId", row.Slicer.Id);
            }

            instance.GetOrCreateEntityRecords("Query").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Members is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Members, row.Members.Id, index20, "QueryAxis.Members");
                target.RelationshipIds.Add("MembersId", row.Members.Id);
            }

            if (row.PreviousAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousAxis, row.PreviousAxis.Id, index54, "QueryAxis.PreviousAxis");
                target.RelationshipIds.Add("PreviousAxisId", row.PreviousAxis.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "QueryAxis.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("QueryAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index55))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Document is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Document, row.Document.Id, index15, "QueryDocument.Document");
                target.RelationshipIds.Add("DocumentId", row.Document.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "QueryDocument.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("QueryDocument").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index56))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Calculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Calculation, row.Calculation.Id, index7, "QuotedFormula.Calculation");
                target.RelationshipIds.Add("CalculationId", row.Calculation.Id);
            }

            instance.GetOrCreateEntityRecords("QuotedFormula").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index57))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "RangeOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("RangeOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index58))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Body is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Body, row.Body.Id, index66, "ScopeStatement.Body");
                target.RelationshipIds.Add("BodyId", row.Body.Id);
            }

            if (row.Statement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Statement, row.Statement.Id, index65, "ScopeStatement.Statement");
                target.RelationshipIds.Add("StatementId", row.Statement.Id);
            }

            if (row.Subcube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Subcube, row.Subcube.Id, index20, "ScopeStatement.Subcube");
                target.RelationshipIds.Add("SubcubeId", row.Subcube.Id);
            }

            instance.GetOrCreateEntityRecords("ScopeStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index59))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Document is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Document, row.Document.Id, index15, "ScriptDocument.Document");
                target.RelationshipIds.Add("DocumentId", row.Document.Id);
            }

            if (row.StatementBlock is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementBlock, row.StatementBlock.Id, index66, "ScriptDocument.StatementBlock");
                target.RelationshipIds.Add("StatementBlockId", row.StatementBlock.Id);
            }

            instance.GetOrCreateEntityRecords("ScriptDocument").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index60))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CreateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CreateStatement, row.CreateStatement.Id, index11, "SessionCalculation.CreateStatement");
                target.RelationshipIds.Add("CreateStatementId", row.CreateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("SessionCalculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index61))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Calculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Calculation, row.Calculation.Id, index7, "SetCalculation.Calculation");
                target.RelationshipIds.Add("CalculationId", row.Calculation.Id);
            }

            instance.GetOrCreateEntityRecords("SetCalculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index62))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Element is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Element, row.Element.Id, index20, "SetElement.Element");
                target.RelationshipIds.Add("ElementId", row.Element.Id);
            }

            if (row.PreviousElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousElement, row.PreviousElement.Id, index62, "SetElement.PreviousElement");
                target.RelationshipIds.Add("PreviousElementId", row.PreviousElement.Id);
            }

            if (row.SetExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SetExpression, row.SetExpression.Id, index63, "SetElement.SetExpression");
                target.RelationshipIds.Add("SetExpressionId", row.SetExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SetElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index63))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "SetExpression.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("SetExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index64))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StringLiteral is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StringLiteral, row.StringLiteral.Id, index69, "SingleQuotedLiteral.StringLiteral");
                target.RelationshipIds.Add("StringLiteralId", row.StringLiteral.Id);
            }

            instance.GetOrCreateEntityRecords("SingleQuotedLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index65))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousStatement, row.PreviousStatement.Id, index65, "Statement.PreviousStatement");
                target.RelationshipIds.Add("PreviousStatementId", row.PreviousStatement.Id);
            }

            if (row.StatementBlock is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementBlock, row.StatementBlock.Id, index66, "Statement.StatementBlock");
                target.RelationshipIds.Add("StatementBlockId", row.StatementBlock.Id);
            }

            instance.GetOrCreateEntityRecords("Statement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index66))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("StatementBlock").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index67))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CreateStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CreateStatement, row.CreateStatement.Id, index11, "StaticSet.CreateStatement");
                target.RelationshipIds.Add("CreateStatementId", row.CreateStatement.Id);
            }

            instance.GetOrCreateEntityRecords("StaticSet").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index68))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "StrictHint.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("StrictHint").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index69))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "StringLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("StringLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index70))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InnerQuery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InnerQuery, row.InnerQuery.Id, index53, "Subselect.InnerQuery");
                target.RelationshipIds.Add("InnerQueryId", row.InnerQuery.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "Subselect.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("Subselect").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index71))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "ThisReference.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("ThisReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index72))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "TrueLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("TrueLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index73))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "TupleExpression.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("TupleExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index74))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Member is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Member, row.Member.Id, index20, "TupleMember.Member");
                target.RelationshipIds.Add("MemberId", row.Member.Id);
            }

            if (row.PreviousMember is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousMember, row.PreviousMember.Id, index74, "TupleMember.PreviousMember");
                target.RelationshipIds.Add("PreviousMemberId", row.PreviousMember.Id);
            }

            if (row.TupleExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TupleExpression, row.TupleExpression.Id, index73, "TupleMember.TupleExpression");
                target.RelationshipIds.Add("TupleExpressionId", row.TupleExpression.Id);
            }

            instance.GetOrCreateEntityRecords("TupleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index75))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index76, "UnaryMinus.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("UnaryMinus").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index76))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "UnaryOperation.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Operand is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Operand, row.Operand.Id, index20, "UnaryOperation.Operand");
                target.RelationshipIds.Add("OperandId", row.Operand.Id);
            }

            instance.GetOrCreateEntityRecords("UnaryOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index77))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index76, "UnaryPlus.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("UnaryPlus").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index78))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CaseExpression, row.CaseExpression.Id, index9, "WhenClause.CaseExpression");
                target.RelationshipIds.Add("CaseExpressionId", row.CaseExpression.Id);
            }

            if (row.Condition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Condition, row.Condition.Id, index20, "WhenClause.Condition");
                target.RelationshipIds.Add("ConditionId", row.Condition.Id);
            }

            if (row.PreviousClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousClause, row.PreviousClause.Id, index78, "WhenClause.PreviousClause");
                target.RelationshipIds.Add("PreviousClauseId", row.PreviousClause.Id);
            }

            if (row.Result is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Result, row.Result.Id, index20, "WhenClause.Result");
                target.RelationshipIds.Add("ResultId", row.Result.Id);
            }

            instance.GetOrCreateEntityRecords("WhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index79))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "WildcardSelection.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("WildcardSelection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index80))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Calculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Calculation, row.Calculation.Id, index7, "WithDefinition.Calculation");
                target.RelationshipIds.Add("CalculationId", row.Calculation.Id);
            }

            if (row.PreviousDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousDefinition, row.PreviousDefinition.Id, index80, "WithDefinition.PreviousDefinition");
                target.RelationshipIds.Add("PreviousDefinitionId", row.PreviousDefinition.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index53, "WithDefinition.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("WithDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index81))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index5, "XorOperation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("XorOperation").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}