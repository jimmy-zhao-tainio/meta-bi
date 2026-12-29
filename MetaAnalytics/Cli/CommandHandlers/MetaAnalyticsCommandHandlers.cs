using MetaAnalytics;
using System.Diagnostics.CodeAnalysis;
using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using MetaAnalytics.Script;
using MetaAnalytics.Core;
using MetaCli.Core;

internal sealed class MetaAnalyticsCommandHandlers
{
    private static readonly IReadOnlyDictionary<string, AuthoringCommandSpec> AuthoringCommandsByName =
        BuildAuthoringCommands()
            .ToDictionary(static spec => spec.CommandName, StringComparer.OrdinalIgnoreCase);

    private readonly ConsolePresenter presenter;
    private readonly string appName;
    private readonly IAnalyticsAuthoringService service;
    private readonly AnalyticsScriptService scriptService;

    public MetaAnalyticsCommandHandlers(
        ConsolePresenter presenter,
        string appName,
        IAnalyticsAuthoringService service,
        AnalyticsScriptService scriptService)
    {
        this.presenter = presenter;
        this.appName = appName;
        this.service = service;
        this.scriptService = scriptService;
    }

    public static IReadOnlyList<string> AuthoringExecutableCommandIds =>
        AuthoringCommandsByName.Values
            .OrderBy(static spec => spec.CommandName, StringComparer.Ordinal)
            .Select(static spec => spec.ExecutableCommandId)
            .ToArray();

    public async Task RunCreate(
        MetaCliInvocation invocation,
        MetaCliWorkspaces workspaces)
    {
        await workspaces.CreateAsync("output", service.CreateWorkspace(), AnalyticsModels.LoadContract(), new MetaAnalyticsWorkspaceBinding()).ConfigureAwait(false);
        presenter.WriteKeyValueBlock(
            "MetaAnalytics workspace created",
            [("Path", MetaCliWorkspace.OutputLocation(invocation)), ("Model", "MetaAnalytics")]);
    }

    public Task RunFromScriptFileAsync(
        MetaCliInvocation invocation,
        MetaAnalyticsModel model,
        MetaCliWorkspaces workspaces) =>
        ImportScriptAsync(invocation, model, workspaces, () => scriptService.ImportFile(model, invocation.Required("path")));

    public Task RunFromScriptCodeAsync(
        MetaCliInvocation invocation,
        MetaAnalyticsModel model,
        MetaCliWorkspaces workspaces) =>
        ImportScriptAsync(invocation, model, workspaces, () => scriptService.ImportCode(model, invocation.Required("code")));

    private static async Task ImportScriptAsync(
        MetaCliInvocation invocation,
        MetaAnalyticsModel model,
        MetaCliWorkspaces workspaces,
        Action import)
    {
        if (invocation.IsPresent("output-connection-env") && !invocation.IsPresent("output-sql"))
        {
            throw new InvalidOperationException("--output-connection-env requires --output-sql.");
        }

        using var activity = CliActivityLine.Start("Reading analytics script");
        import();
        if (MetaCliWorkspace.OptionalOutputLocation(invocation) is not null)
        {
            await workspaces.CreateAsync("output", model, AnalyticsModels.LoadContract(), new MetaAnalyticsWorkspaceBinding())
                .ConfigureAwait(false);
        }

        activity.Succeed();
    }

    public void RunToScriptCode(MetaCliInvocation invocation, MetaAnalyticsModel model) =>
        Console.Out.Write(scriptService.ExportCode(model));

    public void RunToScriptPath(MetaCliInvocation invocation, MetaAnalyticsModel model)
    {
        var path = Path.GetFullPath(invocation.Required("out"));
        scriptService.ExportFile(model, path);
        presenter.WriteOk($"Exported analytics script to {path}");
    }

    public void RunAddRecord(MetaCliInvocation invocation)
    {
        if (!AuthoringCommandsByName.TryGetValue(invocation.Command.Name, out var spec))
        {
            Fail(
                $"No analytics authoring mapping exists for command '{invocation.Command.Name}'.",
                $"{appName} help");
        }

        var request = new AnalyticsAuthoringRequest
        {
            WorkspacePath = Path.GetFullPath(invocation.Optional("workspace") ?? Directory.GetCurrentDirectory()),
            EntityName = spec.EntityName,
            RecordId = invocation.Required("id"),
        };

        foreach (var property in spec.Properties)
        {
            var value = invocation.Optional(property.OptionName);
            if (!string.IsNullOrWhiteSpace(value))
            {
                request.Values[property.PropertyName] = value;
            }
        }

        foreach (var relationship in spec.Relationships)
        {
            var value = invocation.Optional(relationship.OptionName);
            if (!string.IsNullOrWhiteSpace(value))
            {
                request.Relationships.Add(new AnalyticsRelationshipAssignment(
                    relationship.ColumnName,
                    relationship.TargetEntityName,
                    value));
            }
        }

        try
        {
            if (spec.AggregateFunctionOptionName is { } aggregateFunctionOptionName)
            {
                service.AddMeasure(request, invocation.Required(aggregateFunctionOptionName));
            }
            else
            {
                service.AddRecord(request);
            }
            presenter.WriteOk($"Added {request.RecordId} to {spec.EntityName}");
        }
        catch (Exception ex) when (ex is not MetaCliExitException and
                                   (InvalidOperationException or ArgumentException or IOException or UnauthorizedAccessException))
        {
            Fail(
                "Cannot update analytics workspace.",
                $"{appName} help {spec.CommandName}",
                4,
                [$"  {ex.Message}"]);
        }
    }

