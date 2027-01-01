namespace Paramorph.Formats.Services;

/// <summary>The rules of a format that a schema cannot express.</summary>
/// <typeparam name="TFormat">The format that the rules belong to.</typeparam>
internal interface IFormatRules<in TFormat>
{
    /// <summary>Finds the first value that contradicts another one.</summary>
    /// <param name="value">A value that already matches its schema.</param>
    /// <returns>The place of the contradiction as a JSON pointer, or null when there is none.</returns>
    public string? FindBrokenRule(TFormat value);
}
