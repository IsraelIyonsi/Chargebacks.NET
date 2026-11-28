using Chargebacks.Internal;

namespace Chargebacks;

/// <summary>
/// Pure deadline arithmetic over <see cref="DateOnly"/>. It uses whatever <see cref="ResponseWindow"/> the caller passes
/// and holds no network rule. The caller supplies every date; nothing reads the clock.
/// </summary>
public static class DeadlineCalculator
{
    /// <summary>Computes the due date: <paramref name="start"/> plus the window.</summary>
    /// <param name="start">Day zero of the window.</param>
    /// <param name="window">The window to apply.</param>
    /// <param name="holidays">Non-working days, used only for business-day windows. Null means none.</param>
    /// <returns>
    /// For calendar days, <paramref name="start"/> plus <c>Days</c>. For business days, the date reached after counting
    /// <c>Days</c> working days after <paramref name="start"/>, skipping Saturdays, Sundays and holidays. A zero-day window
    /// returns <paramref name="start"/> unchanged.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">The result would pass <see cref="DateOnly.MaxValue"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="holidays"/> blocks every working day, so the count cannot progress.</exception>
    public static DateOnly DueDate(DateOnly start, ResponseWindow window, IReadOnlySet<DateOnly>? holidays = null) =>
        window.Basis == DayCountBasis.BusinessDays
            ? AddBusinessDays(start, window.Days, holidays)
            : AddCalendarDays(start, window.Days);

    /// <summary>Whole days from <paramref name="asOf"/> until <paramref name="due"/>.</summary>
    /// <param name="asOf">The reference date.</param>
    /// <param name="due">The due date.</param>
    /// <returns>Positive before the due date, zero on it, negative after it.</returns>
    public static int DaysRemaining(DateOnly asOf, DateOnly due) => due.DayNumber - asOf.DayNumber;

    /// <summary>Whether the due date has passed. The due date itself is not overdue.</summary>
    /// <param name="asOf">The reference date.</param>
    /// <param name="due">The due date.</param>
    /// <returns>True when <paramref name="asOf"/> is after <paramref name="due"/>.</returns>
    public static bool IsOverdue(DateOnly asOf, DateOnly due) => asOf.DayNumber > due.DayNumber;

    private static DateOnly AddCalendarDays(DateOnly start, int days)
    {
        if (days > DateOnly.MaxValue.DayNumber - start.DayNumber)
        {
            throw CalendarOverflow();
        }

        return DateOnly.FromDayNumber(start.DayNumber + days);
    }

    private static DateOnly AddBusinessDays(DateOnly start, int days, IReadOnlySet<DateOnly>? holidays)
    {
        var current = start;
        var remaining = days;
        var maxScan = (long)days * Constants.BusinessScanSpanMultiplier + Constants.BusinessScanSlackDays;
        var scanned = 0L;
        while (remaining > 0)
        {
            if (current == DateOnly.MaxValue)
            {
                throw BusinessOverflow();
            }

            if (++scanned > maxScan)
            {
                throw new ArgumentException(
                    "The holidays set blocks all progress: no working day was found within the scan limit.",
                    nameof(holidays));
            }

            current = current.AddDays(1);
            if (IsWorkingDay(current, holidays))
            {
                remaining--;
            }
        }

        return current;
    }

    private static bool IsWorkingDay(DateOnly date, IReadOnlySet<DateOnly>? holidays) =>
        date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)
        && (holidays is null || !holidays.Contains(date));

    private static ArgumentOutOfRangeException CalendarOverflow() =>
        new("start", "The start date plus the window's calendar days would exceed the maximum supported date.");

    private static ArgumentOutOfRangeException BusinessOverflow() =>
        new("start", "Counting the window's business days after the start date would exceed the maximum supported date.");
}
