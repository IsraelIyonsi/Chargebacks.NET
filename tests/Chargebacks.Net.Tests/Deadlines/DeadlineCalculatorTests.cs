using Chargebacks;

namespace Chargebacks.Tests.Deadlines;

public class DeadlineCalculatorTests
{
    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    private static readonly DateOnly Monday = D(2026, 3, 2);

    [Fact]
    public void Fixture_dates_are_the_weekdays_the_tests_assume()
    {
        Assert.Equal(DayOfWeek.Monday, Monday.DayOfWeek);
        Assert.Equal(DayOfWeek.Saturday, D(2026, 3, 7).DayOfWeek);
        Assert.Equal(DayOfWeek.Friday, D(2027, 1, 1).DayOfWeek);
        Assert.Equal(DayOfWeek.Monday, D(2028, 2, 28).DayOfWeek);
    }

    public static TheoryData<DateOnly, int, DateOnly> CalendarCases => new()
    {
        { Monday, 0, Monday },
        { Monday, 1, D(2026, 3, 3) },
        { Monday, 5, D(2026, 3, 7) },
        { Monday, 30, D(2026, 4, 1) },
        { Monday, 45, D(2026, 4, 16) },
        { D(2026, 12, 20), 30, D(2027, 1, 19) },
        { D(2026, 1, 31), 1, D(2026, 2, 1) },
        { D(2026, 2, 28), 1, D(2026, 3, 1) },
        { D(2028, 2, 28), 1, D(2028, 2, 29) },
        { D(2028, 2, 28), 2, D(2028, 3, 1) },
        { D(2024, 2, 29), 365, D(2025, 2, 28) },
        { D(2024, 2, 29), 366, D(2025, 3, 1) },
    };

    [Theory]
    [MemberData(nameof(CalendarCases))]
    public void Calendar_days_are_a_simple_add(DateOnly start, int days, DateOnly expected) =>
        Assert.Equal(expected, DeadlineCalculator.DueDate(start, ResponseWindow.Calendar(days)));

    public static TheoryData<DateOnly, int, DateOnly> BusinessCases => new()
    {
        { Monday, 0, Monday },
        { Monday, 1, D(2026, 3, 3) },
        { Monday, 4, D(2026, 3, 6) },
        { Monday, 5, D(2026, 3, 9) },
        { Monday, 10, D(2026, 3, 16) },
        { D(2026, 3, 6), 1, D(2026, 3, 9) },
        { D(2026, 3, 7), 0, D(2026, 3, 7) },
        { D(2026, 3, 7), 1, D(2026, 3, 9) },
        { D(2026, 3, 8), 1, D(2026, 3, 9) },
        { D(2026, 3, 8), 2, D(2026, 3, 10) },
        { D(2026, 2, 27), 1, D(2026, 3, 2) },
        { D(2026, 12, 31), 1, D(2027, 1, 1) },
        { D(2028, 2, 28), 1, D(2028, 2, 29) },
        { D(2028, 2, 28), 2, D(2028, 3, 1) },
        { Monday, 260, D(2027, 3, 1) },
    };

    [Theory]
    [MemberData(nameof(BusinessCases))]
    public void Business_days_skip_weekends(DateOnly start, int days, DateOnly expected) =>
        Assert.Equal(expected, DeadlineCalculator.DueDate(start, ResponseWindow.Business(days)));

