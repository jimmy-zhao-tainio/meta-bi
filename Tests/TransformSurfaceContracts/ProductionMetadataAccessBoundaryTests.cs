using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;
using MetaTransformScript;

/// <summary>Enforces the production boundary on compiled calls, including calls emitted by generated code.</summary>
public sealed class ProductionMetadataAccessBoundaryTests
{
    [Fact]
    [Trait("Category", "Integration")]
    public void ProductionAssemblies_DoNotDiscoverOrAccessModeledStructureThroughClrReflection()
    {
        var root = FindRoot();
        var violations = new List<string>();
        var checkedAssemblies = 0;
        foreach (var project in Directory.GetDirectories(root)
                     .Where(path => Path.GetFileName(path).StartsWith("Meta", StringComparison.Ordinal))
                     .SelectMany(path => Directory.GetFiles(path, "*.csproj", SearchOption.AllDirectories))
                     .Where(path => !Path.GetRelativePath(root, path).Split(Path.DirectorySeparatorChar)
                         .Any(segment => segment is "Tests" or "bin" or "obj"))
                     .Order(StringComparer.Ordinal))
        {
            foreach (var (typeName, member) in ReadMemberReferences(project))
            {
                if (ViolatesBoundary(typeName, member))
                    violations.Add($"{Path.GetRelativePath(root, project)}: {typeName}.{member}");
            }
            checkedAssemblies++;
        }

        Assert.True(checkedAssemblies > 0, "No production assemblies were inspected.");
        Assert.True(violations.Count == 0,
            "Modeled structure must come from Meta metadata or compiled access, not CLR discovery/access:" +
            Environment.NewLine + string.Join(Environment.NewLine, violations.Distinct().Order(StringComparer.Ordinal)));
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void DataQuality_EnumeratesScriptsAndLeavesSyntaxCollectionsToTheNavigator()
    {
        var project = Path.Combine(FindRoot(), "MetaDataQuality/Core/MetaDataQuality.Core.csproj");
        var getters = ReadMemberReferences(project)
            .Where(item => item.Type == typeof(MetaTransformScriptModel).FullName &&
                           item.Member.StartsWith("get_", StringComparison.Ordinal))
            .Select(item => item.Member)
            .Except(["get_" + nameof(MetaTransformScriptModel.TransformScriptList),
                     "get_" + nameof(MetaTransformScriptModel.TransformScripts)]);
        Assert.Empty(getters);
    }

    [Theory]
    [Trait("Category", "Integration")]
    [InlineData("MetaTransform/Binding/MetaTransform.Binding.csproj")]
    [InlineData("MetaLineage/Transform/MetaLineage.Transform.csproj")]
    public void TransformConsumers_UseNavigatorForSharedSyntaxLinks(string project)
    {
        // The model exposes each relationship through both a list and a record collection.
        string[] links =
        [
            nameof(JoinParenthesisTableReferenceJoinLink),
            nameof(JoinTableReferenceFirstTableReferenceLink),
            nameof(JoinTableReferenceSecondTableReferenceLink),
            nameof(QualifiedJoinSearchConditionLink),
            nameof(FromClauseTableReferencesItem),
            nameof(NamedTableReferenceSchemaObjectLink),
            nameof(NamedTableReferenceTableSampleClauseLink),
            nameof(TableReferenceWithAliasTableHintsItem),
            nameof(MultiPartIdentifierIdentifiersItem),
            nameof(ColumnReferenceExpressionMultiPartIdentifierLink),
            nameof(FunctionCallCallTargetLink),
            nameof(MultiPartIdentifierCallTargetMultiPartIdentifierLink),
            nameof(TableReferenceWithAliasAliasLink),
            nameof(QueryDerivedTableQueryExpressionLink),
            nameof(TransformScriptStatementLink),
            nameof(StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink),
            nameof(WithCtesAndXmlNamespacesCommonTableExpressionsItem),
            nameof(WithCtesAndXmlNamespacesXmlNamespacesLink),
            nameof(CommonTableExpressionExpressionNameLink),
            nameof(CommonTableExpressionQueryExpressionLink),
            nameof(SelectStatementQueryExpressionLink),
            nameof(QuerySpecificationFromClauseLink),
            nameof(QuerySpecificationWhereClauseLink),
            nameof(WhereClauseSearchConditionLink),
            nameof(QuerySpecificationSelectElementsItem),
            nameof(SelectScalarExpressionExpressionLink),
            nameof(InsertQuerySourceQueryExpressionLink),
            nameof(UpdateStatementFromClauseLink),
            nameof(DeleteStatementFromClauseLink),
            nameof(MergeStatementSourceLink),
            nameof(OverClauseWindowNameLink),
            nameof(QueryParenthesisExpressionQueryExpressionLink),
            nameof(BinaryQueryExpressionFirstQueryExpressionLink),
            nameof(BinaryQueryExpressionSecondQueryExpressionLink),
            nameof(ParenthesisExpressionExpressionLink),
            nameof(ScalarSubqueryQueryExpressionLink),
            nameof(ExistsPredicateSubqueryLink),
            nameof(InPredicateExpressionLink),
            nameof(InPredicateValuesItem),
            nameof(InPredicateSubqueryLink),
            nameof(SubqueryComparisonPredicateExpressionLink),
            nameof(SubqueryComparisonPredicateSubqueryLink),
            nameof(UnaryExpressionExpressionLink),
            nameof(BinaryExpressionFirstExpressionLink),
            nameof(BinaryExpressionSecondExpressionLink),
            nameof(FunctionCallFunctionNameLink),
            nameof(FunctionCallParametersItem),
            nameof(CoalesceExpressionExpressionsItem),
            nameof(SimpleCaseExpressionInputExpressionLink),
            nameof(SimpleCaseExpressionWhenClausesItem),
            nameof(SimpleWhenClauseWhenExpressionLink),
            nameof(SearchedCaseExpressionWhenClausesItem),
            nameof(SearchedWhenClauseWhenExpressionLink),
            nameof(WhenClauseThenExpressionLink),
            nameof(CaseExpressionElseExpressionLink),
            nameof(IIfCallPredicateLink),
            nameof(IIfCallThenExpressionLink),
            nameof(IIfCallElseExpressionLink),
            nameof(BooleanParenthesisExpressionExpressionLink),
            nameof(BooleanComparisonExpressionFirstExpressionLink),
            nameof(BooleanComparisonExpressionSecondExpressionLink),
            nameof(BooleanIsNullExpressionExpressionLink),
            nameof(BooleanBinaryExpressionFirstExpressionLink),
            nameof(BooleanBinaryExpressionSecondExpressionLink),
            nameof(BooleanNotExpressionExpressionLink),
            nameof(PrimaryExpressionCollationLink)
        ];
        var getters = links.SelectMany(link => new[] { $"get_{link}List", $"get_{link}s" }).ToHashSet(StringComparer.Ordinal);
        var violations = ReadMemberReferences(Path.Combine(FindRoot(), project))
            .Where(item => item.Type == typeof(MetaTransformScriptModel).FullName && getters.Contains(item.Member))
            .Select(item => item.Member)
            .Order(StringComparer.Ordinal)
            .ToArray();
        Assert.True(violations.Length == 0,
            $"{project} must use {nameof(TransformScriptNavigator)} for these links: {string.Join(", ", violations)}");
    }

    private static IEnumerable<(string Type, string Member)> ReadMemberReferences(string project)
    {
        var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
        var definition = XDocument.Load(project);
        var assemblyName = definition.Descendants("AssemblyName").Select(item => item.Value).FirstOrDefault()
            ?? Path.GetFileNameWithoutExtension(project);
        var targetFramework = definition.Descendants("TargetFramework").Select(item => item.Value).FirstOrDefault()
            ?? throw new InvalidOperationException($"Missing TargetFramework in '{project}'.");
        var assembly = Path.Combine(Path.GetDirectoryName(project)!, "bin", configuration, targetFramework, assemblyName + ".dll");
        Assert.True(File.Exists(assembly), $"Build production projects before running architecture integration tests. Missing '{assembly}'.");
        using var stream = File.OpenRead(assembly);
        using var pe = new PEReader(stream);
        var metadata = pe.GetMetadataReader();
        foreach (var handle in metadata.MemberReferences)
        {
            var reference = metadata.GetMemberReference(handle);
            if (reference.Parent.Kind != HandleKind.TypeReference) continue;
            var type = metadata.GetTypeReference((TypeReferenceHandle)reference.Parent);
            yield return (metadata.GetString(type.Namespace) + "." + metadata.GetString(type.Name),
                metadata.GetString(reference.Name));
        }
    }

    private static bool ViolatesBoundary(string type, string member)
    {
        if (type.StartsWith("System.Reflection.Emit.", StringComparison.Ordinal)) return true;
        if (type == "System.Activator" && member.StartsWith("CreateInstance", StringComparison.Ordinal)) return true;
        if (type == "System.Type")
            return member is "GetProperty" or "GetProperties" or "GetField" or "GetFields" or
                "GetMethod" or "GetMethods" or "GetMember" or "GetMembers" or "GetConstructor" or
                "GetConstructors" or "GetNestedType" or "GetNestedTypes" or "InvokeMember" or
                "GetGenericArguments" or "MakeGenericType" or "GetInterfaces" or "GetInterface" or
                "get_BaseType" or "get_IsClass" or "get_IsGenericType" or "GetGenericTypeDefinition";
        if (type == "System.Reflection.Assembly")
            return true;
        if (type == "System.Reflection.AssemblyName") return true;
        if (type == "System.Delegate" && member is "DynamicInvoke" or "CreateDelegate") return true;
        if (type.StartsWith("System.Reflection.", StringComparison.Ordinal))
            return member is "GetValue" or "SetValue" or "Invoke" or "CreateDelegate" or
                "GetCustomAttribute" or "GetCustomAttributes" or "GetCustomAttributesData";
        return false;
    }

    private static string FindRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Directory.Build.props")) &&
                Directory.Exists(Path.Combine(current.FullName, "MetaDataType"))) return current.FullName;
            current = current.Parent;
        }
        throw new InvalidOperationException("Could not locate meta-bi repository root.");
    }
}
