// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaAnalytics;
public sealed class MetaAnalyticsWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaAnalytics.MetaAnalyticsModel>
{
    public global::MetaAnalytics.MetaAnalyticsModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaAnalytics", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaAnalytics' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaAnalytics.MetaAnalyticsModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Addition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Addition"))
        {
            var row = new global::MetaAnalytics.Addition
            {
                Id = source.Id
            };
            typed.AdditionList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AdministerModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AdministerModel"))
        {
            var row = new global::MetaAnalytics.AdministerModel
            {
                Id = source.Id
            };
            typed.AdministerModelList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AggregateFunction"))
        {
            var row = new global::MetaAnalytics.AggregateFunction
            {
                Id = source.Id
            };
            typed.AggregateFunctionList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AllClauses>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AllClauses"))
        {
            var row = new global::MetaAnalytics.AllClauses
            {
                Id = source.Id
            };
            typed.AllClausesList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AllowCubeRead>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AllowCubeRead"))
        {
            var row = new global::MetaAnalytics.AllowCubeRead
            {
                Id = source.Id
            };
            typed.AllowCubeReadList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisApplication>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisApplication"))
        {
            var row = new global::MetaAnalytics.AnalysisApplication
            {
                Id = source.Id
            };
            typed.AnalysisApplicationList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisArgument>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisArgument"))
        {
            var row = new global::MetaAnalytics.AnalysisArgument
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Name");
            typed.AnalysisArgumentList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisAssignment>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisAssignment"))
        {
            var row = new global::MetaAnalytics.AnalysisAssignment
            {
                Id = source.Id
            };
            typed.AnalysisAssignmentList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisCalendar>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisCalendar"))
        {
            var row = new global::MetaAnalytics.AnalysisCalendar
            {
                Id = source.Id
            };
            typed.AnalysisCalendarList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisColumn>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisColumn"))
        {
            var row = new global::MetaAnalytics.AnalysisColumn
            {
                Id = source.Id
            };
            typed.AnalysisColumnList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisDefinition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisDefinition"))
        {
            var row = new global::MetaAnalytics.AnalysisDefinition
            {
                Id = source.Id
            };
            typed.AnalysisDefinitionList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisDetail>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisDetail"))
        {
            var row = new global::MetaAnalytics.AnalysisDetail
            {
                Id = source.Id
            };
            typed.AnalysisDetailList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisExpression"))
        {
            var row = new global::MetaAnalytics.AnalysisExpression
            {
                Id = source.Id
            };
            typed.AnalysisExpressionList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisField>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisField"))
        {
            var row = new global::MetaAnalytics.AnalysisField
            {
                Id = source.Id
            };
            typed.AnalysisFieldList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisIndependentRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisIndependentRole"))
        {
            var row = new global::MetaAnalytics.AnalysisIndependentRole
            {
                Id = source.Id
            };
            typed.AnalysisIndependentRoleList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisInput>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisInput"))
        {
            var row = new global::MetaAnalytics.AnalysisInput
            {
                Id = source.Id
            };
            typed.AnalysisInputList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisIntrinsic>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisIntrinsic"))
        {
            var row = new global::MetaAnalytics.AnalysisIntrinsic
            {
                Id = source.Id
            };
            typed.AnalysisIntrinsicList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisMeasure"))
        {
            var row = new global::MetaAnalytics.AnalysisMeasure
            {
                Id = source.Id
            };
            typed.AnalysisMeasureList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisNumber>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisNumber"))
        {
            var row = new global::MetaAnalytics.AnalysisNumber
            {
                Id = source.Id
            };
            row.DecimalValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DecimalValue");
            typed.AnalysisNumberList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisOrdering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisOrdering"))
        {
            var row = new global::MetaAnalytics.AnalysisOrdering
            {
                Id = source.Id
            };
            typed.AnalysisOrderingList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisParameter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisParameter"))
        {
            var row = new global::MetaAnalytics.AnalysisParameter
            {
                Id = source.Id
            };
            typed.AnalysisParameterList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisParameterBinding>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisParameterBinding"))
        {
            var row = new global::MetaAnalytics.AnalysisParameterBinding
            {
                Id = source.Id
            };
            typed.AnalysisParameterBindingList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisPopulation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisPopulation"))
        {
            var row = new global::MetaAnalytics.AnalysisPopulation
            {
                Id = source.Id
            };
            typed.AnalysisPopulationList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisProgram>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisProgram"))
        {
            var row = new global::MetaAnalytics.AnalysisProgram
            {
                Id = source.Id
            };
            typed.AnalysisProgramList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisProperty>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisProperty"))
        {
            var row = new global::MetaAnalytics.AnalysisProperty
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.AnalysisPropertyList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisPublication>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisPublication"))
        {
            var row = new global::MetaAnalytics.AnalysisPublication
            {
                Id = source.Id
            };
            typed.AnalysisPublicationList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisReference"))
        {
            var row = new global::MetaAnalytics.AnalysisReference
            {
                Id = source.Id
            };
            typed.AnalysisReferenceList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisReport>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisReport"))
        {
            var row = new global::MetaAnalytics.AnalysisReport
            {
                Id = source.Id
            };
            typed.AnalysisReportList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRole"))
        {
            var row = new global::MetaAnalytics.AnalysisRole
            {
                Id = source.Id
            };
            typed.AnalysisRoleList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisRoleDomain>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRoleDomain"))
        {
            var row = new global::MetaAnalytics.AnalysisRoleDomain
            {
                Id = source.Id
            };
            typed.AnalysisRoleDomainList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisRoleMap>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRoleMap"))
        {
            var row = new global::MetaAnalytics.AnalysisRoleMap
            {
                Id = source.Id
            };
            typed.AnalysisRoleMapList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisRoleRoute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRoleRoute"))
        {
            var row = new global::MetaAnalytics.AnalysisRoleRoute
            {
                Id = source.Id
            };
            typed.AnalysisRoleRouteList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisScenario>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisScenario"))
        {
            var row = new global::MetaAnalytics.AnalysisScenario
            {
                Id = source.Id
            };
            typed.AnalysisScenarioList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisSelection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSelection"))
        {
            var row = new global::MetaAnalytics.AnalysisSelection
            {
                Id = source.Id
            };
            typed.AnalysisSelectionList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisSequence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSequence"))
        {
            var row = new global::MetaAnalytics.AnalysisSequence
            {
                Id = source.Id
            };
            typed.AnalysisSequenceList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSource"))
        {
            var row = new global::MetaAnalytics.AnalysisSource
            {
                Id = source.Id
            };
            typed.AnalysisSourceList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisStatement"))
        {
            var row = new global::MetaAnalytics.AnalysisStatement
            {
                Id = source.Id
            };
            typed.AnalysisStatementList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisStrictReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisStrictReference"))
        {
            var row = new global::MetaAnalytics.AnalysisStrictReference
            {
                Id = source.Id
            };
            typed.AnalysisStrictReferenceList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisSymbol>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSymbol"))
        {
            var row = new global::MetaAnalytics.AnalysisSymbol
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.AnalysisSymbolList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisText>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisText"))
        {
            var row = new global::MetaAnalytics.AnalysisText
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Value");
            typed.AnalysisTextList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisType"))
        {
            var row = new global::MetaAnalytics.AnalysisType
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.AnalysisTypeList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisUnknownIntegerKey>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisUnknownIntegerKey"))
        {
            var row = new global::MetaAnalytics.AnalysisUnknownIntegerKey
            {
                Id = source.Id
            };
            row.KeyValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "KeyValue");
            typed.AnalysisUnknownIntegerKeyList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisUnknownTextKey>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisUnknownTextKey"))
        {
            var row = new global::MetaAnalytics.AnalysisUnknownTextKey
            {
                Id = source.Id
            };
            row.KeyValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "KeyValue");
            typed.AnalysisUnknownTextKeyList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisUnresolvedRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisUnresolvedRole"))
        {
            var row = new global::MetaAnalytics.AnalysisUnresolvedRole
            {
                Id = source.Id
            };
            typed.AnalysisUnresolvedRoleList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalysisVariable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisVariable"))
        {
            var row = new global::MetaAnalytics.AnalysisVariable
            {
                Id = source.Id
            };
            typed.AnalysisVariableList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalyticsModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalyticsModel"))
        {
            var row = new global::MetaAnalytics.AnalyticsModel
            {
                Id = source.Id
            };
            row.DefaultCulture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DefaultCulture");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.AnalyticsModelList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnyClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnyClause"))
        {
            var row = new global::MetaAnalytics.AnyClause
            {
                Id = source.Id
            };
            typed.AnyClauseList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ArithmeticOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ArithmeticOperation"))
        {
            var row = new global::MetaAnalytics.ArithmeticOperation
            {
                Id = source.Id
            };
            typed.ArithmeticOperationList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Attribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Attribute"))
        {
            var row = new global::MetaAnalytics.Attribute
            {
                Id = source.Id
            };
            row.DataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DataTypeId");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.FormatString = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FormatString");
            row.IsHidden = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsHidden");
            row.IsKey = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsKey");
            row.IsNullable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsNullable");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            row.SourceName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceName");
            typed.AttributeList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeKind"))
        {
            var row = new global::MetaAnalytics.AttributeKind
            {
                Id = source.Id
            };
            typed.AttributeKindList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributePermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributePermission"))
        {
            var row = new global::MetaAnalytics.AttributePermission
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributePermissionList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationship"))
        {
            var row = new global::MetaAnalytics.AttributeRelationship
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributeRelationshipList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeRelationshipType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationshipType"))
        {
            var row = new global::MetaAnalytics.AttributeRelationshipType
            {
                Id = source.Id
            };
            typed.AttributeRelationshipTypeList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeSummarization>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeSummarization"))
        {
            var row = new global::MetaAnalytics.AttributeSummarization
            {
                Id = source.Id
            };
            typed.AttributeSummarizationList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeTranslation"))
        {
            var row = new global::MetaAnalytics.AttributeTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributeTranslationList.Add(row);
            index54.Add(source.Id, row);
        }

        var index55 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AutomaticCrossFiltering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AutomaticCrossFiltering"))
        {
            var row = new global::MetaAnalytics.AutomaticCrossFiltering
            {
                Id = source.Id
            };
            typed.AutomaticCrossFilteringList.Add(row);
            index55.Add(source.Id, row);
        }

        var index56 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AverageAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAggregateFunction"))
        {
            var row = new global::MetaAnalytics.AverageAggregateFunction
            {
                Id = source.Id
            };
            typed.AverageAggregateFunctionList.Add(row);
            index56.Add(source.Id, row);
        }

        var index57 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AverageAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAttributeValues"))
        {
            var row = new global::MetaAnalytics.AverageAttributeValues
            {
                Id = source.Id
            };
            typed.AverageAttributeValuesList.Add(row);
            index57.Add(source.Id, row);
        }

        var index58 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.BidirectionalCrossFiltering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BidirectionalCrossFiltering"))
        {
            var row = new global::MetaAnalytics.BidirectionalCrossFiltering
            {
                Id = source.Id
            };
            typed.BidirectionalCrossFilteringList.Add(row);
            index58.Add(source.Id, row);
        }

        var index59 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarDaySelection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarDaySelection"))
        {
            var row = new global::MetaAnalytics.CalendarDaySelection
            {
                Id = source.Id
            };
            typed.CalendarDaySelectionList.Add(row);
            index59.Add(source.Id, row);
        }

        var index60 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarMeasure"))
        {
            var row = new global::MetaAnalytics.CalendarMeasure
            {
                Id = source.Id
            };
            typed.CalendarMeasureList.Add(row);
            index60.Add(source.Id, row);
        }

        var index61 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarPeriod>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarPeriod"))
        {
            var row = new global::MetaAnalytics.CalendarPeriod
            {
                Id = source.Id
            };
            row.Offset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Offset");
            typed.CalendarPeriodList.Add(row);
            index61.Add(source.Id, row);
        }

        var index62 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarResult>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarResult"))
        {
            var row = new global::MetaAnalytics.CalendarResult
            {
                Id = source.Id
            };
            typed.CalendarResultList.Add(row);
            index62.Add(source.Id, row);
        }

        var index63 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarToDate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarToDate"))
        {
            var row = new global::MetaAnalytics.CalendarToDate
            {
                Id = source.Id
            };
            typed.CalendarToDateList.Add(row);
            index63.Add(source.Id, row);
        }

        var index64 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarTotal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTotal"))
        {
            var row = new global::MetaAnalytics.CalendarTotal
            {
                Id = source.Id
            };
            typed.CalendarTotalList.Add(row);
            index64.Add(source.Id, row);
        }

        var index65 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarTrailingWindow>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTrailingWindow"))
        {
            var row = new global::MetaAnalytics.CalendarTrailingWindow
            {
                Id = source.Id
            };
            row.DayCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DayCount");
            typed.CalendarTrailingWindowList.Add(row);
            index65.Add(source.Id, row);
        }

        var index66 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarWindow>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarWindow"))
        {
            var row = new global::MetaAnalytics.CalendarWindow
            {
                Id = source.Id
            };
            typed.CalendarWindowList.Add(row);
            index66.Add(source.Id, row);
        }

        var index67 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ComparisonOperator>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ComparisonOperator"))
        {
            var row = new global::MetaAnalytics.ComparisonOperator
            {
                Id = source.Id
            };
            typed.ComparisonOperatorList.Add(row);
            index67.Add(source.Id, row);
        }

        var index68 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ConditionalMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionalMeasure"))
        {
            var row = new global::MetaAnalytics.ConditionalMeasure
            {
                Id = source.Id
            };
            typed.ConditionalMeasureList.Add(row);
            index68.Add(source.Id, row);
        }

        var index69 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ConditionCombination>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionCombination"))
        {
            var row = new global::MetaAnalytics.ConditionCombination
            {
                Id = source.Id
            };
            typed.ConditionCombinationList.Add(row);
            index69.Add(source.Id, row);
        }

        var index70 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CorrespondingCalendarDay>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorrespondingCalendarDay"))
        {
            var row = new global::MetaAnalytics.CorrespondingCalendarDay
            {
                Id = source.Id
            };
            typed.CorrespondingCalendarDayList.Add(row);
            index70.Add(source.Id, row);
        }

        var index71 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CountAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAggregateFunction"))
        {
            var row = new global::MetaAnalytics.CountAggregateFunction
            {
                Id = source.Id
            };
            typed.CountAggregateFunctionList.Add(row);
            index71.Add(source.Id, row);
        }

        var index72 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CountAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAttributeValues"))
        {
            var row = new global::MetaAnalytics.CountAttributeValues
            {
                Id = source.Id
            };
            typed.CountAttributeValuesList.Add(row);
            index72.Add(source.Id, row);
        }

        var index73 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CountDistinctAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountDistinctAttributeValues"))
        {
            var row = new global::MetaAnalytics.CountDistinctAttributeValues
            {
                Id = source.Id
            };
            typed.CountDistinctAttributeValuesList.Add(row);
            index73.Add(source.Id, row);
        }

        var index74 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CrossFilterDirection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CrossFilterDirection"))
        {
            var row = new global::MetaAnalytics.CrossFilterDirection
            {
                Id = source.Id
            };
            typed.CrossFilterDirectionList.Add(row);
            index74.Add(source.Id, row);
        }

        var index75 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Culture>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Culture"))
        {
            var row = new global::MetaAnalytics.Culture
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.CultureList.Add(row);
            index75.Add(source.Id, row);
        }

        var index76 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataCategory>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataCategory"))
        {
            var row = new global::MetaAnalytics.DataCategory
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DataCategoryList.Add(row);
            index76.Add(source.Id, row);
        }

        var index77 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataMiningRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataMiningRelationship"))
        {
            var row = new global::MetaAnalytics.DataMiningRelationship
            {
                Id = source.Id
            };
            typed.DataMiningRelationshipList.Add(row);
            index77.Add(source.Id, row);
        }

        var index78 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataProvider>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataProvider"))
        {
            var row = new global::MetaAnalytics.DataProvider
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DataProviderList.Add(row);
            index78.Add(source.Id, row);
        }

        var index79 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataSource"))
        {
            var row = new global::MetaAnalytics.DataSource
            {
                Id = source.Id
            };
            row.ConnectionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ConnectionReference");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DataSourceList.Add(row);
            index79.Add(source.Id, row);
        }

        var index80 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataSourceKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataSourceKind"))
        {
            var row = new global::MetaAnalytics.DataSourceKind
            {
                Id = source.Id
            };
            typed.DataSourceKindList.Add(row);
            index80.Add(source.Id, row);
        }

        var index81 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DefaultAttributeSummary>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DefaultAttributeSummary"))
        {
            var row = new global::MetaAnalytics.DefaultAttributeSummary
            {
                Id = source.Id
            };
            typed.DefaultAttributeSummaryList.Add(row);
            index81.Add(source.Id, row);
        }

        var index82 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DenyMetadataAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyMetadataAccess"))
        {
            var row = new global::MetaAnalytics.DenyMetadataAccess
            {
                Id = source.Id
            };
            typed.DenyMetadataAccessList.Add(row);
            index82.Add(source.Id, row);
        }

        var index83 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DenyModelAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyModelAccess"))
        {
            var row = new global::MetaAnalytics.DenyModelAccess
            {
                Id = source.Id
            };
            typed.DenyModelAccessList.Add(row);
            index83.Add(source.Id, row);
        }

        var index84 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DescendingPopulationOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DescendingPopulationOrder"))
        {
            var row = new global::MetaAnalytics.DescendingPopulationOrder
            {
                Id = source.Id
            };
            typed.DescendingPopulationOrderList.Add(row);
            index84.Add(source.Id, row);
        }

        var index85 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DimensionTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionTable"))
        {
            var row = new global::MetaAnalytics.DimensionTable
            {
                Id = source.Id
            };
            typed.DimensionTableList.Add(row);
            index85.Add(source.Id, row);
        }

        var index86 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DistinctCountAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctCountAggregateFunction"))
        {
            var row = new global::MetaAnalytics.DistinctCountAggregateFunction
            {
                Id = source.Id
            };
            typed.DistinctCountAggregateFunctionList.Add(row);
            index86.Add(source.Id, row);
        }

        var index87 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DoNotSummarizeAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DoNotSummarizeAttribute"))
        {
            var row = new global::MetaAnalytics.DoNotSummarizeAttribute
            {
                Id = source.Id
            };
            typed.DoNotSummarizeAttributeList.Add(row);
            index87.Add(source.Id, row);
        }

        var index88 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ExplicitFilterPath>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExplicitFilterPath"))
        {
            var row = new global::MetaAnalytics.ExplicitFilterPath
            {
                Id = source.Id
            };
            typed.ExplicitFilterPathList.Add(row);
            index88.Add(source.Id, row);
        }

        var index89 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FactRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactRelationship"))
        {
            var row = new global::MetaAnalytics.FactRelationship
            {
                Id = source.Id
            };
            typed.FactRelationshipList.Add(row);
            index89.Add(source.Id, row);
        }

        var index90 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FactTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactTable"))
        {
            var row = new global::MetaAnalytics.FactTable
            {
                Id = source.Id
            };
            typed.FactTableList.Add(row);
            index90.Add(source.Id, row);
        }

        var index91 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FirstCalendarDay>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstCalendarDay"))
        {
            var row = new global::MetaAnalytics.FirstCalendarDay
            {
                Id = source.Id
            };
            typed.FirstCalendarDayList.Add(row);
            index91.Add(source.Id, row);
        }

        var index92 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FirstPresentCalendarObservation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstPresentCalendarObservation"))
        {
            var row = new global::MetaAnalytics.FirstPresentCalendarObservation
            {
                Id = source.Id
            };
            typed.FirstPresentCalendarObservationList.Add(row);
            index92.Add(source.Id, row);
        }

        var index93 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FlexibleAttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FlexibleAttributeRelationship"))
        {
            var row = new global::MetaAnalytics.FlexibleAttributeRelationship
            {
                Id = source.Id
            };
            typed.FlexibleAttributeRelationshipList.Add(row);
            index93.Add(source.Id, row);
        }

        var index94 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.GroupRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupRoleMember"))
        {
            var row = new global::MetaAnalytics.GroupRoleMember
            {
                Id = source.Id
            };
            typed.GroupRoleMemberList.Add(row);
            index94.Add(source.Id, row);
        }

        var index95 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Hierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Hierarchy"))
        {
            var row = new global::MetaAnalytics.Hierarchy
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DisplayFolder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayFolder");
            row.IsHidden = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsHidden");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.HierarchyList.Add(row);
            index95.Add(source.Id, row);
        }

        var index96 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.HierarchyKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyKind"))
        {
            var row = new global::MetaAnalytics.HierarchyKind
            {
                Id = source.Id
            };
            typed.HierarchyKindList.Add(row);
            index96.Add(source.Id, row);
        }

        var index97 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.HierarchyLevel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyLevel"))
        {
            var row = new global::MetaAnalytics.HierarchyLevel
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.HierarchyLevelList.Add(row);
            index97.Add(source.Id, row);
        }

        var index98 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.HierarchyTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyTranslation"))
        {
            var row = new global::MetaAnalytics.HierarchyTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.HierarchyTranslationList.Add(row);
            index98.Add(source.Id, row);
        }

        var index99 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.InheritMetadataAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InheritMetadataAccess"))
        {
            var row = new global::MetaAnalytics.InheritMetadataAccess
            {
                Id = source.Id
            };
            typed.InheritMetadataAccessList.Add(row);
            index99.Add(source.Id, row);
        }

        var index100 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.InputTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InputTable"))
        {
            var row = new global::MetaAnalytics.InputTable
            {
                Id = source.Id
            };
            typed.InputTableList.Add(row);
            index100.Add(source.Id, row);
        }

        var index101 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyAttribute"))
        {
            var row = new global::MetaAnalytics.KeyAttribute
            {
                Id = source.Id
            };
            typed.KeyAttributeList.Add(row);
            index101.Add(source.Id, row);
        }

        var index102 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasure"))
        {
            var row = new global::MetaAnalytics.KeyedMeasure
            {
                Id = source.Id
            };
            typed.KeyedMeasureList.Add(row);
            index102.Add(source.Id, row);
        }

        var index103 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasureAverage>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureAverage"))
        {
            var row = new global::MetaAnalytics.KeyedMeasureAverage
            {
                Id = source.Id
            };
            typed.KeyedMeasureAverageList.Add(row);
            index103.Add(source.Id, row);
        }

        var index104 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasureRank>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureRank"))
        {
            var row = new global::MetaAnalytics.KeyedMeasureRank
            {
                Id = source.Id
            };
            typed.KeyedMeasureRankList.Add(row);
            index104.Add(source.Id, row);
        }

        var index105 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasureSum>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureSum"))
        {
            var row = new global::MetaAnalytics.KeyedMeasureSum
            {
                Id = source.Id
            };
            typed.KeyedMeasureSumList.Add(row);
            index105.Add(source.Id, row);
        }

        var index106 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.LastCalendarDay>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastCalendarDay"))
        {
            var row = new global::MetaAnalytics.LastCalendarDay
            {
                Id = source.Id
            };
            typed.LastCalendarDayList.Add(row);
            index106.Add(source.Id, row);
        }

        var index107 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.LastPresentCalendarObservation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastPresentCalendarObservation"))
        {
            var row = new global::MetaAnalytics.LastPresentCalendarObservation
            {
                Id = source.Id
            };
            typed.LastPresentCalendarObservationList.Add(row);
            index107.Add(source.Id, row);
        }

        var index108 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ManyToManyCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyCardinality"))
        {
            var row = new global::MetaAnalytics.ManyToManyCardinality
            {
                Id = source.Id
            };
            typed.ManyToManyCardinalityList.Add(row);
            index108.Add(source.Id, row);
        }

        var index109 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ManyToManyRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyRelationship"))
        {
            var row = new global::MetaAnalytics.ManyToManyRelationship
            {
                Id = source.Id
            };
            typed.ManyToManyRelationshipList.Add(row);
            index109.Add(source.Id, row);
        }

        var index110 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ManyToOneCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToOneCardinality"))
        {
            var row = new global::MetaAnalytics.ManyToOneCardinality
            {
                Id = source.Id
            };
            typed.ManyToOneCardinalityList.Add(row);
            index110.Add(source.Id, row);
        }

        var index111 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MaximumAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAggregateFunction"))
        {
            var row = new global::MetaAnalytics.MaximumAggregateFunction
            {
                Id = source.Id
            };
            typed.MaximumAggregateFunctionList.Add(row);
            index111.Add(source.Id, row);
        }

        var index112 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MaximumAttributeValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAttributeValue"))
        {
            var row = new global::MetaAnalytics.MaximumAttributeValue
            {
                Id = source.Id
            };
            typed.MaximumAttributeValueList.Add(row);
            index112.Add(source.Id, row);
        }

        var index113 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Measure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = new global::MetaAnalytics.Measure
            {
                Id = source.Id
            };
            row.DataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DataTypeId");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DisplayFolder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayFolder");
            row.FormatString = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FormatString");
            row.IsHidden = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsHidden");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.MeasureList.Add(row);
            index113.Add(source.Id, row);
        }

        var index114 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureArithmetic>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureArithmetic"))
        {
            var row = new global::MetaAnalytics.MeasureArithmetic
            {
                Id = source.Id
            };
            typed.MeasureArithmeticList.Add(row);
            index114.Add(source.Id, row);
        }

        var index115 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureComparison>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureComparison"))
        {
            var row = new global::MetaAnalytics.MeasureComparison
            {
                Id = source.Id
            };
            typed.MeasureComparisonList.Add(row);
            index115.Add(source.Id, row);
        }

        var index116 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureCondition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureCondition"))
        {
            var row = new global::MetaAnalytics.MeasureCondition
            {
                Id = source.Id
            };
            typed.MeasureConditionList.Add(row);
            index116.Add(source.Id, row);
        }

        var index117 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureConditionComparison>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionComparison"))
        {
            var row = new global::MetaAnalytics.MeasureConditionComparison
            {
                Id = source.Id
            };
            row.Negated = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Negated");
            typed.MeasureConditionComparisonList.Add(row);
            index117.Add(source.Id, row);
        }

        var index118 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureConditionPresence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionPresence"))
        {
            var row = new global::MetaAnalytics.MeasureConditionPresence
            {
                Id = source.Id
            };
            typed.MeasureConditionPresenceList.Add(row);
            index118.Add(source.Id, row);
        }

        var index119 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureConstant>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConstant"))
        {
            var row = new global::MetaAnalytics.MeasureConstant
            {
                Id = source.Id
            };
            row.IntegerValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "IntegerValue");
            typed.MeasureConstantList.Add(row);
            index119.Add(source.Id, row);
        }

        var index120 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureTranslation"))
        {
            var row = new global::MetaAnalytics.MeasureTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.MeasureTranslationList.Add(row);
            index120.Add(source.Id, row);
        }

        var index121 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MetadataPermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MetadataPermission"))
        {
            var row = new global::MetaAnalytics.MetadataPermission
            {
                Id = source.Id
            };
            typed.MetadataPermissionList.Add(row);
            index121.Add(source.Id, row);
        }

        var index122 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MinimumAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAggregateFunction"))
        {
            var row = new global::MetaAnalytics.MinimumAggregateFunction
            {
                Id = source.Id
            };
            typed.MinimumAggregateFunctionList.Add(row);
            index122.Add(source.Id, row);
        }

        var index123 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MinimumAttributeValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAttributeValue"))
        {
            var row = new global::MetaAnalytics.MinimumAttributeValue
            {
                Id = source.Id
            };
            typed.MinimumAttributeValueList.Add(row);
            index123.Add(source.Id, row);
        }

        var index124 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MissingOperandPolicy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingOperandPolicy"))
        {
            var row = new global::MetaAnalytics.MissingOperandPolicy
            {
                Id = source.Id
            };
            typed.MissingOperandPolicyList.Add(row);
            index124.Add(source.Id, row);
        }

        var index125 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MissingValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingValue"))
        {
            var row = new global::MetaAnalytics.MissingValue
            {
                Id = source.Id
            };
            typed.MissingValueList.Add(row);
            index125.Add(source.Id, row);
        }

        var index126 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ModelPermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ModelPermission"))
        {
            var row = new global::MetaAnalytics.ModelPermission
            {
                Id = source.Id
            };
            typed.ModelPermissionList.Add(row);
            index126.Add(source.Id, row);
        }

        var index127 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Multiplication>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Multiplication"))
        {
            var row = new global::MetaAnalytics.Multiplication
            {
                Id = source.Id
            };
            typed.MultiplicationList.Add(row);
            index127.Add(source.Id, row);
        }

        var index128 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NaturalHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NaturalHierarchy"))
        {
            var row = new global::MetaAnalytics.NaturalHierarchy
            {
                Id = source.Id
            };
            typed.NaturalHierarchyList.Add(row);
            index128.Add(source.Id, row);
        }

        var index129 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericEquality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericEquality"))
        {
            var row = new global::MetaAnalytics.NumericEquality
            {
                Id = source.Id
            };
            typed.NumericEqualityList.Add(row);
            index129.Add(source.Id, row);
        }

        var index130 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericGreaterOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterOrEqual"))
        {
            var row = new global::MetaAnalytics.NumericGreaterOrEqual
            {
                Id = source.Id
            };
            typed.NumericGreaterOrEqualList.Add(row);
            index130.Add(source.Id, row);
        }

        var index131 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericGreaterThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterThan"))
        {
            var row = new global::MetaAnalytics.NumericGreaterThan
            {
                Id = source.Id
            };
            typed.NumericGreaterThanList.Add(row);
            index131.Add(source.Id, row);
        }

        var index132 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericInequality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericInequality"))
        {
            var row = new global::MetaAnalytics.NumericInequality
            {
                Id = source.Id
            };
            typed.NumericInequalityList.Add(row);
            index132.Add(source.Id, row);
        }

        var index133 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericLessOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessOrEqual"))
        {
            var row = new global::MetaAnalytics.NumericLessOrEqual
            {
                Id = source.Id
            };
            typed.NumericLessOrEqualList.Add(row);
            index133.Add(source.Id, row);
        }

        var index134 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericLessThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessThan"))
        {
            var row = new global::MetaAnalytics.NumericLessThan
            {
                Id = source.Id
            };
            typed.NumericLessThanList.Add(row);
            index134.Add(source.Id, row);
        }

        var index135 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.OneToManyCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToManyCardinality"))
        {
            var row = new global::MetaAnalytics.OneToManyCardinality
            {
                Id = source.Id
            };
            typed.OneToManyCardinalityList.Add(row);
            index135.Add(source.Id, row);
        }

        var index136 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.OneToOneCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToOneCardinality"))
        {
            var row = new global::MetaAnalytics.OneToOneCardinality
            {
                Id = source.Id
            };
            typed.OneToOneCardinalityList.Add(row);
            index136.Add(source.Id, row);
        }

        var index137 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ParentAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParentAttribute"))
        {
            var row = new global::MetaAnalytics.ParentAttribute
            {
                Id = source.Id
            };
            typed.ParentAttributeList.Add(row);
            index137.Add(source.Id, row);
        }

        var index138 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Perspective>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Perspective"))
        {
            var row = new global::MetaAnalytics.Perspective
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PerspectiveList.Add(row);
            index138.Add(source.Id, row);
        }

        var index139 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveAttribute"))
        {
            var row = new global::MetaAnalytics.PerspectiveAttribute
            {
                Id = source.Id
            };
            typed.PerspectiveAttributeList.Add(row);
            index139.Add(source.Id, row);
        }

        var index140 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveHierarchy"))
        {
            var row = new global::MetaAnalytics.PerspectiveHierarchy
            {
                Id = source.Id
            };
            typed.PerspectiveHierarchyList.Add(row);
            index140.Add(source.Id, row);
        }

        var index141 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasure"))
        {
            var row = new global::MetaAnalytics.PerspectiveMeasure
            {
                Id = source.Id
            };
            typed.PerspectiveMeasureList.Add(row);
            index141.Add(source.Id, row);
        }

        var index142 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTable"))
        {
            var row = new global::MetaAnalytics.PerspectiveTable
            {
                Id = source.Id
            };
            typed.PerspectiveTableList.Add(row);
            index142.Add(source.Id, row);
        }

        var index143 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTranslation"))
        {
            var row = new global::MetaAnalytics.PerspectiveTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.PerspectiveTranslationList.Add(row);
            index143.Add(source.Id, row);
        }

        var index144 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Population>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Population"))
        {
            var row = new global::MetaAnalytics.Population
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PopulationList.Add(row);
            index144.Add(source.Id, row);
        }

        var index145 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationItem"))
        {
            var row = new global::MetaAnalytics.PopulationItem
            {
                Id = source.Id
            };
            row.Position = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Position");
            typed.PopulationItemList.Add(row);
            index145.Add(source.Id, row);
        }

        var index146 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationOffset>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOffset"))
        {
            var row = new global::MetaAnalytics.PopulationOffset
            {
                Id = source.Id
            };
            row.Offset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Offset");
            typed.PopulationOffsetList.Add(row);
            index146.Add(source.Id, row);
        }

        var index147 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOrder"))
        {
            var row = new global::MetaAnalytics.PopulationOrder
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PopulationOrderList.Add(row);
            index147.Add(source.Id, row);
        }

        var index148 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationPosition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationPosition"))
        {
            var row = new global::MetaAnalytics.PopulationPosition
            {
                Id = source.Id
            };
            typed.PopulationPositionList.Add(row);
            index148.Add(source.Id, row);
        }

        var index149 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationRank>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRank"))
        {
            var row = new global::MetaAnalytics.PopulationRank
            {
                Id = source.Id
            };
            typed.PopulationRankList.Add(row);
            index149.Add(source.Id, row);
        }

        var index150 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRole"))
        {
            var row = new global::MetaAnalytics.PopulationRole
            {
                Id = source.Id
            };
            typed.PopulationRoleList.Add(row);
            index150.Add(source.Id, row);
        }

        var index151 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationSum>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationSum"))
        {
            var row = new global::MetaAnalytics.PopulationSum
            {
                Id = source.Id
            };
            typed.PopulationSumList.Add(row);
            index151.Add(source.Id, row);
        }

        var index152 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationTotal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationTotal"))
        {
            var row = new global::MetaAnalytics.PopulationTotal
            {
                Id = source.Id
            };
            typed.PopulationTotalList.Add(row);
            index152.Add(source.Id, row);
        }

        var index153 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PresenceExpectation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PresenceExpectation"))
        {
            var row = new global::MetaAnalytics.PresenceExpectation
            {
                Id = source.Id
            };
            typed.PresenceExpectationList.Add(row);
            index153.Add(source.Id, row);
        }

        var index154 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PresentValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PresentValue"))
        {
            var row = new global::MetaAnalytics.PresentValue
            {
                Id = source.Id
            };
            typed.PresentValueList.Add(row);
            index154.Add(source.Id, row);
        }

        var index155 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PreviousRoleMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PreviousRoleMeasure"))
        {
            var row = new global::MetaAnalytics.PreviousRoleMeasure
            {
                Id = source.Id
            };
            typed.PreviousRoleMeasureList.Add(row);
            index155.Add(source.Id, row);
        }

        var index156 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PropagateMissingOperands>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PropagateMissingOperands"))
        {
            var row = new global::MetaAnalytics.PropagateMissingOperands
            {
                Id = source.Id
            };
            typed.PropagateMissingOperandsList.Add(row);
            index156.Add(source.Id, row);
        }

        var index157 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RatioMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RatioMeasure"))
        {
            var row = new global::MetaAnalytics.RatioMeasure
            {
                Id = source.Id
            };
            typed.RatioMeasureList.Add(row);
            index157.Add(source.Id, row);
        }

        var index158 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReadAndRefreshModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadAndRefreshModel"))
        {
            var row = new global::MetaAnalytics.ReadAndRefreshModel
            {
                Id = source.Id
            };
            typed.ReadAndRefreshModelList.Add(row);
            index158.Add(source.Id, row);
        }

        var index159 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReadMetadata>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadMetadata"))
        {
            var row = new global::MetaAnalytics.ReadMetadata
            {
                Id = source.Id
            };
            typed.ReadMetadataList.Add(row);
            index159.Add(source.Id, row);
        }

        var index160 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReadModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadModel"))
        {
            var row = new global::MetaAnalytics.ReadModel
            {
                Id = source.Id
            };
            typed.ReadModelList.Add(row);
            index160.Add(source.Id, row);
        }

        var index161 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReferencedRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReferencedRelationship"))
        {
            var row = new global::MetaAnalytics.ReferencedRelationship
            {
                Id = source.Id
            };
            typed.ReferencedRelationshipList.Add(row);
            index161.Add(source.Id, row);
        }

        var index162 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReferentialIntegrityGuarantee>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReferentialIntegrityGuarantee"))
        {
            var row = new global::MetaAnalytics.ReferentialIntegrityGuarantee
            {
                Id = source.Id
            };
            typed.ReferentialIntegrityGuaranteeList.Add(row);
            index162.Add(source.Id, row);
        }

        var index163 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RefreshModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RefreshModel"))
        {
            var row = new global::MetaAnalytics.RefreshModel
            {
                Id = source.Id
            };
            typed.RefreshModelList.Add(row);
            index163.Add(source.Id, row);
        }

        var index164 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RegularAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularAttribute"))
        {
            var row = new global::MetaAnalytics.RegularAttribute
            {
                Id = source.Id
            };
            typed.RegularAttributeList.Add(row);
            index164.Add(source.Id, row);
        }

        var index165 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RegularRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularRelationship"))
        {
            var row = new global::MetaAnalytics.RegularRelationship
            {
                Id = source.Id
            };
            typed.RegularRelationshipList.Add(row);
            index165.Add(source.Id, row);
        }

        var index166 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RelationalSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationalSource"))
        {
            var row = new global::MetaAnalytics.RelationalSource
            {
                Id = source.Id
            };
            typed.RelationalSourceList.Add(row);
            index166.Add(source.Id, row);
        }

        var index167 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Relationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Relationship"))
        {
            var row = new global::MetaAnalytics.Relationship
            {
                Id = source.Id
            };
            typed.RelationshipList.Add(row);
            index167.Add(source.Id, row);
        }

        var index168 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RelationshipCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationshipCardinality"))
        {
            var row = new global::MetaAnalytics.RelationshipCardinality
            {
                Id = source.Id
            };
            typed.RelationshipCardinalityList.Add(row);
            index168.Add(source.Id, row);
        }

        var index169 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RelationshipKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationshipKind"))
        {
            var row = new global::MetaAnalytics.RelationshipKind
            {
                Id = source.Id
            };
            typed.RelationshipKindList.Add(row);
            index169.Add(source.Id, row);
        }

        var index170 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RigidAttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RigidAttributeRelationship"))
        {
            var row = new global::MetaAnalytics.RigidAttributeRelationship
            {
                Id = source.Id
            };
            typed.RigidAttributeRelationshipList.Add(row);
            index170.Add(source.Id, row);
        }

        var index171 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMember"))
        {
            var row = new global::MetaAnalytics.RoleMember
            {
                Id = source.Id
            };
            row.MemberName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MemberName");
            typed.RoleMemberList.Add(row);
            index171.Add(source.Id, row);
        }

        var index172 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RoleMemberKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMemberKind"))
        {
            var row = new global::MetaAnalytics.RoleMemberKind
            {
                Id = source.Id
            };
            typed.RoleMemberKindList.Add(row);
            index172.Add(source.Id, row);
        }

        var index173 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RoleReading>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleReading"))
        {
            var row = new global::MetaAnalytics.RoleReading
            {
                Id = source.Id
            };
            typed.RoleReadingList.Add(row);
            index173.Add(source.Id, row);
        }

        var index174 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RoleReduction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleReduction"))
        {
            var row = new global::MetaAnalytics.RoleReduction
            {
                Id = source.Id
            };
            typed.RoleReductionList.Add(row);
            index174.Add(source.Id, row);
        }

        var index175 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SecurityRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SecurityRole"))
        {
            var row = new global::MetaAnalytics.SecurityRole
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.SecurityRoleList.Add(row);
            index175.Add(source.Id, row);
        }

        var index176 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SelectedPopulationOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationOrder"))
        {
            var row = new global::MetaAnalytics.SelectedPopulationOrder
            {
                Id = source.Id
            };
            typed.SelectedPopulationOrderList.Add(row);
            index176.Add(source.Id, row);
        }

        var index177 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SelectedPopulationReading>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationReading"))
        {
            var row = new global::MetaAnalytics.SelectedPopulationReading
            {
                Id = source.Id
            };
            typed.SelectedPopulationReadingList.Add(row);
            index177.Add(source.Id, row);
        }

        var index178 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SelectedRoleMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedRoleMeasure"))
        {
            var row = new global::MetaAnalytics.SelectedRoleMeasure
            {
                Id = source.Id
            };
            typed.SelectedRoleMeasureList.Add(row);
            index178.Add(source.Id, row);
        }

        var index179 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SortByAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SortByAttribute"))
        {
            var row = new global::MetaAnalytics.SortByAttribute
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.SortByAttributeList.Add(row);
            index179.Add(source.Id, row);
        }

        var index180 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Subtraction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subtraction"))
        {
            var row = new global::MetaAnalytics.Subtraction
            {
                Id = source.Id
            };
            typed.SubtractionList.Add(row);
            index180.Add(source.Id, row);
        }

        var index181 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SumAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAggregateFunction"))
        {
            var row = new global::MetaAnalytics.SumAggregateFunction
            {
                Id = source.Id
            };
            typed.SumAggregateFunctionList.Add(row);
            index181.Add(source.Id, row);
        }

        var index182 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SumAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAttributeValues"))
        {
            var row = new global::MetaAnalytics.SumAttributeValues
            {
                Id = source.Id
            };
            typed.SumAttributeValuesList.Add(row);
            index182.Add(source.Id, row);
        }

        var index183 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Table>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Table"))
        {
            var row = new global::MetaAnalytics.Table
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DisplayFolder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayFolder");
            row.IsHidden = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsHidden");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.TableList.Add(row);
            index183.Add(source.Id, row);
        }

        var index184 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TableKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableKind"))
        {
            var row = new global::MetaAnalytics.TableKind
            {
                Id = source.Id
            };
            typed.TableKindList.Add(row);
            index184.Add(source.Id, row);
        }

        var index185 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TablePermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TablePermission"))
        {
            var row = new global::MetaAnalytics.TablePermission
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.TablePermissionList.Add(row);
            index185.Add(source.Id, row);
        }

        var index186 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TableTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableTranslation"))
        {
            var row = new global::MetaAnalytics.TableTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.TableTranslationList.Add(row);
            index186.Add(source.Id, row);
        }

        var index187 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TopRoleMembers>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TopRoleMembers"))
        {
            var row = new global::MetaAnalytics.TopRoleMembers
            {
                Id = source.Id
            };
            row.MemberCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MemberCount");
            typed.TopRoleMembersList.Add(row);
            index187.Add(source.Id, row);
        }

        var index188 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TreatMissingOperandsAsZero>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TreatMissingOperandsAsZero"))
        {
            var row = new global::MetaAnalytics.TreatMissingOperandsAsZero
            {
                Id = source.Id
            };
            typed.TreatMissingOperandsAsZeroList.Add(row);
            index188.Add(source.Id, row);
        }

        var index189 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UnidirectionalCrossFiltering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnidirectionalCrossFiltering"))
        {
            var row = new global::MetaAnalytics.UnidirectionalCrossFiltering
            {
                Id = source.Id
            };
            typed.UnidirectionalCrossFilteringList.Add(row);
            index189.Add(source.Id, row);
        }

        var index190 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UnnaturalHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnnaturalHierarchy"))
        {
            var row = new global::MetaAnalytics.UnnaturalHierarchy
            {
                Id = source.Id
            };
            typed.UnnaturalHierarchyList.Add(row);
            index190.Add(source.Id, row);
        }

        var index191 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UnspecifiedHierarchyStructure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnspecifiedHierarchyStructure"))
        {
            var row = new global::MetaAnalytics.UnspecifiedHierarchyStructure
            {
                Id = source.Id
            };
            typed.UnspecifiedHierarchyStructureList.Add(row);
            index191.Add(source.Id, row);
        }

        var index192 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UserRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UserRoleMember"))
        {
            var row = new global::MetaAnalytics.UserRoleMember
            {
                Id = source.Id
            };
            typed.UserRoleMemberList.Add(row);
            index192.Add(source.Id, row);
        }

        var index193 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.WholeCalendarPeriod>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WholeCalendarPeriod"))
        {
            var row = new global::MetaAnalytics.WholeCalendarPeriod
            {
                Id = source.Id
            };
            typed.WholeCalendarPeriodList.Add(row);
            index193.Add(source.Id, row);
        }

        var index194 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.WindowsGroupRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsGroupRoleMember"))
        {
            var row = new global::MetaAnalytics.WindowsGroupRoleMember
            {
                Id = source.Id
            };
            typed.WindowsGroupRoleMemberList.Add(row);
            index194.Add(source.Id, row);
        }

        var index195 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.WindowsUserRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsUserRoleMember"))
        {
            var row = new global::MetaAnalytics.WindowsUserRoleMember
            {
                Id = source.Id
            };
            typed.WindowsUserRoleMemberList.Add(row);
            index195.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Addition"))
        {
            var row = index0[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index47);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AdministerModel"))
        {
            var row = index1[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AllClauses"))
        {
            var row = index3[source.Id];
            row.ConditionCombination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionCombinationId", index69);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AllowCubeRead"))
        {
            var row = index4[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisApplication"))
        {
            var row = index5[source.Id];
            row.AnalysisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisExpressionId", index12);
            row.Function = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisArgument"))
        {
            var row = index6[source.Id];
            row.AnalysisApplication = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisApplicationId", index5);
            row.PreviousArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousArgumentId", index6);
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisAssignment"))
        {
            var row = index7[source.Id];
            row.AnalysisArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisArgumentId", index6);
            row.Target = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TargetId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisCalendar"))
        {
            var row = index8[source.Id];
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index95);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisColumn"))
        {
            var row = index9[source.Id];
            row.AnalysisProperty = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisPropertyId", index24);
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index48);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisDefinition"))
        {
            var row = index10[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Body = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BodyId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisDetail"))
        {
            var row = index11[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.Rows = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowsId", index12);
            row.Subject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubjectId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisField"))
        {
            var row = index13[source.Id];
            row.AnalysisArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisArgumentId", index6);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisIndependentRole"))
        {
            var row = index14[source.Id];
            row.AnalysisRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleId", index28);
            row.AnalysisRoleMap = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleMapId", index30);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisInput"))
        {
            var row = index15[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.AnalysisType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisTypeId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisIntrinsic"))
        {
            var row = index16[source.Id];
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisMeasure"))
        {
            var row = index17[source.Id];
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisNumber"))
        {
            var row = index18[source.Id];
            row.AnalysisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisExpressionId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisOrdering"))
        {
            var row = index19[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Sequence = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SequenceId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisParameter"))
        {
            var row = index20[source.Id];
            row.AnalysisDefinition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisDefinitionId", index10);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.AnalysisType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisTypeId", index40);
            row.PreviousParameter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousParameterId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisParameterBinding"))
        {
            var row = index21[source.Id];
            row.AnalysisArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisArgumentId", index6);
            row.AnalysisParameter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisParameterId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisPopulation"))
        {
            var row = index22[source.Id];
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index144);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisProgram"))
        {
            var row = index23[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisProperty"))
        {
            var row = index24[source.Id];
            row.AnalysisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisExpressionId", index12);
            row.Subject = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SubjectId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisPublication"))
        {
            var row = index25[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.Destination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DestinationId", index12);
            row.Scenario = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScenarioId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisReference"))
        {
            var row = index26[source.Id];
            row.AnalysisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisExpressionId", index12);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisReport"))
        {
            var row = index27[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.Layout = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LayoutId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRole"))
        {
            var row = index28[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Domain = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DomainId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRoleDomain"))
        {
            var row = index29[source.Id];
            row.AnalysisRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleId", index28);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRoleMap"))
        {
            var row = index30[source.Id];
            row.AnalysisProgram = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisProgramId", index23);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisRoleRoute"))
        {
            var row = index31[source.Id];
            row.AnalysisRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleId", index28);
            row.AnalysisRoleMap = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleMapId", index30);
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index48);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisScenario"))
        {
            var row = index32[source.Id];
            row.AnalysisStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisStatementId", index36);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Changes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ChangesId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSelection"))
        {
            var row = index33[source.Id];
            row.AnalysisArgument = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisArgumentId", index6);
            row.Role = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSequence"))
        {
            var row = index34[source.Id];
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisSource"))
        {
            var row = index35[source.Id];
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisStatement"))
        {
            var row = index36[source.Id];
            row.AnalysisProgram = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisProgramId", index23);
            row.PreviousStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "PreviousStatementId", index36);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisStrictReference"))
        {
            var row = index37[source.Id];
            row.AnalysisRoleRoute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleRouteId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisText"))
        {
            var row = index39[source.Id];
            row.AnalysisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisExpressionId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisUnknownIntegerKey"))
        {
            var row = index41[source.Id];
            row.AnalysisRoleRoute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleRouteId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisUnknownTextKey"))
        {
            var row = index42[source.Id];
            row.AnalysisRoleRoute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleRouteId", index31);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisUnresolvedRole"))
        {
            var row = index43[source.Id];
            row.AnalysisRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleId", index28);
            row.AnalysisRoleMap = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisRoleMapId", index30);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnalysisVariable"))
        {
            var row = index44[source.Id];
            row.AnalysisApplication = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisApplicationId", index5);
            row.AnalysisSymbol = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalysisSymbolId", index38);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnyClause"))
        {
            var row = index46[source.Id];
            row.ConditionCombination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionCombinationId", index69);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Attribute"))
        {
            var row = index48[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AttributeKindId", index49);
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AttributeSummarizationId", index53);
            row.DataCategory = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataCategoryId", index76);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributePermission"))
        {
            var row = index50[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index48);
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index121);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index175);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationship"))
        {
            var row = index51[source.Id];
            row.AttributeRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AttributeRelationshipTypeId", index52);
            row.ChildAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ChildAttributeId", index48);
            row.ParentAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParentAttributeId", index48);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeTranslation"))
        {
            var row = index54[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index48);
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index75);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AutomaticCrossFiltering"))
        {
            var row = index55[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CrossFilterDirectionId", index74);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAggregateFunction"))
        {
            var row = index56[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAttributeValues"))
        {
            var row = index57[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BidirectionalCrossFiltering"))
        {
            var row = index58[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CrossFilterDirectionId", index74);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarMeasure"))
        {
            var row = index60[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index62);
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index66);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index167);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarPeriod"))
        {
            var row = index61[source.Id];
            row.CalendarDaySelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarDaySelectionId", index59);
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index66);
            row.PeriodLevel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PeriodLevelId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarToDate"))
        {
            var row = index63[source.Id];
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index66);
            row.PeriodLevel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PeriodLevelId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTotal"))
        {
            var row = index64[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index62);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTrailingWindow"))
        {
            var row = index65[source.Id];
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index66);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarWindow"))
        {
            var row = index66[source.Id];
            row.DayLevel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DayLevelId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionalMeasure"))
        {
            var row = index68[source.Id];
            row.MeasureComparison = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "MeasureComparisonId", index115);
            row.MeasureCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "MeasureConditionId", index116);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.WhenFalse = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "WhenFalseId", index113);
            row.WhenMissing = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "WhenMissingId", index113);
            row.WhenTrue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenTrueId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorrespondingCalendarDay"))
        {
            var row = index70[source.Id];
            row.CalendarDaySelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarDaySelectionId", index59);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAggregateFunction"))
        {
            var row = index71[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAttributeValues"))
        {
            var row = index72[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountDistinctAttributeValues"))
        {
            var row = index73[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Culture"))
        {
            var row = index75[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataMiningRelationship"))
        {
            var row = index77[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataSource"))
        {
            var row = index79[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index45);
            row.DataProvider = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataProviderId", index78);
            row.DataSourceKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataSourceKindId", index80);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DefaultAttributeSummary"))
        {
            var row = index81[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyMetadataAccess"))
        {
            var row = index82[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index121);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyModelAccess"))
        {
            var row = index83[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DescendingPopulationOrder"))
        {
            var row = index84[source.Id];
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionTable"))
        {
            var row = index85[source.Id];
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index184);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctCountAggregateFunction"))
        {
            var row = index86[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DoNotSummarizeAttribute"))
        {
            var row = index87[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactRelationship"))
        {
            var row = index89[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactTable"))
        {
            var row = index90[source.Id];
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index184);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstCalendarDay"))
        {
            var row = index91[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index62);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstPresentCalendarObservation"))
        {
            var row = index92[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index62);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FlexibleAttributeRelationship"))
        {
            var row = index93[source.Id];
            row.AttributeRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeRelationshipTypeId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupRoleMember"))
        {
            var row = index94[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index172);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Hierarchy"))
        {
            var row = index95[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "HierarchyKindId", index96);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyLevel"))
        {
            var row = index97[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index48);
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index95);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyTranslation"))
        {
            var row = index98[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index75);
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index95);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InheritMetadataAccess"))
        {
            var row = index99[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index121);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InputTable"))
        {
            var row = index100[source.Id];
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index184);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyAttribute"))
        {
            var row = index101[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeKindId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasure"))
        {
            var row = index102[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index167);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureAverage"))
        {
            var row = index103[source.Id];
            row.KeyedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyedMeasureId", index102);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureRank"))
        {
            var row = index104[source.Id];
            row.KeyedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyedMeasureId", index102);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureSum"))
        {
            var row = index105[source.Id];
            row.KeyedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyedMeasureId", index102);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastCalendarDay"))
        {
            var row = index106[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index62);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastPresentCalendarObservation"))
        {
            var row = index107[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index62);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyCardinality"))
        {
            var row = index108[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index168);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyRelationship"))
        {
            var row = index109[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToOneCardinality"))
        {
            var row = index110[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index168);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAggregateFunction"))
        {
            var row = index111[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAttributeValue"))
        {
            var row = index112[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = index113[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AggregateFunctionId", index2);
            row.SourceAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "SourceAttributeId", index48);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureArithmetic"))
        {
            var row = index114[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index47);
            row.LeftMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftMeasureId", index113);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.MissingOperandPolicy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MissingOperandPolicyId", index124);
            row.RightMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureComparison"))
        {
            var row = index115[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
            row.LeftMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftMeasureId", index113);
            row.RightMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureCondition"))
        {
            var row = index116[source.Id];
            row.ConditionCombination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionCombinationId", index69);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionComparison"))
        {
            var row = index117[source.Id];
            row.MeasureComparison = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureComparisonId", index115);
            row.MeasureCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureConditionId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionPresence"))
        {
            var row = index118[source.Id];
            row.MeasureCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureConditionId", index116);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.PresenceExpectation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PresenceExpectationId", index153);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConstant"))
        {
            var row = index119[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureTranslation"))
        {
            var row = index120[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index75);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAggregateFunction"))
        {
            var row = index122[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAttributeValue"))
        {
            var row = index123[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingValue"))
        {
            var row = index125[source.Id];
            row.PresenceExpectation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PresenceExpectationId", index153);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Multiplication"))
        {
            var row = index127[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index47);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NaturalHierarchy"))
        {
            var row = index128[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyKindId", index96);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericEquality"))
        {
            var row = index129[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterOrEqual"))
        {
            var row = index130[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterThan"))
        {
            var row = index131[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericInequality"))
        {
            var row = index132[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessOrEqual"))
        {
            var row = index133[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessThan"))
        {
            var row = index134[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index67);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToManyCardinality"))
        {
            var row = index135[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index168);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToOneCardinality"))
        {
            var row = index136[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index168);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParentAttribute"))
        {
            var row = index137[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeKindId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Perspective"))
        {
            var row = index138[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index45);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveAttribute"))
        {
            var row = index139[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index48);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveHierarchy"))
        {
            var row = index140[source.Id];
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index95);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasure"))
        {
            var row = index141[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTable"))
        {
            var row = index142[source.Id];
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index138);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTranslation"))
        {
            var row = index143[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index75);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Population"))
        {
            var row = index144[source.Id];
            row.Occurrences = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OccurrencesId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationItem"))
        {
            var row = index145[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOffset"))
        {
            var row = index146[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOrder"))
        {
            var row = index147[source.Id];
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index144);
            row.SortMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationPosition"))
        {
            var row = index148[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRank"))
        {
            var row = index149[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRole"))
        {
            var row = index150[source.Id];
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index144);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index167);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationSum"))
        {
            var row = index151[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index144);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationTotal"))
        {
            var row = index152[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index144);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PresentValue"))
        {
            var row = index154[source.Id];
            row.PresenceExpectation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PresenceExpectationId", index153);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PreviousRoleMeasure"))
        {
            var row = index155[source.Id];
            row.RoleReading = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleReadingId", index173);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PropagateMissingOperands"))
        {
            var row = index156[source.Id];
            row.MissingOperandPolicy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MissingOperandPolicyId", index124);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RatioMeasure"))
        {
            var row = index157[source.Id];
            row.DenominatorMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DenominatorMeasureId", index113);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.NumeratorMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NumeratorMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadAndRefreshModel"))
        {
            var row = index158[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadMetadata"))
        {
            var row = index159[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index121);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadModel"))
        {
            var row = index160[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReferencedRelationship"))
        {
            var row = index161[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RefreshModel"))
        {
            var row = index163[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularAttribute"))
        {
            var row = index164[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeKindId", index49);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularRelationship"))
        {
            var row = index165[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index169);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationalSource"))
        {
            var row = index166[source.Id];
            row.DataSourceKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataSourceKindId", index80);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Relationship"))
        {
            var row = index167[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "CrossFilterDirectionId", index74);
            row.ExplicitFilterPath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ExplicitFilterPathId", index88);
            row.FromAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromAttributeId", index48);
            row.FromTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromTableId", index183);
            row.GranularityAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "GranularityAttributeId", index48);
            row.IntermediateTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "IntermediateTableId", index183);
            row.ReferentialIntegrityGuarantee = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ReferentialIntegrityGuaranteeId", index162);
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index168);
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index169);
            row.ToAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ToAttributeId", index48);
            row.ToTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ToTableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RigidAttributeRelationship"))
        {
            var row = index170[source.Id];
            row.AttributeRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeRelationshipTypeId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMember"))
        {
            var row = index171[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "RoleMemberKindId", index172);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index175);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleReading"))
        {
            var row = index173[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index167);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleReduction"))
        {
            var row = index174[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
            row.RoleReading = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleReadingId", index173);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SecurityRole"))
        {
            var row = index175[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index45);
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationOrder"))
        {
            var row = index176[source.Id];
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index147);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationReading"))
        {
            var row = index177[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedRoleMeasure"))
        {
            var row = index178[source.Id];
            row.RoleReading = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleReadingId", index173);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SortByAttribute"))
        {
            var row = index179[source.Id];
            row.SortAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortAttributeId", index48);
            row.SourceAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceAttributeId", index48);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subtraction"))
        {
            var row = index180[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index47);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAggregateFunction"))
        {
            var row = index181[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAttributeValues"))
        {
            var row = index182[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index53);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Table"))
        {
            var row = index183[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index45);
            row.DataCategory = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataCategoryId", index76);
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index184);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TablePermission"))
        {
            var row = index185[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index121);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index175);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableTranslation"))
        {
            var row = index186[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index75);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index183);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TopRoleMembers"))
        {
            var row = index187[source.Id];
            row.RoleReduction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleReductionId", index174);
            row.SortMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortMeasureId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TreatMissingOperandsAsZero"))
        {
            var row = index188[source.Id];
            row.MissingOperandPolicy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MissingOperandPolicyId", index124);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnidirectionalCrossFiltering"))
        {
            var row = index189[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CrossFilterDirectionId", index74);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnnaturalHierarchy"))
        {
            var row = index190[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyKindId", index96);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnspecifiedHierarchyStructure"))
        {
            var row = index191[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyKindId", index96);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UserRoleMember"))
        {
            var row = index192[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index172);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WholeCalendarPeriod"))
        {
            var row = index193[source.Id];
            row.CalendarDaySelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarDaySelectionId", index59);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsGroupRoleMember"))
        {
            var row = index194[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index172);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsUserRoleMember"))
        {
            var row = index195[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index172);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaAnalytics.MetaAnalyticsModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaAnalytics"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AdditionList, row => row.Id, "Addition");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AdministerModelList, row => row.Id, "AdministerModel");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AggregateFunctionList, row => row.Id, "AggregateFunction");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AllClausesList, row => row.Id, "AllClauses");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AllowCubeReadList, row => row.Id, "AllowCubeRead");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisApplicationList, row => row.Id, "AnalysisApplication");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisArgumentList, row => row.Id, "AnalysisArgument");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisAssignmentList, row => row.Id, "AnalysisAssignment");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisCalendarList, row => row.Id, "AnalysisCalendar");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisColumnList, row => row.Id, "AnalysisColumn");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisDefinitionList, row => row.Id, "AnalysisDefinition");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisDetailList, row => row.Id, "AnalysisDetail");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisExpressionList, row => row.Id, "AnalysisExpression");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisFieldList, row => row.Id, "AnalysisField");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisIndependentRoleList, row => row.Id, "AnalysisIndependentRole");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisInputList, row => row.Id, "AnalysisInput");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisIntrinsicList, row => row.Id, "AnalysisIntrinsic");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisMeasureList, row => row.Id, "AnalysisMeasure");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisNumberList, row => row.Id, "AnalysisNumber");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisOrderingList, row => row.Id, "AnalysisOrdering");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisParameterList, row => row.Id, "AnalysisParameter");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisParameterBindingList, row => row.Id, "AnalysisParameterBinding");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisPopulationList, row => row.Id, "AnalysisPopulation");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisProgramList, row => row.Id, "AnalysisProgram");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisPropertyList, row => row.Id, "AnalysisProperty");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisPublicationList, row => row.Id, "AnalysisPublication");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisReferenceList, row => row.Id, "AnalysisReference");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisReportList, row => row.Id, "AnalysisReport");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisRoleList, row => row.Id, "AnalysisRole");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisRoleDomainList, row => row.Id, "AnalysisRoleDomain");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisRoleMapList, row => row.Id, "AnalysisRoleMap");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisRoleRouteList, row => row.Id, "AnalysisRoleRoute");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisScenarioList, row => row.Id, "AnalysisScenario");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisSelectionList, row => row.Id, "AnalysisSelection");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisSequenceList, row => row.Id, "AnalysisSequence");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisSourceList, row => row.Id, "AnalysisSource");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisStatementList, row => row.Id, "AnalysisStatement");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisStrictReferenceList, row => row.Id, "AnalysisStrictReference");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisSymbolList, row => row.Id, "AnalysisSymbol");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisTextList, row => row.Id, "AnalysisText");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisTypeList, row => row.Id, "AnalysisType");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisUnknownIntegerKeyList, row => row.Id, "AnalysisUnknownIntegerKey");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisUnknownTextKeyList, row => row.Id, "AnalysisUnknownTextKey");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisUnresolvedRoleList, row => row.Id, "AnalysisUnresolvedRole");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalysisVariableList, row => row.Id, "AnalysisVariable");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalyticsModelList, row => row.Id, "AnalyticsModel");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnyClauseList, row => row.Id, "AnyClause");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ArithmeticOperationList, row => row.Id, "ArithmeticOperation");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeList, row => row.Id, "Attribute");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeKindList, row => row.Id, "AttributeKind");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributePermissionList, row => row.Id, "AttributePermission");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeRelationshipList, row => row.Id, "AttributeRelationship");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeRelationshipTypeList, row => row.Id, "AttributeRelationshipType");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeSummarizationList, row => row.Id, "AttributeSummarization");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeTranslationList, row => row.Id, "AttributeTranslation");
        var index55 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AutomaticCrossFilteringList, row => row.Id, "AutomaticCrossFiltering");
        var index56 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AverageAggregateFunctionList, row => row.Id, "AverageAggregateFunction");
        var index57 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AverageAttributeValuesList, row => row.Id, "AverageAttributeValues");
        var index58 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BidirectionalCrossFilteringList, row => row.Id, "BidirectionalCrossFiltering");
        var index59 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarDaySelectionList, row => row.Id, "CalendarDaySelection");
        var index60 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarMeasureList, row => row.Id, "CalendarMeasure");
        var index61 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarPeriodList, row => row.Id, "CalendarPeriod");
        var index62 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarResultList, row => row.Id, "CalendarResult");
        var index63 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarToDateList, row => row.Id, "CalendarToDate");
        var index64 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarTotalList, row => row.Id, "CalendarTotal");
        var index65 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarTrailingWindowList, row => row.Id, "CalendarTrailingWindow");
        var index66 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarWindowList, row => row.Id, "CalendarWindow");
        var index67 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ComparisonOperatorList, row => row.Id, "ComparisonOperator");
        var index68 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConditionalMeasureList, row => row.Id, "ConditionalMeasure");
        var index69 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConditionCombinationList, row => row.Id, "ConditionCombination");
        var index70 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorrespondingCalendarDayList, row => row.Id, "CorrespondingCalendarDay");
        var index71 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CountAggregateFunctionList, row => row.Id, "CountAggregateFunction");
        var index72 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CountAttributeValuesList, row => row.Id, "CountAttributeValues");
        var index73 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CountDistinctAttributeValuesList, row => row.Id, "CountDistinctAttributeValues");
        var index74 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CrossFilterDirectionList, row => row.Id, "CrossFilterDirection");
        var index75 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CultureList, row => row.Id, "Culture");
        var index76 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataCategoryList, row => row.Id, "DataCategory");
        var index77 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataMiningRelationshipList, row => row.Id, "DataMiningRelationship");
        var index78 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataProviderList, row => row.Id, "DataProvider");
        var index79 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataSourceList, row => row.Id, "DataSource");
        var index80 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataSourceKindList, row => row.Id, "DataSourceKind");
        var index81 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DefaultAttributeSummaryList, row => row.Id, "DefaultAttributeSummary");
        var index82 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DenyMetadataAccessList, row => row.Id, "DenyMetadataAccess");
        var index83 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DenyModelAccessList, row => row.Id, "DenyModelAccess");
        var index84 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DescendingPopulationOrderList, row => row.Id, "DescendingPopulationOrder");
        var index85 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionTableList, row => row.Id, "DimensionTable");
        var index86 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DistinctCountAggregateFunctionList, row => row.Id, "DistinctCountAggregateFunction");
        var index87 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DoNotSummarizeAttributeList, row => row.Id, "DoNotSummarizeAttribute");
        var index88 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExplicitFilterPathList, row => row.Id, "ExplicitFilterPath");
        var index89 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FactRelationshipList, row => row.Id, "FactRelationship");
        var index90 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FactTableList, row => row.Id, "FactTable");
        var index91 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FirstCalendarDayList, row => row.Id, "FirstCalendarDay");
        var index92 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FirstPresentCalendarObservationList, row => row.Id, "FirstPresentCalendarObservation");
        var index93 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FlexibleAttributeRelationshipList, row => row.Id, "FlexibleAttributeRelationship");
        var index94 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupRoleMemberList, row => row.Id, "GroupRoleMember");
        var index95 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyList, row => row.Id, "Hierarchy");
        var index96 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyKindList, row => row.Id, "HierarchyKind");
        var index97 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyLevelList, row => row.Id, "HierarchyLevel");
        var index98 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyTranslationList, row => row.Id, "HierarchyTranslation");
        var index99 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InheritMetadataAccessList, row => row.Id, "InheritMetadataAccess");
        var index100 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InputTableList, row => row.Id, "InputTable");
        var index101 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyAttributeList, row => row.Id, "KeyAttribute");
        var index102 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureList, row => row.Id, "KeyedMeasure");
        var index103 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureAverageList, row => row.Id, "KeyedMeasureAverage");
        var index104 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureRankList, row => row.Id, "KeyedMeasureRank");
        var index105 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureSumList, row => row.Id, "KeyedMeasureSum");
        var index106 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LastCalendarDayList, row => row.Id, "LastCalendarDay");
        var index107 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LastPresentCalendarObservationList, row => row.Id, "LastPresentCalendarObservation");
        var index108 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ManyToManyCardinalityList, row => row.Id, "ManyToManyCardinality");
        var index109 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ManyToManyRelationshipList, row => row.Id, "ManyToManyRelationship");
        var index110 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ManyToOneCardinalityList, row => row.Id, "ManyToOneCardinality");
        var index111 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MaximumAggregateFunctionList, row => row.Id, "MaximumAggregateFunction");
        var index112 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MaximumAttributeValueList, row => row.Id, "MaximumAttributeValue");
        var index113 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureList, row => row.Id, "Measure");
        var index114 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureArithmeticList, row => row.Id, "MeasureArithmetic");
        var index115 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureComparisonList, row => row.Id, "MeasureComparison");
        var index116 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConditionList, row => row.Id, "MeasureCondition");
        var index117 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConditionComparisonList, row => row.Id, "MeasureConditionComparison");
        var index118 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConditionPresenceList, row => row.Id, "MeasureConditionPresence");
        var index119 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConstantList, row => row.Id, "MeasureConstant");
        var index120 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureTranslationList, row => row.Id, "MeasureTranslation");
        var index121 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MetadataPermissionList, row => row.Id, "MetadataPermission");
        var index122 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinimumAggregateFunctionList, row => row.Id, "MinimumAggregateFunction");
        var index123 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinimumAttributeValueList, row => row.Id, "MinimumAttributeValue");
        var index124 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MissingOperandPolicyList, row => row.Id, "MissingOperandPolicy");
        var index125 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MissingValueList, row => row.Id, "MissingValue");
        var index126 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ModelPermissionList, row => row.Id, "ModelPermission");
        var index127 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiplicationList, row => row.Id, "Multiplication");
        var index128 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NaturalHierarchyList, row => row.Id, "NaturalHierarchy");
        var index129 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericEqualityList, row => row.Id, "NumericEquality");
        var index130 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericGreaterOrEqualList, row => row.Id, "NumericGreaterOrEqual");
        var index131 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericGreaterThanList, row => row.Id, "NumericGreaterThan");
        var index132 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericInequalityList, row => row.Id, "NumericInequality");
        var index133 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericLessOrEqualList, row => row.Id, "NumericLessOrEqual");
        var index134 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericLessThanList, row => row.Id, "NumericLessThan");
        var index135 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OneToManyCardinalityList, row => row.Id, "OneToManyCardinality");
        var index136 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OneToOneCardinalityList, row => row.Id, "OneToOneCardinality");
        var index137 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParentAttributeList, row => row.Id, "ParentAttribute");
        var index138 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveList, row => row.Id, "Perspective");
        var index139 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveAttributeList, row => row.Id, "PerspectiveAttribute");
        var index140 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveHierarchyList, row => row.Id, "PerspectiveHierarchy");
        var index141 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveMeasureList, row => row.Id, "PerspectiveMeasure");
        var index142 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveTableList, row => row.Id, "PerspectiveTable");
        var index143 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveTranslationList, row => row.Id, "PerspectiveTranslation");
        var index144 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationList, row => row.Id, "Population");
        var index145 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationItemList, row => row.Id, "PopulationItem");
        var index146 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationOffsetList, row => row.Id, "PopulationOffset");
        var index147 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationOrderList, row => row.Id, "PopulationOrder");
        var index148 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationPositionList, row => row.Id, "PopulationPosition");
        var index149 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationRankList, row => row.Id, "PopulationRank");
        var index150 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationRoleList, row => row.Id, "PopulationRole");
        var index151 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationSumList, row => row.Id, "PopulationSum");
        var index152 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationTotalList, row => row.Id, "PopulationTotal");
        var index153 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PresenceExpectationList, row => row.Id, "PresenceExpectation");
        var index154 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PresentValueList, row => row.Id, "PresentValue");
        var index155 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PreviousRoleMeasureList, row => row.Id, "PreviousRoleMeasure");
        var index156 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PropagateMissingOperandsList, row => row.Id, "PropagateMissingOperands");
        var index157 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RatioMeasureList, row => row.Id, "RatioMeasure");
        var index158 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadAndRefreshModelList, row => row.Id, "ReadAndRefreshModel");
        var index159 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadMetadataList, row => row.Id, "ReadMetadata");
        var index160 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadModelList, row => row.Id, "ReadModel");
        var index161 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReferencedRelationshipList, row => row.Id, "ReferencedRelationship");
        var index162 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReferentialIntegrityGuaranteeList, row => row.Id, "ReferentialIntegrityGuarantee");
        var index163 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RefreshModelList, row => row.Id, "RefreshModel");
        var index164 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RegularAttributeList, row => row.Id, "RegularAttribute");
        var index165 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RegularRelationshipList, row => row.Id, "RegularRelationship");
        var index166 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationalSourceList, row => row.Id, "RelationalSource");
        var index167 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationshipList, row => row.Id, "Relationship");
        var index168 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationshipCardinalityList, row => row.Id, "RelationshipCardinality");
        var index169 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationshipKindList, row => row.Id, "RelationshipKind");
        var index170 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RigidAttributeRelationshipList, row => row.Id, "RigidAttributeRelationship");
        var index171 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleMemberList, row => row.Id, "RoleMember");
        var index172 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleMemberKindList, row => row.Id, "RoleMemberKind");
        var index173 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleReadingList, row => row.Id, "RoleReading");
        var index174 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleReductionList, row => row.Id, "RoleReduction");
        var index175 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SecurityRoleList, row => row.Id, "SecurityRole");
        var index176 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectedPopulationOrderList, row => row.Id, "SelectedPopulationOrder");
        var index177 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectedPopulationReadingList, row => row.Id, "SelectedPopulationReading");
        var index178 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectedRoleMeasureList, row => row.Id, "SelectedRoleMeasure");
        var index179 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SortByAttributeList, row => row.Id, "SortByAttribute");
        var index180 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubtractionList, row => row.Id, "Subtraction");
        var index181 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SumAggregateFunctionList, row => row.Id, "SumAggregateFunction");
        var index182 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SumAttributeValuesList, row => row.Id, "SumAttributeValues");
        var index183 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableList, row => row.Id, "Table");
        var index184 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableKindList, row => row.Id, "TableKind");
        var index185 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TablePermissionList, row => row.Id, "TablePermission");
        var index186 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableTranslationList, row => row.Id, "TableTranslation");
        var index187 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TopRoleMembersList, row => row.Id, "TopRoleMembers");
        var index188 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TreatMissingOperandsAsZeroList, row => row.Id, "TreatMissingOperandsAsZero");
        var index189 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnidirectionalCrossFilteringList, row => row.Id, "UnidirectionalCrossFiltering");
        var index190 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnnaturalHierarchyList, row => row.Id, "UnnaturalHierarchy");
        var index191 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnspecifiedHierarchyStructureList, row => row.Id, "UnspecifiedHierarchyStructure");
        var index192 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UserRoleMemberList, row => row.Id, "UserRoleMember");
        var index193 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WholeCalendarPeriodList, row => row.Id, "WholeCalendarPeriod");
        var index194 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowsGroupRoleMemberList, row => row.Id, "WindowsGroupRoleMember");
        var index195 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowsUserRoleMemberList, row => row.Id, "WindowsUserRoleMember");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index47, "Addition.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Addition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "AdministerModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("AdministerModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConditionCombination is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionCombination, row.ConditionCombination.Id, index69, "AllClauses.ConditionCombination");
                target.RelationshipIds.Add("ConditionCombinationId", row.ConditionCombination.Id);
            }

            instance.GetOrCreateEntityRecords("AllClauses").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "AllowCubeRead.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("AllowCubeRead").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisExpression, row.AnalysisExpression.Id, index12, "AnalysisApplication.AnalysisExpression");
                target.RelationshipIds.Add("AnalysisExpressionId", row.AnalysisExpression.Id);
            }

            if (row.Function is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Function, row.Function.Id, index38, "AnalysisApplication.Function");
                target.RelationshipIds.Add("FunctionId", row.Function.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisApplication").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalysisApplication is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisApplication, row.AnalysisApplication.Id, index5, "AnalysisArgument.AnalysisApplication");
                target.RelationshipIds.Add("AnalysisApplicationId", row.AnalysisApplication.Id);
            }

            if (row.PreviousArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousArgument, row.PreviousArgument.Id, index6, "AnalysisArgument.PreviousArgument");
                target.RelationshipIds.Add("PreviousArgumentId", row.PreviousArgument.Id);
            }

            if (row.Value is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Value, row.Value.Id, index12, "AnalysisArgument.Value");
                target.RelationshipIds.Add("ValueId", row.Value.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisArgument").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisArgument, row.AnalysisArgument.Id, index6, "AnalysisAssignment.AnalysisArgument");
                target.RelationshipIds.Add("AnalysisArgumentId", row.AnalysisArgument.Id);
            }

            if (row.Target is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Target, row.Target.Id, index38, "AnalysisAssignment.Target");
                target.RelationshipIds.Add("TargetId", row.Target.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisAssignment").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisCalendar.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index95, "AnalysisCalendar.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisCalendar").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisProperty is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisProperty, row.AnalysisProperty.Id, index24, "AnalysisColumn.AnalysisProperty");
                target.RelationshipIds.Add("AnalysisPropertyId", row.AnalysisProperty.Id);
            }

            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index48, "AnalysisColumn.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisColumn").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisDefinition.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisDefinition.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Body is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Body, row.Body.Id, index12, "AnalysisDefinition.Body");
                target.RelationshipIds.Add("BodyId", row.Body.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisDefinition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisDetail.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.Rows is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Rows, row.Rows.Id, index12, "AnalysisDetail.Rows");
                target.RelationshipIds.Add("RowsId", row.Rows.Id);
            }

            if (row.Subject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Subject, row.Subject.Id, index38, "AnalysisDetail.Subject");
                target.RelationshipIds.Add("SubjectId", row.Subject.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisDetail").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AnalysisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisArgument, row.AnalysisArgument.Id, index6, "AnalysisField.AnalysisArgument");
                target.RelationshipIds.Add("AnalysisArgumentId", row.AnalysisArgument.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisField.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisField").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRole, row.AnalysisRole.Id, index28, "AnalysisIndependentRole.AnalysisRole");
                target.RelationshipIds.Add("AnalysisRoleId", row.AnalysisRole.Id);
            }

            if (row.AnalysisRoleMap is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRoleMap, row.AnalysisRoleMap.Id, index30, "AnalysisIndependentRole.AnalysisRoleMap");
                target.RelationshipIds.Add("AnalysisRoleMapId", row.AnalysisRoleMap.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisIndependentRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisInput.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisInput.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.AnalysisType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisType, row.AnalysisType.Id, index40, "AnalysisInput.AnalysisType");
                target.RelationshipIds.Add("AnalysisTypeId", row.AnalysisType.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisInput").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisIntrinsic.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisIntrinsic").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisMeasure.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "AnalysisMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DecimalValue is not null)
                target.Values.Add("DecimalValue", row.DecimalValue);
            if (row.AnalysisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisExpression, row.AnalysisExpression.Id, index12, "AnalysisNumber.AnalysisExpression");
                target.RelationshipIds.Add("AnalysisExpressionId", row.AnalysisExpression.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisNumber").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisOrdering.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisOrdering.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Sequence is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Sequence, row.Sequence.Id, index12, "AnalysisOrdering.Sequence");
                target.RelationshipIds.Add("SequenceId", row.Sequence.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisOrdering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisDefinition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisDefinition, row.AnalysisDefinition.Id, index10, "AnalysisParameter.AnalysisDefinition");
                target.RelationshipIds.Add("AnalysisDefinitionId", row.AnalysisDefinition.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisParameter.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.AnalysisType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisType, row.AnalysisType.Id, index40, "AnalysisParameter.AnalysisType");
                target.RelationshipIds.Add("AnalysisTypeId", row.AnalysisType.Id);
            }

            if (row.PreviousParameter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousParameter, row.PreviousParameter.Id, index20, "AnalysisParameter.PreviousParameter");
                target.RelationshipIds.Add("PreviousParameterId", row.PreviousParameter.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisParameter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisArgument, row.AnalysisArgument.Id, index6, "AnalysisParameterBinding.AnalysisArgument");
                target.RelationshipIds.Add("AnalysisArgumentId", row.AnalysisArgument.Id);
            }

            if (row.AnalysisParameter is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisParameter, row.AnalysisParameter.Id, index20, "AnalysisParameterBinding.AnalysisParameter");
                target.RelationshipIds.Add("AnalysisParameterId", row.AnalysisParameter.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisParameterBinding").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisPopulation.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index144, "AnalysisPopulation.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisPopulation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalyticsModel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index45, "AnalysisProgram.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisProgram").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalysisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisExpression, row.AnalysisExpression.Id, index12, "AnalysisProperty.AnalysisExpression");
                target.RelationshipIds.Add("AnalysisExpressionId", row.AnalysisExpression.Id);
            }

            if (row.Subject is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Subject, row.Subject.Id, index12, "AnalysisProperty.Subject");
                target.RelationshipIds.Add("SubjectId", row.Subject.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisProperty").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisPublication.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.Destination is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Destination, row.Destination.Id, index12, "AnalysisPublication.Destination");
                target.RelationshipIds.Add("DestinationId", row.Destination.Id);
            }

            if (row.Scenario is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Scenario, row.Scenario.Id, index38, "AnalysisPublication.Scenario");
                target.RelationshipIds.Add("ScenarioId", row.Scenario.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisPublication").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisExpression, row.AnalysisExpression.Id, index12, "AnalysisReference.AnalysisExpression");
                target.RelationshipIds.Add("AnalysisExpressionId", row.AnalysisExpression.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisReference.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisReport.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.Layout is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Layout, row.Layout.Id, index12, "AnalysisReport.Layout");
                target.RelationshipIds.Add("LayoutId", row.Layout.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisReport").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisRole.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisRole.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Domain is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Domain, row.Domain.Id, index40, "AnalysisRole.Domain");
                target.RelationshipIds.Add("DomainId", row.Domain.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRole, row.AnalysisRole.Id, index28, "AnalysisRoleDomain.AnalysisRole");
                target.RelationshipIds.Add("AnalysisRoleId", row.AnalysisRole.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "AnalysisRoleDomain.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisRoleDomain").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisProgram is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisProgram, row.AnalysisProgram.Id, index23, "AnalysisRoleMap.AnalysisProgram");
                target.RelationshipIds.Add("AnalysisProgramId", row.AnalysisProgram.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisRoleMap").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRole, row.AnalysisRole.Id, index28, "AnalysisRoleRoute.AnalysisRole");
                target.RelationshipIds.Add("AnalysisRoleId", row.AnalysisRole.Id);
            }

            if (row.AnalysisRoleMap is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRoleMap, row.AnalysisRoleMap.Id, index30, "AnalysisRoleRoute.AnalysisRoleMap");
                target.RelationshipIds.Add("AnalysisRoleMapId", row.AnalysisRoleMap.Id);
            }

            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index48, "AnalysisRoleRoute.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisRoleRoute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisStatement, row.AnalysisStatement.Id, index36, "AnalysisScenario.AnalysisStatement");
                target.RelationshipIds.Add("AnalysisStatementId", row.AnalysisStatement.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisScenario.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Changes is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Changes, row.Changes.Id, index12, "AnalysisScenario.Changes");
                target.RelationshipIds.Add("ChangesId", row.Changes.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisScenario").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisArgument is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisArgument, row.AnalysisArgument.Id, index6, "AnalysisSelection.AnalysisArgument");
                target.RelationshipIds.Add("AnalysisArgumentId", row.AnalysisArgument.Id);
            }

            if (row.Role is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Role, row.Role.Id, index38, "AnalysisSelection.Role");
                target.RelationshipIds.Add("RoleId", row.Role.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisSelection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisSequence.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "AnalysisSequence.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisSequence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisSource.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "AnalysisSource.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisProgram is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisProgram, row.AnalysisProgram.Id, index23, "AnalysisStatement.AnalysisProgram");
                target.RelationshipIds.Add("AnalysisProgramId", row.AnalysisProgram.Id);
            }

            if (row.PreviousStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PreviousStatement, row.PreviousStatement.Id, index36, "AnalysisStatement.PreviousStatement");
                target.RelationshipIds.Add("PreviousStatementId", row.PreviousStatement.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisRoleRoute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRoleRoute, row.AnalysisRoleRoute.Id, index31, "AnalysisStrictReference.AnalysisRoleRoute");
                target.RelationshipIds.Add("AnalysisRoleRouteId", row.AnalysisRoleRoute.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisStrictReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("AnalysisSymbol").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.AnalysisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisExpression, row.AnalysisExpression.Id, index12, "AnalysisText.AnalysisExpression");
                target.RelationshipIds.Add("AnalysisExpressionId", row.AnalysisExpression.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisText").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("AnalysisType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyValue is not null)
                target.Values.Add("KeyValue", row.KeyValue);
            if (row.AnalysisRoleRoute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRoleRoute, row.AnalysisRoleRoute.Id, index31, "AnalysisUnknownIntegerKey.AnalysisRoleRoute");
                target.RelationshipIds.Add("AnalysisRoleRouteId", row.AnalysisRoleRoute.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisUnknownIntegerKey").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyValue is not null)
                target.Values.Add("KeyValue", row.KeyValue);
            if (row.AnalysisRoleRoute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRoleRoute, row.AnalysisRoleRoute.Id, index31, "AnalysisUnknownTextKey.AnalysisRoleRoute");
                target.RelationshipIds.Add("AnalysisRoleRouteId", row.AnalysisRoleRoute.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisUnknownTextKey").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRole, row.AnalysisRole.Id, index28, "AnalysisUnresolvedRole.AnalysisRole");
                target.RelationshipIds.Add("AnalysisRoleId", row.AnalysisRole.Id);
            }

            if (row.AnalysisRoleMap is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisRoleMap, row.AnalysisRoleMap.Id, index30, "AnalysisUnresolvedRole.AnalysisRoleMap");
                target.RelationshipIds.Add("AnalysisRoleMapId", row.AnalysisRoleMap.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisUnresolvedRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AnalysisApplication is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisApplication, row.AnalysisApplication.Id, index5, "AnalysisVariable.AnalysisApplication");
                target.RelationshipIds.Add("AnalysisApplicationId", row.AnalysisApplication.Id);
            }

            if (row.AnalysisSymbol is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalysisSymbol, row.AnalysisSymbol.Id, index38, "AnalysisVariable.AnalysisSymbol");
                target.RelationshipIds.Add("AnalysisSymbolId", row.AnalysisSymbol.Id);
            }

            instance.GetOrCreateEntityRecords("AnalysisVariable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefaultCulture is not null)
                target.Values.Add("DefaultCulture", row.DefaultCulture);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("AnalyticsModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConditionCombination is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionCombination, row.ConditionCombination.Id, index69, "AnyClause.ConditionCombination");
                target.RelationshipIds.Add("ConditionCombinationId", row.ConditionCombination.Id);
            }

            instance.GetOrCreateEntityRecords("AnyClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ArithmeticOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeId is not null)
                target.Values.Add("DataTypeId", row.DataTypeId);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.FormatString is not null)
                target.Values.Add("FormatString", row.FormatString);
            if (row.IsHidden is not null)
                target.Values.Add("IsHidden", row.IsHidden);
            if (row.IsKey is not null)
                target.Values.Add("IsKey", row.IsKey);
            if (row.IsNullable is not null)
                target.Values.Add("IsNullable", row.IsNullable);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SourceName is not null)
                target.Values.Add("SourceName", row.SourceName);
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index49, "Attribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "Attribute.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            if (row.DataCategory is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataCategory, row.DataCategory.Id, index76, "Attribute.DataCategory");
                target.RelationshipIds.Add("DataCategoryId", row.DataCategory.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "Attribute.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Attribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AttributeKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index48, "AttributePermission.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index121, "AttributePermission.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index175, "AttributePermission.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("AttributePermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.AttributeRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeRelationshipType, row.AttributeRelationshipType.Id, index52, "AttributeRelationship.AttributeRelationshipType");
                target.RelationshipIds.Add("AttributeRelationshipTypeId", row.AttributeRelationshipType.Id);
            }

            if (row.ChildAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ChildAttribute, row.ChildAttribute.Id, index48, "AttributeRelationship.ChildAttribute");
                target.RelationshipIds.Add("ChildAttributeId", row.ChildAttribute.Id);
            }

            if (row.ParentAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParentAttribute, row.ParentAttribute.Id, index48, "AttributeRelationship.ParentAttribute");
                target.RelationshipIds.Add("ParentAttributeId", row.ParentAttribute.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AttributeRelationshipType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AttributeSummarization").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index48, "AttributeTranslation.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index75, "AttributeTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index55))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index74, "AutomaticCrossFiltering.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            instance.GetOrCreateEntityRecords("AutomaticCrossFiltering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index56))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "AverageAggregateFunction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            instance.GetOrCreateEntityRecords("AverageAggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index57))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "AverageAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("AverageAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index58))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index74, "BidirectionalCrossFiltering.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            instance.GetOrCreateEntityRecords("BidirectionalCrossFiltering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index59))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CalendarDaySelection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index60))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index62, "CalendarMeasure.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index66, "CalendarMeasure.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "CalendarMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index167, "CalendarMeasure.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "CalendarMeasure.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index61))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Offset is not null)
                target.Values.Add("Offset", row.Offset);
            if (row.CalendarDaySelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarDaySelection, row.CalendarDaySelection.Id, index59, "CalendarPeriod.CalendarDaySelection");
                target.RelationshipIds.Add("CalendarDaySelectionId", row.CalendarDaySelection.Id);
            }

            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index66, "CalendarPeriod.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            if (row.PeriodLevel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PeriodLevel, row.PeriodLevel.Id, index97, "CalendarPeriod.PeriodLevel");
                target.RelationshipIds.Add("PeriodLevelId", row.PeriodLevel.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarPeriod").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index62))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CalendarResult").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index63))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index66, "CalendarToDate.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            if (row.PeriodLevel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PeriodLevel, row.PeriodLevel.Id, index97, "CalendarToDate.PeriodLevel");
                target.RelationshipIds.Add("PeriodLevelId", row.PeriodLevel.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarToDate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index64))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index62, "CalendarTotal.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarTotal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index65))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DayCount is not null)
                target.Values.Add("DayCount", row.DayCount);
            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index66, "CalendarTrailingWindow.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarTrailingWindow").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index66))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DayLevel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DayLevel, row.DayLevel.Id, index97, "CalendarWindow.DayLevel");
                target.RelationshipIds.Add("DayLevelId", row.DayLevel.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarWindow").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index67))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ComparisonOperator").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index68))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MeasureComparison is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureComparison, row.MeasureComparison.Id, index115, "ConditionalMeasure.MeasureComparison");
                target.RelationshipIds.Add("MeasureComparisonId", row.MeasureComparison.Id);
            }

            if (row.MeasureCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureCondition, row.MeasureCondition.Id, index116, "ConditionalMeasure.MeasureCondition");
                target.RelationshipIds.Add("MeasureConditionId", row.MeasureCondition.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "ConditionalMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.WhenFalse is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenFalse, row.WhenFalse.Id, index113, "ConditionalMeasure.WhenFalse");
                target.RelationshipIds.Add("WhenFalseId", row.WhenFalse.Id);
            }

            if (row.WhenMissing is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenMissing, row.WhenMissing.Id, index113, "ConditionalMeasure.WhenMissing");
                target.RelationshipIds.Add("WhenMissingId", row.WhenMissing.Id);
            }

            if (row.WhenTrue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenTrue, row.WhenTrue.Id, index113, "ConditionalMeasure.WhenTrue");
                target.RelationshipIds.Add("WhenTrueId", row.WhenTrue.Id);
            }

            instance.GetOrCreateEntityRecords("ConditionalMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index69))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ConditionCombination").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index70))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarDaySelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarDaySelection, row.CalendarDaySelection.Id, index59, "CorrespondingCalendarDay.CalendarDaySelection");
                target.RelationshipIds.Add("CalendarDaySelectionId", row.CalendarDaySelection.Id);
            }

            instance.GetOrCreateEntityRecords("CorrespondingCalendarDay").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index71))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "CountAggregateFunction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            instance.GetOrCreateEntityRecords("CountAggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index72))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "CountAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("CountAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index73))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "CountDistinctAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("CountDistinctAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index74))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CrossFilterDirection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index75))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalyticsModel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index45, "Culture.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            instance.GetOrCreateEntityRecords("Culture").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index76))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DataCategory").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index77))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index169, "DataMiningRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("DataMiningRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index78))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DataProvider").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index79))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConnectionReference is not null)
                target.Values.Add("ConnectionReference", row.ConnectionReference);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalyticsModel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index45, "DataSource.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            if (row.DataProvider is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataProvider, row.DataProvider.Id, index78, "DataSource.DataProvider");
                target.RelationshipIds.Add("DataProviderId", row.DataProvider.Id);
            }

            if (row.DataSourceKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataSourceKind, row.DataSourceKind.Id, index80, "DataSource.DataSourceKind");
                target.RelationshipIds.Add("DataSourceKindId", row.DataSourceKind.Id);
            }

            instance.GetOrCreateEntityRecords("DataSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index80))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("DataSourceKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index81))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "DefaultAttributeSummary.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("DefaultAttributeSummary").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index82))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index121, "DenyMetadataAccess.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            instance.GetOrCreateEntityRecords("DenyMetadataAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index83))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "DenyModelAccess.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("DenyModelAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index84))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "DescendingPopulationOrder.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("DescendingPopulationOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index85))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index184, "DimensionTable.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index86))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "DistinctCountAggregateFunction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            instance.GetOrCreateEntityRecords("DistinctCountAggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index87))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "DoNotSummarizeAttribute.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("DoNotSummarizeAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index88))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ExplicitFilterPath").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index89))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index169, "FactRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("FactRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index90))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index184, "FactTable.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("FactTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index91))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index62, "FirstCalendarDay.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("FirstCalendarDay").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index92))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index62, "FirstPresentCalendarObservation.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("FirstPresentCalendarObservation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index93))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeRelationshipType, row.AttributeRelationshipType.Id, index52, "FlexibleAttributeRelationship.AttributeRelationshipType");
                target.RelationshipIds.Add("AttributeRelationshipTypeId", row.AttributeRelationshipType.Id);
            }

            instance.GetOrCreateEntityRecords("FlexibleAttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index94))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index172, "GroupRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("GroupRoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index95))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DisplayFolder is not null)
                target.Values.Add("DisplayFolder", row.DisplayFolder);
            if (row.IsHidden is not null)
                target.Values.Add("IsHidden", row.IsHidden);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index96, "Hierarchy.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "Hierarchy.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Hierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index96))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("HierarchyKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index97))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index48, "HierarchyLevel.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index95, "HierarchyLevel.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            instance.GetOrCreateEntityRecords("HierarchyLevel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index98))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index75, "HierarchyTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index95, "HierarchyTranslation.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            instance.GetOrCreateEntityRecords("HierarchyTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index99))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index121, "InheritMetadataAccess.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            instance.GetOrCreateEntityRecords("InheritMetadataAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index100))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index184, "InputTable.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("InputTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index101))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index49, "KeyAttribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            instance.GetOrCreateEntityRecords("KeyAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index102))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "KeyedMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index167, "KeyedMeasure.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "KeyedMeasure.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index103))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyedMeasure, row.KeyedMeasure.Id, index102, "KeyedMeasureAverage.KeyedMeasure");
                target.RelationshipIds.Add("KeyedMeasureId", row.KeyedMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "KeyedMeasureAverage.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasureAverage").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index104))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyedMeasure, row.KeyedMeasure.Id, index102, "KeyedMeasureRank.KeyedMeasure");
                target.RelationshipIds.Add("KeyedMeasureId", row.KeyedMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "KeyedMeasureRank.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasureRank").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index105))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyedMeasure, row.KeyedMeasure.Id, index102, "KeyedMeasureSum.KeyedMeasure");
                target.RelationshipIds.Add("KeyedMeasureId", row.KeyedMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "KeyedMeasureSum.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasureSum").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index106))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index62, "LastCalendarDay.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("LastCalendarDay").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index107))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index62, "LastPresentCalendarObservation.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("LastPresentCalendarObservation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index108))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index168, "ManyToManyCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("ManyToManyCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index109))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index169, "ManyToManyRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("ManyToManyRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index110))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index168, "ManyToOneCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("ManyToOneCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index111))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "MaximumAggregateFunction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            instance.GetOrCreateEntityRecords("MaximumAggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index112))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "MaximumAttributeValue.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("MaximumAttributeValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index113))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeId is not null)
                target.Values.Add("DataTypeId", row.DataTypeId);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DisplayFolder is not null)
                target.Values.Add("DisplayFolder", row.DisplayFolder);
            if (row.FormatString is not null)
                target.Values.Add("FormatString", row.FormatString);
            if (row.IsHidden is not null)
                target.Values.Add("IsHidden", row.IsHidden);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "Measure.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            if (row.SourceAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceAttribute, row.SourceAttribute.Id, index48, "Measure.SourceAttribute");
                target.RelationshipIds.Add("SourceAttributeId", row.SourceAttribute.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "Measure.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Measure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index114))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index47, "MeasureArithmetic.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            if (row.LeftMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LeftMeasure, row.LeftMeasure.Id, index113, "MeasureArithmetic.LeftMeasure");
                target.RelationshipIds.Add("LeftMeasureId", row.LeftMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "MeasureArithmetic.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.MissingOperandPolicy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MissingOperandPolicy, row.MissingOperandPolicy.Id, index124, "MeasureArithmetic.MissingOperandPolicy");
                target.RelationshipIds.Add("MissingOperandPolicyId", row.MissingOperandPolicy.Id);
            }

            if (row.RightMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RightMeasure, row.RightMeasure.Id, index113, "MeasureArithmetic.RightMeasure");
                target.RelationshipIds.Add("RightMeasureId", row.RightMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureArithmetic").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index115))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "MeasureComparison.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            if (row.LeftMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LeftMeasure, row.LeftMeasure.Id, index113, "MeasureComparison.LeftMeasure");
                target.RelationshipIds.Add("LeftMeasureId", row.LeftMeasure.Id);
            }

            if (row.RightMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RightMeasure, row.RightMeasure.Id, index113, "MeasureComparison.RightMeasure");
                target.RelationshipIds.Add("RightMeasureId", row.RightMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureComparison").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index116))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConditionCombination is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionCombination, row.ConditionCombination.Id, index69, "MeasureCondition.ConditionCombination");
                target.RelationshipIds.Add("ConditionCombinationId", row.ConditionCombination.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureCondition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index117))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Negated is not null)
                target.Values.Add("Negated", row.Negated);
            if (row.MeasureComparison is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureComparison, row.MeasureComparison.Id, index115, "MeasureConditionComparison.MeasureComparison");
                target.RelationshipIds.Add("MeasureComparisonId", row.MeasureComparison.Id);
            }

            if (row.MeasureCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureCondition, row.MeasureCondition.Id, index116, "MeasureConditionComparison.MeasureCondition");
                target.RelationshipIds.Add("MeasureConditionId", row.MeasureCondition.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureConditionComparison").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index118))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MeasureCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureCondition, row.MeasureCondition.Id, index116, "MeasureConditionPresence.MeasureCondition");
                target.RelationshipIds.Add("MeasureConditionId", row.MeasureCondition.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "MeasureConditionPresence.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PresenceExpectation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PresenceExpectation, row.PresenceExpectation.Id, index153, "MeasureConditionPresence.PresenceExpectation");
                target.RelationshipIds.Add("PresenceExpectationId", row.PresenceExpectation.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureConditionPresence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index119))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IntegerValue is not null)
                target.Values.Add("IntegerValue", row.IntegerValue);
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "MeasureConstant.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureConstant").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index120))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index75, "MeasureTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "MeasureTranslation.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index121))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MetadataPermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index122))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "MinimumAggregateFunction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            instance.GetOrCreateEntityRecords("MinimumAggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index123))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "MinimumAttributeValue.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("MinimumAttributeValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index124))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MissingOperandPolicy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index125))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PresenceExpectation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PresenceExpectation, row.PresenceExpectation.Id, index153, "MissingValue.PresenceExpectation");
                target.RelationshipIds.Add("PresenceExpectationId", row.PresenceExpectation.Id);
            }

            instance.GetOrCreateEntityRecords("MissingValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index126))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ModelPermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index127))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index47, "Multiplication.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Multiplication").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index128))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index96, "NaturalHierarchy.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            instance.GetOrCreateEntityRecords("NaturalHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index129))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "NumericEquality.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericEquality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index130))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "NumericGreaterOrEqual.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericGreaterOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index131))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "NumericGreaterThan.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericGreaterThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index132))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "NumericInequality.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericInequality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index133))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "NumericLessOrEqual.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericLessOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index134))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index67, "NumericLessThan.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericLessThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index135))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index168, "OneToManyCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("OneToManyCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index136))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index168, "OneToOneCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("OneToOneCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index137))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index49, "ParentAttribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            instance.GetOrCreateEntityRecords("ParentAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index138))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalyticsModel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index45, "Perspective.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            instance.GetOrCreateEntityRecords("Perspective").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index139))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index48, "PerspectiveAttribute.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index138, "PerspectiveAttribute.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index140))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index95, "PerspectiveHierarchy.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index138, "PerspectiveHierarchy.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index141))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PerspectiveMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index138, "PerspectiveMeasure.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index142))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index138, "PerspectiveTable.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "PerspectiveTable.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index143))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index75, "PerspectiveTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index138, "PerspectiveTranslation.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index144))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Occurrences is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Occurrences, row.Occurrences.Id, index113, "Population.Occurrences");
                target.RelationshipIds.Add("OccurrencesId", row.Occurrences.Id);
            }

            instance.GetOrCreateEntityRecords("Population").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index145))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Position is not null)
                target.Values.Add("Position", row.Position);
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PopulationItem.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "PopulationItem.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "PopulationItem.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index146))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Offset is not null)
                target.Values.Add("Offset", row.Offset);
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PopulationOffset.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "PopulationOffset.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "PopulationOffset.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationOffset").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index147))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index144, "PopulationOrder.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.SortMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortMeasure, row.SortMeasure.Id, index113, "PopulationOrder.SortMeasure");
                target.RelationshipIds.Add("SortMeasureId", row.SortMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index148))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PopulationPosition.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "PopulationPosition.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationPosition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index149))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PopulationRank.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "PopulationRank.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationRank").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index150))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index144, "PopulationRole.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index167, "PopulationRole.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index151))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PopulationSum.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index144, "PopulationSum.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "PopulationSum.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationSum").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index152))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "PopulationTotal.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index144, "PopulationTotal.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "PopulationTotal.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationTotal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index153))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("PresenceExpectation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index154))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PresenceExpectation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PresenceExpectation, row.PresenceExpectation.Id, index153, "PresentValue.PresenceExpectation");
                target.RelationshipIds.Add("PresenceExpectationId", row.PresenceExpectation.Id);
            }

            instance.GetOrCreateEntityRecords("PresentValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index155))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleReading is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleReading, row.RoleReading.Id, index173, "PreviousRoleMeasure.RoleReading");
                target.RelationshipIds.Add("RoleReadingId", row.RoleReading.Id);
            }

            instance.GetOrCreateEntityRecords("PreviousRoleMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index156))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MissingOperandPolicy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MissingOperandPolicy, row.MissingOperandPolicy.Id, index124, "PropagateMissingOperands.MissingOperandPolicy");
                target.RelationshipIds.Add("MissingOperandPolicyId", row.MissingOperandPolicy.Id);
            }

            instance.GetOrCreateEntityRecords("PropagateMissingOperands").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index157))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DenominatorMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DenominatorMeasure, row.DenominatorMeasure.Id, index113, "RatioMeasure.DenominatorMeasure");
                target.RelationshipIds.Add("DenominatorMeasureId", row.DenominatorMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "RatioMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.NumeratorMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NumeratorMeasure, row.NumeratorMeasure.Id, index113, "RatioMeasure.NumeratorMeasure");
                target.RelationshipIds.Add("NumeratorMeasureId", row.NumeratorMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("RatioMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index158))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "ReadAndRefreshModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("ReadAndRefreshModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index159))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index121, "ReadMetadata.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            instance.GetOrCreateEntityRecords("ReadMetadata").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index160))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "ReadModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("ReadModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index161))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index169, "ReferencedRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("ReferencedRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index162))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ReferentialIntegrityGuarantee").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index163))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "RefreshModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("RefreshModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index164))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index49, "RegularAttribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            instance.GetOrCreateEntityRecords("RegularAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index165))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index169, "RegularRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("RegularRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index166))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataSourceKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataSourceKind, row.DataSourceKind.Id, index80, "RelationalSource.DataSourceKind");
                target.RelationshipIds.Add("DataSourceKindId", row.DataSourceKind.Id);
            }

            instance.GetOrCreateEntityRecords("RelationalSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index167))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index74, "Relationship.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            if (row.ExplicitFilterPath is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExplicitFilterPath, row.ExplicitFilterPath.Id, index88, "Relationship.ExplicitFilterPath");
                target.RelationshipIds.Add("ExplicitFilterPathId", row.ExplicitFilterPath.Id);
            }

            if (row.FromAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromAttribute, row.FromAttribute.Id, index48, "Relationship.FromAttribute");
                target.RelationshipIds.Add("FromAttributeId", row.FromAttribute.Id);
            }

            if (row.FromTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromTable, row.FromTable.Id, index183, "Relationship.FromTable");
                target.RelationshipIds.Add("FromTableId", row.FromTable.Id);
            }

            if (row.GranularityAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GranularityAttribute, row.GranularityAttribute.Id, index48, "Relationship.GranularityAttribute");
                target.RelationshipIds.Add("GranularityAttributeId", row.GranularityAttribute.Id);
            }

            if (row.IntermediateTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IntermediateTable, row.IntermediateTable.Id, index183, "Relationship.IntermediateTable");
                target.RelationshipIds.Add("IntermediateTableId", row.IntermediateTable.Id);
            }

            if (row.ReferentialIntegrityGuarantee is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ReferentialIntegrityGuarantee, row.ReferentialIntegrityGuarantee.Id, index162, "Relationship.ReferentialIntegrityGuarantee");
                target.RelationshipIds.Add("ReferentialIntegrityGuaranteeId", row.ReferentialIntegrityGuarantee.Id);
            }

            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index168, "Relationship.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index169, "Relationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            if (row.ToAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ToAttribute, row.ToAttribute.Id, index48, "Relationship.ToAttribute");
                target.RelationshipIds.Add("ToAttributeId", row.ToAttribute.Id);
            }

            if (row.ToTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ToTable, row.ToTable.Id, index183, "Relationship.ToTable");
                target.RelationshipIds.Add("ToTableId", row.ToTable.Id);
            }

            instance.GetOrCreateEntityRecords("Relationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index168))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RelationshipCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index169))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RelationshipKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index170))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeRelationshipType, row.AttributeRelationshipType.Id, index52, "RigidAttributeRelationship.AttributeRelationshipType");
                target.RelationshipIds.Add("AttributeRelationshipTypeId", row.AttributeRelationshipType.Id);
            }

            instance.GetOrCreateEntityRecords("RigidAttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index171))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MemberName is not null)
                target.Values.Add("MemberName", row.MemberName);
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index172, "RoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index175, "RoleMember.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("RoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index172))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RoleMemberKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index173))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "RoleReading.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index167, "RoleReading.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index113, "RoleReading.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("RoleReading").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index174))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "RoleReduction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            if (row.RoleReading is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleReading, row.RoleReading.Id, index173, "RoleReduction.RoleReading");
                target.RelationshipIds.Add("RoleReadingId", row.RoleReading.Id);
            }

            instance.GetOrCreateEntityRecords("RoleReduction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index175))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalyticsModel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index45, "SecurityRole.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index126, "SecurityRole.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("SecurityRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index176))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index147, "SelectedPopulationOrder.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("SelectedPopulationOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index177))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index113, "SelectedPopulationReading.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("SelectedPopulationReading").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index178))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleReading is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleReading, row.RoleReading.Id, index173, "SelectedRoleMeasure.RoleReading");
                target.RelationshipIds.Add("RoleReadingId", row.RoleReading.Id);
            }

            instance.GetOrCreateEntityRecords("SelectedRoleMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index179))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.SortAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortAttribute, row.SortAttribute.Id, index48, "SortByAttribute.SortAttribute");
                target.RelationshipIds.Add("SortAttributeId", row.SortAttribute.Id);
            }

            if (row.SourceAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceAttribute, row.SourceAttribute.Id, index48, "SortByAttribute.SourceAttribute");
                target.RelationshipIds.Add("SourceAttributeId", row.SourceAttribute.Id);
            }

            instance.GetOrCreateEntityRecords("SortByAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index180))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index47, "Subtraction.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Subtraction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index181))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AggregateFunction, row.AggregateFunction.Id, index2, "SumAggregateFunction.AggregateFunction");
                target.RelationshipIds.Add("AggregateFunctionId", row.AggregateFunction.Id);
            }

            instance.GetOrCreateEntityRecords("SumAggregateFunction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index182))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index53, "SumAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("SumAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index183))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DisplayFolder is not null)
                target.Values.Add("DisplayFolder", row.DisplayFolder);
            if (row.IsHidden is not null)
                target.Values.Add("IsHidden", row.IsHidden);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.AnalyticsModel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index45, "Table.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            if (row.DataCategory is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataCategory, row.DataCategory.Id, index76, "Table.DataCategory");
                target.RelationshipIds.Add("DataCategoryId", row.DataCategory.Id);
            }

            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index184, "Table.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("Table").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index184))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("TableKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index185))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index121, "TablePermission.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index175, "TablePermission.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "TablePermission.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("TablePermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index186))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index75, "TableTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index183, "TableTranslation.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("TableTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index187))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MemberCount is not null)
                target.Values.Add("MemberCount", row.MemberCount);
            if (row.RoleReduction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleReduction, row.RoleReduction.Id, index174, "TopRoleMembers.RoleReduction");
                target.RelationshipIds.Add("RoleReductionId", row.RoleReduction.Id);
            }

            if (row.SortMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortMeasure, row.SortMeasure.Id, index113, "TopRoleMembers.SortMeasure");
                target.RelationshipIds.Add("SortMeasureId", row.SortMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("TopRoleMembers").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index188))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MissingOperandPolicy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MissingOperandPolicy, row.MissingOperandPolicy.Id, index124, "TreatMissingOperandsAsZero.MissingOperandPolicy");
                target.RelationshipIds.Add("MissingOperandPolicyId", row.MissingOperandPolicy.Id);
            }

            instance.GetOrCreateEntityRecords("TreatMissingOperandsAsZero").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index189))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index74, "UnidirectionalCrossFiltering.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            instance.GetOrCreateEntityRecords("UnidirectionalCrossFiltering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index190))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index96, "UnnaturalHierarchy.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            instance.GetOrCreateEntityRecords("UnnaturalHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index191))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index96, "UnspecifiedHierarchyStructure.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            instance.GetOrCreateEntityRecords("UnspecifiedHierarchyStructure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index192))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index172, "UserRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("UserRoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index193))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarDaySelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarDaySelection, row.CalendarDaySelection.Id, index59, "WholeCalendarPeriod.CalendarDaySelection");
                target.RelationshipIds.Add("CalendarDaySelectionId", row.CalendarDaySelection.Id);
            }

            instance.GetOrCreateEntityRecords("WholeCalendarPeriod").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index194))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index172, "WindowsGroupRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("WindowsGroupRoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index195))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index172, "WindowsUserRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("WindowsUserRoleMember").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}