    [Fact]
    public void Business_days_skip_supplied_holidays()
    {
        var holidays = new HashSet<DateOnly> { D(2026, 3, 4) };
        Assert.Equal(D(2026, 3, 10), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5), holidays));
        Assert.Equal(D(2026, 3, 9), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5)));
    }

    [Fact]
    public void Holiday_on_a_weekend_changes_nothing()
    {
        var holidays = new HashSet<DateOnly> { D(2026, 3, 7), D(2026, 3, 8) };
        Assert.Equal(D(2026, 3, 9), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5), holidays));
    }

    [Fact]
    public void Holiday_on_the_landing_day_pushes_to_next_business_day()
    {
        var holidays = new HashSet<DateOnly> { D(2026, 3, 9) };
        Assert.Equal(D(2026, 3, 10), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5), holidays));
    }

    [Fact]
    public void Consecutive_holidays_across_a_year_boundary()
    {
        var holidays = new HashSet<DateOnly> { D(2027, 1, 1) };
        Assert.Equal(D(2027, 1, 4), DeadlineCalculator.DueDate(D(2026, 12, 31), ResponseWindow.Business(1), holidays));
        holidays.Add(D(2027, 1, 4));
        Assert.Equal(D(2027, 1, 5), DeadlineCalculator.DueDate(D(2026, 12, 31), ResponseWindow.Business(1), holidays));
    }

    [Fact]
    public void Holidays_are_ignored_for_calendar_days()
    {
        var holidays = new HashSet<DateOnly> { D(2026, 3, 3) };
        Assert.Equal(D(2026, 3, 3), DeadlineCalculator.DueDate(Monday, ResponseWindow.Calendar(1), holidays));
    }

    [Fact]
    public void Empty_and_null_holiday_sets_agree()
    {
        var window = ResponseWindow.Business(7);
        Assert.Equal(
            DeadlineCalculator.DueDate(Monday, window, null),
            DeadlineCalculator.DueDate(Monday, window, new HashSet<DateOnly>()));
    }

    [Fact]
    public void Zero_day_business_window_on_a_holiday_returns_start()
    {
        var holidays = new HashSet<DateOnly> { Monday };
        Assert.Equal(Monday, DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(0), holidays));
    }

    [Fact]
    public void Window_size_and_basis_are_honoured()
    {
        var calendar = DeadlineCalculator.DueDate(Monday, ResponseWindow.Calendar(5));
        var business = DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5));
        Assert.Equal(D(2026, 3, 7), calendar);
        Assert.Equal(D(2026, 3, 9), business);
        Assert.NotEqual(calendar, business);
        Assert.NotEqual(calendar, DeadlineCalculator.DueDate(Monday, ResponseWindow.Calendar(6)));
    }

    [Fact]
    public void Mutation_sanity_a_wrong_expectation_would_fail()
    {
        var actual = DeadlineCalculator.DueDate(Monday, ResponseWindow.Calendar(30));
        Assert.NotEqual(D(2026, 4, 2), actual);
        Assert.NotEqual(D(2026, 3, 31), actual);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Assert.Equal(D(2026, 4, 2), actual));
    }

    [Fact]
    public void Calendar_overflow_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DeadlineCalculator.DueDate(DateOnly.MaxValue, ResponseWindow.Calendar(1)));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DeadlineCalculator.DueDate(DateOnly.MaxValue.AddDays(-5), ResponseWindow.Calendar(6)));
        Assert.Equal(DateOnly.MaxValue, DeadlineCalculator.DueDate(DateOnly.MaxValue.AddDays(-5), ResponseWindow.Calendar(5)));
    }

    [Fact]
    public void Business_overflow_throws()
    {
        var lastFriday = DateOnly.MaxValue;
        while (lastFriday.DayOfWeek != DayOfWeek.Friday)
        {
            lastFriday = lastFriday.AddDays(-1);
        }

        Assert.Throws<ArgumentOutOfRangeException>(
            () => DeadlineCalculator.DueDate(lastFriday, ResponseWindow.Business(1)));
    }

    [Fact]
    public void Overflow_param_names_match_the_cause_per_path()
    {
        var calendar = Assert.Throws<ArgumentOutOfRangeException>(
            () => DeadlineCalculator.DueDate(DateOnly.MaxValue, ResponseWindow.Calendar(1)));
        Assert.Equal("start", calendar.ParamName);
        Assert.Contains("calendar", calendar.Message);

        var lastFriday = DateOnly.MaxValue;
        while (lastFriday.DayOfWeek != DayOfWeek.Friday)
        {
            lastFriday = lastFriday.AddDays(-1);
        }

        var business = Assert.Throws<ArgumentOutOfRangeException>(
            () => DeadlineCalculator.DueDate(lastFriday, ResponseWindow.Business(1)));
        Assert.Equal("start", business.ParamName);
        Assert.Contains("business", business.Message);
    }

    [Fact]
    public void Holiday_set_blocking_every_weekday_throws_holiday_specific_exception()
    {
        var holidays = new HashSet<DateOnly>();
        for (var d = Monday; d < Monday.AddDays(3000); d = d.AddDays(1))
        {
            holidays.Add(d);
        }

        var ex = Assert.Throws<ArgumentException>(
            () => DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5), holidays));
        Assert.Equal("holidays", ex.ParamName);
        Assert.Contains("holiday", ex.Message);
    }

    [Fact]
    public void Holiday_guard_does_not_trip_on_a_realistic_sparse_set()
    {
        var holidays = new HashSet<DateOnly> { D(2026, 3, 4), D(2026, 3, 5), D(2026, 3, 16) };
        Assert.Equal(D(2026, 3, 11), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(5), holidays));
        Assert.Equal(D(2026, 3, 19), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(10), holidays));
        Assert.Equal(D(2026, 3, 16), DeadlineCalculator.DueDate(Monday, ResponseWindow.Business(10)));
    }

    [Fact]
    public void Default_window_is_zero_calendar_days()
    {
        Assert.Equal(Monday, DeadlineCalculator.DueDate(Monday, default));
    }

    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(1, 10, 9)]
    [InlineData(10, 10, 0)]
    [InlineData(15, 10, -5)]
    public void DaysRemaining_is_due_minus_asOf(int offsetAsOf, int offsetDue, int expected)
    {
        var asOf = Monday.AddDays(offsetAsOf);
        var due = Monday.AddDays(offsetDue);
        Assert.Equal(expected, DeadlineCalculator.DaysRemaining(asOf, due));
    }

    [Fact]
    public void DaysRemaining_spans_the_full_date_range_without_overflow()
    {
        Assert.Equal(DateOnly.MaxValue.DayNumber, DeadlineCalculator.DaysRemaining(DateOnly.MinValue, DateOnly.MaxValue));
        Assert.Equal(-DateOnly.MaxValue.DayNumber, DeadlineCalculator.DaysRemaining(DateOnly.MaxValue, DateOnly.MinValue));
    }

    [Fact]
    public void IsOverdue_boundary()
    {
        var due = D(2026, 4, 1);
        Assert.False(DeadlineCalculator.IsOverdue(due.AddDays(-1), due));
        Assert.False(DeadlineCalculator.IsOverdue(due, due));
        Assert.True(DeadlineCalculator.IsOverdue(due.AddDays(1), due));
    }
}

