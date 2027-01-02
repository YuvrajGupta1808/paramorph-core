using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Creates the reader and writer of each format.</summary>
public static class JsonFormats
{
    // 1,000 faces and 500 holes with the longest numbers take about 0.6 MB.
    private const int MaxPartDescriptionBytes = 1024 * 1024;

    // Every face and hole of two large parts that have nothing in common takes about 2 MB.
    private const int MaxReceiptBytes = 4 * 1024 * 1024;

    private const string PartDescriptionSchemaFileName = "part-description.schema.json";
    private const string ReceiptSchemaFileName = "receipt.schema.json";

    /// <summary>Creates the format for what was measured on a part.</summary>
    /// <returns>A reader and writer that can be kept and used by several threads.</returns>
    public static JsonFormat<PartDescription> CreatePartDescriptionFormat() => new(
        new FormatSchema(PartDescriptionSchemaFileName),
        new PartDescriptionRules(),
        PartDescription.CurrentFormatVersion,
        MaxPartDescriptionBytes);

    /// <summary>Creates the format for the result of a check.</summary>
    /// <returns>A reader and writer that can be kept and used by several threads.</returns>
    public static JsonFormat<Receipt> CreateReceiptFormat() => new(
        new FormatSchema(ReceiptSchemaFileName),
        new ReceiptRules(),
        Receipt.CurrentFormatVersion,
        MaxReceiptBytes);
}
