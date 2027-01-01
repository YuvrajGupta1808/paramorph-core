using System.Diagnostics.CodeAnalysis;

namespace Paramorph.Formats.Models;

/// <summary>The outcome of reading a text: either the value or the problem.</summary>
/// <typeparam name="TFormat">The format that was read.</typeparam>
public sealed class FormatResult<TFormat>
    where TFormat : class
{
    private FormatResult(TFormat? value, FormatProblem? problem)
    {
        Problem = problem;
        Value = value;
    }

    /// <summary>True when the text was accepted.</summary>
    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Problem))]
    public bool IsValid => Value is not null;

    /// <summary>The problem, when the text was refused.</summary>
    public FormatProblem? Problem { get; }

    /// <summary>The value, when the text was accepted.</summary>
    public TFormat? Value { get; }

    internal static FormatResult<TFormat> Accept(TFormat value) => new(value, null);

    internal static FormatResult<TFormat> Refuse(FormatProblemKind kind, string location) =>
        new(null, new FormatProblem(kind, location));
}
