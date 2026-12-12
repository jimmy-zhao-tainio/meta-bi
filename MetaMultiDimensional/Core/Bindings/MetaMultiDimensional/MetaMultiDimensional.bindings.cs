// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaMultiDimensional;
public sealed class MetaMultiDimensionalWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaMultiDimensional.MetaMultiDimensionalModel>
{
    public global::MetaMultiDimensional.MetaMultiDimensionalModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaMultiDimensional", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaMultiDimensional' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaMultiDimensional.MetaMultiDimensionalModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.ActionTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ActionTranslation"))
        {
            var row = new global::MetaMultiDimensional.ActionTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.ActionTranslationList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.AttributeRelationship>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationship"))
        {
            var row = new global::MetaMultiDimensional.AttributeRelationship
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.RelationshipType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RelationshipType");
            typed.AttributeRelationshipList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.AttributeTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeTranslation"))
        {
            var row = new global::MetaMultiDimensional.AttributeTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.AttributeTranslationList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.CellPermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CellPermission"))
        {
            var row = new global::MetaMultiDimensional.CellPermission
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Expression");
            typed.CellPermissionList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Cube>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Cube"))
        {
            var row = new global::MetaMultiDimensional.Cube
            {
                Id = source.Id
            };
            row.DefaultMeasureName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DefaultMeasureName");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.ProcessingMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ProcessingMode");
            row.StorageMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "StorageMode");
            typed.CubeList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.CubeAction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeAction"))
        {
            var row = new global::MetaMultiDimensional.CubeAction
            {
                Id = source.Id
            };
            row.ActionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ActionType");
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Expression");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Target = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Target");
            row.TargetKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetKind");
            typed.CubeActionList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.CubeDimension>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeDimension"))
        {
            var row = new global::MetaMultiDimensional.CubeDimension
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.RoleName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RoleName");
            typed.CubeDimensionList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.CubeTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeTranslation"))
        {
            var row = new global::MetaMultiDimensional.CubeTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.CubeTranslationList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Culture>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Culture"))
        {
            var row = new global::MetaMultiDimensional.Culture
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.LanguageId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "LanguageId");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.CultureList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Dimension>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Dimension"))
        {
            var row = new global::MetaMultiDimensional.Dimension
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DimensionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DimensionType");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.ProcessingGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ProcessingGroup");
            row.ProcessingMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ProcessingMode");
            row.SourceName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceName");
            row.StorageMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "StorageMode");
            typed.DimensionList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.DimensionAttribute>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionAttribute"))
        {
            var row = new global::MetaMultiDimensional.DimensionAttribute
            {
                Id = source.Id
            };
            row.AttributeHierarchyEnabled = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AttributeHierarchyEnabled");
            row.AttributeHierarchyVisible = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AttributeHierarchyVisible");
            row.DataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "DataTypeId");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.IsKey = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsKey");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.OrderBy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "OrderBy");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            row.SourceName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceName");
            row.Usage = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Usage");
            typed.DimensionAttributeList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.DimensionHierarchy>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionHierarchy"))
        {
            var row = new global::MetaMultiDimensional.DimensionHierarchy
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.HierarchyType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "HierarchyType");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DimensionHierarchyList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.DimensionHierarchyLevel>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionHierarchyLevel"))
        {
            var row = new global::MetaMultiDimensional.DimensionHierarchyLevel
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            typed.DimensionHierarchyLevelList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.DimensionPermission>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionPermission"))
        {
            var row = new global::MetaMultiDimensional.DimensionPermission
            {
                Id = source.Id
            };
            row.AllowedSetExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AllowedSetExpression");
            row.DefaultMemberExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DefaultMemberExpression");
            row.DeniedSetExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DeniedSetExpression");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.VisualTotals = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "VisualTotals");
            typed.DimensionPermissionList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.DimensionTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionTranslation"))
        {
            var row = new global::MetaMultiDimensional.DimensionTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.DimensionTranslationList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.DimensionUsage>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionUsage"))
        {
            var row = new global::MetaMultiDimensional.DimensionUsage
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.FactKeySourceName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FactKeySourceName");
            row.IsRequired = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsRequired");
            row.RoleName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "RoleName");
            row.UsageKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "UsageKind");
            typed.DimensionUsageList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Kpi>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Kpi"))
        {
            var row = new global::MetaMultiDimensional.Kpi
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.GoalExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "GoalExpression");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.StatusExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "StatusExpression");
            row.StatusGraphic = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "StatusGraphic");
            row.TrendExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TrendExpression");
            row.TrendGraphic = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "TrendGraphic");
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ValueExpression");
            typed.KpiList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.KpiTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KpiTranslation"))
        {
            var row = new global::MetaMultiDimensional.KpiTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.KpiTranslationList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.MdxCalculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MdxCalculation"))
        {
            var row = new global::MetaMultiDimensional.MdxCalculation
            {
                Id = source.Id
            };
            row.CalculationKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "CalculationKind");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DisplayFolder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayFolder");
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Expression");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.SolveOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SolveOrder");
            typed.MdxCalculationList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Measure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = new global::MetaMultiDimensional.Measure
            {
                Id = source.Id
            };
            row.AggregateFunction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "AggregateFunction");
            row.DataTypeId = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DataTypeId");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DisplayFolder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayFolder");
            row.FormatString = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "FormatString");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.NullProcessing = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "NullProcessing");
            row.SourceName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceName");
            typed.MeasureList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.MeasureGroup>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureGroup"))
        {
            var row = new global::MetaMultiDimensional.MeasureGroup
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.ProcessingMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ProcessingMode");
            row.SourceName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceName");
            row.StorageMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "StorageMode");
            typed.MeasureGroupList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.MeasureTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureTranslation"))
        {
            var row = new global::MetaMultiDimensional.MeasureTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.MeasureTranslationList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.MultiDimensionalDatabase>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiDimensionalDatabase"))
        {
            var row = new global::MetaMultiDimensional.MultiDimensionalDatabase
            {
                Id = source.Id
            };
            row.Collation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Collation");
            row.DefaultLanguage = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DefaultLanguage");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.MultiDimensionalDatabaseList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.MultiDimensionalDataSource>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiDimensionalDataSource"))
        {
            var row = new global::MetaMultiDimensional.MultiDimensionalDataSource
            {
                Id = source.Id
            };
            row.ConnectionReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ConnectionReference");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Provider = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Provider");
            row.SourceKind = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceKind");
            typed.MultiDimensionalDataSourceList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.NamedSet>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedSet"))
        {
            var row = new global::MetaMultiDimensional.NamedSet
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.DisplayFolder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DisplayFolder");
            row.Expression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Expression");
            row.IsDynamic = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsDynamic");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.NamedSetList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.NamedSetTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedSetTranslation"))
        {
            var row = new global::MetaMultiDimensional.NamedSetTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.NamedSetTranslationList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Partition>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Partition"))
        {
            var row = new global::MetaMultiDimensional.Partition
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Ordinal");
            row.ProcessingMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ProcessingMode");
            row.SliceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SliceExpression");
            row.SourceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SourceExpression");
            row.StorageMode = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "StorageMode");
            typed.PartitionList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.Perspective>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Perspective"))
        {
            var row = new global::MetaMultiDimensional.Perspective
            {
                Id = source.Id
            };
            row.DefaultMeasureName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "DefaultMeasureName");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.PerspectiveList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveAction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveAction"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveAction
            {
                Id = source.Id
            };
            typed.PerspectiveActionList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveCalculation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveCalculation"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveCalculation
            {
                Id = source.Id
            };
            typed.PerspectiveCalculationList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveDimension>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveDimension"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveDimension
            {
                Id = source.Id
            };
            typed.PerspectiveDimensionList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveKpi>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveKpi"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveKpi
            {
                Id = source.Id
            };
            typed.PerspectiveKpiList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveMeasure>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasure"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveMeasure
            {
                Id = source.Id
            };
            typed.PerspectiveMeasureList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveMeasureGroup>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasureGroup"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveMeasureGroup
            {
                Id = source.Id
            };
            typed.PerspectiveMeasureGroupList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveNamedSet>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveNamedSet"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveNamedSet
            {
                Id = source.Id
            };
            typed.PerspectiveNamedSetList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.PerspectiveTranslation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTranslation"))
        {
            var row = new global::MetaMultiDimensional.PerspectiveTranslation
            {
                Id = source.Id
            };
            row.Caption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Caption");
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            typed.PerspectiveTranslationList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.RoleMember>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMember"))
        {
            var row = new global::MetaMultiDimensional.RoleMember
            {
                Id = source.Id
            };
            row.MemberName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "MemberName");
            row.MemberSid = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "MemberSid");
            typed.RoleMemberList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaMultiDimensional.SecurityRole>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SecurityRole"))
        {
            var row = new global::MetaMultiDimensional.SecurityRole
            {
                Id = source.Id
            };
            row.Description = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Description");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            row.Permission = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Permission");
            typed.SecurityRoleList.Add(row);
            index37.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ActionTranslation"))
        {
            var row = index0[source.Id];
            row.CubeAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeActionId", index5);
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeRelationship"))
        {
            var row = index1[source.Id];
            row.ChildAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ChildAttributeId", index10);
            row.ParentAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParentAttributeId", index10);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "AttributeTranslation"))
        {
            var row = index2[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
            row.DimensionAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionAttributeId", index10);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CellPermission"))
        {
            var row = index3[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Cube"))
        {
            var row = index4[source.Id];
            row.MultiDimensionalDatabase = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiDimensionalDatabaseId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeAction"))
        {
            var row = index5[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeDimension"))
        {
            var row = index6[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
            row.Dimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CubeTranslation"))
        {
            var row = index7[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Culture"))
        {
            var row = index8[source.Id];
            row.MultiDimensionalDatabase = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiDimensionalDatabaseId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Dimension"))
        {
            var row = index9[source.Id];
            row.MultiDimensionalDatabase = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiDimensionalDatabaseId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionAttribute"))
        {
            var row = index10[source.Id];
            row.Dimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionHierarchy"))
        {
            var row = index11[source.Id];
            row.Dimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionHierarchyLevel"))
        {
            var row = index12[source.Id];
            row.DimensionAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionAttributeId", index10);
            row.DimensionHierarchy = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionHierarchyId", index11);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionPermission"))
        {
            var row = index13[source.Id];
            row.DimensionAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionAttributeId", index10);
            row.Dimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionId", index9);
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionTranslation"))
        {
            var row = index14[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
            row.Dimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DimensionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DimensionUsage"))
        {
            var row = index15[source.Id];
            row.CubeDimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeDimensionId", index6);
            row.GranularityAttribute = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "GranularityAttributeId", index10);
            row.IntermediateMeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "IntermediateMeasureGroupId", index20);
            row.MeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureGroupId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Kpi"))
        {
            var row = index16[source.Id];
            row.AssociatedMeasure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "AssociatedMeasureId", index19);
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "KpiTranslation"))
        {
            var row = index17[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
            row.Kpi = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KpiId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MdxCalculation"))
        {
            var row = index18[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Measure"))
        {
            var row = index19[source.Id];
            row.MeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureGroupId", index20);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureGroup"))
        {
            var row = index20[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MeasureTranslation"))
        {
            var row = index21[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index19);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiDimensionalDataSource"))
        {
            var row = index23[source.Id];
            row.MultiDimensionalDatabase = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiDimensionalDatabaseId", index22);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedSet"))
        {
            var row = index24[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedSetTranslation"))
        {
            var row = index25[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
            row.NamedSet = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NamedSetId", index24);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Partition"))
        {
            var row = index26[source.Id];
            row.MeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureGroupId", index20);
            row.MultiDimensionalDataSource = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalTarget(source, "MultiDimensionalDataSourceId", index23);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Perspective"))
        {
            var row = index27[source.Id];
            row.Cube = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeId", index4);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveAction"))
        {
            var row = index28[source.Id];
            row.CubeAction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeActionId", index5);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveCalculation"))
        {
            var row = index29[source.Id];
            row.MdxCalculation = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MdxCalculationId", index18);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveDimension"))
        {
            var row = index30[source.Id];
            row.CubeDimension = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CubeDimensionId", index6);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveKpi"))
        {
            var row = index31[source.Id];
            row.Kpi = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "KpiId", index16);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasure"))
        {
            var row = index32[source.Id];
            row.Measure = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureId", index19);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveMeasureGroup"))
        {
            var row = index33[source.Id];
            row.MeasureGroup = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MeasureGroupId", index20);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveNamedSet"))
        {
            var row = index34[source.Id];
            row.NamedSet = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NamedSetId", index24);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PerspectiveTranslation"))
        {
            var row = index35[source.Id];
            row.Culture = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CultureId", index8);
            row.Perspective = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PerspectiveId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RoleMember"))
        {
            var row = index36[source.Id];
            row.SecurityRole = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SecurityRoleId", index37);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SecurityRole"))
        {
            var row = index37[source.Id];
            row.MultiDimensionalDatabase = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiDimensionalDatabaseId", index22);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaMultiDimensional.MetaMultiDimensionalModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaMultiDimensional"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ActionTranslationList, row => row.Id, "ActionTranslation");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeRelationshipList, row => row.Id, "AttributeRelationship");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.AttributeTranslationList, row => row.Id, "AttributeTranslation");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CellPermissionList, row => row.Id, "CellPermission");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeList, row => row.Id, "Cube");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeActionList, row => row.Id, "CubeAction");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeDimensionList, row => row.Id, "CubeDimension");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CubeTranslationList, row => row.Id, "CubeTranslation");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CultureList, row => row.Id, "Culture");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionList, row => row.Id, "Dimension");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionAttributeList, row => row.Id, "DimensionAttribute");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionHierarchyList, row => row.Id, "DimensionHierarchy");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionHierarchyLevelList, row => row.Id, "DimensionHierarchyLevel");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionPermissionList, row => row.Id, "DimensionPermission");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionTranslationList, row => row.Id, "DimensionTranslation");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DimensionUsageList, row => row.Id, "DimensionUsage");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KpiList, row => row.Id, "Kpi");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.KpiTranslationList, row => row.Id, "KpiTranslation");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MdxCalculationList, row => row.Id, "MdxCalculation");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureList, row => row.Id, "Measure");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureGroupList, row => row.Id, "MeasureGroup");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MeasureTranslationList, row => row.Id, "MeasureTranslation");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiDimensionalDatabaseList, row => row.Id, "MultiDimensionalDatabase");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiDimensionalDataSourceList, row => row.Id, "MultiDimensionalDataSource");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedSetList, row => row.Id, "NamedSet");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedSetTranslationList, row => row.Id, "NamedSetTranslation");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PartitionList, row => row.Id, "Partition");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveList, row => row.Id, "Perspective");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveActionList, row => row.Id, "PerspectiveAction");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveCalculationList, row => row.Id, "PerspectiveCalculation");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveDimensionList, row => row.Id, "PerspectiveDimension");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveKpiList, row => row.Id, "PerspectiveKpi");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveMeasureList, row => row.Id, "PerspectiveMeasure");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveMeasureGroupList, row => row.Id, "PerspectiveMeasureGroup");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveNamedSetList, row => row.Id, "PerspectiveNamedSet");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PerspectiveTranslationList, row => row.Id, "PerspectiveTranslation");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RoleMemberList, row => row.Id, "RoleMember");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SecurityRoleList, row => row.Id, "SecurityRole");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.CubeAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CubeAction, row.CubeAction.Id, index5, "ActionTranslation.CubeAction");
                target.RelationshipIds.Add("CubeActionId", row.CubeAction.Id);
            }

            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "ActionTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            instance.GetOrCreateEntityRecords("ActionTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.RelationshipType is not null)
                target.Values.Add("RelationshipType", row.RelationshipType);
            if (row.ChildAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ChildAttribute, row.ChildAttribute.Id, index10, "AttributeRelationship.ChildAttribute");
                target.RelationshipIds.Add("ChildAttributeId", row.ChildAttribute.Id);
            }

            if (row.ParentAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParentAttribute, row.ParentAttribute.Id, index10, "AttributeRelationship.ParentAttribute");
                target.RelationshipIds.Add("ParentAttributeId", row.ParentAttribute.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeRelationship").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "AttributeTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.DimensionAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DimensionAttribute, row.DimensionAttribute.Id, index10, "AttributeTranslation.DimensionAttribute");
                target.RelationshipIds.Add("DimensionAttributeId", row.DimensionAttribute.Id);
            }

            instance.GetOrCreateEntityRecords("AttributeTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Expression is not null)
                target.Values.Add("Expression", row.Expression);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "CellPermission.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index37, "CellPermission.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("CellPermission").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefaultMeasureName is not null)
                target.Values.Add("DefaultMeasureName", row.DefaultMeasureName);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.ProcessingMode is not null)
                target.Values.Add("ProcessingMode", row.ProcessingMode);
            if (row.StorageMode is not null)
                target.Values.Add("StorageMode", row.StorageMode);
            if (row.MultiDimensionalDatabase is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiDimensionalDatabase, row.MultiDimensionalDatabase.Id, index22, "Cube.MultiDimensionalDatabase");
                target.RelationshipIds.Add("MultiDimensionalDatabaseId", row.MultiDimensionalDatabase.Id);
            }

            instance.GetOrCreateEntityRecords("Cube").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ActionType is not null)
                target.Values.Add("ActionType", row.ActionType);
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Expression is not null)
                target.Values.Add("Expression", row.Expression);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Target is not null)
                target.Values.Add("Target", row.Target);
            if (row.TargetKind is not null)
                target.Values.Add("TargetKind", row.TargetKind);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "CubeAction.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            instance.GetOrCreateEntityRecords("CubeAction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.RoleName is not null)
                target.Values.Add("RoleName", row.RoleName);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "CubeDimension.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            if (row.Dimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Dimension, row.Dimension.Id, index9, "CubeDimension.Dimension");
                target.RelationshipIds.Add("DimensionId", row.Dimension.Id);
            }

            instance.GetOrCreateEntityRecords("CubeDimension").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Caption is not null)
                target.Values.Add("Caption", row.Caption);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "CubeTranslation.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "CubeTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            instance.GetOrCreateEntityRecords("CubeTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.LanguageId is not null)
                target.Values.Add("LanguageId", row.LanguageId);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.MultiDimensionalDatabase is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiDimensionalDatabase, row.MultiDimensionalDatabase.Id, index22, "Culture.MultiDimensionalDatabase");
                target.RelationshipIds.Add("MultiDimensionalDatabaseId", row.MultiDimensionalDatabase.Id);
            }

            instance.GetOrCreateEntityRecords("Culture").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DimensionType is not null)
                target.Values.Add("DimensionType", row.DimensionType);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.ProcessingGroup is not null)
                target.Values.Add("ProcessingGroup", row.ProcessingGroup);
            if (row.ProcessingMode is not null)
                target.Values.Add("ProcessingMode", row.ProcessingMode);
            if (row.SourceName is not null)
                target.Values.Add("SourceName", row.SourceName);
            if (row.StorageMode is not null)
                target.Values.Add("StorageMode", row.StorageMode);
            if (row.MultiDimensionalDatabase is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiDimensionalDatabase, row.MultiDimensionalDatabase.Id, index22, "Dimension.MultiDimensionalDatabase");
                target.RelationshipIds.Add("MultiDimensionalDatabaseId", row.MultiDimensionalDatabase.Id);
            }

            instance.GetOrCreateEntityRecords("Dimension").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AttributeHierarchyEnabled is not null)
                target.Values.Add("AttributeHierarchyEnabled", row.AttributeHierarchyEnabled);
            if (row.AttributeHierarchyVisible is not null)
                target.Values.Add("AttributeHierarchyVisible", row.AttributeHierarchyVisible);
            if (row.DataTypeId is not null)
                target.Values.Add("DataTypeId", row.DataTypeId);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.IsKey is not null)
                target.Values.Add("IsKey", row.IsKey);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.OrderBy is not null)
                target.Values.Add("OrderBy", row.OrderBy);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SourceName is not null)
                target.Values.Add("SourceName", row.SourceName);
            if (row.Usage is not null)
                target.Values.Add("Usage", row.Usage);
            if (row.Dimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Dimension, row.Dimension.Id, index9, "DimensionAttribute.Dimension");
                target.RelationshipIds.Add("DimensionId", row.Dimension.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionAttribute").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.HierarchyType is not null)
                target.Values.Add("HierarchyType", row.HierarchyType);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Dimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Dimension, row.Dimension.Id, index9, "DimensionHierarchy.Dimension");
                target.RelationshipIds.Add("DimensionId", row.Dimension.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionHierarchy").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.DimensionAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DimensionAttribute, row.DimensionAttribute.Id, index10, "DimensionHierarchyLevel.DimensionAttribute");
                target.RelationshipIds.Add("DimensionAttributeId", row.DimensionAttribute.Id);
            }

            if (row.DimensionHierarchy is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DimensionHierarchy, row.DimensionHierarchy.Id, index11, "DimensionHierarchyLevel.DimensionHierarchy");
                target.RelationshipIds.Add("DimensionHierarchyId", row.DimensionHierarchy.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionHierarchyLevel").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AllowedSetExpression is not null)
                target.Values.Add("AllowedSetExpression", row.AllowedSetExpression);
            if (row.DefaultMemberExpression is not null)
                target.Values.Add("DefaultMemberExpression", row.DefaultMemberExpression);
            if (row.DeniedSetExpression is not null)
                target.Values.Add("DeniedSetExpression", row.DeniedSetExpression);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.VisualTotals is not null)
                target.Values.Add("VisualTotals", row.VisualTotals);
            if (row.DimensionAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DimensionAttribute, row.DimensionAttribute.Id, index10, "DimensionPermission.DimensionAttribute");
                target.RelationshipIds.Add("DimensionAttributeId", row.DimensionAttribute.Id);
            }

            if (row.Dimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Dimension, row.Dimension.Id, index9, "DimensionPermission.Dimension");
                target.RelationshipIds.Add("DimensionId", row.Dimension.Id);
            }

            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index37, "DimensionPermission.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionPermission").Add(target);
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
            if (row.Culture is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "DimensionTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Dimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Dimension, row.Dimension.Id, index9, "DimensionTranslation.Dimension");
                target.RelationshipIds.Add("DimensionId", row.Dimension.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.FactKeySourceName is not null)
                target.Values.Add("FactKeySourceName", row.FactKeySourceName);
            if (row.IsRequired is not null)
                target.Values.Add("IsRequired", row.IsRequired);
            if (row.RoleName is not null)
                target.Values.Add("RoleName", row.RoleName);
            if (row.UsageKind is not null)
                target.Values.Add("UsageKind", row.UsageKind);
            if (row.CubeDimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CubeDimension, row.CubeDimension.Id, index6, "DimensionUsage.CubeDimension");
                target.RelationshipIds.Add("CubeDimensionId", row.CubeDimension.Id);
            }

            if (row.GranularityAttribute is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GranularityAttribute, row.GranularityAttribute.Id, index10, "DimensionUsage.GranularityAttribute");
                target.RelationshipIds.Add("GranularityAttributeId", row.GranularityAttribute.Id);
            }

            if (row.IntermediateMeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IntermediateMeasureGroup, row.IntermediateMeasureGroup.Id, index20, "DimensionUsage.IntermediateMeasureGroup");
                target.RelationshipIds.Add("IntermediateMeasureGroupId", row.IntermediateMeasureGroup.Id);
            }

            if (row.MeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureGroup, row.MeasureGroup.Id, index20, "DimensionUsage.MeasureGroup");
                target.RelationshipIds.Add("MeasureGroupId", row.MeasureGroup.Id);
            }

            instance.GetOrCreateEntityRecords("DimensionUsage").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.GoalExpression is not null)
                target.Values.Add("GoalExpression", row.GoalExpression);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.StatusExpression is not null)
                target.Values.Add("StatusExpression", row.StatusExpression);
            if (row.StatusGraphic is not null)
                target.Values.Add("StatusGraphic", row.StatusGraphic);
            if (row.TrendExpression is not null)
                target.Values.Add("TrendExpression", row.TrendExpression);
            if (row.TrendGraphic is not null)
                target.Values.Add("TrendGraphic", row.TrendGraphic);
            if (row.ValueExpression is not null)
                target.Values.Add("ValueExpression", row.ValueExpression);
            if (row.AssociatedMeasure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.AssociatedMeasure, row.AssociatedMeasure.Id, index19, "Kpi.AssociatedMeasure");
                target.RelationshipIds.Add("AssociatedMeasureId", row.AssociatedMeasure.Id);
            }

            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "Kpi.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            instance.GetOrCreateEntityRecords("Kpi").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "KpiTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Kpi is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Kpi, row.Kpi.Id, index16, "KpiTranslation.Kpi");
                target.RelationshipIds.Add("KpiId", row.Kpi.Id);
            }

            instance.GetOrCreateEntityRecords("KpiTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CalculationKind is not null)
                target.Values.Add("CalculationKind", row.CalculationKind);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DisplayFolder is not null)
                target.Values.Add("DisplayFolder", row.DisplayFolder);
            if (row.Expression is not null)
                target.Values.Add("Expression", row.Expression);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.SolveOrder is not null)
                target.Values.Add("SolveOrder", row.SolveOrder);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "MdxCalculation.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            instance.GetOrCreateEntityRecords("MdxCalculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.AggregateFunction is not null)
                target.Values.Add("AggregateFunction", row.AggregateFunction);
            if (row.DataTypeId is not null)
                target.Values.Add("DataTypeId", row.DataTypeId);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DisplayFolder is not null)
                target.Values.Add("DisplayFolder", row.DisplayFolder);
            if (row.FormatString is not null)
                target.Values.Add("FormatString", row.FormatString);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.NullProcessing is not null)
                target.Values.Add("NullProcessing", row.NullProcessing);
            if (row.SourceName is not null)
                target.Values.Add("SourceName", row.SourceName);
            if (row.MeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureGroup, row.MeasureGroup.Id, index20, "Measure.MeasureGroup");
                target.RelationshipIds.Add("MeasureGroupId", row.MeasureGroup.Id);
            }

            instance.GetOrCreateEntityRecords("Measure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.ProcessingMode is not null)
                target.Values.Add("ProcessingMode", row.ProcessingMode);
            if (row.SourceName is not null)
                target.Values.Add("SourceName", row.SourceName);
            if (row.StorageMode is not null)
                target.Values.Add("StorageMode", row.StorageMode);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "MeasureGroup.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureGroup").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "MeasureTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index19, "MeasureTranslation.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            instance.GetOrCreateEntityRecords("MeasureTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Collation is not null)
                target.Values.Add("Collation", row.Collation);
            if (row.DefaultLanguage is not null)
                target.Values.Add("DefaultLanguage", row.DefaultLanguage);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            instance.GetOrCreateEntityRecords("MultiDimensionalDatabase").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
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
            if (row.Provider is not null)
                target.Values.Add("Provider", row.Provider);
            if (row.SourceKind is not null)
                target.Values.Add("SourceKind", row.SourceKind);
            if (row.MultiDimensionalDatabase is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiDimensionalDatabase, row.MultiDimensionalDatabase.Id, index22, "MultiDimensionalDataSource.MultiDimensionalDatabase");
                target.RelationshipIds.Add("MultiDimensionalDatabaseId", row.MultiDimensionalDatabase.Id);
            }

            instance.GetOrCreateEntityRecords("MultiDimensionalDataSource").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.DisplayFolder is not null)
                target.Values.Add("DisplayFolder", row.DisplayFolder);
            if (row.Expression is not null)
                target.Values.Add("Expression", row.Expression);
            if (row.IsDynamic is not null)
                target.Values.Add("IsDynamic", row.IsDynamic);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "NamedSet.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            instance.GetOrCreateEntityRecords("NamedSet").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "NamedSetTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.NamedSet is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NamedSet, row.NamedSet.Id, index24, "NamedSetTranslation.NamedSet");
                target.RelationshipIds.Add("NamedSetId", row.NamedSet.Id);
            }

            instance.GetOrCreateEntityRecords("NamedSetTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ProcessingMode is not null)
                target.Values.Add("ProcessingMode", row.ProcessingMode);
            if (row.SliceExpression is not null)
                target.Values.Add("SliceExpression", row.SliceExpression);
            if (row.SourceExpression is not null)
                target.Values.Add("SourceExpression", row.SourceExpression);
            if (row.StorageMode is not null)
                target.Values.Add("StorageMode", row.StorageMode);
            if (row.MeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureGroup, row.MeasureGroup.Id, index20, "Partition.MeasureGroup");
                target.RelationshipIds.Add("MeasureGroupId", row.MeasureGroup.Id);
            }

            if (row.MultiDimensionalDataSource is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiDimensionalDataSource, row.MultiDimensionalDataSource.Id, index23, "Partition.MultiDimensionalDataSource");
                target.RelationshipIds.Add("MultiDimensionalDataSourceId", row.MultiDimensionalDataSource.Id);
            }

            instance.GetOrCreateEntityRecords("Partition").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DefaultMeasureName is not null)
                target.Values.Add("DefaultMeasureName", row.DefaultMeasureName);
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Cube is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Cube, row.Cube.Id, index4, "Perspective.Cube");
                target.RelationshipIds.Add("CubeId", row.Cube.Id);
            }

            instance.GetOrCreateEntityRecords("Perspective").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CubeAction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CubeAction, row.CubeAction.Id, index5, "PerspectiveAction.CubeAction");
                target.RelationshipIds.Add("CubeActionId", row.CubeAction.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveAction.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveAction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MdxCalculation is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MdxCalculation, row.MdxCalculation.Id, index18, "PerspectiveCalculation.MdxCalculation");
                target.RelationshipIds.Add("MdxCalculationId", row.MdxCalculation.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveCalculation.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveCalculation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CubeDimension is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CubeDimension, row.CubeDimension.Id, index6, "PerspectiveDimension.CubeDimension");
                target.RelationshipIds.Add("CubeDimensionId", row.CubeDimension.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveDimension.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveDimension").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Kpi is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Kpi, row.Kpi.Id, index16, "PerspectiveKpi.Kpi");
                target.RelationshipIds.Add("KpiId", row.Kpi.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveKpi.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveKpi").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Measure is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Measure, row.Measure.Id, index19, "PerspectiveMeasure.Measure");
                target.RelationshipIds.Add("MeasureId", row.Measure.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveMeasure.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveMeasure").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MeasureGroup is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MeasureGroup, row.MeasureGroup.Id, index20, "PerspectiveMeasureGroup.MeasureGroup");
                target.RelationshipIds.Add("MeasureGroupId", row.MeasureGroup.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveMeasureGroup.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveMeasureGroup").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NamedSet is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NamedSet, row.NamedSet.Id, index24, "PerspectiveNamedSet.NamedSet");
                target.RelationshipIds.Add("NamedSetId", row.NamedSet.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveNamedSet.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveNamedSet").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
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
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Culture, row.Culture.Id, index8, "PerspectiveTranslation.Culture");
                target.RelationshipIds.Add("CultureId", row.Culture.Id);
            }

            if (row.Perspective is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Perspective, row.Perspective.Id, index27, "PerspectiveTranslation.Perspective");
                target.RelationshipIds.Add("PerspectiveId", row.Perspective.Id);
            }

            instance.GetOrCreateEntityRecords("PerspectiveTranslation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MemberName is not null)
                target.Values.Add("MemberName", row.MemberName);
            if (row.MemberSid is not null)
                target.Values.Add("MemberSid", row.MemberSid);
            if (row.SecurityRole is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SecurityRole, row.SecurityRole.Id, index37, "RoleMember.SecurityRole");
                target.RelationshipIds.Add("SecurityRoleId", row.SecurityRole.Id);
            }

            instance.GetOrCreateEntityRecords("RoleMember").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Description is not null)
                target.Values.Add("Description", row.Description);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Permission is not null)
                target.Values.Add("Permission", row.Permission);
            if (row.MultiDimensionalDatabase is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiDimensionalDatabase, row.MultiDimensionalDatabase.Id, index22, "SecurityRole.MultiDimensionalDatabase");
                target.RelationshipIds.Add("MultiDimensionalDatabaseId", row.MultiDimensionalDatabase.Id);
            }

            instance.GetOrCreateEntityRecords("SecurityRole").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}