using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Checks that the measurements of a part do not contradict each other.</summary>
internal sealed class PartDescriptionRules : IFormatRules<PartDescription>
{
    /// <inheritdoc />
    public string? FindBrokenRule(PartDescription value)
    {
        if (!GeometryRules.IsOrdered(value.BoundingBox))
        {
            return "/boundingBox";
        }

        return FindBrokenFace(value.Faces) ?? FindBrokenHole(value.Holes);
    }

    private static string? FindBrokenFace(IReadOnlyList<Face> faces)
    {
        var knownIds = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < faces.Count; index++)
        {
            if (!knownIds.Add(faces[index].Id) || !GeometryRules.HasUnitDirection(faces[index]))
            {
                return $"/faces/{index}";
            }
        }

        return null;
    }

    private static string? FindBrokenHole(IReadOnlyList<Hole> holes)
    {
        var knownIds = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < holes.Count; index++)
        {
            if (!knownIds.Add(holes[index].Id) || !GeometryRules.IsUnit(holes[index].AxisDirection))
            {
                return $"/holes/{index}";
            }
        }

        return null;
    }
}
