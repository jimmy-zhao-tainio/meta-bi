using Meta.Operations.Domain;
using MetaAnalytics.Core;
using MetaAnalytics.Script.Analysis;

namespace MetaAnalytics.Script;

// These are derived requests. AnalysisReport and the ordered arguments in
// the source workspace remain the authoritative description of each report.
public sealed record MemberPropertyBinding(string Input, string Role, string Attribute);
public sealed record IndependentRoleBinding(string Role, string Table);
public sealed record RoleSelection(string Role, IReadOnlyList<int> Keys);
public sealed record RelatedRoleBinding(string Role, string Table);
// The supplier provides one distinct, non-null position for every member.
public sealed record RoleOrderBinding(string Role, string Attribute);
public sealed record HierarchyBinding(string Role, int RootMarker, int MaxDepth);
public sealed record SeriesBinding(string Input, int Capacity);
// Only cardinalities are fixed. The engines resolve group identities in order
// of first appearance and assign positions from the current input order.
public sealed record SampleFrameBinding(string Role, string? StratumRole, string? StratumAttribute,
    IReadOnlyList<int> Sizes);
public sealed record ObservedRoleBinding(string Role, string Fact);
public sealed record TextInputBinding(string Input, string Value);
public sealed record DependencyBinding(string Nodes, string Roots, string Direct, string Consumers,
    string RootFlag, string LinkCount, string Label, int Capacity);
public sealed record DateInputBinding(string Input, DateOnly Value);
public sealed record ModelMeasureBinding(string Input, string Property, string Measure);
public sealed record MemberKeyBinding(string Input, string Role, int Key);
public sealed record KeySetBinding(string Input, string Role, IReadOnlyList<int> Keys);
public sealed record SessionBinding(string Input, DateTimeOffset Now, string Culture, string Currency,
    string RegionRole, IReadOnlyList<int> Regions);
public sealed record ExchangeRateBinding(string Measure, string PeriodRole, int PeriodKey,
    string CurrencyDimension, IReadOnlyDictionary<string, int> CurrencyKeys);
public sealed record CalendarLevelBinding(string Input, string Level, string Role, string Attribute);
public sealed record FactInputBinding(string Input, string Table);
public sealed record MemberInputBinding(string Input, string Dimension);
public sealed record RouteBinding(string Role, string Input, string Property, string ForeignKey);
public sealed record ReportBindings(IReadOnlyList<MemberPropertyBinding> Properties, IReadOnlyList<IndependentRoleBinding> IndependentRoles)
{
    public IReadOnlyList<RoleSelection> RoleSelections { get; init; } = [];
    public IReadOnlyList<RelatedRoleBinding> RelatedRoles { get; init; } = [];
    public IReadOnlyList<RoleOrderBinding> InputOrders { get; init; } = [];
    public IReadOnlyList<HierarchyBinding> Hierarchies { get; init; } = [];
    public IReadOnlyList<SeriesBinding> Series { get; init; } = [];
    public IReadOnlyList<SampleFrameBinding> SampleFrames { get; init; } = [];
    public IReadOnlyList<ObservedRoleBinding> ObservedRoles { get; init; } = [];
    public IReadOnlyList<TextInputBinding> Texts { get; init; } = [];
    public DependencyBinding? Dependencies { get; init; }
    public IReadOnlyList<DateInputBinding> Dates { get; init; } = [];
    public IReadOnlyList<ModelMeasureBinding> ModelMeasures { get; init; } = [];
    public IReadOnlyList<PredictorBinding> Predictors { get; init; } = [];
    public IReadOnlyList<MemberKeyBinding> Keys { get; init; } = [];
    public IReadOnlyList<KeySetBinding> KeySets { get; init; } = [];
    public DateOnly? Today { get; init; }
    public SessionBinding? Session { get; init; }
    public ExchangeRateBinding? ExchangeRate { get; init; }
    public IReadOnlyList<CalendarLevelBinding> CalendarLevels { get; init; } = [];
    public IReadOnlyList<FactInputBinding> Facts { get; init; } = [];
    public IReadOnlyList<MemberInputBinding> Members { get; init; } = [];
    public IReadOnlyList<RouteBinding> Routes { get; init; } = [];
}
public sealed record SummaryItem(string Name, bool Count = false);
public sealed record MemberRequest(string Axis, IReadOnlyList<string> Fields, string? Across = null)
{
    public IReadOnlyList<string> Counts { get; init; } = [];
}
public sealed record ReportAxis(string Name, string KeyAttributeId)
{
    // A nested axis may depend on the coordinates to its left.
    public MemberSet? Population { get; init; }
}
public sealed record MatrixRange(string KeyId, int Low, int High);
public sealed record MatrixOrder(string MeasureId, bool Descending, string InputOrderId);
// A depth of n retains the first n row coordinates. Zero is the grand total.
public sealed record MatrixLayout(IReadOnlyList<ReportAxis> Columns, MatrixRange? Range, MemberExpression? Keep,
    MatrixOrder? Order, IReadOnlyList<int> TotalDepths);
