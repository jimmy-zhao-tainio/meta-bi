using MetaDataQuality.Core.Application;

namespace MetaDataQuality.Cli.Application;

internal sealed class DestinationEditor(
    Func<QualitySystem, DestinationCatalog> readCatalog, Action<string> info, Func<string?> read)
{
    internal static string? ReadConsole()
    {
        Console.Write("> ");
        return Console.ReadLine();
    }

    private string? Ask(string prompt)
    {
        info(prompt);
        var answer = read()?.Trim();
        return string.Equals(answer, "q", StringComparison.OrdinalIgnoreCase) ? null : answer;
    }

    internal static void Describe(QualitySystem system, Action<string> write, bool showPatterns = true)
    {
        if (system.TargetMappings.Count == 0)
            write("  No destination mapping. Destination validation is inactive.");
        for (var i = 0; showPatterns && i < system.TargetMappings.Count; i++)
        {
            var rule = system.TargetMappings[i];
            write($"  {i + 1}. {rule.Pattern} -> {rule.Replacement}");
        }
        if (system.IgnoreTargetColumnsIfPresent.Count != 0)
            write($"  Ignored columns: {string.Join(", ", system.IgnoreTargetColumnsIfPresent)}");
    }

    internal static void Preview(QualitySystem system, DestinationCatalog catalog, Action<string> write)
    {
        var preview = catalog.Preview(system.TargetMappings);
        write($"Views discovered: {preview.Views}");
        write($"Mapped views: {preview.Matched}");
        write($"Destination tables found: {preview.Found}");
        write($"Destination tables missing: {preview.Missing}");
        write($"Unmapped views: {preview.Unmapped}");
        foreach (var sample in preview.Matches.DistinctBy(match => (match.MappingIndex, match.Found)))
        {
            var destination = sample.Target is null ? "unmapped" : sample.Found ? sample.Target : $"{sample.Target} (missing)";
            write($"  {sample.View} -> {destination}");
        }
    }

    internal ApplicationSettings? Edit(ApplicationSettings settings, IReadOnlyList<QualitySystem> selected)
    {
        foreach (var system in selected)
        {
            info("");
            info($"Destinations for {system.ExpectedDatabase ?? system.SystemName}");
            var catalog = readCatalog(system);
            var suggestions = DestinationSuggestions.Propose(catalog);
            var others = settings.Systems.Where(other => other.Key != system.Key && other.TargetMappings.Count > 0).ToArray();
            while (true)
            {
                try
                {
                    var updated = Choose(system, suggestions, others);
                    if (updated is null) return null;
                    var candidate = settings.WithMappings(system.Key, updated.TargetMappings, updated.IgnoreTargetColumnsIfPresent);
                    Describe(updated, info, showPatterns: updated.TargetMappings.Count > 1);
                    Preview(updated, catalog, info);
                    if (updated.TargetMappings.Count != 0 || system.TargetMappings.Count != 0)
                    {
                        var confirm = Confirm(updated.TargetMappings.Count == 0);
                        if (confirm is null) return null;
                        if (!confirm.Value) continue;
                    }
                    settings = candidate;
                    break;
                }
                catch (InvalidOperationException ex)
                {
                    info(ex.Message);
                }
            }
        }
        return settings;
    }

    private bool? Confirm(bool removing)
    {
        var question = removing ? "Remove mappings and ignored columns? [y/N]" : "Use these mappings? [Y/n]";
        while (Ask(question) is { } answer)
        {
            switch (answer.ToLowerInvariant())
            {
                case "": return !removing;
                case "y": case "yes": return true;
                case "n": case "no": return false;
                default: info("Enter y or n."); break;
            }
        }
        return null;
    }

    private QualitySystem? Choose(QualitySystem system, IReadOnlyList<SuffixSuggestion> suggestions,
        IReadOnlyList<QualitySystem> others)
    {
        if (system.TargetMappings.Count > 0) Describe(system, info);
        for (var i = 0; i < suggestions.Count; i++)
        {
            var suggestion = suggestions[i];
            var action = suggestion.Replacement == "" ? $"Remove {suggestion.Suffix}" :
                $"Replace {suggestion.Suffix} with {suggestion.Replacement}";
            info($"  {i + 1}  {action} ({suggestion.Found} tables found)");
        }
        for (var i = 0; i < others.Count; i++)
            info($"  {suggestions.Count + i + 1}  Same as {others[i].ExpectedDatabase ?? others[i].SystemName}");
        info("  s  Remove or replace a suffix");
        info("  a  Advanced patterns (first match wins)");
        info("  n  No destination mapping");
        var prompt = system.TargetMappings.Count == 0 ? "Choose [no mapping]" : "Choose [keep current mappings]";
        var answer = Ask(prompt);
        if (answer is null) return null;
        IReadOnlyList<TargetMapping> mappings;
        var ignored = system.IgnoreTargetColumnsIfPresent;
        switch (answer.ToLowerInvariant())
        {
            case "n":
                return system with { TargetMappings = [], IgnoreTargetColumnsIfPresent = [] };
            case "":
                if (system.TargetMappings.Count == 0) return system;
                mappings = system.TargetMappings;
                break;
            case "s":
                var suffix = Ask("View suffix to remove");
                if (suffix is null) return null;
                if (suffix.Length == 0) throw new InvalidOperationException("Enter a nonempty view suffix.");
                var replacement = Ask("Table suffix [none]");
                if (replacement is null) return null;
                mappings = [TargetMapping.ForSuffix(suffix, replacement)];
                break;
            case "a":
                var rules = new List<TargetMapping>();
                while (true)
                {
                    var pattern = Ask(rules.Count == 0 ? "Regex for schema.view" : "Next regex [done]");
                    if (pattern is null) return null;
                    if (pattern.Length == 0) break;
                    var target = Ask("Destination schema.table (use $1 for the first capture)");
                    if (target is null) return null;
                    rules.Add(new TargetMapping(pattern, target));
                }
                if (rules.Count == 0) throw new InvalidOperationException("Enter at least one pattern.");
                mappings = rules;
                break;
            default:
                if (!int.TryParse(answer, out var number) || number < 1 || number > suggestions.Count + others.Count)
                    throw new InvalidOperationException("Choose a listed option or type q to cancel.");
                if (number <= suggestions.Count)
                {
                    var suggestion = suggestions[number - 1];
                    mappings = [TargetMapping.ForSuffix(suggestion.Suffix, suggestion.Replacement)];
                }
                else
                {
                    var source = others[number - suggestions.Count - 1];
                    mappings = source.TargetMappings;
                    ignored = source.IgnoreTargetColumnsIfPresent;
                }
                break;
        }

        var columns = Ask(ignored.Count == 0 ? "Destination columns to ignore, separated by commas [none]" :
            $"Ignored columns [{string.Join(", ", ignored)}] or - to clear");
        if (columns is null) return null;
        if (columns.Length != 0)
            ignored = columns == "-" ? [] : columns.Split(',', StringSplitOptions.TrimEntries);
        return system with { TargetMappings = mappings, IgnoreTargetColumnsIfPresent = ignored };
    }
}
