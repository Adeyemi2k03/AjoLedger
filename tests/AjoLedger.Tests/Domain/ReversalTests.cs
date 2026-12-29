using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class ReversalTests
{
    private static readonly Guid Collected = Guid.NewGuid();
    private static readonly Guid Ade = Guid.NewGuid();

    private static LedgerTransaction Contribution() => new(
    [
        new LedgerEntry(Collected, EntryDirection.Debit, new Money(500_000, "NGN")),
        new LedgerEntry(Ade, EntryDirection.Credit, new Money(500_000, "NGN"))
    ]);

    [Fact]
    public void Swaps_debit_and_credit()
    {
        var reversal = Contribution().Reverse("Ade did not pay");

        Assert.Contains(reversal.Entries, e => e.AccountId == Ade && e.Direction == EntryDirection.Debit);
        Assert.Contains(reversal.Entries, e => e.AccountId == Collected && e.Direction == EntryDirection.Credit);
        Assert.All(reversal.Entries, e => Assert.Equal(500_000, e.Amount.AmountMinor));
    }

    [Fact]
    public void Points_to_the_original_and_keeps_the_reason()
    {
        var original = Contribution();

        var reversal = original.Reverse("Ade did not pay");

        Assert.Equal(original.Id, reversal.ReversesTransactionId);
        Assert.Equal("Ade did not pay", reversal.Reason);
        Assert.NotEqual(original.Id, reversal.Id);
    }

    [Fact]
    public void Leaves_the_original_unchanged()
    {
        var original = Contribution();

        original.Reverse("Ade did not pay");

        Assert.Contains(original.Entries, e => e.AccountId == Collected && e.Direction == EntryDirection.Debit);
    }

    [Fact]
    public void Needs_a_reason()
    {
        Assert.Throws<ArgumentException>(() => Contribution().Reverse(" "));
    }
}
