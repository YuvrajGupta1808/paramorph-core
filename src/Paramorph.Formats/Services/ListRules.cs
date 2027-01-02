namespace Paramorph.Formats.Services;

/// <summary>Looks through the lists of a format.</summary>
internal static class ListRules
{
    /// <summary>Finds the first broken entry of a list.</summary>
    /// <typeparam name="TEntry">The type of the entries.</typeparam>
    /// <param name="entries">The list.</param>
    /// <param name="location">The place of the list as a JSON pointer.</param>
    /// <param name="isBroken">Tells whether one entry is broken.</param>
    /// <returns>The place of the entry as a JSON pointer, or null when none is broken.</returns>
    public static string? FindBrokenEntry<TEntry>(IReadOnlyList<TEntry> entries, string location, Func<TEntry, bool> isBroken)
    {
        for (var index = 0; index < entries.Count; index++)
        {
            if (isBroken(entries[index]))
            {
                return $"{location}/{index}";
            }
        }

        return null;
    }
}
