namespace AjoLedger.Domain;

public enum ContributionStatus
{
    Pending,
    Confirmed,
    Rejected,
    Reversed
}

public record Result(bool IsSuccess, string? Error = null);

public class Contribution
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid MemberId { get; }
    public Guid CycleId { get; }
    public Money Amount { get; }
    public ContributionStatus Status { get; private set; } = ContributionStatus.Pending;

    public Contribution(Guid memberId, Guid cycleId, Money amount)
    {
        if (amount.AmountMinor <= 0)
        {
            throw new ArgumentException("Amount must be above zero", nameof(amount));
        }

        MemberId = memberId;
        CycleId = cycleId;
        Amount = amount;
    }

    public Result Confirm() => Move(ContributionStatus.Pending, ContributionStatus.Confirmed);

    public Result Reject() => Move(ContributionStatus.Pending, ContributionStatus.Rejected);

    public Result Reverse() => Move(ContributionStatus.Confirmed, ContributionStatus.Reversed);

    private Result Move(ContributionStatus from, ContributionStatus to)
    {
        if (Status != from)
        {
            return new Result(false, $"A {Status} contribution cannot become {to}");
        }

        Status = to;
        return new Result(true);
    }
}
