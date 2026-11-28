using Chargebacks;

namespace Chargebacks.Tests.Cases;

public class DisputeCaseTests
{
    private static readonly DateOnly Opened = new(2026, 3, 2);

    private static DisputeCase NewCase(DisputeStage stage = DisputeStage.FirstChargeback, ReasonCode? reason = null) =>
        new(CardNetwork.Visa, reason, stage, Opened);

    [Fact]
    public void Constructor_keeps_values()
    {
        DisputeReasonCodes.TryGet(CardNetwork.Visa, "10.4", out var reason);
        var c = NewCase(DisputeStage.Inquiry, reason);
        Assert.Equal(CardNetwork.Visa, c.Network);
        Assert.Equal(reason, c.Reason);
        Assert.Equal(DisputeStage.Inquiry, c.Stage);
        Assert.Equal(Opened, c.OpenedOn);
    }

    [Fact]
    public void Constructor_rejects_bad_input()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DisputeCase((CardNetwork)9, null, DisputeStage.Inquiry, Opened));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DisputeCase(CardNetwork.Visa, null, (DisputeStage)9, Opened));
        DisputeReasonCodes.TryGet(CardNetwork.Mastercard, "4853", out var mc);
        Assert.Throws<ArgumentException>(() => NewCase(reason: mc));
    }

    [Fact]
    public void WithStage_valid_advances_and_returns_a_new_instance()
    {
        var before = NewCase();
        var after = before.WithStage(DisputeStage.Representment);
        Assert.Equal(DisputeStage.Representment, after.Stage);
        Assert.Equal(DisputeStage.FirstChargeback, before.Stage);
        Assert.NotSame(before, after);
        Assert.Equal(before.Network, after.Network);
        Assert.Equal(before.OpenedOn, after.OpenedOn);
    }

    [Fact]
    public void WithStage_invalid_throws_and_leaves_original_untouched()
    {
        var c = NewCase();
        var ex = Assert.Throws<InvalidDisputeTransitionException>(() => c.WithStage(DisputeStage.Arbitration));
        Assert.Equal(DisputeStage.FirstChargeback, ex.From);
        Assert.Equal(DisputeStage.Arbitration, ex.To);
        Assert.Equal(DisputeStage.FirstChargeback, c.Stage);
        Assert.Throws<InvalidDisputeTransitionException>(() => NewCase(DisputeStage.Won).WithStage(DisputeStage.Lost));
    }

    [Fact]
    public void ComputeResponseDeadline_matches_the_calculator_directly()
    {
        var c = NewCase();
        var holidays = new HashSet<DateOnly> { new(2026, 3, 4) };
        var window = ResponseWindow.Business(5);
        Assert.Equal(new DateOnly(2026, 3, 10), c.ComputeResponseDeadline(window, holidays));
        Assert.Equal(DeadlineCalculator.DueDate(Opened, window, holidays), c.ComputeResponseDeadline(window, holidays));
        Assert.Equal(new DateOnly(2026, 3, 9), c.ComputeResponseDeadline(window));
        Assert.Equal(new DateOnly(2026, 4, 1), c.ComputeResponseDeadline(NetworkDefaults.DefaultResponseWindow(CardNetwork.Visa)));
    }

    [Fact]
    public void Equality_is_by_value()
    {
        Assert.Equal(NewCase(), NewCase());
        Assert.NotEqual(NewCase(), NewCase(DisputeStage.Inquiry));
    }
}
