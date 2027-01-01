using Meta.Integration;
using Meta.Operations.Domain;
using Meta.TypedModels;
using MetaAnalytics;
using MetaAnalytics.Script;
using MetaBi.Tests.Common;
using MetaConvert.AnalyticsToMultiDimensional;
using MetaWeave.Core;
using MetaWeaveScript.Execution;
using AnalyticsAttribute = MetaAnalytics.Attribute;
using AnalyticsMeasure = MetaAnalytics.Measure;
using AnalyticsSecurityRole = MetaAnalytics.SecurityRole;
using AnalyticsTable = MetaAnalytics.Table;

namespace MetaMultiDimensional.Tests;

public sealed class AnalyticsToMultiDimensionalConverterTests
{
    [Fact]
    public void CubeBindingSuppliesIdentitiesAndEditableMdxSuppliesTheCalculationAndSet()
    {
        var source = CreateKeyedAnalyticsModel();
        var binding = new MetaWeaveScriptExecutionService().ExecuteDirection(
            LoadSanctionedDirection(),
            new MetaAnalyticsWorkspaceBinding().Write(source, MetaAnalytics.Core.AnalyticsModels.LoadContract()),
            new MetaMultiDimensionalWorkspaceBinding().Write(MetaMultiDimensionalModel.CreateEmpty(),
                Core.MultiDimensionalModels.LoadContract()), includeRelationOutputs: true);
        Assert.True(binding.IsSuccess, FormatIssues(binding));
        var cube = new MetaMultiDimensionalWorkspaceBinding().Read(binding.OutputWorkspace!);
        Assert.Empty(cube.NamedSetList);
        Assert.Empty(cube.MdxCalculationList);
        Assert.Equal("date-score:peers", Assert.Single(binding.RelationOutputs["DynamicSet"].Rows).Values[0].StringValue);
        Assert.Contains(binding.RelationOutputs["CalculatedMember"].Rows, row => row.Values[0].StringValue == "sum");

        var builder = new MeasureMdx(source);
        var set = builder.NamedSet("date-score:peers");
        Assert.Single(set.ExistingOperationList);
        var graph = builder.Calculation("sum");
        Assert.Single(graph.MemberCalculationList);
        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal(Assert.Single(target.NamedSetList).Expression, MetaAnalyticsMdx.MdxSyntax.Write(set));
        Assert.Equal(target.MdxCalculations["sum"].Expression + ";", MetaAnalyticsMdx.MdxSyntax.Write(graph));
        Assert.Single(graph.IdentifierList, x => x.Name == "Date Score").Name = "Mått ]";
        Assert.Contains("Sum([__MetaKeyedPeers_date-score], [Measures].[Mått ]]])",
            MetaAnalyticsMdx.MdxSyntax.Write(graph));
        Assert.DoesNotContain("Mått", MetaAnalyticsMdx.MdxSyntax.Write(builder.Calculation("sum")));
    }

