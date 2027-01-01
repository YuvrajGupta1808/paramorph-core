namespace Paramorph.Formats.Models;

/// <summary>Who made a check.</summary>
public enum CheckSource
{
    /// <summary>The checker, which reads the saved files itself. Only it may write a pass.</summary>
    Checker,

    /// <summary>The quick check, which trusts what the app measured.</summary>
    QuickCheck,
}
