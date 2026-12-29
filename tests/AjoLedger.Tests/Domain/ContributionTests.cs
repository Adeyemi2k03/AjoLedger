using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class ContributionTests
{
    private static Contribution New() =>
        new(Guid.NewGuid(), Guid.NewGuid(), new Money(500_000, "NGN"));

    [Fact]
    public void Starts_as_pending()
    {
        Assert.Equal(ContributionStatus.Pending, New().Status);
    }

    [Fact]
    public void Needs_an_amount_above_zero()
    {
        Assert.Throws<ArgumentException>(
            () => new Contribution(Guid.NewGuid(), Guid.NewGuid(), new Money(0, "NGN")));
    }

    [Fact]
    public void Pending_can_be_confirmed()
    {
        var contribution = New();

        Assert.True(contribution.Confirm().IsSuccess);
        Assert.Equal(ContributionStatus.Confirmed, contribution.Status);
    }

    [Fact]
    public void Pending_can_be_rejected()
    {
        var contribution = New();

        Assert.True(contribution.Reject().IsSuccess);
        Assert.Equal(ContributionStatus.Rejected, contribution.Status);
    }

    [Fact]
    public void Confirmed_can_be_reversed()
    {
        var contribution = New();
        contribution.Confirm();

        Assert.True(contribution.Reverse().IsSuccess);
        Assert.Equal(ContributionStatus.Reversed, contribution.Status);
    }

    [Fact]
    public void Rejected_cannot_be_confirmed()
    {
        var contribution = New();
        contribution.Reject();

        Assert.False(contribution.Confirm().IsSuccess);
        Assert.Equal(ContributionStatus.Rejected, contribution.Status);
    }

    [Fact]
    public void Cannot_be_confirmed_twice()
    {
        var contribution = New();
        contribution.Confirm();

        Assert.False(contribution.Confirm().IsSuccess);
    }

    [Fact]
    public void Pending_cannot_be_reversed()
    {
        Assert.False(New().Reverse().IsSuccess);
    }
}
