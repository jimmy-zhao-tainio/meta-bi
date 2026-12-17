using Meta.Integration;
using MetaSchema;
using MetaDataType;
using MetaDataType.Core;
using MetaTransformBinding;
using MetaTransformScript;
using MetaTransformScript.Sql;

namespace MetaTransform.Binding;

public enum TransformBindingStage { ReadingSources, Binding, Validation }

// Each pass has its own population. Only scripts that bound successfully reach validation.
public readonly record struct TransformBindingProgress(
    TransformBindingStage Stage, int Completed, int Total, int Skipped = 0);

public sealed class TransformBindingWorkspaceService
{
    public BindToWorkspaceResult BindValidatedToXmlWorkspace(
        string transformWorkspacePath,
        IEnumerable<string> sourceSchemaWorkspacePaths,
        string targetSchemaWorkspacePath,
        string executeSystemName,
        string? executeSystemDefaultSchemaName,
        string newWorkspacePath,
        TransformBindingValidationOptions? validationOptions = null,
        bool allowPartial = false,
        string? dataTypeWorkspacePath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newWorkspacePath);
        var workspacePath = Path.GetFullPath(newWorkspacePath);
        var result = BindValidated(
            transformWorkspacePath,
            sourceSchemaWorkspacePaths,
            targetSchemaWorkspacePath,
            executeSystemName,
            executeSystemDefaultSchemaName,
            validationOptions,
            allowPartial,
            dataTypeWorkspacePath);
        Meta.Integration.TypedWorkspaceModelMapper.Create(result.Model, TransformBindingModels.LoadContract(), new MetaTransformBindingWorkspaceBinding(), workspacePath, "xml");
        return result with { WorkspacePath = workspacePath };
    }

    public BindToWorkspaceResult BindValidated(
        string transformWorkspacePath,
        IEnumerable<string> sourceSchemaWorkspacePaths,
        string targetSchemaWorkspacePath,
        string executeSystemName,
        string? executeSystemDefaultSchemaName,
        TransformBindingValidationOptions? validationOptions = null,
        bool allowPartial = false,
        string? dataTypeWorkspacePath = null,
        Action<TransformBindingProgress>? progress = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transformWorkspacePath);
        ArgumentNullException.ThrowIfNull(sourceSchemaWorkspacePaths);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetSchemaWorkspacePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(executeSystemName);

        var transformWorkspaceFullPath = Path.GetFullPath(transformWorkspacePath);
        var targetSchemaWorkspaceFullPath = Path.GetFullPath(targetSchemaWorkspacePath);
        var normalizedExecuteSystemName = executeSystemName.Trim();
        var normalizedExecuteSystemDefaultSchemaName = executeSystemDefaultSchemaName?.Trim() ?? string.Empty;

        var sourceSchemas = LoadSourceSchemaWorkspaces(sourceSchemaWorkspacePaths);
        var targetSchema = LoadSchemaWorkspace(targetSchemaWorkspaceFullPath, "target");

        var catalogPath = string.IsNullOrWhiteSpace(dataTypeWorkspacePath)
            ? MetaDataTypeWorkspaceProvider.DefaultWorkspacePath : Path.GetFullPath(dataTypeWorkspacePath);
        var catalogState = TypedWorkspaceModelMapper.LoadStateAsync(catalogPath).GetAwaiter().GetResult();
        var dataTypes = new MetaDataTypeWorkspaceBinding().Read(catalogState);
        var catalogFingerprint = BindingInputSnapshot.Fingerprint(catalogState);
        var typeValidator = new SqlServerSchemaTypeValidator(dataTypes);
        foreach (var source in sourceSchemas) ValidateSchemaTypes(source.Model, "Source");
        ValidateSchemaTypes(targetSchema.Model, "Target");

        void ValidateSchemaTypes(MetaSchemaModel schema, string role)
        {
            try { typeValidator.Validate(schema); }
            catch (SchemaTypeValidationException ex)
            {
                throw new TransformBindingValidationException(role + "SchemaFieldMetaDataType" +
                    (ex.Code == "Missing" ? "Missing" : "NotSanctioned"), ex.Message);
            }
        }

        var sourceSystemNames = sourceSchemas
            .Select(item => item.SystemName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var transformState = TypedWorkspaceModelMapper.LoadStateAsync(transformWorkspaceFullPath).GetAwaiter().GetResult();
        var transformModel = new MetaTransformScriptWorkspaceBinding().Read(transformState);
        var transformFingerprint = BindingInputSnapshot.Fingerprint(transformState);
        var transformScripts = ResolveScripts(transformModel);
        var (sourceIdentifiers, viewCount) = ReadSources(transformModel, transformScripts, progress);

        var hasOnePartSourceIdentifier = sourceIdentifiers.Any(item => item.PartCount == 1);
        var hasOneOrTwoPartSourceIdentifier = sourceIdentifiers.Any(item => item.PartCount is 1 or 2);

        if (hasOneOrTwoPartSourceIdentifier &&
            !sourceSystemNames.Contains(normalizedExecuteSystemName))
        {
            throw new TransformBindingValidationException(
                "ExecuteSystemNotPresentInSourceSchemas",
                $"Execute system '{normalizedExecuteSystemName}' is required for one/two-part source identifiers but was not found among source schema systems: {string.Join(", ", sourceSystemNames.OrderBy(static item => item, StringComparer.OrdinalIgnoreCase))}.");
        }

        if (hasOnePartSourceIdentifier &&
            string.IsNullOrWhiteSpace(normalizedExecuteSystemDefaultSchemaName))
        {
            throw new TransformBindingValidationException(
                "ExecuteSystemDefaultSchemaNameRequired",
                "At least one source identifier is one-part and requires --execute-system-default-schema-name.");
        }

        var combinedSourceSchemaModel = BuildCombinedSourceSchemaModel(sourceSchemas);
        var sourceResolver = new MetaSchemaTableResolver(combinedSourceSchemaModel);
        var targetResolver = new MetaSchemaTableResolver(targetSchema.Model);

        var baseOptions = validationOptions ?? TransformBindingValidationOptions.Default;
        var resolvedOptions = TransformBindingValidationOptions.Create(
            baseOptions.IgnoredTargetColumnNames,
            baseOptions.IgnoredTargetColumnNamesIfPresent,
            normalizedExecuteSystemName,
            normalizedExecuteSystemDefaultSchemaName);

        var merge = new BindingModelMerge();
        var validatedModel = merge.Model;
        var sourceBoundCount = transformScripts.Length;

        if (!allowPartial)
        {
            var packages = BindTransformScripts(
                transformModel,
                transformScripts,
                sourceResolver,
                targetResolver,
                normalizedExecuteSystemName,
                normalizedExecuteSystemDefaultSchemaName, dataTypes, progress);
            EnsureBindingSucceeded(packages);

            merge.AddAll(packages);
            new TransformBindingValidationService(validatedModel, sourceResolver, targetResolver, typeValidator, resolvedOptions)
                .Validate(packages.Select(item => item.Bound).ToArray(), progress);
        }

        var analysis = new BindingAnalysis
        {
            Id = Guid.NewGuid().ToString("N"),
            TransformWorkspace = transformWorkspaceFullPath,
            TargetSchemaWorkspace = targetSchemaWorkspaceFullPath,
            DataTypeWorkspace = catalogPath,
            TransformFingerprint = transformFingerprint,
            TargetSchemaFingerprint = targetSchema.Fingerprint,
            DataTypeFingerprint = catalogFingerprint,
            ExecuteSystemName = normalizedExecuteSystemName,
            DefaultSchemaName = normalizedExecuteSystemDefaultSchemaName.Length == 0 ? null : normalizedExecuteSystemDefaultSchemaName
        };
        validatedModel.BindingAnalysisList.Add(analysis);
        foreach (var source in sourceSchemas)
            validatedModel.AnalysisSourceSchemaList.Add(new() { Id = source.WorkspacePath, Workspace = source.WorkspacePath, Fingerprint = source.Fingerprint, BindingAnalysis = analysis });
        foreach (var name in resolvedOptions.IgnoredTargetColumnNames)
            validatedModel.IgnoredTargetFieldNameList.Add(new() { Id = name, Name = name, BindingAnalysis = analysis });
        foreach (var name in resolvedOptions.IgnoredTargetColumnNamesIfPresent)
            validatedModel.IgnoredTargetFieldNameIfPresentList.Add(new() { Id = name, Name = name, BindingAnalysis = analysis });
        var assessments = transformScripts.ToDictionary(script => script.Id, script => new TransformAssessment
        {
            Id = script.Id, MetaTransformScriptTransformScriptId = script.Id, TransformScriptName = script.Name, BindingAnalysis = analysis
        }, StringComparer.Ordinal);
        validatedModel.TransformAssessmentList.AddRange(assessments.Values);

        if (allowPartial)
        {
            var recorders = assessments.ToDictionary(pair => pair.Key,
                pair => new TransformAssessmentRecorder(validatedModel, pair.Value), StringComparer.Ordinal);
            var packages = BindTransformScripts(
                transformModel,
                transformScripts,
                sourceResolver,
                targetResolver,
                normalizedExecuteSystemName,
                normalizedExecuteSystemDefaultSchemaName, dataTypes,
                recorders, progress);
            sourceBoundCount = packages.Count;

            var completed = 0;
            var skipped = 0;
            if (packages.Count > 0)
                progress?.Invoke(new(TransformBindingStage.Validation, 0, packages.Count));
            foreach (var package in packages)
            {
                var recorder = recorders[package.TransformScript.Id];
                var packageModel = package.CreateModel();
                try
                {
                    new TransformBindingValidationService(packageModel, sourceResolver, targetResolver, typeValidator, resolvedOptions, recorder)
                        .Validate([package.Bound]);
                    if (!recorder.HasObservations)
                        merge.Add(packageModel, package.TransformScript.Name);
                }
                catch (TransformBindingValidationException ex)
                {
                    recorder.ValidationBlocked(ex);
                }
                if (recorder.HasObservations)
                    skipped++;
                completed++;
                progress?.Invoke(new(TransformBindingStage.Validation, completed, packages.Count, skipped));
            }
        }

        foreach (var validation in validatedModel.ValidationList)
            assessments[validation.TransformBinding.MetaTransformScriptTransformScriptId].Validation = validation;

        var objectIssues = TransformBindingPartialReportService.GetIssues(validatedModel);
        // Failed views still contribute to mapping coverage, even when no binding could be saved.
        var mappedViewIds = transformModel.ScriptObjectViewList
            .Where(view => !string.IsNullOrWhiteSpace(view.TargetSqlIdentifier))
            .Select(view => view.TransformScript.Id)
            .ToHashSet(StringComparer.Ordinal);
        var validatedViews = validatedModel.ValidationTargetRowsetLinkList
            .Select(link => link.Validation.TransformBinding.MetaTransformScriptTransformScriptId)
            .Intersect(mappedViewIds, StringComparer.Ordinal).Count();
        return new BindToWorkspaceResult(
            validatedModel,
            string.Empty,
            transformScripts.Length,
            validatedModel.TransformBindingList.Count,
            validatedModel.RowsetList.Count(item =>
                string.Equals(item.DerivationKind, "Source", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(item.SqlIdentifier)),
            validatedModel.TransformBindingTargetList.Count,
            objectIssues.Count,
            objectIssues.Count,
            validatedModel.ValidationSourceRowsetLinkList.Count,
            validatedModel.ValidationTargetRowsetLinkList.Count,
            validatedModel.ValidationSourceColumnLinkList.Count,
            validatedModel.ValidationTargetColumnLinkList.Count,
            objectIssues)
        {
            Summary = new(transformScripts.Length, sourceBoundCount, viewCount,
                mappedViewIds.Count, validatedViews, validatedModel.TransformBindingList.Count)
        };
    }

    // Test support for consumers that need syntax-derived rowsets without schema contracts.
    // Strict read/write/delete facts belong to BindValidatedToXmlWorkspace.
    internal BindToWorkspaceResult BindStructureToXmlWorkspace(
        string transformWorkspacePath,
        string newWorkspacePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transformWorkspacePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(newWorkspacePath);

        var transformWorkspaceFullPath = Path.GetFullPath(transformWorkspacePath);
        var bindingWorkspaceFullPath = Path.GetFullPath(newWorkspacePath);

        var transformModel = MetaTransformScriptInstance.LoadFromWorkspace(transformWorkspaceFullPath);
        var transformScripts = ResolveScripts(transformModel);
        var packages = BindTransformScripts(transformModel, transformScripts);
        var merge = new BindingModelMerge();
        merge.AddAll(packages);
        var bindingModel = merge.Model;

        Meta.Integration.TypedWorkspaceModelMapper.Create(bindingModel, TransformBindingModels.LoadContract(), new MetaTransformBindingWorkspaceBinding(), bindingWorkspaceFullPath, "xml");

        var objectIssues = packages
            .SelectMany(package => package.Bound.Issues.Select(issue =>
                CreateObjectIssue(
                    package.TransformScript,
                    "Binding",
                    issue.Code,
                    issue.Message)))
            .ToArray();
        var issueCount = objectIssues.Length;
        var errorCount = issueCount;

        return new BindToWorkspaceResult(
            bindingModel,
            bindingWorkspaceFullPath,
            packages.Count,
            bindingModel.TransformBindingList.Count,
            bindingModel.RowsetList.Count(item =>
                string.Equals(item.DerivationKind, "Source", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(item.SqlIdentifier)),
            bindingModel.TransformBindingTargetList.Count,
            issueCount,
            errorCount,
            ObjectIssues: objectIssues);
    }

    private static TransformScript[] ResolveScripts(MetaTransformScriptModel model)
    {
        var scripts = model.TransformScriptList.ToArray();
        if (scripts.Length == 0)
        {
            throw new InvalidOperationException("MetaTransformScript workspace does not contain any TransformScript rows.");
        }

        return scripts;
    }

    private static TransformBindingTargetResolution? CreateTargetFromTransformScript(
        MetaTransformScriptModel transformModel,
        TransformScriptNavigator navigator,
        TransformScript transformScript)
    {
        var scriptObjectView = transformModel.ScriptObjectViewList.SingleOrDefault(item =>
            string.Equals(item.TransformScript.Id, transformScript.Id, StringComparison.Ordinal));
        var scriptObjectTvf = transformModel.ScriptObjectTVFList.SingleOrDefault(item =>
            string.Equals(item.TransformScript.Id, transformScript.Id, StringComparison.Ordinal));
        var scriptObjectScalarFunction = transformModel.ScriptObjectScalarFunctionList.SingleOrDefault(item =>
            string.Equals(item.TransformScript.Id, transformScript.Id, StringComparison.Ordinal));
        var scriptObjectStoredProcedure = transformModel.ScriptObjectStoredProcedureList.SingleOrDefault(item =>
            string.Equals(item.TransformScript.Id, transformScript.Id, StringComparison.Ordinal));

        var objectTypeCount =
            (scriptObjectView is null ? 0 : 1) +
            (scriptObjectTvf is null ? 0 : 1) +
            (scriptObjectScalarFunction is null ? 0 : 1) +
            (scriptObjectStoredProcedure is null ? 0 : 1);
        if (objectTypeCount > 1)
        {
            throw new TransformBindingValidationException(
                "TransformScriptObjectTypeAmbiguous",
                $"Transform script '{transformScript.Name}' has more than one script object row. Exactly one script object type is allowed.");
        }

        var isInlineTableValuedFunction = scriptObjectTvf is not null;
        var isScalarFunction = scriptObjectScalarFunction is not null;
        var isStoredProcedure = scriptObjectStoredProcedure is not null;
        var trimmed = scriptObjectView?.TargetSqlIdentifier?.Trim()
            ?? navigator.TryGetMutationTargetSqlIdentifier(transformScript)?.Trim()
            ?? string.Empty;

        if (isInlineTableValuedFunction)
        {
            if (!string.IsNullOrWhiteSpace(trimmed))
            {
                throw new TransformBindingValidationException(
                    "InlineTvfTargetNotAllowed",
                    $"Transform script '{transformScript.Name}' is an inline TVF and must not define TargetSqlIdentifier.");
            }

            return null;
        }

        if (isScalarFunction)
        {
            if (!string.IsNullOrWhiteSpace(trimmed))
            {
                throw new TransformBindingValidationException(
                    "ScalarFunctionTargetNotAllowed",
                    $"Transform script '{transformScript.Name}' is a scalar function and must not define TargetSqlIdentifier.");
            }

            return null;
        }

        if (isStoredProcedure)
        {
            if (!string.IsNullOrWhiteSpace(trimmed))
            {
                throw new TransformBindingValidationException(
                    "StoredProcedureTargetNotAllowed",
                    $"Transform script '{transformScript.Name}' is a stored procedure and must declare target effects through StoredProcedureContractOperation rows instead of TargetSqlIdentifier.");
            }

            return null;
        }

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            var statementKind = navigator.GetTransformScriptStatementKind(transformScript);
            if (statementKind is TransformScriptStatementKind.Select)
            {
                return null;
            }

            throw new TransformBindingValidationException(
                "TransformScriptTargetSqlIdentifierMissing",
                $"Transform script '{transformScript.Name}' is missing TargetSqlIdentifier.");
        }

        if (!TransformScriptSqlIdentifier.TryParseParts(trimmed, out var parts))
        {
            throw new InvalidOperationException(
                $"Transform script '{transformScript.Name}' target '{scriptObjectView?.TargetSqlIdentifier}' is not a valid multipart identifier.");
        }

        if (parts.Count is < 1 or > 3)
        {
            throw new InvalidOperationException(
                $"Transform script '{transformScript.Name}' target '{scriptObjectView?.TargetSqlIdentifier}' uses {parts.Count} identifier parts; binding supports table, schema.table, or database.schema.table targets only.");
        }

        return new TransformBindingTargetResolution(trimmed, null);
    }

    private static List<ScriptBindingPackage> BindTransformScripts(
        MetaTransformScriptModel transformModel,
        IReadOnlyList<TransformScript> transformScripts,
        MetaSchemaModel? sourceSchema = null)
    {
        var context = sourceSchema is null
            ? new TransformBindingContext(transformModel)
            : new TransformBindingContext(transformModel, sourceSchema);
        var packages = new List<ScriptBindingPackage>(transformScripts.Count);

        foreach (var transformScript in transformScripts)
        {
            var target = CreateTargetFromTransformScript(transformModel, context.Navigator, transformScript);
            var bound = context.Bind(transformScript);
            packages.Add(new ScriptBindingPackage(transformScript, bound, target));
        }

        return packages;
    }

    private static List<ScriptBindingPackage> BindTransformScripts(
        MetaTransformScriptModel transformModel,
        IReadOnlyList<TransformScript> transformScripts,
        MetaSchemaTableResolver sourceResolver,
        MetaSchemaTableResolver targetResolver,
        string executeSystemName,
        string executeSystemDefaultSchemaName,
        MetaDataTypeModel dataTypes,
        Action<TransformBindingProgress>? progress)
    {
        progress?.Invoke(new(TransformBindingStage.Binding, 0, transformScripts.Count));
        var context = new TransformBindingContext(
            transformModel,
            sourceResolver,
            targetResolver,
            executeSystemName,
            executeSystemDefaultSchemaName, dataTypes);
        var packages = new List<ScriptBindingPackage>(transformScripts.Count);

        foreach (var transformScript in transformScripts)
        {
            var target = CreateTargetFromTransformScript(transformModel, context.Navigator, transformScript);
            var bound = context.Bind(transformScript);
            packages.Add(new ScriptBindingPackage(transformScript, bound, target));
            progress?.Invoke(new(TransformBindingStage.Binding, packages.Count, transformScripts.Count));
        }

        return packages;
    }

    private static List<ScriptBindingPackage> BindTransformScripts(
        MetaTransformScriptModel transformModel,
        IReadOnlyList<TransformScript> transformScripts,
        MetaSchemaTableResolver sourceResolver,
        MetaSchemaTableResolver targetResolver,
        string executeSystemName,
        string executeSystemDefaultSchemaName,
        MetaDataTypeModel dataTypes,
        IReadOnlyDictionary<string, TransformAssessmentRecorder> recorders,
        Action<TransformBindingProgress>? progress)
    {
        progress?.Invoke(new(TransformBindingStage.Binding, 0, transformScripts.Count));
        var context = new TransformBindingContext(
            transformModel,
            sourceResolver,
            targetResolver,
            executeSystemName,
            executeSystemDefaultSchemaName, dataTypes);
        var packages = new List<ScriptBindingPackage>(transformScripts.Count);

        var completed = 0;
        foreach (var transformScript in transformScripts)
        {
            try
            {
                var target = CreateTargetFromTransformScript(transformModel, context.Navigator, transformScript);
                var bound = context.Bind(transformScript);

                if (bound.HasErrors)
                {
                    foreach (var issue in bound.Issues)
                        recorders[transformScript.Id].BindingBlocked(issue.Code, issue.Message, issue.MetaTransformScriptEntityId);
                }
                else
                {
                    packages.Add(new ScriptBindingPackage(transformScript, bound, target));
                }
            }
            catch (TransformBindingValidationException ex)
            {
                recorders[transformScript.Id].BindingBlocked(ex.Code, ex.Message, null);
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
            {
                recorders[transformScript.Id].BindingBlocked(ex.GetType().Name, ex.Message, null);
            }
            completed++;
            progress?.Invoke(new(TransformBindingStage.Binding, completed, transformScripts.Count, completed - packages.Count));
        }

        return packages;
    }

    private static void EnsureBindingSucceeded(IReadOnlyList<ScriptBindingPackage> packages)
    {
        foreach (var package in packages)
        {
            if (!package.Bound.HasErrors)
            {
                continue;
            }

            var firstError = package.Bound.Issues.FirstOrDefault();
            var errorMessage = firstError is null
                ? $"Transform script '{package.TransformScript.Name}' produced one or more binding errors."
                : $"Transform script '{package.TransformScript.Name}' failed binding with {firstError.Code}: {firstError.Message}";

            throw new TransformBindingValidationException("BindingFailed", errorMessage);
        }
    }

    private sealed class BindingModelMerge
    {
        private readonly Dictionary<string, HashSet<string>> idsByEntity = new(StringComparer.Ordinal);

        public MetaTransformBindingModel Model { get; } = MetaTransformBindingModel.CreateEmpty();

        public void AddAll(IReadOnlyList<ScriptBindingPackage> packages)
        {
            foreach (var package in packages)
                Add(package.CreateModel(), package.TransformScript.Name);
        }

        public void Add(MetaTransformBindingModel source, string transformScriptName)
        {
            Merge(nameof(TransformBinding), static m => m.TransformBindingList, static row => row.Id);
            Merge(nameof(TransformBindingTarget), static m => m.TransformBindingTargetList, static row => row.Id);
            Merge(nameof(Rowset), static m => m.RowsetList, static row => row.Id);
            Merge(nameof(SourceTarget), static m => m.SourceTargetList, static row => row.Id);
            Merge(nameof(StoredProcedureOperationBinding), static m => m.StoredProcedureOperationBindingList, static row => row.Id);
            Merge(nameof(Column), static m => m.ColumnList, static row => row.Id);
            Merge(nameof(ColumnReference), static m => m.ColumnReferenceList, static row => row.Id);
            Merge(nameof(TableSource), static m => m.TableSourceList, static row => row.Id);
            Merge(nameof(OutputRowset), static m => m.OutputRowsetList, static row => row.Id);
            Merge(nameof(Validation), static m => m.ValidationList, static row => row.Id);
            Merge(nameof(ValidationSourceRowsetLink), static m => m.ValidationSourceRowsetLinkList, static row => row.Id);
            Merge(nameof(ValidationStoredProcedureOperationLink), static m => m.ValidationStoredProcedureOperationLinkList, static row => row.Id);
            Merge(nameof(ValidationTargetRowsetLink), static m => m.ValidationTargetRowsetLinkList, static row => row.Id);
            Merge(nameof(ValidationSourceColumnLink), static m => m.ValidationSourceColumnLinkList, static row => row.Id);
            Merge(nameof(ValidationTargetColumnLink), static m => m.ValidationTargetColumnLinkList, static row => row.Id);
            Merge(nameof(ValidationTargetColumnTypeExact), static m => m.ValidationTargetColumnTypeExactList, static row => row.Id);
            Merge(nameof(ValidationTargetIgnoredColumn), static m => m.ValidationTargetIgnoredColumnList, static row => row.Id);
            Merge(nameof(TargetColumnReference), static m => m.TargetColumnReferenceList, static row => row.Id);
            Merge(nameof(Write), static m => m.WriteList, static row => row.Id);
            Merge(nameof(WriteValue), static m => m.WriteValueList, static row => row.Id);
            Merge(nameof(WriteValueScalarExpression), static m => m.WriteValueScalarExpressionList, static row => row.Id);
            Merge(nameof(InsertQueryWrite), static m => m.InsertQueryWriteList, static row => row.Id);
            Merge(nameof(InsertValuesWrite), static m => m.InsertValuesWriteList, static row => row.Id);
            Merge(nameof(UpdateWrite), static m => m.UpdateWriteList, static row => row.Id);
            Merge(nameof(MergeInsertWrite), static m => m.MergeInsertWriteList, static row => row.Id);
            Merge(nameof(MergeUpdateWrite), static m => m.MergeUpdateWriteList, static row => row.Id);
            Merge(nameof(Delete), static m => m.DeleteList, static row => row.Id);
            Merge(nameof(MergeDelete), static m => m.MergeDeleteList, static row => row.Id);
            Merge(nameof(Truncate), static m => m.TruncateList, static row => row.Id);

            void Merge<T>(string entity, Func<MetaTransformBindingModel, List<T>> rows, Func<T, string> idOf)
            {
                var incoming = rows(source);
                if (incoming.Count == 0) return;

                if (!idsByEntity.TryGetValue(entity, out var seen))
                {
                    seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    idsByEntity.Add(entity, seen);
                }

                var destination = rows(Model);
                foreach (var item in incoming)
                {
                    var id = idOf(item);
                    if (!seen.Add(id))
                        throw new InvalidOperationException(
                            $"Binding merge produced duplicate {entity} Id '{id}' while processing transform script '{transformScriptName}'.");
                    destination.Add(item);
                }
            }
        }
    }

    private static IReadOnlyList<SchemaWorkspaceInput> LoadSourceSchemaWorkspaces(IEnumerable<string> sourceSchemaWorkspacePaths)
    {
        var loaded = new List<SchemaWorkspaceInput>();
        var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var sourceSchemaWorkspacePath in sourceSchemaWorkspacePaths)
        {
            if (string.IsNullOrWhiteSpace(sourceSchemaWorkspacePath))
            {
                continue;
            }

            var fullPath = Path.GetFullPath(sourceSchemaWorkspacePath);
            if (!seenPaths.Add(fullPath))
            {
                continue;
            }

            loaded.Add(LoadSchemaWorkspace(fullPath, "source"));
        }

        if (loaded.Count == 0)
        {
            throw new TransformBindingValidationException(
                "SourceSchemaWorkspaceMissing",
                "Bind requires at least one --source-schema workspace.");
        }

        var duplicateSystemNames = loaded
            .GroupBy(item => item.SystemName, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .OrderBy(static item => item, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (duplicateSystemNames.Length > 0)
        {
            throw new TransformBindingValidationException(
                "SourceSchemaSystemNameDuplicate",
                $"Source schema workspaces must expose unique System.Name values. Duplicates: {string.Join(", ", duplicateSystemNames)}.");
        }

        return loaded;
    }

    private static SchemaWorkspaceInput LoadSchemaWorkspace(string workspaceFullPath, string role)
    {
        var state = TypedWorkspaceModelMapper.LoadStateAsync(workspaceFullPath).GetAwaiter().GetResult();
        var model = new MetaSchemaWorkspaceBinding().Read(state);
        if (model.SystemList.Count != 1)
        {
            throw new TransformBindingValidationException(
                "SchemaWorkspaceSystemCardinalityInvalid",
                $"The {role} schema workspace '{workspaceFullPath}' contains {model.SystemList.Count} system rows; exactly one is required.");
        }

        var systemName = model.SystemList[0].Name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(systemName))
        {
            throw new TransformBindingValidationException(
                "SchemaWorkspaceSystemNameMissing",
                $"The {role} schema workspace '{workspaceFullPath}' has a system row with blank Name.");
        }

        return new SchemaWorkspaceInput(workspaceFullPath, model, systemName, BindingInputSnapshot.Fingerprint(state));
    }

    private static (IReadOnlyList<SourceIdentifierUsage> Identifiers, int ViewCount) ReadSources(
        MetaTransformScriptModel transformModel,
        IReadOnlyList<TransformScript> transformScripts,
        Action<TransformBindingProgress>? progress)
    {
        progress?.Invoke(new(TransformBindingStage.ReadingSources, 0, transformScripts.Count));
        var context = new TransformBindingContext(transformModel);
        var usages = new List<SourceIdentifierUsage>();
        var completed = 0;

        foreach (var transformScript in transformScripts)
        {
            var bound = context.Bind(transformScript);
            foreach (var sourceRowset in bound.Rowsets.Where(item =>
                         string.Equals(item.DerivationKind, "Source", StringComparison.OrdinalIgnoreCase) &&
                         !string.IsNullOrWhiteSpace(item.SqlIdentifier)))
            {
                if (!SourceSqlIdentifierExpansion.TryGetPartCount(sourceRowset.SqlIdentifier!, out var partCount))
                {
                    continue;
                }

                usages.Add(new SourceIdentifierUsage(transformScript.Name, sourceRowset.SqlIdentifier!, partCount));
            }
            completed++;
            progress?.Invoke(new(TransformBindingStage.ReadingSources, completed, transformScripts.Count));
        }

        // A CREATE VIEW without a destination has a declared name but no ScriptObjectView row.
        // The navigator distinguishes those names from functions and procedures.
        var views = transformModel.TransformScriptObjectIdentifierLinkList
            .Where(link => context.Navigator.GetTransformScriptObjectKind(link.TransformScript) == "View")
            .Select(link => link.TransformScript.Id)
            .Union(transformModel.ScriptObjectViewList.Select(view => view.TransformScript.Id), StringComparer.Ordinal);
        return (usages, views.Count());
    }

    private static MetaSchemaModel BuildCombinedSourceSchemaModel(IReadOnlyList<SchemaWorkspaceInput> sourceSchemas)
    {
        var combined = MetaSchemaModel.CreateEmpty();

        for (var index = 0; index < sourceSchemas.Count; index++)
        {
            var source = sourceSchemas[index];
            var idPrefix = $"source:{source.SystemName}:";

            var systemIdMap = source.Model.SystemList
                .ToDictionary(
                    item => item.Id,
                    item => $"{idPrefix}system:{item.Id}",
                    StringComparer.Ordinal);
            var schemaIdMap = source.Model.SchemaList
                .ToDictionary(
                    item => item.Id,
                    item => $"{idPrefix}schema:{item.Id}",
                    StringComparer.Ordinal);
            var schemaObjectIdMap = source.Model.SchemaObjectList
                .ToDictionary(
                    item => item.Id,
                    item => BindingSourceIdentity.SchemaObject(source.SystemName, item.Id),
                    StringComparer.Ordinal);
            var tableIdMap = source.Model.TableList
                .ToDictionary(
                    item => item.Id,
                    item => $"{idPrefix}table:{item.Id}",
                    StringComparer.Ordinal);
            var viewIdMap = source.Model.ViewList
                .ToDictionary(
                    item => item.Id,
                    item => $"{idPrefix}view:{item.Id}",
                    StringComparer.Ordinal);
            var fieldIdMap = source.Model.FieldList
                .ToDictionary(
                    item => item.Id,
                    item => BindingSourceIdentity.Field(source.SystemName, item.Id),
                    StringComparer.Ordinal);
            var systemsByOriginalId = new Dictionary<string, MetaSchema.System>(StringComparer.Ordinal);
            var schemasByOriginalId = new Dictionary<string, Schema>(StringComparer.Ordinal);
            var schemaObjectsByOriginalId = new Dictionary<string, SchemaObject>(StringComparer.Ordinal);
            var fieldsByOriginalId = new Dictionary<string, Field>(StringComparer.Ordinal);

            foreach (var system in source.Model.SystemList)
            {
                var combinedSystem = new MetaSchema.System
                {
                    Id = systemIdMap[system.Id],
                    Name = system.Name,
                    Description = system.Description
                };
                combined.SystemList.Add(combinedSystem);
                systemsByOriginalId.Add(system.Id, combinedSystem);
            }

            foreach (var schema in source.Model.SchemaList)
            {
                var combinedSchema = new Schema
                {
                    Id = schemaIdMap[schema.Id],
                    System = systemsByOriginalId[schema.System.Id],
                    Name = schema.Name
                };
                combined.SchemaList.Add(combinedSchema);
                schemasByOriginalId.Add(schema.Id, combinedSchema);
            }

            foreach (var schemaObject in source.Model.SchemaObjectList)
            {
                var combinedSchemaObject = new SchemaObject
                {
                    Id = schemaObjectIdMap[schemaObject.Id],
                    Schema = schemasByOriginalId[schemaObject.Schema.Id],
                    Name = schemaObject.Name
                };
                combined.SchemaObjectList.Add(combinedSchemaObject);
                schemaObjectsByOriginalId.Add(schemaObject.Id, combinedSchemaObject);
            }

            foreach (var scalar in source.Model.ScalarFunctionList)
            {
                combined.ScalarFunctionList.Add(new ScalarFunction
                {
                    Id = $"{idPrefix}scalar-function:{scalar.Id}",
                    SchemaObject = schemaObjectsByOriginalId[scalar.SchemaObject.Id],
                    ReturnMetaDataTypeId = scalar.ReturnMetaDataTypeId,
                    ReturnLength = scalar.ReturnLength, ReturnPrecision = scalar.ReturnPrecision, ReturnScale = scalar.ReturnScale
                });
            }
            foreach (var function in source.Model.TableValuedFunctionList)
            {
                combined.TableValuedFunctionList.Add(new TableValuedFunction
                {
                    Id = $"{idPrefix}table-valued-function:{function.Id}",
                    SchemaObject = schemaObjectsByOriginalId[function.SchemaObject.Id]
                });
            }
            foreach (var table in source.Model.TableList)
            {
                combined.TableList.Add(new Table
                {
                    Id = tableIdMap[table.Id],
                    SchemaObject = schemaObjectsByOriginalId[table.SchemaObject.Id]
                });
            }

            foreach (var view in source.Model.ViewList)
            {
                combined.ViewList.Add(new View
                {
                    Id = viewIdMap[view.Id],
                    SchemaObject = schemaObjectsByOriginalId[view.SchemaObject.Id]
                });
            }

            foreach (var field in source.Model.FieldList)
            {
                var combinedField = new Field
                {
                    Id = fieldIdMap[field.Id],
                    SchemaObject = schemaObjectsByOriginalId[field.SchemaObject.Id],
                    Name = field.Name,
                    Ordinal = field.Ordinal,
                    MetaDataTypeId = field.MetaDataTypeId,
                    IsNullable = field.IsNullable,
                    IsIdentity = field.IsIdentity,
                    IdentitySeed = field.IdentitySeed,
                    IdentityIncrement = field.IdentityIncrement
                };
                combined.FieldList.Add(combinedField);
                fieldsByOriginalId.Add(field.Id, combinedField);
            }

            foreach (var detail in source.Model.FieldDataTypeDetailList)
            {
                if (!fieldsByOriginalId.TryGetValue(detail.Field.Id, out var mappedField))
                {
                    continue;
                }

                combined.FieldDataTypeDetailList.Add(new FieldDataTypeDetail
                {
                    Id = $"{idPrefix}field-detail:{detail.Id}",
                    Field = mappedField,
                    Name = detail.Name,
                    Value = detail.Value
                });
            }
        }

        return combined;
    }

    private static BindWorkspaceObjectIssue CreateObjectIssue(
        TransformScript transformScript,
        string stage,
        string code,
        string message)
    {
        return new BindWorkspaceObjectIssue(
            transformScript.Id,
            transformScript.Name,
            stage,
            code,
            message);
    }

    private sealed record ScriptBindingPackage(
        TransformScript TransformScript,
        TransformBindingResult Bound,
        TransformBindingTargetResolution? Target)
    {
        public MetaTransformBindingModel CreateModel() =>
            TransformBindingModelBuilder.Create(Bound, Target is null ? [] : [Target]);
    }

    private sealed record SchemaWorkspaceInput(
        string WorkspacePath,
        MetaSchemaModel Model,
        string SystemName,
        string Fingerprint);

    private sealed record SourceIdentifierUsage(
        string TransformScriptName,
        string SqlIdentifier,
        int PartCount);
}

public sealed record BindToWorkspaceResult(
    MetaTransformBindingModel Model,
    string WorkspacePath,
    int TransformScriptCount,
    int TransformBindingCount,
    int SourceCount,
    int TargetCount,
    int IssueCount,
    int ErrorCount,
    int SourceRowsetValidationCount = 0,
    int TargetRowsetValidationCount = 0,
    int SourceColumnValidationCount = 0,
    int TargetColumnValidationCount = 0,
    IReadOnlyList<BindWorkspaceObjectIssue>? ObjectIssues = null)
{
    public TransformBindingSummary Summary { get; init; }
    public int SkippedTransformScriptCount => ObjectIssues?.Select(issue => issue.TransformScriptId).Distinct(StringComparer.Ordinal).Count() ?? 0;
}

public readonly record struct TransformBindingSummary(
    int Transforms, int SourceBound, int Views, int MappedViews, int ValidatedViews, int Accepted);

public sealed record BindWorkspaceObjectIssue(
    string TransformScriptId,
    string TransformScriptName,
    string Stage,
    string Code,
    string Message);
