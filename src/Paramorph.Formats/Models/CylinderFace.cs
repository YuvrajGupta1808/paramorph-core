namespace Paramorph.Formats.Models;

/// <summary>A face on a cylinder.</summary>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="AxisDirection">The direction of the axis, with length 1.</param>
/// <param name="AxisPointMillimetres">Any point on the axis.</param>
/// <param name="DiameterMillimetres">The diameter of the cylinder.</param>
/// <param name="Id">Names the face within one file only.</param>
public sealed record CylinderFace(
    double AreaSquareMillimetres,
    Coordinates AxisDirection,
    Coordinates AxisPointMillimetres,
    double DiameterMillimetres,
    string Id) : Face(AreaSquareMillimetres, Id);
