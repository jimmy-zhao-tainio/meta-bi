using Meta.Integration;
using MetaBi.Tests.Common;
using MetaDataType.Core;
using MetaSchema;
using MetaSchema.Core;
using MetaTransform.Binding;
using MetaTransformScript.Sql;

namespace MetaDataQuality.Tests;

public sealed class BindingAssessmentTests
{
    [Fact]
    public async Task RejectedWritesRetainIndependentFindingsWithoutCreatingRuntimeChecks()
    {
        var root = Directory.CreateTempSubdirectory("meta-dq-assessment-");
        string PathOf(string name) => Path.Combine(root.FullName, name);
        try
        {
            var schema = MetaSchemaModel.CreateEmpty();
            var system = new MetaSchema.System { Id = "system", Name = "Example" };
            var dbo = new Schema { Id = "dbo", Name = "dbo", System = system };
            var destination = new SchemaObject { Id = "destination", Name = "Destination", Schema = dbo };
            schema.SystemList.Add(system);
            schema.SchemaList.Add(dbo);
            schema.SchemaObjectList.Add(destination);
            schema.TableList.Add(new Table { Id = "table", SchemaObject = destination });
            var types = MetaDataTypeWorkspaceProvider.GetDefaultWorkspace().DataTypeList
                .Where(t => t.DataTypeSystem.Name == "SqlServer").ToDictionary(t => t.Name);
            foreach (var (name, type) in new[] { ("Label", "varchar"), ("Amount", "bigint"), ("Other", "int") })
                schema.FieldList.Add(new Field { Id = "field-" + name, Name = name, MetaDataTypeId = types[type].Id,
                    Ordinal = (schema.FieldList.Count + 1).ToString(), SchemaObject = destination, IsNullable = "true" });
            schema.FieldDataTypeDetailList.Add(new FieldDataTypeDetail { Id = "length", Name = "Length",
                Value = "255", Field = schema.FieldList[0] });
            TypedWorkspaceModelMapper.Create(schema, MetaSchemaModels.CreateMetaSchemaModel(),
                new MetaSchemaWorkspaceBinding(), PathOf("schema"), "xml");
            var importer = new MetaTransformScriptSqlService();
            await importer.ImportFromSqlCodeToXmlWorkspaceAsync(
                "SELECT CAST('x' AS varchar(283)) AS Label, CAST(1 AS int) AS Amount, dbo.UnknownFunction(1) AS Other",
                "dbo.Destination", PathOf("scripts"), "dbo.Invalid");
            await importer.AddSqlCodeToWorkspaceAsync(
                "SELECT CAST('x' AS varchar(255)) AS Label, CAST(1 AS bigint) AS Amount, CAST(1 AS int) AS Other",
                "dbo.Destination", PathOf("scripts"), "dbo.Valid");
            BindToWorkspaceResult Bind(bool partial, string path) => new TransformBindingWorkspaceService()
                .BindValidatedToXmlWorkspace(PathOf("scripts"), [PathOf("schema")], PathOf("schema"),
                    "Example", "dbo", PathOf(path), allowPartial: partial);
            Assert.Throws<TransformBindingValidationException>(() => Bind(false, "strict"));
            Assert.False(Directory.Exists(PathOf("strict")));
            var result = Bind(true, "binding");
            Assert.Equal(1, result.SkippedTransformScriptCount);
            Assert.Single(result.Model.ValidationList);
            Assert.Equal(3, result.IssueCount);
            var saved = TransformBindingModels.LoadWorkspace(PathOf("binding"));
            var rejected = Assert.Single(saved.TransformAssessmentList, a => a.Validation is null);
            Assert.Equal("dbo.Invalid", rejected.TransformScriptName);
            var length = Assert.Single(saved.TargetLengthExceededList);
            Assert.Equal(("283", "255"), (length.InferredLength, length.TargetLength));
            var field = length.TargetContractViolation.AssessmentObservation;
            Assert.Same(rejected, field.TransformAssessment);
            Assert.Equal(destination.Id, field.MetaSchemaSchemaObjectId);
            Assert.Equal("field-Label", field.MetaSchemaFieldId);
            var scripts = MetaTransformScript.MetaTransformScriptInstance.LoadFromWorkspace(PathOf("scripts"));
            Assert.Contains(scripts.ScalarExpressionList, expression => expression.Id == field.MetaTransformScriptEntityId);
            var mismatch = Assert.Single(saved.TargetTypeMismatchList);
            Assert.Equal((types["int"].Id, types["bigint"].Id), (mismatch.InferredMetaDataTypeId, mismatch.ExpectedMetaDataTypeId));
            var untyped = Assert.Single(saved.UnresolvedWriteTypeList);
            Assert.Equal(types["int"].Id, untyped.ExpectedMetaDataTypeId);
            Assert.Equal("field-Other", untyped.ValidationLimitation.AssessmentObservation.MetaSchemaFieldId);
            Assert.Equal(result.ObjectIssues, TransformBindingPartialReportService.GetIssues(saved));

            var create = CliTestRunner.RunStandardCli("meta-data-quality",
                $"from-transform-workspace --transform-workspace \"{PathOf("scripts")}\" --binding-workspace \"{PathOf("binding")}\" --output-xml \"{PathOf("quality")}\"");
            Assert.True(create.ExitCode == 0, create.Output);
            var inspect = CliTestRunner.RunStandardCli("meta-data-quality", $"inspect --workspace \"{PathOf("quality")}\" --show-cases");
            Assert.True(inspect.ExitCode == 0, inspect.Output);
            Assert.Contains("Views ready to create: 0", inspect.Output);
            Assert.Contains("Transforms assessed: 2", inspect.Output);
            Assert.Contains("Target contract violations: 2", inspect.Output);
            Assert.Contains("Assessment limitations: 1", inspect.Output);
            Assert.Contains("field-Label", inspect.Output);
            Assert.Contains("283", inspect.Output);
            Assert.Contains("255", inspect.Output);
            var promote = CliTestRunner.RunStandardCli("meta-data-quality", $"promote --workspace \"{PathOf("quality")}\" --all");
            Assert.True(promote.ExitCode == 0, promote.Output);
            var generated = new MetaConvert.DataQualityToSql.DataQualityToSqlConverter().Convert(PathOf("quality"), PathOf("checks.sql"));
            Assert.Equal(0, generated.CandidateViewCount);

            var rerun = Bind(true, "second");
            Assert.NotEqual(saved.BindingAnalysisList.Single().Id, rerun.Model.BindingAnalysisList.Single().Id);
            Assert.Equal(saved.AssessmentObservationList.Select(o => o.Id).Order(), rerun.Model.AssessmentObservationList.Select(o => o.Id).Order());
            Directory.Move(PathOf("binding"), PathOf("original"));
            Directory.Move(PathOf("second"), PathOf("binding"));
            var stale = CliTestRunner.RunStandardCli("meta-data-quality", $"inspect --workspace \"{PathOf("quality")}\"");
            Assert.NotEqual(0, stale.ExitCode);
            Assert.Contains("replaced", stale.Output);

            await importer.AddSqlCodeToWorkspaceAsync("SELECT 1 AS Other", "dbo.Destination", PathOf("scripts"), "dbo.Later");
            var changedInput = Assert.Throws<InvalidOperationException>(() => new Core.MetaDataQualityWorkspaceService()
                .CreateFromTransformWorkspace(PathOf("scripts"), PathOf("binding")));
            Assert.Contains("different transform workspace or revision", changedInput.Message);
        }
        finally { root.Delete(recursive: true); }
    }
}
