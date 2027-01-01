namespace Paramorph.Formats.Models;

/// <summary>A flat face.</summary>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="Id">Names the face within one file only.</param>
/// <param name="Normal">The direction that points out of the part, with length 1.</param>
/// <param name="PointMillimetres">Any point on the plane of the face.</param>
public sealed record PlaneFace(
    double AreaSquareMillimetres,
    string Id,
    Coordinates Normal,
    Coordinates PointMillimetres) : Face(AreaSquareMillimetres, Id);
