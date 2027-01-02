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
        FindBrokenAskedSize(value.Asked)
        ?? FindBrokenKeptFeature(value.Kept)
        ?? FindBrokenChange(value)
        ?? FindKeptFeatureThatChanged(value);

    private static string? FindBrokenAskedSize(IReadOnlyList<AskedSize> asked)
    {
        var knownSizes = new HashSet<(SizeQuantity, string)>();
        return ListRules.FindBrokenEntry(
            asked,
            AskedLocation,
            askedSize => !IsSound(askedSize) || !knownSizes.Add((askedSize.Quantity, NameSubject(askedSize.Subject))));
    }

    // The two faces of a distance are the same pair in either order. The part as a whole has no ID.
    private static string NameSubject(Feature subject) => subject is FacePairFeature pair
        ? string.Join(' ', new[] { pair.FirstFace.Id, pair.SecondFace.Id }.Order(StringComparer.Ordinal))
        : FindId(subject) ?? string.Empty;

    // A thing changes in one way only, so it stands in one entry of the two lists of changes.
    private static string? FindBrokenChange(Receipt value)
    {
        var knownBefore = new HashSet<string>(StringComparer.Ordinal);
        var knownAfter = new HashSet<string>(StringComparer.Ordinal);
        bool IsBroken(FeatureChange change) =>
            !IsSound(change) || IsRepeated(change.Before, knownBefore) || IsRepeated(change.After, knownAfter);
        return ListRules.FindBrokenEntry(value.SideEffects, SideEffectsLocation, IsBroken)
            ?? ListRules.FindBrokenEntry(value.Unexpected, UnexpectedLocation, IsBroken);
    }

    private static bool IsRepeated(Feature? feature, HashSet<string> knownIds) =>
        feature is not null && !knownIds.Add(FindId(feature) ?? string.Empty);

    private static string? FindBrokenKeptFeature(IReadOnlyList<KeptFeature> kept)
    {
        var knownIds = new HashSet<string>(StringComparer.Ordinal);
        return ListRules.FindBrokenEntry(
            kept,
            KeptLocation,
            keptFeature => !GeometryRules.IsSound(keptFeature.Feature)
                || (FindId(keptFeature.Feature) is { } id && !knownIds.Add(id)));
    }

    // What was kept, what changed and what was asked for on a changed part are all shown as they were before, so
    // their IDs come from the same file.
    private static string? FindKeptFeatureThatChanged(Receipt value)
    {
        var changedIds = value.SideEffects.Concat(value.Unexpected)
            .Select(change => FindId(change.Before))
            .Concat(value.Asked.Where(HasChanged).Select(askedSize => FindId(askedSize.Subject)))
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        return ListRules.FindBrokenEntry(
            value.Kept,
            KeptLocation,
            keptFeature => keptFeature.IsKept && FindId(keptFeature.Feature) is { } id && changedIds.Contains(id));
    }

    // A size that could not be measured, or that a new part has for the first time, is not known to have changed.
    private static bool HasChanged(AskedSize askedSize) =>
        askedSize.MeasuredMillimetres is { } measuredMillimetres
        && askedSize.PreviousMillimetres is { } previousMillimetres
        && !IsSameSize(measuredMillimetres, previousMillimetres);

    private static bool IsSameSize(double firstMillimetres, double secondMillimetres) =>
        Math.Abs(firstMillimetres - secondMillimetres) <= DoneToleranceMillimetres + RoundingMillimetres;

    private static string? FindId(Feature? feature) => feature switch
    {
        FaceFeature face => face.Face.Id,
        HoleFeature hole => hole.Hole.Id,
        _ => null,
    };

    private static bool IsSound(AskedSize askedSize) =>
        GeometryRules.IsSound(askedSize.Subject) && askedSize.IsDone == HasWantedSize(askedSize);

    // Something is on at least one side, so two equal sides say that nothing changed.
    private static bool IsSound(FeatureChange change) =>
        !IsSameBesidesId(change.Before, change.After) && IsSoundOrEmpty(change.After) && IsSoundOrEmpty(change.Before);

    // Each of the two files numbers its faces and holes for itself, so a new ID alone is no change.
    private static bool IsSameBesidesId(Feature? before, Feature? after) => (before, after) switch
    {
        (FaceFeature first, FaceFeature second) => first.Face == (second.Face with { Id = first.Face.Id }),
        (HoleFeature first, HoleFeature second) => first.Hole == (second.Hole with { Id = first.Hole.Id }),
        _ => before == after,
    };

    private static bool HasWantedSize(AskedSize askedSize) =>
        askedSize.MeasuredMillimetres is { } measuredMillimetres
        && IsSameSize(measuredMillimetres, askedSize.WantedMillimetres);

    private static bool IsSoundOrEmpty(Feature? feature) => feature is null || GeometryRules.IsSound(feature);
}
