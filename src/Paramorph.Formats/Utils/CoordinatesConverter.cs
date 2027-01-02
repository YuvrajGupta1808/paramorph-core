using Paramorph.Formats.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Paramorph.Formats.Utils;

/// <summary>Reads and writes coordinates as a list of three numbers.</summary>
internal sealed class CoordinatesConverter : JsonConverter<Coordinates>
{
    /// <inheritdoc />
    public override Coordinates Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException();
        }

        var coordinates = new Coordinates(ReadNumber(ref reader), ReadNumber(ref reader), ReadNumber(ref reader));
        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException();
        }

        return coordinates;
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Coordinates value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.X);
        writer.WriteNumberValue(value.Y);
        writer.WriteNumberValue(value.Z);
        writer.WriteEndArray();
    }

    private static double ReadNumber(ref Utf8JsonReader reader)
    {
        if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
        {
            throw new JsonException();
        }

        return reader.GetDouble();
    }
}
