using System.Collections.Frozen;
using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>
/// Default representment windows per network. These are NOT authoritative: windows vary by program, region, reason code and
/// processor agreement, and they change. Confirm them against the network's current rules and your acquirer or processor
/// agreement, and pass your own <see cref="ResponseWindow"/> to <see cref="DeadlineCalculator"/> to ignore this table.
/// <see cref="RulesEdition"/> states the edition.
/// </summary>
public static class NetworkDefaults
{
    /// <summary>The edition of the reference data. Verify against each network's current operating rules before relying on it.</summary>
    public const string RulesEdition = Constants.RulesEdition;

    private static readonly FrozenDictionary<CardNetwork, ResponseWindow> Windows = new Dictionary<CardNetwork, ResponseWindow>
    {
        [CardNetwork.Visa] = ResponseWindow.Calendar(Constants.VisaDefaultDays),
        [CardNetwork.Mastercard] = ResponseWindow.Calendar(Constants.MastercardDefaultDays),
        [CardNetwork.AmericanExpress] = ResponseWindow.Calendar(Constants.AmexDefaultDays),
        [CardNetwork.Discover] = ResponseWindow.Calendar(Constants.DiscoverDefaultDays),
    }.ToFrozenDictionary();

    /// <summary>The default representment window for a network, in calendar days: Visa 30, Mastercard 45, American Express 20, Discover 30.</summary>
    /// <remarks>
    /// The returned window is a NON-AUTHORITATIVE default. It MUST be verified against the network's current operating rules and the
    /// integrator's processor agreement, and is not a guaranteed regulatory deadline.
    /// </remarks>
    /// <param name="network">The network.</param>
    /// <returns>A default window to confirm before use.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="network"/> is not a defined value.</exception>
    public static ResponseWindow DefaultResponseWindow(CardNetwork network) => Windows[Guard.RequireDefined(network)];
}
