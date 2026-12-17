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
    public static MappingUpdate UpdateMappings(string root, Func<ApplicationSettings, ApplicationSettings?> edit)
    {
        if (!File.Exists(Path.Combine(root, Configuration, "workspace.meta")))
            throw new InvalidOperationException($"Missing a DataQuality application workspace in {root}.");
        using var operation = Lock(root);
        var current = LoadSettings(root);
        var proposal = edit(current);
        if (proposal is null)
            return MappingUpdate.Cancelled;

        var updated = current;
        foreach (var system in proposal.Systems.Where(s => s.ImportTransforms))
            updated = updated.WithMappings(system.Key, system.TargetMappings, system.IgnoreTargetColumnsIfPresent);
        if (ReferenceEquals(updated, current))
            return MappingUpdate.Unchanged;

        updated.Save(Path.Combine(root, Configuration));
        ApplicationReport.Start(root, "mapping").Finish(passed: true);
        return MappingUpdate.Saved;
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
