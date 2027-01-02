namespace Paramorph.Formats.Models;

/// <summary>Two different flat faces with a distance between them, such as a thickness.</summary>
/// <param name="FirstFace">The flat face that the distance starts at.</param>
/// <param name="SecondFace">The flat face that the distance ends at.</param>
// The type is Face and not PlaneFace, so that the JSON of each face names its kind. The schema refuses any
// other kind than a plane.
public sealed record FacePairFeature(
    Face FirstFace,
    Face SecondFace) : Feature;
