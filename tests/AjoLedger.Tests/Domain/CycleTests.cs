using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class CycleTests
{
    private static readonly Guid Organizer = Guid.NewGuid();
    private static readonly Guid Ada = Guid.NewGuid();
    private static readonly Guid Bola = Guid.NewGuid();

    private static Group FullGroup()
    {
        var group = new Group(Organizer, "Market women", new Money(500_000, "NGN"), Frequency.Monthly, PayoutOrder.Fixed, 3);
        group.Join(Ada, group.InviteCode);
        group.Join(Bola, group.InviteCode);
        return group;
    }

    private static List<Contribution> AllPaid(Group group, Cycle cycle)
    {
        var contributions = group.Members
            .Select(m => new Contribution(m.UserId, cycle.Id, group.Contribution))
            .ToList();

        contributions.ForEach(c => c.Confirm());
        return contributions;
    }

    [Fact]
    public void Pays_out_when_everyone_is_confirmed()
    {
        var group = FullGroup();
        var cycle = new Cycle(group.Id, Ada);

        Assert.True(cycle.PayOut(group, AllPaid(group, cycle), Organizer).IsSuccess);
        Assert.True(cycle.IsPaidOut);
    }

    [Fact]
    public void Waits_when_a_member_has_not_paid()
    {
        var group = FullGroup();
        var cycle = new Cycle(group.Id, Ada);
        var contributions = AllPaid(group, cycle);
        contributions.RemoveAt(2);

        Assert.False(cycle.PayOut(group, contributions, Organizer).IsSuccess);
    }

    [Fact]
    public void Waits_while_a_contribution_is_pending()
    {
        var group = FullGroup();
        var cycle = new Cycle(group.Id, Ada);
        var contributions = AllPaid(group, cycle);
        contributions[2] = new Contribution(Bola, cycle.Id, group.Contribution);

        Assert.False(cycle.PayOut(group, contributions, Organizer).IsSuccess);
    }

    [Fact]
    public void Ignores_contributions_from_another_cycle()
    {
        var group = FullGroup();
        var oldCycle = new Cycle(group.Id, Organizer);
        var cycle = new Cycle(group.Id, Ada);

        Assert.False(cycle.PayOut(group, AllPaid(group, oldCycle), Organizer).IsSuccess);
    }

    [Fact]
    public void Cannot_pay_out_twice()
    {
        var group = FullGroup();
        var cycle = new Cycle(group.Id, Ada);
        var contributions = AllPaid(group, cycle);
        cycle.PayOut(group, contributions, Organizer);

        Assert.False(cycle.PayOut(group, contributions, Organizer).IsSuccess);
    }

    [Fact]
    public void Only_the_organizer_can_pay_out()
    {
        var group = FullGroup();
        var cycle = new Cycle(group.Id, Ada);

        Assert.False(cycle.PayOut(group, AllPaid(group, cycle), Ada).IsSuccess);
    }

    [Fact]
    public void Recipient_must_be_a_member()
    {
        var group = FullGroup();
        var cycle = new Cycle(group.Id, Guid.NewGuid());

        Assert.False(cycle.PayOut(group, AllPaid(group, cycle), Organizer).IsSuccess);
    }

    [Fact]
    public void Waits_until_the_group_is_full()
    {
        var group = new Group(Organizer, "Market women", new Money(500_000, "NGN"), Frequency.Monthly, PayoutOrder.Fixed, 3);
        var cycle = new Cycle(group.Id, Organizer);

        Assert.False(cycle.PayOut(group, AllPaid(group, cycle), Organizer).IsSuccess);
    }
}