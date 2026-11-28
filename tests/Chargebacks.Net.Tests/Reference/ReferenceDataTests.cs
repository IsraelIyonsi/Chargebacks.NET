using Chargebacks;

namespace Chargebacks.Tests.Reference;

public class DisputeReasonCodesTests
{
    private static readonly CardNetwork[] Networks = Enum.GetValues<CardNetwork>();
    private static readonly DisputeCategory[] Categories = Enum.GetValues<DisputeCategory>();

    [Theory]
    [InlineData(CardNetwork.Visa, 24)]
    [InlineData(CardNetwork.Mastercard, 16)]
    [InlineData(CardNetwork.AmericanExpress, 26)]
    [InlineData(CardNetwork.Discover, 14)]
    public void ByNetwork_counts_are_exact(CardNetwork network, int count) =>
        Assert.Equal(count, DisputeReasonCodes.ByNetwork(network).Length);

    [Fact]
    public void All_is_the_sum_of_the_networks()
    {
        Assert.Equal(80, DisputeReasonCodes.All.Length);
        Assert.Equal(DisputeReasonCodes.All.Length, Networks.Sum(n => DisputeReasonCodes.ByNetwork(n).Length));
    }

    [Theory]
    [InlineData(CardNetwork.Visa, DisputeCategory.Fraud, 5)]
    [InlineData(CardNetwork.Visa, DisputeCategory.Authorization, 3)]
    [InlineData(CardNetwork.Visa, DisputeCategory.ProcessingError, 7)]
    [InlineData(CardNetwork.Visa, DisputeCategory.ConsumerDispute, 9)]
    [InlineData(CardNetwork.Mastercard, DisputeCategory.Fraud, 4)]
    [InlineData(CardNetwork.Mastercard, DisputeCategory.Authorization, 3)]
    [InlineData(CardNetwork.Mastercard, DisputeCategory.ProcessingError, 4)]
    [InlineData(CardNetwork.Mastercard, DisputeCategory.ConsumerDispute, 5)]
    [InlineData(CardNetwork.AmericanExpress, DisputeCategory.Fraud, 6)]
    [InlineData(CardNetwork.AmericanExpress, DisputeCategory.Authorization, 3)]
    [InlineData(CardNetwork.AmericanExpress, DisputeCategory.ProcessingError, 8)]
    [InlineData(CardNetwork.AmericanExpress, DisputeCategory.ConsumerDispute, 9)]
    [InlineData(CardNetwork.Discover, DisputeCategory.Fraud, 4)]
    [InlineData(CardNetwork.Discover, DisputeCategory.Authorization, 1)]
    [InlineData(CardNetwork.Discover, DisputeCategory.ProcessingError, 4)]
    [InlineData(CardNetwork.Discover, DisputeCategory.ConsumerDispute, 5)]
    public void ByCategory_counts_are_exact(CardNetwork network, DisputeCategory category, int count) =>
        Assert.Equal(count, DisputeReasonCodes.ByCategory(network, category).Length);

    [Fact]
    public void ByCategory_membership_is_exact()
    {
        var codes = DisputeReasonCodes.ByCategory(CardNetwork.Mastercard, DisputeCategory.Fraud).Select(r => r.Code);
        Assert.Equal(new[] { "4837", "4849", "4870", "4871" }, codes);

        var amexAuth = DisputeReasonCodes.ByCategory(CardNetwork.AmericanExpress, DisputeCategory.Authorization).Select(r => r.Code);
        Assert.Equal(new[] { "A01", "A02", "A08" }, amexAuth);
    }

    [Fact]
    public void Every_network_covers_every_category()
    {
        foreach (var network in Networks)
        {
            foreach (var category in Categories)
            {
                Assert.NotEmpty(DisputeReasonCodes.ByCategory(network, category));
            }
        }
    }

    [Fact]
    public void Every_code_is_filed_under_its_own_network_and_category()
    {
        foreach (var network in Networks)
        {
            Assert.All(DisputeReasonCodes.ByNetwork(network), r => Assert.Equal(network, r.Network));
            foreach (var category in Categories)
            {
                Assert.All(DisputeReasonCodes.ByCategory(network, category), r =>
                {
                    Assert.Equal(network, r.Network);
                    Assert.Equal(category, r.Category);
                });
            }
        }
    }

