using System.Diagnostics;
using MetaDataQuality.Core.Application;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal sealed class ApplicationTools(string root, string reportDirectory, Action<string> info, bool verbose = false)
{
    private int logIndex;

    public string ReportDirectory { get; } = reportDirectory;
    public bool Verbose { get; } = verbose;
    public string? LastLogFile { get; private set; }

    public void Info(string message) => info(message);

    public StreamWriter OpenLog(string executable)
    {
        LastLogFile = Path.Combine(ReportDirectory, $"{++logIndex:D3}-{executable}.log");
        return new StreamWriter(LastLogFile);
    }

    public static string LocalConnection(string database) => new SqlConnectionStringBuilder
    {
        DataSource = ".",
        InitialCatalog = database,
        IntegratedSecurity = true,
        TrustServerCertificate = true
    }.ConnectionString;

    public static string DatabaseName(QualitySystem system) =>
        system.ExpectedDatabase ?? ConfiguredConnection(system).Database;

    public static string Connection(QualitySystem system) =>
        system.LocalWindowsAuthentication ? LocalConnection(system.ExpectedDatabase!) : ConfiguredConnection(system).ConnectionString;

    private static (string ConnectionString, string Database) ConfiguredConnection(QualitySystem system)
    {
        if (system.ConnectionEnv is not { Length: > 0 } variable)
            throw new InvalidOperationException($"Configure a connection environment variable for {system.Key}.");
        var value = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Set {variable} for {system.Key}.");
        try
        {
            var builder = new SqlConnectionStringBuilder(value);
            if (string.IsNullOrWhiteSpace(builder.InitialCatalog) ||
                system.ExpectedDatabase is { } expected && !builder.InitialCatalog.Equals(expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Check the configured source database for {system.Key}.");
            return (value, builder.InitialCatalog);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            throw new InvalidOperationException($"Invalid SQL Server connection string in {variable}.");
        }
    }

    // The release installs the product CLIs side by side. Keep the same tools
    // on PATH for steps that MetaMesh launches from the application directory.
    public static ProcessStartInfo Command(string root, string executable, IEnumerable<string> arguments)
    {
        var local = Path.Combine(AppContext.BaseDirectory, executable + (OperatingSystem.IsWindows() ? ".exe" : ""));
        var start = new ProcessStartInfo(File.Exists(local) ? local : executable)
        {
            WorkingDirectory = root,
            UseShellExecute = false,
        };
        start.Environment["PATH"] = AppContext.BaseDirectory + Path.PathSeparator + start.Environment["PATH"];
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);
        return start;
    }

    public async Task<int> DoAsync(string executable, IEnumerable<string> arguments, CancellationToken token,
        IReadOnlyDictionary<string,string>? environment = null, bool diagnosticsOnly = false, string? activity = null)
    {
        token.ThrowIfCancellationRequested();
        var start = Command(root, executable, arguments);
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        start.CreateNoWindow = true;
        if (environment is not null)
            foreach (var (name, value) in environment)
                start.Environment[name] = value;

        using var progress = new CommandProgress(info);
        string? progressToken = null;
        if (!Verbose && activity is not null)
        {
            progressToken = CliProgress.Enable(start);
            progress.Report(new(activity, 0, 0, null));
        }

        using var log = OpenLog(executable);
        using var process = Process.Start(start) ?? throw new InvalidOperationException($"Cannot start {executable}.");
        using var registration = token.Register(() =>
        {
            try { process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { } // Already exited.
        });

        async Task DrainAsync(StreamReader lines)
        {
            while (await lines.ReadLineAsync() is { } line)
            {
                lock (log)
                {
                    if (progressToken is not null && CliProgress.TryRead(line, progressToken, out var update))
                    {
                        progress.Report(update);
                        continue;
                    }
                    log.WriteLine(line);
                    if (Verbose || !diagnosticsOnly)
                    {
                        progress.Clear();
                        Info(line);
                    }
                }
            }
        }

        await Task.WhenAll(DrainAsync(process.StandardOutput), DrainAsync(process.StandardError), process.WaitForExitAsync());
        progress.Clear();
        token.ThrowIfCancellationRequested();
        if (diagnosticsOnly && !Verbose && process.ExitCode != 0)
        {
            log.Close();
            foreach (var line in File.ReadLines(LastLogFile!))
                Info(line);
        }
        return process.ExitCode;
    }
}
