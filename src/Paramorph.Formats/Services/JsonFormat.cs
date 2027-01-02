using Paramorph.Formats.Models;
using Paramorph.Formats.Utils;

namespace Paramorph.Formats.Services;

/// <summary>Reads and writes one format. Create one with <see cref="JsonFormats"/>.</summary>
/// <typeparam name="TFormat">The type that holds the format.</typeparam>
public sealed class JsonFormat<TFormat>
    where TFormat : class
{
    private readonly int _formatVersion;
    private readonly IFormatRules<TFormat> _rules;
    private readonly FormatSchema _schema;

    internal JsonFormat(FormatSchema schema, IFormatRules<TFormat> rules, int formatVersion, int maxTextBytes)
    {
        _formatVersion = formatVersion;
        _rules = rules;
        _schema = schema;
        MaxTextBytes = maxTextBytes;
    }

    /// <summary>The size of the largest text that is read.</summary>
    internal int MaxTextBytes { get; }

    /// <summary>Reads a text that may come from anywhere.</summary>
    /// <param name="text">The text in UTF-8.</param>
    /// <returns>The value, or a problem. Broken text is never an exception.</returns>
    public FormatResult<TFormat> Read(ReadOnlyMemory<byte> text)
    {
        if (FindTextProblem(text) is { } textProblem)
        {
            return FormatResult<TFormat>.Refuse(textProblem);
        }

        var value = FormatJson.Deserialize<TFormat>(text);
        return FindValueProblem(value) is { } valueProblem
            ? FormatResult<TFormat>.Refuse(valueProblem)
            : FormatResult<TFormat>.Accept(value);
    }

    /// <summary>Writes a value as text.</summary>
    /// <param name="value">The value to write.</param>
    /// <returns>The text in UTF-8, which <see cref="Read"/> accepts.</returns>
    /// <exception cref="InvalidOperationException">
    /// The value breaks the format, for example with a number that is not finite. This is a bug in the caller.
    /// </exception>
    public byte[] Write(TFormat value)
    {
        var text = FormatJson.Serialize(value);
        if (Read(text).Problem is { } problem)
        {
            throw new InvalidOperationException($"The value breaks its format at '{problem.Location}': {problem.Kind}.");
        }

        return text;
    }

    private FormatProblem? FindSchemaProblem(ReadOnlyMemory<byte> text) =>
        _schema.FindMismatch(text) is { } mismatch
            ? new FormatProblem(FormatProblemKind.SchemaMismatch, FormatJson.KeepKnownNames(mismatch))
            : null;

    private FormatProblem? FindTextProblem(ReadOnlyMemory<byte> text)
    {
        if (text.Length > MaxTextBytes)
        {
            return new FormatProblem(FormatProblemKind.TooLarge, string.Empty);
        }

        if (!FormatJson.IsJson(text))
        {
            return new FormatProblem(FormatProblemKind.NotJson, string.Empty);
        }

        // The version comes first, because the other rules only hold for a version that is known.
        return FormatJson.HasOtherVersion(text, _formatVersion)
            ? new FormatProblem(FormatProblemKind.SchemaMismatch, FormatJson.VersionLocation)
            : FindSchemaProblem(text);
    }

    private FormatProblem? FindValueProblem(TFormat value)
    {
        // A number such as 1e-999 is above zero in the text and zero once it is read, so the value is checked too.
        if (FindSchemaProblem(FormatJson.Serialize(value)) is { } schemaProblem)
        {
            return schemaProblem;
        }

        return _rules.FindBrokenRule(value) is { } brokenRule
            ? new FormatProblem(FormatProblemKind.BrokenRule, brokenRule)
            : null;
    }
}
