namespace Paramorph.Formats.Models;

/// <summary>One hole.</summary>
/// <param name="Hole">The hole with its place and size.</param>
public sealed record HoleFeature(
    Hole Hole) : Feature;
