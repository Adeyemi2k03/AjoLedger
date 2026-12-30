using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class ContributionPostingTests
{
    private static readonly Guid Collected = Guid.NewGuid();
    private static readonly Guid MemberAccount = Guid.NewGuid();

    private static Contribution New() =>
        new(Guid.NewGuid(), Guid.NewGuid(), new Money(500_000, "NGN"));

    [Fact]
    public void Confirmed_contribution_debits_collected_and_credits_member()
    {
        var contribution = New();
        contribution.Confirm();

        var posting = contribution.ToLedger(Collected, MemberAccount);

        Assert.Contains(posting.Entries, e => e.AccountId == Collected && e.Direction == EntryDirection.Debit);
        Assert.Contains(posting.Entries, e => e.AccountId == MemberAccount && e.Direction == EntryDirection.Credit);
    }

    [Fact]
    public void Pending_contribution_cannot_be_posted()
    {
        Assert.Throws<InvalidOperationException>(() => New().ToLedger(Collected, MemberAccount));
    }

    [Fact]
    public void Rejected_contribution_cannot_be_posted()
    {
        var contribution = New();
        contribution.Reject();

        Assert.Throws<InvalidOperationException>(() => contribution.ToLedger(Collected, MemberAccount));
    }
}
