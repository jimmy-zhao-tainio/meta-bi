using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using MetaCli.Core;
using MetaDataQuality;
using MetaDataQuality.Core;

internal static class Program
{
    private const string AppName = "meta-data-quality";
    private const string ApplicationId = "app-meta-data-quality";
    private const string CommandWorkspaceDirectoryName = "meta-data-quality.MetaCli";

    private static readonly ConsolePresenter Presenter = new();

    static int Main(string[] args)
    {
        if (CliVersion.TryWriteVersion(Presenter, AppName, args, out var versionExitCode))
        {
            return versionExitCode;
        }

        if (args.All(MetaCliHelpService.IsHelpToken))
            return ShowApplicationHelp();

        var handlers = new MetaDataQualityCommandHandlers(
            Presenter,
            new MetaDataQualityWorkspaceService(),
            new MetaDataQualityInspectionService());

        Environment.ExitCode = 0;
        var runtime = new MetaCliRuntime<MetaDataQualityModel>(CommandWorkspacePath,
                new MetaDataQualityWorkspaceBinding(), MetaDataQualityModels.LoadContract, ApplicationId)
            .UseDefaultHelp()
            .OnFailure(failure =>
            {
                if (failure.Kind == MetaCliRuntimeFailureKind.ParseFailed)
                {
                    var next = args is ["setup-schedule", ..]
                        ? "meta-data-quality setup-schedule --at 02:00 --preview"
                        : "append --help to see the command's options.";
                    Presenter.WriteFailure(failure.Message, [$"Next: {next}"]);
                }
                else
                    Console.Error.WriteLine(failure.Message);
                return failure.ExitCode;
            })
            .Bind("exec-configuration", handlers.ShowConfiguration)
            .Bind("exec-deploy", handlers.RunApplicationAsync)
            .Bind(
                "exec-from-transform-workspace",
                [MetaCliWorkspace.Create("output", "output-xml", "output-csharp", "output-sql", "output-connection-env")],
                handlers.RunFromTransformWorkspaceAsync)
            .Bind("exec-generate", handlers.RunApplicationAsync)
            .Bind("exec-import", handlers.RunApplicationAsync)
            .Bind("exec-inspect", handlers.RunInspect)
            .Bind("exec-mapping-list", handlers.Mappings)
            .Bind("exec-mapping-preview", handlers.Mappings)
            .Bind("exec-mapping-edit", handlers.Mappings)
            .Bind("exec-mapping-set", handlers.Mappings)
            .Bind("exec-nightly", handlers.RunApplicationAsync)
            .Bind("exec-phase", handlers.RunPhaseAsync)
            .Bind("exec-rule-add-row-count", handlers.EditRules)
            .Bind("exec-rule-add-fixed-table", handlers.EditRules)
            .Bind("exec-rule-add-missing-value", handlers.EditRules)
            .Bind("exec-rule-add-duplicate-key", handlers.EditRules)
            .Bind("exec-rule-add-ordered-pair", handlers.EditRules)
            .Bind("exec-rule-add-range", handlers.EditRules)
            .Bind("exec-rule-add-permitted-values", handlers.EditRules)
            .Bind("exec-rule-add-query", handlers.EditRules)
            .Bind("exec-rule-update", handlers.EditRules)
            .Bind("exec-rule-reset-baseline", handlers.EditRules)
            .Bind("exec-rule-list", handlers.EditRules)
            .Bind("exec-rule-remove", handlers.EditRules)
            .Bind("exec-run", handlers.RunChecksAsync)
            .Bind("exec-setup", handlers.SetupApplication)
            .Bind("exec-setup-schedule", handlers.SetupScheduleAsync)
            .Bind("exec-status", handlers.RunApplicationAsync);

        // A bare command group opens its modeled list of subcommands.
        runtime.Run(args is ["rule"] or ["rule", "add"] or ["mapping"] ? ["help", .. args] : args);
        return Environment.ExitCode;
    }

    private static int ShowApplicationHelp()
    {
        try
        {
            // The Mesh worker stays callable. Only the in-memory help model omits it.
            var model = MetaCliWorkspace.LoadModelAsync(CommandWorkspacePath).GetAwaiter().GetResult();
            new MetaCliWorkspaceService().RemoveCommand(model, "cmd-phase");
            new MetaCliHelpService().TryWriteHelp(model, ApplicationId, [], out var exitCode);
            return exitCode;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Cannot load command help. {ex.Message}");
            return 4;
        }
    }

    private static string CommandWorkspacePath =>
        Path.Combine(AppContext.BaseDirectory, CommandWorkspaceDirectoryName);
}
