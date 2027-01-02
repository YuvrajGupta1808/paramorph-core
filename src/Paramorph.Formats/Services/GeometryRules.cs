using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Rules about shapes that more than one format needs.</summary>
internal static class GeometryRules
{
    // Binary numbers put a value at a limit just past it: 1.00001 minus 1 is more than 0.00001. This is far below
    // both tolerances.
    private const double RoundingError = 1e-9;

    // A direction that was saved with six decimals still passes.
    private const double UnitLengthTolerance = 1e-5;

    // The volume and the box are measured apart, so a block may be larger than its box by rounding.
    private const double VolumeToleranceRatio = 1e-6;

    /// <summary>Tells whether a volume fits into the box around it.</summary>
    /// <param name="volumeCubicMillimetres">The volume of a part.</param>
    /// <param name="box">The box around the part.</param>
    /// <returns>True when the volume is not larger than the box.</returns>
    public static bool FitsInto(double volumeCubicMillimetres, BoundingBox box)
    {
        var boxVolumeCubicMillimetres = (box.MaximumMillimetres.X - box.MinimumMillimetres.X)
            * (box.MaximumMillimetres.Y - box.MinimumMillimetres.Y)
            * (box.MaximumMillimetres.Z - box.MinimumMillimetres.Z);
        return volumeCubicMillimetres <= boxVolumeCubicMillimetres * (1 + VolumeToleranceRatio + RoundingError);
    }

    /// <summary>Tells whether the direction of a face, if it has one, has length 1.</summary>
    /// <param name="face">The face to check.</param>
    /// <returns>True when there is no direction or its length is 1.</returns>
    public static bool HasUnitDirection(Face face) => face switch
    {
        ConeFace cone => IsUnit(cone.AxisDirection),
        CylinderFace cylinder => IsUnit(cylinder.AxisDirection),
        OtherFace or SphereFace => true,
        PlaneFace plane => IsUnit(plane.Normal),
        TorusFace torus => IsUnit(torus.AxisDirection),
        _ => throw new ArgumentOutOfRangeException(nameof(face)),
    };

    /// <summary>Tells whether the two corners of a box are the right way round.</summary>
    /// <param name="box">The box to check.</param>
    /// <returns>True when the box has a size above zero along each axis.</returns>
    public static bool IsOrdered(BoundingBox box) =>
        box.MinimumMillimetres.X < box.MaximumMillimetres.X
        && box.MinimumMillimetres.Y < box.MaximumMillimetres.Y
        && box.MinimumMillimetres.Z < box.MaximumMillimetres.Z;

    /// <summary>Tells whether a direction has length 1.</summary>
    /// <param name="direction">The direction to check.</param>
    /// <returns>True when its length is 1 within the tolerance.</returns>
    public static bool IsUnit(Coordinates direction) => Math.Abs(direction.Length - 1) <= UnitLengthTolerance + RoundingError;

    // A part within the tolerance of zero is a rounding error and says nothing about the direction.
    private static bool LeadsUpwards(Coordinates direction)
    {
        double[] partsInOrder = [direction.Z, direction.Y, direction.X];
        return partsInOrder.FirstOrDefault(part => Math.Abs(part) > UnitLengthTolerance) > 0;
    }

    /// <summary>Tells whether a hole is described from its lower end, with a direction of length 1.</summary>
    /// <param name="hole">The hole to check.</param>
    /// <returns>True when its direction has length 1 and the first of Z, Y and X that is farther than 0.00001 from
    /// zero is above zero.</returns>
    public static bool IsSound(Hole hole) => IsUnit(hole.AxisDirection) && LeadsUpwards(hole.AxisDirection);

    /// <summary>Tells whether a distance lies between two faces with directions of length 1.</summary>
    /// <param name="pair">The two faces to check.</param>
    /// <returns>True when they are not the same face and each direction has length 1.</returns>
    public static bool IsSound(FacePairFeature pair) =>
        pair.FirstFace.Id != pair.SecondFace.Id && HasUnitDirection(pair.FirstFace) && HasUnitDirection(pair.SecondFace);

    /// <summary>Tells whether the shape of a feature does not contradict itself.</summary>
    /// <param name="feature">The feature to check.</param>
    /// <returns>True when its directions have length 1 and its box is the right way round and holds the volume.</returns>
    public static bool IsSound(Feature feature) => feature switch
    {
        FaceFeature face => HasUnitDirection(face.Face),
        FacePairFeature pair => IsSound(pair),
        HoleFeature hole => IsSound(hole.Hole),
        PartFeature part => IsOrdered(part.BoundingBox) && FitsInto(part.VolumeCubicMillimetres, part.BoundingBox),
        _ => throw new ArgumentOutOfRangeException(nameof(feature)),
    };
}
