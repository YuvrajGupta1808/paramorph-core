namespace Paramorph.Formats.Models;

/// <summary>Why a text was refused.</summary>
public enum FormatProblemKind
{
    /// <summary>Each value is allowed on its own, but together they break a rule of the format.</summary>
    BrokenRule,

    /// <summary>The text is not JSON in valid UTF-8, gives a field twice, or is nested more than 16 levels deep.</summary>
    NotJson,

    /// <summary>A field is missing, unknown, of the wrong type or out of range, or the version is another one.</summary>
    SchemaMismatch,

    /// <summary>The text is larger than its format allows.</summary>
    TooLarge,
}