    [Fact]
    public void No_duplicate_network_code_pairs_even_ignoring_case()
    {
        var keys = DisputeReasonCodes.All.Select(r => (r.Network, r.Code.ToUpperInvariant())).ToList();
        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    [Fact]
    public void Every_entry_resolves_to_itself_and_is_clean_ascii()
    {
        foreach (var r in DisputeReasonCodes.All)
        {
            Assert.True(DisputeReasonCodes.TryGet(r.Network, r.Code, out var found));
            Assert.Equal(r, found);
            Assert.False(string.IsNullOrWhiteSpace(r.Title));
            Assert.All(r.Code + r.Title, c => Assert.InRange(c, ' ', '~'));
        }
    }

    [Fact]
    public void Visa_10_4_anchor()
    {
        Assert.True(DisputeReasonCodes.TryGet(CardNetwork.Visa, "10.4", out var r));
        Assert.Equal("Other Fraud - Card-Absent Environment", r.Title);
        Assert.Equal(DisputeCategory.Fraud, r.Category);
        Assert.Equal(CardNetwork.Visa, r.Network);
        Assert.Equal("10.4", r.Code);
    }

    [Fact]
    public void Mastercard_4853_anchor()
    {
        Assert.True(DisputeReasonCodes.TryGet(CardNetwork.Mastercard, "4853", out var r));
        Assert.Equal("Cardholder Dispute", r.Title);
        Assert.Equal(DisputeCategory.ConsumerDispute, r.Category);
    }

    [Fact]
    public void Amex_and_discover_anchors()
    {
        Assert.True(DisputeReasonCodes.TryGet(CardNetwork.AmericanExpress, "C08", out var c08));
        Assert.Equal(DisputeCategory.ConsumerDispute, c08.Category);
        Assert.True(DisputeReasonCodes.TryGet(CardNetwork.Discover, "UA02", out var ua02));
        Assert.Equal(DisputeCategory.Fraud, ua02.Category);
        Assert.Equal("Fraud - Card Not Present Transaction", ua02.Title);
    }

    [Theory]
    [InlineData(CardNetwork.AmericanExpress, "f10", "F10")]
    [InlineData(CardNetwork.AmericanExpress, "  F10  ", "F10")]
    [InlineData(CardNetwork.Discover, "ua01", "UA01")]
    [InlineData(CardNetwork.Discover, "rn2", "RN2")]
    [InlineData(CardNetwork.Visa, " 10.4 ", "10.4")]
    public void TryGet_is_case_insensitive_and_trims(CardNetwork network, string input, string canonical)
    {
        Assert.True(DisputeReasonCodes.TryGet(network, input, out var r));
        Assert.Equal(canonical, r.Code);
    }

    [Theory]
    [InlineData(CardNetwork.Visa, "10.04")]
    [InlineData(CardNetwork.Visa, "10")]
    [InlineData(CardNetwork.Visa, "4853")]
    [InlineData(CardNetwork.Mastercard, "10.4")]
    [InlineData(CardNetwork.Mastercard, "9999")]
    [InlineData(CardNetwork.AmericanExpress, "UA01")]
    [InlineData(CardNetwork.Discover, "F10")]
    [InlineData(CardNetwork.Visa, "")]
    [InlineData(CardNetwork.Visa, "   ")]
    [InlineData(CardNetwork.Visa, null)]
    [InlineData((CardNetwork)99, "10.4")]
    public void TryGet_misses(CardNetwork network, string? input)
    {
        Assert.False(DisputeReasonCodes.TryGet(network, input, out var r));
        Assert.Equal(default, r);
    }

    [Fact]
    public void ByNetwork_preserves_declared_order_and_is_stable()
    {
        var visa = DisputeReasonCodes.ByNetwork(CardNetwork.Visa);
        Assert.Equal("10.1", visa[0].Code);
        Assert.Equal("13.9", visa[^1].Code);
        Assert.True(visa.Equals(DisputeReasonCodes.ByNetwork(CardNetwork.Visa)));
        Assert.Empty(DisputeReasonCodes.ByNetwork((CardNetwork)99));
        Assert.Empty(DisputeReasonCodes.ByCategory(CardNetwork.Visa, (DisputeCategory)99));
    }

    [Fact]
    public void Discover_AP_is_cancelled_recurring_transaction()
    {
        Assert.True(DisputeReasonCodes.TryGet(CardNetwork.Discover, "AP", out var ap));
        Assert.Equal("Cancelled Recurring Transaction", ap.Title);
        Assert.Equal(DisputeCategory.ConsumerDispute, ap.Category);
        Assert.NotEqual(DisputeCategory.ProcessingError, ap.Category);
    }

    [Fact]
    public void Collections_are_immutable_and_do_not_expose_a_mutable_array()
    {
        IReadOnlyList<ReasonCode> all = DisputeReasonCodes.All;
        IReadOnlyList<ReasonCode> visa = DisputeReasonCodes.ByNetwork(CardNetwork.Visa);
        IReadOnlyList<ReasonCode> fraud = DisputeReasonCodes.ByCategory(CardNetwork.Visa, DisputeCategory.Fraud);
        Assert.False(all is ReasonCode[]);
        Assert.False(visa is ReasonCode[]);
        Assert.False(fraud is ReasonCode[]);
        Assert.False(typeof(ReasonCode[]).IsAssignableFrom(DisputeReasonCodes.All.GetType()));
        Assert.Throws<NotSupportedException>(() => ((System.Collections.IList)all)[0] = default);
        Assert.Equal("10.1", DisputeReasonCodes.All[0].Code);
    }

    [Fact]
    public void RulesEdition_is_published_and_shared()
    {
        Assert.Contains("2026-10", DisputeReasonCodes.RulesEdition);
        Assert.Equal(DisputeReasonCodes.RulesEdition, NetworkDefaults.RulesEdition);
    }
}

public class ReasonCodeTests
{
    [Fact]
    public void Constructor_validates()
    {
        var ok = new ReasonCode(CardNetwork.Visa, "10.4", "Title", DisputeCategory.Fraud);
        Assert.Equal("10.4", ok.Code);
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReasonCode((CardNetwork)9, "1", "T", DisputeCategory.Fraud));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReasonCode(CardNetwork.Visa, "1", "T", (DisputeCategory)9));
        Assert.Throws<ArgumentNullException>(() => new ReasonCode(CardNetwork.Visa, null!, "T", DisputeCategory.Fraud));
        Assert.Throws<ArgumentException>(() => new ReasonCode(CardNetwork.Visa, "1", " ", DisputeCategory.Fraud));
    }

    [Fact]
    public void Equality_is_by_value()
    {
        var a = new ReasonCode(CardNetwork.Visa, "10.4", "T", DisputeCategory.Fraud);
        var b = new ReasonCode(CardNetwork.Visa, "10.4", "T", DisputeCategory.Fraud);
        var c = new ReasonCode(CardNetwork.Visa, "10.3", "T", DisputeCategory.Fraud);
        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }
}

