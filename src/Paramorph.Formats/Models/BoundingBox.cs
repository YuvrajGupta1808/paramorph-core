namespace Paramorph.Formats.Models;

/// <summary>The smallest box along the axes that holds a part.</summary>
/// <param name="MaximumMillimetres">The corner with the largest coordinates.</param>
/// <param name="MinimumMillimetres">The corner with the smallest coordinates.</param>
public sealed record BoundingBox(
    Coordinates MaximumMillimetres,
    Coordinates MinimumMillimetres);
