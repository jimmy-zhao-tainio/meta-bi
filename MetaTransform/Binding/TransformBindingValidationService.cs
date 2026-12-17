using MetaSchema;
using MetaTransformBinding;

namespace MetaTransform.Binding;

// Validate a fresh binding model. Partial runs keep each script's model separate until it passes.
internal sealed class TransformBindingValidationService(
    MetaTransformBindingModel model,
    MetaSchemaTableResolver sourceResolver,
    MetaSchemaTableResolver targetResolver,
    SqlServerSchemaTypeValidator typeValidator,
    TransformBindingValidationOptions options,
    TransformAssessmentRecorder? assessment = null)
{
    private readonly Dictionary<string, Rowset> rowsetsById = model.RowsetList.ToDictionary(item => item.Id, StringComparer.Ordinal);
    private readonly Dictionary<string, Column> columnsById = model.ColumnList.ToDictionary(item => item.Id, StringComparer.Ordinal);
    private readonly Dictionary<string, Column[]> columnsByRowsetId = model.ColumnList
        .GroupBy(item => item.Rowset.Id, StringComparer.Ordinal)
        .ToDictionary(group => group.Key, group => group
            .OrderBy(item => ParseOrdinal(item.Ordinal))
            .ThenBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray(), StringComparer.Ordinal);

    internal void Validate(IReadOnlyList<TransformBindingResult> boundResults, Action<TransformBindingProgress>? progress = null)
    {
        var total = model.TransformBindingList.Count;
        progress?.Invoke(new(TransformBindingStage.Validation, 0, total));
        var resultsByScript = boundResults.ToDictionary(result => result.TransformScriptId, StringComparer.Ordinal);
        var completed = 0;
        foreach (var binding in model.TransformBindingList)
        {
            if (!resultsByScript.TryGetValue(binding.MetaTransformScriptTransformScriptId, out var bound))
                throw new TransformBindingValidationException("ExpressionEvidenceMissing",
                    $"Transform '{binding.TransformScriptName}' requires expression evidence derived from its TransformScript.");

            ValidateBinding(binding, bound);
            completed++;
            progress?.Invoke(new(TransformBindingStage.Validation, completed, total));
        }
    }

    private void ValidateBinding(TransformBinding binding, TransformBindingResult bound)
    {
        var validation = new Validation { Id = $"{binding.Id}:validation", TransformBinding = binding };
        model.ValidationList.Add(validation);
        AddStoredProcedureOperationValidation(validation);

        foreach (var sourceRowset in model.RowsetList.Where(item =>
                     item.TransformBinding == binding &&
                     string.Equals(item.DerivationKind, "Source", StringComparison.OrdinalIgnoreCase) &&
                     !string.IsNullOrWhiteSpace(item.SqlIdentifier)))
        {
            AddSourceValidation(validation, sourceRowset);
        }

        var finalRowset = model.OutputRowsetList.SingleOrDefault(item => item.TransformBinding == binding)?.Rowset;
        var outputColumns = bound.TopLevelRowset?.Columns.ToDictionary(item => item.Id, StringComparer.Ordinal);
        foreach (var target in model.TransformBindingTargetList.Where(item => item.TransformBinding == binding))
        {
            try
            {
                AddTargetValidation(validation, target, finalRowset, bound, outputColumns);
            }
            catch (TransformBindingValidationException failure) when (assessment is not null)
            {
                assessment.ValidationBlocked(failure, new(target.Id));
            }
        }
    }

    private void AddStoredProcedureOperationValidation(Validation validation)
    {
        var operationBindings = model.StoredProcedureOperationBindingList
            .Where(item => item.TransformBinding == validation.TransformBinding)
            .OrderBy(static item => item.Id, StringComparer.Ordinal)
            .ToArray();

        foreach (var operationBinding in operationBindings)
        {
            var rowset = operationBinding.Rowset;
            var isSource = string.Equals(rowset.DerivationKind, "Source", StringComparison.OrdinalIgnoreCase);
            var isTarget = string.Equals(rowset.DerivationKind, "Target", StringComparison.OrdinalIgnoreCase);
            if (!isSource && !isTarget)
            {
                throw new TransformBindingValidationException(
                    "StoredProcedureOperationBindingKindInvalid",
                    $"Stored procedure operation binding '{operationBinding.Id}' points to rowset '{rowset.Id}' with unsupported derivation kind '{rowset.DerivationKind}'.");
            }

            var resolution = isSource
                ? ResolveSourceSchemaIdentifier(rowset.SqlIdentifier)
                : targetResolver.ResolveSqlIdentifier(rowset.SqlIdentifier);
            if (!resolution.IsResolved)
            {
                ThrowResolutionFailure(isSource, rowset.SqlIdentifier, resolution);
            }

            if (isTarget && !EnsureWritableTargetContract(rowset.SqlIdentifier, resolution.Table!, operationBinding.Id))
                continue;

            model.ValidationStoredProcedureOperationLinkList.Add(new ValidationStoredProcedureOperationLink
            {
                Id = $"{validation.Id}:stored-procedure-operation:{model.ValidationStoredProcedureOperationLinkList.Count + 1}",
                Validation = validation,
                StoredProcedureOperationBinding = operationBinding,
                MetaSchemaTableId = resolution.Table!.TableId,
                ResolvedSqlIdentifier = resolution.Table.CanonicalSqlIdentifier
            });
        }
    }

    private void AddSourceValidation(Validation validation, Rowset sourceRowset)
    {
        var sqlIdentifier = sourceRowset.SqlIdentifier;
        var resolution = ResolveSourceSchemaIdentifier(sqlIdentifier);
        if (!resolution.IsResolved)
        {
            ThrowResolutionFailure(isSource: true, sqlIdentifier, resolution);
        }

        var sourceRowsetLinkId = $"{validation.Id}:source:{model.ValidationSourceRowsetLinkList.Count + 1}";
        var sourceRowsetLink = new ValidationSourceRowsetLink
        {
            Id = sourceRowsetLinkId,
            Validation = validation,
            Rowset = sourceRowset,
            MetaSchemaTableId = resolution.Table!.TableId,
            ResolvedSqlIdentifier = resolution.Table.CanonicalSqlIdentifier
        };
        model.ValidationSourceRowsetLinkList.Add(sourceRowsetLink);

        var actualColumns = columnsByRowsetId.GetValueOrDefault(sourceRowset.Id) ?? [];
        if (actualColumns.Length == 0)
        {
            return;
        }

        var expectedFieldsByName = resolution.Table.Fields
            .ToDictionary(item => item.FieldName, StringComparer.OrdinalIgnoreCase);

        foreach (var actualColumn in actualColumns)
        {
            if (!expectedFieldsByName.TryGetValue(actualColumn.Name, out var matchedField))
            {
                throw new TransformBindingValidationException(
                    "SourceRowsetColumnMissingInSchema",
                    $"Source rowset '{sqlIdentifier}' uses column '{actualColumn.Name}', but that column was not found in the sanctioned schema table '{resolution.Table.CanonicalSqlIdentifier}'.");
            }

            var sourceMetaDataTypeId = EnsureMetaDataTypeKnown(
                matchedField.MetaDataTypeId,
                "SourceSchemaFieldMetaDataTypeMissing",
                "SourceSchemaFieldMetaDataTypeNotSanctioned",
                $"Source schema field '{resolution.Table.CanonicalSqlIdentifier}.{matchedField.FieldName}'");

            model.ValidationSourceColumnLinkList.Add(new ValidationSourceColumnLink
            {
                Id = $"{sourceRowsetLinkId}:column:{model.ValidationSourceColumnLinkList.Count + 1}",
                ValidationSourceRowsetLink = sourceRowsetLink,
                Column = actualColumn,
                MetaSchemaFieldId = matchedField.FieldId
            });


        }
    }

    private void AddTargetValidation(
        Validation validation,
        TransformBindingTarget target,
        Rowset? finalRowset,
        TransformBindingResult bound,
        IReadOnlyDictionary<string, RuntimeColumn>? runtimeOutputColumns)
    {
        var targetSqlIdentifier = target.SqlIdentifier;
        var resolution = targetResolver.ResolveSqlIdentifier(targetSqlIdentifier);
        if (!resolution.IsResolved)
        {
            ThrowResolutionFailure(isSource: false, targetSqlIdentifier, resolution);
        }

        if (!EnsureWritableTargetContract(targetSqlIdentifier, resolution.Table!, target.Id)) return;

        var matchingMutationEffects = bound.MutationEffects
            .Where(item => string.Equals(item.TargetSqlIdentifier, targetSqlIdentifier, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        AddTargetColumnReferences(target, resolution.Table!, matchingMutationEffects, bound.ColumnReferences);

        if (matchingMutationEffects.Length > 0)
        {
            foreach (var mutationEffect in matchingMutationEffects)
            {
                switch (mutationEffect)
                {
                    case RuntimeWriteEffect writeEffect:
                    {
                        var writeValidation = AddStrictTargetValidation(validation, target, resolution.Table!, writeEffect);
                        if (assessment is not null && writeValidation.ColumnLinks.Count != writeEffect.Values.Count)
                            break; // Partial assessment withheld links for rejected values.
                        AddWriteFacts(writeEffect, writeValidation);
                        break;
                    }

                    case RuntimeDeleteEffect deleteEffect:
                    {
                        var deleteTargetRowsetLink = AddMutationTargetValidation(
                            validation, target, resolution.Table!, deleteEffect);
                        model.DeleteList.Add(new Delete
                        {
                            Id = $"{deleteTargetRowsetLink.Id}:delete",
                            ValidationTargetRowsetLink = deleteTargetRowsetLink,
                            MetaTransformScriptDeleteStatementId = deleteEffect.MetaTransformScriptDeleteStatementId
                        });
                        break;
                    }

                    case RuntimeMergeDeleteEffect mergeDeleteEffect:
                    {
                        var mergeDeleteTargetRowsetLink = AddMutationTargetValidation(
                            validation, target, resolution.Table!, mergeDeleteEffect);
                        model.MergeDeleteList.Add(new MergeDelete
                        {
                            Id = $"{mergeDeleteTargetRowsetLink.Id}:merge-delete",
                            ValidationTargetRowsetLink = mergeDeleteTargetRowsetLink,
                            MetaTransformScriptMergeDeleteActionId = mergeDeleteEffect.MetaTransformScriptMergeDeleteActionId
                        });
                        break;
                    }

                    case RuntimeTruncateEffect truncateEffect:
                    {
                        var truncateTargetRowsetLink = AddMutationTargetValidation(
                            validation, target, resolution.Table!, truncateEffect);
                        model.TruncateList.Add(new Truncate
                        {
                            Id = $"{truncateTargetRowsetLink.Id}:truncate",
                            ValidationTargetRowsetLink = truncateTargetRowsetLink,
                            MetaTransformScriptTruncateStatementId = truncateEffect.MetaTransformScriptTruncateStatementId
                        });
                        break;
                    }

                    default:
                        throw new TransformBindingValidationException(
                            "MutationEffectUnsupported",
                            $"Transform binding target '{targetSqlIdentifier}' received an unsupported mutation effect '{mutationEffect.GetType().Name}'.");
                }
            }

            return;
        }

        if (finalRowset is null)
        {
            throw new TransformBindingValidationException(
                "FinalOutputRowsetMissing",
                $"Transform binding declares target '{targetSqlIdentifier}', but binding did not produce a final output rowset.");
        }

        var actualColumns = columnsByRowsetId.GetValueOrDefault(finalRowset.Id) ?? [];
        var allNonIdentityExpectedColumns = resolution.Table!.Fields
            .Where(item => !item.IsIdentity)
            .OrderBy(item => item.Ordinal)
            .ToArray();
        var expectedColumnsByName = allNonIdentityExpectedColumns
            .ToDictionary(item => item.FieldName, StringComparer.OrdinalIgnoreCase);
        var ignoredTargetFields = ResolveIgnoredTargetFields(resolution.Table, expectedColumnsByName);
        var ignoredTargetFieldIds = ignoredTargetFields
            .Select(item => item.FieldId)
            .ToHashSet(StringComparer.Ordinal);
        var writeCandidateColumns = allNonIdentityExpectedColumns
            .Where(item => !ignoredTargetFieldIds.Contains(item.FieldId))
            .ToArray();
        var actualWriteColumns = actualColumns
            .Where(item => !IsAnonymousSyntheticOutputColumn(item, expectedColumnsByName))
            .Where(item => !IsDuplicateOutputColumnName(item, actualColumns))
            .ToArray();

        var targetRowsetLinkId = $"{validation.Id}:target:{model.ValidationTargetRowsetLinkList.Count + 1}";
        var targetRowsetLink = new ValidationTargetRowsetLink
        {
            Id = targetRowsetLinkId,
            Validation = validation,
            TransformBindingTarget = target,
            Rowset = finalRowset,
            MetaSchemaTableId = resolution.Table.TableId,
            ResolvedSqlIdentifier = resolution.Table.CanonicalSqlIdentifier
        };
        model.ValidationTargetRowsetLinkList.Add(targetRowsetLink);

        foreach (var ignoredField in ignoredTargetFields.OrderBy(item => item.Ordinal))
        {
            model.ValidationTargetIgnoredColumnList.Add(new ValidationTargetIgnoredColumn
            {
                Id = $"{targetRowsetLinkId}:ignored:{model.ValidationTargetIgnoredColumnList.Count + 1}",
                ValidationTargetRowsetLink = targetRowsetLink,
                MetaSchemaFieldId = ignoredField.FieldId
            });
        }

        if (IsMutationTargetRowset(finalRowset))
        {
            throw new TransformBindingValidationException(
                "StrictMutationTargetEvidenceMissing",
                $"Transform binding target '{targetSqlIdentifier}' is a mutation target. Strict target validation requires a supported mutation effect derived from the transform syntax.");
        }

        if (actualWriteColumns.Length > writeCandidateColumns.Length)
        {
            ExceedsColumnCount(new(finalRowset.Id, resolution.Table.TableId), actualWriteColumns.Length,
                writeCandidateColumns.Length, targetSqlIdentifier);
        }

        var writeCandidateColumnsByName = writeCandidateColumns
            .ToDictionary(item => item.FieldName, StringComparer.OrdinalIgnoreCase);
        var matchedWriteCandidateFieldIds = new HashSet<string>(StringComparer.Ordinal);

        for (var ordinal = 0; ordinal < actualWriteColumns.Length; ordinal++)
        {
            if (!writeCandidateColumnsByName.TryGetValue(actualWriteColumns[ordinal].Name, out var matchedTargetField))
            {
                UnmappedColumn(new(actualWriteColumns[ordinal].Id, resolution.Table.TableId), actualWriteColumns[ordinal].Name, targetSqlIdentifier);
                continue;
            }

            if (!matchedWriteCandidateFieldIds.Add(matchedTargetField.FieldId))
            {
                DuplicateMapping(new(actualWriteColumns[ordinal].Id, resolution.Table.TableId, matchedTargetField.FieldId), matchedTargetField.FieldName);
                continue;
            }

            var targetMetaDataTypeId = EnsureMetaDataTypeKnown(
                matchedTargetField.MetaDataTypeId,
                "TargetSchemaFieldMetaDataTypeMissing",
                "TargetSchemaFieldMetaDataTypeNotSanctioned",
                $"Target schema field '{resolution.Table.CanonicalSqlIdentifier}.{matchedTargetField.FieldName}'");

            var outputColumnName = actualWriteColumns[ordinal].Name;
            var output = runtimeOutputColumns?.GetValueOrDefault(actualWriteColumns[ordinal].Id);
            var sourceCandidate = output?.DataType;
            var site = new AssessmentSite(actualWriteColumns[ordinal].Id, resolution.Table.TableId, matchedTargetField.FieldId,
                output?.MetaTransformScriptScalarExpressionId);
            if (sourceCandidate is not null)
            {
                if (!ValidateTargetColumnTypeConformance(
                    site, sourceCandidate.MetaDataTypeId,
                    sourceCandidate.IsNullable,
                    sourceCandidate.Length,
                    sourceCandidate.Precision,
                    sourceCandidate.Scale,
                    sourceCandidate.DisplayName,
                    targetMetaDataTypeId,
                    matchedTargetField,
                    outputColumnName,
                    targetSqlIdentifier,
                    resolution.Table.CanonicalSqlIdentifier)) continue;

                var targetColumnLink = new ValidationTargetColumnLink
                {
                    Id = $"{targetRowsetLinkId}:column:{model.ValidationTargetColumnLinkList.Count + 1}",
                    ValidationTargetRowsetLink = targetRowsetLink,
                    Column = actualWriteColumns[ordinal],
                    MetaSchemaFieldId = matchedTargetField.FieldId
                };
                model.ValidationTargetColumnLinkList.Add(targetColumnLink);
                AppendTargetColumnTypeAssessment(
                    targetColumnLink,
                    sourceCandidate.MetaDataTypeId,
                    targetMetaDataTypeId);
            }
            else
            {
                UnresolvedWrite(site, targetMetaDataTypeId,
                    $"Output expression '{outputColumnName}' (column ID '{actualWriteColumns[ordinal].Id}') for target field '{resolution.Table.CanonicalSqlIdentifier}.{matchedTargetField.FieldName}' has no proven SQL Server data type. This expression's result typing is not supported; the target contract cannot establish its type.");
            }
        }

        var missingRequiredColumns = writeCandidateColumns
            .Where(IsRequiredWriteColumn)
            .Where(item => !matchedWriteCandidateFieldIds.Contains(item.FieldId))
            .OrderBy(item => item.Ordinal)
            .ToArray();
        foreach (var missing in missingRequiredColumns)
            MissingField(new(finalRowset.Id, resolution.Table.TableId, missing.FieldId), missing.FieldName, targetSqlIdentifier);
    }

    private TargetWriteValidation AddStrictTargetValidation(
        Validation validation,
        TransformBindingTarget target,
        ResolvedSchemaTable targetTable,
        RuntimeWriteEffect writeEffect)
    {
        var writeRowsetColumns = columnsByRowsetId.GetValueOrDefault(writeEffect.ValueRowset.Id);
        if (writeRowsetColumns is null)
        {
            throw new TransformBindingValidationException(
                "TargetWriteRowsetMissing",
                $"Strict target validation for '{target.SqlIdentifier}' refers to missing write rowset '{writeEffect.ValueRowset.Id}'.");
        }

        var actualColumnsById = writeRowsetColumns.ToDictionary(item => item.Id, StringComparer.Ordinal);
        var allNonIdentityTargetFields = targetTable.Fields
            .Where(item => !item.IsIdentity)
            .OrderBy(item => item.Ordinal)
            .ToArray();
        var targetFieldsByName = allNonIdentityTargetFields
            .ToDictionary(item => item.FieldName, StringComparer.OrdinalIgnoreCase);
        var ignoredTargetFields = ResolveIgnoredTargetFields(targetTable, targetFieldsByName);
        var ignoredTargetFieldIds = ignoredTargetFields
            .Select(item => item.FieldId)
            .ToHashSet(StringComparer.Ordinal);
        var writeCandidateFields = allNonIdentityTargetFields
            .Where(item => !ignoredTargetFieldIds.Contains(item.FieldId))
            .ToArray();

        if (!rowsetsById.TryGetValue(writeEffect.ValueRowset.Id, out _))
        {
            throw new TransformBindingValidationException(
                "TargetWriteRowsetMissing",
                $"Strict target validation for '{target.SqlIdentifier}' refers to missing write rowset '{writeEffect.ValueRowset.Id}'.");
        }

        if (!rowsetsById.TryGetValue(writeEffect.TargetRowset.Id, out var targetRowset))
        {
            throw new TransformBindingValidationException(
                "TargetRowsetMissing",
                $"Strict target validation for '{target.SqlIdentifier}' refers to missing target rowset '{writeEffect.TargetRowset.Id}'.");
        }

        var targetRowsetLinkId = $"{validation.Id}:target:{model.ValidationTargetRowsetLinkList.Count + 1}";
        var targetRowsetLink = new ValidationTargetRowsetLink
        {
            Id = targetRowsetLinkId,
            Validation = validation,
            TransformBindingTarget = target,
            Rowset = targetRowset,
            MetaSchemaTableId = targetTable.TableId,
            ResolvedSqlIdentifier = targetTable.CanonicalSqlIdentifier
        };
        model.ValidationTargetRowsetLinkList.Add(targetRowsetLink);

        foreach (var ignoredTargetField in ignoredTargetFields.OrderBy(item => item.Ordinal))
        {
            model.ValidationTargetIgnoredColumnList.Add(new ValidationTargetIgnoredColumn
            {
                Id = $"{targetRowsetLinkId}:ignored:{model.ValidationTargetIgnoredColumnList.Count + 1}",
                ValidationTargetRowsetLink = targetRowsetLink,
                MetaSchemaFieldId = ignoredTargetField.FieldId
            });
        }

        var matchedTargetFieldIds = new HashSet<string>(StringComparer.Ordinal);
        var writeColumnLinks = new List<ValidationTargetColumnLink>();
        var countReported = false;
        foreach (var item in writeEffect.Values.Select((value, ordinal) => (Value: value, Ordinal: ordinal)))
        {
            if (!actualColumnsById.TryGetValue(item.Value.ValueColumn.Id, out var actualColumn))
            {
                throw new TransformBindingValidationException(
                    "TargetWriteColumnMissing",
                    $"Strict target validation for '{target.SqlIdentifier}' refers to missing write column '{item.Value.ValueColumn.Id}'.");
            }

            var site = new AssessmentSite(actualColumn.Id, targetTable.TableId,
                ScriptEntityId: item.Value.MetaTransformScriptScalarExpressionId);
            ResolvedSchemaField? targetField;
            if (!string.IsNullOrWhiteSpace(item.Value.TargetFieldName))
            {
                if (!targetFieldsByName.TryGetValue(item.Value.TargetFieldName, out targetField))
                {
                    UnmappedColumn(site, item.Value.TargetFieldName, target.SqlIdentifier);
                    continue;
                }
            }
            else if (item.Ordinal < writeCandidateFields.Length)
                targetField = writeCandidateFields[item.Ordinal];
            else
            {
                if (!countReported)
                {
                    ExceedsColumnCount(new(writeEffect.ValueRowset.Id, targetTable.TableId), writeEffect.Values.Count,
                        writeCandidateFields.Length, target.SqlIdentifier);
                    countReported = true;
                }
                continue;
            }

            site = site with { FieldId = targetField.FieldId };
            if (!matchedTargetFieldIds.Add(targetField.FieldId))
            {
                DuplicateMapping(site, targetField.FieldName);
                continue;
            }

            var targetMetaDataTypeId = EnsureMetaDataTypeKnown(
                targetField.MetaDataTypeId,
                "TargetSchemaFieldMetaDataTypeMissing",
                "TargetSchemaFieldMetaDataTypeNotSanctioned",
                $"Target schema field '{targetTable.CanonicalSqlIdentifier}.{targetField.FieldName}'");
            var valueDataType = item.Value.ValueColumn.DataType;
            if (valueDataType is null)
            {
                UnresolvedWrite(site, targetMetaDataTypeId,
                    $"Write value '{actualColumn.Name}' for target field '{targetTable.CanonicalSqlIdentifier}.{targetField.FieldName}' has no proven data type.");
                continue;
            }

            var sourceMetaDataTypeId = EnsureMetaDataTypeKnown(
                valueDataType.MetaDataTypeId,
                "TargetWriteValueMetaDataTypeMissing",
                "TargetWriteValueMetaDataTypeNotSanctioned",
                $"Write value '{valueDataType.DisplayName}'");
            if (!ValidateTargetColumnTypeConformance(
                site, sourceMetaDataTypeId,
                valueDataType.IsNullable,
                valueDataType.Length,
                valueDataType.Precision,
                valueDataType.Scale,
                valueDataType.DisplayName,
                targetMetaDataTypeId,
                targetField,
                actualColumn.Name,
                target.SqlIdentifier,
                targetTable.CanonicalSqlIdentifier)) continue;

            var targetColumnLink = new ValidationTargetColumnLink
            {
                Id = $"{targetRowsetLinkId}:column:{model.ValidationTargetColumnLinkList.Count + 1}",
                ValidationTargetRowsetLink = targetRowsetLink,
                Column = actualColumn,
                MetaSchemaFieldId = targetField.FieldId
            };
            model.ValidationTargetColumnLinkList.Add(targetColumnLink);
            writeColumnLinks.Add(targetColumnLink);
            AppendTargetColumnTypeAssessment(
                targetColumnLink,
                sourceMetaDataTypeId,
                targetMetaDataTypeId);
        }

        if (writeEffect.RequiresRequiredFieldCoverage)
        {
            var missingRequiredFields = writeCandidateFields
                .Where(IsRequiredWriteColumn)
                .Where(item => !matchedTargetFieldIds.Contains(item.FieldId))
                .ToArray();
            foreach (var missing in missingRequiredFields)
                MissingField(new(writeEffect.ValueRowset.Id, targetTable.TableId, missing.FieldId), missing.FieldName, target.SqlIdentifier);
        }

        return new TargetWriteValidation(targetRowsetLink, writeColumnLinks);
    }

    private ValidationTargetRowsetLink AddMutationTargetValidation(
        Validation validation,
        TransformBindingTarget target,
        ResolvedSchemaTable targetTable,
        RuntimeMutationEffect mutationEffect)
    {
        if (!rowsetsById.TryGetValue(mutationEffect.TargetRowset.Id, out var targetRowset))
        {
            throw new TransformBindingValidationException(
                "TargetRowsetMissing",
                $"Mutation target '{target.SqlIdentifier}' refers to missing target rowset '{mutationEffect.TargetRowset.Id}'.");
        }

        var targetRowsetLink = new ValidationTargetRowsetLink
        {
            Id = $"{validation.Id}:target:{model.ValidationTargetRowsetLinkList.Count + 1}",
            Validation = validation,
            TransformBindingTarget = target,
            Rowset = targetRowset,
            MetaSchemaTableId = targetTable.TableId,
            ResolvedSqlIdentifier = targetTable.CanonicalSqlIdentifier
        };
        model.ValidationTargetRowsetLinkList.Add(targetRowsetLink);
        return targetRowsetLink;
    }

    private void AddWriteFacts(RuntimeWriteEffect writeEffect, TargetWriteValidation writeValidation)
    {
        if (writeEffect.Values.Count != writeValidation.ColumnLinks.Count)
        {
            throw new TransformBindingValidationException(
                "WriteValueValidationMismatch",
                $"Write for target rowset '{writeEffect.TargetRowset.Id}' has {writeEffect.Values.Count} value(s), but validation produced {writeValidation.ColumnLinks.Count} target column link(s).");
        }

        var write = new Write
        {
            Id = $"{writeValidation.TargetRowsetLink.Id}:write",
            ValidationTargetRowsetLink = writeValidation.TargetRowsetLink
        };
        model.WriteList.Add(write);

        for (var ordinal = 0; ordinal < writeEffect.Values.Count; ordinal++)
        {
            var writeValue = new WriteValue
            {
                Id = $"{write.Id}:value:{ordinal + 1}",
                Write = write,
                ValidationTargetColumnLink = writeValidation.ColumnLinks[ordinal]
            };
            model.WriteValueList.Add(writeValue);

            var scalarExpressionId = writeEffect.Values[ordinal].MetaTransformScriptScalarExpressionId;
            if (!string.IsNullOrWhiteSpace(scalarExpressionId))
            {
                model.WriteValueScalarExpressionList.Add(new WriteValueScalarExpression
                {
                    Id = $"{writeValue.Id}:scalar-expression",
                    WriteValue = writeValue,
                    MetaTransformScriptScalarExpressionId = scalarExpressionId
                });
            }
        }

        switch (writeEffect)
        {
            case RuntimeInsertQueryWriteEffect insertQueryWriteEffect:
                model.InsertQueryWriteList.Add(new InsertQueryWrite
                {
                    Id = $"{write.Id}:insert-query",
                    Write = write,
                    MetaTransformScriptQueryExpressionId = insertQueryWriteEffect.MetaTransformScriptQueryExpressionId
                });
                return;

            case RuntimeInsertValuesWriteEffect insertValuesWriteEffect:
                model.InsertValuesWriteList.Add(new InsertValuesWrite
                {
                    Id = $"{write.Id}:insert-values",
                    Write = write,
                    MetaTransformScriptRowValueId = insertValuesWriteEffect.MetaTransformScriptRowValueId
                });
                return;

            case RuntimeUpdateWriteEffect updateWriteEffect:
                model.UpdateWriteList.Add(new UpdateWrite
                {
                    Id = $"{write.Id}:update",
                    Write = write,
                    MetaTransformScriptSetClauseId = updateWriteEffect.MetaTransformScriptSetClauseId
                });
                return;

            case RuntimeMergeInsertWriteEffect mergeInsertWriteEffect:
                model.MergeInsertWriteList.Add(new MergeInsertWrite
                {
                    Id = $"{write.Id}:merge-insert",
                    Write = write,
                    MetaTransformScriptMergeInsertActionId = mergeInsertWriteEffect.MetaTransformScriptMergeInsertActionId
                });
                return;

            case RuntimeMergeUpdateWriteEffect mergeUpdateWriteEffect:
                model.MergeUpdateWriteList.Add(new MergeUpdateWrite
                {
                    Id = $"{write.Id}:merge-update",
                    Write = write,
                    MetaTransformScriptMergeUpdateActionId = mergeUpdateWriteEffect.MetaTransformScriptMergeUpdateActionId
                });
                return;

            default:
                throw new TransformBindingValidationException(
                    "WriteEffectUnsupported",
                    $"Write for target rowset '{writeEffect.TargetRowset.Id}' has unsupported effect '{writeEffect.GetType().Name}'.");
        }
    }

    private void AddTargetColumnReferences(
        TransformBindingTarget target,
        ResolvedSchemaTable targetTable,
        IReadOnlyList<RuntimeMutationEffect> mutationEffects,
        IReadOnlyList<RuntimeColumnReference> runtimeColumnReferences)
    {
        if (mutationEffects.Count == 0)
        {
            return;
        }

        var targetRowsetIds = mutationEffects
            .Select(item => item.TargetRowset.Id)
            .ToHashSet(StringComparer.Ordinal);
        var targetFieldsByName = targetTable.Fields
            .ToDictionary(item => item.FieldName, StringComparer.OrdinalIgnoreCase);

        foreach (var runtimeReference in runtimeColumnReferences
                     .Where(item => targetRowsetIds.Contains(item.ResolvedTableSource.Rowset.Id))
                     .GroupBy(item => item.SyntaxColumnReferenceId, StringComparer.Ordinal)
                     .Select(group => group.First()))
        {
            if (!rowsetsById.TryGetValue(runtimeReference.ResolvedTableSource.Rowset.Id, out var rowset))
            {
                throw new TransformBindingValidationException(
                    "TargetReadRowsetMissing",
                    $"Target column reference '{runtimeReference.SyntaxColumnReferenceId}' resolves to missing rowset '{runtimeReference.ResolvedTableSource.Rowset.Id}'.");
            }

            if (!string.Equals(rowset.TransformBinding.Id, target.TransformBinding.Id, StringComparison.Ordinal))
            {
                throw new TransformBindingValidationException(
                    "TargetReadBindingMismatch",
                    $"Target column reference '{runtimeReference.SyntaxColumnReferenceId}' resolves outside transform binding '{target.TransformBinding.Id}'.");
            }

            if (!columnsById.TryGetValue(runtimeReference.ResolvedColumn.Id, out var column) ||
                !string.Equals(column.Rowset.Id, rowset.Id, StringComparison.Ordinal))
            {
                throw new TransformBindingValidationException(
                    "TargetReadColumnMissing",
                    $"Target column reference '{runtimeReference.SyntaxColumnReferenceId}' resolves to missing column '{runtimeReference.ResolvedColumn.Id}'.");
            }

            if (!targetFieldsByName.TryGetValue(column.Name, out var targetField))
            {
                throw new TransformBindingValidationException(
                    "TargetReadColumnNotInSchema",
                    $"Target column reference '{runtimeReference.SyntaxColumnReferenceId}' resolves to '{column.Name}', which is not a field on target table '{targetTable.CanonicalSqlIdentifier}'.");
            }

            model.TargetColumnReferenceList.Add(new TargetColumnReference
            {
                Id = $"{target.Id}:column-reference:{runtimeReference.SyntaxColumnReferenceId}",
                TransformBindingTarget = target,
                Column = column,
                MetaSchemaFieldId = targetField.FieldId,
                MetaTransformScriptColumnReferenceId = runtimeReference.SyntaxColumnReferenceId
            });
        }
    }

    private List<ResolvedSchemaField> ResolveIgnoredTargetFields(
        ResolvedSchemaTable targetTable,
        IReadOnlyDictionary<string, ResolvedSchemaField> targetFieldsByName)
    {
        var ignoredFields = new List<ResolvedSchemaField>();
        foreach (var ignoredColumnName in options.IgnoredTargetColumnNames)
        {
            if (!targetFieldsByName.TryGetValue(ignoredColumnName, out var ignoredField))
            {
                throw new TransformBindingValidationException(
                    "TargetIgnoredColumnNotFound",
                    $"Ignored target column '{ignoredColumnName}' was not found as a non-identity field on target table '{targetTable.CanonicalSqlIdentifier}'.");
            }

            ignoredFields.Add(ignoredField);
        }

        foreach (var ignoredColumnName in options.IgnoredTargetColumnNamesIfPresent)
        {
            if (targetFieldsByName.TryGetValue(ignoredColumnName, out var ignoredField) &&
                ignoredFields.All(item => !string.Equals(item.FieldId, ignoredField.FieldId, StringComparison.Ordinal)))
            {
                ignoredFields.Add(ignoredField);
            }
        }

        return ignoredFields;
    }

    private void Violation(AssessmentSite site, string code, string message,
        Action<MetaTransformBindingModel, TargetContractViolation>? save)
    {
        if (assessment is null) throw new TransformBindingValidationException(code, message);
        assessment.Violation(site, code, message, save);
    }

    private void ExceedsColumnCount(AssessmentSite site, int actual, int expected, string target)
        => Violation(site, "TargetRowsetColumnCountMismatch",
            $"Final output rowset exposes {actual} write-contracted column(s), but target table '{target}' declares {expected} non-identity column(s).",
            (m, v) => m.TargetColumnCountExceededList.Add(new() { Id = v.Id, TargetContractViolation = v,
                WriteColumnCount = Number(actual), WritableColumnCount = Number(expected) }));

    private void UnmappedColumn(AssessmentSite site, string name, string target)
        => Violation(site, "TargetOutputColumnNotInSchema",
            $"Write for target '{target}' includes column '{name}', but no writable non-identity target field with that name exists.",
            (m, v) => m.UnmappedWriteColumnList.Add(new() { Id = v.Id, TargetContractViolation = v, OutputName = name }));

    private void DuplicateMapping(AssessmentSite site, string field)
        => Violation(site, "TargetOutputColumnDuplicateMapping", $"Write maps more than once to target field '{field}'.",
            (m, v) => m.DuplicateWriteMappingList.Add(new() { Id = v.Id, TargetContractViolation = v }));

    private void MissingField(AssessmentSite site, string field, string target)
        => Violation(site, "TargetRequiredColumnMissing", $"Write for target '{target}' is missing required writable target column '{field}'.",
            (m, v) => m.MissingRequiredTargetFieldList.Add(new() { Id = v.Id, TargetContractViolation = v }));

    private void UnresolvedWrite(AssessmentSite site, string expectedType, string message)
    {
        if (assessment is null) throw new TransformBindingValidationException("TargetWriteValueTypeNotResolved", message);
        assessment.Unresolved(site, message, expectedType);
    }

    private static string Number(int value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private bool EnsureWritableTargetContract(string? targetSqlIdentifier, ResolvedSchemaTable targetTable, string site)
    {
        if (targetTable.IsWritableTable) return true;
        Violation(new(site, targetTable.TableId), "TargetSchemaObjectNotWritable",
            $"Declared target identifier '{targetSqlIdentifier}' resolves to read-only view '{targetTable.CanonicalSqlIdentifier}', but transform binding targets must be writable table contracts.",
            (m, v) => m.ReadOnlyWriteTargetList.Add(new() { Id = v.Id, TargetContractViolation = v }));
        return false;
    }

    private static void ThrowResolutionFailure(
        bool isSource,
        string? sqlIdentifier,
        SchemaTableResolutionResult resolution)
    {
        var code = resolution.FailureKind switch
        {
            SchemaTableResolutionFailureKind.MissingIdentifier => isSource ? "SourceSchemaIdentifierMissing" : "TargetSchemaIdentifierMissing",
            SchemaTableResolutionFailureKind.UnsupportedIdentifierShape => isSource ? "SourceSchemaIdentifierShapeUnsupported" : "TargetSchemaIdentifierShapeUnsupported",
            SchemaTableResolutionFailureKind.NotFound => isSource ? "SourceSchemaTableNotFound" : "TargetSchemaTableNotFound",
            SchemaTableResolutionFailureKind.Ambiguous => isSource ? "SourceSchemaTableAmbiguous" : "TargetSchemaTableAmbiguous",
            _ => isSource ? "SourceSchemaResolutionFailed" : "TargetSchemaResolutionFailed"
        };

        var objectKind = isSource ? "source" : "target";
        var message = resolution.FailureKind switch
        {
            SchemaTableResolutionFailureKind.MissingIdentifier =>
                $"Declared {objectKind} identifier '{sqlIdentifier}' is blank and cannot be resolved against the sanctioned schema workspace.",
            SchemaTableResolutionFailureKind.UnsupportedIdentifierShape =>
                $"Declared {objectKind} identifier '{sqlIdentifier}' uses an unsupported identifier shape for schema resolution.",
            SchemaTableResolutionFailureKind.NotFound =>
                $"Declared {objectKind} identifier '{sqlIdentifier}' was not found in the sanctioned schema workspace.",
            SchemaTableResolutionFailureKind.Ambiguous =>
                $"Declared {objectKind} identifier '{sqlIdentifier}' matches more than one table in the sanctioned schema workspace.",
            _ =>
                $"Declared {objectKind} identifier '{sqlIdentifier}' could not be resolved against the sanctioned schema workspace."
        };

        throw new TransformBindingValidationException(code, message);
    }

    private SchemaTableResolutionResult ResolveSourceSchemaIdentifier(string? sqlIdentifier)
    {
        var executeSystemName = options.ExecuteSystemName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(executeSystemName))
        {
            return sourceResolver.ResolveSqlIdentifier(sqlIdentifier);
        }

        var expanded = SourceSqlIdentifierExpansion.Expand(
            sqlIdentifier,
            executeSystemName,
            options.ExecuteSystemDefaultSchemaName);

        if (!expanded.IsSuccess)
        {
            throw new TransformBindingValidationException(
                expanded.FailureKind switch
                {
                    SourceSqlIdentifierExpansionFailureKind.MissingIdentifier => "SourceSchemaIdentifierMissing",
                    SourceSqlIdentifierExpansionFailureKind.MissingExecuteSystem => "SourceSchemaExecuteSystemMissing",
                    SourceSqlIdentifierExpansionFailureKind.MissingDefaultSchemaName => "SourceSchemaExecuteSystemDefaultSchemaNameMissing",
                    SourceSqlIdentifierExpansionFailureKind.UnsupportedIdentifierShape => "SourceSchemaIdentifierShapeUnsupported",
                    _ => "SourceSchemaResolutionFailed"
                },
                expanded.FailureKind switch
                {
                    SourceSqlIdentifierExpansionFailureKind.MissingIdentifier =>
                        $"Declared source identifier '{sqlIdentifier}' is blank and cannot be resolved against the sanctioned source schema workspace(s).",
                    SourceSqlIdentifierExpansionFailureKind.MissingExecuteSystem =>
                        $"Declared source identifier '{sqlIdentifier}' requires --execute-system for source-schema resolution.",
                    SourceSqlIdentifierExpansionFailureKind.MissingDefaultSchemaName =>
                        $"Declared source identifier '{sqlIdentifier}' is one-part and requires --execute-system-default-schema-name for source-schema resolution.",
                    SourceSqlIdentifierExpansionFailureKind.UnsupportedIdentifierShape =>
                        $"Declared source identifier '{sqlIdentifier}' uses an unsupported identifier shape for source-schema resolution.",
                    _ =>
                        $"Declared source identifier '{sqlIdentifier}' could not be expanded for source-schema resolution."
                });
        }

        return sourceResolver.ResolveIdentifierParts(expanded.ExpandedIdentifierParts);
    }

    private static int ParseOrdinal(string? ordinal)
    {
        return int.TryParse(ordinal, out var value)
            ? value
            : int.MaxValue;
    }

    private string EnsureMetaDataTypeKnown(
        string metaDataTypeId,
        string missingCode,
        string notSanctionedCode,
        string fieldDisplayName)
    {
        if (string.IsNullOrWhiteSpace(metaDataTypeId))
        {
            throw new TransformBindingValidationException(
                missingCode,
                $"{fieldDisplayName} is missing required MetaDataTypeId.");
        }

        try
        {
            var normalized = metaDataTypeId.Trim();
            _ = typeValidator.Resolve(normalized, fieldDisplayName);
            return normalized;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            throw new TransformBindingValidationException(
                notSanctionedCode,
                $"{fieldDisplayName} uses MetaDataTypeId '{metaDataTypeId}', which is not a valid SQL Server type in the selected MetaDataType catalog. {ex.Message}");
        }
    }

    private static bool IsAnonymousSyntheticOutputColumn(
        Column outputColumn,
        IReadOnlyDictionary<string, ResolvedSchemaField> expectedColumnsByName)
    {
        if (expectedColumnsByName.ContainsKey(outputColumn.Name))
        {
            return false;
        }

        return IsSyntheticExpressionOutputName(outputColumn.Name);
    }

    private static bool IsSyntheticExpressionOutputName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            !name.StartsWith("Expr", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var suffix = name.Substring(4);
        return suffix.Length > 0 && suffix.All(char.IsDigit);
    }

    private static bool IsDuplicateOutputColumnName(Column outputColumn, IReadOnlyList<Column> allOutputColumns)
    {
        var firstMatch = allOutputColumns
            .FirstOrDefault(item => string.Equals(item.Name, outputColumn.Name, StringComparison.OrdinalIgnoreCase));
        if (firstMatch is null)
        {
            return false;
        }

        return !string.Equals(firstMatch.Id, outputColumn.Id, StringComparison.Ordinal);
    }

    private static bool IsMutationTargetRowset(Rowset rowset)
    {
        return string.Equals(rowset.DerivationKind, "Target", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsRequiredWriteColumn(ResolvedSchemaField field)
    {
        return field.IsNullable != true;
    }

    private void AppendTargetColumnTypeAssessment(
        ValidationTargetColumnLink validationTargetColumnLink,
        string sourceMetaDataTypeId,
        string targetMetaDataTypeId)
    {
        model.ValidationTargetColumnTypeExactList.Add(new ValidationTargetColumnTypeExact
        {
            Id = $"{validationTargetColumnLink.Id}:type-exact",
            ValidationTargetColumnLink = validationTargetColumnLink,
            SourceMetaDataTypeId = sourceMetaDataTypeId,
            TargetMetaDataTypeId = targetMetaDataTypeId
        });
    }

    private bool ValidateTargetColumnTypeConformance(
        AssessmentSite site, string sourceMetaDataTypeId,
        bool? sourceIsNullable,
        int? sourceLength,
        int? sourcePrecision,
        int? sourceScale,
        string sourceDisplayName,
        string targetMetaDataTypeId,
        ResolvedSchemaField targetField,
        string outputColumnName,
        string targetSqlIdentifier,
        string targetTableSqlIdentifier)
    {
        var conforms = true;
        var sameType = string.Equals(sourceMetaDataTypeId, targetMetaDataTypeId, StringComparison.Ordinal);
        if (!sameType)
            Reject("TargetColumnTypeConformanceMismatch",
                $"Write column '{outputColumnName}' for target '{targetSqlIdentifier}' resolves from '{sourceDisplayName}' with MetaDataTypeId '{sourceMetaDataTypeId}', but target field '{targetTableSqlIdentifier}.{targetField.FieldName}' declares MetaDataTypeId '{targetMetaDataTypeId}'. The resulting expression type must match the target contract.",
                (m, v) => m.TargetTypeMismatchList.Add(new() { Id = v.Id, TargetContractViolation = v,
                    InferredMetaDataTypeId = sourceMetaDataTypeId, ExpectedMetaDataTypeId = targetMetaDataTypeId }));
        if (sourceIsNullable == true && targetField.IsNullable == false)
            Reject("TargetColumnNullabilityConformanceMismatch",
                $"Write column '{outputColumnName}' for target '{targetSqlIdentifier}' resolves from '{sourceDisplayName}' as nullable, but target field '{targetTableSqlIdentifier}.{targetField.FieldName}' is non-nullable.",
                (m, v) => m.TargetNullabilityMismatchList.Add(new() { Id = v.Id, TargetContractViolation = v }));
        if (sourceIsNullable is null && targetField.IsNullable == false)
        {
            var failure = new TransformBindingValidationException("TargetWriteNullabilityNotResolved",
                $"Write column '{outputColumnName}' resolves from '{sourceDisplayName}' with MetaDataTypeId '{sourceMetaDataTypeId}'. Its nullability is unknown and target field '{targetTableSqlIdentifier}.{targetField.FieldName}' requires a non-null value.");
            if (assessment is null) throw failure;
            assessment.ValidationBlocked(failure, site);
            conforms = false;
        }
        if (!sameType) return false;

        if (sourceLength is int length && targetField.Length is int limit && limit != -1 && (length == -1 || length > limit))
            Reject("TargetColumnLengthConformanceMismatch", DetailMessage("Length", length, limit),
                (m, v) => m.TargetLengthExceededList.Add(new() { Id = v.Id, TargetContractViolation = v,
                    InferredLength = Number(length), TargetLength = Number(limit) }));
        if (sourcePrecision is int precision && targetField.Precision is int maxPrecision && precision > maxPrecision)
            Reject("TargetColumnPrecisionConformanceMismatch", DetailMessage("Precision", precision, maxPrecision),
                (m, v) => m.TargetPrecisionExceededList.Add(new() { Id = v.Id, TargetContractViolation = v,
                    InferredPrecision = Number(precision), TargetPrecision = Number(maxPrecision) }));
        else if (sourcePrecision is int p && sourceScale is int s &&
                 targetField.Precision is int targetP && targetField.Scale is int targetS &&
                 p - s > targetP - targetS)
        {
            var name = typeValidator.Resolve(sourceMetaDataTypeId, sourceDisplayName).Name.ToLowerInvariant();
            if (name is "decimal" or "numeric")
                Reject("TargetColumnIntegralDigitsExceeded",
                    $"Write column '{outputColumnName}' resolves from '{sourceDisplayName}' as {name}({p},{s}), allowing {p - s} integer digits. Target field '{targetTableSqlIdentifier}.{targetField.FieldName}' declares {name}({targetP},{targetS}) and allows {targetP - targetS}.");
        }
        if (sourceScale is int scale && targetField.Scale is int maxScale && scale > maxScale)
            Reject("TargetColumnScaleConformanceMismatch", DetailMessage("Scale", scale, maxScale),
                (m, v) => m.TargetScaleExceededList.Add(new() { Id = v.Id, TargetContractViolation = v,
                    InferredScale = Number(scale), TargetScale = Number(maxScale) }));

        return conforms;

        void Reject(string code, string message, Action<MetaTransformBindingModel, TargetContractViolation>? save = null)
        {
            conforms = false;
            Violation(site, code, message, save);
        }

        string DetailMessage(string facet, int actual, int expected) =>
            $"Final output column '{outputColumnName}' for target '{targetSqlIdentifier}' resolves from source '{sourceDisplayName}' with {facet} '{actual}', but target field '{targetTableSqlIdentifier}.{targetField.FieldName}' declares {facet} '{expected}'.";
    }

    private sealed record TargetWriteValidation(
        ValidationTargetRowsetLink TargetRowsetLink,
        IReadOnlyList<ValidationTargetColumnLink> ColumnLinks);
}