    [Fact]
    public void AnUnrelatedReportDimensionNeverBecomesTheGrainOfTheMeasureGroup()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(source, """
            model Ledger
            stored {
                domain Region(key code: Int32)
                source Entry(key serial: Int64, value: Int32)
                amount = sum(Entry.value)
            }

            role place: Region
            input amount: Number
            show amount by place
            apply place independent
            """);
        var graph = new MetaAnalyticsWorkspaceBinding().Write(source, MetaAnalytics.Core.AnalyticsModels.LoadContract());
        var projected = AnalysisConversion.Project(graph);
        var cube = AnalyticsToMultiDimensionalConverter.Convert(new MetaAnalyticsWorkspaceBinding().Read(projected.Measures));
        var usage = Assert.Single(cube.DimensionUsageList);
        Assert.Equal("Entry", usage.MeasureGroup.Name);
        Assert.Equal("Entry", usage.CubeDimension.Dimension.SourceName);
        Assert.Equal("serial", usage.FactKeySourceName);
        Assert.Equal("meta:type:Int64", usage.GranularityAttribute!.DataTypeId);
        Assert.Equal("false", usage.GranularityAttribute.AttributeHierarchyVisible);
        Assert.Contains(cube.CubeDimensionList, d => d.Name == "Region");
    }

    [Fact]
    public void NullableSumsPreserveAbsenceWhetherReferencedOrExposedAlone()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(source, """
            model Stock
            stored {
                domain Places(key PlaceKey: Int32)
                role place: Places
                source balances(key id: Int32, location: Places, quantity: Int64?) by place = location
                published = sum(known(balances.quantity))
                operand = sum(known(balances.quantity))
                doubled = operand + operand
            }
            """);
        var cube = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal("Preserve", cube.MeasureList.Single(m => m.Name == "published").NullProcessing);
        Assert.Equal("Preserve", cube.MeasureList.Single(m => m.Name == "operand").NullProcessing);
    }

    [Fact]
    public void SelectedRolesRankAndReadSeparateMeasuresWithMissingScoresLast()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        script.ImportApplication(model, """
            model Work
            stored {
                domain Zones(key Code: Int32)
                role zone: Zones
                source jobs(key id: Int64, zoneId: Zones, units: Int64, cost: Int64) by zone = zoneId
                volume = sum(jobs.units)
                expense = sum(jobs.cost)
            }
            """, """
            model Work
            input volume: Number
            role area: Zones
            admitted = top 2 area by volume with ties
            typicalCost = mean(expense by area in admitted)
            """);
        var target = AnalyticsToMultiDimensionalConverter.Convert(model);
        var set = Assert.Single(target.NamedSetList);
        Assert.Equal("EXISTING [Zones].[Code].[Code].Members", set.Expression);
        var expression = Assert.Single(target.MdxCalculationList).Expression;
        Assert.Contains($"Avg(Filter([{set.Name}]", expression);
        Assert.Contains($"NonEmpty([{set.Name}], {{[Measures].[volume]}})", expression);
        Assert.Contains("<= 2)), [Measures].[expense])", expression);
    }

    [Fact]
    public void SelectedScopeCannotSumMemberRatiosToStandInForACalculatedTotal()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var script = new AnalyticsScriptService();
        script.ImportApplication(model, """
            model Work
            stored {
                domain Zones(key Code: Int32)
                role zone: Zones
                source jobs(key id: Int64, zoneId: Zones, units: Int64, cost: Int64) by zone = zoneId
                volume = sum(jobs.units)
                expense = sum(jobs.cost)
            }
            """, """
            model Work
            role area: Zones
            ratio = expense / volume
            combined = ratio[area: selected]
            """);
        // The script can express the request by selecting both additive
        // operands, then dividing once. Verify the actual projected graph.
        var binding = new MetaAnalyticsWorkspaceBinding();
        var projected = binding.Read(AnalysisConversion.ForConversion(
            binding.Write(model, MetaAnalytics.Core.AnalyticsModels.LoadContract())));
        var combined = projected.RatioMeasureList.Single(r => r.Measure.Name == "combined");
        var components = projected.SelectedRoleMeasureList.Select(x => x.RoleReading)
            .ToDictionary(r => r.Measure, r => r.SourceMeasure.Name);
        Assert.Equal("expense", components[combined.NumeratorMeasure]);
        Assert.Equal("volume", components[combined.DenominatorMeasure]);
        var target = AnalyticsToMultiDimensionalConverter.Convert(projected);
        var expression = target.MdxCalculationList.Single(c => c.Name == "[Measures].[combined]").Expression;
        Assert.Contains($"Divide([Measures].[{combined.NumeratorMeasure.Name}], [Measures].[{combined.DenominatorMeasure.Name}])", expression);

        // A hand-authored model can still request a sum of already-computed
        // ratios. The target must reject that graph.
        var selected = projected.RoleReadingList.Single(r => r.Measure == combined.NumeratorMeasure);
        selected.SourceMeasure = projected.MeasureList.Single(m => m.Name == "ratio");
        var failure = Assert.Throws<InvalidOperationException>(() => AnalyticsToMultiDimensionalConverter.Convert(projected));
        Assert.Contains("RoleReadingInvalid", failure.Message);
    }

    [Fact]
    public void Changes_SeparatesChangeInMarginFromRatioOfChangesInMdx()
    {
        var source = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportFile(source, Path.Combine(CliTestRunner.FindRepositoryRoot(),
            "MetaAnalytics", "Script", "Examples", "Closed", "Changes.mas"));
        var members = AnalyticsToMultiDimensionalConverter.Convert(source).MdxCalculationList;
        string Mdx(string name) => Assert.IsType<string>(Assert.Single(members, m => m.Name == $"[Measures].[{name}]").Expression);
        const string days = "Descendants(Ancestor(ClosingPeriod([Dates].[fiscal].[Day], [Dates].[fiscal].CurrentMember), " +
            "[Dates].[fiscal].[Month]).Lead(-1), [Dates].[fiscal].[Day])";
        const string revenue = $"Sum({days}, [Measures].[revenue])";
        const string profit = $"{revenue} - Sum({days}, [Measures].[cost])";

        var margin = Assert.Single(members, m => m.Expression?.Contains("Divide([Measures].[profit], [Measures].[revenue])") == true);
        var priorProfit = Assert.Single(members, m => m.Name.StartsWith("[Measures].[__MetaWindow_", StringComparison.Ordinal));
        Assert.Contains($"{margin.Name} - [Measures].[marginChange (1)]", Mdx("marginChange"));
        Assert.Contains(profit, priorProfit.Expression);
        Assert.Contains($"Divide({priorProfit.Name}, {revenue})", Mdx("marginChange (1)"));

        Assert.Contains("Divide([Measures].[incrementalMargin (1)], [Measures].[incrementalMargin (3)])", Mdx("incrementalMargin"));
        Assert.Contains("[Measures].[profit] - [Measures].[incrementalMargin (2)]", Mdx("incrementalMargin (1)"));
        Assert.Contains(profit, Mdx("incrementalMargin (2)"));
        Assert.Contains("[Measures].[revenue] - [Measures].[incrementalMargin (4)]", Mdx("incrementalMargin (3)"));
        Assert.Contains(revenue, Mdx("incrementalMargin (4)"));
    }

    [Fact]
    public void KeyedSum_PreviousContractIsRejectedWithoutChangingTheWorkspace()
    {
        var source = new MetaAnalyticsWorkspaceBinding().Write(CreateConvertibleAnalyticsModel(),
            MetaAnalytics.Core.AnalyticsModels.LoadContract());
        AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal(1, source.Model.Entities.RemoveAll(e => e.Name == nameof(KeyedMeasureSum)));
        var before = source.Clone();
        var error = Assert.Throws<InvalidOperationException>(() => AnalyticsToMultiDimensionalConverter.Convert(source));
        Assert.Contains("current MetaAnalytics model contract", error.Message);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, source));
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void PersistedAnalyticsReadRole_ConvertsToNativeAllowedReadAccess()
    {
        var root = Path.Combine(Path.GetTempPath(), "MetaMultiDimensional.Tests", Guid.NewGuid().ToString("N"));
        try
        {
            var input = Path.Combine(root, "analytics");
            var output = Path.Combine(root, "multidimensional");
            TypedWorkspaceModelMapper.Create(CreateConvertibleAnalyticsModel(),
                MetaAnalytics.Core.AnalyticsModels.LoadContract(), new MetaAnalyticsWorkspaceBinding(), input, "xml");
            var result = CliTestRunner.RunStandardCli("meta-convert",
                $"analytics-to-multi-dimensional --workspace \"{input}\" --output-xml \"{output}\"");
            Assert.True(result.ExitCode == 0, result.Output);
            var converted = TypedWorkspaceModelMapper.Load(output, new MetaMultiDimensionalWorkspaceBinding());
            Assert.Equal("Allowed", Assert.Single(converted.SecurityRoleList).Permission);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task SanctionedWeave_MatchesEstablishedConverter_AndExercisesEveryPopulation()
    {
        var source = CreateConvertibleAnalyticsModel();
        // Use IDs that spell different choices to catch ID-based dispatch.
        source.RelationshipKinds["Regular"].Id = "Referenced";
        source.AttributeRelationshipTypes["Rigid"].Id = "Flexible";
        source.ModelPermissions["Read"].Id = "None";
        var expected = TypedWorkspaceModelMapper.ToInMemoryWorkspace(
            AnalyticsToMultiDimensionalCSharpReference.Convert(source), global::MetaMultiDimensional.Core.MultiDimensionalModels.LoadContract(), new global::MetaMultiDimensional.MetaMultiDimensionalWorkspaceBinding());
        var progress = new List<MetaWeaveScriptExecutionProgress>();
        var converted = TypedWorkspaceModelMapper.ToInMemoryWorkspace(
            AnalyticsToMultiDimensionalConverter.Convert(source, progress.Add), global::MetaMultiDimensional.Core.MultiDimensionalModels.LoadContract(), new global::MetaMultiDimensional.MetaMultiDimensionalWorkspaceBinding());

        var actual = await ExecuteSanctionedWeaveAsync(source);

        Assert.True(actual.IsSuccess, FormatIssues(actual));
        var output = Assert.IsType<InMemoryWorkspace>(actual.OutputWorkspace);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, converted));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, output));
        Assert.Equal(progress[^1].TotalTaskCount, progress[^1].CompletedTaskCount);
        foreach (var targetEntity in LoadSanctionedDirection().Transformations
                     .Select(transformation => transformation.TargetEntityName)
                     .Where(name => name is not ("NamedSet" or "MdxCalculation")))
        {
            Assert.True(
                output.Instance.RecordsByEntity.TryGetValue(targetEntity, out var records) && records.Count > 0,
                $"Transformation target '{targetEntity}' produced no witness rows.");
        }
    }

    [Fact]
    public void Convert_CopiesCommonAnalyticsIntent_ToMultidimensionalWorkspace()
    {
        var converted = AnalyticsToMultiDimensionalConverter.Convert(CreateConvertibleAnalyticsModel());

        var cube = Assert.Single(converted.CubeList);
        var dateDimension = Assert.Single(converted.DimensionList, row => row.Id == "Date");
        var salesGroup = Assert.Single(converted.MeasureGroupList, row => row.Id == "Sales:measure-group");
        var salesAmount = Assert.Single(converted.MeasureList, row => row.Id == "SalesAmount");
        var usage = Assert.Single(converted.DimensionUsageList);

        Assert.Equal("Commerce", cube.Name);
        Assert.Equal("Date", dateDimension.Name);
        Assert.Same(salesGroup, salesAmount.MeasureGroup);
        Assert.Same(salesGroup, usage.MeasureGroup);
        Assert.Equal("SalesAmount", salesAmount.SourceName);
        Assert.Equal("Sum", salesAmount.AggregateFunction);
        Assert.Null(usage.RoleName);
    }

    private static MetaAnalyticsModel CreateKeyedAnalyticsModel()
    {
        var source = CreateConvertibleAnalyticsModel();
        var input = Assert.Single(source.MeasureList);
        var relationship = Assert.Single(source.RelationshipList);
        relationship.FromAttribute.SourceName = relationship.ToAttribute.SourceName ?? relationship.ToAttribute.Name;
        var score = new AnalyticsMeasure { Id = "score", Name = "Date Score", Table = input.Table };
        var sum = new AnalyticsMeasure { Id = "sum", Name = "Sum of Date Scores", Table = input.Table };
        var average = new AnalyticsMeasure { Id = "average", Name = "Mean Date Score", Table = input.Table };
        var rank = new AnalyticsMeasure { Id = "rank", Name = "Date Rank", Table = input.Table };
        source.MeasureList.AddRange([score, sum, average, rank]);
        var definition = new KeyedMeasure
        {
            Id = "date-score",
            Measure = score,
            SourceMeasure = input,
            Relationship = relationship,
        };
        source.KeyedMeasures.Add(definition);
        source.KeyedMeasureSums.Add(new() { Id = "date-sum", Measure = sum, KeyedMeasure = definition });
        source.KeyedMeasureAverages.Add(new() { Id = "date-mean", Measure = average, KeyedMeasure = definition });
        source.KeyedMeasureRanks.Add(new() { Id = "date-rank", Measure = rank, KeyedMeasure = definition });
        return source;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("meta:type:Int32")]
    [InlineData("meta:type:Int64")]
    public void SanctionedWeave_UsesOneScoreAndDynamicPeerSetForKeyedCalculations(string? distinctKeyType)
    {
        var source = CreateKeyedAnalyticsModel();
        if (distinctKeyType != null)
            UseDistinctCustomerCount(source, distinctKeyType, nullable: false);

        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        var measure = Assert.Single(target.MeasureList);
        if (distinctKeyType == null)
        {
            Assert.Equal("Sum", measure.AggregateFunction);
            Assert.Equal("Preserve", measure.NullProcessing);
        }
        else
        {
            Assert.Equal("DistinctCount", measure.AggregateFunction);
            Assert.Equal(distinctKeyType, measure.DataTypeId);
            Assert.Equal("CustomerKey", measure.SourceName);
            Assert.Contains("[Measures].[Distinct Customers]", target.MdxCalculations["score"].Expression);
        }
        var peers = Assert.Single(target.NamedSetList);
        Assert.Equal("true", peers.IsDynamic);
        Assert.Equal("EXISTING [Date].[DateKey].[DateKey].MEMBERS", peers.Expression);
        Assert.Contains("Count(Exists(", target.MdxCalculations["score"].Expression);
        Assert.Contains("Sum([__MetaKeyedPeers_date-score], [Measures].[Date Score])", target.MdxCalculations["sum"].Expression);
        Assert.Contains("Avg([__MetaKeyedPeers_date-score], [Measures].[Date Score])", target.MdxCalculations["average"].Expression);
        Assert.Contains("NonEmpty([__MetaKeyedPeers_date-score], {[Measures].[Date Score]})", target.MdxCalculations["rank"].Expression);
    }

    [Fact]
    public async Task SanctionedWeave_RejectsKeyedSumOnAnotherTable()
    {
        var source = CreateKeyedAnalyticsModel();
        var sum = Assert.Single(source.KeyedMeasureSumList);
        sum.Measure.Table = sum.KeyedMeasure.Relationship.ToTable;

        var result = await ExecuteSanctionedWeaveAsync(source);
        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        Assert.Contains(result.Issues, issue => issue.Code == "KeyedMeasureBindingInvalid");
    }

    [Theory]
    [InlineData("meta:type:Int64", true)]
    [InlineData("meta:type:Decimal", false)]
    public async Task SanctionedWeave_RejectsUnsupportedKeyedDistinctCount(string type, bool nullable)
    {
        var source = CreateKeyedAnalyticsModel();
        UseDistinctCustomerCount(source, type, nullable);

        var result = await ExecuteSanctionedWeaveAsync(source);
        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        Assert.Contains(result.Issues, issue => issue.Code == "KeyedCubeSourceMeasureUnsupported");
    }

    private static void UseDistinctCustomerCount(MetaAnalyticsModel source, string type, bool nullable)
    {
        var input = Assert.Single(source.KeyedMeasureList).SourceMeasure;
        var column = Assert.IsType<AnalyticsAttribute>(input.SourceAttribute);
        column.Name = "CustomerKey";
        column.IsNullable = nullable ? "true" : "false";
        column.DataTypeId = input.DataTypeId = type;
        input.Name = "Distinct Customers";
        SetAggregateFunctionType(source, Assert.IsType<AggregateFunction>(input.AggregateFunction), typeof(DistinctCountAggregateFunction));
    }

    [Theory]
    [InlineData(typeof(SumAggregateFunction), "Sum")]
    [InlineData(typeof(AverageAggregateFunction), "Average")]
    [InlineData(typeof(CountAggregateFunction), "Count")]
    [InlineData(typeof(DistinctCountAggregateFunction), "DistinctCount")]
    [InlineData(typeof(MinimumAggregateFunction), "Min")]
    [InlineData(typeof(MaximumAggregateFunction), "Max")]
    public void Convert_ProjectsEveryNeutralBaseMeasureAggregate(
        Type aggregateFunctionType,
        string targetFunction)
    {
        var source = CreateConvertibleAnalyticsModel();
        SetAggregateFunctionType(source, Assert.IsType<AggregateFunction>(source.MeasureList.Single().AggregateFunction), aggregateFunctionType);

        var expected = AnalyticsToMultiDimensionalCSharpReference.Convert(source);
        var converted = AnalyticsToMultiDimensionalConverter.Convert(source);

        Assert.Equal(targetFunction, expected.MeasureList.Single().AggregateFunction);
        Assert.Equal(targetFunction, converted.MeasureList.Single().AggregateFunction);
    }

    [Fact]
    public void Convert_RejectsTabularSpecificSecurityClearly()
    {
        var source = CreateConvertibleAnalyticsModel();
        var role = source.SecurityRoleList.Single();
        var sales = source.TableList.Single(row => row.Id == "Sales");
        source.TablePermissionList.Add(new TablePermission
        {
            Id = "SalesTablePermission",
            SecurityRole = role,
            Table = sales,
            MetadataPermission = source.MetadataPermissions["None"],
        });

        var ex = Assert.Throws<InvalidOperationException>(() => AnalyticsToMultiDimensionalConverter.Convert(source));
        Assert.Contains("row/object security", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SanctionedWeave_RejectsTabularSpecificSecurityClearly()
    {
        var source = CreateConvertibleAnalyticsModel();
        source.TablePermissionList.Add(new TablePermission
        {
            Id = "SalesTablePermission",
            SecurityRole = source.SecurityRoleList.Single(),
            Table = source.TableList.Single(row => row.Id == "Sales"),
            MetadataPermission = source.MetadataPermissions["None"],
        });

        var result = await ExecuteSanctionedWeaveAsync(source);

        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        var issue = Assert.Single(result.Issues);
        Assert.Equal("UnsupportedSecurity", issue.Code);
        Assert.Equal("UnsupportedSecurity", issue.RequirementName);
        Assert.Contains("row/object security", issue.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(false, "VariantCount=NULL")]
    [InlineData(true, "VariantCount=2")]
    public async Task SanctionedWeave_RejectsInvalidAggregateFunctionUnion(
        bool addOverlappingVariant,
        string expectedEvidence)
    {
        var source = CreateConvertibleAnalyticsModel();
        var aggregateFunction = Assert.IsType<AggregateFunction>(source.MeasureList.Single().AggregateFunction);
        if (addOverlappingVariant)
        {
            source.AverageAggregateFunctionList.Add(new AverageAggregateFunction
            {
                Id = aggregateFunction.Id + ":average-type",
                AggregateFunction = aggregateFunction,
            });
        }
        else
        {
            source.SumAggregateFunctionList.Clear();
        }

        var result = await ExecuteSanctionedWeaveAsync(source);

        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        var issue = Assert.Single(result.Issues);
        Assert.Equal("MeasureAggregateFunctionInvalid", issue.Code);
        Assert.Equal("MeasureAggregateFunction", issue.RequirementName);
        Assert.Contains(expectedEvidence, issue.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SanctionedWeave_ComposesArithmeticAndRatioAndRejectsCycles(bool cycle)
    {
        var source = CreateConvertibleAnalyticsModel();
        var operand = Assert.Single(source.MeasureList);
        var ratio = new AnalyticsMeasure { Id = "a-ratio", Name = "Sales Ratio", Table = operand.Table };
        var delta = new AnalyticsMeasure { Id = "z-delta", Name = "Sales Delta", Table = operand.Table };
        source.MeasureList.AddRange([ratio, delta]);
        source.MeasureArithmetics.Add(new()
        {
            Id = "delta",
            Measure = delta,
            LeftMeasure = cycle ? ratio : operand,
            RightMeasure = operand,
            ArithmeticOperation = source.ArithmeticOperations["Subtract"],
            MissingOperandPolicy = source.MissingOperandPolicys["Propagate"],
        });
        source.RatioMeasures.Add(new RatioMeasure
        {
            Id = "ratio",
            Measure = ratio,
            NumeratorMeasure = delta,
            DenominatorMeasure = operand,
        });

        var result = await ExecuteSanctionedWeaveAsync(source);
        if (cycle)
        {
            Assert.False(result.IsSuccess);
            Assert.Null(result.OutputWorkspace);
            Assert.Contains(result.Issues, issue => issue.Code == "MeasureDependencyCycle");
            return;
        }

        Assert.True(result.IsSuccess, FormatIssues(result));
        var cube = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal("Preserve", Assert.Single(cube.MeasureList).NullProcessing);
        Assert.Contains("IsEmpty([Measures].[Sales Amount])", cube.MdxCalculations[delta.Id].Expression);
        Assert.Contains("Divide([Measures].[Sales Delta], [Measures].[Sales Amount])", cube.MdxCalculations[ratio.Id].Expression);
    }

    [Fact]
    public void SanctionedWeave_ExcludesExplicitFilterPathsFromDefaultCubeUsages()
    {
        var source = CreateConvertibleAnalyticsModel();
        var relationship = Assert.Single(source.RelationshipList);
        relationship.ExplicitFilterPath = source.ExplicitFilterPaths["explicit"];

        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Empty(target.DimensionUsageList);
        Assert.Single(target.CubeDimensionList);
    }

    private static MetaAnalyticsModel CalendarWithCalculatedInputs()
    {
        var source = CreateConvertibleAnalyticsModel();
        var sales = Assert.Single(source.MeasureList);
        var relationship = Assert.Single(source.RelationshipList);
        relationship.FromAttribute.DataTypeId = relationship.ToAttribute.DataTypeId = "meta:type:DateTime";
        var hierarchy = Assert.Single(source.HierarchyList);
        hierarchy.HierarchyKind = source.HierarchyKinds["Natural"];
        var period = Assert.Single(source.HierarchyLevelList);
        var day = Add(source.HierarchyLevelList, new HierarchyLevel
        {
            Id = "DateLevel", Hierarchy = hierarchy, Attribute = relationship.ToAttribute, Name = "Day", Ordinal = "20",
        });
        var window = Add(source.CalendarWindowList, new CalendarWindow { Id = "annual", DayLevel = day });
        source.CalendarToDates.Add(new() { Id = "year-to-date", CalendarWindow = window, PeriodLevel = period });
        source.CalendarResults.Add(new() { Id = "Total" });
        source.CalendarTotals.Add(new() { Id = "Total", CalendarResult = source.CalendarResults["Total"] });

        AnalyticsMeasure Named(string id, bool hidden = false) => Add(source.MeasureList,
            new AnalyticsMeasure { Id = id, Name = id, Table = sales.Table, IsHidden = hidden ? "true" : null });
        var units = Named("Quantity");
        units.SourceAttribute = Add(source.AttributeList, new AnalyticsAttribute
        {
            Id = "qty", Table = sales.Table, Name = "Quantity", Ordinal = "30", DataTypeId = "meta:type:Int64",
        });
        units.AggregateFunction = Add(source.AggregateFunctionList, new AggregateFunction { Id = "quantity" });
        source.SumAggregateFunctions.Add(new() { Id = "quantity", AggregateFunction = units.AggregateFunction });
        var ratio = Named("Price");
        source.RatioMeasures.Add(new() { Id = "price", Measure = ratio, NumeratorMeasure = sales, DenominatorMeasure = units });

        var raw = Named("Customers count (1)", true);
        raw.SourceAttribute = Add(source.AttributeList, new AnalyticsAttribute
        {
            Id = "key", Table = sales.Table, Name = "CustomerKey", Ordinal = "40", DataTypeId = "meta:type:Int64", IsNullable = "false",
        });
        raw.AggregateFunction = Add(source.AggregateFunctionList, new AggregateFunction { Id = "distinct" });
        source.DistinctCountAggregateFunctions.Add(new() { Id = "distinct", AggregateFunction = raw.AggregateFunction });
        var zero = Named("Zero", true);
        source.MeasureConstants.Add(new() { Id = "zero", Measure = zero, IntegerValue = "0" });
        var customers = Named("Customers");
        source.ArithmeticOperations.Add(new() { Id = "count-add" });
        source.Additions.Add(new() { Id = "count-add", ArithmeticOperation = source.ArithmeticOperations["count-add"] });
        source.MissingOperandPolicys.Add(new() { Id = "empty-zero" });
        source.TreatMissingOperandsAsZeros.Add(new() { Id = "empty-zero", MissingOperandPolicy = source.MissingOperandPolicys["empty-zero"] });
        source.MeasureArithmetics.Add(new()
        {
            Id = "count", Measure = customers, LeftMeasure = raw, RightMeasure = zero,
            ArithmeticOperation = source.ArithmeticOperations["count-add"], MissingOperandPolicy = source.MissingOperandPolicys["empty-zero"],
        });
        var nested = Named("Relative");
        source.RatioMeasures.Add(new() { Id = "relative", Measure = nested, NumeratorMeasure = ratio, DenominatorMeasure = customers });
        foreach (var input in new[] { ratio, customers, nested })
            source.CalendarMeasures.Add(new()
            {
                Id = input.Id, Measure = Named(input.Name + " YTD"), SourceMeasure = input,
                CalendarWindow = window, CalendarResult = source.CalendarResults["Total"], Relationship = relationship,
            });

        return source;
    }

    [Fact]
    public void SanctionedWeave_ReevaluatesTheRatioAndDistinctCountOverTheWholeWindow()
    {
        var target = AnalyticsToMultiDimensionalConverter.Convert(CalendarWithCalculatedInputs());
        var price = target.MdxCalculations["Price YTD"].Expression;
        Assert.Contains("Divide(Sum(PeriodsToDate(", price);
        Assert.Contains(", [Measures].[Sales Amount]), Sum(PeriodsToDate(", price);
        Assert.Contains(", [Measures].[Quantity])", price);
        var count = target.MdxCalculations["Customers YTD"].Expression;
        Assert.Contains("IIF(Count(PeriodsToDate(", count);
        Assert.Contains("= 0, NULL, CoalesceEmpty(Aggregate(", count);
        Assert.Contains("CoalesceEmpty(Aggregate(PeriodsToDate(", count);
        var physical = target.Measures["Customers count (1)"].Name;
        Assert.Equal("Customers count _1_", physical);
        Assert.Contains($", [Measures].[{physical}]), 0)", count);
        Assert.Contains($"CoalesceEmpty([Measures].[{physical}], 0)", target.MdxCalculations["Customers"].Expression);

        var relative = target.MdxCalculations["Relative YTD"].Expression;
        var helpers = target.MdxCalculationList.Where(m => m.Name.StartsWith("[Measures].[__MetaWindow_", StringComparison.Ordinal)).ToArray();
        Assert.Equal(2, helpers.Length);
        Assert.All(helpers, m =>
        {
            Assert.Contains(m.Name, relative);
            Assert.Contains("VISIBLE = 0", m.Expression);
            Assert.Contains("PeriodsToDate(", m.Expression);
        });
        Assert.Contains("Divide([Measures].[Price], [Measures].[Customers])", target.MdxCalculations["Relative"].Expression);
    }

    [Theory]
    [InlineData("CalendarScalarBindingUnsupported")]
    [InlineData("HiddenMeasureCollision")]
    [InlineData("CalendarHelperCollision")]
    public async Task SanctionedWeave_RejectsAmbiguousOrUnsupportedCalendarPlans(string code)
    {
        var source = CalendarWithCalculatedInputs();
        if (code == "CalendarScalarBindingUnsupported")
            source.Attributes["key"].IsNullable = "true";
        else
            source.Measures["Zero"].Name = code == "HiddenMeasureCollision"
                ? "Customers count _1_"
                : "__MetaWindow_12_Relative YTD_Price";

        var result = await ExecuteSanctionedWeaveAsync(source);
        Assert.False(result.IsSuccess);
        Assert.Null(result.OutputWorkspace);
        Assert.Contains(result.Issues, issue => issue.Code == code);
    }

    [Fact]
    public void SanctionedWeave_MapsCorrespondingDayByItsPositionAndKeepsEmptyObservations()
    {
        var source = CreateConvertibleAnalyticsModel();
        var sales = Assert.Single(source.MeasureList);
        var relationship = Assert.Single(source.RelationshipList);
        relationship.FromAttribute.DataTypeId = relationship.ToAttribute.DataTypeId = "meta:type:DateTime";
        var hierarchy = Assert.Single(source.HierarchyList);
        hierarchy.HierarchyKind = source.HierarchyKinds["Natural"];
        var period = Assert.Single(source.HierarchyLevelList);
        var day = new HierarchyLevel
        {
            Id = "DateLevel", Hierarchy = hierarchy, Attribute = relationship.ToAttribute, Name = "Day", Ordinal = "20",
        };
        source.HierarchyLevels.Add(day);
        var window = new CalendarWindow { Id = "position", DayLevel = day };
        source.CalendarWindows.Add(window);
        source.CalendarPeriods.Add(new()
        {
            Id = "prior-position", CalendarWindow = window, PeriodLevel = period,
            Offset = "-1", CalendarDaySelection = source.CalendarDaySelections["CorrespondingDay"],
        });
        var measure = new AnalyticsMeasure { Id = "previous", Name = "Previous", Table = sales.Table };
        source.Measures.Add(measure);
        source.CalendarMeasures.Add(new()
        {
            Id = "previous", Measure = measure, SourceMeasure = sales,
            CalendarWindow = window, CalendarResult = source.CalendarResults["LastPresent"], Relationship = relationship,
        });

        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal("OrderDateKey", target.DimensionUsages[relationship.Id].FactKeySourceName);
        Assert.Equal("Preserve", Assert.Single(target.MeasureList).NullProcessing);
        Assert.Equal("Key", target.DimensionAttributes[day.Attribute.Id].OrderBy);
        Assert.Equal("Key", target.DimensionAttributes[period.Attribute.Id].OrderBy);
        var expression = target.MdxCalculations["previous"].Expression;
        Assert.Contains("Tail(NonEmpty(Subset(Descendants(Ancestor(", expression);
        Assert.Contains(".Lead(-1)", expression);
        Assert.Contains("Count(PeriodsToDate(", expression);
        Assert.Contains(")) - 1, 1)", expression);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SanctionedWeave_TracksConditionalMissingBranchAsADependency(bool cycle)
    {
        var source = CreateConvertibleAnalyticsModel();
        var sales = Assert.Single(source.MeasureList);
        var zero = new AnalyticsMeasure { Id = "zero", Name = "Zero", Table = sales.Table };
        var conditional = new AnalyticsMeasure { Id = "checked", Name = "Checked Sales", Table = sales.Table };
        source.MeasureList.AddRange([zero, conditional]);
        source.MeasureConstants.Add(new() { Id = zero.Id, Measure = zero, IntegerValue = "0" });
        var comparison = new MeasureComparison
        {
            Id = "nonnegative", LeftMeasure = sales, RightMeasure = zero, ComparisonOperator = source.ComparisonOperators["GreaterOrEqual"],
        };
        source.MeasureComparisons.Add(comparison);
        source.ConditionalMeasures.Add(new()
        {
            Id = conditional.Id, Measure = conditional, MeasureComparison = comparison,
            WhenTrue = sales, WhenFalse = zero, WhenMissing = cycle ? conditional : zero,
        });

        var result = await ExecuteSanctionedWeaveAsync(source);
        if (cycle)
        {
            Assert.False(result.IsSuccess);
            Assert.Null(result.OutputWorkspace);
            Assert.Contains(result.Issues, issue => issue.Code == "MeasureDependencyCycle");
            return;
        }

        Assert.True(result.IsSuccess, FormatIssues(result));
        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal("Preserve", Assert.Single(target.MeasureList).NullProcessing);
        Assert.Contains("IIF(IsEmpty([Measures].[Sales Amount]) OR IsEmpty([Measures].[Zero]), [Measures].[Zero],",
            target.MdxCalculations[conditional.Id].Expression);
        Assert.Contains("IIF([Measures].[Sales Amount] >= [Measures].[Zero]",
            target.MdxCalculations[conditional.Id].Expression);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SanctionedWeave_TracksPresenceInACompoundConditionAsAMeasureDependency(bool cycle)
    {
        var source = CreateConvertibleAnalyticsModel();
        var sales = Assert.Single(source.MeasureList);
        var resultMeasure = new AnalyticsMeasure { Id = "check", Name = "Sales Check", Table = sales.Table };
        source.Measures.Add(resultMeasure);
        var condition = new MeasureCondition { Id = "check-value", ConditionCombination = source.ConditionCombinations["All"] };
        source.MeasureConditions.Add(condition);
        source.MeasureConditionPresences.Add(new()
        {
            Id = "has-value", MeasureCondition = condition, Measure = cycle ? resultMeasure : sales, PresenceExpectation = source.PresenceExpectations["Present"],
        });
        source.ConditionalMeasures.Add(new()
        {
            Id = resultMeasure.Id, Measure = resultMeasure, MeasureCondition = condition, WhenTrue = sales,
        });

        var result = await ExecuteSanctionedWeaveAsync(source);
        if (cycle)
        {
            Assert.False(result.IsSuccess);
            Assert.Null(result.OutputWorkspace);
            Assert.Contains(result.Issues, issue => issue.Code == "MeasureDependencyCycle");
            return;
        }

        Assert.True(result.IsSuccess, FormatIssues(result));
        var target = AnalyticsToMultiDimensionalConverter.Convert(source);
        Assert.Equal("Preserve", Assert.Single(target.MeasureList).NullProcessing);
        Assert.Contains("NOT IsEmpty([Measures].[Sales Amount])", target.MdxCalculations[resultMeasure.Id].Expression);
    }

    private static MetaAnalyticsModel CreateConvertibleAnalyticsModel()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        model.ArithmeticOperations.Add(new() { Id = "Subtract" });
        model.Subtractions.Add(new() { Id = "Subtract", ArithmeticOperation = model.ArithmeticOperations["Subtract"] });
        model.AttributeRelationshipTypes.Add(new() { Id = "Rigid" });
        model.RigidAttributeRelationships.Add(new() { Id = "Rigid", AttributeRelationshipType = model.AttributeRelationshipTypes["Rigid"] });
        model.CalendarDaySelections.Add(new() { Id = "CorrespondingDay" });
        model.CorrespondingCalendarDays.Add(new() { Id = "CorrespondingDay", CalendarDaySelection = model.CalendarDaySelections["CorrespondingDay"] });
        model.CalendarResults.Add(new() { Id = "LastPresent" });
        model.LastPresentCalendarObservations.Add(new() { Id = "LastPresent", CalendarResult = model.CalendarResults["LastPresent"] });
        model.ComparisonOperators.Add(new() { Id = "GreaterOrEqual" });
        model.NumericGreaterOrEquals.Add(new() { Id = "GreaterOrEqual", ComparisonOperator = model.ComparisonOperators["GreaterOrEqual"] });
        model.ConditionCombinations.Add(new() { Id = "All" });
        model.AllClausess.Add(new() { Id = "All", ConditionCombination = model.ConditionCombinations["All"] });
        model.DataCategorys.Add(new() { Id = "Time", Name = "Time" });
        model.DataProviders.Add(new() { Id = "SQL Server", Name = "SQL Server" });
        model.DataSourceKinds.Add(new() { Id = "Relational" });
        model.RelationalSources.Add(new() { Id = "Relational", DataSourceKind = model.DataSourceKinds["Relational"] });
        model.ExplicitFilterPaths.Add(new() { Id = "explicit" });
        model.HierarchyKinds.Add(new() { Id = "Natural" });
        model.NaturalHierarchys.Add(new() { Id = "Natural", HierarchyKind = model.HierarchyKinds["Natural"] });
        model.MetadataPermissions.Add(new() { Id = "None" });
        model.DenyMetadataAccesss.Add(new() { Id = "None", MetadataPermission = model.MetadataPermissions["None"] });
        model.MissingOperandPolicys.Add(new() { Id = "Propagate" });
        model.PropagateMissingOperandss.Add(new() { Id = "Propagate", MissingOperandPolicy = model.MissingOperandPolicys["Propagate"] });
        model.ModelPermissions.Add(new() { Id = "Read" });
        model.ReadModels.Add(new() { Id = "Read", ModelPermission = model.ModelPermissions["Read"] });
        model.PresenceExpectations.Add(new() { Id = "Present" });
        model.PresentValues.Add(new() { Id = "Present", PresenceExpectation = model.PresenceExpectations["Present"] });
        model.RelationshipCardinalitys.Add(new() { Id = "ManyToOne" });
        model.ManyToOneCardinalitys.Add(new() { Id = "ManyToOne", RelationshipCardinality = model.RelationshipCardinalitys["ManyToOne"] });
        model.RelationshipKinds.Add(new() { Id = "Regular" });
        model.RegularRelationships.Add(new() { Id = "Regular", RelationshipKind = model.RelationshipKinds["Regular"] });
        model.TableKinds.Add(new() { Id = "Dimension" });
        model.DimensionTables.Add(new() { Id = "Dimension", TableKind = model.TableKinds["Dimension"] });
        model.TableKinds.Add(new() { Id = "Fact" });
        model.FactTables.Add(new() { Id = "Fact", TableKind = model.TableKinds["Fact"] });

        var analytics = Add(model.AnalyticsModelList, new AnalyticsModel
        {
            Id = "Commerce",
            Name = "Commerce",
            DefaultCulture = "en-US",
        });
        Add(model.DataSourceList, new MetaAnalytics.DataSource
        {
            Id = "CommerceSource",
            AnalyticsModel = analytics,
            Name = "CommerceSource",
            DataProvider = model.DataProviders["SQL Server"],
            ConnectionReference = "Commerce",
            DataSourceKind = model.DataSourceKinds["Relational"],
        });

        var date = Add(model.TableList, new AnalyticsTable
        {
            Id = "Date",
            AnalyticsModel = analytics,
            Name = "Date",
            TableKind = model.TableKinds["Dimension"],
            DataCategory = model.DataCategorys["Time"],
        });
        var dateKey = Add(model.AttributeList, new AnalyticsAttribute
        {
            Id = "DateKey",
            Table = date,
            Name = "DateKey",
            DataTypeId = "meta:type:Int32",
            Ordinal = "10",
            IsKey = "true",
            IsHidden = "true",
        });
        var calendarYear = Add(model.AttributeList, new AnalyticsAttribute
        {
            Id = "CalendarYear",
            Table = date,
            Name = "CalendarYear",
            DataTypeId = "meta:type:Int32",
            Ordinal = "20",
        });
        Add(model.AttributeRelationshipList, new MetaAnalytics.AttributeRelationship
        {
            Id = "CalendarYearToDateKey",
            ChildAttribute = calendarYear,
            ParentAttribute = dateKey,
            AttributeRelationshipType = model.AttributeRelationshipTypes["Rigid"],
        });
        var calendar = Add(model.HierarchyList, new Hierarchy
        {
            Id = "Calendar",
            Table = date,
            Name = "Calendar",
        });
        Add(model.HierarchyLevelList, new HierarchyLevel
        {
            Id = "CalendarYearLevel",
            Hierarchy = calendar,
            Attribute = calendarYear,
            Name = "Year",
            Ordinal = "10",
        });

        var sales = Add(model.TableList, new AnalyticsTable
        {
            Id = "Sales",
            AnalyticsModel = analytics,
            Name = "Sales",
            TableKind = model.TableKinds["Fact"],
        });
        var orderDateKey = Add(model.AttributeList, new AnalyticsAttribute
        {
            Id = "OrderDateKey",
            Table = sales,
            Name = "OrderDateKey",
            DataTypeId = "meta:type:Int32",
            Ordinal = "10",
        });
        var salesAmountColumn = Add(model.AttributeList, new AnalyticsAttribute
        {
            Id = "SalesAmountColumn",
            Table = sales,
            Name = "SalesAmount",
            DataTypeId = "meta:type:Decimal",
            Ordinal = "20",
        });
        Add(model.RelationshipList, new Relationship
        {
            Id = "SalesOrderDate",
            FromTable = sales,
            FromAttribute = orderDateKey,
            ToTable = date,
            ToAttribute = dateKey,
            RelationshipKind = model.RelationshipKinds["Regular"],
            RelationshipCardinality = model.RelationshipCardinalitys["ManyToOne"],
        });
        var aggregateFunction = Add(model.AggregateFunctionList, new AggregateFunction
        {
            Id = "SalesAmount:aggregate-function",
        });
        Add(model.SumAggregateFunctionList, new SumAggregateFunction
        {
            Id = "SalesAmount:aggregate-function:type",
            AggregateFunction = aggregateFunction,
        });
        var salesAmount = Add(model.MeasureList, new AnalyticsMeasure
        {
            Id = "SalesAmount",
            Table = sales,
            SourceAttribute = salesAmountColumn,
            Name = "Sales Amount",
            AggregateFunction = aggregateFunction,
            DataTypeId = "meta:type:Decimal",
            FormatString = "#,0.00",
        });
        var perspective = Add(model.PerspectiveList, new MetaAnalytics.Perspective
        {
            Id = "BusinessUsers",
            AnalyticsModel = analytics,
            Name = "Business Users",
        });
        Add(model.PerspectiveTableList, new MetaAnalytics.PerspectiveTable
        {
            Id = "BusinessUsersDate",
            Perspective = perspective,
            Table = date,
        });
        Add(model.PerspectiveTableList, new MetaAnalytics.PerspectiveTable
        {
            Id = "BusinessUsersSales",
            Perspective = perspective,
            Table = sales,
        });
        Add(model.PerspectiveMeasureList, new MetaAnalytics.PerspectiveMeasure
        {
            Id = "BusinessUsersSalesAmount",
            Perspective = perspective,
            Measure = salesAmount,
        });
        var role = Add(model.SecurityRoleList, new AnalyticsSecurityRole
        {
            Id = "Readers",
            AnalyticsModel = analytics,
            Name = "Readers",
            ModelPermission = model.ModelPermissions["Read"],
        });
        Add(model.RoleMemberList, new MetaAnalytics.RoleMember
        {
            Id = "ReadersMember",
            SecurityRole = role,
            MemberName = "DOMAIN\\Readers",
        });
        var culture = Add(model.CultureList, new MetaAnalytics.Culture
        {
            Id = "en-US",
            AnalyticsModel = analytics,
            Name = "en-US",
            Description = "English",
        });
        Add(model.TableTranslationList, new MetaAnalytics.TableTranslation
        {
            Id = "DateTranslation",
            Culture = culture,
            Table = date,
            Caption = "Date",
        });
        Add(model.AttributeTranslationList, new MetaAnalytics.AttributeTranslation
        {
            Id = "CalendarYearTranslation",
            Culture = culture,
            Attribute = calendarYear,
            Caption = "Calendar year",
        });
        Add(model.MeasureTranslationList, new MetaAnalytics.MeasureTranslation
        {
            Id = "SalesAmountTranslation",
            Culture = culture,
            Measure = salesAmount,
            Caption = "Sales amount",
        });
        Add(model.PerspectiveTranslationList, new MetaAnalytics.PerspectiveTranslation
        {
            Id = "BusinessUsersTranslation",
            Culture = culture,
            Perspective = perspective,
            Caption = "Business users",
        });

        return model;
    }

    private static void SetAggregateFunctionType(
        MetaAnalyticsModel model,
        AggregateFunction aggregateFunction,
        Type aggregateFunctionType)
    {
        model.SumAggregateFunctionList.Clear();
        if (aggregateFunctionType == typeof(SumAggregateFunction)) model.SumAggregateFunctionList.Add(new SumAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(AverageAggregateFunction)) model.AverageAggregateFunctionList.Add(new AverageAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(CountAggregateFunction)) model.CountAggregateFunctionList.Add(new CountAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(DistinctCountAggregateFunction)) model.DistinctCountAggregateFunctionList.Add(new DistinctCountAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(MinimumAggregateFunction)) model.MinimumAggregateFunctionList.Add(new MinimumAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else if (aggregateFunctionType == typeof(MaximumAggregateFunction)) model.MaximumAggregateFunctionList.Add(new MaximumAggregateFunction { Id = aggregateFunction.Id + ":type", AggregateFunction = aggregateFunction });
        else throw new ArgumentOutOfRangeException(nameof(aggregateFunctionType));
    }

    private static T Add<T>(ICollection<T> rows, T row)
    {
        rows.Add(row);
        return row;
    }

    private static Task<MetaWeaveScriptApplicationResult> ExecuteSanctionedWeaveAsync(
        MetaAnalyticsModel source)
    {
        var result = AnalyticsToMultiDimensionalConverter.ConvertWithDiagnostics(
            TypedWorkspaceModelMapper.ToInMemoryWorkspace(source, global::MetaAnalytics.Core.AnalyticsModels.LoadContract(), new global::MetaAnalytics.MetaAnalyticsWorkspaceBinding()));
        return Task.FromResult(result);
    }

    private static string FormatIssues(MetaWeaveScriptApplicationResult result) =>
        string.Join(Environment.NewLine, result.Issues.Select(issue => $"{issue.Code}: {issue.Message}"));

    private static MetaWeaveScriptDirection LoadSanctionedDirection() =>
        new MetaWeaveScriptDirectionLoader().Load(
            Path.Combine(
                CliTestRunner.FindRepositoryRoot(),
                "MetaConvert",
                "Weaves",
                "AnalyticsToMultiDimensional"),
            "bind");
}
