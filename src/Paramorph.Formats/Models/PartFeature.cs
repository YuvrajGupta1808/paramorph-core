namespace Paramorph.Formats.Models;

/// <summary>The part as a whole.</summary>
/// <param name="BoundingBox">The box around the part.</param>
/// <param name="VolumeCubicMillimetres">The volume of the part.</param>
public sealed record PartFeature(
    BoundingBox BoundingBox,
    double VolumeCubicMillimetres) : Feature;
