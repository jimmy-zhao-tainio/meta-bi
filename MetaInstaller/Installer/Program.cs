using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Meta.Core.Presentation;
using Microsoft.Win32;

[assembly: SupportedOSPlatform("windows")]

var presenter = new ConsolePresenter();

if (args.Length == 1 && IsHelpToken(args[0]))
{
    PrintHelp(presenter);
    return 0;
}

if (args.Length != 0 && (args.Length != 2 || args[0] != "--directory" || string.IsNullOrWhiteSpace(args[1])))
{
    PrintHelp(presenter);
    return 1;
}

try
{
    var installerDir = AppContext.BaseDirectory;
    var payloadBinDir = Path.Combine(installerDir, "payload", "meta-bi", "bin");

    if (!Directory.Exists(payloadBinDir))
    {
        presenter.WriteFailure(
            "Cannot install Meta and Meta-BI.",
            new[]
            {
                $"Payload directory was not found: {payloadBinDir}",
                "Next: package install-meta-bi.exe with payload\\meta-bi\\bin beside it."
            });
        return 1;
    }

    var tools = new[]
    {
        new ToolSpec("meta.exe"),
        new ToolSpec("meta-cli.exe"),
        new ToolSpec("meta-mesh.exe"),
        new ToolSpec("meta-weave.exe"),
        new ToolSpec("meta-docs.exe"),
        new ToolSpec("meta-schema.exe"),
        new ToolSpec("meta-data-type.exe"),
        new ToolSpec("meta-data-type-conversion.exe"),
        new ToolSpec("meta-data-quality.exe"),
        new ToolSpec("meta-lineage.exe"),
        new ToolSpec("meta-data-warehouse.exe"),
        new ToolSpec("meta-analytics.exe"),
        new ToolSpec("meta-tabular.exe"),
        new ToolSpec("meta-multi-dimensional.exe"),
        new ToolSpec("meta-sql.exe"),
        new ToolSpec("meta-convert.exe"),
        new ToolSpec("meta-datavault-raw.exe"),
        new ToolSpec("meta-datavault-business.exe"),
        new ToolSpec("meta-pipeline.exe"),
        new ToolSpec("meta-orchestration.exe"),
        new ToolSpec("meta-transform-script.exe"),
        new ToolSpec("meta-transform-binding.exe"),
        new ToolSpec("meta-transform-pattern.exe"),
    };

    var missing = tools
        .Where(tool => !File.Exists(Path.Combine(payloadBinDir, tool.FileName)))
        .ToArray();
    if (missing.Length > 0)
    {
        presenter.WriteFailure(
            "Cannot install Meta and Meta-BI.",
            missing.Select(tool => $"Missing: {tool.FileName}")
                .Concat(new[]
                {
                    $"Payload: {payloadBinDir}",
                    "Next: package install-meta-bi.exe with payload\\meta-bi\\bin containing required binaries."
                }));
        return 1;
    }

    var useUserPath = args.Length == 0;
    var targetDir = useUserPath
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "meta", "bin")
        : Path.GetFullPath(args[1]);
    var relativeTarget = Path.GetRelativePath(payloadBinDir, targetDir);
    if (!Path.IsPathRooted(relativeTarget) && relativeTarget != ".." &&
        !relativeTarget.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        throw new InvalidOperationException("Choose an installation directory outside the package payload.");

    Directory.CreateDirectory(targetDir);
    CopyPayloadRecursively(payloadBinDir, targetDir);

    if (useUserPath)
    {
        EnsureUserPathContains(targetDir);
        BroadcastEnvironmentChange();
    }

    presenter.WriteOk(
        "install Meta and Meta-BI",
        ("Target", targetDir),
        ("Tools", tools.Length.ToString()));
    Console.WriteLine();
    presenter.WriteKeyValueBlock(
        "Installed",
        tools.Select(tool => (tool.FileName, Path.Combine(targetDir, tool.FileName))));
    if (useUserPath)
        presenter.WriteNext("open a new terminal to pick up PATH changes");
    return 0;
}
catch (Exception ex)
{
    presenter.WriteFailure(
        "Cannot install Meta and Meta-BI.",
        new[]
        {
            ex.Message,
            "Next: check the installer payload and write access to the installation directory."
        });
    return 1;
}

static void PrintHelp(ConsolePresenter presenter)
{
    presenter.WriteUsage("install-meta-bi.exe [--directory <path>]");
    presenter.WriteInfo("Installs Meta and Meta-BI into %LOCALAPPDATA%\\meta\\bin and adds it to the user PATH.");
    presenter.WriteInfo("Use --directory to install directly into a different folder without changing PATH.");
    presenter.WriteNext("keep install-meta-bi.exe and payload\\meta-bi\\bin together");
}

static bool IsHelpToken(string value)
{
    return string.Equals(value, "help", StringComparison.OrdinalIgnoreCase) ||
           string.Equals(value, "--help", StringComparison.OrdinalIgnoreCase) ||
           string.Equals(value, "-h", StringComparison.OrdinalIgnoreCase);
}

static void CopyPayloadRecursively(string sourceDirectory, string targetDirectory)
{
    foreach (var sourcePath in Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories))
    {
        var relativePath = Path.GetRelativePath(sourceDirectory, sourcePath);
        var targetPath = Path.Combine(targetDirectory, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
        File.Copy(sourcePath, targetPath, overwrite: true);
    }
}

static void EnsureUserPathContains(string targetDir)
{
    using var environmentKey = Registry.CurrentUser.OpenSubKey("Environment", writable: true)
        ?? throw new InvalidOperationException("Could not open HKCU\\Environment.");

    var currentPath = environmentKey.GetValue("Path") as string ?? string.Empty;
    var segments = currentPath
        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .ToList();

    if (!segments.Any(segment => string.Equals(segment, targetDir, StringComparison.OrdinalIgnoreCase)))
    {
        segments.Add(targetDir);
        environmentKey.SetValue("Path", string.Join(';', segments), RegistryValueKind.ExpandString);
    }
}

static void BroadcastEnvironmentChange()
{
    _ = NativeMethods.SendMessageTimeout(
        new IntPtr(0xffff),
        0x001A,
        IntPtr.Zero,
        "Environment",
        0x0002,
        5000,
        out _);
}

internal sealed record ToolSpec(string FileName);

internal static class NativeMethods
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern IntPtr SendMessageTimeout(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        string lParam,
        uint fuFlags,
        uint uTimeout,
        out IntPtr lpdwResult);
}
