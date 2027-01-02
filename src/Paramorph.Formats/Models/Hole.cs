namespace Paramorph.Formats.Models;

/// <summary>A round hole with one diameter.</summary>
/// <param name="AxisDirection">The direction of the axis, with length 1. It leads away from the point, so the first
/// of Z, Y and X that is farther than 0.00001 from zero is above zero.</param>
/// <param name="AxisPointMillimetres">One end of the hole: the one with the smaller Z, then Y, then X. The other end follows from the axis direction and the depth.</param>
/// <param name="DepthMillimetres">The length of the hole along its axis.</param>
/// <param name="DiameterMillimetres">The diameter of the hole.</param>
/// <param name="Id">Names the hole within one file only.</param>
/// <param name="IsThrough">True when the hole is open at both ends.</param>
public sealed record Hole(
    Coordinates AxisDirection,
    Coordinates AxisPointMillimetres,
    double DepthMillimetres,
    double DiameterMillimetres,
    string Id,
    bool IsThrough);
