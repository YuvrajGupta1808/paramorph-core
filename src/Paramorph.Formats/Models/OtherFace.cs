namespace Paramorph.Formats.Models;

/// <summary>A face on any other surface, such as a free form.</summary>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="Id">Names the face within one file only.</param>
public sealed record OtherFace(
    double AreaSquareMillimetres,
    string Id) : Face(AreaSquareMillimetres, Id);
