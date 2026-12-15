using Meta.Integration;
using MetaConvert.DataQualityToSql;
using MetaDataQuality.Core;
using MetaTransform.Binding;
using MetaTransformBinding;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace MetaDataQuality.Tests;

public sealed class AssessmentDeploymentTests
{
    [Theory, Trait("Category", "Integration")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DashboardReconcilesBindingEvidenceAndGenerationEvenWithoutAMeasurement(bool existingStore)
    {
        var root = Directory.CreateTempSubdirectory("dq-assessment-").FullName;
        var suffix = Guid.NewGuid().ToString("N");
        var source = "ReadOnly_" + suffix;
        var store = "Assessment_" + suffix;
        await using var db = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await db.OpenAsync();
        async Task Execute(string sql)
        {
            await using var cmd = new SqlCommand(sql, db) { CommandTimeout = 60 };
            await cmd.ExecuteNonQueryAsync();
        }
        async Task<DataSet> Query(string sql)
        {
            await using var cmd = new SqlCommand(sql, db);
            using var adapter = new SqlDataAdapter(cmd);
            var data = new DataSet();
            adapter.Fill(data);
            return data;
        }
        var quality = DataQualityToSqlWeaveWitnessTests.CreateWitnessModel();
        CheckScope.Only(quality);
        var skipped = quality.DataQualityCandidateList.Where(c => c.NonExecutableReason is not null).ToArray();
        Assert.NotEmpty(skipped);
        var binding = CreateBindingFixture();
        var workspace = Path.Combine(root, "Quality");
        async Task<string> Generate(string revision)
        {
            binding.BindingAnalysisList.Single().Id = revision;
            var bindingDir = Path.Combine(root, revision);
            TypedWorkspaceModelMapper.Create(binding, TransformBindingModels.LoadContract(), new MetaTransformBindingWorkspaceBinding(), bindingDir, "xml");
            quality.BindingAssessmentSourceList.Clear();
            quality.BindingAssessmentSourceList.Add(new() { Id = "binding", Workspace = "../" + revision, BindingAnalysisId = revision });
            var dir = workspace + revision;
            TypedWorkspaceModelMapper.Create(quality, MetaDataQualityModels.LoadContract(), new MetaDataQualityWorkspaceBinding(), dir, "xml");
            var pack = Path.Combine(root, revision + ".sql");
            new DataQualityToSqlConverter().Convert(dir, pack, null, source);
            return (await File.ReadAllTextAsync(pack)).Replace("[MetaDQ]", $"[{store}]", StringComparison.Ordinal)
                .Replace("N'MetaDQ'", $"N'{store}'", StringComparison.Ordinal);
        }
        async Task Deploy(string pack)
        {
            foreach (var batch in Regex.Split(pack, @"(?m)^GO\s*$").Where(b => !string.IsNullOrWhiteSpace(b))) await Execute(batch);
        }
        try
        {
            await Execute($"CREATE DATABASE [{source}];");
            await Execute($"ALTER DATABASE [{source}] SET READ_ONLY;");
            if (existingStore)
            {
                // Reproduce the earlier column constraint and the saved outcome it allowed.
                var previous = await Generate("previous");
                await Deploy(previous.Replace("Outside generation scope", "Awaiting promotion", StringComparison.Ordinal));
            }
            var pack = await Generate("first");
            await Deploy(pack);
            await Deploy(pack);
            var result = await Query($"EXEC [{store}].dbo.Diagnostics;");
            Assert.Equal(10, result.Tables.Count);
            var summary = Assert.Single(result.Tables[0].AsEnumerable());
            Assert.Equal("Available", summary["Binding evidence"]);
            foreach (var (column, expected) in new (string,int)[] { ("Assessed",5), ("Contract violations",5), ("Transforms with violations",2),
                         ("Assessment limitations",4), ("Transforms with limitations",3), ("Checks",0),
                         ("Check placements",0), ("Awaiting review",0), ("Marked no issue",0), ("Checks with execution errors",0) })
                Assert.Equal(expected, Convert.ToInt32(summary[column]));
            var outcomes = result.Tables[1].AsEnumerable().ToDictionary(r => (string)r["Transformation outcome"], r => (long)r["Transformations"]);
            Assert.Equal(3, outcomes.Count);
            Assert.Equal(1L,outcomes["Validated"]);
            Assert.Equal(1L,outcomes["Binding failed"]);
            Assert.Equal(3L,outcomes["Validation failed"]);
            Assert.Equal((long)summary["Assessed"],outcomes.Values.Sum());
            Assert.Empty(result.Tables[4].Rows);
            Assert.Empty(result.Tables[5].Rows);
            var transforms = result.Tables[6].AsEnumerable().ToDictionary(r => (string)r["TransformScriptId"]);
            Assert.Equal(5, transforms.Count);
            Assert.Equal("Binding failed", transforms["binding"]["Outcome"]);
            Assert.Equal("Validation failed", transforms["unresolved"]["Outcome"]);
            Assert.Equal(0L, transforms["unresolved"]["ContractViolations"]);
            var observations = result.Tables[7].AsEnumerable().ToDictionary(r => (string)r["ObservationId"]);
            Assert.Equal(binding.AssessmentObservationList.Count, observations.Count);
            foreach (var o in binding.AssessmentObservationList)
            {
                var row = observations[o.Id];
                Assert.Equal(o.TransformAssessment.TransformScriptName, row["Transform"]);
                Assert.Equal(o.TransformAssessment.MetaTransformScriptTransformScriptId, row["TransformScriptId"]);
                Assert.Equal(o.DiagnosticCode, row["DiagnosticCode"]);
                Assert.Equal(o.Explanation, row["Explanation"]);
                Assert.Equal(o.SiteId, row["SiteId"]);
                Assert.Equal((object?)o.MetaSchemaFieldId ?? DBNull.Value, row["FieldId"]);
                Assert.Equal((object?)o.MetaSchemaSchemaObjectId ?? DBNull.Value, row["SchemaObjectId"]);
                Assert.Equal((object?)o.MetaTransformScriptEntityId ?? DBNull.Value, row["ScriptEntityId"]);
            }
            Assert.Equal("128", observations["length"]["ObservedValue"]);
            Assert.Equal("10", observations["length"]["ExpectedValue"]);
            Assert.Equal("Integer digits exceed target", observations["integer-capacity"]["Category"]);
            Assert.Equal("Target contract violation", observations["integer-capacity"]["FindingClass"]);
            Assert.Equal("Write nullability unresolved", observations["nullability"]["Category"]);
            Assert.Equal("Validation limitation", observations["nullability"]["FindingClass"]);
            Assert.Equal(DBNull.Value, observations["blocked"]["ExpectedValue"]);
            var groups = result.Tables[2].AsEnumerable().ToDictionary(r => (r["Finding class"],r["Category"]));
            var expectedGroups = observations.Values.GroupBy(r => (r["FindingClass"],r["Category"])).ToArray();
            Assert.Equal(expectedGroups.Length, groups.Count);
            foreach (var group in expectedGroups)
            {
                Assert.Equal(group.LongCount(), groups[group.Key]["Findings"]);
                Assert.Equal(group.Select(r => r["TransformScriptId"]).Distinct().Count(), groups[group.Key]["Affected transformations"]);
            }
            var coverage = result.Tables[3].AsEnumerable().ToDictionary(r => (string)r["Generation outcome"]);
            Assert.Equal(skipped.Length, coverage["Cannot generate"]["Unique candidates"]);
            Assert.Equal(quality.DataQualityCandidateList.Count - skipped.Length, coverage["Outside generation scope"]["Unique candidates"]);
            var allCandidates = result.Tables[8].AsEnumerable().ToArray();
            foreach (var group in allCandidates.GroupBy(r => (string)r["GenerationOutcome"]))
            {
                Assert.Equal(group.Select(r => r["CandidateId"]).Distinct().Count(), coverage[group.Key]["Unique candidates"]);
                Assert.Equal(group.LongCount(r => !r.IsNull("Transform")), coverage[group.Key]["Transform placements"]);
            }
            Assert.Equal(quality.DataQualityCandidateList.Select(c => c.Id).Order(), allCandidates.Select(r => (string)r["CandidateId"]).Distinct().Order());
            foreach (var c in skipped)
                Assert.All(allCandidates.Where(r => (string)r["CandidateId"] == c.Id), r => Assert.Equal(c.NonExecutableReason,r["Reason"]));
            var focused = await Query($"EXEC [{store}].dbo.Dashboard @Transform=N'binding', @Details=1;");
            Assert.Empty(focused.Tables[1].Rows);
            Assert.Equal(1L, Assert.Single(focused.Tables[2].AsEnumerable())["Assessed"]);
            Assert.Equal("Binding failed", Assert.Single(focused.Tables[3].AsEnumerable())["Transformation outcome"]);
            Assert.Equal("Binding limitation", Assert.Single(focused.Tables[9].AsEnumerable())["FindingClass"]);
            await Execute($"EXEC [{store}].dbo.Run @SourceDatabaseName=N'{source}',@EmitResults=0;");
            var prior = summary["Assessment"];
            await Deploy(await Generate("second"));
            var history = await Query($"SELECT AssessmentId FROM [{store}].dbo.Assessment; SELECT AssessmentId FROM [{store}].dbo.RunLog; SELECT AssessmentId FROM [{store}].dbo.CheckSource;");
            Assert.Equal(existingStore ? 3 : 2, history.Tables[0].Rows.Count);
            Assert.Equal(prior, Assert.Single(history.Tables[1].AsEnumerable())["AssessmentId"]);
            Assert.NotEqual(prior, Assert.Single(history.Tables[2].AsEnumerable())["AssessmentId"]);
            await Deploy(pack);
            var restored = await Query($"EXEC [{store}].dbo.Diagnostics;");
            Assert.Equal(prior, Assert.Single(restored.Tables[0].AsEnumerable())["Assessment"]);
            if (existingStore)
            {
                var preserved = await Query($"""
                    SELECT c.CandidateId FROM [{store}].dbo.AssessmentCandidate c
                    JOIN [{store}].dbo.Assessment a ON a.AssessmentId=c.AssessmentId
                    WHERE a.BindingAnalysisId=N'previous' AND c.GenerationOutcome=N'Awaiting promotion';
                    """);
                Assert.Equal(quality.GenerationExclusions.Select(e => e.DataQualityCandidate.Id).Order(),
                    preserved.Tables[0].AsEnumerable().Select(r => (string)r["CandidateId"]).Order());
            }
        }
        finally
        {
            await Execute($"DROP DATABASE IF EXISTS [{store}]; DROP DATABASE IF EXISTS [{source}];");
            Directory.Delete(root, true);
        }
    }

    private static MetaTransformBindingModel CreateBindingFixture()
    {
        var b = MetaTransformBindingModel.CreateEmpty();
        var analysis = new BindingAnalysis { Id="first", TransformWorkspace="scripts", TransformFingerprint="x", TargetSchemaWorkspace="target",
            TargetSchemaFingerprint="y", DataTypeWorkspace="types", DataTypeFingerprint="z", ExecuteSystemName="source" };
        b.BindingAnalysisList.Add(analysis);
        foreach (var id in new[] { "valid","binding","mismatch","mixed","unresolved" })
            b.TransformAssessmentList.Add(new() { Id=id, MetaTransformScriptTransformScriptId=id, TransformScriptName="dbo."+id, BindingAnalysis=analysis });
        b.TransformAssessments["mixed"].TransformScriptName = b.TransformAssessments["mismatch"].TransformScriptName;
        var bound = new TransformBinding { Id="bound", MetaTransformScriptTransformScriptId="valid" };
        b.TransformBindingList.Add(bound);
        var validation = new Validation { Id="validated", TransformBinding=bound };
        b.ValidationList.Add(validation);
        b.TransformAssessments["valid"].Validation = validation;
        AssessmentObservation Observe(string transform,string id)
        {
            var o = new AssessmentObservation { Id=id, TransformAssessment=b.TransformAssessments[transform], DiagnosticCode="code-"+id,
                SiteId="site/"+id, Explanation="  Månad's evidence\nGO\nnext line  ", MetaSchemaFieldId=id=="blocked"?null:"fält",
                MetaSchemaSchemaObjectId="dbo.Säl", MetaTransformScriptEntityId="expression/"+id };
            b.AssessmentObservationList.Add(o);
            return o;
        }
        TargetContractViolation Violation(string transform,string id)
        {
            var v = new TargetContractViolation { Id=id, AssessmentObservation=Observe(transform,id) };
            b.TargetContractViolationList.Add(v);
            return v;
        }
        b.TargetLengthExceededList.Add(new() { Id="length",TargetContractViolation=Violation("mismatch","length"),InferredLength="128",TargetLength="10" });
        Violation("mismatch", "integer-capacity").AssessmentObservation.DiagnosticCode = "TargetColumnIntegralDigitsExceeded";
        var nullability = Observe("unresolved", "nullability");
        nullability.DiagnosticCode = "TargetWriteNullabilityNotResolved";
        b.ValidationLimitationList.Add(new() { Id = nullability.Id, AssessmentObservation = nullability });
        foreach (var (transform,id) in new[]{("mismatch","type1"),("mismatch","type2"),("mixed","type3")})
            b.TargetTypeMismatchList.Add(new() { Id=id,TargetContractViolation=Violation(transform,id),InferredMetaDataTypeId="text",ExpectedMetaDataTypeId="int" });
        b.BindingLimitationList.Add(new() { Id="blocked",AssessmentObservation=Observe("binding","blocked") });
        foreach (var transform in new[]{"mixed","unresolved"})
        {
            var l = new ValidationLimitation { Id=transform,AssessmentObservation=Observe(transform,transform) };
            b.ValidationLimitationList.Add(l);
            b.UnresolvedWriteTypeList.Add(new() { Id=transform,ValidationLimitation=l,ExpectedMetaDataTypeId="decimal" });
        }
        return b;
    }

    [Fact]
    public void GenerationRejectsAReplacedBindingAssessmentBeforeWritingThePack()
    {
        var root = Directory.CreateTempSubdirectory("dq-assessment-").FullName;
        try
        {
            var binding = MetaTransformBindingModel.CreateEmpty();
            binding.BindingAnalysisList.Add(new()
            {
                Id = "changed", TransformWorkspace = "scripts", TransformFingerprint = "1",
                TargetSchemaWorkspace = "target", TargetSchemaFingerprint = "2",
                DataTypeWorkspace = "types", DataTypeFingerprint = "3", ExecuteSystemName = "source"
            });
            TypedWorkspaceModelMapper.Create(binding, TransformBindingModels.LoadContract(),
                new MetaTransformBindingWorkspaceBinding(), Path.Combine(root, "Binding"), "xml");
            var quality = MetaDataQualityModel.CreateEmpty();
            quality.BindingAssessmentSourceList.Add(new() { Id = "binding", Workspace = "../Binding", BindingAnalysisId = "original" });
            var workspace = Path.Combine(root, "Quality");
            TypedWorkspaceModelMapper.Create(quality, MetaDataQualityModels.LoadContract(),
                new MetaDataQualityWorkspaceBinding(), workspace, "xml");
            var output = Path.Combine(root, "deploy.sql");
            Assert.Contains("replaced", Assert.Throws<InvalidOperationException>(() =>
                new DataQualityToSqlConverter().Convert(workspace, output)).Message);
            Assert.False(File.Exists(output));
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}