public class NetworkDefaultsTests
{
    [Theory]
    [InlineData(CardNetwork.Visa, 30)]
    [InlineData(CardNetwork.Mastercard, 45)]
    [InlineData(CardNetwork.AmericanExpress, 20)]
    [InlineData(CardNetwork.Discover, 30)]
    public void Defaults_are_the_documented_calendar_windows(CardNetwork network, int days)
    {
        var window = NetworkDefaults.DefaultResponseWindow(network);
        Assert.Equal(days, window.Days);
        Assert.Equal(DayCountBasis.CalendarDays, window.Basis);
    }

    [Theory]
    [InlineData(CardNetwork.Visa, 2026, 4, 1)]
    [InlineData(CardNetwork.Mastercard, 2026, 4, 16)]
    [InlineData(CardNetwork.AmericanExpress, 2026, 3, 22)]
    [InlineData(CardNetwork.Discover, 2026, 4, 1)]
    public void Defaults_feed_the_calculator(CardNetwork network, int y, int m, int d)
    {
        var due = DeadlineCalculator.DueDate(new DateOnly(2026, 3, 2), NetworkDefaults.DefaultResponseWindow(network));
        Assert.Equal(new DateOnly(y, m, d), due);
    }

    [Fact]
    public void Caller_supplied_window_ignores_defaults()
    {
        var due = DeadlineCalculator.DueDate(new DateOnly(2026, 3, 2), ResponseWindow.Business(10));
        Assert.Equal(new DateOnly(2026, 3, 16), due);
    }

    [Fact]
    public void Undefined_network_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NetworkDefaults.DefaultResponseWindow((CardNetwork)99));
    }

    [Fact]
    public void Mutation_sanity()
    {
        Assert.NotEqual(30, NetworkDefaults.DefaultResponseWindow(CardNetwork.Mastercard).Days);
        Assert.NotEqual(NetworkDefaults.DefaultResponseWindow(CardNetwork.Visa), NetworkDefaults.DefaultResponseWindow(CardNetwork.AmericanExpress));
    }
}
