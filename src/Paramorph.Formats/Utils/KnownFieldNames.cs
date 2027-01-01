using Paramorph.Formats.Models;
using System.Collections.Frozen;
using System.Text.Json;

namespace Paramorph.Formats.Utils;

/// <summary>The names of all fields in our formats.</summary>
internal static class KnownFieldNames
{
    private static readonly FrozenSet<string> _names = typeof(KnownFieldNames).Assembly.GetTypes()
        .Where(type => type.Namespace == typeof(PartDescription).Namespace)
        .SelectMany(type => type.GetProperties())
        .Select(property => JsonNamingPolicy.CamelCase.ConvertName(property.Name))
        .ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Tells whether one of our types has a field with this name.</summary>
    /// <param name="name">The name as it stands in JSON.</param>
    /// <returns>True when the name is ours.</returns>
    public static bool Contains(string name) => _names.Contains(name);
}
