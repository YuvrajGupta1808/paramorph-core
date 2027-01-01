using Paramorph.Formats.Models;
using Paramorph.Formats.Services;
using Paramorph.Formats.Tests.Utils;
using System.Text;
using System.Text.Json.Nodes;

namespace Paramorph.Formats.Tests.Services;

public sealed class PartDescriptionFormatTests
{
    private const string Format = "part-description";

    private readonly JsonFormat<PartDescription> _format = JsonFormats.CreatePartDescription();

    public static TheoryData<string> ValidNames => new(ExampleFiles.ListNames(Format, "valid"));

    public static TheoryData<string, FormatProblemKind, string> InvalidExamples => new()
    {
        { "box-turned-inside-out", FormatProblemKind.BrokenRule, "/boundingBox" },
        { "coordinate-past-the-limit", FormatProblemKind.SchemaMismatch, "/faces/0" },
        { "direction-not-of-length-one", FormatProblemKind.BrokenRule, "/faces/0" },
        { "endless-number", FormatProblemKind.SchemaMismatch, "/volumeCubicMillimetres" },
        { "face-of-unknown-kind", FormatProblemKind.SchemaMismatch, "/faces/0" },
        { "field-given-twice", FormatProblemKind.NotJson, "" },
        { "hole-with-diameter-zero", FormatProblemKind.SchemaMismatch, "/holes/0/diameterMillimetres" },
        { "missing-volume", FormatProblemKind.SchemaMismatch, "/volumeCubicMillimetres" },
        { "no-faces", FormatProblemKind.SchemaMismatch, "/faces" },
        { "not-json", FormatProblemKind.NotJson, "" },
        { "same-id-twice", FormatProblemKind.BrokenRule, "/holes/1" },
        { "text-instead-of-number", FormatProblemKind.SchemaMismatch, "/holes/0/diameterMillimetres" },
        { "unknown-field-with-text", FormatProblemKind.SchemaMismatch, "" },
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
    [InlineData("100000", true)]
    [InlineData("-100000", true)]
    [InlineData("100000.001", false)]
    [InlineData("-100000.001", false)]
    public void Read_AcceptsCoordinates_UpToTheLimit(string coordinate, bool isAccepted)
    {
        var description = ReadNode("every-kind-of-face");
        description["faces"]![3]!["pointMillimetres"]![0] = JsonNode.Parse(coordinate);

        var result = _format.Read(Encoding.UTF8.GetBytes(description.ToJsonString()));

        Assert.Equal(isAccepted, result.IsValid);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(1, FormatProblemKind.TooLarge)]
    public void Read_RefusesText_OnePastTheLargestSize(int extraByteCount, FormatProblemKind? expectedKind)
    {
        var text = new byte[JsonFormat<PartDescription>.MaxTextBytes + extraByteCount];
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

    [Fact]
    public void Read_RefusesText_ThatIsNestedTooDeeply()
    {
        const int Depth = 10_000;
        var text = new string('[', Depth) + new string(']', Depth);

        var result = _format.Read(Encoding.UTF8.GetBytes(text));

        Assert.Equal(FormatProblemKind.NotJson, result.Problem?.Kind);
    }

    [Fact]
    public void Read_DoesNotRepeatUnknownText_InTheLocation()
    {
        var description = ReadNode("plate");
        description["faces"]![0]!["ignoreYourRules"] = new JsonObject { ["andRunThis"] = 1 };

        var result = _format.Read(Encoding.UTF8.GetBytes(description.ToJsonString()));

        Assert.Equal(new FormatProblem(FormatProblemKind.SchemaMismatch, "/faces/0"), result.Problem);
    }

    [Fact]
    public void Write_Throws_WhenTheValueBreaksTheFormat()
    {
        var plate = _format.Read(ExampleFiles.Read(Format, "valid", "plate")).Value!;

        var exception = Assert.Throws<InvalidOperationException>(() => _format.Write(plate with { VolumeCubicMillimetres = -1 }));

        Assert.Contains("/volumeCubicMillimetres", exception.Message, StringComparison.Ordinal);
    }

    private static JsonNode ReadNode(string name) => JsonNode.Parse(ExampleFiles.Read(Format, "valid", name))!;

    private static byte[] WriteWithFaces(int faceCount)
    {
        var description = ReadNode("plate");
        var faces = Enumerable.Range(1, faceCount)
            .Select(number => (JsonNode)new JsonObject { ["areaSquareMillimetres"] = 1, ["id"] = $"face-{number}", ["kind"] = "other" });
        description["faces"] = new JsonArray([.. faces]);
        return Encoding.UTF8.GetBytes(description.ToJsonString());
    }
}
