using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>A card network reason code with its short title and cross-network category.</summary>
public readonly record struct ReasonCode
{
    /// <summary>Creates a reason code, validating every field.</summary>
    /// <param name="network">The issuing network.</param>
    /// <param name="code">The network's code, for example "10.4", "4853", "F10" or "UA01".</param>
    /// <param name="title">The short title.</param>
    /// <param name="category">The dispute family.</param>
    /// <exception cref="ArgumentException">A text field is empty, too long or not printable ASCII.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An enum value is undefined.</exception>
    public ReasonCode(CardNetwork network, string code, string title, DisputeCategory category)
    {
        Network = Guard.RequireDefined(network);
        Code = Guard.RequireCode(code);
        Title = Guard.RequireTitle(title);
        Category = Guard.RequireDefined(category);
    }

    /// <summary>The issuing network.</summary>
    public CardNetwork Network { get; }

    /// <summary>The network's code exactly as published.</summary>
    public string Code { get; }

    /// <summary>The short title.</summary>
    public string Title { get; }

    /// <summary>The dispute family.</summary>
    public DisputeCategory Category { get; }
}
