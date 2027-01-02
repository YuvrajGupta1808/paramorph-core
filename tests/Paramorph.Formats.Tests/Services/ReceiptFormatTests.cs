using Paramorph.Formats.Models;
using Paramorph.Formats.Services;
using Paramorph.Formats.Tests.Utils;
using System.Text;
using System.Text.Json.Nodes;

namespace Paramorph.Formats.Tests.Services;

public sealed class ReceiptFormatTests
{
    private const string Format = "receipt";

    private readonly JsonFormat<Receipt> _format = JsonFormats.CreateReceiptFormat();

    public static TheoryData<string> ValidNames => new(ExampleFiles.ListNames(Format, "valid"));

    public static TheoryData<string, FormatProblemKind, string> InvalidExamples => new()
    {
        { "asked-hole-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/asked/0" },
        { "change-without-before-and-after", FormatProblemKind.SchemaMismatch, "/unexpected/0" },
        { "depth-of-a-whole-part", FormatProblemKind.SchemaMismatch, "/asked/0/subject/volumeCubicMillimetres" },
        { "distance-from-a-round-face", FormatProblemKind.SchemaMismatch, "/asked/0/subject/firstFace/axisPointMillimetres" },
        { "done-with-a-wrong-size", FormatProblemKind.BrokenRule, "/asked/0" },
        { "done-without-a-measured-size", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "fail-without-a-mistake", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "fail-without-a-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "kept-face-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-among-the-side-effects", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-among-the-unexpected-changes", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/kept/0" },
        { "missed-with-the-wanted-size", FormatProblemKind.BrokenRule, "/asked/0" },
        { "missed-without-a-measured-size", FormatProblemKind.SchemaMismatch, "/asked" },
        { "negative-diameter", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "not-verified-with-a-changed-kept-hole", FormatProblemKind.SchemaMismatch, "/kept/0/isKept" },
        { "not-verified-with-a-missed-size", FormatProblemKind.SchemaMismatch, "/asked/0/isDone" },
        { "not-verified-with-a-mistake-as-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons/0" },
        { "not-verified-with-an-unexpected-change", FormatProblemKind.SchemaMismatch, "/unexpected" },
        { "not-verified-without-a-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "pass-from-the-quick-check", FormatProblemKind.SchemaMismatch, "/verdict" },
        { "pass-with-a-changed-kept-hole", FormatProblemKind.SchemaMismatch, "/kept/0/isKept" },
        { "pass-with-a-missed-size", FormatProblemKind.SchemaMismatch, "/asked/0/isDone" },
        { "pass-with-a-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "pass-with-a-size-not-measured", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "pass-with-an-unexpected-change", FormatProblemKind.SchemaMismatch, "/unexpected" },
        { "pass-without-a-check", FormatProblemKind.SchemaMismatch, "" },
        { "quick-check-only-from-the-checker", FormatProblemKind.SchemaMismatch, "/checkedBy" },
        { "reason-without-a-changed-kept-hole", FormatProblemKind.SchemaMismatch, "/kept" },
        { "reason-without-a-missed-size", FormatProblemKind.SchemaMismatch, "/asked" },
        { "reason-without-an-unexpected-change", FormatProblemKind.SchemaMismatch, "/unexpected" },
        { "reason-without-an-unmeasured-size", FormatProblemKind.SchemaMismatch, "/asked" },
        { "same-reason-twice", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "side-effect-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/sideEffects/0" },
        { "size-not-measured-without-its-reason", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "time-of-the-check", FormatProblemKind.SchemaMismatch, "" },
        { "unexpected-box-turned-inside-out", FormatProblemKind.BrokenRule, "/unexpected/3" },
        { "unknown-verdict", FormatProblemKind.SchemaMismatch, "/verdict" },
        { "unknown-version", FormatProblemKind.SchemaMismatch, "/formatVersion" },
    };

    [Theory]
    [MemberData(nameof(ValidNames))]
    public void Write_ReturnsTheSameJson_AfterReadingAValidExample(string name) =>
        ExampleChecks.AssertSameAfterWriting(_format, Format, name);

    [Theory]
    [MemberData(nameof(InvalidExamples))]
    public void Read_NamesTheProblem_WhenTheExampleIsInvalid(string name, FormatProblemKind kind, string location) =>
        ExampleChecks.AssertRefused(_format, Format, name, new FormatProblem(kind, location));

    [Fact]
    public void InvalidExamples_CoverEveryFile() =>
        ExampleChecks.AssertEveryInvalidFileIsTested(Format, InvalidExamples.Select(row => row.Data.Item1));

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

    [Theory]
    [InlineData("asked", 100, true)]
    [InlineData("asked", 101, false)]
    [InlineData("kept", 1500, true)]
    [InlineData("kept", 1501, false)]
    [InlineData("sideEffects", 3001, true)]
    [InlineData("sideEffects", 3002, false)]
    [InlineData("unexpected", 3001, true)]
    [InlineData("unexpected", 3002, false)]
    public void Read_AcceptsEntries_UpToTheLimitOfTheirList(string listName, int entryCount, bool isAccepted)
    {
        var receipt = ReadNode(listName == "sideEffects" ? "thicker-plate-with-side-effect" : "failed-change");
        var entry = receipt[listName]![0]!;
        receipt[listName] = new JsonArray([.. Enumerable.Range(0, entryCount).Select(_ => entry.DeepClone())]);

        var result = _format.Read(Encoding.UTF8.GetBytes(receipt.ToJsonString()));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Fact]
    public void Write_AcceptsTheLargestReceipt_WithTheLongestNumbers()
    {
        const double LongNumber = -12345.678901234567;
        var point = new Coordinates(LongNumber, LongNumber, LongNumber);
        var direction = new Coordinates(-0.57735026918962573, -0.57735026918962573, -0.57735026918962573);
        var feature = new FaceFeature(new TorusFace(-LongNumber, direction, point, "face-1000", -LongNumber, -LongNumber));
        var failedChange = _format.Read(ExampleFiles.Read(Format, "valid", "failed-change")).Value!;
        var largest = failedChange with
        {
            Kept = [.. Enumerable.Repeat(new KeptFeature(feature, false), 1500)],
            Unexpected = [.. Enumerable.Repeat(new FeatureChange(After: feature), 3001)],
        };

        var text = _format.Write(largest);

        Assert.True(text.Length <= _format.MaxTextBytes);
    }

    [Theory]
    [InlineData(12.001, true)]
    [InlineData(12.0011, false)]
    public void Read_AcceptsADoneSize_WithinTheTolerance(double measuredMillimetres, bool isAccepted)
    {
        var receipt = ReadNode("changed-hole-from-quick-check");
        receipt["asked"]![0]!["measuredMillimetres"] = measuredMillimetres;

        var result = _format.Read(Encoding.UTF8.GetBytes(receipt.ToJsonString()));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("firstFace")]
    [InlineData("secondFace")]
    public void Read_RefusesADistance_WhenAFaceHasAWrongDirection(string faceName)
    {
        var receipt = ReadNode("thicker-plate-with-side-effect");
        receipt["asked"]![0]!["subject"]![faceName]!["normal"]![2] = 0.5;

        var result = _format.Read(Encoding.UTF8.GetBytes(receipt.ToJsonString()));

        Assert.Equal(new FormatProblem(FormatProblemKind.BrokenRule, "/asked/0"), result.Problem);
    }

    [Theory]
    [InlineData(128 * 1024, "/verdict")]
    [InlineData((128 * 1024) + 1, "")]
    public void Read_NamesNoPlace_ForABrokenTextPastTheSearchLimit(int textBytes, string expectedLocation)
    {
        var text = new byte[textBytes];
        Array.Fill(text, (byte)' ');
        ExampleFiles.Read(Format, "invalid", "unknown-verdict").CopyTo(text, 0);

        var result = _format.Read(text);

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, expectedLocation), result.Problem);
    }

    private static JsonNode ReadNode(string name) => JsonNode.Parse(ExampleFiles.Read(Format, "valid", name))!;
}
