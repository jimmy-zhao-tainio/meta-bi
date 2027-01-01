using System.Globalization;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder
{
    private readonly Dictionary<string, PopulationOrder> orders = new(StringComparer.Ordinal);
    private readonly Dictionary<string, OrderDeclaration> orderDeclarations = new(StringComparer.Ordinal);

    private void IndexOrders()
    {
        foreach (var o in model.PopulationOrderList.Where(o => o.Population.Occurrences.Table.AnalyticsModel == owner))
            if (!orders.TryAdd(o.Name, o))
                throw schema.Name.Error($"Ambiguous order '{o.Name}'.");
        foreach (var d in schema.Orders)
            if (orders.ContainsKey(d.Name.Text) || !orderDeclarations.TryAdd(d.Name.Text, d))
                throw d.Name.Error($"Order '{d.Name.Text}' is already defined.");
    }

    private PopulationOrder ResolveOrder(Token name, int depth)
    {
        if (orders.TryGetValue(name.Text, out var saved))
        {
            if (!orderDeclarations.ContainsKey(name.Text) &&
                (saved.SortMeasure.Table != saved.Population.Occurrences.Table ||
                 ResolvePopulation(name with { Text = saved.Population.Name }, depth) != saved.Population ||
                 model.DescendingPopulationOrderList.Count(d => d.PopulationOrder == saved) > 1 ||
                 model.SelectedPopulationOrderList.Count(s => s.PopulationOrder == saved) > 1))
                throw name.Error($"Invalid binding or ambiguous options for order '{name.Text}'.");
            return saved;
        }
        if (!orderDeclarations.TryGetValue(name.Text, out var d))
            throw name.Error($"Unknown order '{name.Text}'.");
        var population = ResolvePopulation(d.Population, depth + 1);
        var sort = Resolve(d.SortMeasure, depth + 1);
        if (sort.Table != population.Occurrences.Table)
            throw d.SortMeasure.Error("The sort measure and population must belong to the same fact table.");
        var order = Add(model.PopulationOrderList, new PopulationOrder
        {
            Id = owner.Id + ":order:" + Escape(name.Text), Name = name.Text, Population = population, SortMeasure = sort
        }, x => x.Id);
        if (d.Descending)
            Add(model.DescendingPopulationOrderList, new DescendingPopulationOrder
                { Id = order.Id + ":descending", PopulationOrder = order }, x => x.Id);
        if (d.Selected)
            Add(model.SelectedPopulationOrderList, new SelectedPopulationOrder
                { Id = order.Id + ":selected", PopulationOrder = order }, x => x.Id);
        return orders[name.Text] = order;
    }

    private void AddLocation(Measure measure, OrderLocation reading, PopulationOrder order, Table? home)
    {
        if (home != null && home != order.SortMeasure.Table)
            throw reading.Order.Error("The location and order must belong to the same fact table.");
        measure.Table = order.SortMeasure.Table;
        if (reading.Rank)
            Add(model.PopulationRankList, new PopulationRank
                { Id = measure.Id + ":rank", Measure = measure, PopulationOrder = order }, x => x.Id);
        else
            Add(model.PopulationPositionList, new PopulationPosition
                { Id = measure.Id + ":position", Measure = measure, PopulationOrder = order }, x => x.Id);
    }

    private void AddOrderValue(Measure measure, OrderValue reading, PopulationOrder order, Measure source, Table? home)
    {
        if (source.Table != order.SortMeasure.Table || home != null && home != source.Table)
            throw reading.Source.Error("The order, source measure and result must belong to the same fact table.");
        measure.Table = source.Table;
        var number = reading.Number.ToString(CultureInfo.InvariantCulture);
        if (reading.Absolute)
            Add(model.PopulationItemList, new PopulationItem
            {
                Id = measure.Id + ":item", Measure = measure, SourceMeasure = source, PopulationOrder = order, Position = number
            }, x => x.Id);
        else
            Add(model.PopulationOffsetList, new PopulationOffset
            {
                Id = measure.Id + ":offset", Measure = measure, SourceMeasure = source, PopulationOrder = order, Offset = number
            }, x => x.Id);
    }
}
