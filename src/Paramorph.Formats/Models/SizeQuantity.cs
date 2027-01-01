namespace Paramorph.Formats.Models;

/// <summary>A size that somebody can ask for.</summary>
public enum SizeQuantity
{
    /// <summary>The depth of a hole.</summary>
    Depth,

    /// <summary>The diameter of a hole.</summary>
    Diameter,

    /// <summary>The distance between two faces.</summary>
    Distance,

    /// <summary>The place of a hole along X.</summary>
    PositionX,

    /// <summary>The place of a hole along Y.</summary>
    PositionY,

    /// <summary>The place of a hole along Z.</summary>
    PositionZ,

    /// <summary>The size of the whole part along X.</summary>
    SizeX,

    /// <summary>The size of the whole part along Y.</summary>
    SizeY,

    /// <summary>The size of the whole part along Z.</summary>
    SizeZ,
}
