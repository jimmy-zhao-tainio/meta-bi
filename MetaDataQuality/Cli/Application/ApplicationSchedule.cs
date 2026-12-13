using System.Diagnostics;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using System.Xml.Linq;
using Meta.Integration;

namespace MetaDataQuality.Cli.Application;

internal sealed record ApplicationSchedule(string Folder, string Executable, TimeOnly Time)
{
    internal string Name => $"MetaDataQuality - {Path.GetFileName(Folder)}";
    internal string Arguments => $"nightly --application \"{Folder}\"";

    public static async Task SetupAsync(string root, string? at, bool preview, Action<string> info)
    {
        if (!OperatingSystem.IsWindows())
            throw new InvalidOperationException("Schedule setup requires Windows Task Scheduler.");
        if (at is null && (Console.IsInputRedirected || Console.IsOutputRedirected))
            throw new InvalidOperationException("Supply a daily time in this host. Try the following command" +
                Environment.NewLine + $"  meta-data-quality setup-schedule --at 02:00 --preview --application '{root.Replace("'", "''")}'");

        var executable = Path.Combine(AppContext.BaseDirectory, "meta-data-quality.exe");
        if (!File.Exists(executable))
            throw new InvalidOperationException("Run setup-schedule from the installed meta-data-quality.exe.");
        var settings = ApplicationSettings.Load(Path.Combine(root, ApplicationSetup.Configuration));
        if (settings.Systems.Any(system => !system.LocalWindowsAuthentication) || IsNetworkPath(root) || IsNetworkPath(executable))
            throw new InvalidOperationException("Password-free scheduling requires a local installation, application and SQL Server with Windows authentication. For network access, schedule nightly under a suitable account in Windows Task Scheduler.");

        var mesh = await TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(root, ApplicationSetup.Mesh));
        var nightly = mesh.Instance.RecordsByEntity["Operation"].SingleOrDefault(op => op.Values["Name"] == "nightly");
        if (nightly is null || !mesh.Instance.RecordsByEntity["OperationStep"].Any(step => step.RelationshipIds["OperationId"] == nightly.Id))
            throw new InvalidOperationException("This application has no nightly operation. Use setup --configuration to reuse the settings with the current template.");

        var time = ChooseTime(at, info, ReadAnswer);
        if (time is null)
        {
            info("Cancelled. No task created.");
            return;
        }

        var schedule = new ApplicationSchedule(root, executable, time.Value);
        var when = $"daily at {time.Value.ToString("HH:mm", CultureInfo.InvariantCulture)} local time";
        if (!preview && at is null)
        {
            info($"Schedule the refresh {when}? [y/N]");
            if (ReadAnswer()?.ToLowerInvariant() is not ("y" or "yes"))
            {
                info("Cancelled. No task created.");
                return;
            }
        }
        if (!preview)
        {
            using var account = WindowsIdentity.GetCurrent();
            await schedule.RegisterAsync(account.User!.Value);
        }
        info(preview ? $"Preview only. Would run {when}." : $"Scheduled {when}.");
        info($"To turn it off, disable \"{schedule.Name}\" in Task Scheduler Library.");
    }

    private static bool IsNetworkPath(string path) =>
        path.StartsWith(@"\\", StringComparison.Ordinal) || new DriveInfo(path).DriveType == DriveType.Network;

    private static string? ReadAnswer()
    {
        Console.Write("> ");
        return Console.ReadLine()?.Trim();
    }

    internal static TimeOnly? ChooseTime(string? at, Action<string> info, Func<string?> read)
    {
        const string hint = "Use 24-hour local time in HH:mm format, for example 02:00.";
        while (true)
        {
            if (at is null)
                info("What time should the nightly refresh start? Enter HH:mm or q to cancel.");
            var value = at ?? read();
            if (at is null && (value is null || value.Equals("q", StringComparison.OrdinalIgnoreCase)))
                return null;
            if (TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
                return time;
            if (at is not null)
                throw new InvalidOperationException(hint);
            info(hint);
        }
    }

    internal void WriteDefinition(string file, string userSid, DateTime now)
    {
        var first = now.Date.Add(Time.ToTimeSpan());
        if (first <= now)
            first = first.AddDays(1);
        XNamespace ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";
        var task = new XElement(ns + "Task", new XAttribute("version", "1.2"),
            new XElement(ns + "Triggers",
                new XElement(ns + "CalendarTrigger",
                    new XElement(ns + "StartBoundary", first.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)),
                    new XElement(ns + "ScheduleByDay", new XElement(ns + "DaysInterval", 1)))),
            new XElement(ns + "Principals",
                new XElement(ns + "Principal", new XAttribute("id", "Owner"),
                    new XElement(ns + "UserId", userSid),
                    new XElement(ns + "LogonType", "S4U"),
                    new XElement(ns + "RunLevel", "LeastPrivilege"))),
            new XElement(ns + "Settings", new XElement(ns + "MultipleInstancesPolicy", "IgnoreNew")),
            new XElement(ns + "Actions", new XAttribute("Context", "Owner"),
                new XElement(ns + "Exec",
                    new XElement(ns + "Command", Executable),
                    new XElement(ns + "Arguments", Arguments))));
        using var writer = new StreamWriter(file, false, Encoding.Unicode);
        task.Save(writer);
    }

    private async Task RegisterAsync(string userSid)
    {
        var existing = await RunSchedulerAsync("/Query", "/TN", Name);
        if (existing.ExitCode == 0)
            throw new InvalidOperationException($"\"{Name}\" already exists in Task Scheduler Library.");

        var file = Path.GetTempFileName();
        try
        {
            WriteDefinition(file, userSid, DateTime.Now);
            var result = await RunSchedulerAsync("/Create", "/TN", Name, "/XML", file);
            if (result.ExitCode != 0)
                throw new InvalidOperationException(result.Error.Length > 0 ? result.Error : "Check your Task Scheduler permissions.");
        }
        finally
        {
            File.Delete(file);
        }
    }

    private static async Task<(int ExitCode, string Error)> RunSchedulerAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "schtasks.exe"))
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start schtasks.exe.");
        process.StandardInput.Close();
        var error = process.StandardError.ReadToEndAsync();
        await Task.WhenAll(process.StandardOutput.BaseStream.CopyToAsync(Stream.Null), error, process.WaitForExitAsync());
        return (process.ExitCode, (await error).Trim());
    }
}
