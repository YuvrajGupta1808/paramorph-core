namespace Paramorph.Formats.Models;

/// <summary>Why a text was refused.</summary>
/// <param name="Kind">What is wrong.</param>
/// <param name="Location">
/// The most exact place that is known, as a JSON pointer made of known field names only. It is empty for
/// the whole text, and for a schema problem in a text over 128 KB unless the version is wrong. It never
/// repeats unknown text. A text with several problems gets one of their places.
/// </param>
public sealed record FormatProblem(
    FormatProblemKind Kind,
    string Location);
