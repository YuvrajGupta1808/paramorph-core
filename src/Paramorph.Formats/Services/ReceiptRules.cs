using Paramorph.Formats.Models;

namespace Paramorph.Formats.Services;

/// <summary>Checks that the verdict of a receipt agrees with its lists.</summary>
internal sealed class ReceiptRules : IFormatRules<Receipt>
{
    /// <inheritdoc />
    public string? FindBrokenRule(Receipt value) =>
        FindBrokenAskedSize(value.Asked)
        ?? FindBrokenKeptFeature(value.Kept)
        ?? FindBrokenChange(value.SideEffects, "/sideEffects")
        ?? FindBrokenChange(value.Unexpected, "/unexpected")
        ?? FindBrokenVerdict(value);

    private static string? FindBrokenAskedSize(IReadOnlyList<AskedSize> askedSizes)
    {
        for (var index = 0; index < askedSizes.Count; index++)
        {
            var askedSize = askedSizes[index];
            var isMeasuredWhenDone = !askedSize.IsDone || askedSize.MeasuredMillimetres is not null;
            if (!isMeasuredWhenDone || !HasQuantity(askedSize.Subject, askedSize.Quantity) || !GeometryRules.IsSound(askedSize.Subject))
            {
                return $"/asked/{index}";
            }
        }

        return null;
    }

    private static string? FindBrokenChange(IReadOnlyList<FeatureChange> changes, string location)
    {
        for (var index = 0; index < changes.Count; index++)
        {
            if (!IsSoundOrEmpty(changes[index].After) || !IsSoundOrEmpty(changes[index].Before))
            {
                return $"{location}/{index}";
            }
        }

        return null;
    }

    private static string? FindBrokenKeptFeature(IReadOnlyList<KeptFeature> keptFeatures)
    {
        for (var index = 0; index < keptFeatures.Count; index++)
        {
            if (!GeometryRules.IsSound(keptFeatures[index].Feature))
            {
                return $"/kept/{index}";
            }
        }

        return null;
    }

    private static string? FindBrokenVerdict(Receipt receipt)
    {
        var isPass = receipt.Verdict == Verdict.Pass;
        if (isPass == (receipt.VerdictReasons.Count > 0))
        {
            return "/verdictReasons";
        }

        return isPass && HasMistake(receipt) ? "/verdict" : null;
    }

    private static bool HasMistake(Receipt receipt) =>
        receipt.Unexpected.Count > 0
        || receipt.Asked.Any(askedSize => !askedSize.IsDone)
        || receipt.Kept.Any(keptFeature => !keptFeature.IsKept);

    private static bool HasQuantity(Feature subject, SizeQuantity quantity) => quantity switch
    {
        SizeQuantity.Distance => subject is FacePairFeature,
        SizeQuantity.SizeX or SizeQuantity.SizeY or SizeQuantity.SizeZ => subject is PartFeature,
        _ => subject is HoleFeature,
    };

    private static bool IsSoundOrEmpty(Feature? feature) => feature is null || GeometryRules.IsSound(feature);
}
