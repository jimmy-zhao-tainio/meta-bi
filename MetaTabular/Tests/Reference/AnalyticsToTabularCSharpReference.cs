using AnalyticsAttribute = MetaAnalytics.Attribute;
using AnalyticsTable = MetaAnalytics.Table;
using MetaAnalytics;
using MetaTabular;

namespace MetaConvert.AnalyticsToTabular;

// Frozen imperative oracle retained only to verify sanctioned-weave equivalence.
internal static class AnalyticsToTabularCSharpReference
{
    public static MetaTabularModel Convert(MetaAnalyticsModel source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var target = MetaTabularModel.CreateEmpty();
        var aggregateFunctions = new AggregateFunctionIndex(source);
        var summaries = VariantCodes(
            ("Average", source.AverageAttributeValuesList.Select(variant => variant.AttributeSummarization)),
            ("Count", source.CountAttributeValuesList.Select(variant => variant.AttributeSummarization)),
            ("Default", source.DefaultAttributeSummaryList.Select(variant => variant.AttributeSummarization)),
            ("DistinctCount", source.CountDistinctAttributeValuesList.Select(variant => variant.AttributeSummarization)),
            ("Max", source.MaximumAttributeValueList.Select(variant => variant.AttributeSummarization)),
            ("Min", source.MinimumAttributeValueList.Select(variant => variant.AttributeSummarization)),
            ("None", source.DoNotSummarizeAttributeList.Select(variant => variant.AttributeSummarization)),
            ("Sum", source.SumAttributeValuesList.Select(variant => variant.AttributeSummarization)));
        var cardinalities = VariantCodes(
            ("ManyToMany", source.ManyToManyCardinalityList.Select(variant => variant.RelationshipCardinality)),
            ("ManyToOne", source.ManyToOneCardinalityList.Select(variant => variant.RelationshipCardinality)),
            ("OneToMany", source.OneToManyCardinalityList.Select(variant => variant.RelationshipCardinality)),
            ("OneToOne", source.OneToOneCardinalityList.Select(variant => variant.RelationshipCardinality)));
        var filterDirections = VariantCodes(
            ("Automatic", source.AutomaticCrossFilteringList.Select(variant => variant.CrossFilterDirection)),
            ("Both", source.BidirectionalCrossFilteringList.Select(variant => variant.CrossFilterDirection)),
            ("Single", source.UnidirectionalCrossFilteringList.Select(variant => variant.CrossFilterDirection)));
        var modelPermissions = VariantCodes(
            ("Admin", source.AdministerModelList.Select(variant => variant.ModelPermission)),
            ("Allowed", source.AllowCubeReadList.Select(variant => variant.ModelPermission)),
            ("None", source.DenyModelAccessList.Select(variant => variant.ModelPermission)),
            ("Read", source.ReadModelList.Select(variant => variant.ModelPermission)),
            ("ReadRefresh", source.ReadAndRefreshModelList.Select(variant => variant.ModelPermission)),
            ("Refresh", source.RefreshModelList.Select(variant => variant.ModelPermission)));
        var metadataPermissions = VariantCodes(
            ("Default", source.InheritMetadataAccessList.Select(variant => variant.MetadataPermission)),
            ("None", source.DenyMetadataAccessList.Select(variant => variant.MetadataPermission)),
            ("Read", source.ReadMetadataList.Select(variant => variant.MetadataPermission)));
        var models = new Dictionary<AnalyticsModel, TabularModel>();
        var dataSources = new Dictionary<DataSource, TabularDataSource>();
        var tables = new Dictionary<AnalyticsTable, TabularTable>();
        var columns = new Dictionary<AnalyticsAttribute, TabularColumn>();
        var hierarchies = new Dictionary<Hierarchy, TabularHierarchy>();
        var measures = new Dictionary<Measure, TabularMeasure>();
        var perspectives = new Dictionary<Perspective, TabularPerspective>();
        var roles = new Dictionary<SecurityRole, TabularSecurityRole>();
        var cultures = new Dictionary<Culture, TabularCulture>();

        foreach (var row in source.AnalyticsModelList)
        {
            var converted = Add(target.TabularModelList, new TabularModel
            {
                Id = row.Id,
                Name = row.Name,
                DefaultCulture = row.DefaultCulture,
                CompatibilityLevel = "1500",
                Description = row.Description,
            });
            models[row] = converted;
        }

        foreach (var row in source.DataSourceList)
        {
            var converted = Add(target.TabularDataSourceList, new TabularDataSource
            {
                Id = row.Id,
                TabularModel = models[row.AnalyticsModel],
                Name = row.Name,
                Provider = row.DataProvider?.Name,
                ConnectionReference = row.ConnectionReference,
                Description = row.Description,
            });
            dataSources[row] = converted;
        }

        foreach (var row in source.TableList)
        {
            var converted = Add(target.TabularTableList, new TabularTable
            {
                Id = row.Id,
                TabularModel = models[row.AnalyticsModel],
                Name = row.Name,
                DataCategory = row.DataCategory?.Name,
                IsHidden = row.IsHidden,
                Description = row.Description,
            });
            tables[row] = converted;
        }

        foreach (var row in source.AttributeList)
        {
            var converted = Add(target.TabularColumnList, new TabularColumn
            {
                Id = row.Id,
                TabularTable = tables[row.Table],
                Name = row.Name,
                DataTypeId = row.DataTypeId,
                Ordinal = row.Ordinal,
                SourceName = row.SourceName,
                IsKey = row.IsKey,
                IsNullable = row.IsNullable,
                IsHidden = row.IsHidden,
                FormatString = row.FormatString,
                SummarizeBy = OptionalVariantCode(row.AttributeSummarization, summaries),
                DataCategory = row.DataCategory?.Name,
                Description = row.Description,
            });
            columns[row] = converted;
        }

        foreach (var row in source.SortByAttributeList)
        {
            Add(target.TabularSortByColumnList, new TabularSortByColumn
            {
                Id = row.Id,
                SourceColumn = columns[row.SourceAttribute],
                SortColumn = columns[row.SortAttribute],
            });
        }

        foreach (var row in source.HierarchyList)
        {
            var converted = Add(target.TabularHierarchyList, new TabularHierarchy
            {
                Id = row.Id,
                TabularTable = tables[row.Table],
                Name = row.Name,
                IsHidden = row.IsHidden,
                DisplayFolder = row.DisplayFolder,
                Description = row.Description,
            });
            hierarchies[row] = converted;
        }

        foreach (var row in source.HierarchyLevelList)
        {
            Add(target.TabularHierarchyLevelList, new TabularHierarchyLevel
            {
                Id = row.Id,
                TabularHierarchy = hierarchies[row.Hierarchy],
                TabularColumn = columns[row.Attribute],
                Name = row.Name,
                Ordinal = row.Ordinal,
            });
        }

        foreach (var row in source.RelationshipList)
        {
            Add(target.TabularRelationshipList, new TabularRelationship
            {
                Id = row.Id,
                FromTable = tables[row.FromTable],
                FromColumn = columns[row.FromAttribute],
                ToTable = tables[row.ToTable],
                ToColumn = columns[row.ToAttribute],
                Name = row.Id,
                Cardinality = cardinalities[row.RelationshipCardinality],
                CrossFilterDirection = OptionalVariantCode(row.CrossFilterDirection, filterDirections),
                IsActive = row.ExplicitFilterPath is null ? "true" : "false",
                IsRequired = row.ReferentialIntegrityGuarantee is null ? "false" : "true",
            });
        }

        foreach (var row in source.MeasureList)
        {
            var expression = BuildDaxMeasureExpression(row, aggregateFunctions);
            var converted = Add(target.TabularMeasureList, new TabularMeasure
            {
                Id = row.Id,
                TabularTable = tables[row.Table],
                Name = row.Name,
                Expression = expression,
                FormatString = row.FormatString,
                DisplayFolder = row.DisplayFolder,
                IsHidden = row.IsHidden,
                Description = row.Description,
            });
            measures[row] = converted;
        }

        foreach (var row in source.PerspectiveList)
        {
            var converted = Add(target.TabularPerspectiveList, new TabularPerspective
            {
                Id = row.Id,
                TabularModel = models[row.AnalyticsModel],
                Name = row.Name,
                Description = row.Description,
            });
            perspectives[row] = converted;
        }

        foreach (var row in source.PerspectiveTableList) Add(target.TabularPerspectiveTableList, new TabularPerspectiveTable { Id = row.Id, TabularPerspective = perspectives[row.Perspective], TabularTable = tables[row.Table] });
        foreach (var row in source.PerspectiveAttributeList) Add(target.TabularPerspectiveColumnList, new TabularPerspectiveColumn { Id = row.Id, TabularPerspective = perspectives[row.Perspective], TabularColumn = columns[row.Attribute] });
        foreach (var row in source.PerspectiveHierarchyList) Add(target.TabularPerspectiveHierarchyList, new TabularPerspectiveHierarchy { Id = row.Id, TabularPerspective = perspectives[row.Perspective], TabularHierarchy = hierarchies[row.Hierarchy] });
        foreach (var row in source.PerspectiveMeasureList) Add(target.TabularPerspectiveMeasureList, new TabularPerspectiveMeasure { Id = row.Id, TabularPerspective = perspectives[row.Perspective], TabularMeasure = measures[row.Measure] });

        foreach (var row in source.SecurityRoleList)
        {
            var converted = Add(target.TabularSecurityRoleList, new TabularSecurityRole
            {
                Id = row.Id,
                TabularModel = models[row.AnalyticsModel],
                Name = row.Name,
                Permission = modelPermissions[row.ModelPermission],
                Description = row.Description,
            });
            roles[row] = converted;
        }

        foreach (var row in source.RoleMemberList) Add(target.TabularRoleMemberList, new TabularRoleMember { Id = row.Id, TabularSecurityRole = roles[row.SecurityRole], MemberName = row.MemberName });
        foreach (var row in source.TablePermissionList) Add(target.TabularTablePermissionList, new TabularTablePermission { Id = row.Id, TabularSecurityRole = roles[row.SecurityRole], TabularTable = tables[row.Table], MetadataPermission = metadataPermissions[row.MetadataPermission] });
        foreach (var row in source.AttributePermissionList) Add(target.TabularColumnPermissionList, new TabularColumnPermission { Id = row.Id, TabularSecurityRole = roles[row.SecurityRole], TabularColumn = columns[row.Attribute], MetadataPermission = metadataPermissions[row.MetadataPermission] });

        foreach (var row in source.CultureList)
        {
            var converted = Add(target.TabularCultureList, new TabularCulture
            {
                Id = row.Id,
                TabularModel = models[row.AnalyticsModel],
                Name = row.Name,
            });
            cultures[row] = converted;
        }

        foreach (var row in source.TableTranslationList) Add(target.TabularTableTranslationList, new TabularTableTranslation { Id = row.Id, TabularCulture = cultures[row.Culture], TabularTable = tables[row.Table], Caption = row.Caption, Description = row.Description });
        foreach (var row in source.AttributeTranslationList) Add(target.TabularColumnTranslationList, new TabularColumnTranslation { Id = row.Id, TabularCulture = cultures[row.Culture], TabularColumn = columns[row.Attribute], Caption = row.Caption, Description = row.Description });
        foreach (var row in source.HierarchyTranslationList) Add(target.TabularHierarchyTranslationList, new TabularHierarchyTranslation { Id = row.Id, TabularCulture = cultures[row.Culture], TabularHierarchy = hierarchies[row.Hierarchy], Caption = row.Caption, Description = row.Description });
        foreach (var row in source.MeasureTranslationList) Add(target.TabularMeasureTranslationList, new TabularMeasureTranslation { Id = row.Id, TabularCulture = cultures[row.Culture], TabularMeasure = measures[row.Measure], Caption = row.Caption, Description = row.Description });
        foreach (var row in source.PerspectiveTranslationList) Add(target.TabularPerspectiveTranslationList, new TabularPerspectiveTranslation { Id = row.Id, TabularCulture = cultures[row.Culture], TabularPerspective = perspectives[row.Perspective], Caption = row.Caption, Description = row.Description });

        _ = dataSources;
        return target;
    }

