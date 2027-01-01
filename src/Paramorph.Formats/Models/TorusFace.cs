namespace Paramorph.Formats.Models;

/// <summary>A face on a ring.</summary>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="AxisDirection">The direction of the axis, with length 1.</param>
/// <param name="CentrePointMillimetres">The centre.</param>
/// <param name="Id">Names the face within one file only.</param>
/// <param name="MajorDiameterMillimetres">The diameter of the circle in the middle of the ring.</param>
/// <param name="MinorDiameterMillimetres">The thickness of the ring.</param>
public sealed record TorusFace(
    double AreaSquareMillimetres,
    Coordinates AxisDirection,
    Coordinates CentrePointMillimetres,
    string Id,
    double MajorDiameterMillimetres,
    double MinorDiameterMillimetres) : Face(AreaSquareMillimetres, Id);
