using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private Value? SamplingOperation(Call call, Frame frame, int depth)
        {
            if (bindings == null) return null;
            if (call is { Operation: "approximate", Arguments: [
                    { Name: null, Value: Call { Operation: "count" } count },
                    { Name: "within" } tolerance, { Name: "confidence" } confidence] })
            {
                static decimal Percent(Term t) =>
                    t is Call { Operation: "percent", Arguments: [{ Value: Number n }] }
                    && decimal.TryParse(n.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                        ? value : throw new InvalidOperationException("Expected a literal percentage.");
                if (Percent(tolerance.Value) < 0 || Percent(confidence.Value) is <= 0 or > 100)
                    throw new InvalidOperationException("Expected non-negative tolerance and confidence in (0%, 100%].");
                // An exact count satisfies the requested error guarantee.
                return Bind(count, frame, depth + 1) as MemberCount;
            }
            if (call is { Operation: "count", Arguments: [{ Value: Call { Operation: "distinct",
                    Arguments: [{ Value: Symbol role }] } }] } && !frame.ContainsKey(role.Name) &&
                bindings.ObservedRoles.SingleOrDefault(b => b.Role == role.Name) is { } observed)
            {
                var key = Key(model, DomainTable(model, role.Name));
                if (!facts.TryGetValue(observed.Fact, out var fact) ||
                    model.RelationshipList.Count(r => r.FromTable == fact && r.ToAttribute == key &&
                        ScriptRelationships.IsDirect(model, r)) != 1)
                    throw new InvalidOperationException($"Expected one direct observation path to '{role.Name}'.");
                var amount = Occurrences(fact);
                return new MemberCount(new EntitySet(key, null,
                    m => new ObservedMembers(key.Id, MeasureId(m, amount)), role.Name));
            }
            if (call is not { Operation: "sample", Arguments: [var requested, { Value: Symbol axis }, ..] } ||
                frame.ContainsKey(axis.Name)) return null;
            var options = call.Arguments.Skip(2).ToDictionary(a => a.Name ??
                throw new InvalidOperationException("Expected named sampling options."), a => a.Value);
            if (options.Keys.Any(k => k is not ("seed" or "replacement" or "stratifiedBy")) ||
                options.GetValueOrDefault("replacement") is not Symbol { Name: "false" } ||
                !options.TryGetValue("seed", out var seedTerm) || !TryInteger(seedTerm, out var seed) ||
                !TryInteger(requested.Value, out var size))
                throw new InvalidOperationException("Specify size and seed for a sample without replacement.");
            var level = options.GetValueOrDefault("stratifiedBy") switch
            {
                null => null,
                Symbol s when !frame.ContainsKey(s.Name) => s.Name,
                _ => throw new InvalidOperationException("Expected a grouping role.")
            };
            var design = bindings.SampleFrames.SingleOrDefault(b => b.Role == axis.Name && b.StratumRole == level)
                ?? throw new InvalidOperationException($"Declare the sampling frame for '{axis.Name}'.");
            var population = Key(model, DomainTable(model, axis.Name));
            var position = InputOrder(axis.Name, population.Table, "Sampling");
            Attribute? group = null;
            if (level != null && design.StratumAttribute != null)
            {
                group = RowAttribute(population, design.StratumAttribute);
                if (group.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                    group.DataTypeId != Key(model, DomainTable(model, level)).DataTypeId)
                    throw new InvalidOperationException("Expected matching integer stratum keys.");
            }
            else if (level != null || design.StratumAttribute != null || design.Sizes.Count != 1)
                throw new InvalidOperationException("Expected one population or a stratum key and ordered group sizes.");

            var groups = SamplingPlan.Draw(design.Sizes, size, seed).Select(draw =>
            {
                var n = draw.Priorities.Length;
                var exclude = draw.Quota > n / 2;
                var positions = Enumerable.Range(0, n).Where(i => (draw.Priorities[i] < draw.Quota) != exclude).ToArray();
                return new SampleGroup(n, exclude, positions);
            }).ToArray();
            var sampled = new SampledMembers(population.Id, position.Id, group?.Id, groups);
            return new EntitySet(population, null, _ => sampled, axis.Name);
        }
    }
}
