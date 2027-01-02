using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Checks the sizes and shapes of a receipt. Its schema checks that the verdict agrees with the lists.</summary>
internal sealed class ReceiptRules : IFormatRules<Receipt>
{
    // Ten times finer than the smallest change that a person can ask for, which is 0.01 mm.
    private const double DoneToleranceMillimetres = 0.001;

    /// <inheritdoc />
    public string? FindBrokenRule(Receipt value) =>
        ListRules.FindBrokenEntry(value.Asked, "/asked", askedSize => !IsSound(askedSize))
        ?? ListRules.FindBrokenEntry(value.Kept, "/kept", keptFeature => !GeometryRules.IsSound(keptFeature.Feature))
        ?? ListRules.FindBrokenEntry(value.SideEffects, "/sideEffects", change => !IsSound(change))
        ?? ListRules.FindBrokenEntry(value.Unexpected, "/unexpected", change => !IsSound(change));

    private static bool IsSound(AskedSize askedSize) =>
        GeometryRules.IsSound(askedSize.Subject) && (!askedSize.IsDone || HasWantedSize(askedSize));

    private static bool IsSound(FeatureChange change) => IsSoundOrEmpty(change.After) && IsSoundOrEmpty(change.Before);

    private static bool HasWantedSize(AskedSize askedSize) =>
        askedSize.MeasuredMillimetres is { } measuredMillimetres
        && Math.Abs(measuredMillimetres - askedSize.WantedMillimetres) <= DoneToleranceMillimetres;

    private static bool IsSoundOrEmpty(Feature? feature) => feature is null || GeometryRules.IsSound(feature);
}
