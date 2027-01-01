using Paramorph.Formats.Models;
using Paramorph.Formats.Services;
using Paramorph.Formats.Tests.Utils;
using System.Text.Json.Nodes;

namespace Paramorph.Formats.Tests.Services;

public sealed class ReceiptFormatTests
{
    private const string Format = "receipt";

    private readonly JsonFormat<Receipt> _format = JsonFormats.CreateReceipt();

    public static TheoryData<string> ValidNames => new(ExampleFiles.ListNames(Format, "valid"));

    public static TheoryData<string, FormatProblemKind, string> InvalidExamples => new()
    {
        { "change-without-before-and-after", FormatProblemKind.SchemaMismatch, "/unexpected/0" },
        { "depth-of-a-whole-part", FormatProblemKind.BrokenRule, "/asked/0" },
        { "distance-from-a-round-face", FormatProblemKind.SchemaMismatch, "/asked/0/subject" },
        { "done-without-a-measured-size", FormatProblemKind.BrokenRule, "/asked/0" },
        { "fail-without-a-reason", FormatProblemKind.BrokenRule, "/verdictReasons" },
        { "pass-from-the-quick-check", FormatProblemKind.SchemaMismatch, "/verdict" },
        { "pass-with-a-changed-kept-hole", FormatProblemKind.BrokenRule, "/verdict" },
        { "pass-with-a-missed-size", FormatProblemKind.BrokenRule, "/verdict" },
        { "pass-with-a-reason", FormatProblemKind.BrokenRule, "/verdictReasons" },
        { "pass-with-an-unexpected-change", FormatProblemKind.BrokenRule, "/verdict" },
        { "same-reason-twice", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "time-of-the-check", FormatProblemKind.SchemaMismatch, "" },
        { "unknown-verdict", FormatProblemKind.SchemaMismatch, "/verdict" },
        { "unknown-version", FormatProblemKind.SchemaMismatch, "/formatVersion" },
    };

    [Theory]
    [MemberData(nameof(ValidNames))]
    public void Write_ReturnsTheSameJson_AfterReadingAValidExample(string name)
    {
        var text = ExampleFiles.Read(Format, "valid", name);

        var result = _format.Read(text);

        Assert.True(result.IsValid, result.Problem?.ToString());
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(text), JsonNode.Parse(_format.Write(result.Value))));
    }

    [Theory]
    [MemberData(nameof(InvalidExamples))]
    public void Read_NamesTheProblem_WhenTheExampleIsInvalid(string name, FormatProblemKind kind, string location)
    {
        var text = ExampleFiles.Read(Format, "invalid", name);

        var result = _format.Read(text);

        Assert.Equal(new FormatProblem(kind, location), result.Problem);
    }

    [Fact]
    public void InvalidExamples_CoverEveryFile()
    {
        var testedNames = InvalidExamples.Select(row => row.Data.Item1).Order(StringComparer.Ordinal);

        Assert.Equal(ExampleFiles.ListNames(Format, "invalid"), testedNames);
    }

    [Fact]
    public void Write_ReturnsTheSameBytes_ForTheSameReceipt()
    {
        var text = ExampleFiles.Read(Format, "valid", "failed-change");

        var first = _format.Write(_format.Read(text).Value!);
        var second = _format.Write(_format.Read(text).Value!);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Read_LeavesThePreviousSizeEmpty_ForANewPart()
    {
        var text = ExampleFiles.Read(Format, "valid", "new-part-that-passes");

        var receipt = _format.Read(text).Value!;

        Assert.All(receipt.Asked, askedSize => Assert.Null(askedSize.PreviousMillimetres));
    }
}
