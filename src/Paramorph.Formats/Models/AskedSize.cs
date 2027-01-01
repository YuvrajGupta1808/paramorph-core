namespace Paramorph.Formats.Models;

/// <summary>One size that was asked for.</summary>
/// <param name="IsDone">True when the measured size is the wanted one within the tolerance.</param>
/// <param name="Quantity">Which size of the subject this is.</param>
/// <param name="Subject">What has the size.</param>
/// <param name="WantedMillimetres">The size that was asked for.</param>
/// <param name="MeasuredMillimetres">The size on the finished part. Empty when it could not be measured.</param>
/// <param name="PreviousMillimetres">The size before the change. Empty for a new part.</param>
public sealed record AskedSize(
    bool IsDone,
    SizeQuantity Quantity,
    Feature Subject,
    double WantedMillimetres,
    double? MeasuredMillimetres = null,
    double? PreviousMillimetres = null);
