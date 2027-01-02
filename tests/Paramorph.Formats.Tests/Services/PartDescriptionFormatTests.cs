using Paramorph.Formats.Models;
using Paramorph.Formats.Services;
using Paramorph.Formats.Tests.Utils;
using System.Text;
using System.Text.Json.Nodes;

namespace Paramorph.Formats.Tests.Services;

public sealed class PartDescriptionFormatTests
{
    private const string Format = "part-description";

    private readonly JsonFormat<PartDescription> _format = JsonFormats.CreatePartDescriptionFormat();

    public static TheoryData<string> ValidNames => new(ExampleFiles.ListNames(Format, "valid"));

    public static TheoryData<string, FormatProblemKind, string> InvalidExamples => new()
    {
        { "box-turned-inside-out", FormatProblemKind.BrokenRule, "/boundingBox" },
        { "coordinate-past-the-limit", FormatProblemKind.SchemaMismatch, "/faces/0" },
        { "diameter-too-small-to-store", FormatProblemKind.SchemaMismatch, "/holes/0/diameterMillimetres" },
        { "direction-not-of-length-one", FormatProblemKind.BrokenRule, "/faces/0" },
        { "direction-too-long", FormatProblemKind.BrokenRule, "/holes/0" },
        { "endless-number", FormatProblemKind.SchemaMismatch, "/volumeCubicMillimetres" },
        { "face-of-unknown-kind", FormatProblemKind.SchemaMismatch, "/faces/0" },
        { "field-given-twice", FormatProblemKind.NotJson, "" },
        { "hole-axis-not-of-length-one", FormatProblemKind.BrokenRule, "/holes/0" },
        { "hole-from-its-upper-end", FormatProblemKind.BrokenRule, "/holes/0" },
        { "hole-with-diameter-zero", FormatProblemKind.SchemaMismatch, "/holes/0/diameterMillimetres" },
        { "missing-version", FormatProblemKind.SchemaMismatch, "/formatVersion" },
        { "missing-volume", FormatProblemKind.SchemaMismatch, "/volumeCubicMillimetres" },
        { "no-faces", FormatProblemKind.SchemaMismatch, "/faces" },
        { "not-json", FormatProblemKind.NotJson, "" },
        { "point-with-two-numbers", FormatProblemKind.SchemaMismatch, "/holes/0/axisPointMillimetres" },
        { "same-face-id-twice", FormatProblemKind.BrokenRule, "/faces/1" },
        { "same-id-twice", FormatProblemKind.BrokenRule, "/holes/1" },
        { "text-instead-of-number", FormatProblemKind.SchemaMismatch, "/holes/0/diameterMillimetres" },
        { "unknown-field-with-text", FormatProblemKind.SchemaMismatch, "" },
        { "unknown-version", FormatProblemKind.SchemaMismatch, "/formatVersion" },
        { "unknown-version-with-other-problems", FormatProblemKind.SchemaMismatch, "/formatVersion" },
        { "version-with-decimals", FormatProblemKind.SchemaMismatch, "/formatVersion" },
        { "volume-larger-than-its-box", FormatProblemKind.BrokenRule, "/volumeCubicMillimetres" },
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
    public void Read_ReturnsTheMeasurements_OfThePlate()
    {
        var text = ExampleFiles.Read(Format, "valid", "plate");

        var plate = _format.Read(text).Value!;

        Assert.Equal(11, plate.Faces.Count);
        Assert.Equal(new Hole(new(0, 0, 1), new(30, 20, 0), 10, 10, "hole-3", true), plate.Holes[2]);
        Assert.Equal(new PlaneFace(400, "face-2", new(1, 0, 0), new(60, 0, 0)), plate.Faces[1]);
    }

    [Theory]
    [InlineData(1000, true)]
    [InlineData(1001, false)]
    public void Read_AcceptsFaces_UpToTheLimit(int faceCount, bool isAccepted)
    {
        var text = WriteWithFaces(faceCount);

        var result = _format.Read(text);

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData(500, true)]
    [InlineData(501, false)]
    public void Read_AcceptsHoles_UpToTheLimit(int holeCount, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        var hole = description["holes"]![0]!;
        description["holes"] = new JsonArray([.. Enumerable.Range(1, holeCount).Select(number => WithId(hole, $"hole-{number}"))]);

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("100000", true)]
    [InlineData("-100000", true)]
    [InlineData("100000.001", false)]
    [InlineData("-100000.001", false)]
    public void Read_AcceptsCoordinates_UpToTheLimit(string coordinate, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["faces"]![3]!["pointMillimetres"]![0] = JsonNode.Parse(coordinate);

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("0.577350, 0.577350, 0.577350", true)]
    [InlineData("0, 0, 0.999991", true)]
    [InlineData("0, 0, 0.999989", false)]
    [InlineData("0, 0, 1.000009", true)]
    [InlineData("0, 0, 1.00001", true)]
    [InlineData("0, 0, 1.000011", false)]
    public void Read_AcceptsADirection_WithinTheTolerance(string direction, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["faces"]![0]!["axisDirection"] = JsonNode.Parse($"[{direction}]");

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData(1_000_000.9, true)]
    [InlineData(1_000_001, true)]
    [InlineData(1_000_001.1, false)]
    public void Read_AcceptsAVolumeAboveItsBox_WithinTheTolerance(double volumeCubicMillimetres, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["volumeCubicMillimetres"] = volumeCubicMillimetres;

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("areaSquareMillimetres", 0, false)]
    [InlineData("areaSquareMillimetres", 1_000_000_000_000, true)]
    [InlineData("areaSquareMillimetres", 1_000_000_000_001, false)]
    [InlineData("diameterMillimetres", 0, false)]
    [InlineData("diameterMillimetres", 400_000, true)]
    [InlineData("diameterMillimetres", 400_000.001, false)]
    public void Read_AcceptsAFaceSize_UpToTheLimit(string fieldName, double size, bool isAccepted)
    {
        const int CylinderIndex = 1;
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["faces"]![CylinderIndex]![fieldName] = size;

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(8_000_000_000_000_000, true)]
    [InlineData(8_000_000_000_000_001, false)]
    public void Read_AcceptsAVolume_UpToTheLimit(long volumeCubicMillimetres, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["boundingBox"]!["maximumMillimetres"] = new JsonArray(100_000, 100_000, 100_000);
        description["boundingBox"]!["minimumMillimetres"] = new JsonArray(-100_000, -100_000, -100_000);
        description["volumeCubicMillimetres"] = volumeCubicMillimetres;

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    // A hole leads away from its lower end: Z decides first, then Y, then X.
    [Theory]
    [InlineData("0, 0, 1", true)]
    [InlineData("0, 0, -1", false)]
    [InlineData("0, 1, 0", true)]
    [InlineData("0, -1, 0", false)]
    [InlineData("1, 0, 0", true)]
    [InlineData("-1, 0, 0", false)]
    [InlineData("0, -0.6, 0.8", true)]
    [InlineData("0, 0.6, -0.8", false)]
    [InlineData("0, -1, 0.000001", false)]
    [InlineData("0, -1, 0.00001", false)]
    [InlineData("0, -1, 0.000011", true)]
    public void Read_AcceptsAHole_OnlyFromItsLowerEnd(string direction, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        description["holes"]![0]!["axisDirection"] = JsonNode.Parse($"[{direction}]");

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Fact]
    public void Read_NamesTheFace_WhenItsKindIsMissing()
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        description["faces"]![0]!.AsObject().Remove("kind");

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/faces/0"), result.Problem);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(1, FormatProblemKind.TooLarge)]
    public void Read_RefusesText_OnePastTheLargestSize(int extraByteCount, FormatProblemKind? expectedKind)
    {
        var text = new byte[_format.MaxTextBytes + extraByteCount];
        Array.Fill(text, (byte)' ');
        ExampleFiles.Read(Format, "valid", "plate").CopyTo(text, 0);

        var result = _format.Read(text);

        Assert.Equal(expectedKind, result.Problem?.Kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("\"text\"")]
    public void Read_RefusesText_ThatHoldsNoObject(string text)
    {
        var result = _format.Read(Encoding.UTF8.GetBytes(text));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("id")]
    [InlineData("hole-1")]
    public void Read_RefusesText_ThatIsNotValidUtf8(string brokenText)
    {
        var text = ExampleFiles.Read(Format, "valid", "plate");
        text[text.AsSpan().IndexOf(Encoding.UTF8.GetBytes($"\"{brokenText}\"")) + 1] = 0xFF;

        var result = _format.Read(text);

        Assert.Equal(FormatProblemKind.NotJson, result.Problem?.Kind);
    }

    [Theory]
    [InlineData("isThrough", FormatProblemKind.NotJson)]
    [InlineData("hole-1", FormatProblemKind.SchemaMismatch)]
    [InlineData("plane", FormatProblemKind.SchemaMismatch)]
    public void Read_RefusesText_ThatHoldsHalfALetter(string replacedText, FormatProblemKind expectedKind)
    {
        var text = Encoding.UTF8.GetString(ExampleFiles.Read(Format, "valid", "plate"));

        var result = _format.Read(Encoding.UTF8.GetBytes(text.Replace(replacedText, "\\ud800", StringComparison.Ordinal)));

        Assert.Equal(expectedKind, result.Problem?.Kind);
    }

    [Theory]
    [InlineData(16, FormatProblemKind.SchemaMismatch)]
    [InlineData(17, FormatProblemKind.NotJson)]
    [InlineData(10_000, FormatProblemKind.NotJson)]
    public void Read_RefusesText_ThatIsNestedTooDeeply(int depth, FormatProblemKind expectedKind)
    {
        var text = new string('[', depth) + new string(']', depth);

        var result = _format.Read(Encoding.UTF8.GetBytes(text));

        Assert.Equal(expectedKind, result.Problem?.Kind);
    }

    [Theory]
    [InlineData("unknownField")]
    [InlineData("5551234")]
    [InlineData("value")]
    [InlineData("location")]
    [InlineData("length")]
    [InlineData("0")]
    public void Read_DoesNotRepeatUnknownText_InTheLocation(string unknownName)
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        description["holes"]![0]![unknownName] = new JsonObject { ["unknownInnerField"] = 1 };

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/holes/0"), result.Problem);
    }

    [Theory]
    [InlineData("1e99999999999")]
    [InlineData("-1e99999999999")]
    [InlineData("1e-99999999999")]
    public void Read_RefusesANumber_WithAHugeExponent(string volume)
    {
        var text = Encoding.UTF8.GetString(ExampleFiles.Read(Format, "valid", "every-kind-of-face"));

        var result = _format.Read(Encoding.UTF8.GetBytes(
            text.Replace("\"volumeCubicMillimetres\": 5000", $"\"volumeCubicMillimetres\": {volume}", StringComparison.Ordinal)));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/volumeCubicMillimetres"), result.Problem);
    }

    [Theory]
    [InlineData("cone")]
    [InlineData("cylinder")]
    [InlineData("torus")]
    public void Read_RefusesAFace_WhoseAxisIsNotOfLengthOne(string kind)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        var faces = description["faces"]!.AsArray();
        var index = faces.ToList().FindIndex(face => face!["kind"]!.GetValue<string>() == kind);
        faces[index]!["axisDirection"] = new JsonArray(0, 0, 0.5);

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(new FormatProblem(FormatProblemKind.BrokenRule, $"/faces/{index}"), result.Problem);
    }

    [Fact]
    public void Read_RefusesAnId_WithALineBreakAtItsEnd()
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        description["holes"]![0]!["id"] = "hole-1\n";

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/holes/0/id"), result.Problem);
    }

