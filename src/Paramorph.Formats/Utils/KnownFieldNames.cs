using Paramorph.Formats.Models;
using System.Collections;
using System.Collections.Frozen;
using System.Text.Json;

namespace Paramorph.Formats.Utils;

/// <summary>The names of all fields in our formats.</summary>
internal static class KnownFieldNames
{
    private static readonly FrozenSet<string> _listNames = FindNames(IsListType);
    // The kind tells the sorts of a face or a feature apart, and is no property of a type.
    private static readonly FrozenSet<string> _names = FindNames(_ => true).Append(FormatJson.KindName).ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Tells whether one of our types has a field with this name.</summary>
    /// <param name="name">The name as it stands in JSON.</param>
    /// <returns>True when the name is ours.</returns>
    public static bool Contains(string name) => _names.Contains(name);

    /// <summary>Tells whether one of our types has a list with this name.</summary>
    /// <param name="name">The name as it stands in JSON.</param>
    /// <returns>True when the name is ours and holds a list in JSON.</returns>
    public static bool IsList(string name) => _listNames.Contains(name);

    private static FrozenSet<string> FindNames(Func<Type, bool> isWanted) => typeof(KnownFieldNames).Assembly.GetTypes()
        .Where(type => type.Namespace == typeof(PartDescription).Namespace && !IsOutsideTheFormats(type))
        .SelectMany(type => type.GetProperties())
        .Where(property => isWanted(property.PropertyType))
        .Select(property => JsonNamingPolicy.CamelCase.ConvertName(property.Name))
        .ToFrozenSet(StringComparer.Ordinal);

    // FormatProblem and FormatResult say what is wrong with a text, and coordinates are three numbers in JSON. The
    // names of their properties are in no format.
    private static bool IsOutsideTheFormats(Type type) =>
        type == typeof(Coordinates)
        || type == typeof(FormatProblem)
        || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(FormatResult<>));

    // Coordinates are a list of three numbers in JSON.
    private static bool IsListType(Type type) =>
        type == typeof(Coordinates) || (type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type));
}
