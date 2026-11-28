namespace Chargebacks;

/// <summary>A card network (scheme) that issues chargeback rules.</summary>
public enum CardNetwork
{
    /// <summary>Visa.</summary>
    Visa,

    /// <summary>Mastercard.</summary>
    Mastercard,

    /// <summary>American Express.</summary>
    AmericanExpress,

    /// <summary>Discover (Discover Global Network).</summary>
    Discover,
}

/// <summary>
/// The four cross-network dispute families. Visa VCR groups 10, 11, 12 and 13 map to
/// <see cref="Fraud"/>, <see cref="Authorization"/>, <see cref="ProcessingError"/> and <see cref="ConsumerDispute"/>.
/// Mastercard Fraud, Authorization, Point-of-Interaction Error and Cardholder Disputes map to the same four.
/// This is a coarse cross-network family. The bucket for a given code follows that network's own classification,
/// so <see cref="DisputeReasonCodes.ByCategory"/> results are per-network and not directly comparable across networks.
/// </summary>
public enum DisputeCategory
{
    /// <summary>The cardholder did not make or authorize the transaction.</summary>
    Fraud,

    /// <summary>Authorization was missing, declined, expired or not honoured.</summary>
    Authorization,

    /// <summary>The merchant or acquirer made a processing or point-of-interaction error.</summary>
    ProcessingError,

    /// <summary>The cardholder disputes goods, services, billing or a credit.</summary>
    ConsumerDispute,
}

/// <summary>The lifecycle stage of a dispute. <see cref="Won"/>, <see cref="Lost"/> and <see cref="Accepted"/> are terminal.</summary>
public enum DisputeStage
{
    /// <summary>Retrieval or information request before any money moves.</summary>
    Inquiry,

    /// <summary>The issuer raised the dispute and debited the merchant.</summary>
    FirstChargeback,

    /// <summary>The merchant responded with evidence.</summary>
    Representment,

    /// <summary>The issuer contests the representment.</summary>
    PreArbitration,

    /// <summary>The network decides the case.</summary>
    Arbitration,

    /// <summary>Terminal: resolved in the merchant's favour.</summary>
    Won,

    /// <summary>Terminal: resolved against the merchant.</summary>
    Lost,

    /// <summary>Terminal: the merchant accepted liability without contesting.</summary>
    Accepted,
}

/// <summary>How the days of a <see cref="ResponseWindow"/> are counted.</summary>
public enum DayCountBasis
{
    /// <summary>Every day counts.</summary>
    CalendarDays,

    /// <summary>Saturdays, Sundays and caller-supplied holidays do not count.</summary>
    BusinessDays,
}
