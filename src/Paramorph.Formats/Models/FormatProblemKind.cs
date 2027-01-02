namespace Paramorph.Formats.Models;

/// <summary>Why a text was refused.</summary>
public enum FormatProblemKind
{
    /// <summary>Each value is allowed, but they contradict each other.</summary>
    BrokenRule,

    /// <summary>The text is not JSON in valid UTF-8, gives a field twice, or is nested more than 16 levels deep.</summary>
    NotJson,

    /// <summary>A field is missing, unknown or out of range.</summary>
    SchemaMismatch,

    /// <summary>The text is larger than any allowed file.</summary>
    TooLarge,
}
