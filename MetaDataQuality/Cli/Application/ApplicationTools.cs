using System.Diagnostics;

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
