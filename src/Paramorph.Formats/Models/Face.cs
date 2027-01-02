using Paramorph.Formats.Utils;
using System.Text.Json.Serialization;

namespace Paramorph.Formats.Models;

/// <summary>One face of a part. Several faces may lie on one surface.</summary>
/// <param name="AreaSquareMillimetres">The area of the face.</param>
/// <param name="Id">Names the face within one file only.</param>
[JsonPolymorphic(TypeDiscriminatorPropertyName = FormatJson.KindName)]
[JsonDerivedType(typeof(ConeFace), "cone")]
[JsonDerivedType(typeof(CylinderFace), "cylinder")]
[JsonDerivedType(typeof(OtherFace), "other")]
[JsonDerivedType(typeof(PlaneFace), "plane")]
[JsonDerivedType(typeof(SphereFace), "sphere")]
[JsonDerivedType(typeof(TorusFace), "torus")]
public abstract record Face(double AreaSquareMillimetres, string Id);
