namespace MetaDataQuality.Tests;

internal static class CheckScope
{
    // Isolate the executable checks under test without removing their shared evidence.
    internal static void Only(MetaDataQualityModel model, params DataQualityCandidate[] checks)
    {
        Assert.Empty(model.GenerationExclusionList);
        var selected = checks.ToHashSet();
        var executable = model.DataQualityCandidateList.Where(c => c.NonExecutableReason is null).ToArray();
        Assert.All(checks, check => Assert.Contains(check, executable));
        foreach (var other in executable.Where(c => !selected.Contains(c)))
            model.GenerationExclusionList.Add(new() { Id = other.Id, DataQualityCandidate = other });
        Assert.Equal(checks.Length, executable.Length - model.GenerationExclusionList.Count);
    }
}
