using System.Text;
using System.Text.RegularExpressions;

namespace MetaDataQuality.Core.Application;

public sealed record SqlModule(string Kind, string BaseName, string FilePath)
{
    public bool IsTransform => Kind is "View" or "InlineTvf";
}

public sealed record TransformInput(QualitySystem System, SqlModule Module, string? Target)
{
    public string TargetName(bool corpus) => Target is null ? "" : corpus ? $"{System.SystemName}.{Target}" : Target;
}

public static class SqlModules
{
    private const string Manifest = "split-manifest.tsv";
    private const string Columns = "ObjectKind\tSchema\tName\tFilePath\tSourceBatchStart\tSourceBatchEnd";
    private static readonly string[] GeneratedFolders = ["Views", "Tvf", "Functions", "_Unmatched"];

    // Recognize a module declaration and its SET batches. MetaTransformScript owns the SQL body.
    private const string Identifier = """(?:\[(?:[^\]]|\]\])+\]|"(?:[^"]|"")+"|[\p{L}_#@][\p{L}\p{N}_@$#]*)""";
    private const string Comment = @"(?:--[^\r\n]*|/\*[\s\S]*?\*/)";
    private static readonly Regex Header = Pattern(
        @"\A(?<prefix>(?:\s|" + Comment + @")*)(?:CREATE\s+(?:OR\s+ALTER\s+)?|ALTER\s+)(?<kind>VIEW|FUNCTION)\s+" +
        "(?<part>" + Identifier + @")(?:\s*\.\s*(?<part>" + Identifier + @")){0,2}(?!\s*\.)(?:(?<=\]|"")|(?=\s|;|\(|/\*|--|\z))");
    private static readonly Regex Separator = Pattern(@"(?m)^[^\S\r\n]*GO[^\S\r\n]*(?:\r?\n|\z)");
    private static readonly Regex SetOptions = Pattern(
        @"\A(?:\s|" + Comment + @")*(?:SET\s+(?:ANSI_NULLS|QUOTED_IDENTIFIER)\s+(?:ON|OFF)\b(?:\s|;|" + Comment + @")*)+\z");
    private static readonly Regex SkipText = Pattern(Comment + @"|'(?:[^']|'')*'|\[(?:[^\]]|\]\])*\]|""(?:[^""]|"""")*""");
    private static readonly Regex Returns = Pattern(@"\bRETURNS\s+(?:(?<multi>@[\p{L}\p{N}_@$#]+\s+TABLE\b)|(?<inline>TABLE\b))?");
    private static readonly Regex InlineBody = Pattern(@"\bRETURN\s*(?:\(|SELECT\b)");
    private static readonly Regex InvalidFileChars = Pattern("""[\x00-\x1f<>:"/\\|?*]""");

