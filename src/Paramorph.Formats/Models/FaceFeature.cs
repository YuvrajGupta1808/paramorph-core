namespace Paramorph.Formats.Models;

/// <summary>One face.</summary>
/// <param name="Face">The face with its place and size.</param>
public sealed record FaceFeature(
    Face Face) : Feature;
