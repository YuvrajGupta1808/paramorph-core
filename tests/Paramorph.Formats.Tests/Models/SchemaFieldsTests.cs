using Paramorph.Formats.Models;
using Paramorph.Formats.Tests.Utils;
using Paramorph.Formats.Utils;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace Paramorph.Formats.Tests.Models;

public sealed class SchemaFieldsTests
{
    private const string Geometry = "geometry.schema.json";
    private const string PartDescriptionFile = "part-description.schema.json";
    private const string ReceiptFile = "receipt.schema.json";

    public static TheoryData<Type, string, string?> TypesWithSchema => new()
    {
        { typeof(AskedSize), ReceiptFile, "askedSize" },
        { typeof(BoundingBox), Geometry, "boundingBox" },
        { typeof(ConeFace), Geometry, "coneFace" },
        { typeof(CylinderFace), Geometry, "cylinderFace" },
        { typeof(FaceFeature), ReceiptFile, "faceFeature" },
        { typeof(FacePairFeature), ReceiptFile, "facePairFeature" },
        { typeof(FeatureChange), ReceiptFile, "featureChange" },
        { typeof(Hole), Geometry, "hole" },
        { typeof(HoleFeature), ReceiptFile, "holeFeature" },
        { typeof(KeptFeature), ReceiptFile, "keptFeature" },
        { typeof(OtherFace), Geometry, "otherFace" },
        { typeof(PartDescription), PartDescriptionFile, null },
        { typeof(PartFeature), ReceiptFile, "partFeature" },
        { typeof(PlaneFace), Geometry, "planeFace" },
        { typeof(Receipt), ReceiptFile, null },
        { typeof(SphereFace), Geometry, "sphereFace" },
        { typeof(TorusFace), Geometry, "torusFace" },
    };

    public static TheoryData<Type, string> EnumsWithSchema => new()
    {
        { typeof(CheckSource), "/properties/checkedBy/enum" },
        { typeof(SizeQuantity), "/$defs/askedSize/properties/quantity/enum" },
        { typeof(Verdict), "/properties/verdict/enum" },
        { typeof(VerdictReason), "/properties/verdictReasons/items/enum" },
    };

    [Theory]
    [MemberData(nameof(TypesWithSchema))]
    public void Type_HasTheFieldsOfItsSchema(Type type, string fileName, string? definition)
    {
        var schema = ReadSchema(fileName, definition);
        var schemaFields = schema["properties"]!.AsObject().Select(field => field.Key).Where(name => name != "kind");

        var typeFields = FormatJson.SerializerOptions.GetTypeInfo(type).Properties.Select(property => property.Name);

        Assert.Equal(schemaFields.Order(StringComparer.Ordinal), typeFields.Order(StringComparer.Ordinal));
    }

    [Theory]
    [MemberData(nameof(TypesWithSchema))]
    public void Type_RequiresTheFieldsThatItsSchemaRequires(Type type, string fileName, string? definition)
    {
        var requiredBySchema = (ReadSchema(fileName, definition)["required"]?.AsArray() ?? [])
            .Select(name => name!.GetValue<string>())
            .Where(name => name is not ("kind" or "formatVersion"));

        var requiredByType = FormatJson.SerializerOptions.GetTypeInfo(type).Properties
            .Where(IsRequiredParameter)
            .Select(property => property.Name);

        Assert.Equal(requiredBySchema.Order(StringComparer.Ordinal), requiredByType.Order(StringComparer.Ordinal));
    }

    [Theory]
    [MemberData(nameof(EnumsWithSchema))]
    public void Enum_HasTheValuesOfItsSchema(Type type, string pointer)
    {
        JsonNode schema = JsonNode.Parse(ExampleFiles.ReadSchema(ReceiptFile))!;
        var schemaValues = pointer.Split('/').Skip(1).Aggregate(schema, (node, name) => node[name]!);

        var typeValues = Enum.GetNames(type).Select(JsonNamingPolicy.CamelCase.ConvertName);

        Assert.Equal(schemaValues.AsArray().Select(value => value!.GetValue<string>()), typeValues);
    }

    private static bool IsRequiredParameter(JsonPropertyInfo property) =>
        property.AssociatedParameter is { HasDefaultValue: false };

    private static JsonNode ReadSchema(string fileName, string? definition)
    {
        var schema = JsonNode.Parse(ExampleFiles.ReadSchema(fileName))!;
        return definition is null ? schema : schema["$defs"]![definition]!;
    }
}
