namespace AjoLedger.Domain;

public enum EntryDirection
{
    Debit,
    Credit
}

public class LedgerEntry
{
    public Guid AccountId { get; }
    public EntryDirection Direction { get; }
    public Money Amount { get; }

    public LedgerEntry(Guid accountId, EntryDirection direction, Money amount)
    {
        if (amount.AmountMinor <= 0)
        {
            throw new ArgumentException("Amount must be above zero", nameof(amount));
        }

        AccountId = accountId;
        Direction = direction;
        Amount = amount;
    }
}

public class LedgerTransaction
{
    public IReadOnlyList<LedgerEntry> Entries { get; }

    public LedgerTransaction(IEnumerable<LedgerEntry> entries)
    {
        // take a copy so the caller can't change the lines after we've checked them
        var lines = entries.ToList();

        if (lines.Count == 0)
        {
            throw new ArgumentException("A transaction needs entries", nameof(entries));
        }

        var debits = lines.Where(e => e.Direction == EntryDirection.Debit).Sum(e => e.Amount.AmountMinor);
        var credits = lines.Where(e => e.Direction == EntryDirection.Credit).Sum(e => e.Amount.AmountMinor);

        if (debits != credits)
        {
            throw new ArgumentException("Debits and credits must be equal", nameof(entries));
        }

        Entries = lines.AsReadOnly();
    }
}
