namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder
{
    // Roles are lexical. The persistent identity of a binding is its relationship.
    private readonly Dictionary<string, Table> domains = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Table> roles = new(StringComparer.Ordinal);
    private readonly Dictionary<Table, Attribute> domainKeys = [];
    private readonly Dictionary<(Table Fact, Table Domain), Relationship> links = [];
    private readonly Dictionary<Measure, KeyedMeasure> scores = [];
    private readonly HashSet<AggregateFunction> sums = model.SumAggregateFunctionList.Select(s => s.AggregateFunction).ToHashSet();
    private RelationshipKind? regular;
    private RelationshipCardinality? manyToOne;
    private CrossFilterDirection? singleDirection;

    private void BindDomains()
    {
        var dimensionKinds = model.DimensionTableList.Select(d => d.TableKind).ToHashSet();
        TableKind? kind = null;
        foreach (var domain in schema.Domains)
        {
            var name = domain.Name;
            if (domains.ContainsKey(name.Text) || model.TableList.Any(t => t.AnalyticsModel == owner && t.Name == name.Text))
                throw name.Error($"Domain '{name.Text}' is already defined.");
            if (domain.Fields.Count(f => f.Key) != 1)
                throw name.Error("A domain requires a single key.");
            if (kind == null)
            {
                var id = owner.Id + ":by:dimension";
                kind = dimensionKinds.Count == 1 ? dimensionKinds.Single() : dimensionKinds.SingleOrDefault(k => k.Id == id);
                if (kind == null)
                {
                    kind = Add(model.TableKindList, new TableKind { Id = id }, x => x.Id);
                    Add(model.DimensionTableList, new DimensionTable { Id = id + ":type", TableKind = kind }, x => x.Id);
                }
            }
            var table = Add(model.TableList, new Table
            {
                Id = owner.Id + ":table:" + Escape(name.Text), Name = name.Text, AnalyticsModel = owner, TableKind = kind
            }, x => x.Id);
            domains.Add(name.Text, table);
            foreach (var f in domain.Fields)
            {
                var column = AddColumn(table, f.Name, TypeId(f.Type), f.Key, f.Nullable);
                if (f.Key) domainKeys.Add(table, column);
            }
        }

        foreach (var role in schema.Roles)
        {
            var name = role.Domain.Text;
            if (!domains.TryGetValue(name, out var table))
            {
                var matches = model.TableList.Where(t => t.AnalyticsModel == owner && t.Name == name &&
                    dimensionKinds.Contains(t.TableKind)).ToArray();
                if (matches.Length != 1) throw role.Domain.Error($"Expected one dimension named '{name}'.");
                table = matches[0];
                var keys = model.AttributeList.Where(a => a.Table == table && a.IsKey == "true").ToArray();
                if (keys.Length != 1 || keys[0].IsNullable == "true")
                    throw role.Domain.Error($"Domain '{name}' requires one non-null key.");
                domains.Add(name, table);
                domainKeys.Add(table, keys[0]);
            }
            if (roles.ContainsValue(table))
                throw role.Name.Error($"Only one independent role for '{name}' is supported.");
            if (!roles.TryAdd(role.Name.Text, table)) throw role.Name.Error($"Duplicate role '{role.Name.Text}'.");
        }
    }

    private Table DomainFor(Token role) => roles.GetValueOrDefault(role.Text)
        ?? throw role.Error($"Unknown role '{role.Text}'. Declare 'role {role.Text}: Domain' in this schema.");

    private void BindSource(Source source, Table table)
    {
        var associations = new Dictionary<string, Association>(StringComparer.Ordinal);
        foreach (var a in source.Associations)
            if (!associations.TryAdd(a.Field.Text, a))
                throw a.Field.Error($"Multiple roles for field '{a.Field.Text}'.");

        foreach (var f in source.Fields)
        {
            if (!associations.Remove(f.Name.Text, out var binding))
            {
                if (domains.ContainsKey(f.Type.Text) && !IsScalar(f.Type.Text))
                    throw f.Type.Error($"Specify a role for '{f.Name.Text}' using 'by role = field'.");
                AddColumn(table, f.Name, TypeId(f.Type), f.Key, f.Nullable);
                continue;
            }

            var domain = DomainFor(binding.Role);
            var key = domainKeys[domain];
            var type = f.Type.Text == domain.Name ? key.DataTypeId : TypeId(f.Type);
            if (f.Nullable || !ScriptRelationships.CompatibleKeys(type, key.DataTypeId))
                throw f.Type.Error($"Role '{binding.Role.Text}' requires a non-null '{domain.Name}' reference or compatible key.");
            var field = AddColumn(table, f.Name, type, f.Key, false);
            var relationship = new Relationship
            {
                Id = field.Id + ":relationship:" + Escape(domain.Name),
                FromTable = table, FromAttribute = field, ToTable = domain, ToAttribute = key
            };
            if (!links.TryAdd((table, domain), relationship))
                throw binding.Role.Error($"Role '{binding.Role.Text}' is already bound on '{table.Name}'.");
            SetRelationshipKinds(relationship);
            Add(model.RelationshipList, relationship, x => x.Id);
        }
        if (associations.Values.FirstOrDefault() is { } unknown)
            throw unknown.Field.Error($"Unknown field '{table.Name}.{unknown.Field.Text}' in role binding.");
    }

    // Both targets identify a filter by its projected dimension key. Keep
    // the first use of a catalogue in place, then give each subsequent role
    // its own key. An observation table must keep its fact identity even
    // when it is also the catalogue for a reference (including a self-link).
    private static void SeparateCoordinates(MetaAnalyticsModel target, Analysis.Plan plan,
        Dictionary<string,string> catalogues)
    {
        var roles = target.AnalysisRoleDomainList.ToDictionary(r => r.AnalysisRole.AnalysisSymbol.Name);
        var names = target.TableList.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var attributes = target.AttributeList.ToLookup(a => a.Table);
        var assigned = new HashSet<Table>();
        var kinds = target.DimensionTableList.Select(d => d.TableKind).ToHashSet();
        TableKind? extra = kinds.Count == 1 ? kinds.Single() : null;
        // Use the authored declaration order, independent of workspace row order.
        foreach (var role in plan.Declarations.Where(d => d.Kind == Analysis.Kind.Role))
        {
            var link = roles[role.Name];
            var source = link.Table;
            bool catalogue = kinds.Contains(source.TableKind);
            if (catalogue && assigned.Add(source)) continue;
            if (target.TablePermissionList.Any(p => p.Table == source) ||
                target.AttributePermissionList.Any(p => p.Attribute.Table == source))
                throw new InvalidOperationException($"Cannot create a coordinate over protected catalogue '{source.Name}'.");
            if (!catalogue && extra == null)
            {
                extra = new TableKind { Id = source.AnalyticsModel.Id + ":by:catalogue" };
                target.TableKindList.Add(extra);
                target.DimensionTableList.Add(new() { Id = extra.Id + ":type", TableKind = extra });
            }
            var name = source.Name + "_" + CoordinateName(role.Name);
            while (!names.Add(name)) name += "_";
            var alias = new Table
            {
                Id = source.Id + ":coordinate:" + Escape(role.Name), Name = name,
                AnalyticsModel = source.AnalyticsModel, TableKind = catalogue ? source.TableKind : extra!,
                DataCategory = source.DataCategory, Description = source.Description,
                DisplayFolder = source.DisplayFolder, IsHidden = source.IsHidden
            };
            target.TableList.Add(alias);
            foreach (var field in attributes[source])
                target.AttributeList.Add(new Attribute
                {
                    Id = alias.Id + ":attribute:" + Escape(field.Name), Table = alias,
                    Name = field.Name, SourceName = field.SourceName, Ordinal = field.Ordinal,
                    DataTypeId = field.DataTypeId, IsNullable = field.IsNullable, IsKey = field.IsKey,
                    AttributeKind = field.AttributeKind, AttributeSummarization = field.AttributeSummarization,
                    DataCategory = field.DataCategory, Description = field.Description,
                    FormatString = field.FormatString, IsHidden = field.IsHidden
                });
            catalogues.Add(alias.Name, source.Name);
            link.Table = alias;
        }
    }

    private static string CoordinateName(string role) =>
        new(role.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());

    // Materialize the selected paths only on the private conversion copy.
    // Source declarations and saved applications must remain independent.
    internal static void ProjectRoutes(MetaAnalyticsModel target, Analysis.Plan plan,
        List<SqlServerApplication.Route>? partitions, Dictionary<string,string> catalogues)
    {
        var owner = target.AnalysisProgramList.Single().AnalyticsModel;
        var builder = new ScriptModelBuilder(target, new ModelDefinition(new Token(owner.Name, 1, 1))) { owner = owner };
        if (partitions == null && target.AnalysisUnknownIntegerKeyList.Count + target.AnalysisUnknownTextKeyList.Count > 0)
            throw new InvalidOperationException("Use ProjectSqlServer to supply normalized unknown-member keys at refresh.");
        SeparateCoordinates(target, plan, catalogues);
        foreach (var binding in target.AnalysisRoleDomainList)
        {
            var domain = binding.Table;
            var key = target.AttributeList.Single(a => a.Table == domain && a.IsKey == "true");
            var fields = target.AnalysisRoleRouteList.Where(r => r.AnalysisRole == binding.AnalysisRole)
                .Select(r => r.Attribute).ToHashSet();
            if (partitions != null)
            {
                var choice = plan.Choices.Single(c => c.Role == binding.AnalysisRole.AnalysisSymbol.Name);
                foreach (var raw in fields.ToArray())
                {
                    var fallback = choice.Routes.Single(r => r.Table == raw.Table.Name).UnknownMember;
                    var projected = raw;
                    if (fallback != null)
                    {
                        var name = raw.Name + "_" + CoordinateName(choice.Role);
                        var columns = target.AttributeList.Where(a => a.Table == raw.Table).ToArray();
                        while (columns.Any(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ||
                               target.MeasureList.Any(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                            name += "_";
                        var ordinal = columns.Max(c => int.Parse(c.Ordinal, System.Globalization.CultureInfo.InvariantCulture));
                        projected = new Attribute
                        {
                            Id = raw.Id + ":resolved:" + Escape(choice.Role), Table = raw.Table, Name = name,
                            DataTypeId = key.DataTypeId, IsNullable = "false", IsHidden = "true",
                            Ordinal = checked(ordinal + 10).ToString(System.Globalization.CultureInfo.InvariantCulture)
                        };
                        target.AttributeList.Add(projected);
                        fields.Remove(raw);
                        fields.Add(projected);
                    }
                    partitions.Add(new(raw.Table.Name, raw.SourceName ?? raw.Name, projected.SourceName ?? projected.Name,
                        choice.Domain, key.SourceName ?? key.Name, fallback));
                }
            }
            foreach (var existing in target.RelationshipList.Where(r => r.ToTable == domain && r.ExplicitFilterPath == null))
                if (!fields.Remove(existing.FromAttribute) || !ScriptRelationships.IsDirect(target, existing))
                    throw new InvalidOperationException($"The active path to '{domain.Name}' conflicts with the application.");
            foreach (var field in fields)
            {
                var link = new Relationship
                {
                    Id = field.Id + ":relationship:" + Escape(domain.Name),
                    FromTable = field.Table, FromAttribute = field, ToTable = domain, ToAttribute = key
                };
                builder.SetRelationshipKinds(link);
                builder.Add(target.RelationshipList, link, x => x.Id);
            }
        }
        foreach (var addition in builder.additions) addition.Insert();
    }

    private void SetRelationshipKinds(Relationship link)
    {
        var id = owner.Id + ":by:";
        if (regular == null)
        {
            regular = model.RegularRelationshipList.FirstOrDefault(r => r.RelationshipKind.Id == id + "regular")?.RelationshipKind;
            if (regular == null)
            {
                regular = Add(model.RelationshipKindList, new RelationshipKind { Id = id + "regular" }, x => x.Id);
                Add(model.RegularRelationshipList, new RegularRelationship { Id = regular.Id + ":type", RelationshipKind = regular }, x => x.Id);
            }
            manyToOne = model.ManyToOneCardinalityList.FirstOrDefault(c => c.RelationshipCardinality.Id == id + "many-one")?.RelationshipCardinality;
            if (manyToOne == null)
            {
                manyToOne = Add(model.RelationshipCardinalityList, new RelationshipCardinality { Id = id + "many-one" }, x => x.Id);
                Add(model.ManyToOneCardinalityList, new ManyToOneCardinality { Id = manyToOne.Id + ":type", RelationshipCardinality = manyToOne }, x => x.Id);
            }
            singleDirection = model.UnidirectionalCrossFilteringList.FirstOrDefault(d => d.CrossFilterDirection.Id == id + "single")?.CrossFilterDirection;
            if (singleDirection == null)
            {
                singleDirection = Add(model.CrossFilterDirectionList, new CrossFilterDirection { Id = id + "single" }, x => x.Id);
                Add(model.UnidirectionalCrossFilteringList, new UnidirectionalCrossFiltering
                    { Id = singleDirection.Id + ":type", CrossFilterDirection = singleDirection }, x => x.Id);
            }
        }
        link.RelationshipKind = regular;
        link.RelationshipCardinality = manyToOne!;
        link.CrossFilterDirection = singleDirection;
    }

    private Relationship ActiveLink(Table table, Table domain, Attribute key, Token at)
    {
        if (links.TryGetValue((table, domain), out var link) && link.ToAttribute == key) return link;
        var matches = model.RelationshipList.Where(r => r.FromTable == table && r.ToTable == domain &&
            r.ExplicitFilterPath == null).ToArray();
        if (matches.Length != 1 || !ScriptRelationships.IsDirect(model, matches[0]) || matches[0].ToAttribute != key)
            throw at.Error($"Expected one active regular key binding from '{table.Name}' to '{domain.Name}'.");
        return matches[0];
    }

    private void AddScore(Measure m, Token role, Measure source, Table? home)
    {
        var domain = DomainFor(role);
        var table = source.Table;
        if (home != null && home != table)
            throw role.Error($"A keyed score must belong to its fact source '{table.Name}'.");
        var link = ActiveLink(table, domain, domainKeys[domain], role);
        m.Table = table;
        scores[m] = Add(model.KeyedMeasureList, new KeyedMeasure
            { Id = m.Id + ":keyed", Measure = m, SourceMeasure = source, Relationship = link }, x => x.Id);
    }

    private void AddPeer(Measure m, PeerReading peer, Measure measure, Table? home)
    {
        if (!scores.TryGetValue(measure, out var score))
        {
            var matches = model.KeyedMeasureList.Where(k => k.Measure == measure).ToArray();
            if (matches.Length != 1 || !ScriptRelationships.IsScore(model, matches[0]))
                throw peer.Score.Error($"'{measure.Name}' must be a keyed score.");
            score = matches[0];
        }
        if (score.Relationship.ToTable != DomainFor(peer.Role) || home != null && home != measure.Table)
            throw peer.Role.Error($"The role and source must match the score '{measure.Name}'.");
        m.Table = measure.Table;
        if (peer.Function.Text == "sum")
            Add(model.KeyedMeasureSumList, new KeyedMeasureSum
                { Id = m.Id + ":sum", Measure = m, KeyedMeasure = score }, x => x.Id);
        else if (peer.Function.Text == "mean")
            Add(model.KeyedMeasureAverageList, new KeyedMeasureAverage
                { Id = m.Id + ":average", Measure = m, KeyedMeasure = score }, x => x.Id);
        else
            Add(model.KeyedMeasureRankList, new KeyedMeasureRank
                { Id = m.Id + ":rank", Measure = m, KeyedMeasure = score }, x => x.Id);
    }
}