    private static Dictionary<T, string> VariantCodes<T>(
        params (string Code, IEnumerable<T> Choices)[] variants) where T : class =>
        variants.SelectMany(variant => variant.Choices.Select(choice => (choice, variant.Code)))
            .ToDictionary(entry => entry.choice, entry => entry.Code);

    private static string? OptionalVariantCode<T>(T? choice, Dictionary<T, string> codes) where T : class =>
        choice is null ? null : codes[choice];

    private static string BuildDaxMeasureExpression(
        Measure measure,
        AggregateFunctionIndex aggregateFunctions)
    {
        var functionName = aggregateFunctions.ToDaxFunction(measure);
        return $"{functionName}({DaxIdentifier(measure.Table.Name)}[{DaxColumnIdentifier(measure.SourceAttribute!.Name)}])";
    }

    private static string DaxIdentifier(string value)
    {
        return "'" + value.Replace("'", "''", StringComparison.Ordinal) + "'";
    }

    private static string DaxColumnIdentifier(string value)
    {
        return value.Replace("]", "]]", StringComparison.Ordinal);
    }

    private static T Add<T>(ICollection<T> rows, T row)
    {
        rows.Add(row);
        return row;
    }

    private sealed class AggregateFunctionIndex
    {
        private readonly HashSet<AggregateFunction> sums;
        private readonly HashSet<AggregateFunction> averages;
        private readonly HashSet<AggregateFunction> counts;
        private readonly HashSet<AggregateFunction> distinctCounts;
        private readonly HashSet<AggregateFunction> minimums;
        private readonly HashSet<AggregateFunction> maximums;

