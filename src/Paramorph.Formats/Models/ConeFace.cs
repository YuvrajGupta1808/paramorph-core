namespace Paramorph.Formats.Models;

/// <summary>A face on a cone.</summary>
/// <param name="ApexPointMillimetres">The tip of the cone.</param>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="AxisDirection">The direction of the axis, with length 1.</param>
/// <param name="HalfAngleDegrees">The angle between the axis and the surface.</param>
/// <param name="Id">Names the face within one file only.</param>
public sealed record ConeFace(
    Coordinates ApexPointMillimetres,
    double AreaSquareMillimetres,
    Coordinates AxisDirection,
    double HalfAngleDegrees,
    string Id) : Face(AreaSquareMillimetres, Id);
