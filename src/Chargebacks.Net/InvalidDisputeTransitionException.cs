namespace Chargebacks;

/// <summary>Thrown when a dispute is moved to a stage the lifecycle does not allow.</summary>
public sealed class InvalidDisputeTransitionException : InvalidOperationException
{
    /// <summary>Creates the exception.</summary>
    /// <param name="from">The stage the dispute was in.</param>
    /// <param name="to">The stage that was requested.</param>
    public InvalidDisputeTransitionException(DisputeStage from, DisputeStage to)
        : base($"Cannot move a dispute from {from} to {to}.")
    {
        From = from;
        To = to;
    }

    /// <summary>The stage the dispute was in.</summary>
    public DisputeStage From { get; }

    /// <summary>The stage that was requested.</summary>
    public DisputeStage To { get; }
}
