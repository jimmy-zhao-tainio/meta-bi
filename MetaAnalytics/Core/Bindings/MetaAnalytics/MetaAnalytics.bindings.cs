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

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnalyticsModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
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
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AnyClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnyClause"))
        {
            var row = new global::MetaAnalytics.AnyClause
            {
                Id = source.Id
            };
            typed.AnyClauseList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ArithmeticOperation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ArithmeticOperation"))
        {
            var row = new global::MetaAnalytics.ArithmeticOperation
            {
                Id = source.Id
            };
            typed.ArithmeticOperationList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Attribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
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
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeKind"))
        {
            var row = new global::MetaAnalytics.AttributeKind
            {
                Id = source.Id
            };
            typed.AttributeKindList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributePermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributePermission"))
        {
            var row = new global::MetaAnalytics.AttributePermission
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributePermissionList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationship"))
        {
            var row = new global::MetaAnalytics.AttributeRelationship
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributeRelationshipList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeRelationshipType>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationshipType"))
        {
            var row = new global::MetaAnalytics.AttributeRelationshipType
            {
                Id = source.Id
            };
            typed.AttributeRelationshipTypeList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeSummarization>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeSummarization"))
        {
            var row = new global::MetaAnalytics.AttributeSummarization
            {
                Id = source.Id
            };
            typed.AttributeSummarizationList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AttributeTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeTranslation"))
        {
            var row = new global::MetaAnalytics.AttributeTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributeTranslationList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AutomaticCrossFiltering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AutomaticCrossFiltering"))
        {
            var row = new global::MetaAnalytics.AutomaticCrossFiltering
            {
                Id = source.Id
            };
            typed.AutomaticCrossFilteringList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AverageAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAggregateFunction"))
        {
            var row = new global::MetaAnalytics.AverageAggregateFunction
            {
                Id = source.Id
            };
            typed.AverageAggregateFunctionList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.AverageAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAttributeValues"))
        {
            var row = new global::MetaAnalytics.AverageAttributeValues
            {
                Id = source.Id
            };
            typed.AverageAttributeValuesList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.BidirectionalCrossFiltering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BidirectionalCrossFiltering"))
        {
            var row = new global::MetaAnalytics.BidirectionalCrossFiltering
            {
                Id = source.Id
            };
            typed.BidirectionalCrossFilteringList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarDaySelection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarDaySelection"))
        {
            var row = new global::MetaAnalytics.CalendarDaySelection
            {
                Id = source.Id
            };
            typed.CalendarDaySelectionList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarMeasure"))
        {
            var row = new global::MetaAnalytics.CalendarMeasure
            {
                Id = source.Id
            };
            typed.CalendarMeasureList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarPeriod>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarPeriod"))
        {
            var row = new global::MetaAnalytics.CalendarPeriod
            {
                Id = source.Id
            };
            row.Offset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Offset");
            typed.CalendarPeriodList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarResult>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarResult"))
        {
            var row = new global::MetaAnalytics.CalendarResult
            {
                Id = source.Id
            };
            typed.CalendarResultList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarToDate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarToDate"))
        {
            var row = new global::MetaAnalytics.CalendarToDate
            {
                Id = source.Id
            };
            typed.CalendarToDateList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarTotal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTotal"))
        {
            var row = new global::MetaAnalytics.CalendarTotal
            {
                Id = source.Id
            };
            typed.CalendarTotalList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarTrailingWindow>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTrailingWindow"))
        {
            var row = new global::MetaAnalytics.CalendarTrailingWindow
            {
                Id = source.Id
            };
            row.DayCount = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DayCount");
            typed.CalendarTrailingWindowList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CalendarWindow>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarWindow"))
        {
            var row = new global::MetaAnalytics.CalendarWindow
            {
                Id = source.Id
            };
            typed.CalendarWindowList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ComparisonOperator>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ComparisonOperator"))
        {
            var row = new global::MetaAnalytics.ComparisonOperator
            {
                Id = source.Id
            };
            typed.ComparisonOperatorList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ConditionalMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionalMeasure"))
        {
            var row = new global::MetaAnalytics.ConditionalMeasure
            {
                Id = source.Id
            };
            typed.ConditionalMeasureList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ConditionCombination>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionCombination"))
        {
            var row = new global::MetaAnalytics.ConditionCombination
            {
                Id = source.Id
            };
            typed.ConditionCombinationList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CorrespondingCalendarDay>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorrespondingCalendarDay"))
        {
            var row = new global::MetaAnalytics.CorrespondingCalendarDay
            {
                Id = source.Id
            };
            typed.CorrespondingCalendarDayList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CountAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAggregateFunction"))
        {
            var row = new global::MetaAnalytics.CountAggregateFunction
            {
                Id = source.Id
            };
            typed.CountAggregateFunctionList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CountAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAttributeValues"))
        {
            var row = new global::MetaAnalytics.CountAttributeValues
            {
                Id = source.Id
            };
            typed.CountAttributeValuesList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CountDistinctAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountDistinctAttributeValues"))
        {
            var row = new global::MetaAnalytics.CountDistinctAttributeValues
            {
                Id = source.Id
            };
            typed.CountDistinctAttributeValuesList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.CrossFilterDirection>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CrossFilterDirection"))
        {
            var row = new global::MetaAnalytics.CrossFilterDirection
            {
                Id = source.Id
            };
            typed.CrossFilterDirectionList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Culture>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Culture"))
        {
            var row = new global::MetaAnalytics.Culture
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.CultureList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataCategory>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataCategory"))
        {
            var row = new global::MetaAnalytics.DataCategory
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DataCategoryList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataMiningRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataMiningRelationship"))
        {
            var row = new global::MetaAnalytics.DataMiningRelationship
            {
                Id = source.Id
            };
            typed.DataMiningRelationshipList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataProvider>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataProvider"))
        {
            var row = new global::MetaAnalytics.DataProvider
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DataProviderList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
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
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DataSourceKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataSourceKind"))
        {
            var row = new global::MetaAnalytics.DataSourceKind
            {
                Id = source.Id
            };
            typed.DataSourceKindList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DefaultAttributeSummary>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DefaultAttributeSummary"))
        {
            var row = new global::MetaAnalytics.DefaultAttributeSummary
            {
                Id = source.Id
            };
            typed.DefaultAttributeSummaryList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DenyMetadataAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyMetadataAccess"))
        {
            var row = new global::MetaAnalytics.DenyMetadataAccess
            {
                Id = source.Id
            };
            typed.DenyMetadataAccessList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DenyModelAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyModelAccess"))
        {
            var row = new global::MetaAnalytics.DenyModelAccess
            {
                Id = source.Id
            };
            typed.DenyModelAccessList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DescendingPopulationOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DescendingPopulationOrder"))
        {
            var row = new global::MetaAnalytics.DescendingPopulationOrder
            {
                Id = source.Id
            };
            typed.DescendingPopulationOrderList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DimensionTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionTable"))
        {
            var row = new global::MetaAnalytics.DimensionTable
            {
                Id = source.Id
            };
            typed.DimensionTableList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DistinctCountAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctCountAggregateFunction"))
        {
            var row = new global::MetaAnalytics.DistinctCountAggregateFunction
            {
                Id = source.Id
            };
            typed.DistinctCountAggregateFunctionList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.DoNotSummarizeAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DoNotSummarizeAttribute"))
        {
            var row = new global::MetaAnalytics.DoNotSummarizeAttribute
            {
                Id = source.Id
            };
            typed.DoNotSummarizeAttributeList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ExplicitFilterPath>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExplicitFilterPath"))
        {
            var row = new global::MetaAnalytics.ExplicitFilterPath
            {
                Id = source.Id
            };
            typed.ExplicitFilterPathList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FactRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactRelationship"))
        {
            var row = new global::MetaAnalytics.FactRelationship
            {
                Id = source.Id
            };
            typed.FactRelationshipList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FactTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactTable"))
        {
            var row = new global::MetaAnalytics.FactTable
            {
                Id = source.Id
            };
            typed.FactTableList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FirstCalendarDay>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstCalendarDay"))
        {
            var row = new global::MetaAnalytics.FirstCalendarDay
            {
                Id = source.Id
            };
            typed.FirstCalendarDayList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FirstPresentCalendarObservation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstPresentCalendarObservation"))
        {
            var row = new global::MetaAnalytics.FirstPresentCalendarObservation
            {
                Id = source.Id
            };
            typed.FirstPresentCalendarObservationList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.FlexibleAttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FlexibleAttributeRelationship"))
        {
            var row = new global::MetaAnalytics.FlexibleAttributeRelationship
            {
                Id = source.Id
            };
            typed.FlexibleAttributeRelationshipList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.GroupRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupRoleMember"))
        {
            var row = new global::MetaAnalytics.GroupRoleMember
            {
                Id = source.Id
            };
            typed.GroupRoleMemberList.Add(row);
            index54.Add(source.Id, row);
        }

        var index55 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Hierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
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
            index55.Add(source.Id, row);
        }

        var index56 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.HierarchyKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyKind"))
        {
            var row = new global::MetaAnalytics.HierarchyKind
            {
                Id = source.Id
            };
            typed.HierarchyKindList.Add(row);
            index56.Add(source.Id, row);
        }

        var index57 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.HierarchyLevel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyLevel"))
        {
            var row = new global::MetaAnalytics.HierarchyLevel
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.HierarchyLevelList.Add(row);
            index57.Add(source.Id, row);
        }

        var index58 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.HierarchyTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyTranslation"))
        {
            var row = new global::MetaAnalytics.HierarchyTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.HierarchyTranslationList.Add(row);
            index58.Add(source.Id, row);
        }

        var index59 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.InheritMetadataAccess>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InheritMetadataAccess"))
        {
            var row = new global::MetaAnalytics.InheritMetadataAccess
            {
                Id = source.Id
            };
            typed.InheritMetadataAccessList.Add(row);
            index59.Add(source.Id, row);
        }

        var index60 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyAttribute"))
        {
            var row = new global::MetaAnalytics.KeyAttribute
            {
                Id = source.Id
            };
            typed.KeyAttributeList.Add(row);
            index60.Add(source.Id, row);
        }

        var index61 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasure"))
        {
            var row = new global::MetaAnalytics.KeyedMeasure
            {
                Id = source.Id
            };
            typed.KeyedMeasureList.Add(row);
            index61.Add(source.Id, row);
        }

        var index62 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasureAverage>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureAverage"))
        {
            var row = new global::MetaAnalytics.KeyedMeasureAverage
            {
                Id = source.Id
            };
            typed.KeyedMeasureAverageList.Add(row);
            index62.Add(source.Id, row);
        }

        var index63 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasureRank>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureRank"))
        {
            var row = new global::MetaAnalytics.KeyedMeasureRank
            {
                Id = source.Id
            };
            typed.KeyedMeasureRankList.Add(row);
            index63.Add(source.Id, row);
        }

        var index64 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.KeyedMeasureSum>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureSum"))
        {
            var row = new global::MetaAnalytics.KeyedMeasureSum
            {
                Id = source.Id
            };
            typed.KeyedMeasureSumList.Add(row);
            index64.Add(source.Id, row);
        }

        var index65 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.LastCalendarDay>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastCalendarDay"))
        {
            var row = new global::MetaAnalytics.LastCalendarDay
            {
                Id = source.Id
            };
            typed.LastCalendarDayList.Add(row);
            index65.Add(source.Id, row);
        }

        var index66 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.LastPresentCalendarObservation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastPresentCalendarObservation"))
        {
            var row = new global::MetaAnalytics.LastPresentCalendarObservation
            {
                Id = source.Id
            };
            typed.LastPresentCalendarObservationList.Add(row);
            index66.Add(source.Id, row);
        }

        var index67 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ManyToManyCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyCardinality"))
        {
            var row = new global::MetaAnalytics.ManyToManyCardinality
            {
                Id = source.Id
            };
            typed.ManyToManyCardinalityList.Add(row);
            index67.Add(source.Id, row);
        }

        var index68 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ManyToManyRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyRelationship"))
        {
            var row = new global::MetaAnalytics.ManyToManyRelationship
            {
                Id = source.Id
            };
            typed.ManyToManyRelationshipList.Add(row);
            index68.Add(source.Id, row);
        }

        var index69 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ManyToOneCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToOneCardinality"))
        {
            var row = new global::MetaAnalytics.ManyToOneCardinality
            {
                Id = source.Id
            };
            typed.ManyToOneCardinalityList.Add(row);
            index69.Add(source.Id, row);
        }

        var index70 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MaximumAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAggregateFunction"))
        {
            var row = new global::MetaAnalytics.MaximumAggregateFunction
            {
                Id = source.Id
            };
            typed.MaximumAggregateFunctionList.Add(row);
            index70.Add(source.Id, row);
        }

        var index71 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MaximumAttributeValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAttributeValue"))
        {
            var row = new global::MetaAnalytics.MaximumAttributeValue
            {
                Id = source.Id
            };
            typed.MaximumAttributeValueList.Add(row);
            index71.Add(source.Id, row);
        }

        var index72 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Measure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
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
            index72.Add(source.Id, row);
        }

        var index73 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureArithmetic>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureArithmetic"))
        {
            var row = new global::MetaAnalytics.MeasureArithmetic
            {
                Id = source.Id
            };
            typed.MeasureArithmeticList.Add(row);
            index73.Add(source.Id, row);
        }

        var index74 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureComparison>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureComparison"))
        {
            var row = new global::MetaAnalytics.MeasureComparison
            {
                Id = source.Id
            };
            typed.MeasureComparisonList.Add(row);
            index74.Add(source.Id, row);
        }

        var index75 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureCondition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureCondition"))
        {
            var row = new global::MetaAnalytics.MeasureCondition
            {
                Id = source.Id
            };
            typed.MeasureConditionList.Add(row);
            index75.Add(source.Id, row);
        }

        var index76 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureConditionComparison>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionComparison"))
        {
            var row = new global::MetaAnalytics.MeasureConditionComparison
            {
                Id = source.Id
            };
            row.Negated = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Negated");
            typed.MeasureConditionComparisonList.Add(row);
            index76.Add(source.Id, row);
        }

        var index77 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureConditionPresence>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionPresence"))
        {
            var row = new global::MetaAnalytics.MeasureConditionPresence
            {
                Id = source.Id
            };
            typed.MeasureConditionPresenceList.Add(row);
            index77.Add(source.Id, row);
        }

        var index78 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureConstant>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConstant"))
        {
            var row = new global::MetaAnalytics.MeasureConstant
            {
                Id = source.Id
            };
            row.IntegerValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "IntegerValue");
            typed.MeasureConstantList.Add(row);
            index78.Add(source.Id, row);
        }

        var index79 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MeasureTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureTranslation"))
        {
            var row = new global::MetaAnalytics.MeasureTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.MeasureTranslationList.Add(row);
            index79.Add(source.Id, row);
        }

        var index80 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MetadataPermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MetadataPermission"))
        {
            var row = new global::MetaAnalytics.MetadataPermission
            {
                Id = source.Id
            };
            typed.MetadataPermissionList.Add(row);
            index80.Add(source.Id, row);
        }

        var index81 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MinimumAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAggregateFunction"))
        {
            var row = new global::MetaAnalytics.MinimumAggregateFunction
            {
                Id = source.Id
            };
            typed.MinimumAggregateFunctionList.Add(row);
            index81.Add(source.Id, row);
        }

        var index82 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MinimumAttributeValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAttributeValue"))
        {
            var row = new global::MetaAnalytics.MinimumAttributeValue
            {
                Id = source.Id
            };
            typed.MinimumAttributeValueList.Add(row);
            index82.Add(source.Id, row);
        }

        var index83 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MissingOperandPolicy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingOperandPolicy"))
        {
            var row = new global::MetaAnalytics.MissingOperandPolicy
            {
                Id = source.Id
            };
            typed.MissingOperandPolicyList.Add(row);
            index83.Add(source.Id, row);
        }

        var index84 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.MissingValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingValue"))
        {
            var row = new global::MetaAnalytics.MissingValue
            {
                Id = source.Id
            };
            typed.MissingValueList.Add(row);
            index84.Add(source.Id, row);
        }

        var index85 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ModelPermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ModelPermission"))
        {
            var row = new global::MetaAnalytics.ModelPermission
            {
                Id = source.Id
            };
            typed.ModelPermissionList.Add(row);
            index85.Add(source.Id, row);
        }

        var index86 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Multiplication>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Multiplication"))
        {
            var row = new global::MetaAnalytics.Multiplication
            {
                Id = source.Id
            };
            typed.MultiplicationList.Add(row);
            index86.Add(source.Id, row);
        }

        var index87 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NaturalHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NaturalHierarchy"))
        {
            var row = new global::MetaAnalytics.NaturalHierarchy
            {
                Id = source.Id
            };
            typed.NaturalHierarchyList.Add(row);
            index87.Add(source.Id, row);
        }

        var index88 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericEquality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericEquality"))
        {
            var row = new global::MetaAnalytics.NumericEquality
            {
                Id = source.Id
            };
            typed.NumericEqualityList.Add(row);
            index88.Add(source.Id, row);
        }

        var index89 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericGreaterOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterOrEqual"))
        {
            var row = new global::MetaAnalytics.NumericGreaterOrEqual
            {
                Id = source.Id
            };
            typed.NumericGreaterOrEqualList.Add(row);
            index89.Add(source.Id, row);
        }

        var index90 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericGreaterThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterThan"))
        {
            var row = new global::MetaAnalytics.NumericGreaterThan
            {
                Id = source.Id
            };
            typed.NumericGreaterThanList.Add(row);
            index90.Add(source.Id, row);
        }

        var index91 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericInequality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericInequality"))
        {
            var row = new global::MetaAnalytics.NumericInequality
            {
                Id = source.Id
            };
            typed.NumericInequalityList.Add(row);
            index91.Add(source.Id, row);
        }

        var index92 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericLessOrEqual>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessOrEqual"))
        {
            var row = new global::MetaAnalytics.NumericLessOrEqual
            {
                Id = source.Id
            };
            typed.NumericLessOrEqualList.Add(row);
            index92.Add(source.Id, row);
        }

        var index93 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.NumericLessThan>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessThan"))
        {
            var row = new global::MetaAnalytics.NumericLessThan
            {
                Id = source.Id
            };
            typed.NumericLessThanList.Add(row);
            index93.Add(source.Id, row);
        }

        var index94 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.OneToManyCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToManyCardinality"))
        {
            var row = new global::MetaAnalytics.OneToManyCardinality
            {
                Id = source.Id
            };
            typed.OneToManyCardinalityList.Add(row);
            index94.Add(source.Id, row);
        }

        var index95 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.OneToOneCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToOneCardinality"))
        {
            var row = new global::MetaAnalytics.OneToOneCardinality
            {
                Id = source.Id
            };
            typed.OneToOneCardinalityList.Add(row);
            index95.Add(source.Id, row);
        }

        var index96 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ParentAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParentAttribute"))
        {
            var row = new global::MetaAnalytics.ParentAttribute
            {
                Id = source.Id
            };
            typed.ParentAttributeList.Add(row);
            index96.Add(source.Id, row);
        }

        var index97 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Perspective>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Perspective"))
        {
            var row = new global::MetaAnalytics.Perspective
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PerspectiveList.Add(row);
            index97.Add(source.Id, row);
        }

        var index98 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveAttribute"))
        {
            var row = new global::MetaAnalytics.PerspectiveAttribute
            {
                Id = source.Id
            };
            typed.PerspectiveAttributeList.Add(row);
            index98.Add(source.Id, row);
        }

        var index99 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveHierarchy"))
        {
            var row = new global::MetaAnalytics.PerspectiveHierarchy
            {
                Id = source.Id
            };
            typed.PerspectiveHierarchyList.Add(row);
            index99.Add(source.Id, row);
        }

        var index100 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasure"))
        {
            var row = new global::MetaAnalytics.PerspectiveMeasure
            {
                Id = source.Id
            };
            typed.PerspectiveMeasureList.Add(row);
            index100.Add(source.Id, row);
        }

        var index101 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTable"))
        {
            var row = new global::MetaAnalytics.PerspectiveTable
            {
                Id = source.Id
            };
            typed.PerspectiveTableList.Add(row);
            index101.Add(source.Id, row);
        }

        var index102 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PerspectiveTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTranslation"))
        {
            var row = new global::MetaAnalytics.PerspectiveTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.PerspectiveTranslationList.Add(row);
            index102.Add(source.Id, row);
        }

        var index103 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Population>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Population"))
        {
            var row = new global::MetaAnalytics.Population
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PopulationList.Add(row);
            index103.Add(source.Id, row);
        }

        var index104 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationItem"))
        {
            var row = new global::MetaAnalytics.PopulationItem
            {
                Id = source.Id
            };
            row.Position = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Position");
            typed.PopulationItemList.Add(row);
            index104.Add(source.Id, row);
        }

        var index105 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationOffset>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOffset"))
        {
            var row = new global::MetaAnalytics.PopulationOffset
            {
                Id = source.Id
            };
            row.Offset = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Offset");
            typed.PopulationOffsetList.Add(row);
            index105.Add(source.Id, row);
        }

        var index106 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOrder"))
        {
            var row = new global::MetaAnalytics.PopulationOrder
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PopulationOrderList.Add(row);
            index106.Add(source.Id, row);
        }

        var index107 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationPosition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationPosition"))
        {
            var row = new global::MetaAnalytics.PopulationPosition
            {
                Id = source.Id
            };
            typed.PopulationPositionList.Add(row);
            index107.Add(source.Id, row);
        }

        var index108 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationRank>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRank"))
        {
            var row = new global::MetaAnalytics.PopulationRank
            {
                Id = source.Id
            };
            typed.PopulationRankList.Add(row);
            index108.Add(source.Id, row);
        }

        var index109 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRole"))
        {
            var row = new global::MetaAnalytics.PopulationRole
            {
                Id = source.Id
            };
            typed.PopulationRoleList.Add(row);
            index109.Add(source.Id, row);
        }

        var index110 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationSum>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationSum"))
        {
            var row = new global::MetaAnalytics.PopulationSum
            {
                Id = source.Id
            };
            typed.PopulationSumList.Add(row);
            index110.Add(source.Id, row);
        }

        var index111 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PopulationTotal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationTotal"))
        {
            var row = new global::MetaAnalytics.PopulationTotal
            {
                Id = source.Id
            };
            typed.PopulationTotalList.Add(row);
            index111.Add(source.Id, row);
        }

        var index112 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PresenceExpectation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PresenceExpectation"))
        {
            var row = new global::MetaAnalytics.PresenceExpectation
            {
                Id = source.Id
            };
            typed.PresenceExpectationList.Add(row);
            index112.Add(source.Id, row);
        }

        var index113 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PresentValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PresentValue"))
        {
            var row = new global::MetaAnalytics.PresentValue
            {
                Id = source.Id
            };
            typed.PresentValueList.Add(row);
            index113.Add(source.Id, row);
        }

        var index114 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.PropagateMissingOperands>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PropagateMissingOperands"))
        {
            var row = new global::MetaAnalytics.PropagateMissingOperands
            {
                Id = source.Id
            };
            typed.PropagateMissingOperandsList.Add(row);
            index114.Add(source.Id, row);
        }

        var index115 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RatioMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RatioMeasure"))
        {
            var row = new global::MetaAnalytics.RatioMeasure
            {
                Id = source.Id
            };
            typed.RatioMeasureList.Add(row);
            index115.Add(source.Id, row);
        }

        var index116 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReadAndRefreshModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadAndRefreshModel"))
        {
            var row = new global::MetaAnalytics.ReadAndRefreshModel
            {
                Id = source.Id
            };
            typed.ReadAndRefreshModelList.Add(row);
            index116.Add(source.Id, row);
        }

        var index117 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReadMetadata>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadMetadata"))
        {
            var row = new global::MetaAnalytics.ReadMetadata
            {
                Id = source.Id
            };
            typed.ReadMetadataList.Add(row);
            index117.Add(source.Id, row);
        }

        var index118 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReadModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadModel"))
        {
            var row = new global::MetaAnalytics.ReadModel
            {
                Id = source.Id
            };
            typed.ReadModelList.Add(row);
            index118.Add(source.Id, row);
        }

        var index119 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReferencedRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReferencedRelationship"))
        {
            var row = new global::MetaAnalytics.ReferencedRelationship
            {
                Id = source.Id
            };
            typed.ReferencedRelationshipList.Add(row);
            index119.Add(source.Id, row);
        }

        var index120 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.ReferentialIntegrityGuarantee>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReferentialIntegrityGuarantee"))
        {
            var row = new global::MetaAnalytics.ReferentialIntegrityGuarantee
            {
                Id = source.Id
            };
            typed.ReferentialIntegrityGuaranteeList.Add(row);
            index120.Add(source.Id, row);
        }

        var index121 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RefreshModel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RefreshModel"))
        {
            var row = new global::MetaAnalytics.RefreshModel
            {
                Id = source.Id
            };
            typed.RefreshModelList.Add(row);
            index121.Add(source.Id, row);
        }

        var index122 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RegularAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularAttribute"))
        {
            var row = new global::MetaAnalytics.RegularAttribute
            {
                Id = source.Id
            };
            typed.RegularAttributeList.Add(row);
            index122.Add(source.Id, row);
        }

        var index123 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RegularRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularRelationship"))
        {
            var row = new global::MetaAnalytics.RegularRelationship
            {
                Id = source.Id
            };
            typed.RegularRelationshipList.Add(row);
            index123.Add(source.Id, row);
        }

        var index124 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RelationalSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationalSource"))
        {
            var row = new global::MetaAnalytics.RelationalSource
            {
                Id = source.Id
            };
            typed.RelationalSourceList.Add(row);
            index124.Add(source.Id, row);
        }

        var index125 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Relationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Relationship"))
        {
            var row = new global::MetaAnalytics.Relationship
            {
                Id = source.Id
            };
            typed.RelationshipList.Add(row);
            index125.Add(source.Id, row);
        }

        var index126 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RelationshipCardinality>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationshipCardinality"))
        {
            var row = new global::MetaAnalytics.RelationshipCardinality
            {
                Id = source.Id
            };
            typed.RelationshipCardinalityList.Add(row);
            index126.Add(source.Id, row);
        }

        var index127 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RelationshipKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationshipKind"))
        {
            var row = new global::MetaAnalytics.RelationshipKind
            {
                Id = source.Id
            };
            typed.RelationshipKindList.Add(row);
            index127.Add(source.Id, row);
        }

        var index128 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RigidAttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RigidAttributeRelationship"))
        {
            var row = new global::MetaAnalytics.RigidAttributeRelationship
            {
                Id = source.Id
            };
            typed.RigidAttributeRelationshipList.Add(row);
            index128.Add(source.Id, row);
        }

        var index129 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMember"))
        {
            var row = new global::MetaAnalytics.RoleMember
            {
                Id = source.Id
            };
            row.MemberName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MemberName");
            typed.RoleMemberList.Add(row);
            index129.Add(source.Id, row);
        }

        var index130 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.RoleMemberKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMemberKind"))
        {
            var row = new global::MetaAnalytics.RoleMemberKind
            {
                Id = source.Id
            };
            typed.RoleMemberKindList.Add(row);
            index130.Add(source.Id, row);
        }

        var index131 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SecurityRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SecurityRole"))
        {
            var row = new global::MetaAnalytics.SecurityRole
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.SecurityRoleList.Add(row);
            index131.Add(source.Id, row);
        }

        var index132 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SelectedPopulationOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationOrder"))
        {
            var row = new global::MetaAnalytics.SelectedPopulationOrder
            {
                Id = source.Id
            };
            typed.SelectedPopulationOrderList.Add(row);
            index132.Add(source.Id, row);
        }

        var index133 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SelectedPopulationReading>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationReading"))
        {
            var row = new global::MetaAnalytics.SelectedPopulationReading
            {
                Id = source.Id
            };
            typed.SelectedPopulationReadingList.Add(row);
            index133.Add(source.Id, row);
        }

        var index134 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SortByAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SortByAttribute"))
        {
            var row = new global::MetaAnalytics.SortByAttribute
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.SortByAttributeList.Add(row);
            index134.Add(source.Id, row);
        }

        var index135 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Subtraction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subtraction"))
        {
            var row = new global::MetaAnalytics.Subtraction
            {
                Id = source.Id
            };
            typed.SubtractionList.Add(row);
            index135.Add(source.Id, row);
        }

        var index136 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SumAggregateFunction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAggregateFunction"))
        {
            var row = new global::MetaAnalytics.SumAggregateFunction
            {
                Id = source.Id
            };
            typed.SumAggregateFunctionList.Add(row);
            index136.Add(source.Id, row);
        }

        var index137 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.SumAttributeValues>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAttributeValues"))
        {
            var row = new global::MetaAnalytics.SumAttributeValues
            {
                Id = source.Id
            };
            typed.SumAttributeValuesList.Add(row);
            index137.Add(source.Id, row);
        }

        var index138 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.Table>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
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
            index138.Add(source.Id, row);
        }

        var index139 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TableKind>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableKind"))
        {
            var row = new global::MetaAnalytics.TableKind
            {
                Id = source.Id
            };
            typed.TableKindList.Add(row);
            index139.Add(source.Id, row);
        }

        var index140 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TablePermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TablePermission"))
        {
            var row = new global::MetaAnalytics.TablePermission
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.TablePermissionList.Add(row);
            index140.Add(source.Id, row);
        }

        var index141 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TableTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableTranslation"))
        {
            var row = new global::MetaAnalytics.TableTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.TableTranslationList.Add(row);
            index141.Add(source.Id, row);
        }

        var index142 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.TreatMissingOperandsAsZero>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TreatMissingOperandsAsZero"))
        {
            var row = new global::MetaAnalytics.TreatMissingOperandsAsZero
            {
                Id = source.Id
            };
            typed.TreatMissingOperandsAsZeroList.Add(row);
            index142.Add(source.Id, row);
        }

        var index143 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UnidirectionalCrossFiltering>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnidirectionalCrossFiltering"))
        {
            var row = new global::MetaAnalytics.UnidirectionalCrossFiltering
            {
                Id = source.Id
            };
            typed.UnidirectionalCrossFilteringList.Add(row);
            index143.Add(source.Id, row);
        }

        var index144 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UnnaturalHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnnaturalHierarchy"))
        {
            var row = new global::MetaAnalytics.UnnaturalHierarchy
            {
                Id = source.Id
            };
            typed.UnnaturalHierarchyList.Add(row);
            index144.Add(source.Id, row);
        }

        var index145 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UnspecifiedHierarchyStructure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnspecifiedHierarchyStructure"))
        {
            var row = new global::MetaAnalytics.UnspecifiedHierarchyStructure
            {
                Id = source.Id
            };
            typed.UnspecifiedHierarchyStructureList.Add(row);
            index145.Add(source.Id, row);
        }

        var index146 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.UserRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UserRoleMember"))
        {
            var row = new global::MetaAnalytics.UserRoleMember
            {
                Id = source.Id
            };
            typed.UserRoleMemberList.Add(row);
            index146.Add(source.Id, row);
        }

        var index147 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.WholeCalendarPeriod>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WholeCalendarPeriod"))
        {
            var row = new global::MetaAnalytics.WholeCalendarPeriod
            {
                Id = source.Id
            };
            typed.WholeCalendarPeriodList.Add(row);
            index147.Add(source.Id, row);
        }

        var index148 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.WindowsGroupRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsGroupRoleMember"))
        {
            var row = new global::MetaAnalytics.WindowsGroupRoleMember
            {
                Id = source.Id
            };
            typed.WindowsGroupRoleMemberList.Add(row);
            index148.Add(source.Id, row);
        }

        var index149 = new global::System.Collections.Generic.Dictionary<string, global::MetaAnalytics.WindowsUserRoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsUserRoleMember"))
        {
            var row = new global::MetaAnalytics.WindowsUserRoleMember
            {
                Id = source.Id
            };
            typed.WindowsUserRoleMemberList.Add(row);
            index149.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Addition"))
        {
            var row = index0[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AdministerModel"))
        {
            var row = index1[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AllClauses"))
        {
            var row = index3[source.Id];
            row.ConditionCombination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionCombinationId", index29);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AllowCubeRead"))
        {
            var row = index4[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AnyClause"))
        {
            var row = index6[source.Id];
            row.ConditionCombination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionCombinationId", index29);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Attribute"))
        {
            var row = index8[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AttributeKindId", index9);
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AttributeSummarizationId", index13);
            row.DataCategory = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataCategoryId", index36);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributePermission"))
        {
            var row = index10[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index8);
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index80);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index131);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationship"))
        {
            var row = index11[source.Id];
            row.AttributeRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AttributeRelationshipTypeId", index12);
            row.ChildAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ChildAttributeId", index8);
            row.ParentAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParentAttributeId", index8);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeTranslation"))
        {
            var row = index14[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index8);
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index35);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AutomaticCrossFiltering"))
        {
            var row = index15[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CrossFilterDirectionId", index34);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAggregateFunction"))
        {
            var row = index16[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AverageAttributeValues"))
        {
            var row = index17[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BidirectionalCrossFiltering"))
        {
            var row = index18[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CrossFilterDirectionId", index34);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarMeasure"))
        {
            var row = index20[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index22);
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index26);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index125);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarPeriod"))
        {
            var row = index21[source.Id];
            row.CalendarDaySelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarDaySelectionId", index19);
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index26);
            row.PeriodLevel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PeriodLevelId", index57);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarToDate"))
        {
            var row = index23[source.Id];
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index26);
            row.PeriodLevel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PeriodLevelId", index57);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTotal"))
        {
            var row = index24[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarTrailingWindow"))
        {
            var row = index25[source.Id];
            row.CalendarWindow = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarWindowId", index26);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CalendarWindow"))
        {
            var row = index26[source.Id];
            row.DayLevel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DayLevelId", index57);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ConditionalMeasure"))
        {
            var row = index28[source.Id];
            row.MeasureComparison = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "MeasureComparisonId", index74);
            row.MeasureCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "MeasureConditionId", index75);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.WhenFalse = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "WhenFalseId", index72);
            row.WhenMissing = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "WhenMissingId", index72);
            row.WhenTrue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenTrueId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CorrespondingCalendarDay"))
        {
            var row = index30[source.Id];
            row.CalendarDaySelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarDaySelectionId", index19);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAggregateFunction"))
        {
            var row = index31[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountAttributeValues"))
        {
            var row = index32[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CountDistinctAttributeValues"))
        {
            var row = index33[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Culture"))
        {
            var row = index35[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataMiningRelationship"))
        {
            var row = index37[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataSource"))
        {
            var row = index39[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index5);
            row.DataProvider = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataProviderId", index38);
            row.DataSourceKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataSourceKindId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DefaultAttributeSummary"))
        {
            var row = index41[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyMetadataAccess"))
        {
            var row = index42[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index80);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DenyModelAccess"))
        {
            var row = index43[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DescendingPopulationOrder"))
        {
            var row = index44[source.Id];
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionTable"))
        {
            var row = index45[source.Id];
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index139);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DistinctCountAggregateFunction"))
        {
            var row = index46[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DoNotSummarizeAttribute"))
        {
            var row = index47[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactRelationship"))
        {
            var row = index49[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FactTable"))
        {
            var row = index50[source.Id];
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index139);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstCalendarDay"))
        {
            var row = index51[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FirstPresentCalendarObservation"))
        {
            var row = index52[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FlexibleAttributeRelationship"))
        {
            var row = index53[source.Id];
            row.AttributeRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeRelationshipTypeId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupRoleMember"))
        {
            var row = index54[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index130);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Hierarchy"))
        {
            var row = index55[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "HierarchyKindId", index56);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyLevel"))
        {
            var row = index57[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index8);
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index55);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "HierarchyTranslation"))
        {
            var row = index58[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index35);
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index55);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InheritMetadataAccess"))
        {
            var row = index59[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index80);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyAttribute"))
        {
            var row = index60[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeKindId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasure"))
        {
            var row = index61[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index125);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureAverage"))
        {
            var row = index62[source.Id];
            row.KeyedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyedMeasureId", index61);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureRank"))
        {
            var row = index63[source.Id];
            row.KeyedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyedMeasureId", index61);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KeyedMeasureSum"))
        {
            var row = index64[source.Id];
            row.KeyedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KeyedMeasureId", index61);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastCalendarDay"))
        {
            var row = index65[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LastPresentCalendarObservation"))
        {
            var row = index66[source.Id];
            row.CalendarResult = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarResultId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyCardinality"))
        {
            var row = index67[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToManyRelationship"))
        {
            var row = index68[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ManyToOneCardinality"))
        {
            var row = index69[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAggregateFunction"))
        {
            var row = index70[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MaximumAttributeValue"))
        {
            var row = index71[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = index72[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AggregateFunctionId", index2);
            row.SourceAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "SourceAttributeId", index8);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureArithmetic"))
        {
            var row = index73[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index7);
            row.LeftMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftMeasureId", index72);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.MissingOperandPolicy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MissingOperandPolicyId", index83);
            row.RightMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureComparison"))
        {
            var row = index74[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
            row.LeftMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LeftMeasureId", index72);
            row.RightMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RightMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureCondition"))
        {
            var row = index75[source.Id];
            row.ConditionCombination = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ConditionCombinationId", index29);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionComparison"))
        {
            var row = index76[source.Id];
            row.MeasureComparison = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureComparisonId", index74);
            row.MeasureCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureConditionId", index75);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConditionPresence"))
        {
            var row = index77[source.Id];
            row.MeasureCondition = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureConditionId", index75);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.PresenceExpectation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PresenceExpectationId", index112);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureConstant"))
        {
            var row = index78[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureTranslation"))
        {
            var row = index79[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index35);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAggregateFunction"))
        {
            var row = index81[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MinimumAttributeValue"))
        {
            var row = index82[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MissingValue"))
        {
            var row = index84[source.Id];
            row.PresenceExpectation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PresenceExpectationId", index112);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Multiplication"))
        {
            var row = index86[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NaturalHierarchy"))
        {
            var row = index87[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyKindId", index56);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericEquality"))
        {
            var row = index88[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterOrEqual"))
        {
            var row = index89[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericGreaterThan"))
        {
            var row = index90[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericInequality"))
        {
            var row = index91[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessOrEqual"))
        {
            var row = index92[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NumericLessThan"))
        {
            var row = index93[source.Id];
            row.ComparisonOperator = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ComparisonOperatorId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToManyCardinality"))
        {
            var row = index94[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OneToOneCardinality"))
        {
            var row = index95[source.Id];
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index126);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParentAttribute"))
        {
            var row = index96[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeKindId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Perspective"))
        {
            var row = index97[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index5);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveAttribute"))
        {
            var row = index98[source.Id];
            row.Attribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeId", index8);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveHierarchy"))
        {
            var row = index99[source.Id];
            row.Hierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyId", index55);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasure"))
        {
            var row = index100[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTable"))
        {
            var row = index101[source.Id];
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index97);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTranslation"))
        {
            var row = index102[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index35);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index97);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Population"))
        {
            var row = index103[source.Id];
            row.Occurrences = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OccurrencesId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationItem"))
        {
            var row = index104[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index106);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOffset"))
        {
            var row = index105[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index106);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationOrder"))
        {
            var row = index106[source.Id];
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index103);
            row.SortMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationPosition"))
        {
            var row = index107[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRank"))
        {
            var row = index108[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationRole"))
        {
            var row = index109[source.Id];
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index103);
            row.Relationship = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationSum"))
        {
            var row = index110[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index103);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PopulationTotal"))
        {
            var row = index111[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.Population = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationId", index103);
            row.SourceMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PresentValue"))
        {
            var row = index113[source.Id];
            row.PresenceExpectation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PresenceExpectationId", index112);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PropagateMissingOperands"))
        {
            var row = index114[source.Id];
            row.MissingOperandPolicy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MissingOperandPolicyId", index83);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RatioMeasure"))
        {
            var row = index115[source.Id];
            row.DenominatorMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DenominatorMeasureId", index72);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
            row.NumeratorMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NumeratorMeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadAndRefreshModel"))
        {
            var row = index116[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadMetadata"))
        {
            var row = index117[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index80);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReadModel"))
        {
            var row = index118[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ReferencedRelationship"))
        {
            var row = index119[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RefreshModel"))
        {
            var row = index121[source.Id];
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularAttribute"))
        {
            var row = index122[source.Id];
            row.AttributeKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeKindId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RegularRelationship"))
        {
            var row = index123[source.Id];
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index127);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RelationalSource"))
        {
            var row = index124[source.Id];
            row.DataSourceKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataSourceKindId", index40);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Relationship"))
        {
            var row = index125[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "CrossFilterDirectionId", index34);
            row.ExplicitFilterPath = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ExplicitFilterPathId", index48);
            row.FromAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromAttributeId", index8);
            row.FromTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromTableId", index138);
            row.GranularityAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "GranularityAttributeId", index8);
            row.IntermediateTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "IntermediateTableId", index138);
            row.ReferentialIntegrityGuarantee = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "ReferentialIntegrityGuaranteeId", index120);
            row.RelationshipCardinality = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipCardinalityId", index126);
            row.RelationshipKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RelationshipKindId", index127);
            row.ToAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ToAttributeId", index8);
            row.ToTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ToTableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RigidAttributeRelationship"))
        {
            var row = index128[source.Id];
            row.AttributeRelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeRelationshipTypeId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMember"))
        {
            var row = index129[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "RoleMemberKindId", index130);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index131);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SecurityRole"))
        {
            var row = index131[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index5);
            row.ModelPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ModelPermissionId", index85);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationOrder"))
        {
            var row = index132[source.Id];
            row.PopulationOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PopulationOrderId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectedPopulationReading"))
        {
            var row = index133[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index72);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SortByAttribute"))
        {
            var row = index134[source.Id];
            row.SortAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SortAttributeId", index8);
            row.SourceAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SourceAttributeId", index8);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Subtraction"))
        {
            var row = index135[source.Id];
            row.ArithmeticOperation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ArithmeticOperationId", index7);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAggregateFunction"))
        {
            var row = index136[source.Id];
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AggregateFunctionId", index2);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SumAttributeValues"))
        {
            var row = index137[source.Id];
            row.AttributeSummarization = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AttributeSummarizationId", index13);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Table"))
        {
            var row = index138[source.Id];
            row.AnalyticsModel = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "AnalyticsModelId", index5);
            row.DataCategory = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "DataCategoryId", index36);
            row.TableKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableKindId", index139);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TablePermission"))
        {
            var row = index140[source.Id];
            row.MetadataPermission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MetadataPermissionId", index80);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index131);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableTranslation"))
        {
            var row = index141[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index35);
            row.Table = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableId", index138);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TreatMissingOperandsAsZero"))
        {
            var row = index142[source.Id];
            row.MissingOperandPolicy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MissingOperandPolicyId", index83);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnidirectionalCrossFiltering"))
        {
            var row = index143[source.Id];
            row.CrossFilterDirection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CrossFilterDirectionId", index34);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnnaturalHierarchy"))
        {
            var row = index144[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyKindId", index56);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnspecifiedHierarchyStructure"))
        {
            var row = index145[source.Id];
            row.HierarchyKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "HierarchyKindId", index56);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UserRoleMember"))
        {
            var row = index146[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index130);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WholeCalendarPeriod"))
        {
            var row = index147[source.Id];
            row.CalendarDaySelection = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CalendarDaySelectionId", index19);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsGroupRoleMember"))
        {
            var row = index148[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index130);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WindowsUserRoleMember"))
        {
            var row = index149[source.Id];
            row.RoleMemberKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RoleMemberKindId", index130);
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
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnalyticsModelList, row => row.Id, "AnalyticsModel");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AnyClauseList, row => row.Id, "AnyClause");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ArithmeticOperationList, row => row.Id, "ArithmeticOperation");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeList, row => row.Id, "Attribute");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeKindList, row => row.Id, "AttributeKind");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributePermissionList, row => row.Id, "AttributePermission");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeRelationshipList, row => row.Id, "AttributeRelationship");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeRelationshipTypeList, row => row.Id, "AttributeRelationshipType");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeSummarizationList, row => row.Id, "AttributeSummarization");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeTranslationList, row => row.Id, "AttributeTranslation");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AutomaticCrossFilteringList, row => row.Id, "AutomaticCrossFiltering");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AverageAggregateFunctionList, row => row.Id, "AverageAggregateFunction");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AverageAttributeValuesList, row => row.Id, "AverageAttributeValues");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BidirectionalCrossFilteringList, row => row.Id, "BidirectionalCrossFiltering");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarDaySelectionList, row => row.Id, "CalendarDaySelection");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarMeasureList, row => row.Id, "CalendarMeasure");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarPeriodList, row => row.Id, "CalendarPeriod");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarResultList, row => row.Id, "CalendarResult");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarToDateList, row => row.Id, "CalendarToDate");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarTotalList, row => row.Id, "CalendarTotal");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarTrailingWindowList, row => row.Id, "CalendarTrailingWindow");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CalendarWindowList, row => row.Id, "CalendarWindow");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ComparisonOperatorList, row => row.Id, "ComparisonOperator");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConditionalMeasureList, row => row.Id, "ConditionalMeasure");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ConditionCombinationList, row => row.Id, "ConditionCombination");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CorrespondingCalendarDayList, row => row.Id, "CorrespondingCalendarDay");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CountAggregateFunctionList, row => row.Id, "CountAggregateFunction");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CountAttributeValuesList, row => row.Id, "CountAttributeValues");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CountDistinctAttributeValuesList, row => row.Id, "CountDistinctAttributeValues");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CrossFilterDirectionList, row => row.Id, "CrossFilterDirection");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CultureList, row => row.Id, "Culture");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataCategoryList, row => row.Id, "DataCategory");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataMiningRelationshipList, row => row.Id, "DataMiningRelationship");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataProviderList, row => row.Id, "DataProvider");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataSourceList, row => row.Id, "DataSource");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataSourceKindList, row => row.Id, "DataSourceKind");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DefaultAttributeSummaryList, row => row.Id, "DefaultAttributeSummary");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DenyMetadataAccessList, row => row.Id, "DenyMetadataAccess");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DenyModelAccessList, row => row.Id, "DenyModelAccess");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DescendingPopulationOrderList, row => row.Id, "DescendingPopulationOrder");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionTableList, row => row.Id, "DimensionTable");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DistinctCountAggregateFunctionList, row => row.Id, "DistinctCountAggregateFunction");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DoNotSummarizeAttributeList, row => row.Id, "DoNotSummarizeAttribute");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExplicitFilterPathList, row => row.Id, "ExplicitFilterPath");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FactRelationshipList, row => row.Id, "FactRelationship");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FactTableList, row => row.Id, "FactTable");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FirstCalendarDayList, row => row.Id, "FirstCalendarDay");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FirstPresentCalendarObservationList, row => row.Id, "FirstPresentCalendarObservation");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FlexibleAttributeRelationshipList, row => row.Id, "FlexibleAttributeRelationship");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupRoleMemberList, row => row.Id, "GroupRoleMember");
        var index55 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyList, row => row.Id, "Hierarchy");
        var index56 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyKindList, row => row.Id, "HierarchyKind");
        var index57 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyLevelList, row => row.Id, "HierarchyLevel");
        var index58 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.HierarchyTranslationList, row => row.Id, "HierarchyTranslation");
        var index59 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InheritMetadataAccessList, row => row.Id, "InheritMetadataAccess");
        var index60 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyAttributeList, row => row.Id, "KeyAttribute");
        var index61 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureList, row => row.Id, "KeyedMeasure");
        var index62 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureAverageList, row => row.Id, "KeyedMeasureAverage");
        var index63 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureRankList, row => row.Id, "KeyedMeasureRank");
        var index64 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KeyedMeasureSumList, row => row.Id, "KeyedMeasureSum");
        var index65 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LastCalendarDayList, row => row.Id, "LastCalendarDay");
        var index66 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LastPresentCalendarObservationList, row => row.Id, "LastPresentCalendarObservation");
        var index67 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ManyToManyCardinalityList, row => row.Id, "ManyToManyCardinality");
        var index68 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ManyToManyRelationshipList, row => row.Id, "ManyToManyRelationship");
        var index69 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ManyToOneCardinalityList, row => row.Id, "ManyToOneCardinality");
        var index70 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MaximumAggregateFunctionList, row => row.Id, "MaximumAggregateFunction");
        var index71 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MaximumAttributeValueList, row => row.Id, "MaximumAttributeValue");
        var index72 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureList, row => row.Id, "Measure");
        var index73 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureArithmeticList, row => row.Id, "MeasureArithmetic");
        var index74 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureComparisonList, row => row.Id, "MeasureComparison");
        var index75 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConditionList, row => row.Id, "MeasureCondition");
        var index76 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConditionComparisonList, row => row.Id, "MeasureConditionComparison");
        var index77 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConditionPresenceList, row => row.Id, "MeasureConditionPresence");
        var index78 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureConstantList, row => row.Id, "MeasureConstant");
        var index79 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureTranslationList, row => row.Id, "MeasureTranslation");
        var index80 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MetadataPermissionList, row => row.Id, "MetadataPermission");
        var index81 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinimumAggregateFunctionList, row => row.Id, "MinimumAggregateFunction");
        var index82 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MinimumAttributeValueList, row => row.Id, "MinimumAttributeValue");
        var index83 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MissingOperandPolicyList, row => row.Id, "MissingOperandPolicy");
        var index84 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MissingValueList, row => row.Id, "MissingValue");
        var index85 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ModelPermissionList, row => row.Id, "ModelPermission");
        var index86 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiplicationList, row => row.Id, "Multiplication");
        var index87 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NaturalHierarchyList, row => row.Id, "NaturalHierarchy");
        var index88 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericEqualityList, row => row.Id, "NumericEquality");
        var index89 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericGreaterOrEqualList, row => row.Id, "NumericGreaterOrEqual");
        var index90 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericGreaterThanList, row => row.Id, "NumericGreaterThan");
        var index91 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericInequalityList, row => row.Id, "NumericInequality");
        var index92 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericLessOrEqualList, row => row.Id, "NumericLessOrEqual");
        var index93 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NumericLessThanList, row => row.Id, "NumericLessThan");
        var index94 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OneToManyCardinalityList, row => row.Id, "OneToManyCardinality");
        var index95 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OneToOneCardinalityList, row => row.Id, "OneToOneCardinality");
        var index96 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParentAttributeList, row => row.Id, "ParentAttribute");
        var index97 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveList, row => row.Id, "Perspective");
        var index98 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveAttributeList, row => row.Id, "PerspectiveAttribute");
        var index99 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveHierarchyList, row => row.Id, "PerspectiveHierarchy");
        var index100 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveMeasureList, row => row.Id, "PerspectiveMeasure");
        var index101 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveTableList, row => row.Id, "PerspectiveTable");
        var index102 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveTranslationList, row => row.Id, "PerspectiveTranslation");
        var index103 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationList, row => row.Id, "Population");
        var index104 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationItemList, row => row.Id, "PopulationItem");
        var index105 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationOffsetList, row => row.Id, "PopulationOffset");
        var index106 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationOrderList, row => row.Id, "PopulationOrder");
        var index107 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationPositionList, row => row.Id, "PopulationPosition");
        var index108 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationRankList, row => row.Id, "PopulationRank");
        var index109 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationRoleList, row => row.Id, "PopulationRole");
        var index110 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationSumList, row => row.Id, "PopulationSum");
        var index111 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PopulationTotalList, row => row.Id, "PopulationTotal");
        var index112 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PresenceExpectationList, row => row.Id, "PresenceExpectation");
        var index113 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PresentValueList, row => row.Id, "PresentValue");
        var index114 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PropagateMissingOperandsList, row => row.Id, "PropagateMissingOperands");
        var index115 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RatioMeasureList, row => row.Id, "RatioMeasure");
        var index116 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadAndRefreshModelList, row => row.Id, "ReadAndRefreshModel");
        var index117 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadMetadataList, row => row.Id, "ReadMetadata");
        var index118 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReadModelList, row => row.Id, "ReadModel");
        var index119 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReferencedRelationshipList, row => row.Id, "ReferencedRelationship");
        var index120 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ReferentialIntegrityGuaranteeList, row => row.Id, "ReferentialIntegrityGuarantee");
        var index121 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RefreshModelList, row => row.Id, "RefreshModel");
        var index122 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RegularAttributeList, row => row.Id, "RegularAttribute");
        var index123 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RegularRelationshipList, row => row.Id, "RegularRelationship");
        var index124 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationalSourceList, row => row.Id, "RelationalSource");
        var index125 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationshipList, row => row.Id, "Relationship");
        var index126 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationshipCardinalityList, row => row.Id, "RelationshipCardinality");
        var index127 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RelationshipKindList, row => row.Id, "RelationshipKind");
        var index128 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RigidAttributeRelationshipList, row => row.Id, "RigidAttributeRelationship");
        var index129 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleMemberList, row => row.Id, "RoleMember");
        var index130 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleMemberKindList, row => row.Id, "RoleMemberKind");
        var index131 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SecurityRoleList, row => row.Id, "SecurityRole");
        var index132 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectedPopulationOrderList, row => row.Id, "SelectedPopulationOrder");
        var index133 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectedPopulationReadingList, row => row.Id, "SelectedPopulationReading");
        var index134 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SortByAttributeList, row => row.Id, "SortByAttribute");
        var index135 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SubtractionList, row => row.Id, "Subtraction");
        var index136 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SumAggregateFunctionList, row => row.Id, "SumAggregateFunction");
        var index137 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SumAttributeValuesList, row => row.Id, "SumAttributeValues");
        var index138 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableList, row => row.Id, "Table");
        var index139 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableKindList, row => row.Id, "TableKind");
        var index140 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TablePermissionList, row => row.Id, "TablePermission");
        var index141 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableTranslationList, row => row.Id, "TableTranslation");
        var index142 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TreatMissingOperandsAsZeroList, row => row.Id, "TreatMissingOperandsAsZero");
        var index143 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnidirectionalCrossFilteringList, row => row.Id, "UnidirectionalCrossFiltering");
        var index144 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnnaturalHierarchyList, row => row.Id, "UnnaturalHierarchy");
        var index145 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnspecifiedHierarchyStructureList, row => row.Id, "UnspecifiedHierarchyStructure");
        var index146 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UserRoleMemberList, row => row.Id, "UserRoleMember");
        var index147 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WholeCalendarPeriodList, row => row.Id, "WholeCalendarPeriod");
        var index148 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowsGroupRoleMemberList, row => row.Id, "WindowsGroupRoleMember");
        var index149 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WindowsUserRoleMemberList, row => row.Id, "WindowsUserRoleMember");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index7, "Addition.ArithmeticOperation");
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "AdministerModel.ModelPermission");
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionCombination, row.ConditionCombination.Id, index29, "AllClauses.ConditionCombination");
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "AllowCubeRead.ModelPermission");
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
            if (row.DefaultCulture is not null)
                target.Values.Add("DefaultCulture", row.DefaultCulture);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("AnalyticsModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConditionCombination is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionCombination, row.ConditionCombination.Id, index29, "AnyClause.ConditionCombination");
                target.RelationshipIds.Add("ConditionCombinationId", row.ConditionCombination.Id);
            }

            instance.GetOrCreateEntityRecords("AnyClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ArithmeticOperation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index9, "Attribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "Attribute.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            if (row.DataCategory is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataCategory, row.DataCategory.Id, index36, "Attribute.DataCategory");
                target.RelationshipIds.Add("DataCategoryId", row.DataCategory.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index138, "Attribute.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Attribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AttributeKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index8, "AttributePermission.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index80, "AttributePermission.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index131, "AttributePermission.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("AttributePermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.AttributeRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeRelationshipType, row.AttributeRelationshipType.Id, index12, "AttributeRelationship.AttributeRelationshipType");
                target.RelationshipIds.Add("AttributeRelationshipTypeId", row.AttributeRelationshipType.Id);
            }

            if (row.ChildAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ChildAttribute, row.ChildAttribute.Id, index8, "AttributeRelationship.ChildAttribute");
                target.RelationshipIds.Add("ChildAttributeId", row.ChildAttribute.Id);
            }

            if (row.ParentAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParentAttribute, row.ParentAttribute.Id, index8, "AttributeRelationship.ParentAttribute");
                target.RelationshipIds.Add("ParentAttributeId", row.ParentAttribute.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AttributeRelationshipType").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("AttributeSummarization").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index8, "AttributeTranslation.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index35, "AttributeTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index34, "AutomaticCrossFiltering.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            instance.GetOrCreateEntityRecords("AutomaticCrossFiltering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "AverageAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("AverageAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index34, "BidirectionalCrossFiltering.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            instance.GetOrCreateEntityRecords("BidirectionalCrossFiltering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CalendarDaySelection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index22, "CalendarMeasure.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index26, "CalendarMeasure.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "CalendarMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index125, "CalendarMeasure.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index72, "CalendarMeasure.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Offset is not null)
                target.Values.Add("Offset", row.Offset);
            if (row.CalendarDaySelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarDaySelection, row.CalendarDaySelection.Id, index19, "CalendarPeriod.CalendarDaySelection");
                target.RelationshipIds.Add("CalendarDaySelectionId", row.CalendarDaySelection.Id);
            }

            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index26, "CalendarPeriod.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            if (row.PeriodLevel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PeriodLevel, row.PeriodLevel.Id, index57, "CalendarPeriod.PeriodLevel");
                target.RelationshipIds.Add("PeriodLevelId", row.PeriodLevel.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarPeriod").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CalendarResult").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index26, "CalendarToDate.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            if (row.PeriodLevel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PeriodLevel, row.PeriodLevel.Id, index57, "CalendarToDate.PeriodLevel");
                target.RelationshipIds.Add("PeriodLevelId", row.PeriodLevel.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarToDate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index22, "CalendarTotal.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarTotal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DayCount is not null)
                target.Values.Add("DayCount", row.DayCount);
            if (row.CalendarWindow is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarWindow, row.CalendarWindow.Id, index26, "CalendarTrailingWindow.CalendarWindow");
                target.RelationshipIds.Add("CalendarWindowId", row.CalendarWindow.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarTrailingWindow").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DayLevel is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DayLevel, row.DayLevel.Id, index57, "CalendarWindow.DayLevel");
                target.RelationshipIds.Add("DayLevelId", row.DayLevel.Id);
            }

            instance.GetOrCreateEntityRecords("CalendarWindow").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ComparisonOperator").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MeasureComparison is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureComparison, row.MeasureComparison.Id, index74, "ConditionalMeasure.MeasureComparison");
                target.RelationshipIds.Add("MeasureComparisonId", row.MeasureComparison.Id);
            }

            if (row.MeasureCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureCondition, row.MeasureCondition.Id, index75, "ConditionalMeasure.MeasureCondition");
                target.RelationshipIds.Add("MeasureConditionId", row.MeasureCondition.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "ConditionalMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.WhenFalse is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenFalse, row.WhenFalse.Id, index72, "ConditionalMeasure.WhenFalse");
                target.RelationshipIds.Add("WhenFalseId", row.WhenFalse.Id);
            }

            if (row.WhenMissing is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenMissing, row.WhenMissing.Id, index72, "ConditionalMeasure.WhenMissing");
                target.RelationshipIds.Add("WhenMissingId", row.WhenMissing.Id);
            }

            if (row.WhenTrue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenTrue, row.WhenTrue.Id, index72, "ConditionalMeasure.WhenTrue");
                target.RelationshipIds.Add("WhenTrueId", row.WhenTrue.Id);
            }

            instance.GetOrCreateEntityRecords("ConditionalMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ConditionCombination").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarDaySelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarDaySelection, row.CalendarDaySelection.Id, index19, "CorrespondingCalendarDay.CalendarDaySelection");
                target.RelationshipIds.Add("CalendarDaySelectionId", row.CalendarDaySelection.Id);
            }

            instance.GetOrCreateEntityRecords("CorrespondingCalendarDay").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "CountAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("CountAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "CountDistinctAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("CountDistinctAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CrossFilterDirection").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index5, "Culture.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            instance.GetOrCreateEntityRecords("Culture").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DataCategory").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index127, "DataMiningRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("DataMiningRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("DataProvider").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index5, "DataSource.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            if (row.DataProvider is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataProvider, row.DataProvider.Id, index38, "DataSource.DataProvider");
                target.RelationshipIds.Add("DataProviderId", row.DataProvider.Id);
            }

            if (row.DataSourceKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataSourceKind, row.DataSourceKind.Id, index40, "DataSource.DataSourceKind");
                target.RelationshipIds.Add("DataSourceKindId", row.DataSourceKind.Id);
            }

            instance.GetOrCreateEntityRecords("DataSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("DataSourceKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "DefaultAttributeSummary.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("DefaultAttributeSummary").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index80, "DenyMetadataAccess.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            instance.GetOrCreateEntityRecords("DenyMetadataAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "DenyModelAccess.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("DenyModelAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index106, "DescendingPopulationOrder.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("DescendingPopulationOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index139, "DimensionTable.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "DoNotSummarizeAttribute.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("DoNotSummarizeAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ExplicitFilterPath").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index127, "FactRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("FactRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index139, "FactTable.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("FactTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index22, "FirstCalendarDay.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("FirstCalendarDay").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index22, "FirstPresentCalendarObservation.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("FirstPresentCalendarObservation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeRelationshipType, row.AttributeRelationshipType.Id, index12, "FlexibleAttributeRelationship.AttributeRelationshipType");
                target.RelationshipIds.Add("AttributeRelationshipTypeId", row.AttributeRelationshipType.Id);
            }

            instance.GetOrCreateEntityRecords("FlexibleAttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index130, "GroupRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("GroupRoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index55))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index56, "Hierarchy.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index138, "Hierarchy.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Hierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index56))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("HierarchyKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index57))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index8, "HierarchyLevel.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index55, "HierarchyLevel.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            instance.GetOrCreateEntityRecords("HierarchyLevel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index58))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index35, "HierarchyTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index55, "HierarchyTranslation.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            instance.GetOrCreateEntityRecords("HierarchyTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index59))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index80, "InheritMetadataAccess.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            instance.GetOrCreateEntityRecords("InheritMetadataAccess").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index60))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index9, "KeyAttribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            instance.GetOrCreateEntityRecords("KeyAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index61))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "KeyedMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index125, "KeyedMeasure.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index72, "KeyedMeasure.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index62))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyedMeasure, row.KeyedMeasure.Id, index61, "KeyedMeasureAverage.KeyedMeasure");
                target.RelationshipIds.Add("KeyedMeasureId", row.KeyedMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "KeyedMeasureAverage.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasureAverage").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index63))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyedMeasure, row.KeyedMeasure.Id, index61, "KeyedMeasureRank.KeyedMeasure");
                target.RelationshipIds.Add("KeyedMeasureId", row.KeyedMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "KeyedMeasureRank.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasureRank").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index64))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.KeyedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.KeyedMeasure, row.KeyedMeasure.Id, index61, "KeyedMeasureSum.KeyedMeasure");
                target.RelationshipIds.Add("KeyedMeasureId", row.KeyedMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "KeyedMeasureSum.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("KeyedMeasureSum").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index65))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index22, "LastCalendarDay.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("LastCalendarDay").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index66))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarResult is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarResult, row.CalendarResult.Id, index22, "LastPresentCalendarObservation.CalendarResult");
                target.RelationshipIds.Add("CalendarResultId", row.CalendarResult.Id);
            }

            instance.GetOrCreateEntityRecords("LastPresentCalendarObservation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index67))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index126, "ManyToManyCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("ManyToManyCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index68))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index127, "ManyToManyRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("ManyToManyRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index69))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index126, "ManyToOneCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("ManyToOneCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index70))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index71))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "MaximumAttributeValue.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("MaximumAttributeValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index72))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceAttribute, row.SourceAttribute.Id, index8, "Measure.SourceAttribute");
                target.RelationshipIds.Add("SourceAttributeId", row.SourceAttribute.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index138, "Measure.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("Measure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index73))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index7, "MeasureArithmetic.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            if (row.LeftMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LeftMeasure, row.LeftMeasure.Id, index72, "MeasureArithmetic.LeftMeasure");
                target.RelationshipIds.Add("LeftMeasureId", row.LeftMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "MeasureArithmetic.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.MissingOperandPolicy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MissingOperandPolicy, row.MissingOperandPolicy.Id, index83, "MeasureArithmetic.MissingOperandPolicy");
                target.RelationshipIds.Add("MissingOperandPolicyId", row.MissingOperandPolicy.Id);
            }

            if (row.RightMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RightMeasure, row.RightMeasure.Id, index72, "MeasureArithmetic.RightMeasure");
                target.RelationshipIds.Add("RightMeasureId", row.RightMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureArithmetic").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index74))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "MeasureComparison.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            if (row.LeftMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LeftMeasure, row.LeftMeasure.Id, index72, "MeasureComparison.LeftMeasure");
                target.RelationshipIds.Add("LeftMeasureId", row.LeftMeasure.Id);
            }

            if (row.RightMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RightMeasure, row.RightMeasure.Id, index72, "MeasureComparison.RightMeasure");
                target.RelationshipIds.Add("RightMeasureId", row.RightMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureComparison").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index75))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ConditionCombination is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ConditionCombination, row.ConditionCombination.Id, index29, "MeasureCondition.ConditionCombination");
                target.RelationshipIds.Add("ConditionCombinationId", row.ConditionCombination.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureCondition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index76))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Negated is not null)
                target.Values.Add("Negated", row.Negated);
            if (row.MeasureComparison is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureComparison, row.MeasureComparison.Id, index74, "MeasureConditionComparison.MeasureComparison");
                target.RelationshipIds.Add("MeasureComparisonId", row.MeasureComparison.Id);
            }

            if (row.MeasureCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureCondition, row.MeasureCondition.Id, index75, "MeasureConditionComparison.MeasureCondition");
                target.RelationshipIds.Add("MeasureConditionId", row.MeasureCondition.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureConditionComparison").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index77))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MeasureCondition is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureCondition, row.MeasureCondition.Id, index75, "MeasureConditionPresence.MeasureCondition");
                target.RelationshipIds.Add("MeasureConditionId", row.MeasureCondition.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "MeasureConditionPresence.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PresenceExpectation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PresenceExpectation, row.PresenceExpectation.Id, index112, "MeasureConditionPresence.PresenceExpectation");
                target.RelationshipIds.Add("PresenceExpectationId", row.PresenceExpectation.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureConditionPresence").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index78))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IntegerValue is not null)
                target.Values.Add("IntegerValue", row.IntegerValue);
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "MeasureConstant.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureConstant").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index79))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index35, "MeasureTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "MeasureTranslation.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index80))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MetadataPermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index81))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index82))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "MinimumAttributeValue.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("MinimumAttributeValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index83))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MissingOperandPolicy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index84))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PresenceExpectation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PresenceExpectation, row.PresenceExpectation.Id, index112, "MissingValue.PresenceExpectation");
                target.RelationshipIds.Add("PresenceExpectationId", row.PresenceExpectation.Id);
            }

            instance.GetOrCreateEntityRecords("MissingValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index85))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ModelPermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index86))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index7, "Multiplication.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Multiplication").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index87))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index56, "NaturalHierarchy.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            instance.GetOrCreateEntityRecords("NaturalHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index88))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "NumericEquality.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericEquality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index89))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "NumericGreaterOrEqual.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericGreaterOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index90))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "NumericGreaterThan.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericGreaterThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index91))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "NumericInequality.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericInequality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index92))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "NumericLessOrEqual.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericLessOrEqual").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index93))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonOperator is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ComparisonOperator, row.ComparisonOperator.Id, index27, "NumericLessThan.ComparisonOperator");
                target.RelationshipIds.Add("ComparisonOperatorId", row.ComparisonOperator.Id);
            }

            instance.GetOrCreateEntityRecords("NumericLessThan").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index94))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index126, "OneToManyCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("OneToManyCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index95))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index126, "OneToOneCardinality.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            instance.GetOrCreateEntityRecords("OneToOneCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index96))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index9, "ParentAttribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            instance.GetOrCreateEntityRecords("ParentAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index97))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index5, "Perspective.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            instance.GetOrCreateEntityRecords("Perspective").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index98))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Attribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Attribute, row.Attribute.Id, index8, "PerspectiveAttribute.Attribute");
                target.RelationshipIds.Add("AttributeId", row.Attribute.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index97, "PerspectiveAttribute.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index99))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Hierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Hierarchy, row.Hierarchy.Id, index55, "PerspectiveHierarchy.Hierarchy");
                target.RelationshipIds.Add("HierarchyId", row.Hierarchy.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index97, "PerspectiveHierarchy.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index100))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PerspectiveMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index97, "PerspectiveMeasure.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index101))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index97, "PerspectiveTable.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index138, "PerspectiveTable.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index102))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index35, "PerspectiveTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index97, "PerspectiveTranslation.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index103))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Occurrences is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Occurrences, row.Occurrences.Id, index72, "Population.Occurrences");
                target.RelationshipIds.Add("OccurrencesId", row.Occurrences.Id);
            }

            instance.GetOrCreateEntityRecords("Population").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index104))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Position is not null)
                target.Values.Add("Position", row.Position);
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PopulationItem.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index106, "PopulationItem.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index72, "PopulationItem.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index105))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Offset is not null)
                target.Values.Add("Offset", row.Offset);
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PopulationOffset.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index106, "PopulationOffset.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index72, "PopulationOffset.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationOffset").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index106))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index103, "PopulationOrder.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.SortMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortMeasure, row.SortMeasure.Id, index72, "PopulationOrder.SortMeasure");
                target.RelationshipIds.Add("SortMeasureId", row.SortMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index107))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PopulationPosition.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index106, "PopulationPosition.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationPosition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index108))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PopulationRank.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index106, "PopulationRank.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationRank").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index109))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index103, "PopulationRole.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.Relationship is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Relationship, row.Relationship.Id, index125, "PopulationRole.Relationship");
                target.RelationshipIds.Add("RelationshipId", row.Relationship.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index110))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PopulationSum.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index103, "PopulationSum.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index72, "PopulationSum.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationSum").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index111))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "PopulationTotal.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Population is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Population, row.Population.Id, index103, "PopulationTotal.Population");
                target.RelationshipIds.Add("PopulationId", row.Population.Id);
            }

            if (row.SourceMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceMeasure, row.SourceMeasure.Id, index72, "PopulationTotal.SourceMeasure");
                target.RelationshipIds.Add("SourceMeasureId", row.SourceMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("PopulationTotal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index112))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("PresenceExpectation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index113))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PresenceExpectation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PresenceExpectation, row.PresenceExpectation.Id, index112, "PresentValue.PresenceExpectation");
                target.RelationshipIds.Add("PresenceExpectationId", row.PresenceExpectation.Id);
            }

            instance.GetOrCreateEntityRecords("PresentValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index114))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MissingOperandPolicy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MissingOperandPolicy, row.MissingOperandPolicy.Id, index83, "PropagateMissingOperands.MissingOperandPolicy");
                target.RelationshipIds.Add("MissingOperandPolicyId", row.MissingOperandPolicy.Id);
            }

            instance.GetOrCreateEntityRecords("PropagateMissingOperands").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index115))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DenominatorMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DenominatorMeasure, row.DenominatorMeasure.Id, index72, "RatioMeasure.DenominatorMeasure");
                target.RelationshipIds.Add("DenominatorMeasureId", row.DenominatorMeasure.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "RatioMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.NumeratorMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NumeratorMeasure, row.NumeratorMeasure.Id, index72, "RatioMeasure.NumeratorMeasure");
                target.RelationshipIds.Add("NumeratorMeasureId", row.NumeratorMeasure.Id);
            }

            instance.GetOrCreateEntityRecords("RatioMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index116))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "ReadAndRefreshModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("ReadAndRefreshModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index117))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index80, "ReadMetadata.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            instance.GetOrCreateEntityRecords("ReadMetadata").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index118))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "ReadModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("ReadModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index119))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index127, "ReferencedRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("ReferencedRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index120))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ReferentialIntegrityGuarantee").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index121))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "RefreshModel.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("RefreshModel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index122))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeKind, row.AttributeKind.Id, index9, "RegularAttribute.AttributeKind");
                target.RelationshipIds.Add("AttributeKindId", row.AttributeKind.Id);
            }

            instance.GetOrCreateEntityRecords("RegularAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index123))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index127, "RegularRelationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            instance.GetOrCreateEntityRecords("RegularRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index124))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataSourceKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataSourceKind, row.DataSourceKind.Id, index40, "RelationalSource.DataSourceKind");
                target.RelationshipIds.Add("DataSourceKindId", row.DataSourceKind.Id);
            }

            instance.GetOrCreateEntityRecords("RelationalSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index125))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index34, "Relationship.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            if (row.ExplicitFilterPath is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExplicitFilterPath, row.ExplicitFilterPath.Id, index48, "Relationship.ExplicitFilterPath");
                target.RelationshipIds.Add("ExplicitFilterPathId", row.ExplicitFilterPath.Id);
            }

            if (row.FromAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromAttribute, row.FromAttribute.Id, index8, "Relationship.FromAttribute");
                target.RelationshipIds.Add("FromAttributeId", row.FromAttribute.Id);
            }

            if (row.FromTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromTable, row.FromTable.Id, index138, "Relationship.FromTable");
                target.RelationshipIds.Add("FromTableId", row.FromTable.Id);
            }

            if (row.GranularityAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GranularityAttribute, row.GranularityAttribute.Id, index8, "Relationship.GranularityAttribute");
                target.RelationshipIds.Add("GranularityAttributeId", row.GranularityAttribute.Id);
            }

            if (row.IntermediateTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IntermediateTable, row.IntermediateTable.Id, index138, "Relationship.IntermediateTable");
                target.RelationshipIds.Add("IntermediateTableId", row.IntermediateTable.Id);
            }

            if (row.ReferentialIntegrityGuarantee is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ReferentialIntegrityGuarantee, row.ReferentialIntegrityGuarantee.Id, index120, "Relationship.ReferentialIntegrityGuarantee");
                target.RelationshipIds.Add("ReferentialIntegrityGuaranteeId", row.ReferentialIntegrityGuarantee.Id);
            }

            if (row.RelationshipCardinality is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipCardinality, row.RelationshipCardinality.Id, index126, "Relationship.RelationshipCardinality");
                target.RelationshipIds.Add("RelationshipCardinalityId", row.RelationshipCardinality.Id);
            }

            if (row.RelationshipKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RelationshipKind, row.RelationshipKind.Id, index127, "Relationship.RelationshipKind");
                target.RelationshipIds.Add("RelationshipKindId", row.RelationshipKind.Id);
            }

            if (row.ToAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ToAttribute, row.ToAttribute.Id, index8, "Relationship.ToAttribute");
                target.RelationshipIds.Add("ToAttributeId", row.ToAttribute.Id);
            }

            if (row.ToTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ToTable, row.ToTable.Id, index138, "Relationship.ToTable");
                target.RelationshipIds.Add("ToTableId", row.ToTable.Id);
            }

            instance.GetOrCreateEntityRecords("Relationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index126))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RelationshipCardinality").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index127))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RelationshipKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index128))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeRelationshipType is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeRelationshipType, row.AttributeRelationshipType.Id, index12, "RigidAttributeRelationship.AttributeRelationshipType");
                target.RelationshipIds.Add("AttributeRelationshipTypeId", row.AttributeRelationshipType.Id);
            }

            instance.GetOrCreateEntityRecords("RigidAttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index129))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MemberName is not null)
                target.Values.Add("MemberName", row.MemberName);
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index130, "RoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index131, "RoleMember.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("RoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index130))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RoleMemberKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index131))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index5, "SecurityRole.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            if (row.ModelPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ModelPermission, row.ModelPermission.Id, index85, "SecurityRole.ModelPermission");
                target.RelationshipIds.Add("ModelPermissionId", row.ModelPermission.Id);
            }

            instance.GetOrCreateEntityRecords("SecurityRole").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index132))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PopulationOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PopulationOrder, row.PopulationOrder.Id, index106, "SelectedPopulationOrder.PopulationOrder");
                target.RelationshipIds.Add("PopulationOrderId", row.PopulationOrder.Id);
            }

            instance.GetOrCreateEntityRecords("SelectedPopulationOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index133))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index72, "SelectedPopulationReading.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("SelectedPopulationReading").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index134))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.SortAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SortAttribute, row.SortAttribute.Id, index8, "SortByAttribute.SortAttribute");
                target.RelationshipIds.Add("SortAttributeId", row.SortAttribute.Id);
            }

            if (row.SourceAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SourceAttribute, row.SourceAttribute.Id, index8, "SortByAttribute.SourceAttribute");
                target.RelationshipIds.Add("SourceAttributeId", row.SourceAttribute.Id);
            }

            instance.GetOrCreateEntityRecords("SortByAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index135))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ArithmeticOperation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ArithmeticOperation, row.ArithmeticOperation.Id, index7, "Subtraction.ArithmeticOperation");
                target.RelationshipIds.Add("ArithmeticOperationId", row.ArithmeticOperation.Id);
            }

            instance.GetOrCreateEntityRecords("Subtraction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index136))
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

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index137))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeSummarization is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AttributeSummarization, row.AttributeSummarization.Id, index13, "SumAttributeValues.AttributeSummarization");
                target.RelationshipIds.Add("AttributeSummarizationId", row.AttributeSummarization.Id);
            }

            instance.GetOrCreateEntityRecords("SumAttributeValues").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index138))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AnalyticsModel, row.AnalyticsModel.Id, index5, "Table.AnalyticsModel");
                target.RelationshipIds.Add("AnalyticsModelId", row.AnalyticsModel.Id);
            }

            if (row.DataCategory is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataCategory, row.DataCategory.Id, index36, "Table.DataCategory");
                target.RelationshipIds.Add("DataCategoryId", row.DataCategory.Id);
            }

            if (row.TableKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableKind, row.TableKind.Id, index139, "Table.TableKind");
                target.RelationshipIds.Add("TableKindId", row.TableKind.Id);
            }

            instance.GetOrCreateEntityRecords("Table").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index139))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("TableKind").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index140))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.MetadataPermission is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MetadataPermission, row.MetadataPermission.Id, index80, "TablePermission.MetadataPermission");
                target.RelationshipIds.Add("MetadataPermissionId", row.MetadataPermission.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index131, "TablePermission.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index138, "TablePermission.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("TablePermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index141))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index35, "TableTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Table is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Table, row.Table.Id, index138, "TableTranslation.Table");
                target.RelationshipIds.Add("TableId", row.Table.Id);
            }

            instance.GetOrCreateEntityRecords("TableTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index142))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MissingOperandPolicy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MissingOperandPolicy, row.MissingOperandPolicy.Id, index83, "TreatMissingOperandsAsZero.MissingOperandPolicy");
                target.RelationshipIds.Add("MissingOperandPolicyId", row.MissingOperandPolicy.Id);
            }

            instance.GetOrCreateEntityRecords("TreatMissingOperandsAsZero").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index143))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CrossFilterDirection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CrossFilterDirection, row.CrossFilterDirection.Id, index34, "UnidirectionalCrossFiltering.CrossFilterDirection");
                target.RelationshipIds.Add("CrossFilterDirectionId", row.CrossFilterDirection.Id);
            }

            instance.GetOrCreateEntityRecords("UnidirectionalCrossFiltering").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index144))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index56, "UnnaturalHierarchy.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            instance.GetOrCreateEntityRecords("UnnaturalHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index145))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.HierarchyKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.HierarchyKind, row.HierarchyKind.Id, index56, "UnspecifiedHierarchyStructure.HierarchyKind");
                target.RelationshipIds.Add("HierarchyKindId", row.HierarchyKind.Id);
            }

            instance.GetOrCreateEntityRecords("UnspecifiedHierarchyStructure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index146))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index130, "UserRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("UserRoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index147))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalendarDaySelection is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CalendarDaySelection, row.CalendarDaySelection.Id, index19, "WholeCalendarPeriod.CalendarDaySelection");
                target.RelationshipIds.Add("CalendarDaySelectionId", row.CalendarDaySelection.Id);
            }

            instance.GetOrCreateEntityRecords("WholeCalendarPeriod").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index148))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index130, "WindowsGroupRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("WindowsGroupRoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index149))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.RoleMemberKind is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RoleMemberKind, row.RoleMemberKind.Id, index130, "WindowsUserRoleMember.RoleMemberKind");
                target.RelationshipIds.Add("RoleMemberKindId", row.RoleMemberKind.Id);
            }

            instance.GetOrCreateEntityRecords("WindowsUserRoleMember").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}