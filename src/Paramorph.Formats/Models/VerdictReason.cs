namespace Paramorph.Formats.Models;

/// <summary>Why a check did not pass.</summary>
public enum VerdictReason
{
    /// <summary>A size that was asked for is not there.</summary>
    AskedSizeMissed,

    /// <summary>A size that was asked for could not be measured.</summary>
    AskedSizeNotMeasured,

    /// <summary>A file could not be read.</summary>
    FileUnreadable,

    /// <summary>Something that had to stay did not.</summary>
    KeptFeatureChanged,

    /// <summary>The two parts have a shape that cannot be compared.</summary>
    NotComparable,

    /// <summary>The part is not one closed, valid solid.</summary>
    NotOneSolid,

    /// <summary>Only the quick check ran.</summary>
    QuickCheckOnly,

    /// <summary>The check took too long.</summary>
    TimeLimit,

    /// <summary>Something changed without being asked.</summary>
    UnexpectedChange,
}
