namespace Paramorph.Formats.Models;

/// <summary>The result of a check.</summary>
public enum Verdict
{
    /// <summary>No mistake was found, and there is no proof either.</summary>
    CouldNotVerify,

    /// <summary>Something is wrong.</summary>
    Fail,

    /// <summary>What was asked for is there, and nothing changed without being asked. Side effects may still be listed.</summary>
    Pass,
}