// The same ranked population can restrict a report, supply an iterator or
// change a coordinate. Its score is evaluated in the candidate's context.
public sealed record ReportRanking(string KeyId, MemberExpression Score, int Count,
    string? InputOrderAttributeId = null, bool Ascending = false) : MemberSet(KeyId)
{
    public ReportRanking(string KeyAttributeId, string ScoreId, int Count, string? InputOrderAttributeId = null)
        : this(KeyAttributeId, new MemberReading(ScoreId, MemberScope.Current), Count, InputOrderAttributeId) { }

    public string KeyAttributeId => KeyId;
    public string? ScoreId => Score is MemberReading { Scope: MemberScope.Current } m ? m.MeasureId : null;
    public bool WithTies => InputOrderAttributeId == null;
}
public abstract record ReportColumn(string Label);
public sealed record MemberColumn(string Label, string AttributeId) : ReportColumn(Label);
public sealed record RelatedKeyColumn(string Label, string KeyId, string CountId) : ReportColumn(Label);
public sealed record ReportDetail(string Subject, ReportAxis Identity, string CountId, IReadOnlyList<ReportColumn> Columns);
public sealed record ReportCoordinate(string KeyId, int Key);
public sealed record DetailSelection(string CountId, IReadOnlyList<ReportCoordinate> Coordinates);
public sealed record PublicationTarget(string Model, string Property);
public sealed record MeasureColumn(string Label, string MeasureId, ReportRanking? EvaluateAtRow = null) : ReportColumn(Label);
public sealed record RoutedColumn(string Label, string MeasureId, string TargetKeyId, bool ReplaceRow) : ReportColumn(Label);
public sealed record CoordinateTest(string LeftAttributeId, string RightAttributeId, bool Equal);
public sealed record ConditionalColumn(string Label, string MeasureId, CoordinateTest Test) : ReportColumn(Label);
public sealed record PairAxes(string LeftKeyId, string RightKeyId);
public abstract record PairSet(PairAxes Axes);
public sealed record PairProduct(PairAxes Axes) : PairSet(Axes);
public sealed record MatchingPairs(PairSet Source, CoordinateTest Test) : PairSet(Source.Axes);
public sealed record ObservedPairs(PairAxes Axes, string OccurrencesId) : PairSet(Axes);
public abstract record PairCombination(PairSet Left, PairSet Right) : PairSet(Left.Axes);
public sealed record PairIntersection(PairSet Left, PairSet Right) : PairCombination(Left, Right);
public sealed record PairDifference(PairSet Left, PairSet Right) : PairCombination(Left, Right);
public sealed record PairUnion(PairSet Left, PairSet Right) : PairCombination(Left, Right);
public sealed record PairReading(PairSet Set, string MeasureId) : MemberExpression;
public sealed record PairCount(PairSet Set) : MemberExpression;
public sealed record CardinalityColumn(string Label, PairSet Set) : ReportColumn(Label);
public sealed record SetMeasureColumn(string Label, PairSet Set, string MeasureId) : ReportColumn(Label);
public sealed record OrderedMeasureColumn(string Label, string MeasureId, string KeyAttributeId,
    string OrderAttributeId, bool Last) : ReportColumn(Label);
