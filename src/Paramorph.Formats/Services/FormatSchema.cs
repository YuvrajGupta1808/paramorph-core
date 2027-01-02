using Corvus.Text.Json;
using Corvus.Text.Json.Validator;
using System.Text;

namespace Paramorph.Formats.Services;

/// <summary>One JSON Schema from the <c>schemas</c> folder, which is built into this library.</summary>
internal sealed class FormatSchema
{
    // The parts of a schema that may fail without a mistake: a condition that does not hold, and the
    // entries of a list that are not the one which the list has to contain.
    private static readonly string[] _searchSegments = ["/contains/", "/if/"];

    // Finding the place in a hostile text takes about 3 seconds for 1 MB. Up to this size it takes well under one.
    private const int MaxExplainedTextBytes = 128 * 1024;

    private const int ResultsCapacity = 16;
    private const string SchemaAddress = "https://github.com/YuvrajGupta1808/paramorph-core/schemas/";

    private readonly JsonSchema _schema;

    /// <summary>Loads a schema. Nothing is read from the network or from the disk.</summary>
    /// <param name="fileName">The name of the file in the <c>schemas</c> folder.</param>
    public FormatSchema(string fileName)
    {
        var options = new JsonSchema.Options(
            additionalDocumentResolver: FindBuiltInSchema,
            allowFileSystemAndHttpResolution: false);
        _schema = JsonSchema.FromText(Encoding.UTF8.GetString(ReadBuiltInSchema(fileName)), SchemaAddress + fileName, options);
    }

    /// <summary>Finds the most exact place where a text does not match the schema.</summary>
    /// <param name="text">A text that is known to be JSON.</param>
    /// <returns>The place as a JSON pointer, which may hold unknown text, or null when the text matches. Empty for a
    /// large text, where the search would take too long.</returns>
    public string? FindMismatch(ReadOnlyMemory<byte> text)
    {
        if (_schema.Validate(text))
        {
            return null;
        }

        if (text.Length > MaxExplainedTextBytes)
        {
            return string.Empty;
        }

        using var results = JsonSchemaResultsCollector.Create(JsonSchemaResultsLevel.Detailed, ResultsCapacity);
        _schema.Validate(text, results);
        var location = string.Empty;
        foreach (var result in results.EnumerateResults())
        {
            var candidate = result.GetDocumentEvaluationLocationText();
            if (!result.IsMatch && !IsSearch(result.GetEvaluationLocationText()) && candidate.Length > location.Length)
            {
                location = candidate;
            }
        }

        return location;
    }

    private static bool FindBuiltInSchema(string address, out ReadOnlyMemory<byte> schema)
    {
        var isKnown = address.StartsWith(SchemaAddress, StringComparison.Ordinal);
        schema = isKnown ? ReadBuiltInSchema(address[SchemaAddress.Length..]) : ReadOnlyMemory<byte>.Empty;
        return isKnown;
    }

    private static bool IsSearch(string evaluationLocation) =>
        _searchSegments.Any(segment => $"{evaluationLocation}/".Contains(segment, StringComparison.Ordinal));

    private static byte[] ReadBuiltInSchema(string fileName)
    {
        using var stream = typeof(FormatSchema).Assembly.GetManifestResourceStream(fileName)
            ?? throw new InvalidOperationException($"The schema {fileName} is not built in.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
