namespace Paramorph.Formats.Models;

/// <summary>A face on a sphere.</summary>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="CentrePointMillimetres">The centre.</param>
/// <param name="DiameterMillimetres">The diameter of the sphere.</param>
/// <param name="Id">Names the face within one file only.</param>
public sealed record SphereFace(
    double AreaSquareMillimetres,
    Coordinates CentrePointMillimetres,
    double DiameterMillimetres,
    string Id) : Face(AreaSquareMillimetres, Id);
