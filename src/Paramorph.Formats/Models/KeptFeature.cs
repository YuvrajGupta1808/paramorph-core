namespace Paramorph.Formats.Models;

/// <summary>Something that had to stay as it was.</summary>
/// <param name="Feature">The hole or face, as it was before.</param>
/// <param name="IsKept">True when it did not change.</param>
public sealed record KeptFeature(
    Feature Feature,
    bool IsKept);
