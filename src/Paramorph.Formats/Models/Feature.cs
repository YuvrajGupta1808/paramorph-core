using Paramorph.Formats.Utils;
using System.Text.Json.Serialization;

namespace Paramorph.Formats.Models;

/// <summary>A thing on a part that a receipt talks about.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = FormatJson.KindName)]
[JsonDerivedType(typeof(FaceFeature), "face")]
[JsonDerivedType(typeof(FacePairFeature), "facePair")]
[JsonDerivedType(typeof(HoleFeature), "hole")]
[JsonDerivedType(typeof(PartFeature), "part")]
public abstract record Feature;
