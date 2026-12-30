using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class GroupTests
{
    private static readonly Guid Organizer = Guid.NewGuid();

    private static Group New(string name = "Market women", long kobo = 500_000, int size = 3) =>
        new(Organizer, name, new Money(kobo, "NGN"), Frequency.Monthly, PayoutOrder.Fixed, size);

    [Fact]
    public void Organizer_is_the_first_member()
    {
        var member = Assert.Single(New().Members);

        Assert.Equal(Organizer, member.UserId);
        Assert.Equal(MemberRole.Organizer, member.Role);
    }

    [Fact]
    public void Member_joins_with_the_invite_code()
    {
        var group = New();

        Assert.True(group.Join(Guid.NewGuid(), group.InviteCode).IsSuccess);
        Assert.Equal(2, group.Members.Count);
    }

    [Fact]
    public void Wrong_code_is_rejected()
    {
        Assert.False(New().Join(Guid.NewGuid(), "WRONG").IsSuccess);
    }

    [Fact]
    public void Cannot_join_twice()
    {
        var group = New();

        Assert.False(group.Join(Organizer, group.InviteCode).IsSuccess);
    }

    [Fact]
    public void Cannot_join_a_full_group()
    {
        var group = New(size: 2);
        group.Join(Guid.NewGuid(), group.InviteCode);

        Assert.False(group.Join(Guid.NewGuid(), group.InviteCode).IsSuccess);
    }

    [Fact]
    public void Needs_a_name()
    {
        Assert.Throws<ArgumentException>(() => New(name: " "));
    }

    [Fact]
    public void Needs_at_least_two_members()
    {
        Assert.Throws<ArgumentException>(() => New(size: 1));
    }

    [Fact]
    public void Needs_an_amount_above_zero()
    {
        Assert.Throws<ArgumentException>(() => New(kobo: 0));
    }
}