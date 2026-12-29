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
    public Guid Id { get; } = Guid.NewGuid();
    public IReadOnlyList<LedgerEntry> Entries { get; }
    public Guid? ReversesTransactionId { get; }
    public string? Reason { get; }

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

    private LedgerTransaction(IEnumerable<LedgerEntry> entries, Guid reversesId, string reason)
        : this(entries)
    {
        ReversesTransactionId = reversesId;
        Reason = reason;
    }

    public LedgerTransaction Reverse(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A reversal needs a reason", nameof(reason));
        }

        var swapped = Entries.Select(e => new LedgerEntry(
            e.AccountId,
            e.Direction == EntryDirection.Debit ? EntryDirection.Credit : EntryDirection.Debit,
            e.Amount));

        return new LedgerTransaction(swapped, Id, reason);
    }
}
