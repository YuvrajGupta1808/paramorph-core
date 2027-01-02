using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Rules about shapes that more than one format needs.</summary>
internal static class GeometryRules
{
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
        return volumeCubicMillimetres <= boxVolumeCubicMillimetres * (1 + VolumeToleranceRatio);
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
    public static bool IsUnit(Coordinates direction) => Math.Abs(direction.Length - 1) <= UnitLengthTolerance;

    /// <summary>Tells whether the shape of a feature does not contradict itself.</summary>
    /// <param name="feature">The feature to check.</param>
    /// <returns>True when its directions have length 1 and its box is the right way round and holds the volume.</returns>
    public static bool IsSound(Feature feature) => feature switch
    {
        FaceFeature face => HasUnitDirection(face.Face),
        FacePairFeature pair => HasUnitDirection(pair.FirstFace) && HasUnitDirection(pair.SecondFace),
        HoleFeature hole => IsUnit(hole.Hole.AxisDirection),
        PartFeature part => IsOrdered(part.BoundingBox) && FitsInto(part.VolumeCubicMillimetres, part.BoundingBox),
        _ => throw new ArgumentOutOfRangeException(nameof(feature)),
    };
}