public sealed record MeasureReport(string Name, ReportAxis? Rows, IReadOnlyList<ReportColumn> Columns,
    MemberSet? RestrictRows = null, ReportAxis? Across = null)
{
    public IReadOnlyList<int>? SelectedKeys { get; init; }
    // Request populations are per coordinate, independent of which one is on rows.
    public IReadOnlyDictionary<string,IReadOnlyList<int>> Selections { get; init; } =
        new Dictionary<string,IReadOnlyList<int>>();
    public IReadOnlyList<int>? Selection(string key) =>
        Selections.GetValueOrDefault(key) ?? (key == Rows?.KeyAttributeId ? SelectedKeys : null);
    // The consumer supplies the visible member keys in screen order. A refresh
    // can remove a member. Its former slot must then disappear as well.
    public IReadOnlyList<int>? DisplayKeys { get; private init; }
    public MeasureReport WithDisplay(params int[] keys)
    {
        if (keys.Distinct().Count() != keys.Length)
            throw new InvalidOperationException("A display cannot repeat a member identity.");
        var bound = this with { DisplayKeys = Array.AsReadOnly(keys.ToArray()) };
        bound.ValidateDisplay();
        return bound;
    }

    // A caller can still change the report with a record copy after WithDisplay.
    // Validate the final shape before a writer builds either rows or windows.
    public void ValidateDisplay()
    {
        if (DisplayKeys != null && (Rows == null || Rows.Population != null || Matrix != null ||
            RowSet != null || Across != null || AdditionalRows.Count != 0 || RestrictRows != null ||
            DetailRows != null || SelectedKeys != null || Selections.Count != 0))
            throw new InvalidOperationException("Bind the display on a single unrestricted row axis.");
    }
    public MemberSet? RowSet { get; init; }
    public IReadOnlyList<ReportAxis> AdditionalRows { get; init; } = [];
    public MatrixLayout? Matrix { get; init; }
    public IReadOnlyList<ReportDetail> Details { get; init; } = [];
    public PublicationTarget? Destination { get; init; }
    public PredictionTarget? Prediction { get; init; }
    public DetailSelection? DetailRows { get; private init; }
    public IEnumerable<ReportAxis> Axes
    {
        get
        {
            if (Rows != null) yield return Rows;
            foreach (var row in AdditionalRows) yield return row;
            if (Across != null) yield return Across;
            if (Matrix != null)
                foreach (var column in Matrix.Columns) yield return column;
        }
    }

    public MeasureReport Drill(string subject, params int[] keys)
    {
        var source = Details.SingleOrDefault(d => d.Subject == subject)
            ?? throw new InvalidOperationException($"No detail for '{subject}' in '{Name}'.");
        var axes = Axes.ToArray();
        if (axes.Length != keys.Length || axes.Where((axis,i) =>
                Selection(axis.KeyAttributeId) is { } selected && !selected.Contains(keys[i])).Any())
            throw new InvalidOperationException("Expected a complete coordinate in the report selection.");
        return new("detail", source.Identity, source.Columns)
        {
            DetailRows = new(source.CountId, axes.Select((a,i) => new ReportCoordinate(a.KeyAttributeId, keys[i])).ToArray())
        };
    }
    public MeasureReport(string name, string axis, string keyAttributeId, IReadOnlyList<ReportColumn> columns,
        MemberSet? restrictRows = null, ReportAxis? across = null)
        : this(name, new ReportAxis(axis, keyAttributeId), columns, restrictRows, across) { }
    public string Axis => Rows?.Name ?? throw new InvalidOperationException("A summary has no row axis.");
    public string KeyAttributeId => Rows?.KeyAttributeId ?? throw new InvalidOperationException("A summary has no row key.");
}
public sealed record AnalysisProjection(InMemoryWorkspace Measures, IReadOnlyList<MeasureReport> Reports)
{
    // Independent coordinates can read the same physical catalogue. Only
    // generated table aliases need an entry in this derived source map.
    internal IReadOnlyDictionary<string,string> CatalogueSources { get; init; } = new Dictionary<string,string>();
    public string SourceTable(string table) => CatalogueSources.GetValueOrDefault(table, table);
}

public static class AnalysisConversion
{
    // Only the derived copy goes to a measure Weave. No projection is inserted
    // into the authored graph, and no unsupported report silently disappears.
    public static InMemoryWorkspace ForConversion(InMemoryWorkspace source) => Build(source, false).Measures;

