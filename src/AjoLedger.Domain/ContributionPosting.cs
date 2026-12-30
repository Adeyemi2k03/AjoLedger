namespace AjoLedger.Domain;

public static class ContributionPosting
{
    public static LedgerTransaction ToLedger(this Contribution contribution, Guid collectedFunds, Guid memberAccount)
    {
        if (contribution.Status != ContributionStatus.Confirmed)
        {
            throw new InvalidOperationException("Only confirmed contributions go into the ledger");
        }

        return new LedgerTransaction(
        [
            new LedgerEntry(collectedFunds, EntryDirection.Debit, contribution.Amount),
            new LedgerEntry(memberAccount, EntryDirection.Credit, contribution.Amount)
        ]);
    }
}
