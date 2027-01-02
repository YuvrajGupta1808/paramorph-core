using Paramorph.Formats.Models;
using Paramorph.Formats.Services;
using System.Text.Json.Nodes;

namespace Paramorph.Formats.Tests.Utils;

/// <summary>The checks that every format makes with its example files.</summary>
internal static class ExampleChecks
{
    public static void AssertEveryInvalidFileIsTested(string format, IEnumerable<string> testedNames) =>
        Assert.Equal(ExampleFiles.ListNames(format, "invalid"), testedNames.Order(StringComparer.Ordinal));

    public static void AssertRefused<TFormat>(JsonFormat<TFormat> reader, string format, string name, FormatProblem problem)
        where TFormat : class
    {
        var result = reader.Read(ExampleFiles.Read(format, "invalid", name));

        Assert.Equal(problem, result.Problem);
    }

    public static void AssertSameAfterWriting<TFormat>(JsonFormat<TFormat> reader, string format, string name)
        where TFormat : class
    {
        var text = ExampleFiles.Read(format, "valid", name);

        var result = reader.Read(text);

        Assert.True(result.IsValid, result.Problem?.ToString());
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(text), JsonNode.Parse(reader.Write(result.Value))));
    }
}
