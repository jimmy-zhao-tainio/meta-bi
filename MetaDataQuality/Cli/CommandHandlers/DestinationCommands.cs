using MetaCli.Core;
using MetaDataQuality.Cli.Application;

internal sealed partial class MetaDataQualityCommandHandlers
{
    public void Mappings(MetaCliInvocation invocation)
    {
        try
        {
            void Write(string line) => presenter.WriteInfo(line);
            var root = ApplicationRoot(invocation.Optional("application"));
            var workspace = Path.Combine(root, ApplicationSetup.Configuration);
            var command = invocation.Command.Token;
            var preview = command == "preview" || command == "set" && invocation.Flag("preview");
            using var operationLock = command == "list" || preview ? null : LockApplication(root);
            var settings = ApplicationSettings.Load(workspace);
            var imports = settings.Systems.Where(system => system.ImportTransforms).ToArray();
            var selected = invocation.Optional("database") is { } name ? [FindDatabase(imports, name)] : imports;
            if (command is "list" or "preview")
            {
                foreach (var system in selected)
                {
                    Write(system.ExpectedDatabase ?? system.SystemName);
                    DestinationEditor.Describe(system, Write);
                    if (preview)
                        DestinationEditor.Preview(system, DestinationCatalog.Read(system), Write);
                }
                return;
            }

            ApplicationSettings updated;
            if (command == "edit")
            {
                if (Console.IsInputRedirected || Console.IsOutputRedirected)
                    throw new InvalidOperationException("For interactive editing use a terminal. For scripts use meta-data-quality mapping set.");
                Write("Type q to cancel without saving.");
                var editor = new DestinationEditor(DestinationCatalog.Read, Write, DestinationEditor.ReadConsole);
                var result = editor.Edit(settings, selected);
                if (result is null)
                {
                    Write("Cancelled. No changes saved.");
                    return;
                }
                updated = result;
            }
            else
            {
                if (selected.Length != 1)
                    throw new InvalidOperationException("Choose --database from " + string.Join(", ", imports.Select(s => s.ExpectedDatabase ?? s.SystemName)) + ".");
                var change = SetMappings(invocation, selected[0], imports);
                updated = settings.WithSystem(change);
                Write(change.ExpectedDatabase ?? change.SystemName);
                DestinationEditor.Describe(change, Write);
                if (preview)
                {
                    DestinationEditor.Preview(change, DestinationCatalog.Read(change), Write);
                    Write("Preview only. No changes saved.");
                    return;
                }
            }

            if (settings.Systems.Zip(updated.Systems).All(pair =>
                pair.First.TargetMappings.SequenceEqual(pair.Second.TargetMappings) &&
                pair.First.IgnoreTargetColumnsIfPresent.SequenceEqual(pair.Second.IgnoreTargetColumnsIfPresent)))
            {
                Write("Mappings unchanged.");
                return;
            }

            updated.Save(workspace);
            ApplicationPhase.RecordMappingsChanged(root);
            Write("Saved. Reimport to apply these changes.");
            var location = invocation.IsPresent("application") ? $" --application '{root.Replace("'", "''")}'" : "";
            presenter.WriteNext($"meta-data-quality import{location}");
        }
        catch (Exception ex) when (ex is not MetaCliExitException)
        {
            Fail(ex.Message, $"meta-data-quality help {invocation.CommandRoute}", 4);
        }
    }

    private static QualitySystem FindDatabase(IEnumerable<QualitySystem> systems, string name)
    {
        bool Matches(string? value) => name.Equals(value, StringComparison.OrdinalIgnoreCase);
        var matches = systems.Where(system => Matches(system.Key) || Matches(system.SystemName) ||
            Matches(system.ExpectedDatabase)).ToArray();
        return matches.Length switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException($"'{name}' is not configured to import views."),
            _ => throw new InvalidOperationException($"'{name}' is ambiguous. Use a unique system key.")
        };
    }

    private static QualitySystem SetMappings(MetaCliInvocation command, QualitySystem system, QualitySystem[] imports)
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
            var source = FindDatabase(imports, copy);
            if (source.TargetMappings.Count == 0)
                throw new InvalidOperationException($"No destination mappings to copy from '{copy}'.");
            mappings = source.TargetMappings;
            ignored = source.IgnoreTargetColumnsIfPresent;
        }
        if (columns.Count != 0 && mappings.Count == 0)
            throw new InvalidOperationException("Configure a destination mapping before ignoring columns.");
        return system with
        {
            TargetMappings = mappings,
            IgnoreTargetColumnsIfPresent = clear ? [] : columns.Count > 0 ? columns : ignored
        };
    }
}
