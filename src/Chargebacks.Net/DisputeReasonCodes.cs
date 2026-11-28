using System.Collections.Frozen;
using System.Collections.Immutable;
using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>
/// Curated, non-exhaustive reason-code lookup for Visa (VCR), Mastercard, American Express and Discover.
/// It holds the codes a representment or reconciliation system most often branches on, not every code a network has published.
/// <see cref="RulesEdition"/> states the edition. Codes and titles change; treat this as an overridable default, never as the rulebook.
/// </summary>
public static class DisputeReasonCodes
{
    /// <summary>The edition of the reference data. Verify against each network's current operating rules before relying on it.</summary>
    public const string RulesEdition = Constants.RulesEdition;

    private static readonly ImmutableArray<ReasonCode> Source = [.. ReasonCodeData.Build()];

    private static readonly ImmutableArray<ReasonCode> Empty = ImmutableArray<ReasonCode>.Empty;

    private static readonly FrozenDictionary<CardNetwork, FrozenDictionary<string, ReasonCode>> Index = BuildIndex();

    private static readonly FrozenDictionary<CardNetwork, ImmutableArray<ReasonCode>> ByNetworkIndex = BuildByNetwork();

    private static readonly FrozenDictionary<(CardNetwork, DisputeCategory), ImmutableArray<ReasonCode>> ByCategoryIndex = BuildByCategory();

    /// <summary>Every reason code in the set, grouped by network in declared order.</summary>
    public static ImmutableArray<ReasonCode> All => Source;

    /// <summary>Looks up a code. Matching is ordinal and case-insensitive; surrounding whitespace is trimmed.</summary>
    /// <param name="network">The network.</param>
    /// <param name="code">The code, such as "10.4", "4853", "f10" or "ua01". No numeric normalisation: "10.04" does not match "10.4".</param>
    /// <param name="reason">The match, or default when not found.</param>
    /// <returns>True when the code is in the set.</returns>
    public static bool TryGet(CardNetwork network, string? code, out ReasonCode reason)
    {
        reason = default;
        if (string.IsNullOrWhiteSpace(code) || !Index.TryGetValue(network, out var codes))
        {
            return false;
        }

        return codes.TryGetValue(code.Trim(), out reason);
    }

    /// <summary>All codes for a network. An undefined or unknown network yields an empty collection and does not throw.</summary>
    /// <param name="network">The network.</param>
    /// <returns>The codes in declared order; empty for an undefined network.</returns>
    public static ImmutableArray<ReasonCode> ByNetwork(CardNetwork network) =>
        ByNetworkIndex.TryGetValue(network, out var list) ? list : Empty;

    /// <summary>The codes for a network within one dispute family. An undefined or unknown network yields an empty collection and does not throw.</summary>
    /// <param name="network">The network.</param>
    /// <param name="category">The dispute family.</param>
    /// <returns>The codes in declared order; empty when there are none.</returns>
    public static ImmutableArray<ReasonCode> ByCategory(CardNetwork network, DisputeCategory category) =>
        ByCategoryIndex.TryGetValue((network, category), out var list) ? list : Empty;

    private static FrozenDictionary<CardNetwork, FrozenDictionary<string, ReasonCode>> BuildIndex() =>
        Source
            .GroupBy(r => r.Network)
            .ToFrozenDictionary(
                g => g.Key,
                g => g.ToFrozenDictionary(r => r.Code, r => r, StringComparer.OrdinalIgnoreCase));

    private static FrozenDictionary<CardNetwork, ImmutableArray<ReasonCode>> BuildByNetwork() =>
        Source
            .GroupBy(r => r.Network)
            .ToFrozenDictionary(g => g.Key, g => g.ToImmutableArray());

    private static FrozenDictionary<(CardNetwork, DisputeCategory), ImmutableArray<ReasonCode>> BuildByCategory() =>
        Source
            .GroupBy(r => (r.Network, r.Category))
            .ToFrozenDictionary(g => g.Key, g => g.ToImmutableArray());
}
