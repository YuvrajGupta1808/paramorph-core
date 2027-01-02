using System.Text;
using System.Text.Json.Nodes;

namespace Paramorph.Formats.Tests.Utils;

/// <summary>Finds the example files that every repo shares.</summary>
internal static class ExampleFiles
{
    private static readonly string _schemasFolder = Path.Combine(AppContext.BaseDirectory, "schemas");

    public static IReadOnlyList<string> ListNames(string format, string kind) =>
        [.. Directory.EnumerateFiles(Path.Combine(_schemasFolder, "examples", format, kind), "*.json")
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .Order(StringComparer.Ordinal)];

    public static byte[] Read(string format, string kind, string name) =>
        File.ReadAllBytes(Path.Combine(_schemasFolder, "examples", format, kind, $"{name}.json"));

    public static JsonNode ReadNode(string format, string name) => JsonNode.Parse(Read(format, "valid", name))!;

    public static byte[] ToText(JsonNode node) => Encoding.UTF8.GetBytes(node.ToJsonString());

    public static byte[] ReadSchema(string fileName) => File.ReadAllBytes(Path.Combine(_schemasFolder, fileName));
}
