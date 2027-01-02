using Paramorph.Formats.Utils;
using System.Text.Json.Serialization;

namespace Paramorph.Formats.Models;

/// <summary>A place or a direction in space. In JSON it is a list of three numbers.</summary>
/// <param name="X">The part along the X axis.</param>
/// <param name="Y">The part along the Y axis.</param>
/// <param name="Z">The part along the Z axis.</param>
[JsonConverter(typeof(CoordinatesConverter))]
public readonly record struct Coordinates(double X, double Y, double Z)
{
    /// <summary>The distance from the origin.</summary>
    [JsonIgnore]
    public double Length => Math.Sqrt((X * X) + (Y * Y) + (Z * Z));
}