    private static Regex Pattern(string expression) =>
        new(expression, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5));

    public static string NormalizeDefinition(string sql, string schema, string name, string objectType)
    {
        // sp_rename leaves the old name in sys.sql_modules. Rewrite only the declaration.
        static string Quote(string part) => "[" + part.Replace("]", "]]") + "]";
        var identifier = $"{Quote(schema)}.{Quote(name)}";
        var kind = objectType == "V" ? "VIEW" : "FUNCTION";
        var header = Header.Match(sql);
        if (!header.Success || !header.Groups["kind"].Value.Equals(kind, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Cannot recognize SQL module header for {identifier}.");
        if (Separator.IsMatch(sql))
            throw new InvalidOperationException($"Standalone GO inside module {identifier}. The export cannot be split safely.");
        return $"{header.Groups["prefix"].Value}CREATE {kind} {identifier}{sql[header.Length..]}";
    }

    public static IReadOnlyList<SqlModule> Split(string root, ApplicationSettings settings)
    {
        settings.Validate();
        root = Path.GetFullPath(root);
        var stage = Directory.CreateDirectory(Path.Combine(root, ".split-" + Guid.NewGuid().ToString("N")));
        var modules = new List<SqlModule>();
        try
        {
            var systems = settings.Systems.Where(s => s.ImportTransforms).ToArray();
            foreach (var system in systems)
            {
                var input = Path.Combine(root, $"{system.Key}-Views.txt");
                if (!File.Exists(input))
                {
                    if (system.AllowEmptyTransforms) continue;
                    throw new FileNotFoundException($"Missing required raw input for {system.Key}.", input);
                }

                var folder = Directory.CreateDirectory(Path.Combine(stage.FullName, system.Key));
                SplitExport(input, system.DefaultSchema, folder.FullName, Path.Combine(root, system.Key), modules);
            }

            foreach (var system in systems)
                ValidateDestination(root, system);
            foreach (var system in systems)
                Publish(root, system, Path.Combine(stage.FullName, system.Key));
            return modules;
        }
        finally
        {
            DataQualityApplication.RemoveOutput(root, stage.FullName);
        }
    }

    private static void SplitExport(string input, string defaultSchema, string stage, string destination, List<SqlModule> modules)
    {
        using var manifest = new StreamWriter(Path.Combine(stage, Manifest), false, Encoding.UTF8);
        manifest.WriteLine(Columns);
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var options = new List<Batch>();
        var unmatched = 0;
        foreach (var batch in Batches(File.ReadAllText(input)))
        {
            if (string.IsNullOrWhiteSpace(batch.Text)) continue;
            if (SetOptions.IsMatch(batch.Text))
            {
                options.Add(batch);
                continue;
            }
            var header = Header.Match(batch.Text);
            if (!header.Success)
            {
                foreach (var pending in options) WriteUnmatched(pending);
                options.Clear();
                WriteUnmatched(batch);
                continue;
            }

            var parts = header.Groups["part"].Captures;
            var schema = parts.Count > 1 ? Unquote(parts[^2].Value) : defaultSchema;
            var name = Unquote(parts[^1].Value);
            if (schema.IndexOfAny(['\r', '\n', '\t']) >= 0 || name.IndexOfAny(['\r', '\n', '\t']) >= 0)
                throw new InvalidDataException($"Batch {batch.Number} contains an identifier that cannot be stored in a tab-separated manifest.");
            var kind = header.Groups["kind"].Value.Equals("VIEW", StringComparison.OrdinalIgnoreCase)
                ? "View" : FunctionKind(batch.Text[header.Length..]);
            var directory = ModuleFolder(kind);
            var file = $"{FilePart(schema)}.{FilePart(name)}";
            var relative = Path.Combine(directory, file + ".sql");
            for (var suffix = 2; !used.Add(relative); suffix++)
                relative = Path.Combine(directory, $"{file}-{suffix}.sql");

            Directory.CreateDirectory(Path.Combine(stage, directory));
            using (var sql = File.CreateText(Path.Combine(stage, relative)))
            {
                foreach (var option in options)
                {
                    option.WriteTo(sql);
                    sql.WriteLine();
                }
                batch.WriteTo(sql);
            }
            var path = Path.Combine(destination, relative);
            var first = options.Count > 0 ? options[0].Number : batch.Number;
            manifest.WriteLine($"{kind}\t{schema}\t{name}\t{path}\t{first}\t{batch.Number}");
            modules.Add(new(kind, $"{schema}.{name}", path));
            options.Clear();
        }
        foreach (var pending in options) WriteUnmatched(pending);

        void WriteUnmatched(Batch batch)
        {
            var folder = Directory.CreateDirectory(Path.Combine(stage, "_Unmatched"));
            using var sql = File.CreateText(Path.Combine(folder.FullName, $"batch-{++unmatched:D4}.sql"));
            batch.WriteTo(sql);
        }
    }

    private sealed record Batch(int Number, string Text, bool Terminated)
    {
        public void WriteTo(TextWriter writer)
        {
            writer.Write(Text);
            if (!Text.EndsWith('\n')) writer.WriteLine();
            if (Terminated) writer.WriteLine("GO");
        }
    }

    private static IEnumerable<Batch> Batches(string sql)
    {
        var start = 0;
        var number = 1;
        foreach (Match separator in Separator.Matches(sql))
        {
            yield return new(number++, sql[start..separator.Index], true);
            start = separator.Index + separator.Length;
        }
        if (start < sql.Length) yield return new(number, sql[start..], false);
    }

    private static string Unquote(string part) => part[0] switch
    {
        '[' => part[1..^1].Replace("]]", "]"),
        '"' => part[1..^1].Replace("\"\"", "\""),
        _ => part
    };

    private static string FilePart(string value)
    {
        var segment = InvalidFileChars.Replace(value, "_").Trim().TrimEnd('.', ' ');
        return segment.Length > 0 ? segment : throw new InvalidDataException($"Invalid file name segment for '{value}'.");
    }

    private static string FunctionKind(string declaration)
    {
        var text = SkipText.Replace(declaration, " ");
        var returns = Returns.Match(text);
        if (!returns.Success) return "UnknownFunction";
        if (returns.Groups["multi"].Success) return "MultiStatementTvf";
        if (!returns.Groups["inline"].Success) return "ScalarFunction";
        return InlineBody.IsMatch(text, returns.Index + returns.Length) ? "InlineTvf" : "UnknownFunction";
    }

    private static string ModuleFolder(string kind) => kind switch
    {
        "View" => "Views",
        "InlineTvf" => "Tvf",
        "ScalarFunction" => Path.Combine("Functions", "Scalar"),
        "MultiStatementTvf" => Path.Combine("Functions", "MultiStatementTvf"),
        "UnknownFunction" => Path.Combine("Functions", "Unknown"),
        _ => throw new InvalidDataException($"Unexpected split module kind '{kind}'.")
    };

    private static void ValidateDestination(string root, QualitySystem system)
    {
        var folder = Path.Combine(root, system.Key);
        if (File.Exists(folder))
            throw new InvalidOperationException($"Expected a module directory at '{folder}', found a file.");
        if (!Directory.Exists(folder)) return;
        RequireRegularPath(folder);
        var manifest = Path.Combine(folder, Manifest);
        DataQualityApplication.ValidateOutputFile(manifest);
        if (File.Exists(manifest))
        {
            if (File.ReadLines(manifest).FirstOrDefault() != Columns)
                throw new InvalidDataException($"Unrecognized split manifest at '{manifest}'.");
        }
        else if (GeneratedFolders.Any(name => Directory.Exists(Path.Combine(folder, name))))
            throw new InvalidOperationException($"Cannot replace existing folders in '{folder}' without a split manifest.");

        foreach (var name in GeneratedFolders)
            DataQualityApplication.ValidateOutputDirectory(root, Path.Combine(folder, name));
    }

    private static void Publish(string root, QualitySystem system, string stage)
    {
        var folder = Path.Combine(root, system.Key);
        var manifest = Path.Combine(folder, Manifest);
        if (Directory.Exists(folder))
        {
            foreach (var name in GeneratedFolders)
                DataQualityApplication.RemoveOutput(root, Path.Combine(folder, name));
            File.Delete(manifest);
        }

        // An optional source may have disappeared entirely. Its old SQL must not be reimported.
        if (!Directory.Exists(stage)) return;
        Directory.CreateDirectory(folder);
        foreach (var directory in Directory.EnumerateDirectories(stage))
            Directory.Move(directory, Path.Combine(folder, Path.GetFileName(directory)));
        File.Move(Path.Combine(stage, Manifest), manifest);
    }

    // A missing workspace alone cannot distinguish an empty database from a failed import.
    public static bool IsSchemaOnly(string root, QualitySystem system, IReadOnlyList<SqlModule>? modules = null)
    {
        var folder = Path.Combine(root, system.Key);
        return system.AllowEmptyTransforms && File.Exists(Path.Combine(folder, Manifest)) &&
            !Directory.Exists(Path.Combine(folder, "_Unmatched")) &&
            !(modules ?? ReadManifest(root, system)).Any(module => module.IsTransform);
    }

    public static IReadOnlyList<TransformInput> PrepareTransforms(QualitySystem system, IEnumerable<SqlModule> modules)
    {
        var mapper = new DestinationMapper(system.TargetMappings);
        return modules.Where(m => m.IsTransform)
            .Select(m => new TransformInput(system, m, m.Kind == "View" ? mapper.Resolve(m.BaseName) : null))
            .ToArray();
    }

    public static IReadOnlyList<SqlModule> ReadManifest(string root, QualitySystem system)
    {
        var folder = Path.GetFullPath(Path.Combine(root, system.Key));
        var path = Path.Combine(folder, Manifest);
        if (!File.Exists(path) && system.AllowEmptyTransforms) return [];
        RequireRegularPath(folder);
        RequireRegularPath(path);
        using var reader = File.OpenText(path);
        if (reader.ReadLine() != Columns)
            throw new InvalidDataException($"Unrecognized split manifest at '{path}'.");
        var result = new List<SqlModule>();
        while (reader.ReadLine() is { } line)
        {
            var fields = line.Split('\t');
            if (fields.Length != 6 || !Path.IsPathFullyQualified(fields[3]))
                throw new InvalidDataException($"Invalid split manifest row at '{path}'.");
            var file = Path.GetFullPath(fields[3]);
            var expected = Path.Combine(folder, ModuleFolder(fields[0]));
            if (Path.GetDirectoryName(file) != expected || Path.GetExtension(file) != ".sql")
                throw new InvalidDataException($"Unexpected file in split manifest at '{path}'.");
            if (fields[0].EndsWith("Function", StringComparison.Ordinal) || fields[0] == "MultiStatementTvf")
                RequireRegularPath(Path.Combine(folder, "Functions"));
            RequireRegularPath(expected);
            RequireRegularPath(file);
            result.Add(new(fields[0], $"{fields[1]}.{fields[2]}", file));
        }
        return result;
    }

    private static void RequireRegularPath(string path)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidOperationException($"Unexpected file system link at '{path}'.");
    }
}
