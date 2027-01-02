namespace Paramorph.Formats.Models;

/// <summary>The result of a check. It holds no time and no random ID, so the same two files give the same receipt.</summary>
/// <param name="Asked">Every size that was asked for.</param>
/// <param name="CheckedBy">Who made the check.</param>
/// <param name="Kept">What had to stay as it was.</param>
/// <param name="SideEffects">What had to change along with what was asked.</param>
/// <param name="Unexpected">What changed without being asked.</param>
/// <param name="Verdict">The result.</param>
/// <param name="VerdictReasons">Why the result is not a pass. Empty for a pass.</param>
public sealed record Receipt(
    IReadOnlyList<AskedSize> Asked,
    CheckSource CheckedBy,
    IReadOnlyList<KeptFeature> Kept,
    IReadOnlyList<FeatureChange> SideEffects,
    IReadOnlyList<FeatureChange> Unexpected,
    Verdict Verdict,
    IReadOnlyList<VerdictReason> VerdictReasons)
{
    /// <summary>The version that this code reads and writes.</summary>
    internal const int CurrentFormatVersion = 1;

    /// <summary>The version of the format.</summary>
    public int FormatVersion { get; init; } = CurrentFormatVersion;
}
