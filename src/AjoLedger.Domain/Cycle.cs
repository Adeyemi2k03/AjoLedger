namespace AjoLedger.Domain;

public class Cycle
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid GroupId { get; }
    public Guid RecipientId { get; }
    public bool IsPaidOut { get; private set; }

    public Cycle(Guid groupId, Guid recipientId)
    {
        GroupId = groupId;
        RecipientId = recipientId;
    }

    public Result PayOut(Group group, IReadOnlyCollection<Contribution> contributions, Guid userId)
    {
        if (group.Id != GroupId)
        {
            throw new ArgumentException("This cycle belongs to another group", nameof(group));
        }

        if (!group.Members.Any(m => m.UserId == userId && m.Role == MemberRole.Organizer))
        {
            return new Result(false, "Only the organizer can record a payout");
        }

        if (IsPaidOut)
        {
            return new Result(false, "This cycle has already been paid out");
        }

        if (group.Members.Count < group.Size)
        {
            return new Result(false, "The group is not full yet");
        }

        if (!group.Members.Any(m => m.UserId == RecipientId))
        {
            return new Result(false, "The recipient is not in this group");
        }

        var everyonePaid = group.Members.All(m => contributions.Any(c =>
            c.CycleId == Id &&
            c.MemberId == m.UserId &&
            c.Status == ContributionStatus.Confirmed &&
            c.Amount == group.Contribution));

        if (!everyonePaid)
        {
            return new Result(false, "Not every contribution is confirmed");
        }

        IsPaidOut = true;
        return new Result(true);
    }
}