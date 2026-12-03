using MetaDataQuality;

namespace MetaDataQuality.Core;

public static class CandidateStatuses
{
    public const string Discovered = "Discovered";
    public const string Promoted = "Promoted";
    public const string NonExecutable = "NonExecutable";

    public static bool IsNonExecutable(DataQualityCandidate candidate) =>
        string.Equals(candidate.Status, NonExecutable, StringComparison.OrdinalIgnoreCase)
        || candidate.NonExecutableReason is not null;

    public static bool IsPending(DataQualityCandidate candidate) =>
        !IsNonExecutable(candidate)
        && string.Equals(candidate.Status, Discovered, StringComparison.OrdinalIgnoreCase);

    public static bool IsPromoted(DataQualityCandidate candidate) =>
        !IsNonExecutable(candidate)
        && string.Equals(candidate.Status, Promoted, StringComparison.OrdinalIgnoreCase);
}
