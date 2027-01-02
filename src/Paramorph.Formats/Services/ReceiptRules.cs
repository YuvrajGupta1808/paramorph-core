using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Checks the sizes and shapes of a receipt. Its schema checks that the verdict agrees with the lists.</summary>
internal sealed class ReceiptRules : IFormatRules<Receipt>
{
    private const string AskedLocation = "/asked";

    // Ten times finer than the smallest change that a person can ask for, which is 0.01 mm.
    private const double DoneToleranceMillimetres = 0.001;

    private const string KeptLocation = "/kept";

    // 20.001 minus 20 is a little more than 0.001 in binary numbers. This is far below any size that counts.
    private const double RoundingMillimetres = 1e-9;

    private const string SideEffectsLocation = "/sideEffects";
    private const string UnexpectedLocation = "/unexpected";

    /// <inheritdoc />
    public string? FindBrokenRule(Receipt value) =>
        ListRules.FindBrokenEntry(value.Asked, AskedLocation, askedSize => !IsSound(askedSize))
        ?? FindBrokenKeptFeature(value.Kept)
        ?? ListRules.FindBrokenEntry(value.SideEffects, SideEffectsLocation, change => !IsSound(change))
        ?? ListRules.FindBrokenEntry(value.Unexpected, UnexpectedLocation, change => !IsSound(change))
        ?? FindKeptFeatureThatChanged(value);

    private static string? FindBrokenKeptFeature(IReadOnlyList<KeptFeature> kept)
    {
        var knownIds = new HashSet<string>(StringComparer.Ordinal);
        return ListRules.FindBrokenEntry(
            kept,
            KeptLocation,
            keptFeature => !GeometryRules.IsSound(keptFeature.Feature)
                || (FindId(keptFeature.Feature) is { } id && !knownIds.Add(id)));
    }

    // What was kept and what changed are both shown as they were before, so their IDs come from the same file.
    private static string? FindKeptFeatureThatChanged(Receipt value)
    {
        var changedIds = value.SideEffects.Concat(value.Unexpected)
            .Select(change => FindId(change.Before))
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        return ListRules.FindBrokenEntry(
            value.Kept,
            KeptLocation,
            keptFeature => keptFeature.IsKept && FindId(keptFeature.Feature) is { } id && changedIds.Contains(id));
    }

    private static string? FindId(Feature? feature) => feature switch
    {
        FaceFeature face => face.Face.Id,
        HoleFeature hole => hole.Hole.Id,
        _ => null,
    };

    private static bool IsSound(AskedSize askedSize) =>
        GeometryRules.IsSound(askedSize.Subject) && askedSize.IsDone == HasWantedSize(askedSize);

    private static bool IsSound(FeatureChange change) =>
        IsSoundOrEmpty(change.After) && IsSoundOrEmpty(change.Before) && IsOfOneKind(change);

    // A hole that is gone and a face that is new are two entries, so one entry never changes its kind.
    private static bool IsOfOneKind(FeatureChange change) =>
        change.After is null || change.Before is null || change.After.GetType() == change.Before.GetType();

    private static bool HasWantedSize(AskedSize askedSize) =>
        askedSize.MeasuredMillimetres is { } measuredMillimetres
        && Math.Abs(measuredMillimetres - askedSize.WantedMillimetres) <= DoneToleranceMillimetres + RoundingMillimetres;

    private static bool IsSoundOrEmpty(Feature? feature) => feature is null || GeometryRules.IsSound(feature);
}
