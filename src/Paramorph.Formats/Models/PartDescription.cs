namespace Paramorph.Formats.Models;

/// <summary>What was measured on one part. It holds no name and no text from the part's file.</summary>
/// <param name="BoundingBox">The box around the part.</param>
/// <param name="Faces">Every face of the part.</param>
/// <param name="Holes">Every round hole of the part.</param>
/// <param name="VolumeCubicMillimetres">The volume of the part.</param>
public sealed record PartDescription(
    BoundingBox BoundingBox,
    IReadOnlyList<Face> Faces,
    IReadOnlyList<Hole> Holes,
    double VolumeCubicMillimetres)
{
    /// <summary>The version that this code reads and writes.</summary>
    internal const int CurrentFormatVersion = 1;

    /// <summary>The version of the format.</summary>
    public int FormatVersion { get; init; } = CurrentFormatVersion;
}
