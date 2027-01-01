namespace Paramorph.Formats.Models;

/// <summary>The first problem that was found in a text.</summary>
/// <param name="Kind">What is wrong.</param>
/// <param name="Location">
/// Where it is, or the object around it, as a JSON pointer made of known field names only.
/// It never repeats unknown text.
/// </param>
public sealed record FormatProblem(
    FormatProblemKind Kind,
    string Location);
