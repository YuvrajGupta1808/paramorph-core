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
        { "asked-distance-given-twice", FormatProblemKind.BrokenRule, "/asked/1" },
        { "asked-hole-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/asked/0" },
        { "asked-size-given-twice", FormatProblemKind.BrokenRule, "/asked/1" },
        { "change-of-nothing-but-the-id", FormatProblemKind.BrokenRule, "/sideEffects/0" },
        { "change-that-changes-nothing", FormatProblemKind.BrokenRule, "/sideEffects/0" },
        { "change-without-before-and-after", FormatProblemKind.SchemaMismatch, "/unexpected/0" },
        { "depth-of-a-whole-part", FormatProblemKind.SchemaMismatch, "/asked/0/subject/volumeCubicMillimetres" },
        { "distance-from-a-face-to-itself", FormatProblemKind.BrokenRule, "/asked/0" },
        { "distance-from-a-round-face", FormatProblemKind.SchemaMismatch, "/asked/0/subject/firstFace/axisPointMillimetres" },
        { "distance-of-a-hole", FormatProblemKind.SchemaMismatch, "/asked/0/subject/secondFace" },
        { "done-with-a-wrong-size", FormatProblemKind.BrokenRule, "/asked/0" },
        { "done-without-a-measured-size", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "fail-without-a-mistake", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "fail-without-a-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "hole-in-both-lists-of-changes", FormatProblemKind.BrokenRule, "/unexpected/0" },
        { "kept-face-among-the-side-effects", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-face-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-among-the-side-effects", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-among-the-unexpected-changes", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-from-its-upper-end", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-listed-twice", FormatProblemKind.BrokenRule, "/kept/1" },
        { "kept-hole-that-was-changed-as-asked", FormatProblemKind.BrokenRule, "/kept/0" },
        { "kept-hole-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/kept/0" },
        { "missed-with-the-wanted-size", FormatProblemKind.BrokenRule, "/asked/0" },
        { "missed-without-a-measured-size", FormatProblemKind.SchemaMismatch, "/asked" },
        { "missing-version", FormatProblemKind.SchemaMismatch, "/formatVersion" },
        { "negative-diameter", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "not-verified-with-a-changed-kept-hole", FormatProblemKind.SchemaMismatch, "/kept/0/isKept" },
        { "not-verified-with-a-missed-size", FormatProblemKind.SchemaMismatch, "/asked/0/isDone" },
        { "not-verified-with-a-mistake-as-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons/0" },
        { "not-verified-with-an-unexpected-change", FormatProblemKind.SchemaMismatch, "/unexpected" },
        { "not-verified-without-a-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "outer-size-of-a-hole", FormatProblemKind.SchemaMismatch, "/asked/0/subject/volumeCubicMillimetres" },
        { "part-changed-twice", FormatProblemKind.BrokenRule, "/unexpected/3" },
        { "pass-from-the-quick-check", FormatProblemKind.SchemaMismatch, "/verdict" },
        { "pass-with-a-changed-kept-hole", FormatProblemKind.SchemaMismatch, "/kept/0/isKept" },
        { "pass-with-a-missed-size", FormatProblemKind.SchemaMismatch, "/asked/0/isDone" },
        { "pass-with-a-reason", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "pass-with-a-size-not-measured", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "pass-with-an-unexpected-change", FormatProblemKind.SchemaMismatch, "/unexpected" },
        { "pass-without-a-check", FormatProblemKind.SchemaMismatch, "" },
        { "position-of-a-whole-part", FormatProblemKind.SchemaMismatch, "/asked/0/subject/volumeCubicMillimetres" },
        { "quick-check-only-from-the-checker", FormatProblemKind.SchemaMismatch, "/checkedBy" },
        { "reason-without-a-changed-kept-hole", FormatProblemKind.SchemaMismatch, "/kept" },
        { "reason-without-a-missed-size", FormatProblemKind.SchemaMismatch, "/asked" },
        { "reason-without-an-unexpected-change", FormatProblemKind.SchemaMismatch, "/unexpected" },
        { "reason-without-an-unmeasured-size", FormatProblemKind.SchemaMismatch, "/asked" },
        { "same-reason-twice", FormatProblemKind.SchemaMismatch, "/verdictReasons" },
        { "side-effect-listed-twice", FormatProblemKind.BrokenRule, "/sideEffects/4" },
        { "side-effect-that-changes-its-kind", FormatProblemKind.SchemaMismatch, "/sideEffects/0/before/kind" },
        { "side-effect-with-a-wrong-direction", FormatProblemKind.BrokenRule, "/sideEffects/0" },
        { "size-not-measured-without-its-reason", FormatProblemKind.SchemaMismatch, "/asked/0/measuredMillimetres" },
        { "size-without-a-quantity", FormatProblemKind.SchemaMismatch, "/asked/0/quantity" },
        { "time-of-the-check", FormatProblemKind.SchemaMismatch, "" },
        { "two-changes-of-the-same-thing", FormatProblemKind.BrokenRule, "/sideEffects/4" },
        { "two-changes-with-the-same-result", FormatProblemKind.BrokenRule, "/sideEffects/4" },
        { "unexpected-box-turned-inside-out", FormatProblemKind.BrokenRule, "/unexpected/3" },
        { "unknown-verdict", FormatProblemKind.SchemaMismatch, "/verdict" },
        { "unknown-version", FormatProblemKind.SchemaMismatch, "/formatVersion" },
        { "volume-larger-than-its-box", FormatProblemKind.BrokenRule, "/unexpected/2" },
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

    [Fact]
    public void Write_Throws_WhenAWordIsNotInItsList()
    {
        var receipt = _format.Read(ExampleFiles.Read(Format, "valid", "failed-change")).Value!;

        Assert.Throws<InvalidOperationException>(() => _format.Write(receipt with { Verdict = (Verdict)99 }));
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(1, FormatProblemKind.TooLarge)]
    public void Read_RefusesText_OnePastTheLargestSize(int extraByteCount, FormatProblemKind? expectedKind)
    {
        var text = new byte[(4 * 1024 * 1024) + extraByteCount];
        Array.Fill(text, (byte)' ');
        ExampleFiles.Read(Format, "valid", "failed-change").CopyTo(text, 0);

        var result = _format.Read(text);

        Assert.Equal(expectedKind, result.Problem?.Kind);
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
        var receipt = ExampleFiles.ReadNode(Format, listName == "sideEffects" ? "thicker-plate-with-side-effect" : "failed-change");
        var entry = receipt[listName]![0]!;
        receipt[listName] = new JsonArray(
            [.. Enumerable.Range(1, entryCount).Select(number => BuildEntry(listName, entry, number))]);

        var result = _format.Read(ExampleFiles.ToText(receipt));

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
            Kept = [.. Enumerable.Range(1, 1500).Select(number => new KeptFeature(WithFaceId(feature, number), false))],
            Unexpected = [.. Enumerable.Range(1, 3001).Select(number => new FeatureChange(After: WithFaceId(feature, number)))],
        };

        var text = _format.Write(largest);

        Assert.True(text.Length <= _format.MaxTextBytes);
    }

    [Theory]
    [InlineData(12, 12.001, true)]
    [InlineData(12, 12.0011, false)]
    [InlineData(20, 20.001, true)]
    [InlineData(100, 100.001, true)]
    [InlineData(100, 100.0011, false)]
    public void Read_AcceptsADoneSize_WithinTheTolerance(double wantedMillimetres, double measuredMillimetres, bool isAccepted)
    {
        var receipt = ExampleFiles.ReadNode(Format, "changed-hole-from-quick-check");
        receipt["asked"]![0]!["wantedMillimetres"] = wantedMillimetres;
        receipt["asked"]![0]!["measuredMillimetres"] = measuredMillimetres;

        var result = _format.Read(ExampleFiles.ToText(receipt));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Fact]
    public void Read_NamesTheFeature_WhenItsKindIsUnknown()
    {
        var receipt = ExampleFiles.ReadNode(Format, "changed-hole-from-quick-check");
        receipt["kept"]![0]!["feature"]!["kind"] = "edge";

        var result = _format.Read(ExampleFiles.ToText(receipt));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/kept/0/feature"), result.Problem);
    }

    // A length is above zero, and a position stays within the limit of the coordinates.
    [Theory]
    [InlineData("changed-hole-from-quick-check", "measuredMillimetres", -1)]
    [InlineData("changed-hole-from-quick-check", "previousMillimetres", -1)]
    [InlineData("changed-hole-from-quick-check", "wantedMillimetres", -1)]
    [InlineData("hole-moved-below-zero", "measuredMillimetres", 100_001)]
    [InlineData("hole-moved-below-zero", "previousMillimetres", 100_001)]
    [InlineData("hole-moved-below-zero", "wantedMillimetres", 100_001)]
    [InlineData("new-part-that-passes", "measuredMillimetres", -1)]
    [InlineData("new-part-that-passes", "previousMillimetres", -1)]
    [InlineData("new-part-that-passes", "wantedMillimetres", -1)]
    [InlineData("thicker-plate-with-side-effect", "measuredMillimetres", -1)]
    [InlineData("thicker-plate-with-side-effect", "previousMillimetres", -1)]
    [InlineData("thicker-plate-with-side-effect", "wantedMillimetres", -1)]
    public void Read_RefusesASize_OutsideTheRangeOfItsQuantity(string exampleName, string fieldName, double millimetres)
    {
        var receipt = ExampleFiles.ReadNode(Format, exampleName);
        receipt["asked"]![0]![fieldName] = millimetres;

        var result = _format.Read(ExampleFiles.ToText(receipt));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, $"/asked/0/{fieldName}"), result.Problem);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(10.001, true)]
    [InlineData(10.0011, false)]
    public void Read_AcceptsAKeptHole_OnlyWhenItsAskedSizeStayed(double measuredMillimetres, bool isAccepted)
    {
        var receipt = ExampleFiles.ReadNode(Format, "changed-hole-from-quick-check");
        var askedSize = receipt["asked"]![0]!;
        askedSize["measuredMillimetres"] = measuredMillimetres;
        askedSize["wantedMillimetres"] = measuredMillimetres;
        receipt["kept"]![0]!["feature"] = askedSize["subject"]!.DeepClone();

        var result = _format.Read(ExampleFiles.ToText(receipt));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("\\u006bind")]
    [InlineData("k\\u0069nd")]
    public void Read_ReturnsAnAnswer_WhenTheKindIsWrittenWithEscapes(string writtenName)
    {
        var text = Encoding.UTF8.GetString(ExampleFiles.Read(Format, "valid", "changed-hole-from-quick-check"));

        var result = _format.Read(Encoding.UTF8.GetBytes(text.Replace("\"kind\"", $"\"{writtenName}\"", StringComparison.Ordinal)));

        Assert.True(result.IsValid, result.Problem?.ToString());
    }

    [Fact]
    public void Read_RefusesText_ThatHoldsHalfALetterInAWord()
    {
        var text = Encoding.UTF8.GetString(ExampleFiles.Read(Format, "valid", "failed-change"));

        var result = _format.Read(Encoding.UTF8.GetBytes(text.Replace("\"fail\"", "\"\\ud800\"", StringComparison.Ordinal)));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/verdict"), result.Problem);
    }

    // With two axes the wrong way round, the volume of the box is above zero again.
    [Fact]
    public void Read_RefusesAPart_WhoseBoxIsTurnedInsideOutAlongTwoAxes()
    {
        var receipt = ExampleFiles.ReadNode(Format, "failed-change");
        var box = receipt["unexpected"]![2]!["after"]!["boundingBox"]!;
        box["minimumMillimetres"] = new JsonArray(60, 40, 0);
        box["maximumMillimetres"] = new JsonArray(0, 0, 11);

        var result = _format.Read(ExampleFiles.ToText(receipt));

        Assert.Equal(new FormatProblem(FormatProblemKind.BrokenRule, "/unexpected/2"), result.Problem);
    }

    [Theory]
    [InlineData(400, false)]
    [InlineData(300, true)]
    public void Read_AcceptsAChangedFace_OnlyWhenMoreThanItsIdDiffers(double areaAfter, bool isAccepted)
    {
        var receipt = ExampleFiles.ReadNode(Format, "thicker-plate-with-side-effect");
        var before = BuildFaceFeature(1);
        var after = BuildFaceFeature(2);
        before["face"]!["areaSquareMillimetres"] = 400;
        after["face"]!["areaSquareMillimetres"] = areaAfter;
        receipt["sideEffects"]![0] = new JsonObject { ["after"] = after, ["before"] = before };

        var result = _format.Read(ExampleFiles.ToText(receipt));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("firstFace")]
    [InlineData("secondFace")]
    public void Read_RefusesADistance_WhenAFaceHasAWrongDirection(string faceName)
    {
        var receipt = ExampleFiles.ReadNode(Format, "thicker-plate-with-side-effect");
        receipt["asked"]![0]!["subject"]![faceName]!["normal"]![2] = 0.5;

        var result = _format.Read(ExampleFiles.ToText(receipt));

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

    // A list names each thing once, so every entry needs an ID of its own.
    private static JsonNode BuildEntry(string listName, JsonNode firstEntry, int number)
    {
        switch (listName)
        {
            case "asked":
                var askedSize = firstEntry.DeepClone();
                askedSize["subject"]!["hole"]!["id"] = $"hole-{number}";
                return askedSize;
            case "kept":
                return new JsonObject { ["feature"] = BuildFaceFeature(number), ["isKept"] = false };
            default:
                return new JsonObject { ["after"] = BuildFaceFeature(number) };
        }
    }

    private static JsonObject BuildFaceFeature(int number) => new()
    {
        ["face"] = new JsonObject { ["areaSquareMillimetres"] = 1, ["id"] = $"face-{number}", ["kind"] = "other" },
        ["kind"] = "face",
    };

    private static FaceFeature WithFaceId(FaceFeature feature, int number) =>
        feature with { Face = feature.Face with { Id = $"face-{number}" } };
}
