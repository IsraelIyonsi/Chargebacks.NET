using System.Globalization;
using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>A response window: a number of days and how to count them. Carries no network rule; the caller decides the numbers.</summary>
public readonly record struct ResponseWindow
{
    /// <summary>The largest accepted window in days (about ten years), a guard against absurd input.</summary>
    public const int MaxDays = Constants.MaxWindowDays;

    /// <summary>Creates a window.</summary>
    /// <param name="days">Whole days, from 0 to <see cref="MaxDays"/>.</param>
    /// <param name="basis">How days are counted.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> is outside range or <paramref name="basis"/> is undefined.</exception>
    public ResponseWindow(int days, DayCountBasis basis)
    {
        if (days < 0 || days > MaxDays)
        {
            throw new ArgumentOutOfRangeException(nameof(days), days, $"Days must be between 0 and {MaxDays}.");
        }

        Days = days;
        Basis = Guard.RequireDefined(basis);
    }

    /// <summary>The number of days.</summary>
    public int Days { get; }

    /// <summary>How the days are counted.</summary>
    public DayCountBasis Basis { get; }

    /// <summary>Creates a calendar-day window.</summary>
    /// <param name="days">Whole days, from 0 to <see cref="MaxDays"/>.</param>
    /// <returns>The window.</returns>
    public static ResponseWindow Calendar(int days) => new(days, DayCountBasis.CalendarDays);

    /// <summary>Creates a business-day window.</summary>
    /// <param name="days">Whole days, from 0 to <see cref="MaxDays"/>.</param>
    /// <returns>The window.</returns>
    public static ResponseWindow Business(int days) => new(days, DayCountBasis.BusinessDays);

    /// <summary>Formats as "30 CalendarDays".</summary>
    /// <returns>The invariant text form.</returns>
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Days} {Basis}");
}
