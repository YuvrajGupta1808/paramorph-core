namespace Paramorph.Formats.Models;

/// <summary>Something that appeared, changed or disappeared.</summary>
/// <param name="After">What it is now. Empty when it is gone.</param>
/// <param name="Before">What it was. Empty when it is new.</param>
public sealed record FeatureChange(
    Feature? After = null,
    Feature? Before = null);
