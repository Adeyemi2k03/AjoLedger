using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class LedgerTransactionTests
{
    private static LedgerEntry Debit(long kobo) =>
        new(Guid.NewGuid(), EntryDirection.Debit, new Money(kobo, "NGN"));

    private static LedgerEntry Credit(long kobo) =>
        new(Guid.NewGuid(), EntryDirection.Credit, new Money(kobo, "NGN"));

    [Fact]
    public void Accepts_a_balanced_transaction()
    {
        var transaction = new LedgerTransaction([Debit(500_000), Credit(500_000)]);

        Assert.Equal(2, transaction.Entries.Count);
    }

    [Fact]
    public void Rejects_an_unbalanced_transaction()
    {
        Assert.Throws<ArgumentException>(
            () => new LedgerTransaction([Debit(500_000), Credit(300_000)]));
    }

    [Fact]
    public void Rejects_an_empty_transaction()
    {
        // zero debits equal zero credits, so the balance check alone would let this through
        Assert.Throws<ArgumentException>(() => new LedgerTransaction([]));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Rejects_an_entry_that_is_not_above_zero(long kobo)
    {
        Assert.Throws<ArgumentException>(() => Debit(kobo));
    }
}
