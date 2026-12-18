using System.Globalization;
using System.Text;
using Meta.Integration;
using Meta.Operations.Domain;
using MetaDataQuality;
using MetaDataQuality.Core;
using MetaDataQuality.Core.Rules;
using MetaSql;
using MetaWeave.Core;
using MetaWeaveScript.Execution;

namespace MetaConvert.DataQualityToSql;

public sealed partial class DataQualityToSqlConverter
{
    private const string MetaSqlDatabaseName = "DataQuality";
    private const string OperationalSqlFileName = "MetaDQ.Operational.sql";

    private static readonly Lazy<MetaWeaveScriptDirection> ForwardDirection = new(
        static () => new MetaWeaveScriptDirectionLoader().Load(
            ResolveWeaveWorkspacePath(),
            "forward"));

    private static readonly Lazy<string> OperationalSql = new(LoadOperationalSql);
    private static readonly Lazy<string> ExplainSql = new(() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "MetaDQ.Explain.sql"), Encoding.UTF8));
    private static readonly Lazy<string> ReportingSql = new(() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "MetaDQ.Reporting.sql"), Encoding.UTF8));

    public DataQualityToSqlResult Convert(string workspacePath, string outputPath)
        => Convert(workspacePath, outputPath, progress: null);

    public DataQualityToSqlResult Convert(
        string? workspacePath,
        string outputPath,
        Action<MetaWeaveScriptExecutionProgress>? progress, string? sourceDatabase = null, string? rulesPath = null,
        string? monitorSchemaPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        if (rulesPath is null && monitorSchemaPath is null) ArgumentException.ThrowIfNullOrWhiteSpace(workspacePath);
        var plan = workspacePath is null ? new CheckPlan([], [], "", null, 0) : Discover(workspacePath, progress);
        if (rulesPath is not null)
        {
            var rules = RuleSet.Load(rulesPath);
            sourceDatabase ??= rules.DatabaseName;
            if (!sourceDatabase.Equals(rules.DatabaseName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Rules for '{rules.DatabaseName}' cannot be deployed to '{sourceDatabase}'.");
            plan = AddBusinessRules(plan, rules, rulesPath);
        }
        var catalog = RegisterChecks(plan.Checks, plan.Transforms, sourceDatabase, plan.Assessment, plan.AnalysisId, monitorSchemaPath);
        return WriteOutput(outputPath, plan.Checks, catalog);
    }

    private sealed record CheckPlan(RegisteredCheck[] Checks, CheckTransform[] Transforms, string Assessment,
        string? AnalysisId, int CandidateCount);

    private static CheckPlan Discover(string workspacePath, Action<MetaWeaveScriptExecutionProgress>? progress)
    {
        var sourceState = TypedWorkspaceModelMapper.LoadStateAsync(workspacePath).GetAwaiter().GetResult();
        var source = new MetaDataQualityWorkspaceBinding().Read(sourceState);
        var binding = BindingAssessmentInspection.LoadReferencedAnalysis(source.BindingAssessmentSourceList.SingleOrDefault(),
            Path.GetFullPath(workspacePath));
        var (metaSql, relations) = Materialize(sourceState, progress);
        var candidateViews = metaSql.ViewList
            .Where(view => view.Name.StartsWith("v_", StringComparison.Ordinal))
            .OrderBy(static view => ParseDeployOrdinal(view.DeployOrdinal))
            .ThenBy(static view => view.Name, StringComparer.Ordinal)
            .ToArray();
        var summaryViews = metaSql.ViewList
            .Where(view => view.Name.StartsWith("r_", StringComparison.Ordinal))
            .ToDictionary(view => view.Name[2..], StringComparer.Ordinal);
        if (candidateViews.Length + summaryViews.Count != metaSql.ViewList.Count ||
            candidateViews.Length != summaryViews.Count ||
            candidateViews.Any(view => !summaryViews.ContainsKey(ResolveCandidateId(view))))
        {
            throw new InvalidOperationException("Each generated Data Quality check must have exactly one review summary.");
        }

        var purposes = ReadPurposes(relations);
        if (purposes.Count != summaryViews.Count || summaryViews.Keys.Any(id => !purposes.ContainsKey(id)))
            throw new InvalidOperationException("Each generated Data Quality check must have exactly one result mode.");

        var kinds = MetaDataQualityCandidateKindMap.Resolve(source);
        var measuredJoins = ReadMeasuredJoins(source, relations["join_check_contexts"]);
        var review = BuildJoinReviewQueries(source, measuredJoins);
        var generated = BuildChecks(source, candidateViews, summaryViews, purposes, review, ReadWithClauses(relations));
        var checks = IncludeReviewDefinitionHashes(source, generated, kinds);
        var scope = BuildTransformScope(source, measuredJoins);
        var transforms = scope.Where(t => purposes.ContainsKey(t.CandidateId)).ToArray();
        foreach (var t in transforms)
            if (t.ScriptId.Length > 512 || t.Name.Length > 512)
                throw new InvalidOperationException($"Transform '{t.ScriptId}' exceeds the 512-character runtime scope identifier or name limit.");
        var assessment = BuildAssessmentRegistration(source, binding, checks, scope, kinds);
        return new CheckPlan(checks, transforms, assessment, binding?.BindingAnalysisList.Single().Id, source.DataQualityCandidateList.Count);
    }

    private static DataQualityToSqlResult WriteOutput(string outputPath, RegisteredCheck[] checks, string catalog)
    {
        var operational = string.Join(Environment.NewLine, OperationalSql.Value, ExplainSql.Value, ReportingSql.Value);
        if (IsSqlFilePath(outputPath))
        {
            var path = Path.GetFullPath(outputPath);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, DeploymentMarker + Environment.NewLine + operational + Environment.NewLine + catalog);
            return CreateResult(path, checks.Length);
        }

        var outputDirectory = Path.GetFullPath(outputPath);
        if (File.Exists(Path.Combine(outputDirectory, "v_DataQualityReview.sql")))
            throw new InvalidOperationException("This output folder contains a legacy source installer. Generate the central pack in a fresh folder.");
        // Distinct checks can share a label, for example two missing predicates on the same table.
        var scripts = checks.GroupBy(check => SanitizeFileName(check.Name), StringComparer.OrdinalIgnoreCase)
            .SelectMany(group => group.Select(check => (
                FileName: (group.Count() == 1 ? group.Key : SanitizeFileName(check.Id)) + ".sql",
                check.DetailSql)))
            .ToArray();
        var fileNames = scripts.Select(script => script.FileName).Append(OperationalSqlFileName).Append("MetaDQ.Catalog.sql");
        if (fileNames.Distinct(StringComparer.OrdinalIgnoreCase).Count() != checks.Length + 2)
            throw new InvalidOperationException("Check names collide in split SQL output. Generate a combined .sql file for this workspace.");
        Directory.CreateDirectory(outputDirectory);
        foreach (var script in scripts)
            File.WriteAllText(Path.Combine(outputDirectory, script.FileName), script.DetailSql);
        File.WriteAllText(Path.Combine(outputDirectory, "MetaDQ.Catalog.sql"), catalog);
        File.WriteAllText(Path.Combine(outputDirectory, OperationalSqlFileName), operational);

        return CreateResult(outputDirectory, checks.Length);
    }

    private static (MetaSqlModel Model, IReadOnlyDictionary<string, MetaWeaveScriptQueryOutput> Relations) Materialize(
        InMemoryWorkspace source,
        Action<MetaWeaveScriptExecutionProgress>? progress)
    {
        var result = new MetaWeaveScriptExecutionService().ExecuteDirection(
            ForwardDirection.Value,
            new Dictionary<string, InMemoryWorkspace>(StringComparer.OrdinalIgnoreCase)
            {
                ["quality"] = source,
            },
            new InMemoryWorkspace(
                TypedWorkspaceModelMapper.LoadStateAsync(Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaSql")).GetAwaiter().GetResult().Model,
                new GenericInstance { ModelName = "MetaSql" }),
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["databaseName"] = MetaSqlDatabaseName,
            },
            progress, includeRelationOutputs: true);

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(
                "The sanctioned Data-Quality-to-SQL weave rejected the source workspace:" +
                Environment.NewLine +
                string.Join(
                    Environment.NewLine,
                    result.Issues.Select(static issue =>
                        $"{issue.Code}: {issue.Message}")));
        }

        return (new MetaSqlWorkspaceBinding().Read(result.OutputWorkspace!), result.RelationOutputs);
    }

    public const string DeploymentMarker = "/* MetaDQ central deployment v2 */";

    private enum CheckPurpose { Measurement, PatternReview }

    private sealed record RegisteredCheck(string Id, string Name, string SummaryView, string WithClause,
        string SummaryBody, string DetailSql, string? MatchProbe, string? Evidence, string? Hint, bool PerInputRow,
        JoinInvestigation[] Joins, CheckPurpose Purpose, string? ReviewDefinitionHash = null)
    {
        public string GenerationOutcome => Purpose == CheckPurpose.Measurement
            ? "Generated measurement" : "Generated pattern review";
    }

    private static Dictionary<string, int> ColumnIndexes(MetaWeaveScriptQueryOutput relation) =>
        relation.Columns.Select((column, index) => (column.Name, index))
            .ToDictionary(c => c.Name, c => c.index, StringComparer.Ordinal);

    private static Dictionary<string, CheckPurpose> ReadPurposes(IReadOnlyDictionary<string, MetaWeaveScriptQueryOutput> relations)
    {
        var purposes = new Dictionary<string, CheckPurpose>(StringComparer.Ordinal);
        Add(relations["runtime_views"], CheckPurpose.Measurement);
        Add(relations["semantic_views"], CheckPurpose.PatternReview);
        return purposes;

        void Add(MetaWeaveScriptQueryOutput views, CheckPurpose purpose)
        {
            var columns = ColumnIndexes(views);
            foreach (var row in views.Rows)
            {
                var id = row.Values[columns["CandidateId"]].ToInvariantString();
                if (!purposes.TryAdd(id, purpose))
                    throw new InvalidOperationException($"Generated check '{id}' has multiple result modes.");
            }
        }
    }

    private static Dictionary<string, string> ReadWithClauses(IReadOnlyDictionary<string, MetaWeaveScriptQueryOutput> relations)
    {
        var clauses = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var relation in new[] { relations["rowset_runtime_candidates"], relations["reduction_checks"] })
        {
            var columns = ColumnIndexes(relation);
            foreach (var row in relation.Rows)
            {
                var clause = row.Values[columns["WithClauseSql"]].StringValue?.Trim();
                if (string.IsNullOrEmpty(clause)) continue;
                var id = row.Values[columns["CandidateId"]].ToInvariantString();
                if (!clauses.TryAdd(id, clause) && clauses[id] != clause)
                    throw new InvalidOperationException($"Generated check '{id}' has conflicting modeled CTE clauses.");
            }
        }
        return clauses;
    }

    private static RegisteredCheck[] BuildChecks(MetaDataQualityModel source, View[] views,
        IReadOnlyDictionary<string, View> summaries, IReadOnlyDictionary<string, CheckPurpose> purposes,
        IReadOnlyDictionary<string, JoinReviewQueries> review, IReadOnlyDictionary<string, string> clauses)
    {
        var candidates = source.DataQualityCandidateList.ToDictionary(candidate => candidate.Id, StringComparer.Ordinal);

        return views.Select(view =>
        {
            var id = ResolveCandidateId(view);
            var candidate = candidates[id];
            var detail = ViewQuery(view);
            var prefix = clauses.GetValueOrDefault(id, "");
            var body = DetailBody(id, detail, prefix);
            var detailReference = $"FROM [dq].{QuoteIdentifier(view.Name)}";
            var summary = ViewQuery(summaries[id]);
            // Bind the relational input of the summary. Quoted captions and evidence text stay intact.
            var input = summary.LastIndexOf("\n" + detailReference, StringComparison.Ordinal);
            if (input < 0)
                throw new InvalidOperationException($"Missing generated summary input for '{id}'.");
            var derived = $"FROM (\n{body}\n) AS detail";
            summary = summary[..(input + 1)] + derived + summary[(input + 1 + detailReference.Length)..];
            review.TryGetValue(id, out var query);
            var evidence = query?.PerInputRow == true
                ? prefix + "\n" + query.EvidenceQuery!.Replace(detailReference, derived, StringComparison.Ordinal)
                : query?.EvidenceQuery ?? $"{prefix}\nSELECT TOP (20) * {derived} ORDER BY [SuspectCount] DESC, [KeyValues];";
            return new RegisteredCheck(id, candidate.Name, summaries[id].Name, prefix, summary, detail,
                query?.MatchProbe, evidence, query?.CheckHint ?? candidate.Rationale, query?.PerInputRow == true, query?.Joins ?? [], purposes[id]);
        }).ToArray();
    }

    private static string DetailBody(string id, string detail, string prefix)
    {
        if (prefix.Length == 0)
        {
            if (detail.StartsWith("WITH ", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Missing modeled CTE clause for '{id}'.");
            return detail;
        }
        if (!detail.StartsWith(prefix, StringComparison.Ordinal) || detail.Length == prefix.Length ||
            !char.IsWhiteSpace(detail[prefix.Length]))
            throw new InvalidOperationException($"Generated query does not match the modeled CTE clause for '{id}'.");
        return detail[prefix.Length..].TrimStart();
    }

    private static string ViewQuery(View view)
    {
        var header = $"CREATE OR ALTER VIEW [dq].{QuoteIdentifier(view.Name)}";
        var sql = view.DefinitionSql?.Trim();
        if (sql is null || !sql.StartsWith(header, StringComparison.Ordinal) ||
            !sql[header.Length..].TrimStart().StartsWith("AS", StringComparison.Ordinal))
            throw new InvalidOperationException($"Unexpected DQ weave definition for '{view.Name}'.");
        return sql[header.Length..].TrimStart()[2..].Trim().TrimEnd(';');
    }

    private static string RegisterChecks(RegisteredCheck[] checks, CheckTransform[] transforms, string? sourceDatabase,
        string assessment, string? analysisId, string? monitorSchemaPath)
    {
        if (sourceDatabase is not null && !IsSqlIdentifier(sourceDatabase))
            throw new ArgumentException("Supply a SQL Server database name of 1 to 128 characters.", nameof(sourceDatabase));
        var source = sourceDatabase is null ? "DB_NAME()" : SqlString(sourceDatabase);
        var sql = new StringBuilder();
        sql.AppendLine($"DECLARE @source sysname = DB_NAME(DB_ID({source}));");
        sql.AppendLine("""
            IF @source IS NULL OR DB_ID(@source) <= 4 OR DB_ID(@source) = DB_ID(N'MetaDQ')
                THROW 51000, N'Select the source database for registration or supply --source-database when generating SQL.', 1;
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            IF NOT EXISTS (SELECT 1 FROM [MetaDQ].dbo.CheckSource WITH (XLOCK,HOLDLOCK) WHERE SourceDatabaseName=@source)
                INSERT [MetaDQ].dbo.CheckSource (SourceDatabaseName) VALUES (@source);
            DELETE FROM [MetaDQ].dbo.CheckTransform WHERE SourceDatabaseName=@source;
            DELETE FROM [MetaDQ].dbo.CheckCatalog WHERE SourceDatabaseName=@source;
            """);
        var definitions = new StringBuilder();
        foreach (var c in checks)
        {
            definitions.Append("INSERT [MetaDQ].dbo.CheckCatalog (SourceDatabaseName,CandidateId,CheckName,SummaryView,WithClause,SummaryBody,DetailSql,MatchProbe,EvidenceQuery,CheckHint,PerInputRow,ReviewDefinitionHash)\n");
            definitions.Append($"VALUES (@source,{SqlString(c.Id)},{SqlString(c.Name)},{SqlString(c.SummaryView)},{SqlString(c.WithClause)},{SqlString(c.SummaryBody)},{SqlString(c.DetailSql)},{SqlStringOrNull(c.MatchProbe)},{SqlStringOrNull(c.Evidence)},{SqlStringOrNull(c.Hint)},{(c.PerInputRow ? 1 : 0)},{SqlHash(c.ReviewDefinitionHash)});\n");
            foreach (var (join, index) in c.Joins.Select((join, index) => (join, index)))
            {
                definitions.Append("INSERT [MetaDQ].dbo.CheckJoin (SourceDatabaseName,CandidateId,JoinNo,LeftInput,RightInput,CheckedSide,JoinCondition,LeftKeysSql,RightKeysSql)\n");
                definitions.Append($"VALUES (@source,{SqlString(c.Id)},{index + 1},{SqlString(join.Left)},{SqlString(join.Right)},{SqlString(join.CheckedSide)},{SqlString(join.Condition)},{SqlString(join.LeftKeysSql)},{SqlString(join.RightKeysSql)});\n");
            }
        }
        sql.Append(definitions);
        foreach (var t in transforms)
            sql.AppendLine($"INSERT [MetaDQ].dbo.CheckTransform (SourceDatabaseName,CandidateId,TransformScriptId,[Transform]) VALUES (@source,{SqlString(t.CandidateId)},{SqlString(t.ScriptId)},{SqlString(t.Name)});");
        var analysis = SqlStringOrNull(analysisId);
        var fingerprint = System.Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            Encoding.UTF8.GetBytes(analysis + "\n" + assessment + definitions)));
        sql.AppendLine($"""
            DECLARE @assessment bigint, @pack binary(32)=0x{fingerprint};
            SELECT @assessment=AssessmentId FROM [MetaDQ].dbo.Assessment WHERE SourceDatabaseName=@source AND PackHash=@pack;
            IF @assessment IS NULL
            BEGIN
                INSERT [MetaDQ].dbo.Assessment(SourceDatabaseName,PackHash,BindingAnalysisId) VALUES(@source,@pack,{analysis});
                SET @assessment=SCOPE_IDENTITY();
            """);
        sql.Append(assessment).AppendLine("END;");
        sql.AppendLine("UPDATE [MetaDQ].dbo.CheckSource SET AssessmentId=@assessment WHERE SourceDatabaseName=@source;");
        // A table entering or leaving monitoring does not change the check assessment.
        if (monitorSchemaPath is not null)
            RegisterMonitoredTables(sql, monitorSchemaPath);
        sql.AppendLine("COMMIT;").AppendLine("GO");
        return sql.ToString();
    }

    private static void RegisterMonitoredTables(StringBuilder sql, string monitorSchemaPath)
    {
        var schema = TypedWorkspaceModelMapper.Load(monitorSchemaPath, new MetaSchema.MetaSchemaWorkspaceBinding(), searchUpward: false);
        if (schema.SystemList.Count != 1)
            throw new InvalidOperationException("Supply a MetaSchema workspace for a single source system in --monitor-schema.");

        sql.AppendLine("""
            CREATE TABLE #TableScope (
                SchemaName sysname COLLATE Latin1_General_100_BIN2 NOT NULL,
                TableName sysname COLLATE Latin1_General_100_BIN2 NOT NULL,
                PRIMARY KEY (SchemaName,TableName));
            """);
        var tables = schema.TableList.Select(table => table.SchemaObject)
            .OrderBy(table => table.Schema.Name, StringComparer.Ordinal).ThenBy(table => table.Name, StringComparer.Ordinal);
        foreach (var batch in tables.Chunk(1000))
        {
            sql.AppendLine("INSERT #TableScope (SchemaName,TableName) VALUES");
            for (var i = 0; i < batch.Length; i++)
            {
                var table = batch[i];
                if (!IsSqlIdentifier(table.Schema.Name) || !IsSqlIdentifier(table.Name))
                    throw new InvalidOperationException("Monitored schema and table names must have 1 to 128 characters.");
                sql.Append($"({SqlString(table.Schema.Name)},{SqlString(table.Name)})").AppendLine(i == batch.Length - 1 ? ";" : ",");
            }
        }
        sql.AppendLine("""
            UPDATE m SET Active=0
            FROM [MetaDQ].dbo.MonitoredTable m
            WHERE m.SourceDatabaseName=@source AND m.Active=1
              AND NOT EXISTS (SELECT 1 FROM #TableScope t WHERE t.SchemaName=m.SchemaName AND t.TableName=m.TableName);

            INSERT [MetaDQ].dbo.MonitoredTable (SourceDatabaseName,SchemaName,TableName,Active)
            SELECT @source,t.SchemaName,t.TableName,1 FROM #TableScope t
            WHERE NOT EXISTS (SELECT 1 FROM [MetaDQ].dbo.MonitoredTable m
                WHERE m.SourceDatabaseName=@source AND m.Active=1 AND m.SchemaName=t.SchemaName AND m.TableName=t.TableName);
            DROP TABLE #TableScope;
            """);
    }

    private static string SqlString(string value) => "N'" + value.Replace("'", "''", StringComparison.Ordinal) + "'";
    private static string SqlStringOrNull(string? value) => value is null ? "NULL" : SqlString(value);

    private sealed record MeasuredJoin(string Kind, HashSet<JoinPattern> Patterns);

    // Both registration and investigation must use the orientation selected by the measurement weave.
    private static Dictionary<string, MeasuredJoin> ReadMeasuredJoins(MetaDataQualityModel source, MetaWeaveScriptQueryOutput contexts)
    {
        var columns = ColumnIndexes(contexts);
        var patterns = source.JoinPatternList.ToDictionary(pattern => pattern.Id, StringComparer.Ordinal);
        var measured = new Dictionary<string, MeasuredJoin>(StringComparer.Ordinal);
        foreach (var row in contexts.Rows)
        {
            var id = row.Values[columns["CandidateId"]].ToInvariantString();
            if (!measured.TryGetValue(id, out var join))
                measured.Add(id, join = new MeasuredJoin(row.Values[columns["CandidateKind"]].ToInvariantString(), []));
            join.Patterns.Add(patterns[row.Values[columns["ContextSortKey"]].ToInvariantString()]);
        }
        return measured;
    }

    private static CheckTransform[] BuildTransformScope(MetaDataQualityModel source, IReadOnlyDictionary<string, MeasuredJoin> measuredJoins)
    {
        var occurrences = source.JoinPatternOccurrenceList.ToLookup(row => row.JoinPattern);
        var corpus = source.CorpusRelationshipPatternOccurrenceLinkList.ToLookup(
            row => row.CorpusRelationshipPattern, row => row.JoinPatternOccurrence);
        var equivalences = source.CorpusColumnEquivalenceOccurrenceLinkList.ToLookup(
            row => row.CorpusColumnEquivalence, row => row.JoinPatternOccurrence);

        var outliers = source.JoinOutlierList.ToLookup(row => row.DataQualityCandidate, row => row.JoinPatternOccurrence);

        IEnumerable<CheckTransform> Match(DataQualityCandidate candidate, IEnumerable<JoinPatternOccurrence> matches)
        {
            // Unmeasured candidates retain their discovery scope for the assessment.
            if (measuredJoins.TryGetValue(candidate.Id, out var measured))
                matches = matches.Where(row => measured.Patterns.Contains(row.JoinPattern));
            return matches.Select(row => new CheckTransform(candidate.Id, row.TransformScriptId, row.TransformScriptName));
        }

        IEnumerable<CheckTransform> MatchOutliers(DataQualityCandidate candidate)
        {
            if (!outliers.Contains(candidate))
                throw new InvalidOperationException($"Check '{candidate.Id}' has no modeled join outliers.");
            return Match(candidate, outliers[candidate]);
        }

        var scope = source.DataQualityCandidateJoinPatternLinkList.SelectMany(row => Match(row.DataQualityCandidate, occurrences[row.JoinPattern]))
            .Concat(source.ViewOutputPrimaryKeyList.Select(key => new CheckTransform(key.OutputDuplicateRisk.DataQualityCandidate.Id, key.MetaTransformScriptTransformScriptId, key.TransformScriptName)))
            .Concat(source.ForcedUniquenessList
                .Select(row => new CheckTransform(row.DataQualityCandidate.Id, row.RowReduction.MetaTransformScriptTransformScriptId, row.RowReduction.TransformScriptName)))
            .Concat(source.NonDeterministicRowSelectionList
                .Select(row => new CheckTransform(row.DataQualityCandidate.Id, row.RowReduction.MetaTransformScriptTransformScriptId, row.RowReduction.TransformScriptName)))
            .Concat(source.ConflictingDiscardedValuesList
                .Select(row => new CheckTransform(row.DataQualityCandidate.Id, row.RowReduction.MetaTransformScriptTransformScriptId, row.RowReduction.TransformScriptName)))
            .Concat(source.ImpliedForeignKeyMissingReferenceList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.DominantPattern])))
            .Concat(source.ImpliedUniqueKeyViolationList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.DominantPattern])))
            .Concat(source.ImpliedJoinFanoutRiskList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.DominantPattern])))
            .Concat(source.ImpliedOutputDuplicateRiskList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.DominantPattern])))
            .Concat(source.MinorityJoinPatternList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.OutlierPattern])))
            .Concat(source.IncompleteCompositeJoinList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.OutlierPattern])))
            .Concat(source.SuspiciousExtraJoinPredicateList.SelectMany(row => Match(row.DataQualityCandidate, corpus[row.OutlierPattern])))
            .Concat(source.MissingCommonFilterList.SelectMany(row => MatchOutliers(row.DataQualityCandidate)))
            .Concat(source.MinorityColumnEquivalenceList.SelectMany(row => Match(row.DataQualityCandidate, equivalences[row.OutlierEquivalence])))
            .Concat(source.InnerJoinAgainstUsuallyOptionalRelationshipList.SelectMany(row => MatchOutliers(row.DataQualityCandidate)))
            .Concat(source.LeftJoinAgainstUsuallyMandatoryRelationshipList.SelectMany(row => MatchOutliers(row.DataQualityCandidate)))
            .Distinct()
            .OrderBy(row => row.CandidateId, StringComparer.Ordinal)
            .ThenBy(row => row.ScriptId, StringComparer.Ordinal)
            .ThenBy(row => row.Name, StringComparer.Ordinal)
            .ToArray();

        foreach (var script in scope.GroupBy(row => row.ScriptId, StringComparer.Ordinal))
        {
            if (script.Select(row => row.Name).Distinct(StringComparer.Ordinal).Skip(1).Any())
                throw new InvalidOperationException($"Transform '{script.Key}' has inconsistent names in the DQ workspace.");
        }

        return scope;
    }

    private sealed record CheckTransform(string CandidateId, string ScriptId, string Name);

    private static Dictionary<string, JoinReviewQueries> BuildJoinReviewQueries(MetaDataQualityModel source,
        IReadOnlyDictionary<string, MeasuredJoin> measuredJoins)
    {
        var proven = source.PhysicalJoinComparisonList.Select(row => row.JoinPattern).ToHashSet();
        var rowsets = source.RowsetJoinComparisonList.ToLookup(row => row.JoinPatternOccurrence.JoinPattern);
        var keysByPattern = source.JoinPatternKeyPartList.ToLookup(key => key.JoinPattern);
        var identifierParts = source.JoinPatternKeyPartInputObjectIdentifierPartList
            .ToLookup(part => (part.JoinPatternKeyPart, part.InputSide));
        var queries = new Dictionary<string, JoinReviewQueries>(StringComparer.Ordinal);

        foreach (var (candidateId, measured) in measuredJoins)
        {
            var kind = measured.Kind;
            var patterns = measured.Patterns.OrderBy(pattern => pattern.Id, StringComparer.Ordinal).ToArray();
            var fanout = kind == CandidateKinds.JoinMultiplicityExplosion;
            if (patterns.Length == 1 && !proven.Contains(patterns[0]) && rowsets[patterns[0]].ToArray() is [var comparison]
                && kind is CandidateKinds.JoinOrphan or CandidateKinds.OuterJoinNullExpansion or CandidateKinds.JoinMultiplicityExplosion)
            {
                var input = kind == CandidateKinds.JoinOrphan ? comparison.SecondInputName : comparison.FirstInputName;
                var lookup = kind == CandidateKinds.JoinOrphan ? comparison.FirstInputName : comparison.SecondInputName;
                var hint = fanout ? $"Should one {input} row match several {lookup} rows?" : $"Should each {input} row have a match in {lookup}?";
                var sample = $"SELECT TOP (20) [KeyValues] AS [Join inputs], [SuspectCount] AS {QuoteIdentifier(fanout ? "Matches per input row" : "Unmatched rows")} "
                    + $"FROM [dq].{QuoteIdentifier("v_" + candidateId)} ORDER BY [SuspectCount] DESC, [KeyValues];";
                JoinInvestigation[] investigations = comparison is { FirstInputSourceSql: { } left, FirstKeyColumnsSql: { } leftKeys,
                    SecondInputSourceSql: { } right, SecondKeyColumnsSql: { } rightKeys, JoinConditionSql: { } condition }
                    ? [new(comparison.FirstInputName, comparison.SecondInputName, CheckedSide(kind), condition,
                        InputKeys(left, leftKeys, comparison.WithClauseSql), InputKeys(right, rightKeys, comparison.WithClauseSql))]
                    : [];
                queries[candidateId] = new JoinReviewQueries(null, sample, hint, investigations, PerInputRow: true);
                continue;
            }
            if (patterns.Any(pattern => !proven.Contains(pattern))) continue;
            var joins = patterns.Select(pattern => DescribeJoin(keysByPattern[pattern], identifierParts)).ToArray();
            if (joins.Any(join => join is null))
                continue;

            var investigationsForCheck = joins.Select(join => join!.Investigation(kind)).ToArray();
            if (fanout && joins.Length != 1)
            {
                queries[candidateId] = new JoinReviewQueries(null, null, null, investigationsForCheck);
                continue;
            }
            var evidence = string.Join("\n\n", joins.Select(join => RenderEvidence(join!, kind)).Distinct());
            queries[candidateId] = new JoinReviewQueries(fanout ? RenderMatchProbe(joins[0]!) : null, evidence,
                joins.Length == 1 ? DescribeCheckQuestion(kind, joins[0]!) : kind switch
                {
                    CandidateKinds.JoinOrphan => "Which of the unmatched keys require a match?",
                    CandidateKinds.OuterJoinNullExpansion => "Which of the rows kept by the outer join require a match?",
                    _ => null
                }, investigationsForCheck, PerInputRow: fanout);
        }

        return queries;
    }

    private static ReviewJoin? DescribeJoin(IEnumerable<JoinPatternKeyPart> patternKeys,
        ILookup<(JoinPatternKeyPart, string), JoinPatternKeyPartInputObjectIdentifierPart> identifierParts)
    {
        var keys = patternKeys.OrderBy(key => ParseDeployOrdinal(key.Ordinal)).ToArray();
        if (keys.Length == 0 || !int.TryParse(keys[0].JoinPattern.EqualityPredicateCount, out var expected)
            || keys.Length != expected || keys.Any(key =>
                !IsSqlIdentifier(key.FirstJoinInputColumnName) || !IsSqlIdentifier(key.SecondJoinInputColumnName)))
            return null;

        var first = keys.Select(key => ReadObjectName(identifierParts[(key, "First")])).Distinct().ToArray();
        var second = keys.Select(key => ReadObjectName(identifierParts[(key, "Second")])).Distinct().ToArray();
        if (first.Length != 1 || second.Length != 1 || first[0] is not { } left || second[0] is not { } right)
            return null;

        var firstColumns = keys.Select(key => key.FirstJoinInputColumnName!).Distinct().ToArray();
        var secondColumns = keys.Select(key => key.SecondJoinInputColumnName!).Distinct().ToArray();
        var condition = string.Join(" AND ", keys.Select(key =>
            $"a.{QuoteIdentifier(key.FirstJoinInputColumnName!)} = b.{QuoteIdentifier(key.SecondJoinInputColumnName!)}"));
        var selfJoin = left == right;
        var displayCondition = string.Join(" AND ", keys.Select(key =>
            $"{(selfJoin ? "a" : left.SqlName)}.{QuoteIdentifier(key.FirstJoinInputColumnName!)} = {(selfJoin ? "b" : right.SqlName)}.{QuoteIdentifier(key.SecondJoinInputColumnName!)}"));
        return new ReviewJoin(left, right, firstColumns, secondColumns, condition, displayCondition);
    }

    private static string RenderMatchProbe(ReviewJoin join) => $"""
        SELECT @Matched = COUNT_BIG(CASE WHEN m.Matches > 0 THEN 1 END),
               @Repeated = COUNT_BIG(CASE WHEN m.Matches > 1 THEN 1 END),
               @Maximum = MAX(m.Matches)
        FROM {join.Left.SqlName} AS a
        CROSS APPLY (SELECT COUNT_BIG(*) AS Matches FROM {join.Right.SqlName} AS b WHERE {join.Condition}) AS m;
        """;

    private static string DescribeCheckQuestion(string kind, ReviewJoin join) => kind switch
    {
        CandidateKinds.JoinOrphan or CandidateKinds.ImpliedForeignKeyMissingReference =>
            $"Should each {join.Right.Table} row have a match in {join.Left.Table}?",
        CandidateKinds.OuterJoinNullExpansion => $"Should each {join.Left.Table} row have a match in {join.Right.Table}?",
        CandidateKinds.JoinMultiplicityExplosion => $"Can one {join.Left.Table} row match several rows in {join.Right.Table}?",
        CandidateKinds.ImpliedUniqueKeyViolation => $"Should this join key identify one row in {join.Left.Table}?",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported runtime check kind."),
    };

    private static string RenderEvidence(ReviewJoin join, string kind)
    {
        var leftKeys = string.Join(", ", join.LeftColumns.Select(column => $"a.{QuoteIdentifier(column)}"));
        var rightKeys = string.Join(", ", join.RightColumns.Select(column => $"b.{QuoteIdentifier(column)}"));
        var sameTableName = string.Equals(join.Left.Table, join.Right.Table, StringComparison.OrdinalIgnoreCase);
        var leftProjection = RenderKeyProjection("a", join.Left, join.LeftColumns, sameTableName ? "left" : null);
        if (kind == CandidateKinds.ImpliedUniqueKeyViolation)
            return $"""
                SELECT TOP (20) {leftProjection}, COUNT_BIG(*) AS [Rows with this key]
                FROM {join.Left.SqlName} AS a
                GROUP BY {leftKeys}
                HAVING COUNT_BIG(*) > 1
                ORDER BY COUNT_BIG(*) DESC, {leftKeys};
                """;

        var rightProjection = RenderKeyProjection("b", join.Right, join.RightColumns, sameTableName ? "right" : null);
        if (kind == CandidateKinds.JoinMultiplicityExplosion)
            return $"""
                SELECT DISTINCT TOP (20) {leftProjection}, {rightProjection}, m.Matches AS MatchesPerInputRow
                FROM {join.Left.SqlName} AS a
                CROSS APPLY (SELECT COUNT_BIG(*) AS Matches FROM {join.Right.SqlName} AS b WHERE {join.Condition}) AS m
                INNER JOIN {join.Right.SqlName} AS b ON {join.Condition}
                WHERE m.Matches > 1
                ORDER BY MatchesPerInputRow DESC, {leftKeys}, {rightKeys};
                """;

        var leftPreserved = kind == CandidateKinds.OuterJoinNullExpansion;
        var joinOperator = leftPreserved ? "LEFT" : "RIGHT";
        var missingKey = leftPreserved ? $"b.{QuoteIdentifier(join.RightColumns[0])}" : $"a.{QuoteIdentifier(join.LeftColumns[0])}";
        return $"""
            SELECT TOP (20) {leftProjection}, {rightProjection}
            FROM {join.Left.SqlName} AS a
            {joinOperator} JOIN {join.Right.SqlName} AS b ON {join.Condition}
            WHERE {missingKey} IS NULL
            ORDER BY {(leftPreserved ? leftKeys : rightKeys)};
            """;
    }

    private static string RenderKeyProjection(string alias, ReviewObject table, IEnumerable<string> columns, string? side) =>
        string.Join(", ", columns.Select(column =>
        {
            var label = side is null ? $"{table.Table}.{column}" : $"{table.Table}.{column} ({side})";
            // SQL Server limits the length of a column alias as well as an object name.
            return $"{alias}.{QuoteIdentifier(column)} AS {QuoteIdentifier(label.Length <= 128 ? label : alias + "." + column[..Math.Min(126, column.Length)])}";
        }));

    private static ReviewObject? ReadObjectName(IEnumerable<JoinPatternKeyPartInputObjectIdentifierPart> parts)
    {
        var identifiers = parts.OrderBy(part => ParseDeployOrdinal(part.Ordinal)).Select(part => part.Value).ToArray();
        return identifiers.Length is 2 or 3 && identifiers.All(IsSqlIdentifier)
            ? new ReviewObject(string.Join(".", identifiers.Select(QuoteIdentifier)), identifiers[^1])
            : null;
    }

    private sealed record ReviewObject(string SqlName, string Table);
    private sealed record ReviewJoin(ReviewObject Left, ReviewObject Right, string[] LeftColumns, string[] RightColumns, string Condition, string DisplayCondition)
    {
        public JoinInvestigation Investigation(string kind) => new(Left == Right ? Left.SqlName + " AS a" : Left.SqlName,
            Left == Right ? Right.SqlName + " AS b" : Right.SqlName, CheckedSide(kind), DisplayCondition,
            InputKeys(Left.SqlName + " AS a", string.Join(", ", LeftColumns.Select(c => "a." + QuoteIdentifier(c)))),
            InputKeys(Right.SqlName + " AS b", string.Join(", ", RightColumns.Select(c => "b." + QuoteIdentifier(c)))));
    }

    private static string CheckedSide(string kind) =>
        kind is CandidateKinds.JoinOrphan or CandidateKinds.ImpliedForeignKeyMissingReference ? "Right" : "Left";

    private static string InputKeys(string source, string columns, string? withClause = null) =>
        (string.IsNullOrEmpty(withClause) ? "" : withClause + "\n") + $"SELECT DISTINCT {columns}\nFROM {source}\nORDER BY {columns};";

    private sealed record JoinInvestigation(string Left, string Right, string CheckedSide, string Condition, string LeftKeysSql, string RightKeysSql);
    private sealed record JoinReviewQueries(string? MatchProbe, string? EvidenceQuery, string? CheckHint, JoinInvestigation[] Joins, bool PerInputRow = false);

    private static bool IsSqlIdentifier(string? value) => value is { Length: > 0 and <= 128 };

    private static string QuoteIdentifier(string value) => "[" + value.Replace("]", "]]", StringComparison.Ordinal) + "]";

    private static string ResolveCandidateId(View view)
    {
        const string prefix = "v_";
        if (!view.Name.StartsWith(prefix, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"The sanctioned Data-Quality-to-SQL weave produced candidate view " +
                $"'{view.Id}' without the required '{prefix}' name prefix.");
        }

        return view.Name[prefix.Length..];
    }

    private static int ParseDeployOrdinal(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : int.MaxValue;

    private static bool IsSqlFilePath(string path) =>
        string.Equals(Path.GetExtension(path), ".sql", StringComparison.OrdinalIgnoreCase);

    private static string SanitizeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars().ToHashSet();
        var chars = value
            .Select(ch => invalidChars.Contains(ch) ? '_' : ch)
            .ToArray();
        var sanitized = new string(chars).Trim();
        return string.IsNullOrWhiteSpace(sanitized)
            ? "DataQualityCandidate"
            : sanitized;
    }

    private static DataQualityToSqlResult CreateResult(
        string outputPath,
        int candidateViewCount) =>
        new()
        {
            OutputPath = outputPath,
            CandidateViewCount = candidateViewCount,
            DashboardViewCount = 1,
            OperationalTableCount = 20,
            OperationalProcedureCount = 10,
        };

    private static string LoadOperationalSql()
    {
        return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, OperationalSqlFileName), Encoding.UTF8);
    }

    private static string ResolveWeaveWorkspacePath()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Weaves",
            "DataQualityToSql");
        if (!File.Exists(Path.Combine(path, "workspace.meta")))
        {
            throw new InvalidOperationException(
                $"The sanctioned Data-Quality-to-SQL weave was not found at '{path}'.");
        }

        return path;
    }
}

public sealed class DataQualityToSqlResult
{
    public required string OutputPath { get; init; }

    public required int CandidateViewCount { get; init; }

    public required int DashboardViewCount { get; init; }

    public required int OperationalTableCount { get; init; }

    public required int OperationalProcedureCount { get; init; }

    public int ScriptCount => CandidateViewCount + DashboardViewCount + 1;
}
