// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaAnalyticsDax;
public sealed class MetaAnalyticsDaxWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaAnalyticsDax.MetaAnalyticsDaxModel>
{
    public global::MetaAnalyticsDax.MetaAnalyticsDaxModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaAnalyticsDax", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaAnalyticsDax' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaAnalyticsDax.MetaAnalyticsDaxModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Addition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Addition"))
        {
            var row = new global::MetaAnalyticsDax.Addition
            {
                Id = source.Id
            };
            typed.AdditionList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Argument>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Argument"))
        {
            var row = new global::MetaAnalyticsDax.Argument
            {
                Id = source.Id
            };
            typed.ArgumentList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.AscendingOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AscendingOrder"))
        {
            var row = new global::MetaAnalyticsDax.AscendingOrder
            {
                Id = source.Id
            };
            typed.AscendingOrderList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.BinaryOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryOperation"))
        {
            var row = new global::MetaAnalyticsDax.BinaryOperation
            {
                Id = source.Id
            };
            typed.BinaryOperationList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.BlankOrdering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlankOrdering"))
        {
            var row = new global::MetaAnalyticsDax.BlankOrdering
            {
                Id = source.Id
            };
            typed.BlankOrderingList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.BlanksDefault>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlanksDefault"))
        {
            var row = new global::MetaAnalyticsDax.BlanksDefault
            {
                Id = source.Id
            };
            typed.BlanksDefaultList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.BlanksFirst>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlanksFirst"))
        {
            var row = new global::MetaAnalyticsDax.BlanksFirst
            {
                Id = source.Id
            };
            typed.BlanksFirstList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.BlanksLast>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlanksLast"))
        {
            var row = new global::MetaAnalyticsDax.BlanksLast
            {
                Id = source.Id
            };
            typed.BlanksLastList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.ColumnAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnAxis"))
        {
            var row = new global::MetaAnalyticsDax.ColumnAxis
            {
                Id = source.Id
            };
            typed.ColumnAxisList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.ColumnDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnDefinition"))
        {
            var row = new global::MetaAnalyticsDax.ColumnDefinition
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.ColumnDefinitionList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Concatenation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Concatenation"))
        {
            var row = new global::MetaAnalyticsDax.Concatenation
            {
                Id = source.Id
            };
            typed.ConcatenationList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Conjunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Conjunction"))
        {
            var row = new global::MetaAnalyticsDax.Conjunction
            {
                Id = source.Id
            };
            typed.ConjunctionList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.DateTimeLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DateTimeLiteral"))
        {
            var row = new global::MetaAnalyticsDax.DateTimeLiteral
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.DateTimeLiteralList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Definition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Definition"))
        {
            var row = new global::MetaAnalyticsDax.Definition
            {
                Id = source.Id
            };
            typed.DefinitionList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.DescendingOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DescendingOrder"))
        {
            var row = new global::MetaAnalyticsDax.DescendingOrder
            {
                Id = source.Id
            };
            typed.DescendingOrderList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Disjunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Disjunction"))
        {
            var row = new global::MetaAnalyticsDax.Disjunction
            {
                Id = source.Id
            };
            typed.DisjunctionList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Division>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Division"))
        {
            var row = new global::MetaAnalyticsDax.Division
            {
                Id = source.Id
            };
            typed.DivisionList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Equality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Equality"))
        {
            var row = new global::MetaAnalyticsDax.Equality
            {
                Id = source.Id
            };
            typed.EqualityList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Evaluation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Evaluation"))
        {
            var row = new global::MetaAnalyticsDax.Evaluation
            {
                Id = source.Id
            };
            typed.EvaluationList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Exponentiation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Exponentiation"))
        {
            var row = new global::MetaAnalyticsDax.Exponentiation
            {
                Id = source.Id
            };
            typed.ExponentiationList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Expression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Expression"))
        {
            var row = new global::MetaAnalyticsDax.Expression
            {
                Id = source.Id
            };
            typed.ExpressionList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.ExpressionParameter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionParameter"))
        {
            var row = new global::MetaAnalyticsDax.ExpressionParameter
            {
                Id = source.Id
            };
            typed.ExpressionParameterList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.ExpressionRoot>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionRoot"))
        {
            var row = new global::MetaAnalyticsDax.ExpressionRoot
            {
                Id = source.Id
            };
            typed.ExpressionRootList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.FalseLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FalseLiteral"))
        {
            var row = new global::MetaAnalyticsDax.FalseLiteral
            {
                Id = source.Id
            };
            typed.FalseLiteralList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.FieldReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FieldReference"))
        {
            var row = new global::MetaAnalyticsDax.FieldReference
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.FieldReferenceList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.FunctionCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = new global::MetaAnalyticsDax.FunctionCall
            {
                Id = source.Id
            };
            typed.FunctionCallList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.FunctionDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionDefinition"))
        {
            var row = new global::MetaAnalyticsDax.FunctionDefinition
            {
                Id = source.Id
            };
            typed.FunctionDefinitionList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.FunctionName>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionName"))
        {
            var row = new global::MetaAnalyticsDax.FunctionName
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.FunctionNameList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.FunctionParameter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionParameter"))
        {
            var row = new global::MetaAnalyticsDax.FunctionParameter
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.ScalarTypeName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ScalarTypeName");
            row.TypeName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TypeName");
            typed.FunctionParameterList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.GreaterOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterOrEqual"))
        {
            var row = new global::MetaAnalyticsDax.GreaterOrEqual
            {
                Id = source.Id
            };
            typed.GreaterOrEqualList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.GreaterThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterThan"))
        {
            var row = new global::MetaAnalyticsDax.GreaterThan
            {
                Id = source.Id
            };
            typed.GreaterThanList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.GroupColumn>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupColumn"))
        {
            var row = new global::MetaAnalyticsDax.GroupColumn
            {
                Id = source.Id
            };
            typed.GroupColumnList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Identifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Identifier"))
        {
            var row = new global::MetaAnalyticsDax.Identifier
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.IdentifierList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Inequality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Inequality"))
        {
            var row = new global::MetaAnalyticsDax.Inequality
            {
                Id = source.Id
            };
            typed.InequalityList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.LessOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessOrEqual"))
        {
            var row = new global::MetaAnalyticsDax.LessOrEqual
            {
                Id = source.Id
            };
            typed.LessOrEqualList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.LessThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessThan"))
        {
            var row = new global::MetaAnalyticsDax.LessThan
            {
                Id = source.Id
            };
            typed.LessThanList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.LevelReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LevelReference"))
        {
            var row = new global::MetaAnalyticsDax.LevelReference
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.LevelReferenceList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.LogicalNot>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LogicalNot"))
        {
            var row = new global::MetaAnalyticsDax.LogicalNot
            {
                Id = source.Id
            };
            typed.LogicalNotList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.MeasureDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureDefinition"))
        {
            var row = new global::MetaAnalyticsDax.MeasureDefinition
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.MeasureDefinitionList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Membership>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Membership"))
        {
            var row = new global::MetaAnalyticsDax.Membership
            {
                Id = source.Id
            };
            typed.MembershipList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Multiplication>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Multiplication"))
        {
            var row = new global::MetaAnalyticsDax.Multiplication
            {
                Id = source.Id
            };
            typed.MultiplicationList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.NameReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NameReference"))
        {
            var row = new global::MetaAnalyticsDax.NameReference
            {
                Id = source.Id
            };
            typed.NameReferenceList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Negative>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Negative"))
        {
            var row = new global::MetaAnalyticsDax.Negative
            {
                Id = source.Id
            };
            typed.NegativeList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.NumberLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumberLiteral"))
        {
            var row = new global::MetaAnalyticsDax.NumberLiteral
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.NumberLiteralList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.OrderBy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderBy"))
        {
            var row = new global::MetaAnalyticsDax.OrderBy
            {
                Id = source.Id
            };
            typed.OrderByList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.ParameterReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterReference"))
        {
            var row = new global::MetaAnalyticsDax.ParameterReference
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.ParameterReferenceList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Positive>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Positive"))
        {
            var row = new global::MetaAnalyticsDax.Positive
            {
                Id = source.Id
            };
            typed.PositiveList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Query>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Query"))
        {
            var row = new global::MetaAnalyticsDax.Query
            {
                Id = source.Id
            };
            typed.QueryList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.QuotedIdentifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuotedIdentifier"))
        {
            var row = new global::MetaAnalyticsDax.QuotedIdentifier
            {
                Id = source.Id
            };
            typed.QuotedIdentifierList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.RowAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowAxis"))
        {
            var row = new global::MetaAnalyticsDax.RowAxis
            {
                Id = source.Id
            };
            typed.RowAxisList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.RowConstructor>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowConstructor"))
        {
            var row = new global::MetaAnalyticsDax.RowConstructor
            {
                Id = source.Id
            };
            typed.RowConstructorList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.RowElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowElement"))
        {
            var row = new global::MetaAnalyticsDax.RowElement
            {
                Id = source.Id
            };
            typed.RowElementList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.SortKey>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SortKey"))
        {
            var row = new global::MetaAnalyticsDax.SortKey
            {
                Id = source.Id
            };
            typed.SortKeyList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.StartValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StartValue"))
        {
            var row = new global::MetaAnalyticsDax.StartValue
            {
                Id = source.Id
            };
            typed.StartValueList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.StrictEquality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StrictEquality"))
        {
            var row = new global::MetaAnalyticsDax.StrictEquality
            {
                Id = source.Id
            };
            typed.StrictEqualityList.Add(row);
            index54.Add(source.Id, row);
        }

        var index55 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.Subtraction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subtraction"))
        {
            var row = new global::MetaAnalyticsDax.Subtraction
            {
                Id = source.Id
            };
            typed.SubtractionList.Add(row);
            index55.Add(source.Id, row);
        }

        var index56 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.TableConstructor>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableConstructor"))
        {
            var row = new global::MetaAnalyticsDax.TableConstructor
            {
                Id = source.Id
            };
            typed.TableConstructorList.Add(row);
            index56.Add(source.Id, row);
        }

        var index57 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.TableDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableDefinition"))
        {
            var row = new global::MetaAnalyticsDax.TableDefinition
            {
                Id = source.Id
            };
            typed.TableDefinitionList.Add(row);
            index57.Add(source.Id, row);
        }

        var index58 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.TableElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableElement"))
        {
            var row = new global::MetaAnalyticsDax.TableElement
            {
                Id = source.Id
            };
            typed.TableElementList.Add(row);
            index58.Add(source.Id, row);
        }

        var index59 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.TextLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TextLiteral"))
        {
            var row = new global::MetaAnalyticsDax.TextLiteral
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.TextLiteralList.Add(row);
            index59.Add(source.Id, row);
        }

        var index60 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.TrueLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TrueLiteral"))
        {
            var row = new global::MetaAnalyticsDax.TrueLiteral
            {
                Id = source.Id
            };
            typed.TrueLiteralList.Add(row);
            index60.Add(source.Id, row);
        }

        var index61 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.UnaryOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryOperation"))
        {
            var row = new global::MetaAnalyticsDax.UnaryOperation
            {
                Id = source.Id
            };
            typed.UnaryOperationList.Add(row);
            index61.Add(source.Id, row);
        }

        var index62 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.ValueParameter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueParameter"))
        {
            var row = new global::MetaAnalyticsDax.ValueParameter
            {
                Id = source.Id
            };
            typed.ValueParameterList.Add(row);
            index62.Add(source.Id, row);
        }

        var index63 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.VariableBinding>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VariableBinding"))
        {
            var row = new global::MetaAnalyticsDax.VariableBinding
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.VariableBindingList.Add(row);
            index63.Add(source.Id, row);
        }

        var index64 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.VariableDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VariableDefinition"))
        {
            var row = new global::MetaAnalyticsDax.VariableDefinition
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.VariableDefinitionList.Add(row);
            index64.Add(source.Id, row);
        }

        var index65 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.VariableScope>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VariableScope"))
        {
            var row = new global::MetaAnalyticsDax.VariableScope
            {
                Id = source.Id
            };
            typed.VariableScopeList.Add(row);
            index65.Add(source.Id, row);
        }

        var index66 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.VisualAxis>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VisualAxis"))
        {
            var row = new global::MetaAnalyticsDax.VisualAxis
            {
                Id = source.Id
            };
            typed.VisualAxisList.Add(row);
            index66.Add(source.Id, row);
        }

        var index67 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.VisualGroup>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VisualGroup"))
        {
            var row = new global::MetaAnalyticsDax.VisualGroup
            {
                Id = source.Id
            };
            typed.VisualGroupList.Add(row);
            index67.Add(source.Id, row);
        }

        var index68 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalyticsDax.VisualShape>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VisualShape"))
        {
            var row = new global::MetaAnalyticsDax.VisualShape
            {
                Id = source.Id
            };
            row.DensifyName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DensifyName");
            typed.VisualShapeList.Add(row);
            index68.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Addition"))
        {
            var row = index0[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Argument"))
        {
            var row = index1[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index25);
            row.PreviousArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousArgumentId", index1);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AscendingOrder"))
        {
            var row = index2[source.Id];
            row.SortKey = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortKeyId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryOperation"))
        {
            var row = index3[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Left = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftId", index20);
            row.Right = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlankOrdering"))
        {
            var row = index4[source.Id];
            row.Direction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DirectionId", index20);
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlanksDefault"))
        {
            var row = index5[source.Id];
            row.BlankOrdering = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BlankOrderingId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlanksFirst"))
        {
            var row = index6[source.Id];
            row.BlankOrdering = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BlankOrderingId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BlanksLast"))
        {
            var row = index7[source.Id];
            row.BlankOrdering = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BlankOrderingId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnAxis"))
        {
            var row = index8[source.Id];
            row.VisualAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "VisualAxisId", index66);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnDefinition"))
        {
            var row = index9[source.Id];
            row.Definition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionId", index13);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index32);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Concatenation"))
        {
            var row = index10[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Conjunction"))
        {
            var row = index11[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DateTimeLiteral"))
        {
            var row = index12[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Definition"))
        {
            var row = index13[source.Id];
            row.PreviousDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousDefinitionId", index13);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index47);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DescendingOrder"))
        {
            var row = index14[source.Id];
            row.SortKey = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortKeyId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Disjunction"))
        {
            var row = index15[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Division"))
        {
            var row = index16[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Equality"))
        {
            var row = index17[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Evaluation"))
        {
            var row = index18[source.Id];
            row.OrderBy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "OrderById", index44);
            row.PreviousEvaluation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousEvaluationId", index18);
            row.Query = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryId", index47);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Exponentiation"))
        {
            var row = index19[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionParameter"))
        {
            var row = index21[source.Id];
            row.FunctionParameter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionParameterId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionRoot"))
        {
            var row = index22[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FalseLiteral"))
        {
            var row = index23[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FieldReference"))
        {
            var row = index24[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Qualifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "QualifierId", index32);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = index25[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.FunctionName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionNameId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionDefinition"))
        {
            var row = index26[source.Id];
            row.Body = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BodyId", index20);
            row.Definition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionId", index13);
            row.FunctionName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionNameId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionName"))
        {
            var row = index27[source.Id];
            row.Qualifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "QualifierId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionParameter"))
        {
            var row = index28[source.Id];
            row.DefaultValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DefaultValueId", index20);
            row.FunctionDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionDefinitionId", index26);
            row.PreviousParameter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousParameterId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterOrEqual"))
        {
            var row = index29[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GreaterThan"))
        {
            var row = index30[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupColumn"))
        {
            var row = index31[source.Id];
            row.Column = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnId", index20);
            row.PreviousColumn = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousColumnId", index31);
            row.VisualGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "VisualGroupId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Inequality"))
        {
            var row = index33[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessOrEqual"))
        {
            var row = index34[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LessThan"))
        {
            var row = index35[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LevelReference"))
        {
            var row = index36[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Field = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FieldId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LogicalNot"))
        {
            var row = index37[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index61);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureDefinition"))
        {
            var row = index38[source.Id];
            row.Definition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionId", index13);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index32);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Membership"))
        {
            var row = index39[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Multiplication"))
        {
            var row = index40[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NameReference"))
        {
            var row = index41[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index32);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Negative"))
        {
            var row = index42[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index61);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumberLiteral"))
        {
            var row = index43[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterReference"))
        {
            var row = index45[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Positive"))
        {
            var row = index46[source.Id];
            row.UnaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "UnaryOperationId", index61);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuotedIdentifier"))
        {
            var row = index48[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index32);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowAxis"))
        {
            var row = index49[source.Id];
            row.VisualAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "VisualAxisId", index66);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowConstructor"))
        {
            var row = index50[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowElement"))
        {
            var row = index51[source.Id];
            row.PreviousElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousElementId", index51);
            row.RowConstructor = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowConstructorId", index50);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SortKey"))
        {
            var row = index52[source.Id];
            row.OrderBy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderById", index44);
            row.PreviousKey = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousKeyId", index52);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StartValue"))
        {
            var row = index53[source.Id];
            row.Evaluation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "EvaluationId", index18);
            row.PreviousValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousValueId", index53);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StrictEquality"))
        {
            var row = index54[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subtraction"))
        {
            var row = index55[source.Id];
            row.BinaryOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryOperationId", index3);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableConstructor"))
        {
            var row = index56[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableDefinition"))
        {
            var row = index57[source.Id];
            row.Definition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionId", index13);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index32);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
            row.VisualShape = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "VisualShapeId", index68);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableElement"))
        {
            var row = index58[source.Id];
            row.PreviousElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousElementId", index58);
            row.TableConstructor = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableConstructorId", index56);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TextLiteral"))
        {
            var row = index59[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TrueLiteral"))
        {
            var row = index60[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnaryOperation"))
        {
            var row = index61[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Operand = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OperandId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueParameter"))
        {
            var row = index62[source.Id];
            row.FunctionParameter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionParameterId", index28);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VariableBinding"))
        {
            var row = index63[source.Id];
            row.PreviousBinding = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousBindingId", index63);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
            row.VariableScope = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "VariableScopeId", index65);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VariableDefinition"))
        {
            var row = index64[source.Id];
            row.Definition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DefinitionId", index13);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VariableScope"))
        {
            var row = index65[source.Id];
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionId", index20);
            row.Result = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ResultId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VisualAxis"))
        {
            var row = index66[source.Id];
            row.OrderBy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderById", index44);
            row.PreviousAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousAxisId", index66);
            row.VisualShape = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "VisualShapeId", index68);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "VisualGroup"))
        {
            var row = index67[source.Id];
            row.PreviousGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousGroupId", index67);
            row.Total = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TotalId", index20);
            row.VisualAxis = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "VisualAxisId", index66);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaAnalyticsDax.MetaAnalyticsDaxModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaAnalyticsDax"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AdditionList, row => row.Id, "Addition");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ArgumentList, row => row.Id, "Argument");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AscendingOrderList, row => row.Id, "AscendingOrder");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryOperationList, row => row.Id, "BinaryOperation");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BlankOrderingList, row => row.Id, "BlankOrdering");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BlanksDefaultList, row => row.Id, "BlanksDefault");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BlanksFirstList, row => row.Id, "BlanksFirst");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BlanksLastList, row => row.Id, "BlanksLast");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnAxisList, row => row.Id, "ColumnAxis");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnDefinitionList, row => row.Id, "ColumnDefinition");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConcatenationList, row => row.Id, "Concatenation");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConjunctionList, row => row.Id, "Conjunction");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DateTimeLiteralList, row => row.Id, "DateTimeLiteral");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DefinitionList, row => row.Id, "Definition");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DescendingOrderList, row => row.Id, "DescendingOrder");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DisjunctionList, row => row.Id, "Disjunction");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DivisionList, row => row.Id, "Division");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.EqualityList, row => row.Id, "Equality");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.EvaluationList, row => row.Id, "Evaluation");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExponentiationList, row => row.Id, "Exponentiation");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionList, row => row.Id, "Expression");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionParameterList, row => row.Id, "ExpressionParameter");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionRootList, row => row.Id, "ExpressionRoot");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FalseLiteralList, row => row.Id, "FalseLiteral");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FieldReferenceList, row => row.Id, "FieldReference");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallList, row => row.Id, "FunctionCall");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionDefinitionList, row => row.Id, "FunctionDefinition");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionNameList, row => row.Id, "FunctionName");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionParameterList, row => row.Id, "FunctionParameter");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GreaterOrEqualList, row => row.Id, "GreaterOrEqual");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GreaterThanList, row => row.Id, "GreaterThan");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupColumnList, row => row.Id, "GroupColumn");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierList, row => row.Id, "Identifier");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InequalityList, row => row.Id, "Inequality");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LessOrEqualList, row => row.Id, "LessOrEqual");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LessThanList, row => row.Id, "LessThan");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LevelReferenceList, row => row.Id, "LevelReference");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LogicalNotList, row => row.Id, "LogicalNot");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureDefinitionList, row => row.Id, "MeasureDefinition");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MembershipList, row => row.Id, "Membership");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiplicationList, row => row.Id, "Multiplication");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NameReferenceList, row => row.Id, "NameReference");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NegativeList, row => row.Id, "Negative");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumberLiteralList, row => row.Id, "NumberLiteral");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OrderByList, row => row.Id, "OrderBy");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParameterReferenceList, row => row.Id, "ParameterReference");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PositiveList, row => row.Id, "Positive");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryList, row => row.Id, "Query");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuotedIdentifierList, row => row.Id, "QuotedIdentifier");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowAxisList, row => row.Id, "RowAxis");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowConstructorList, row => row.Id, "RowConstructor");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowElementList, row => row.Id, "RowElement");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SortKeyList, row => row.Id, "SortKey");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StartValueList, row => row.Id, "StartValue");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StrictEqualityList, row => row.Id, "StrictEquality");
        var index55 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubtractionList, row => row.Id, "Subtraction");
        var index56 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableConstructorList, row => row.Id, "TableConstructor");
        var index57 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableDefinitionList, row => row.Id, "TableDefinition");
        var index58 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableElementList, row => row.Id, "TableElement");
        var index59 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TextLiteralList, row => row.Id, "TextLiteral");
        var index60 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TrueLiteralList, row => row.Id, "TrueLiteral");
        var index61 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnaryOperationList, row => row.Id, "UnaryOperation");
        var index62 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueParameterList, row => row.Id, "ValueParameter");
        var index63 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.VariableBindingList, row => row.Id, "VariableBinding");
        var index64 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.VariableDefinitionList, row => row.Id, "VariableDefinition");
        var index65 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.VariableScopeList, row => row.Id, "VariableScope");
        var index66 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.VisualAxisList, row => row.Id, "VisualAxis");
        var index67 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.VisualGroupList, row => row.Id, "VisualGroup");
        var index68 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.VisualShapeList, row => row.Id, "VisualShape");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Addition.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Addition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index25, "Argument.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.PreviousArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousArgument, row.PreviousArgument.Id, index1, "Argument.PreviousArgument");
                target.RelationshipIds.Add("PreviousArgumentId", row.PreviousArgument.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "Argument.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("Argument").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SortKey is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortKey, row.SortKey.Id, index52, "AscendingOrder.SortKey");
                target.RelationshipIds.Add("SortKeyId", row.SortKey.Id);
            }

            instance.GetOrCreateEntityRecords("AscendingOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Direction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Direction, row.Direction.Id, index20, "BlankOrdering.Direction");
                target.RelationshipIds.Add("DirectionId", row.Direction.Id);
            }

            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "BlankOrdering.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("BlankOrdering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BlankOrdering is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BlankOrdering, row.BlankOrdering.Id, index4, "BlanksDefault.BlankOrdering");
                target.RelationshipIds.Add("BlankOrderingId", row.BlankOrdering.Id);
            }

            instance.GetOrCreateEntityRecords("BlanksDefault").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BlankOrdering is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BlankOrdering, row.BlankOrdering.Id, index4, "BlanksFirst.BlankOrdering");
                target.RelationshipIds.Add("BlankOrderingId", row.BlankOrdering.Id);
            }

            instance.GetOrCreateEntityRecords("BlanksFirst").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BlankOrdering is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BlankOrdering, row.BlankOrdering.Id, index4, "BlanksLast.BlankOrdering");
                target.RelationshipIds.Add("BlankOrderingId", row.BlankOrdering.Id);
            }

            instance.GetOrCreateEntityRecords("BlanksLast").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.VisualAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VisualAxis, row.VisualAxis.Id, index66, "ColumnAxis.VisualAxis");
                target.RelationshipIds.Add("VisualAxisId", row.VisualAxis.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Definition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Definition, row.Definition.Id, index13, "ColumnDefinition.Definition");
                target.RelationshipIds.Add("DefinitionId", row.Definition.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index32, "ColumnDefinition.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "ColumnDefinition.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Concatenation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Concatenation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Conjunction.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Conjunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "DateTimeLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("DateTimeLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousDefinition, row.PreviousDefinition.Id, index13, "Definition.PreviousDefinition");
                target.RelationshipIds.Add("PreviousDefinitionId", row.PreviousDefinition.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index47, "Definition.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            instance.GetOrCreateEntityRecords("Definition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SortKey is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortKey, row.SortKey.Id, index52, "DescendingOrder.SortKey");
                target.RelationshipIds.Add("SortKeyId", row.SortKey.Id);
            }

            instance.GetOrCreateEntityRecords("DescendingOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Disjunction.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Disjunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Division.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Division").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Equality.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Equality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderBy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderBy, row.OrderBy.Id, index44, "Evaluation.OrderBy");
                target.RelationshipIds.Add("OrderById", row.OrderBy.Id);
            }

            if (row.PreviousEvaluation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousEvaluation, row.PreviousEvaluation.Id, index18, "Evaluation.PreviousEvaluation");
                target.RelationshipIds.Add("PreviousEvaluationId", row.PreviousEvaluation.Id);
            }

            if (row.Query is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Query, row.Query.Id, index47, "Evaluation.Query");
                target.RelationshipIds.Add("QueryId", row.Query.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index20, "Evaluation.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Evaluation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Exponentiation.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Exponentiation").Add(target);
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
            if (row.FunctionParameter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionParameter, row.FunctionParameter.Id, index28, "ExpressionParameter.FunctionParameter");
                target.RelationshipIds.Add("FunctionParameterId", row.FunctionParameter.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionParameter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "ExpressionRoot.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionRoot").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "FieldReference.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Qualifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Qualifier, row.Qualifier.Id, index32, "FieldReference.Qualifier");
                target.RelationshipIds.Add("QualifierId", row.Qualifier.Id);
            }

            instance.GetOrCreateEntityRecords("FieldReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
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

            if (row.FunctionName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionName, row.FunctionName.Id, index27, "FunctionCall.FunctionName");
                target.RelationshipIds.Add("FunctionNameId", row.FunctionName.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Body is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Body, row.Body.Id, index20, "FunctionDefinition.Body");
                target.RelationshipIds.Add("BodyId", row.Body.Id);
            }

            if (row.Definition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Definition, row.Definition.Id, index13, "FunctionDefinition.Definition");
                target.RelationshipIds.Add("DefinitionId", row.Definition.Id);
            }

            if (row.FunctionName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionName, row.FunctionName.Id, index27, "FunctionDefinition.FunctionName");
                target.RelationshipIds.Add("FunctionNameId", row.FunctionName.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Qualifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Qualifier, row.Qualifier.Id, index27, "FunctionName.Qualifier");
                target.RelationshipIds.Add("QualifierId", row.Qualifier.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionName").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.ScalarTypeName is not null)
                target.Values.Add("ScalarTypeName", row.ScalarTypeName);
            if (row.TypeName is not null)
                target.Values.Add("TypeName", row.TypeName);
            if (row.DefaultValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DefaultValue, row.DefaultValue.Id, index20, "FunctionParameter.DefaultValue");
                target.RelationshipIds.Add("DefaultValueId", row.DefaultValue.Id);
            }

            if (row.FunctionDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionDefinition, row.FunctionDefinition.Id, index26, "FunctionParameter.FunctionDefinition");
                target.RelationshipIds.Add("FunctionDefinitionId", row.FunctionDefinition.Id);
            }

            if (row.PreviousParameter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousParameter, row.PreviousParameter.Id, index28, "FunctionParameter.PreviousParameter");
                target.RelationshipIds.Add("PreviousParameterId", row.PreviousParameter.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionParameter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "GreaterOrEqual.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("GreaterOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "GreaterThan.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("GreaterThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Column is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Column, row.Column.Id, index20, "GroupColumn.Column");
                target.RelationshipIds.Add("ColumnId", row.Column.Id);
            }

            if (row.PreviousColumn is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousColumn, row.PreviousColumn.Id, index31, "GroupColumn.PreviousColumn");
                target.RelationshipIds.Add("PreviousColumnId", row.PreviousColumn.Id);
            }

            if (row.VisualGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VisualGroup, row.VisualGroup.Id, index67, "GroupColumn.VisualGroup");
                target.RelationshipIds.Add("VisualGroupId", row.VisualGroup.Id);
            }

            instance.GetOrCreateEntityRecords("GroupColumn").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("Identifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Inequality.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Inequality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "LessOrEqual.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("LessOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "LessThan.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("LessThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "LevelReference.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Field is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Field, row.Field.Id, index20, "LevelReference.Field");
                target.RelationshipIds.Add("FieldId", row.Field.Id);
            }

            instance.GetOrCreateEntityRecords("LevelReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index61, "LogicalNot.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("LogicalNot").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Definition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Definition, row.Definition.Id, index13, "MeasureDefinition.Definition");
                target.RelationshipIds.Add("DefinitionId", row.Definition.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index32, "MeasureDefinition.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "MeasureDefinition.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Membership.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Membership").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Multiplication.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Multiplication").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index32, "NameReference.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("NameReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index61, "Negative.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Negative").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "NumberLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("NumberLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OrderBy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "ParameterReference.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("ParameterReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.UnaryOperation, row.UnaryOperation.Id, index61, "Positive.UnaryOperation");
                target.RelationshipIds.Add("UnaryOperationId", row.UnaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Positive").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("Query").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index32, "QuotedIdentifier.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("QuotedIdentifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.VisualAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VisualAxis, row.VisualAxis.Id, index66, "RowAxis.VisualAxis");
                target.RelationshipIds.Add("VisualAxisId", row.VisualAxis.Id);
            }

            instance.GetOrCreateEntityRecords("RowAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "RowConstructor.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("RowConstructor").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousElement, row.PreviousElement.Id, index51, "RowElement.PreviousElement");
                target.RelationshipIds.Add("PreviousElementId", row.PreviousElement.Id);
            }

            if (row.RowConstructor is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowConstructor, row.RowConstructor.Id, index50, "RowElement.RowConstructor");
                target.RelationshipIds.Add("RowConstructorId", row.RowConstructor.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "RowElement.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("RowElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderBy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderBy, row.OrderBy.Id, index44, "SortKey.OrderBy");
                target.RelationshipIds.Add("OrderById", row.OrderBy.Id);
            }

            if (row.PreviousKey is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousKey, row.PreviousKey.Id, index52, "SortKey.PreviousKey");
                target.RelationshipIds.Add("PreviousKeyId", row.PreviousKey.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "SortKey.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("SortKey").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Evaluation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Evaluation, row.Evaluation.Id, index18, "StartValue.Evaluation");
                target.RelationshipIds.Add("EvaluationId", row.Evaluation.Id);
            }

            if (row.PreviousValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousValue, row.PreviousValue.Id, index53, "StartValue.PreviousValue");
                target.RelationshipIds.Add("PreviousValueId", row.PreviousValue.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "StartValue.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("StartValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "StrictEquality.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("StrictEquality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index55))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryOperation, row.BinaryOperation.Id, index3, "Subtraction.BinaryOperation");
                target.RelationshipIds.Add("BinaryOperationId", row.BinaryOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Subtraction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index56))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "TableConstructor.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("TableConstructor").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index57))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Definition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Definition, row.Definition.Id, index13, "TableDefinition.Definition");
                target.RelationshipIds.Add("DefinitionId", row.Definition.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index32, "TableDefinition.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "TableDefinition.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            if (row.VisualShape is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VisualShape, row.VisualShape.Id, index68, "TableDefinition.VisualShape");
                target.RelationshipIds.Add("VisualShapeId", row.VisualShape.Id);
            }

            instance.GetOrCreateEntityRecords("TableDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index58))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousElement, row.PreviousElement.Id, index58, "TableElement.PreviousElement");
                target.RelationshipIds.Add("PreviousElementId", row.PreviousElement.Id);
            }

            if (row.TableConstructor is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableConstructor, row.TableConstructor.Id, index56, "TableElement.TableConstructor");
                target.RelationshipIds.Add("TableConstructorId", row.TableConstructor.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "TableElement.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("TableElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index59))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "TextLiteral.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            instance.GetOrCreateEntityRecords("TextLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index60))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index61))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index62))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionParameter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionParameter, row.FunctionParameter.Id, index28, "ValueParameter.FunctionParameter");
                target.RelationshipIds.Add("FunctionParameterId", row.FunctionParameter.Id);
            }

            instance.GetOrCreateEntityRecords("ValueParameter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index63))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.PreviousBinding is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousBinding, row.PreviousBinding.Id, index63, "VariableBinding.PreviousBinding");
                target.RelationshipIds.Add("PreviousBindingId", row.PreviousBinding.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "VariableBinding.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            if (row.VariableScope is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VariableScope, row.VariableScope.Id, index65, "VariableBinding.VariableScope");
                target.RelationshipIds.Add("VariableScopeId", row.VariableScope.Id);
            }

            instance.GetOrCreateEntityRecords("VariableBinding").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index64))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Definition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Definition, row.Definition.Id, index13, "VariableDefinition.Definition");
                target.RelationshipIds.Add("DefinitionId", row.Definition.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index20, "VariableDefinition.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("VariableDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index65))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Expression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Expression, row.Expression.Id, index20, "VariableScope.Expression");
                target.RelationshipIds.Add("ExpressionId", row.Expression.Id);
            }

            if (row.Result is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Result, row.Result.Id, index20, "VariableScope.Result");
                target.RelationshipIds.Add("ResultId", row.Result.Id);
            }

            instance.GetOrCreateEntityRecords("VariableScope").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index66))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderBy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderBy, row.OrderBy.Id, index44, "VisualAxis.OrderBy");
                target.RelationshipIds.Add("OrderById", row.OrderBy.Id);
            }

            if (row.PreviousAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousAxis, row.PreviousAxis.Id, index66, "VisualAxis.PreviousAxis");
                target.RelationshipIds.Add("PreviousAxisId", row.PreviousAxis.Id);
            }

            if (row.VisualShape is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VisualShape, row.VisualShape.Id, index68, "VisualAxis.VisualShape");
                target.RelationshipIds.Add("VisualShapeId", row.VisualShape.Id);
            }

            instance.GetOrCreateEntityRecords("VisualAxis").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index67))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PreviousGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousGroup, row.PreviousGroup.Id, index67, "VisualGroup.PreviousGroup");
                target.RelationshipIds.Add("PreviousGroupId", row.PreviousGroup.Id);
            }

            if (row.Total is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Total, row.Total.Id, index20, "VisualGroup.Total");
                target.RelationshipIds.Add("TotalId", row.Total.Id);
            }

            if (row.VisualAxis is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.VisualAxis, row.VisualAxis.Id, index66, "VisualGroup.VisualAxis");
                target.RelationshipIds.Add("VisualAxisId", row.VisualAxis.Id);
            }

            instance.GetOrCreateEntityRecords("VisualGroup").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index68))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DensifyName is not null)
                target.Values.Add("DensifyName", row.DensifyName);
            instance.GetOrCreateEntityRecords("VisualShape").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}