using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Creates the reader and writer of each format.</summary>
public static class JsonFormats
{
    /// <summary>Creates the format for what was measured on a part.</summary>
    /// <returns>A reader and writer that can be kept and used by several threads.</returns>
    public static JsonFormat<PartDescription> CreatePartDescription() =>
        new(new FormatSchema("part-description.schema.json"), new PartDescriptionRules());

    /// <summary>Creates the format for the result of a check.</summary>
    /// <returns>A reader and writer that can be kept and used by several threads.</returns>
    public static JsonFormat<Receipt> CreateReceipt() =>
        new(new FormatSchema("receipt.schema.json"), new ReceiptRules());
}