        public AggregateFunctionIndex(MetaAnalyticsModel model)
        {
            sums = new HashSet<AggregateFunction>(model.SumAggregateFunctionList.Select(row => row.AggregateFunction), ReferenceEqualityComparer.Instance);
            averages = new HashSet<AggregateFunction>(model.AverageAggregateFunctionList.Select(row => row.AggregateFunction), ReferenceEqualityComparer.Instance);
            counts = new HashSet<AggregateFunction>(model.CountAggregateFunctionList.Select(row => row.AggregateFunction), ReferenceEqualityComparer.Instance);
            distinctCounts = new HashSet<AggregateFunction>(model.DistinctCountAggregateFunctionList.Select(row => row.AggregateFunction), ReferenceEqualityComparer.Instance);
            minimums = new HashSet<AggregateFunction>(model.MinimumAggregateFunctionList.Select(row => row.AggregateFunction), ReferenceEqualityComparer.Instance);
            maximums = new HashSet<AggregateFunction>(model.MaximumAggregateFunctionList.Select(row => row.AggregateFunction), ReferenceEqualityComparer.Instance);
        }

        public string ToDaxFunction(Measure measure)
        {
            var matches = new List<string>(capacity: 1);
            AddIf(matches, sums, measure.AggregateFunction, "SUM");
            AddIf(matches, averages, measure.AggregateFunction, "AVERAGE");
            AddIf(matches, counts, measure.AggregateFunction, "COUNT");
            AddIf(matches, distinctCounts, measure.AggregateFunction, "DISTINCTCOUNT");
            AddIf(matches, minimums, measure.AggregateFunction, "MIN");
            AddIf(matches, maximums, measure.AggregateFunction, "MAX");
            if (matches.Count != 1)
            {
                throw new InvalidOperationException(
                    $"Measure '{measure.Id}' must reference one concrete aggregate-function entity; found {matches.Count}.");
            }

            return matches[0];
        }

        private static void AddIf(
            ICollection<string> matches,
            IReadOnlySet<AggregateFunction> functions,
            AggregateFunction? candidate,
            string targetName)
        {
            if (candidate is not null && functions.Contains(candidate))
            {
                matches.Add(targetName);
            }
        }
    }
}
