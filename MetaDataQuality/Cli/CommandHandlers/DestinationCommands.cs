using MetaCli.Core;
using MetaDataQuality.Cli.Application;
using MetaDataQuality.Core.Application;

internal sealed partial class MetaDataQualityCommandHandlers
{
    public void Mappings(MetaCliInvocation invocation)
    {
        try
        {
            void Write(string line) => presenter.WriteInfo(line);
            var root = ApplicationRoot(invocation.Optional("application"));
            var command = invocation.Command.Token;
            var preview = command == "preview" || command == "set" && invocation.Flag("preview");

            QualitySystem[] Selected(ApplicationSettings settings) => invocation.Optional("database") is { } name
                ? [settings.FindImportSystem(name)]
                : settings.Systems.Where(system => system.ImportTransforms).ToArray();

            if (command is "list" or "preview")
            {
                foreach (var system in Selected(DataQualityApplication.LoadSettings(root)))
                {
                    Write(system.ExpectedDatabase ?? system.SystemName);
                    DestinationEditor.Describe(system, Write);
                    if (preview)
                        DestinationEditor.Preview(system, DestinationCatalogReader.Read(system), Write);
                }
                return;
            }

            ApplicationSettings? Edit(ApplicationSettings settings)
            {
                var selected = Selected(settings);
                if (command == "edit")
                {
                    if (Console.IsInputRedirected || Console.IsOutputRedirected)
                        throw new InvalidOperationException("For interactive editing use a terminal. For scripts use meta-data-quality mapping set.");
                    Write("Type q to cancel without saving.");
                    var editor = new DestinationEditor(DestinationCatalogReader.Read, Write, DestinationEditor.ReadConsole);
                    return editor.Edit(settings, selected);
                }

                if (selected.Length != 1)
                    throw new InvalidOperationException("Choose --database from " + string.Join(", ", selected.Select(s => s.ExpectedDatabase ?? s.SystemName)) + ".");
                var change = SetMappings(invocation, selected[0], settings);
                var updated = settings.WithMappings(change.Key, change.TargetMappings, change.IgnoreTargetColumnsIfPresent);
                Write(change.ExpectedDatabase ?? change.SystemName);
                DestinationEditor.Describe(change, Write);
                if (preview)
                    DestinationEditor.Preview(change, DestinationCatalogReader.Read(change), Write);
                return updated;
            }

            if (preview)
            {
                Edit(DataQualityApplication.LoadSettings(root));
                Write("Preview only. No changes saved.");
                return;
            }

            switch (DataQualityApplication.UpdateMappings(root, Edit))
            {
                case MappingUpdate.Cancelled:
                    Write("Cancelled. No changes saved.");
                    return;
                case MappingUpdate.Unchanged:
                    Write("Mappings unchanged.");
                    return;
            }

            Write("Saved. Reimport to apply these changes.");
            var location = invocation.IsPresent("application") ? $" --application '{root.Replace("'", "''")}'" : "";
            presenter.WriteNext($"meta-data-quality import{location}");
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, $"meta-data-quality help {invocation.CommandRoute}", 4);
        }
    }

    private static QualitySystem SetMappings(MetaCliInvocation command, QualitySystem system, ApplicationSettings settings)
    {
        var suffix = command.Optional("suffix");
        var replacement = command.Optional("replace-with");
        var patterns = command.Values("pattern");
        var replacements = command.Values("replacement");
        var copy = command.Optional("copy-from");
        var none = command.Flag("none");
        var columns = command.Values("ignore-column");
        var clear = command.Flag("clear-ignored");

        if (replacement is not null && suffix is null)
            throw new InvalidOperationException("Supply --suffix with --replace-with.");
        if (patterns.Count != replacements.Count)
            throw new InvalidOperationException("Supply one --replacement for every --pattern, in the same order.");
        var modes = new[] { suffix is not null, patterns.Count != 0, copy is not null, none }.Count(mode => mode);
        if (modes > 1 || (modes == 0 && !clear && columns.Count == 0))
            throw new InvalidOperationException("Choose --suffix, --pattern, --copy-from or --none, or change the ignored columns.");
        if ((clear || none) && columns.Count != 0)
            throw new InvalidOperationException("Use --ignore-column without --none or --clear-ignored.");

        var mappings = system.TargetMappings;
        var ignored = system.IgnoreTargetColumnsIfPresent;
        if (none)
            return system with { TargetMappings = [], IgnoreTargetColumnsIfPresent = [] };
        if (suffix is not null)
            mappings = [TargetMapping.ForSuffix(suffix, replacement ?? "")];
        else if (patterns.Count != 0)
            mappings = patterns.Zip(replacements, (pattern, target) => new TargetMapping(pattern, target)).ToArray();
        else if (copy is not null)
        {
            var source = settings.FindImportSystem(copy);
            if (source.TargetMappings.Count == 0)
                throw new InvalidOperationException($"No destination mappings to copy from '{copy}'.");
            mappings = source.TargetMappings;
            ignored = source.IgnoreTargetColumnsIfPresent;
        }
        return system with
        {
            TargetMappings = mappings,
            IgnoreTargetColumnsIfPresent = clear ? [] : columns.Count > 0 ? columns : ignored
        };
    }
}
