using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>An immutable dispute: network, optional reason, lifecycle stage and open date.</summary>
public sealed record DisputeCase
{
    /// <summary>Creates a dispute.</summary>
    /// <param name="network">The card network.</param>
    /// <param name="reason">The reason code, or null when unknown. Must belong to <paramref name="network"/>.</param>
    /// <param name="stage">The current stage.</param>
    /// <param name="openedOn">The date the dispute was opened; day zero for deadlines.</param>
    /// <exception cref="ArgumentOutOfRangeException">An enum value is undefined.</exception>
    /// <exception cref="ArgumentException"><paramref name="reason"/> belongs to a different network.</exception>
    public DisputeCase(CardNetwork network, ReasonCode? reason, DisputeStage stage, DateOnly openedOn)
    {
        Network = Guard.RequireDefined(network);
        if (reason is { } r && r.Network != network)
        {
            throw new ArgumentException("Reason code belongs to a different network.", nameof(reason));
        }

        Reason = reason;
        Stage = Guard.RequireDefined(stage);
        OpenedOn = openedOn;
    }

    /// <summary>The card network.</summary>
    public CardNetwork Network { get; }

    /// <summary>The reason code, or null when unknown.</summary>
    public ReasonCode? Reason { get; }

    /// <summary>The current stage.</summary>
    public DisputeStage Stage { get; }

    /// <summary>The date the dispute was opened.</summary>
    public DateOnly OpenedOn { get; }

    /// <summary>Moves to the next stage, validated by <see cref="DisputeStateMachine"/>.</summary>
    /// <param name="next">The requested stage.</param>
    /// <returns>A new case at <paramref name="next"/>; this instance is unchanged.</returns>
    /// <exception cref="InvalidDisputeTransitionException">The transition is not allowed.</exception>
    public DisputeCase WithStage(DisputeStage next) =>
        new(Network, Reason, DisputeStateMachine.Transition(Stage, next), OpenedOn);

    /// <summary>Computes the response deadline from <see cref="OpenedOn"/> using the caller's window.</summary>
    /// <param name="window">The window to apply.</param>
    /// <param name="holidays">Non-working days for business-day windows, or null.</param>
    /// <returns>The due date.</returns>
    public DateOnly ComputeResponseDeadline(ResponseWindow window, IReadOnlySet<DateOnly>? holidays = null) =>
        DeadlineCalculator.DueDate(OpenedOn, window, holidays);
}