    public static AnalysisProjection Project(InMemoryWorkspace source, ReportBindings? bindings = null,
        IReadOnlyList<SummaryItem>? summary = null, MemberRequest? members = null, IReadOnlyList<string>? publicationAxes = null) =>
        Build(source, true, bindings, summary, members, publicationAxes);

    public static SqlServerApplication ProjectSqlServer(InMemoryWorkspace source, ReportBindings? bindings = null)
    {
        var routes = new List<SqlServerApplication.Route>();
        return new(Build(source, true, bindings, partitions: routes), routes);
    }

    private static AnalysisProjection Build(InMemoryWorkspace input, bool includeReports, ReportBindings? bindings = null,
        IReadOnlyList<SummaryItem>? summary = null, MemberRequest? members = null, IReadOnlyList<string>? publicationAxes = null,
        List<SqlServerApplication.Route>? partitions = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        AnalyticsModels.RequireCurrentContract(input.Model);
        if (!input.Instance.RecordsByEntity.TryGetValue(nameof(AnalysisProgram), out var programs) || programs.Count == 0)
        {
            if (summary is { Count: > 0 } || members != null || publicationAxes != null ||
                bindings?.RoleSelections.Count > 0)
                throw new InvalidOperationException("A report requires an analytical program.");
            if (AnalyticsModels.AnalysisEntities.Any(name =>
                input.Instance.RecordsByEntity.TryGetValue(name, out var rows) && rows.Count > 0))
                throw new InvalidOperationException("Analytical rows have no owning program.");
            if (input.Instance.RecordsByEntity.TryGetValue(nameof(InputTable), out var neutral) && neutral.Count > 0)
            {
                var contract = new MetaAnalyticsWorkspaceBinding();
                var tables = contract.Read(input);
                TableModel.Prepare(tables);
                return new(contract.Write(tables, input.Model), []);
            }
            return new(input, []);
        }
        var binding = new MetaAnalyticsWorkspaceBinding();
        var copy = binding.Read(input);
        var plan = AnalysisReader.Read(copy);
        TableModel.Prepare(copy);
        var catalogues = new Dictionary<string,string>(StringComparer.Ordinal);
        if (plan.Choices.Count > 0)
        {
            if (plan.Choices.FirstOrDefault(c => c.Unresolved) is { } pending)
                throw new InvalidOperationException($"The application of role '{pending.Role}' is unresolved.");
            if (bindings is { } host && (host.RelatedRoles.Count + host.IndependentRoles.Count + host.Routes.Count > 0))
                throw new InvalidOperationException("The saved application already supplies the role bindings.");
            bindings ??= new([], []);
            ScriptModelBuilder.ProjectRoutes(copy, plan, partitions, catalogues);
        }
        var properties = MeasureProjection.BindReports(copy, bindings);
        // The catalogue is already present. A host-supplied independent
        // dimension, in contrast, is constructed inside BindReports.
        if (plan.Choices.Count > 0)
            bindings = bindings! with { IndependentRoles = plan.Choices.Where(c => c.Independent)
                .Select(c => new IndependentRoleBinding(c.Role, copy.AnalysisRoleDomainList.Single(
                    r => r.AnalysisRole.AnalysisSymbol.Name == c.Role).Table.Name)).ToArray() };
        // A reusable analysis with no saved application still needs the host
        // to specify what each coordinate means before we can separate them.
        var collision = copy.AnalysisRoleDomainList.GroupBy(b => b.Table)
            .FirstOrDefault(group => group.Count() > 1);
        if (collision != null)
            throw new InvalidOperationException($"Independent roles on '{collision.Key.Name}' require distinct dimension bindings.");
        List<MeasureProjection.PendingReport> requests = [];
        var measures = MeasureProjection.Project(plan, copy, out var emitted, out var intermediates, out var readings,
            includeReports ? requests : null, properties, bindings, summary, members, publicationAxes);
        var unsupported = plan.Declarations.Where(d => d.Kind switch
        {
            Kind.Definition when d.Parameters.Count > 0 => false,
            Kind.Report => !includeReports,
            Kind.Detail => !requests.Any(r => r.Details.Contains(d.Name)),
            Kind.Publication => !includeReports,
            Kind.Scenario => !intermediates.Contains(d.Name),
            Kind.Input => !properties.ContainsKey(d.Name) && bindings?.Facts.Any(f => f.Input == d.Name) != true &&
                bindings?.Dates.Any(b => b.Input == d.Name) != true &&
                bindings?.ModelMeasures.Any(b => b.Input == d.Name) != true &&
                bindings?.Predictors.Any(b => b.Input == d.Name) != true &&
                !plan.Declarations.Any(p => p.Kind == Kind.Publication &&
                    p.Body is Property { Subject: Symbol owner } && owner.Name == d.Name) &&
                bindings?.Keys.Any(b => b.Input == d.Name) != true &&
                bindings?.KeySets.Any(b => b.Input == d.Name) != true &&
                bindings?.Session?.Input != d.Name &&
                bindings?.Texts.Any(t => t.Input == d.Name) != true &&
                bindings?.Dependencies?.Roots != d.Name && bindings?.Dependencies?.Direct != d.Name &&
                bindings?.CalendarLevels.Any(b => b.Input == d.Name) != true &&
                bindings?.Members.Any(b => b.Input == d.Name) != true &&
                !copy.AnalysisInputList.Any(i => i.AnalysisSymbol.Name == d.Name &&
                copy.AnalysisMeasureList.Any(m => m.AnalysisSymbol == i.AnalysisSymbol)),
            Kind.Role => !copy.AnalysisRoleDomainList.Any(r => r.AnalysisRole.AnalysisSymbol.Name == d.Name),
            Kind.Definition or Kind.Ordering => !emitted.Contains(d.Name) && !intermediates.Contains(d.Name),
            _ => true
        }).Select(d => readings.Contains(d.Name) && d.Kind == Kind.Definition
            ? $"Definition '{d.Name}' (report expression only, use show to read it)"
            : $"{d.Kind} '{d.Name}'").ToArray();
        if (unsupported.Length > 0)
            throw new InvalidOperationException($"Analysis '{plan.Name}' requires bindings or operations outside the measure Weave: "
                + string.Join(", ", unsupported) + ".");
        if (emitted.Count == 0 && requests.Count == 0)
            throw new InvalidOperationException($"Analysis '{plan.Name}' supplies no concrete measures to the measure Weave.");
        if (measures.Definitions.Count > 0)
            new ScriptModelBuilder(copy, measures).Apply();
        var projected = binding.Write(copy, input.Model);
        foreach (var name in AnalyticsModels.AnalysisEntities)
            projected.Instance.RecordsByEntity.Remove(name);
        var reports = requests.Select(request => request.Resolve(copy, bindings)).ToArray();
        var result = new AnalysisProjection(projected, reports) { CatalogueSources = catalogues };
        if (bindings?.RoleSelections is not { Count: > 0 } selections) return result;
        var keys = new Dictionary<string, IReadOnlyList<int>>();
        foreach (var selection in selections)
        {
            var link = copy.AnalysisRoleDomainList.SingleOrDefault(r => r.AnalysisRole.AnalysisSymbol.Name == selection.Role)
                ?? throw new InvalidOperationException($"Unknown selection role '{selection.Role}'.");
            var key = copy.AttributeList.Single(a => a.Table == link.Table && a.IsKey == "true");
            if (key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                !keys.TryAdd(key.Id, selection.Keys.Distinct().ToArray()))
                throw new InvalidOperationException($"Expected one integer selection for '{selection.Role}'.");
            bool independent = bindings.IndependentRoles.Any(x => x.Role == selection.Role);
            if (reports.Any(r => r.Matrix != null || r.RowSet != null || r.AdditionalRows.Count != 0 ||
                r.Rows == null || (!independent && !r.Axes.Any(axis => axis.KeyAttributeId == key.Id))))
                throw new InvalidOperationException($"Selection for '{selection.Role}' requires a member report " +
                    "with each associated selection on a displayed axis.");
        }
        return result with { Reports = reports.Select(r =>
        {
            if (r.Rows != null && r.SelectedKeys != null && keys.TryGetValue(r.KeyAttributeId, out var supplied))
                return r with { Selections = new Dictionary<string, IReadOnlyList<int>>(keys)
                    { [r.KeyAttributeId] = supplied.Intersect(r.SelectedKeys).ToArray() } };
            return r with { Selections = keys };
        }).ToArray() };
    }
}
