using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Checks that the measurements of a part do not contradict each other.</summary>
internal sealed class PartDescriptionRules : IFormatRules<PartDescription>
{
    private const string BoundingBoxLocation = "/boundingBox";
    private const string FacesLocation = "/faces";
    private const string HolesLocation = "/holes";
    private const string VolumeLocation = "/volumeCubicMillimetres";

    /// <inheritdoc />
    public string? FindBrokenRule(PartDescription value)
    {
        if (!GeometryRules.IsOrdered(value.BoundingBox))
        {
            return BoundingBoxLocation;
        }

        if (!GeometryRules.FitsInto(value.VolumeCubicMillimetres, value.BoundingBox))
        {
            return VolumeLocation;
        }

        return FindBrokenFace(value.Faces) ?? FindBrokenHole(value.Holes);
    }

    private static string? FindBrokenFace(IReadOnlyList<Face> faces)
    {
        var knownIds = new HashSet<string>(StringComparer.Ordinal);
        return ListRules.FindBrokenEntry(faces, FacesLocation, face => !knownIds.Add(face.Id) || !GeometryRules.HasUnitDirection(face));
    }

    private static string? FindBrokenHole(IReadOnlyList<Hole> holes)
    {
        var knownIds = new HashSet<string>(StringComparer.Ordinal);
        return ListRules.FindBrokenEntry(holes, HolesLocation, hole => !knownIds.Add(hole.Id) || !GeometryRules.IsSound(hole));
    }
}
