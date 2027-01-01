using Paramorph.Formats.Models;
using Paramorph.Formats.Utils;

namespace Paramorph.Formats.Services;

/// <summary>Reads and writes one format. Create one with <see cref="JsonFormats"/>.</summary>
/// <typeparam name="TFormat">The type that holds the format.</typeparam>
public sealed class JsonFormat<TFormat>
    where TFormat : class
{
    /// <summary>The size of the largest text that is read.</summary>
    // A part with 1,000 faces takes about 250 KB, and a receipt with full lists about 1.5 MB.
    public const int MaxTextBytes = 2 * 1024 * 1024;

    private readonly IFormatRules<TFormat> _rules;
    private readonly FormatSchema _schema;

    internal JsonFormat(FormatSchema schema, IFormatRules<TFormat> rules)
    {
        _rules = rules;
        _schema = schema;
    }

    /// <summary>Reads a text that may come from anywhere.</summary>
    /// <param name="text">The text in UTF-8.</param>
    /// <returns>The value, or the first problem. Broken text is never an exception.</returns>
    public FormatResult<TFormat> Read(ReadOnlyMemory<byte> text)
    {
        if (text.Length > MaxTextBytes)
        {
            return FormatResult<TFormat>.Refuse(FormatProblemKind.TooLarge, string.Empty);
        }

        if (!FormatJson.IsJson(text))
        {
            return FormatResult<TFormat>.Refuse(FormatProblemKind.NotJson, string.Empty);
        }

        if (_schema.FindMismatch(text) is { } mismatch)
        {
            return FormatResult<TFormat>.Refuse(FormatProblemKind.SchemaMismatch, FormatJson.KeepKnownNames(mismatch));
        }

        var value = FormatJson.Deserialize<TFormat>(text);
        return _rules.FindBrokenRule(value) is { } brokenRule
            ? FormatResult<TFormat>.Refuse(FormatProblemKind.BrokenRule, brokenRule)
            : FormatResult<TFormat>.Accept(value);
    }

    /// <summary>Writes a value as text.</summary>
    /// <param name="value">The value to write.</param>
    /// <returns>The text in UTF-8, which <see cref="Read"/> accepts.</returns>
    /// <exception cref="InvalidOperationException">The value breaks the format. This is a bug in the caller.</exception>
    public byte[] Write(TFormat value)
    {
        var text = FormatJson.Serialize(value);
        if (Read(text).Problem is { } problem)
        {
            throw new InvalidOperationException($"The value breaks its format at '{problem.Location}': {problem.Kind}.");
        }

        return text;
    }
}
