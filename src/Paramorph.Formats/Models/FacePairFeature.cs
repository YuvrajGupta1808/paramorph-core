namespace Paramorph.Formats.Models;

/// <summary>Two flat faces with a distance between them, such as a thickness.</summary>
/// <param name="FirstFace">The flat face that the distance starts at.</param>
/// <param name="SecondFace">The flat face that the distance ends at.</param>
public sealed record FacePairFeature(
    Face FirstFace,
    Face SecondFace) : Feature;
