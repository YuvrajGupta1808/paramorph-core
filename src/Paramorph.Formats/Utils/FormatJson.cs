using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Paramorph.Formats.Utils;

/// <summary>The JSON settings that every format shares.</summary>
internal static class FormatJson
{
    /// <summary>The field that tells the sorts of a face or a feature apart.</summary>
    internal const string KindName = "kind";

    // The deepest format has 6 levels. More means somebody tries to use up the stack.
    private const int MaxDepth = 16;

    private const string VersionName = "formatVersion";

    private static readonly JsonDocumentOptions _documentOptions = new()
    {
        AllowDuplicateProperties = false,
        MaxDepth = MaxDepth,
    };

    private static readonly JsonSerializerOptions _serializerOptions = CreateSerializerOptions();

    /// <summary>The place of the version in every format, as a JSON pointer.</summary>
    internal static string VersionLocation => $"/{VersionName}";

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

    /// <summary>Tells whether a text names another version than the one that is read.</summary>
    /// <param name="text">A text that is known to be JSON.</param>
    /// <param name="formatVersion">The version that is read.</param>
    /// <returns>True when the version is there and is not exactly this whole number.</returns>
    public static bool HasOtherVersion(ReadOnlyMemory<byte> text, int formatVersion)
    {
        using var document = JsonDocument.Parse(text, _documentOptions);
        if (document.RootElement.ValueKind != JsonValueKind.Object
            || !document.RootElement.TryGetProperty(VersionName, out var version))
        {
            return false;
        }

        return version.ValueKind != JsonValueKind.Number
            || !version.TryGetInt32(out var number)
            || number != formatVersion;
    }

    /// <summary>Tells whether a text is JSON in which no object gives a field twice.</summary>
    /// <param name="text">The text in UTF-8.</param>
    /// <returns>True when it can be read.</returns>
    public static bool IsJson(ReadOnlyMemory<byte> text)
    {
        // The JSON reader looks at the letters of a name late and then fails in another way.
        if (!Utf8.IsValid(text.Span))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(text, _documentOptions);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            // A name holds half of a two-part letter, such as "\ud800".
            return false;
        }
    }

    /// <summary>Cuts a JSON pointer at the first name that none of our types has, because it may be hostile text.</summary>
    /// <param name="location">A JSON pointer into a text that was refused.</param>
    /// <returns>The known start of the pointer.</returns>
    public static string KeepKnownNames(string location)
    {
        var segments = location.Split('/');
        var knownSegments = segments.Skip(1).TakeWhile((segment, index) => IsKnownSegment(segment, parent: segments[index]));
        return string.Concat(knownSegments.Select(segment => $"/{segment}"));
    }

    /// <summary>Turns a value into text.</summary>
    /// <typeparam name="TFormat">The type that holds the format.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The text in UTF-8.</returns>
    /// <exception cref="InvalidOperationException">
    /// The value holds what no text can say: a number that is not finite, an empty required field, a word that is
    /// not in its list or a type of face or feature that the format does not have.
    /// </exception>
    public static byte[] Serialize<TFormat>(TFormat value)
    {
        try
        {
            return JsonSerializer.SerializeToUtf8Bytes(value, _serializerOptions);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException("The value holds a number that is not finite.", exception);
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException("The value holds an empty required field or a word that is not in its list.", exception);
        }
        catch (NotSupportedException exception)
        {
            throw new InvalidOperationException("The value holds a type that the format does not have.", exception);
        }
    }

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

    // A number is a place in a list only after the name of a list. Anywhere else it is an unknown name.
    private static bool IsKnownSegment(string segment, string parent) =>
        KnownFieldNames.Contains(segment)
        || (KnownFieldNames.IsList(parent) && int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out _));
}
