using Meta.Integration;
using Meta.Operations;

namespace MetaDataQuality.Core.Application;

public enum MappingUpdate { Cancelled, Unchanged, Saved }

public static class DataQualityApplication
{
    public const string Configuration = "DataQuality.MetaDataQualityApplication";
    public const string Mesh = "DataQuality.MetaMesh";

    public static string ConfigurationTemplate(string templates)
    {
        var template = Path.Combine(templates, "MetaDataQualityApplication");
        if (!File.Exists(Path.Combine(template, "workspace.meta")) || !File.Exists(Path.Combine(templates, Mesh, "workspace.meta")))
            throw new InvalidOperationException("The installed MetaDataQuality application templates are missing.");
        return template;
    }

    public static string Create(string templates, string destination, ApplicationSettings settings)
    {
        var template = ConfigurationTemplate(templates);
        var mesh = Path.Combine(templates, Mesh);
        settings.Validate();
        var site = Path.TrimEndingDirectorySeparator(Path.GetFullPath(destination));
        if (Path.Exists(site))
            throw new InvalidOperationException($"Choose a new folder. '{site}' already exists.");
        var stage = site + ".setup-" + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(stage);
        try
        {
            var workspace = Path.Combine(stage, Mesh);
            var instances = Directory.CreateDirectory(Path.Combine(workspace, "instances"));
            foreach (var name in new[] { "workspace.meta", "model.xml" })
                File.Copy(Path.Combine(mesh, name), Path.Combine(workspace, name));
            foreach (var file in Directory.EnumerateFiles(Path.Combine(mesh, "instances"), "*.xml"))
                File.Copy(file, Path.Combine(instances.FullName, Path.GetFileName(file)));
            File.Copy(Path.Combine(mesh, "application.gitignore"), Path.Combine(stage, ".gitignore"));
            Directory.CreateDirectory(Path.Combine(stage, "Rules"));
            settings.Save(template, Path.Combine(stage, Configuration));
            Directory.Move(stage, site);
            return site;
        }
        finally
        {
            if (Directory.Exists(stage))
                Directory.Delete(stage, recursive: true);
        }
    }

    public static ApplicationSettings LoadSettings(string root) =>
        ApplicationSettings.Load(Path.Combine(root, Configuration));

    public static FileStream Lock(string root)
    {
        var reports = Directory.CreateDirectory(Path.Combine(root, "TestRuns"));
        try
        {
            return new FileStream(Path.Combine(reports.FullName, "application.lock"), FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
        }
        catch (IOException ex) when ((ex.HResult & 0xffff) == 32) // Windows sharing violation
        {
            throw new InvalidOperationException($"Another DataQuality operation is running in {root}.", ex);
        }
    }

    /// <summary>Apply only destination mappings and ignored columns under the application lock. Return null to cancel.</summary>
    public static MappingUpdate UpdateMappings(string root, Func<ApplicationSettings, ApplicationSettings?> edit) =>
        UpdateMappingsAsync(root, edit).GetAwaiter().GetResult();

    private static async Task<MappingUpdate> UpdateMappingsAsync(string root, Func<ApplicationSettings, ApplicationSettings?> edit)
    {
        var path = Path.Combine(root, Configuration);
        if (!File.Exists(Path.Combine(path, "workspace.meta")))
            throw new InvalidOperationException($"Missing a DataQuality application workspace in {root}.");
        using var operation = Lock(root);
        // Keep the original workspace open so a concurrent edit is detected at save time.
        await using var workspace = await WorkspaceSurface.OpenAsync(path).ConfigureAwait(false);
        var original = await WorkspaceComposition.MaterializeAsync(workspace).ConfigureAwait(false);
        var current = new ApplicationSettingsBinding().Read(original);
        var proposal = edit(current);
        if (proposal is null)
            return MappingUpdate.Cancelled;

        var updated = current;
        foreach (var system in proposal.Systems.Where(s => s.ImportTransforms))
            updated = updated.WithMappings(system.Key, system.TargetMappings, system.IgnoreTargetColumnsIfPresent);
        if (ReferenceEquals(updated, current))
            return MappingUpdate.Unchanged;

        var desired = original.Clone();
        ApplicationSettingsBinding.WriteMappings(updated, desired.Instance);
        var changes = WorkspaceSynchronization.PlanInstanceChanges(original, desired);
        await workspace.ExecuteAsync(changes).ConfigureAwait(false);
        ApplicationReport.Start(root, "mapping").Finish(passed: true);
        return MappingUpdate.Saved;
    }

    public static void RemoveOutput(string root, string path)
    {
        if (ValidateOutputDirectory(root, path) is { } target)
            Directory.Delete(target, recursive: true);
    }

    internal static void ValidateOutputFile(string path)
    {
        if (Directory.Exists(path))
            throw new InvalidOperationException($"Expected an output file at '{path}', found a directory.");
        if (File.Exists(path))
            RequireReplaceable(new FileInfo(path));
    }

    internal static string? ValidateOutputDirectory(string root, string path)
    {
        var basePath = Path.GetFullPath(root);
        var target = Path.GetFullPath(path, basePath);
        var relative = Path.GetRelativePath(basePath, target);
        if (Path.IsPathRooted(relative) || relative == "." || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException($"Output directory must be inside {basePath}.");
        if (File.Exists(target))
            throw new InvalidOperationException($"Expected an output directory at '{target}', found a file.");
        if (!Directory.Exists(target))
            return null;

        for (var directory = new DirectoryInfo(target); directory is not null; directory = directory.Parent)
        {
            RequireReplaceable(directory);
            if (Path.GetRelativePath(basePath, directory.FullName) == ".")
                break;
        }
        CheckChildren(new DirectoryInfo(target));
        return target;

        static void CheckChildren(DirectoryInfo directory)
        {
            foreach (var entry in directory.EnumerateFileSystemInfos())
            {
                RequireReplaceable(entry);
                if (entry is DirectoryInfo child)
                    CheckChildren(child);
            }
        }
    }

    private static void RequireReplaceable(FileSystemInfo entry)
    {
        if ((entry.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidOperationException($"Cannot replace output through a link at {entry.FullName}.");
        if (entry is FileInfo { IsReadOnly: true })
            throw new InvalidOperationException($"Cannot replace read-only file '{entry.FullName}'.");
    }
}
