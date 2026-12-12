using System.Globalization;
using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using Meta.Integration;
using Meta.Operations;
using Meta.Operations.Domain;
using MetaCli.Core;
using MetaLineage.Core;
using MetaLineage.Transform;

namespace MetaLineage.Cli;

internal static class Program
{
    private const string AppName = "meta-lineage";
    private static readonly ConsolePresenter Presenter = new();

    private static int Main(string[] args)
    {
        if (Console.IsOutputRedirected)
            Console.OutputEncoding = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        if (CliVersion.TryWriteVersion(Presenter, AppName, args, out var versionExitCode))
            return versionExitCode;

        var exitCode = 0;
        var runtime = new MetaCliRuntime<MetaLineageModel>(
                Path.Combine(AppContext.BaseDirectory, "meta-lineage.MetaCli"),
                LineageWorkspace.Binding, "app-meta-lineage", setExitCode: code => exitCode = code)
            .UseDefaultHelp(options: new MetaCliHelpOptions("meta-lineage inspect"))
            .Bind("exec-create", [MetaCliWorkspace.Create("output", "xml", "csharp", "sql")],
                (_, workspaces) => Create(workspaces, MetaLineageModel.CreateEmpty()))
            .Bind("exec-derive", [MetaCliWorkspace.Create("output", "xml", "csharp", "sql")], Derive)
            .BindReadOnly("exec-inspect", Inspect)
            .BindReadOnly("exec-sources", (command, model) => Trace(command, model, LineageDirection.Sources))
            .BindReadOnly("exec-targets", (command, model) => Trace(command, model, LineageDirection.Targets))
            .BindReadOnly("exec-explain", Explain);
        runtime.Run(args);
        return exitCode;
    }

    private static async Task Derive(MetaCliInvocation command, MetaCliWorkspaces workspaces)
    {
        var lineage = new LineageBuilder();
        foreach (var path in command.Values("binding-workspace"))
            await lineage.AddBindingAsync(path, await Read(path)).ConfigureAwait(false);
        foreach (var mapping in command.Values("source-schema"))
        {
            var parts = mapping.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2 || parts.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("Use --source-schema REFERENCE=path to map a partition connection to a schema.");
            lineage.AddPartitionSource(parts[0], parts[1], await Read(parts[1]));
        }
        if (command.Optional("analytics-workspace") is { } analytics)
            lineage.AddSpecification(analytics, await Read(analytics));
        foreach (var path in command.Values("tabular-workspace"))
            lineage.AddTabular(path, await Read(path));
        foreach (var path in command.Values("multidimensional-workspace"))
            lineage.AddMultiDimensional(path, await Read(path));
        foreach (var gap in lineage.Limitations) Presenter.WriteWarning(gap);
        if ((command.Optional("xml") ?? command.Optional("csharp")) is { } output)
            foreach (var revision in lineage.Model.WorkspaceRevisions)
                revision.Location = Path.GetRelativePath(output, revision.Location).Replace(Path.DirectorySeparatorChar, '/');
        await Create(workspaces, lineage.Model).ConfigureAwait(false);

        static async Task<InMemoryWorkspace> Read(string path)
        {
            await using var input = await MetaCliWorkspace.OpenAsync(path).ConfigureAwait(false);
            return await WorkspaceComposition.MaterializeAsync(input).ConfigureAwait(false);
        }
    }

    private static async Task Create(MetaCliWorkspaces workspaces, MetaLineageModel model)
    {
        var template = Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaLineage");
        var contract = await TypedWorkspaceModelMapper.LoadStateAsync(template).ConfigureAwait(false);
        await workspaces.CreateAsync("output", model, contract.Model,
            LineageWorkspace.Binding).ConfigureAwait(false);
        Presenter.WriteOk();
    }

    private static void Inspect(MetaCliInvocation command, MetaLineageModel model)
    {
        var index = new LineageIndex(model);
        var display = new LineageDisplay(Presenter, command.Flag("ids"));
        var scope = command.Optional("in");
        if (command.Optional("rowset") is { } selector)
        {
            var item = index.SelectItem(scope, selector, null);
            display.Rowset(item, index);
        }
        else if (scope != null)
        {
            var workspace = index.SelectWorkspace(scope);
            display.Workspace(workspace, index.Members(workspace), model.Derivations.Where(d => d.Workspace == workspace));
        }
        else
            display.Workspaces(model.Workspaces);
    }

    private static LineageItem Select(MetaCliInvocation command, LineageIndex index) =>
        index.SelectItem(command.Optional("in"), command.Optional("rowset"), command.Optional("value"));

    private static void Trace(MetaCliInvocation command, MetaLineageModel model, LineageDirection direction)
    {
        if (!int.TryParse(command.Required("depth"), NumberStyles.None, CultureInfo.InvariantCulture, out var depth) || depth < 1)
            throw new ArgumentException("Use a positive whole number for --depth.");

        var index = new LineageIndex(model);
        var visits = index.Trace(Select(command, index), direction, depth, command.Optional("derivation"));
        var display = new LineageDisplay(Presenter, command.Flag("ids"));
        display.Trace(visits, direction, index);
    }

    private static void Explain(MetaCliInvocation command, MetaLineageModel model)
    {
        var index = new LineageIndex(model);
        var visit = index.Trace(Select(command, index), LineageDirection.Sources,
            derivation: command.Optional("derivation")).Single();
        var display = new LineageDisplay(Presenter, command.Flag("ids"));
        display.Explain(visit, index, command.Flag("evidence"));
    }
}