    private static IReadOnlyList<AuthoringCommandSpec> BuildAuthoringCommands()
    {
        static AuthoringCommandSpec Cmd(
            string commandName,
            string entityName,
            PropertySpec[] properties,
            RelationshipSpec[] relationships,
            string? aggregateFunctionOptionName = null) =>
            new(commandName, entityName, properties, relationships, aggregateFunctionOptionName);

        static PropertySpec Prop(string optionName, string propertyName) =>
            new(optionName, propertyName);

        static RelationshipSpec Rel(string optionName, string columnName, string targetEntityName) =>
            new(optionName, columnName, targetEntityName);

        return
        [
            Cmd("add-model", "AnalyticsModel",
                [Prop("name", "Name"), Prop("default-culture", "DefaultCulture"), Prop("description", "Description")],
                []),
            Cmd("add-data-source", "DataSource",
                [Prop("name", "Name"), Prop("connection-reference", "ConnectionReference"), Prop("description", "Description")],
                [Rel("model", "AnalyticsModelId", "AnalyticsModel"), Rel("provider", "DataProviderId", "DataProvider"), Rel("source-kind", "DataSourceKindId", "DataSourceKind")]),
            Cmd("add-table", "Table",
                [Prop("name", "Name"), Prop("is-hidden", "IsHidden"), Prop("display-folder", "DisplayFolder"), Prop("description", "Description")],
                [Rel("model", "AnalyticsModelId", "AnalyticsModel"), Rel("kind", "TableKindId", "TableKind"), Rel("data-category", "DataCategoryId", "DataCategory")]),
            Cmd("add-attribute", "Attribute",
                [Prop("name", "Name"), Prop("data-type-id", "DataTypeId"), Prop("ordinal", "Ordinal"), Prop("source-name", "SourceName"), Prop("is-key", "IsKey"), Prop("is-nullable", "IsNullable"), Prop("is-hidden", "IsHidden"), Prop("format-string", "FormatString"), Prop("description", "Description")],
                [Rel("table", "TableId", "Table"), Rel("kind", "AttributeKindId", "AttributeKind"), Rel("summarize-by", "AttributeSummarizationId", "AttributeSummarization"), Rel("data-category", "DataCategoryId", "DataCategory")]),
            Cmd("add-sort-by-attribute", "SortByAttribute",
                [Prop("description", "Description")],
                [Rel("source-attribute", "SourceAttributeId", "Attribute"), Rel("sort-attribute", "SortAttributeId", "Attribute")]),
            Cmd("add-attribute-relationship", "AttributeRelationship",
                [Prop("description", "Description")],
                [Rel("child-attribute", "ChildAttributeId", "Attribute"), Rel("parent-attribute", "ParentAttributeId", "Attribute"), Rel("relationship-type", "AttributeRelationshipTypeId", "AttributeRelationshipType")]),
            Cmd("add-hierarchy", "Hierarchy",
                [Prop("name", "Name"), Prop("is-hidden", "IsHidden"), Prop("display-folder", "DisplayFolder"), Prop("description", "Description")],
                [Rel("table", "TableId", "Table"), Rel("kind", "HierarchyKindId", "HierarchyKind")]),
            Cmd("add-hierarchy-level", "HierarchyLevel",
                [Prop("name", "Name"), Prop("ordinal", "Ordinal")],
                [Rel("hierarchy", "HierarchyId", "Hierarchy"), Rel("attribute", "AttributeId", "Attribute")]),
            Cmd("add-relationship", "Relationship",
                [],
                [Rel("from-table", "FromTableId", "Table"), Rel("from-attribute", "FromAttributeId", "Attribute"), Rel("to-table", "ToTableId", "Table"), Rel("to-attribute", "ToAttributeId", "Attribute"), Rel("granularity-attribute", "GranularityAttributeId", "Attribute"), Rel("intermediate-table", "IntermediateTableId", "Table"), Rel("relationship-kind", "RelationshipKindId", "RelationshipKind"), Rel("cardinality", "RelationshipCardinalityId", "RelationshipCardinality"), Rel("cross-filter-direction", "CrossFilterDirectionId", "CrossFilterDirection"), Rel("explicit-filter-path", "ExplicitFilterPathId", "ExplicitFilterPath"), Rel("referential-integrity-guarantee", "ReferentialIntegrityGuaranteeId", "ReferentialIntegrityGuarantee")]),
            Cmd("add-measure", "Measure",
                [Prop("name", "Name"), Prop("data-type-id", "DataTypeId"), Prop("format-string", "FormatString"), Prop("display-folder", "DisplayFolder"), Prop("is-hidden", "IsHidden"), Prop("description", "Description")],
                [Rel("table", "TableId", "Table"), Rel("source-attribute", "SourceAttributeId", "Attribute")],
                aggregateFunctionOptionName: "aggregate-function"),
            Cmd("add-perspective", "Perspective",
                [Prop("name", "Name"), Prop("description", "Description")],
                [Rel("model", "AnalyticsModelId", "AnalyticsModel")]),
            Cmd("add-perspective-table", "PerspectiveTable",
                [],
                [Rel("perspective", "PerspectiveId", "Perspective"), Rel("table", "TableId", "Table")]),
            Cmd("add-perspective-attribute", "PerspectiveAttribute",
                [],
                [Rel("perspective", "PerspectiveId", "Perspective"), Rel("attribute", "AttributeId", "Attribute")]),
            Cmd("add-perspective-hierarchy", "PerspectiveHierarchy",
                [],
                [Rel("perspective", "PerspectiveId", "Perspective"), Rel("hierarchy", "HierarchyId", "Hierarchy")]),
            Cmd("add-perspective-measure", "PerspectiveMeasure",
                [],
                [Rel("perspective", "PerspectiveId", "Perspective"), Rel("measure", "MeasureId", "Measure")]),
            Cmd("add-security-role", "SecurityRole",
                [Prop("name", "Name"), Prop("description", "Description")],
                [Rel("model", "AnalyticsModelId", "AnalyticsModel"), Rel("permission", "ModelPermissionId", "ModelPermission")]),
            Cmd("add-role-member", "RoleMember",
                [Prop("member-name", "MemberName")],
                [Rel("role", "SecurityRoleId", "SecurityRole"), Rel("member-kind", "RoleMemberKindId", "RoleMemberKind")]),
            Cmd("add-table-permission", "TablePermission",
                [Prop("description", "Description")],
                [Rel("role", "SecurityRoleId", "SecurityRole"), Rel("table", "TableId", "Table"), Rel("metadata-permission", "MetadataPermissionId", "MetadataPermission")]),
            Cmd("add-attribute-permission", "AttributePermission",
                [Prop("description", "Description")],
                [Rel("role", "SecurityRoleId", "SecurityRole"), Rel("attribute", "AttributeId", "Attribute"), Rel("metadata-permission", "MetadataPermissionId", "MetadataPermission")]),
            Cmd("add-culture", "Culture",
                [Prop("name", "Name"), Prop("description", "Description")],
                [Rel("model", "AnalyticsModelId", "AnalyticsModel")]),
            Cmd("add-table-translation", "TableTranslation",
                [Prop("caption", "Caption"), Prop("description", "Description")],
                [Rel("culture", "CultureId", "Culture"), Rel("table", "TableId", "Table")]),
            Cmd("add-attribute-translation", "AttributeTranslation",
                [Prop("caption", "Caption"), Prop("description", "Description")],
                [Rel("culture", "CultureId", "Culture"), Rel("attribute", "AttributeId", "Attribute")]),
            Cmd("add-hierarchy-translation", "HierarchyTranslation",
                [Prop("caption", "Caption"), Prop("description", "Description")],
                [Rel("culture", "CultureId", "Culture"), Rel("hierarchy", "HierarchyId", "Hierarchy")]),
            Cmd("add-measure-translation", "MeasureTranslation",
                [Prop("caption", "Caption"), Prop("description", "Description")],
                [Rel("culture", "CultureId", "Culture"), Rel("measure", "MeasureId", "Measure")]),
            Cmd("add-perspective-translation", "PerspectiveTranslation",
                [Prop("caption", "Caption"), Prop("description", "Description")],
                [Rel("culture", "CultureId", "Culture"), Rel("perspective", "PerspectiveId", "Perspective")]),
        ];
    }

    private string HelpCommand(string commandName) => $"{appName} help {commandName}";

    [DoesNotReturn]
    private void Fail(string message, string next, int exitCode = 1, IEnumerable<string>? details = null)
    {
        var renderedDetails = new List<string>();
        if (details is not null)
        {
            renderedDetails.AddRange(details.Where(static item => !string.IsNullOrWhiteSpace(item)));
        }

        renderedDetails.Add($"Next: {next}");
        presenter.WriteFailure(message, renderedDetails);
        throw new MetaCliExitException(exitCode);
    }

    private sealed record AuthoringCommandSpec(
        string CommandName,
        string EntityName,
        IReadOnlyList<PropertySpec> Properties,
        IReadOnlyList<RelationshipSpec> Relationships,
        string? AggregateFunctionOptionName)
    {
        public string ExecutableCommandId => $"exec-{CommandName}";
    }

    private sealed record PropertySpec(string OptionName, string PropertyName);

    private sealed record RelationshipSpec(
        string OptionName,
        string ColumnName,
        string TargetEntityName);
}
