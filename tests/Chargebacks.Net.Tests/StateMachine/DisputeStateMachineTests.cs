using Chargebacks;
using static Chargebacks.DisputeStage;

namespace Chargebacks.Tests.StateMachine;

public class DisputeStateMachineTests
{
    private static readonly Dictionary<DisputeStage, DisputeStage[]> Expected = new()
    {
        [Inquiry] = new[] { FirstChargeback },
        [FirstChargeback] = new[] { Representment, Accepted },
        [Representment] = new[] { PreArbitration, Won, Lost },
        [PreArbitration] = new[] { Arbitration, Won, Lost },
        [Arbitration] = new[] { Won, Lost },
        [Won] = Array.Empty<DisputeStage>(),
        [Lost] = Array.Empty<DisputeStage>(),
        [Accepted] = Array.Empty<DisputeStage>(),
    };

    private static readonly DisputeStage[] AllStages = Enum.GetValues<DisputeStage>();

    public static TheoryData<DisputeStage, DisputeStage> AllPairs()
    {
        var data = new TheoryData<DisputeStage, DisputeStage>();
        foreach (var from in AllStages)
        {
            foreach (var to in AllStages)
            {
                data.Add(from, to);
            }
        }

        return data;
    }

    [Fact]
    public void There_are_eight_stages()
    {
        Assert.Equal(8, AllStages.Length);
        Assert.Equal(8, Expected.Count);
    }

    [Theory]
    [MemberData(nameof(AllPairs))]
    public void CanTransition_matches_the_expected_table_for_every_pair(DisputeStage from, DisputeStage to) =>
        Assert.Equal(Expected[from].Contains(to), DisputeStateMachine.CanTransition(from, to));

    [Theory]
    [MemberData(nameof(AllPairs))]
    public void Transition_returns_target_or_throws_for_every_pair(DisputeStage from, DisputeStage to)
    {
        if (Expected[from].Contains(to))
        {
            Assert.Equal(to, DisputeStateMachine.Transition(from, to));
        }
        else
        {
            var ex = Assert.Throws<InvalidDisputeTransitionException>(() => DisputeStateMachine.Transition(from, to));
            Assert.Equal(from, ex.From);
            Assert.Equal(to, ex.To);
        }
    }

    [Theory]
    [InlineData(Inquiry)]
    [InlineData(FirstChargeback)]
    [InlineData(Representment)]
    [InlineData(PreArbitration)]
    [InlineData(Arbitration)]
    [InlineData(Won)]
    [InlineData(Lost)]
    [InlineData(Accepted)]
    public void AllowedNext_is_exact(DisputeStage stage)
    {
        var next = DisputeStateMachine.AllowedNext(stage);
        Assert.Equal(Expected[stage].Length, next.Count);
        Assert.True(Expected[stage].ToHashSet().SetEquals(next));
    }

    [Theory]
    [InlineData(Won)]
    [InlineData(Lost)]
    [InlineData(Accepted)]
    public void Terminal_stages_have_no_exit(DisputeStage stage)
    {
        Assert.True(DisputeStateMachine.IsTerminal(stage));
        Assert.Empty(DisputeStateMachine.AllowedNext(stage));
    }

    [Theory]
    [InlineData(Inquiry)]
    [InlineData(FirstChargeback)]
    [InlineData(Representment)]
    [InlineData(PreArbitration)]
    [InlineData(Arbitration)]
    public void Non_terminal_stages_have_an_exit(DisputeStage stage)
    {
        Assert.False(DisputeStateMachine.IsTerminal(stage));
        Assert.NotEmpty(DisputeStateMachine.AllowedNext(stage));
    }

    [Fact]
    public void Representative_disallowed_transitions_throw_with_a_clear_message()
    {
        var skip = Assert.Throws<InvalidDisputeTransitionException>(
            () => DisputeStateMachine.Transition(Inquiry, Representment));
        Assert.Equal("Cannot move a dispute from Inquiry to Representment.", skip.Message);

        Assert.Throws<InvalidDisputeTransitionException>(() => DisputeStateMachine.Transition(Won, Lost));
        Assert.Throws<InvalidDisputeTransitionException>(() => DisputeStateMachine.Transition(Representment, FirstChargeback));
        Assert.Throws<InvalidDisputeTransitionException>(() => DisputeStateMachine.Transition(Arbitration, Arbitration));
        Assert.Throws<InvalidDisputeTransitionException>(() => DisputeStateMachine.Transition(FirstChargeback, Won));
    }

    [Fact]
    public void Full_happy_path_walks_to_a_terminal_stage()
    {
        var stage = Inquiry;
        foreach (var next in new[] { FirstChargeback, Representment, PreArbitration, Arbitration, Won })
        {
            stage = DisputeStateMachine.Transition(stage, next);
        }

        Assert.Equal(Won, stage);
        Assert.True(DisputeStateMachine.IsTerminal(stage));
    }

    [Fact]
    public void Undefined_stages_are_handled()
    {
        var bad = (DisputeStage)99;
        Assert.False(DisputeStateMachine.CanTransition(bad, Won));
        Assert.False(DisputeStateMachine.CanTransition(Inquiry, bad));
        Assert.Throws<InvalidDisputeTransitionException>(() => DisputeStateMachine.Transition(Inquiry, bad));
        Assert.Throws<ArgumentOutOfRangeException>(() => DisputeStateMachine.AllowedNext(bad));
        Assert.Throws<ArgumentOutOfRangeException>(() => DisputeStateMachine.IsTerminal(bad));
    }

    [Fact]
    public void Mutation_sanity_a_wrong_table_entry_would_fail()
    {
        Assert.False(DisputeStateMachine.CanTransition(Won, Lost));
        Assert.True(DisputeStateMachine.CanTransition(FirstChargeback, Accepted));
        Assert.NotEqual(3, DisputeStateMachine.AllowedNext(Arbitration).Count);
    }
}
