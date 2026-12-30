using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using MetaAnalytics.Script;
using MetaAnalytics.Core;
using MetaCli.Core;
using MetaAnalyticsModel = MetaAnalytics.MetaAnalyticsModel;

internal static class Program
{
    private const string AppName = "meta-analytics";
    private const string ApplicationId = "app-meta-analytics";
    private const string CommandWorkspaceDirectoryName = "meta-analytics.MetaCli";

    private static readonly ConsolePresenter Presenter = new();

    private static int Main(string[] args)
    {
        if (CliVersion.TryWriteVersion(Presenter, AppName, args, out var versionExitCode))
        {
            return versionExitCode;
        }

        var handlers = new MetaAnalyticsCommandHandlers(
            Presenter,
            AppName,
            new AnalyticsAuthoringService(),
            new AnalyticsScriptService());

        Environment.ExitCode = 0;
        var runtime = new MetaCliRuntime<MetaAnalyticsModel>(CommandWorkspacePath,
                new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding(), AnalyticsModels.LoadContract, ApplicationId)
            .UseDefaultHelp()
            .Bind(
                "exec-create",
                [MetaCliWorkspace.Create("output", "xml", "csharp", "sql")],
                handlers.RunCreate)
            .BindTarget("exec-from-script-file", OutputWorkspace(), handlers.RunFromScriptFileAsync)
            .BindTarget("exec-from-script-code", OutputWorkspace(), handlers.RunFromScriptCodeAsync)
            .BindReadOnly("exec-to-script-code", handlers.RunToScriptCode)
            .BindReadOnly("exec-to-script-path", handlers.RunToScriptPath);

        foreach (var executableCommandId in MetaAnalyticsCommandHandlers.AuthoringExecutableCommandIds)
        {
            runtime.Bind(executableCommandId, handlers.RunAddRecord);
        }

        runtime.Run(args);
        return Environment.ExitCode;
    }

    private static string CommandWorkspacePath =>
        Path.Combine(AppContext.BaseDirectory, CommandWorkspaceDirectoryName);

    private static MetaCliWorkspaceParameter[] OutputWorkspace() =>
    [
        MetaCliWorkspace.Create(
            "output",
            "output-xml",
            "output-csharp",
            "output-sql",
            "output-connection-env")
    ];
}
