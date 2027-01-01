using System.Text;
using Meta.Core.Presentation;
using Meta.Core.Presentation.Cli;
using Meta.Operations.Domain;
using Meta.TypedModels;
using MetaCli.Core;

internal static class SyntaxCommand
{
    internal static int Run<T>(string[] args, string name, ITypedWorkspaceBinding<T> binding,
        Func<GenericModel> contract, Func<T, string> write,
        Func<string, T> expression, Func<string, T> query, Func<string, T>? script = null) where T : class
    {
        var presenter = new ConsolePresenter();
        if (CliVersion.TryWriteVersion(presenter, name, args, out var exitCode)) return exitCode;

        var runtime = new MetaCliRuntime<T>(Path.Combine(AppContext.BaseDirectory, name + ".MetaCli"),
            binding, contract, "app-" + name).UseDefaultHelp();
        void Import(string kind, Func<string, T> read)
        {
            runtime.Bind("exec-from-" + kind, [MetaCliWorkspace.Create("output", "xml", "csharp", "sql")],
                async (MetaCliInvocation invocation, MetaCliWorkspaces workspaces) =>
                {
                    if (invocation.IsPresent("connection-env") && !invocation.IsPresent("sql"))
                        throw new InvalidOperationException("--connection-env requires --sql.");
                    var path = invocation.Required("path");
                    var input = await File.ReadAllTextAsync(path, new UTF8Encoding(false, true));
                    var model = read(input);
                    await workspaces.CreateAsync("output", model, contract(), binding);
                    presenter.WriteOk($"Created {MetaCliWorkspace.OutputLocation(invocation)}");
                });
        }

        Import("expression", expression);
        Import("query", query);
        if (script is not null) Import("script", script);
        runtime.BindReadOnly("exec-to-code", (_, model) => Console.Out.Write(write(model)));
        runtime.BindReadOnly("exec-to-file", (invocation, model) =>
        {
            var path = Path.GetFullPath(invocation.Required("out"));
            var text = write(model);
            using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            using (var output = new StreamWriter(stream, new UTF8Encoding(false, true)))
                output.Write(text);
            presenter.WriteOk($"Wrote {path}");
        });
        runtime.Run(args);
        return Environment.ExitCode;
    }
}
