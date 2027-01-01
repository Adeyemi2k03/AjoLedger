using System.Security.Cryptography;

namespace AjoLedger.Domain;

public enum Frequency { Weekly, Monthly }

public enum PayoutOrder { Fixed, RandomDraw }

public enum MemberRole { Organizer, Member }

public record Member(Guid UserId, MemberRole Role);

public class Group
{
    private readonly List<Member> _members = [];

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public Money Contribution { get; }
    public Frequency Frequency { get; }
    public PayoutOrder PayoutOrder { get; }
    public int Size { get; }

    // no O, 0, I or 1 because people read these out to each other
    public string InviteCode { get; } = RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 8);

    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    // used by EF Core when loading a saved group
    private Group()
    {
        Name = null!;
    }
    public Group(Guid organizerId, string name, Money contribution, Frequency frequency, PayoutOrder payoutOrder, int size)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A group needs a name", nameof(name));
        }

        if (contribution.AmountMinor <= 0)
        {
            throw new ArgumentException("Contribution must be above zero", nameof(contribution));
        }

        if (size < 2)
        {
            throw new ArgumentException("A group needs at least two members", nameof(size));
        }

        Name = name.Trim();
        Contribution = contribution;
        Frequency = frequency;
        PayoutOrder = payoutOrder;
        Size = size;
        _members.Add(new Member(organizerId, MemberRole.Organizer));
    }

    public Result Join(Guid userId, string inviteCode)
    {
        if (!string.Equals(inviteCode, InviteCode, StringComparison.OrdinalIgnoreCase))
        {
            return new Result(false, "Wrong invite code");
        }

        if (_members.Any(m => m.UserId == userId))
        {
            return new Result(false, "Already a member");
        }

        if (_members.Count >= Size)
        {
            return new Result(false, "Group is full");
        }

        _members.Add(new Member(userId, MemberRole.Member));
        return new Result(true);
    }
}