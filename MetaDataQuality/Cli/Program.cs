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

        var handlers = new MetaDataQualityCommandHandlers(
            Presenter,
            new MetaDataQualityWorkspaceService(),
            new MetaDataQualityInspectionService());

        Environment.ExitCode = 0;
        var runtime = new MetaCliRuntime<MetaDataQualityModel>(CommandWorkspacePath,
                new MetaDataQualityWorkspaceBinding(), MetaDataQualityModels.LoadContract, ApplicationId)
            .UseDefaultHelp()
            .Bind("exec-deploy", handlers.RunApplicationAsync)
            .Bind(
                "exec-from-transform-workspace",
                [MetaCliWorkspace.Create("output", "output-xml", "output-csharp", "output-sql", "output-connection-env")],
                handlers.RunFromTransformWorkspaceAsync)
            .Bind("exec-import", handlers.RunApplicationAsync)
            .Bind("exec-inspect", handlers.RunInspect)
            .Bind("exec-nightly", handlers.RunApplicationAsync)
            .Bind("exec-phase", handlers.RunPhaseAsync)
            .Bind("exec-rule-add", handlers.EditRules)
            .Bind("exec-rule-set", handlers.EditRules)
            .Bind("exec-rule-list", handlers.EditRules)
            .Bind("exec-rule-remove", handlers.EditRules)
            .Bind("exec-run", handlers.RunChecksAsync)
            .Bind("exec-setup", handlers.SetupApplication)
            .Bind("exec-setup-schedule", handlers.SetupScheduleAsync)
            .Bind("exec-status", handlers.RunApplicationAsync);

        runtime.Run(args);
        return Environment.ExitCode;
    }

    private static string CommandWorkspacePath =>
        Path.Combine(AppContext.BaseDirectory, CommandWorkspaceDirectoryName);
}
