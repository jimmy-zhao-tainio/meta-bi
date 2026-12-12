using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Cli.Application;

internal sealed class ApplicationTools(string root, string reportDirectory, Action<string> info)
{
    private int logIndex;

    public string ReportDirectory { get; } = reportDirectory;
    public string? LastLogFile { get; private set; }

    public void Info(string message) => info(message);

    public static string LocalConnection(string database) => new SqlConnectionStringBuilder
    {
        DataSource = ".",
        InitialCatalog = database,
        IntegratedSecurity = true,
        TrustServerCertificate = true
    }.ConnectionString;

    public static string Connection(QualitySystem system)
    {
        if (system.LocalWindowsAuthentication)
            return LocalConnection(system.ExpectedDatabase!);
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
            return value;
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
        IReadOnlyDictionary<string,string>? environment = null)
    {
        token.ThrowIfCancellationRequested();
        var start = Command(root, executable, arguments);
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        if (environment is not null)
            foreach (var (name, value) in environment)
                start.Environment[name] = value;

        LastLogFile = Path.Combine(ReportDirectory, $"{++logIndex:D3}-{executable}.log");
        using var log = new StreamWriter(LastLogFile);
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
                    log.WriteLine(line);
                    Info(line);
                }
            }
        }

        await Task.WhenAll(DrainAsync(process.StandardOutput), DrainAsync(process.StandardError), process.WaitForExitAsync());
        token.ThrowIfCancellationRequested();
        return process.ExitCode;
    }

    public static void RemoveOutput(string root, string path)
    {
        var basePath = Path.GetFullPath(root);
        var target = Path.GetFullPath(path, basePath);
        var relative = Path.GetRelativePath(basePath, target);
        if (Path.IsPathRooted(relative) || relative == "." || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException($"Output directory must be inside {basePath}.");
        if (!Directory.Exists(target))
            return;

        for (var directory = new DirectoryInfo(target); directory is not null; directory = directory.Parent)
        {
            RejectLink(directory);
            if (Path.GetRelativePath(basePath, directory.FullName) == ".")
                break;
        }
        CheckChildren(new DirectoryInfo(target));
        Directory.Delete(target, recursive: true);

        static void RejectLink(FileSystemInfo entry)
        {
            if ((entry.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException($"Cannot replace output through a link at {entry.FullName}.");
        }

        static void CheckChildren(DirectoryInfo directory)
        {
            foreach (var entry in directory.EnumerateFileSystemInfos())
            {
                RejectLink(entry);
                if (entry is DirectoryInfo child)
                    CheckChildren(child);
            }
        }
    }
}
