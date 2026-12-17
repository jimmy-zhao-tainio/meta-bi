using Meta.Integration;
using MetaBi.Tests.Common;
using MetaLineage.Core;
using MetaSchema;
using MetaSchema.Core;
using MetaTransform.Binding;
using MetaTransformScript.Sql;
using Xunit;

namespace MetaLineage.Tests;

public sealed class DeriveCliTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("meta-lineage-derive-");
    private string SchemaPath => Path.Combine(root.FullName, "Schema");
    private string Output => Path.Combine(root.FullName, "Lineage");

    [Fact]
    public async Task RepeatedBindingsConnectWritesThroughTheSameSchemaField()
    {
        CreateTransferSchema();
        var stage = await BindAsync("Stage", "INSERT INTO dbo.StagedRows (StageId) SELECT r.RawId FROM dbo.RawRows AS r;");
        var publish = await BindAsync("Publish", "INSERT INTO dbo.FinalRows (FinalId) SELECT s.StageId FROM dbo.StagedRows AS s;");

        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --binding-workspace \"{publish.WorkspacePath}\" --binding-workspace \"{stage.WorkspacePath}\" --xml \"{Output}\"");
        Assert.True(result.ExitCode == 0, result.Output);
        var lineage = await LineageWorkspace.LoadAsync(Output);

        var raw = Field("RawId");
        var staged = Field("StageId");
        var final = Field("FinalId");
        Assert.Equal(2, lineage.ValueDerivationList.Count);
        await CheckCopy(stage, raw, staged, "r");
        await CheckCopy(publish, staged, final, "s");

        Column Field(string name)
        {
            var column = Assert.Single(lineage.Columns, c => c.Value.Name == name);
            var definition = Assert.Single(lineage.ValueDefinitions, d => d.Value == column.Value).DefinitionReference;
            Assert.Equal(("Field", "field-" + name), (definition.EntityName, definition.RecordId));
            Assert.Same(column.Rowset.Workspace, definition.WorkspaceRevision.Workspace);
            return column;
        }

        async Task CheckCopy(BindToWorkspaceResult binding, Column source, Column target, string alias)
        {
            var write = Assert.Single(lineage.ValueDerivations, d => d.Value == target.Value);
            Assert.Same(target.Rowset, Assert.Single(lineage.RowsetDerivations, d => d.Derivation == write.Derivation).Rowset);
            Assert.Single(lineage.DirectCopyList, c => c.ValueDerivation == write);
            var occurrence = Assert.Single(lineage.RowsetInputs, i => i.Derivation == write.Derivation);
            Assert.Same(source.Rowset, occurrence.Rowset);
            Assert.Equal(alias, occurrence.Alias);
            var contributor = Assert.Single(lineage.Contributors(write));
            Assert.Same(source.Value, contributor.Value);
            Assert.Same(occurrence, contributor.RowsetInput);

            var evidence = lineage.ValueDerivationEvidences.Where(e => e.ValueDerivation == write)
                .Select(e => e.DefinitionReference).ToArray();
            var analysis = Assert.Single(binding.Model.BindingAnalysisList);
            var script = await TypedWorkspaceModelMapper.LoadAsync(analysis.TransformWorkspace,
                new MetaTransformScript.MetaTransformScriptWorkspaceBinding());
            var expression = Assert.Single(script.SelectScalarExpressionExpressionLinkList).ScalarExpression;
            var assignment = Assert.Single(binding.Model.WriteValueList);
            Assert.Equal(assignment.Id, Assert.Single(evidence, d => d.EntityName == "WriteValue").RecordId);
            var scalar = Assert.Single(evidence, d => d.EntityName == "ScalarExpression");
            Assert.Equal(expression.Id, scalar.RecordId);
            Assert.Equal(analysis.TransformFingerprint, scalar.WorkspaceRevision.Revision);
        }
    }

    [Fact]
    public async Task JoinedCalculationKeepsMatchAndFilterInputsSeparateFromContributors()
    {
        CreateSchema(("OrderLines", ["OrderId", "NetAmount", "IsActive"]),
            ("OrderFees", ["OrderRef", "Fee"]), ("OrderTotals", ["Total"]));
        var binding = await BindAsync("Totals", """
            INSERT INTO dbo.OrderTotals (Total)
            SELECT l.NetAmount + f.Fee
            FROM dbo.OrderLines AS l
            INNER JOIN dbo.OrderFees AS f ON l.OrderId = f.OrderRef
            WHERE l.IsActive = 1;
            """);

        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --binding-workspace \"{binding.WorkspacePath}\" --xml \"{Output}\"");
        Assert.True(result.ExitCode == 0, result.Output);
        var lineage = await LineageWorkspace.LoadAsync(Output);

        var write = Assert.Single(lineage.ValueDerivations);
        Assert.Equal("Total", write.Value.Name);
        Assert.Same(write, Assert.Single(lineage.Calculations).ValueDerivation);
        var inputs = lineage.Contributors(write).ToArray();
        Assert.Equal(2, inputs.Length);
        var lines = Assert.Single(inputs, i => i.Value.Name == "NetAmount").RowsetInput;
        var fees = Assert.Single(inputs, i => i.Value.Name == "Fee").RowsetInput;
        Assert.Equal("l", lines?.Alias);
        Assert.Equal("f", fees?.Alias);
        var match = Assert.Single(lineage.KeyMatchList);
        Assert.Equal(("OrderId", "OrderRef"), (match.Left.Value.Name, match.Right.Value.Name));
        Assert.Same(lines, match.Left.RowsetInput);
        Assert.Same(fees, match.Right.RowsetInput);
        var filter = Assert.Single(lineage.FilterInputs).ValueInput;
        Assert.Equal("IsActive", filter.Value.Name);
        Assert.Same(lines, filter.RowsetInput);
    }

    [Theory]
    [InlineData("CASE WHEN c.Flag = 1 THEN c.A ELSE c.B END")]
    [InlineData("CASE c.Flag WHEN 1 THEN c.A ELSE c.B END")]
    [InlineData("IIF(c.Flag = 1, c.A, c.B)")]
    public async Task NestedProjectionPreservesTheConditionAndBothBranchesOfASelection(string selectionSql)
    {
        CreateSchema(("Readings", ["IsReady", "Actual", "Estimate"]), ("Report", ["Amount", "Batch"]));
        var binding = await BindAsync("Project", $"""
            WITH chosen AS (
                SELECT r.IsReady AS Flag, r.Actual AS A, r.Estimate AS B FROM dbo.Readings AS r
            )
            INSERT INTO dbo.Report (Amount, Batch)
            SELECT {selectionSql}, 42
            FROM chosen AS c;
            """);
        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --binding-workspace \"{binding.WorkspacePath}\" --xml \"{Output}\"");
        Assert.True(result.ExitCode == 0, result.Output);
        var lineage = await LineageWorkspace.LoadAsync(Output);
        var selection = Assert.Single(lineage.ConditionalSelections);
        Assert.Equal("Amount", selection.ValueDerivation.Value.Name);
        var index = new LineageIndex(lineage);
        var output = index.SelectItem("Orders", "dbo.Report", "Amount");
        var branch = Assert.Single(Assert.Single(index.Trace(output, LineageDirection.Sources)).Branches);
        Assert.Equal(LineageMethod.ConditionalSelection, index.Explain(branch).Method);
        Assert.Equal("IsReady", Assert.Single(lineage.SelectionConditions).ValueInput.Value.Name);
        Assert.Equal(new[] { "Actual", "Estimate" },
            lineage.Contributors(selection.ValueDerivation).Select(i => i.Value.Name).Order(StringComparer.Ordinal));
        Assert.Equal("Batch", Assert.Single(lineage.GeneratedValues).ValueDerivation.Value.Name);
    }

    [Fact]
    public async Task HashCalculationFollowsItsBoundArgumentThroughConversions()
    {
        CreateTransferSchema();
        var binding = await BindAsync("Stage", """
            INSERT INTO dbo.StagedRows (StageId)
            SELECT CONVERT(int, HASHBYTES('SHA2_256', CONVERT(varchar(20), r.RawId)))
            FROM dbo.RawRows AS r;
            """);
        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --binding-workspace \"{binding.WorkspacePath}\" --xml \"{Output}\"");
        Assert.True(result.ExitCode == 0, result.Output);
        var lineage = await LineageWorkspace.LoadAsync(Output);
        var hash = Assert.Single(lineage.Calculations).ValueDerivation;
        Assert.Equal("StageId", hash.Value.Name);
        Assert.Equal("RawId", Assert.Single(lineage.Contributors(hash)).Value.Name);
        Assert.Empty(lineage.DerivationLimitations);
    }

    [Fact]
    public async Task DateArgumentsAndLabelConditionsExcludeDatePartKeywords()
    {
        CreateSchema(schema =>
        {
            foreach (var field in schema.FieldList.Where(f => f.Name is "Started" or "Finished"))
                field.MetaDataTypeId = "sqlserver:type:date";
            schema.FieldList.Single(f => f.Name == "Elapsed").IsNullable = "true";
            var labelField = schema.FieldList.Single(f => f.Name == "MonthLabel");
            labelField.MetaDataTypeId = "sqlserver:type:nvarchar";
            schema.FieldDataTypeDetailList.Add(new() { Id = "length", Field = labelField, Name = "Length", Value = "12" });
        }, ("Events", ["Started", "Finished", "day", "month"]),
            ("Calendar", ["MonthNumber", "Elapsed", "MonthLabel", "OriginalDay", "Batch"]));
        var binding = await BindAsync("Calendar", """
            INSERT INTO dbo.Calendar (MonthNumber, Elapsed, MonthLabel, OriginalDay, Batch)
            SELECT DATEPART(month, e.Started), DATEDIFF(day, e.Started, e.Finished),
                CONVERT(nvarchar(12), CASE DATEPART(month, e.Started) WHEN 1 THEN N'January' ELSE N'Other' END),
                e.[day], 42
            FROM dbo.Events AS e;
            """);
        var lineage = await DeriveAsync(binding);
        ValueDerivation OutputFor(string name) => Assert.Single(lineage.ValueDerivations, d => d.Value.Name == name);
        Assert.Equal("Started", Assert.Single(lineage.Contributors(OutputFor("MonthNumber"))).Value.Name);
        Assert.Equal(new[] { "Finished", "Started" },
            lineage.Contributors(OutputFor("Elapsed")).Select(i => i.Value.Name).Order(StringComparer.Ordinal));
        var label = OutputFor("MonthLabel");
        Assert.Empty(lineage.Contributors(label));
        var condition = Assert.Single(lineage.SelectionConditions);
        Assert.Same(label, condition.ConditionalSelection.ValueDerivation);
        Assert.Equal("Started", condition.ValueInput.Value.Name);
        Assert.Same(OutputFor("OriginalDay"), Assert.Single(lineage.DirectCopyList).ValueDerivation);
        Assert.Equal("day", Assert.Single(lineage.Contributors(OutputFor("OriginalDay"))).Value.Name);
        Assert.Same(OutputFor("Batch"), Assert.Single(lineage.GeneratedValues).ValueDerivation);
        Assert.Empty(lineage.ValueDerivationLimitationList);
    }

    [Fact]
    public async Task LiteralSessionKeyKeepsItsExactTextAndDynamicKeyLimitsOnlyItsOwnOutput()
    {
        CreateSchema(("Incoming", ["ItemId"]), ("Report", ["AuditId", "DynamicId"]));
        var binding = await BindAsync("Audit", """
            INSERT INTO dbo.Report (AuditId, DynamicId)
            SELECT CONVERT(int, COALESCE(SESSION_CONTEXT(N' Körning.År''s次 '), 0)),
                   CONVERT(int, COALESCE(SESSION_CONTEXT(CONVERT(nvarchar(12), i.ItemId)), 0))
            FROM dbo.Incoming AS i;
            """);
        var lineage = await DeriveAsync(binding);
        const string key = " Körning.År's次 ";
        var input = Assert.Single(lineage.SessionContextInputList);
        Assert.Equal(key, input.Key);
        Assert.Equal("AuditId", input.ValueDerivation.Value.Name);
        Assert.Empty(lineage.Contributors(input.ValueDerivation));
        Assert.Empty(lineage.GeneratedValues);
        var analysis = Assert.Single(binding.Model.BindingAnalysisList);
        var script = await TypedWorkspaceModelMapper.LoadAsync(analysis.TransformWorkspace,
            new MetaTransformScript.MetaTransformScriptWorkspaceBinding());
        var syntax = new MetaTransformScript.TransformScriptNavigator(script);
        var call = Assert.Single(script.FunctionCallList, f => syntax.TryGetFunctionCallName(f) == "SESSION_CONTEXT"
            && syntax.TryGetLiteral(syntax.GetFunctionCallParameters(f).Single())?.Value == key);
        Assert.Equal(("FunctionCall", call.Id, analysis.TransformFingerprint),
            (input.DefinitionReference.EntityName, input.DefinitionReference.RecordId, input.DefinitionReference.WorkspaceRevision.Revision));
        Assert.Equal("DynamicId", Assert.Single(lineage.ValueDerivationLimitationList).ValueDerivation.Value.Name);
        Assert.Empty(lineage.DerivationLimitations);
        var audit = CliTestRunner.RunStandardCli("meta-lineage",
            $"sources --workspace \"{Output}\" --rowset dbo.Report --value AuditId",
            standardOutputEncoding: System.Text.Encoding.UTF8);
        Assert.True(audit.ExitCode == 0, audit.Output);
        Assert.Contains($"[{key}]", audit.Output);
        Assert.DoesNotContain("Limitation", audit.Output);
        var dynamicId = CliTestRunner.RunStandardCli("meta-lineage",
            $"sources --workspace \"{Output}\" --rowset dbo.Report --value DynamicId",
            standardOutputEncoding: System.Text.Encoding.UTF8);
        Assert.True(dynamicId.ExitCode == 0, dynamicId.Output);
        Assert.Contains("Limitation", dynamicId.Output);
        Assert.DoesNotContain(key, dynamicId.Output);
    }

    [Fact]
    public async Task OnlyMandatoryJoinEqualitiesProveKeyMatches()
    {
        CreateSchema(("Incoming", ["JoinId", "Code", "Alternate", "Region", "Payload"]),
            ("Allowed", ["RefId", "RefCode", "RefAlternate", "ExcludedRegion"]), ("Report", ["Result"]));
        var binding = await BindAsync("ConditionalJoin", """
            INSERT INTO dbo.Report (Result)
            SELECT i.Payload
            FROM dbo.Incoming AS i
            INNER JOIN dbo.Allowed AS a
              ON (i.JoinId = a.RefId AND (i.Code = a.RefCode OR i.Alternate = a.RefAlternate))
             AND NOT (i.Region = a.ExcludedRegion);
            """);

        var lineage = await DeriveAsync(binding);
        var match = Assert.Single(lineage.KeyMatchList);
        Assert.Equal(("JoinId", "RefId"), (match.Left.Value.Name, match.Right.Value.Name));
        var join = Assert.Single(lineage.JoinConditionList).RowCondition;
        Assert.Equal(new[] { "Alternate", "Code", "ExcludedRegion", "JoinId", "RefAlternate", "RefCode", "RefId", "Region" },
            ConditionColumns(lineage, join));
        Assert.Empty(lineage.DerivationLimitations);
    }

    [Fact]
    public async Task ComputedJoinAndAntiExistenceControlRowsWithoutSupplyingTheCopiedValue()
    {
        CreateSchema(("Incoming", ["JoinId", "Token", "Payload"]), ("Allowed", ["RefId"]),
            ("Rejected", ["BlockId"]), ("Report", ["Result"]));
        var binding = await BindAsync("Filter", """
            INSERT INTO dbo.Report (Result)
            SELECT DISTINCT i.Payload
            FROM dbo.Incoming AS i
            INNER JOIN dbo.Allowed AS a ON i.JoinId + 1 = a.RefId
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Rejected AS r WHERE r.BlockId = i.Token);
            """);
        var lineage = await DeriveAsync(binding);
        var copy = Assert.Single(lineage.DirectCopyList).ValueDerivation;
        Assert.Equal("Payload", Assert.Single(lineage.Contributors(copy)).Value.Name);
        var join = Assert.Single(lineage.JoinConditionList).RowCondition;
        Assert.Equal(new[] { "JoinId", "RefId" }, ConditionColumns(lineage, join));
        Assert.DoesNotContain(lineage.KeyMatchList, k => k.Left.Value.Name == "JoinId" || k.Right.Value.Name == "JoinId");
        Assert.Equal(new[] { "BlockId", "Token" }, lineage.RowFilterList
            .SelectMany(f => ConditionColumns(lineage, f.RowCondition)).Distinct().Order(StringComparer.Ordinal));
        Assert.Same(copy.Derivation, Assert.Single(lineage.DuplicateEliminationList).RowCondition.Derivation);
        Assert.All(lineage.RowConditionList, c => Assert.Same(copy.Derivation, c.Derivation));
        Assert.Empty(lineage.DerivationLimitations);
    }

    [Fact]
    public async Task AntiExistenceInsideReferencedCteRetainsFilterInputs()
    {
        CreateSchema(("Incoming", ["Token", "Payload"]), ("Rejected", ["BlockId"]), ("Report", ["Result"]));
        var binding = await BindAsync("Filtered", """
            WITH chosen AS (
                SELECT i.Payload FROM dbo.Incoming AS i
                WHERE NOT EXISTS (SELECT 1 FROM dbo.Rejected AS r WHERE r.BlockId = i.Token)
            )
            INSERT INTO dbo.Report (Result) SELECT c.Payload FROM chosen AS c;
            """);
        var lineage = await DeriveAsync(binding);
        Assert.Equal(new[] { "dbo.Incoming", "dbo.Rejected" },
            lineage.RowsetInputs.Select(input => input.Rowset.Name).Order(StringComparer.Ordinal));
        Assert.Equal(new[] { "BlockId", "Token" }, ConditionColumns(lineage, Assert.Single(lineage.RowFilters).RowCondition));
        var copy = Assert.Single(lineage.DirectCopyList).ValueDerivation;
        Assert.Equal("Payload", Assert.Single(lineage.Contributors(copy)).Value.Name);
        Assert.Empty(lineage.DerivationLimitations);
    }

    [Fact]
    public async Task CollatedComparisonKeepsConditionInputsWithoutClaimingADirectKeyMatch()
    {
        CreateSchema(schema =>
        {
            foreach (var field in schema.FieldList.Where(f => f.Name is "Code" or "RefCode"))
            {
                field.MetaDataTypeId = "sqlserver:type:nvarchar";
                schema.FieldDataTypeDetailList.Add(new() { Id = field.Id, Field = field, Name = "Length", Value = "12" });
            }
        }, ("Incoming", ["Code", "Payload"]), ("Allowed", ["RefCode"]), ("Report", ["Result"]));
        var binding = await BindAsync("Match", """
            INSERT INTO dbo.Report (Result)
            SELECT i.Payload FROM dbo.Incoming AS i
            JOIN dbo.Allowed AS a ON (i.Code) COLLATE Latin1_General_100_BIN2 = a.RefCode;
            """);
        var lineage = await DeriveAsync(binding);
        Assert.Equal(new[] { "Code", "RefCode" }, ConditionColumns(lineage, Assert.Single(lineage.JoinConditionList).RowCondition));
        Assert.Empty(lineage.KeyMatchList);
        Assert.Empty(lineage.DerivationLimitations);
    }

    [Fact]
    public async Task UpdateFilterUsesTheExistingTargetKeyWithoutAddingAnUpstreamRead()
    {
        CreateSchema(("Incoming", ["EntryId", "NewAmount"]), ("CurrentRows", ["RecordId", "Amount"]));
        var binding = await BindAsync("ApplyAmount", """
            UPDATE dbo.CurrentRows SET Amount = s.NewAmount
            FROM dbo.Incoming AS s WHERE s.EntryId = dbo.CurrentRows.RecordId;
            """);
        var lineage = await DeriveAsync(binding);
        var filter = Assert.Single(lineage.RowFilters).RowCondition;
        Assert.Equal("EntryId", Assert.Single(ConditionColumns(lineage, filter)));
        var target = Assert.Single(lineage.TargetConditionInputs);
        Assert.Same(filter, target.RowCondition);
        Assert.Equal("RecordId", target.Column.Value.Name);
        Assert.Equal("dbo.Incoming", Assert.Single(lineage.RowsetInputs).Rowset.Name);
        var amount = Assert.Single(lineage.ValueDerivations);
        Assert.Equal("NewAmount", Assert.Single(lineage.Contributors(amount)).Value.Name);
        Assert.Empty(lineage.DerivationLimitations);
        var explanation = CliTestRunner.RunStandardCli("meta-lineage",
            $"explain --workspace \"{Output}\" --rowset dbo.CurrentRows --value Amount");
        Assert.True(explanation.ExitCode == 0, explanation.Output);
        Assert.Contains("target.RecordId", explanation.Output);
        Assert.Contains("dbo.Incoming.EntryId", explanation.Output);
    }

    [Fact]
    public async Task MergeSharesTargetMatchingButKeepsEachActionGuardWithItsOwnWrite()
    {
        CreateSchema(("Incoming", ["EntryId", "NewAmount", "Active"]), ("CurrentRows", ["RecordId", "Amount"]));
        var binding = await BindAsync("Merge", """
            MERGE dbo.CurrentRows AS t
            USING dbo.Incoming AS s ON t.RecordId = s.EntryId
            WHEN MATCHED AND t.Amount <> s.NewAmount THEN UPDATE SET Amount = s.NewAmount
            WHEN NOT MATCHED BY TARGET AND s.Active = 1 THEN
                INSERT (RecordId, Amount) VALUES (s.EntryId, s.NewAmount);
            """);
        var lineage = await DeriveAsync(binding);
        var insert = Assert.Single(lineage.ValueDerivations, v => v.Value.Name == "RecordId").Derivation;
        var update = Assert.Single(lineage.Derivations, d => d != insert);
        foreach (var writer in new[] { insert, update })
        {
            var match = Assert.Single(lineage.TargetMatchList, m => m.RowCondition.Derivation == writer).RowCondition;
            Assert.Equal("EntryId", Assert.Single(ConditionColumns(lineage, match)));
            Assert.Equal("RecordId", Assert.Single(lineage.TargetConditionInputList, t => t.RowCondition == match).Column.Value.Name);
            var guard = Assert.Single(lineage.ActionConditionList, a => a.RowCondition.Derivation == writer).RowCondition;
            Assert.Equal(writer == insert ? "Active" : "NewAmount", Assert.Single(ConditionColumns(lineage, guard)));
            var targets = lineage.TargetConditionInputList.Where(t => t.RowCondition == guard);
            if (writer == insert) Assert.Empty(targets);
            else Assert.Equal("Amount", Assert.Single(targets).Column.Value.Name);
            var amount = Assert.Single(lineage.ValueDerivations, v => v.Derivation == writer && v.Value.Name == "Amount");
            Assert.Equal("NewAmount", Assert.Single(lineage.Contributors(amount)).Value.Name);
        }
        Assert.Empty(lineage.DerivationLimitations);
    }

    private static IEnumerable<string> ConditionColumns(MetaLineageModel lineage, RowCondition condition) =>
        lineage.RowConditionInputList.Where(i => i.RowCondition == condition)
            .Select(i => i.ValueInput.Value.Name).Order(StringComparer.Ordinal);

    private async Task<MetaLineageModel> DeriveAsync(BindToWorkspaceResult binding)
    {
        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --binding-workspace \"{binding.WorkspacePath}\" --xml \"{Output}\"");
        Assert.True(result.ExitCode == 0, result.Output);
        return await LineageWorkspace.LoadAsync(Output);
    }

    [Fact]
    public async Task ChangedTransformIsRejectedBeforeCreatingLineage()
    {
        CreateTransferSchema();
        var stage = await BindAsync("Stage", "INSERT INTO dbo.StagedRows (StageId) SELECT r.RawId FROM dbo.RawRows AS r;");
        var transforms = Assert.Single(stage.Model.BindingAnalysisList).TransformWorkspace;
        await new MetaTransformScriptSqlService().AddSqlCodeToWorkspaceAsync(
            "INSERT INTO dbo.FinalRows (FinalId) SELECT s.StageId FROM dbo.StagedRows AS s;", null, transforms, "Publish");

        var result = CliTestRunner.RunStandardCli("meta-lineage",
            $"derive --binding-workspace \"{stage.WorkspacePath}\" --xml \"{Output}\"");
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("transform", result.Output, StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(Output));
    }

    private void CreateTransferSchema() =>
        CreateSchema(("RawRows", ["RawId"]), ("StagedRows", ["StageId"]), ("FinalRows", ["FinalId"]));

    private void CreateSchema(params (string Name, string[] Fields)[] tables) => CreateSchema(null, tables);

    private void CreateSchema(Action<MetaSchemaModel>? configure, params (string Name, string[] Fields)[] tables)
    {
        var model = MetaSchemaModel.CreateEmpty();
        var system = new MetaSchema.System { Id = "system", Name = "Orders" };
        var dbo = new Schema { Id = "schema", Name = "dbo", System = system };
        model.SystemList.Add(system);
        model.SchemaList.Add(dbo);
        foreach (var (table, fields) in tables)
        {
            var obj = new SchemaObject { Id = "object-" + table, Schema = dbo, Name = table };
            model.SchemaObjectList.Add(obj);
            model.TableList.Add(new Table { Id = "table-" + table, SchemaObject = obj });
            for (var index = 0; index < fields.Length; index++)
            {
                model.FieldList.Add(new Field
                {
                    Id = "field-" + fields[index], SchemaObject = obj, Name = fields[index],
                    Ordinal = (index + 1).ToString(), MetaDataTypeId = "sqlserver:type:int", IsNullable = "false"
                });
            }
        }
        configure?.Invoke(model);
        TypedWorkspaceModelMapper.Create(model, MetaSchemaModels.CreateMetaSchemaModel(),
            new MetaSchemaWorkspaceBinding(), SchemaPath, "xml");
    }

    private async Task<BindToWorkspaceResult> BindAsync(string name, string sql)
    {
        var transforms = Path.Combine(root.FullName, name, "Transforms");
        await new MetaTransformScriptSqlService().ImportFromSqlCodeToXmlWorkspaceAsync(sql, null, transforms, name);
        return new TransformBindingWorkspaceService().BindValidatedToXmlWorkspace(
            transforms, [SchemaPath], SchemaPath, "Orders", "dbo", Path.Combine(root.FullName, name, "Binding"));
    }

    public void Dispose() => root.Delete(recursive: true);
}