public class ResponseWindowTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(ResponseWindow.MaxDays + 1)]
    [InlineData(int.MaxValue)]
    public void Out_of_range_days_throw(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ResponseWindow(days, DayCountBasis.CalendarDays));
        Assert.Throws<ArgumentOutOfRangeException>(() => ResponseWindow.Business(days));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(ResponseWindow.MaxDays)]
    public void In_range_days_are_kept(int days)
    {
        var window = new ResponseWindow(days, DayCountBasis.BusinessDays);
        Assert.Equal(days, window.Days);
        Assert.Equal(DayCountBasis.BusinessDays, window.Basis);
    }

    [Fact]
    public void Undefined_basis_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ResponseWindow(1, (DayCountBasis)99));
    }

    [Fact]
    public void Factories_set_the_basis_and_equality_is_by_value()
    {
        Assert.Equal(new ResponseWindow(3, DayCountBasis.CalendarDays), ResponseWindow.Calendar(3));
        Assert.Equal(new ResponseWindow(3, DayCountBasis.BusinessDays), ResponseWindow.Business(3));
        Assert.NotEqual(ResponseWindow.Calendar(3), ResponseWindow.Business(3));
        Assert.Equal("30 CalendarDays", ResponseWindow.Calendar(30).ToString());
    }
}
