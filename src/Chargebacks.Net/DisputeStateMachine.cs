using System.Collections.Frozen;
using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>
/// The dispute lifecycle as a single transition table, independent of any network or reference data.
/// Model: Inquiry to FirstChargeback; FirstChargeback to Representment or Accepted; Representment to PreArbitration, Won or Lost;
/// PreArbitration to Arbitration, Won or Lost; Arbitration to Won or Lost. Won, Lost and Accepted are terminal.
/// A deliberately generic model: network-specific shortcuts are not encoded.
/// </summary>
public static class DisputeStateMachine
{
    private static readonly FrozenSet<DisputeStage> NoStages = FrozenSet<DisputeStage>.Empty;

    private static readonly FrozenDictionary<DisputeStage, FrozenSet<DisputeStage>> Table = BuildTable();

    /// <summary>Whether a transition is allowed.</summary>
    /// <param name="from">The current stage.</param>
    /// <param name="to">The proposed stage.</param>
    /// <returns>True when allowed; false when not, including for undefined stage values.</returns>
    public static bool CanTransition(DisputeStage from, DisputeStage to) =>
        Table.TryGetValue(from, out var next) && next.Contains(to);

    /// <summary>Performs a transition.</summary>
    /// <param name="from">The current stage.</param>
    /// <param name="to">The proposed stage.</param>
    /// <returns><paramref name="to"/> when the transition is allowed.</returns>
    /// <exception cref="InvalidDisputeTransitionException">The transition is not allowed.</exception>
    public static DisputeStage Transition(DisputeStage from, DisputeStage to) =>
        CanTransition(from, to) ? to : throw new InvalidDisputeTransitionException(from, to);

    /// <summary>The stages reachable in one step.</summary>
    /// <param name="stage">The current stage.</param>
    /// <returns>The allowed next stages; empty for a terminal stage.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stage"/> is not a defined value.</exception>
    public static IReadOnlySet<DisputeStage> AllowedNext(DisputeStage stage) => Table[Guard.RequireDefined(stage)];

    /// <summary>Whether a stage is terminal (Won, Lost or Accepted).</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>True when no transition leaves the stage.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stage"/> is not a defined value.</exception>
    public static bool IsTerminal(DisputeStage stage) => Table[Guard.RequireDefined(stage)].Count == 0;

    private static FrozenDictionary<DisputeStage, FrozenSet<DisputeStage>> BuildTable()
    {
        var raw = new Dictionary<DisputeStage, DisputeStage[]>
        {
            [DisputeStage.Inquiry] = [DisputeStage.FirstChargeback],
            [DisputeStage.FirstChargeback] = [DisputeStage.Representment, DisputeStage.Accepted],
            [DisputeStage.Representment] = [DisputeStage.PreArbitration, DisputeStage.Won, DisputeStage.Lost],
            [DisputeStage.PreArbitration] = [DisputeStage.Arbitration, DisputeStage.Won, DisputeStage.Lost],
            [DisputeStage.Arbitration] = [DisputeStage.Won, DisputeStage.Lost],
        };

        var table = new Dictionary<DisputeStage, FrozenSet<DisputeStage>>();
        foreach (var stage in Enum.GetValues<DisputeStage>())
        {
            table[stage] = raw.TryGetValue(stage, out var next) ? next.ToFrozenSet() : NoStages;
        }

        return table.ToFrozenDictionary();
    }
}