    [Fact]
    public void Read_GivesTheSameAnswers_OnSeveralThreads()
    {
        const int ReadCount = 200;
        var valid = ExampleFiles.Read(Format, "valid", "plate");
        var invalid = ExampleFiles.Read(Format, "invalid", "missing-volume");
        var isRight = new bool[ReadCount];

        Parallel.For(0, ReadCount, number =>
        {
            var isValidText = number % 2 == 0;
            isRight[number] = _format.Read(isValidText ? valid : invalid).IsValid == isValidText;
        });

        Assert.DoesNotContain(false, isRight);
    }

    [Fact]
    public void Write_Throws_WhenTheValueBreaksTheFormat()
    {
        var plate = _format.Read(ExampleFiles.Read(Format, "valid", "plate")).Value!;

        var exception = Assert.Throws<InvalidOperationException>(() => _format.Write(plate with { VolumeCubicMillimetres = -1 }));

        Assert.Contains("/volumeCubicMillimetres", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Write_Throws_WhenANumberIsNotFinite(double volumeCubicMillimetres)
    {
        var plate = _format.Read(ExampleFiles.Read(Format, "valid", "plate")).Value!;

        Assert.Throws<InvalidOperationException>(() => _format.Write(plate with { VolumeCubicMillimetres = volumeCubicMillimetres }));
    }

    [Fact]
    public void Write_Throws_WhenAFaceIsOfAnUnknownType()
    {
        var plate = _format.Read(ExampleFiles.Read(Format, "valid", "plate")).Value!;

        Assert.Throws<InvalidOperationException>(() => _format.Write(plate with { Faces = [new UnknownFace()] }));
    }

    [Fact]
    public void Write_Throws_WhenARequiredFieldIsEmpty()
    {
        var plate = _format.Read(ExampleFiles.Read(Format, "valid", "plate")).Value!;

        Assert.Throws<InvalidOperationException>(() => _format.Write(plate with { Faces = null! }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Read_RefusesABox_TurnedInsideOutAlongAnAxis(int axis)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["boundingBox"]!["minimumMillimetres"]![axis] = 50;
        description["boundingBox"]!["maximumMillimetres"]![axis] = -50;

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(new FormatProblem(FormatProblemKind.BrokenRule, "/boundingBox"), result.Problem);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(0.001, true)]
    [InlineData(89.999, true)]
    [InlineData(90, false)]
    public void Read_AcceptsAConeAngle_BetweenItsLimits(double halfAngleDegrees, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "every-kind-of-face");
        description["faces"]![0]!["halfAngleDegrees"] = halfAngleDegrees;

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData("faces", "face-500", true)]
    [InlineData("faces", "face-9999", true)]
    [InlineData("faces", "face-0", false)]
    [InlineData("faces", "face-10000", false)]
    [InlineData("faces", "hole-1", false)]
    [InlineData("holes", "hole-500", true)]
    [InlineData("holes", "hole-999", true)]
    [InlineData("holes", "hole-0", false)]
    [InlineData("holes", "hole-1000", false)]
    [InlineData("holes", "face-1", false)]
    public void Read_AcceptsAnId_OnlyInItsForm(string listName, string id, bool isAccepted)
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        var entries = description[listName]!.AsArray();
        entries[entries.Count - 1]!["id"] = id;

        var result = _format.Read(ExampleFiles.ToText(description));

        Assert.Equal(isAccepted, result.IsValid);
    }

    private static JsonNode WithId(JsonNode hole, string id)
    {
        var copy = hole.DeepClone();
        copy["id"] = id;
        return copy;
    }

    private sealed record UnknownFace() : Face(1, "face-1");

    private static byte[] WriteWithFaces(int faceCount)
    {
        var description = ExampleFiles.ReadNode(Format, "plate");
        var faces = Enumerable.Range(1, faceCount)
            .Select(number => (JsonNode)new JsonObject { ["areaSquareMillimetres"] = 1, ["id"] = $"face-{number}", ["kind"] = "other" });
        description["faces"] = new JsonArray([.. faces]);
        return ExampleFiles.ToText(description);
    }
}
