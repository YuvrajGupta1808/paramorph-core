using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Paramorph.Formats.Utils;

/// <summary>The JSON settings that every format shares.</summary>
internal static class FormatJson
{
    // The deepest format has 7 levels. More means somebody tries to use up the stack.
    private const int MaxDepth = 16;

    private static readonly JsonDocumentOptions _documentOptions = new()
    {
        AllowDuplicateProperties = false,
        MaxDepth = MaxDepth,
    };

    private static readonly JsonSerializerOptions _serializerOptions = CreateSerializerOptions();

    /// <summary>The settings themselves, so that a test can compare the types with the schemas.</summary>
    internal static JsonSerializerOptions SerializerOptions => _serializerOptions;

    /// <summary>Turns a text that matches its schema into a value.</summary>
    /// <typeparam name="TFormat">The type that holds the format.</typeparam>
    /// <param name="text">The text in UTF-8.</param>
    /// <returns>The value.</returns>
    /// <exception cref="JsonException">The type and its schema do not agree, which is a bug.</exception>
    public static TFormat Deserialize<TFormat>(ReadOnlyMemory<byte> text) =>
        JsonSerializer.Deserialize<TFormat>(text.Span, _serializerOptions)
        ?? throw new JsonException("A text that matches its schema is never null.");

    /// <summary>Tells whether a text is JSON in which no object gives a field twice.</summary>
    /// <param name="text">The text in UTF-8.</param>
    /// <returns>True when it can be read.</returns>
    public static bool IsJson(ReadOnlyMemory<byte> text)
    {
        try
        {
            using var document = JsonDocument.Parse(text, _documentOptions);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>Cuts a JSON pointer at the first name that none of our types has, because it may be hostile text.</summary>
    /// <param name="location">A JSON pointer into a text that was refused.</param>
    /// <returns>The known start of the pointer.</returns>
    public static string KeepKnownNames(string location)
    {
        var knownSegments = location.Split('/').Skip(1).TakeWhile(IsKnownSegment);
        return string.Concat(knownSegments.Select(segment => $"/{segment}"));
    }

    /// <summary>Turns a value into text.</summary>
    /// <typeparam name="TFormat">The type that holds the format.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The text in UTF-8.</returns>
    public static byte[] Serialize<TFormat>(TFormat value) => JsonSerializer.SerializeToUtf8Bytes(value, _serializerOptions);

    private static JsonSerializerOptions CreateSerializerOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerOptions.Strict)
        {
            AllowOutOfOrderMetadataProperties = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            MaxDepth = MaxDepth,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false));
        return options;
    }

    private static bool IsKnownSegment(string segment) =>
        KnownFieldNames.Contains(segment) || int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out _);
}
