using AjoLedger.Domain;
using AjoLedger.Infrastructure;
using Xunit;

namespace AjoLedger.Tests.Persistence;

public class GroupStorageTests
{
    private static AjoLedgerDbContext NewDb() => new DesignTimeDbContextFactory().CreateDbContext([]);

    [Fact]
    public void Saves_and_loads_a_group_with_its_members()
    {
        var organizer = Guid.NewGuid();
        var ada = Guid.NewGuid();
        var group = new Group(organizer, "Market women", new Money(500_000, "NGN"), Frequency.Monthly, PayoutOrder.Fixed, 3);

        using (var db = NewDb())
        {
            db.Groups.Add(group);
            db.SaveChanges();
        }

        using (var db = NewDb())
        {
            var saved = db.Groups.Single(g => g.Id == group.Id);
            saved.Join(ada, saved.InviteCode);
            db.SaveChanges();
        }

        using (var db = NewDb())
        {
            var loaded = db.Groups.Single(g => g.Id == group.Id);

            Assert.Equal(group.Contribution, loaded.Contribution);
            Assert.Equal(group.InviteCode, loaded.InviteCode);
            Assert.Equal(2, loaded.Members.Count);
            Assert.Contains(loaded.Members, m => m.UserId == organizer && m.Role == MemberRole.Organizer);
            Assert.Contains(loaded.Members, m => m.UserId == ada && m.Role == MemberRole.Member);

            db.Groups.Remove(loaded);
            db.SaveChanges();
        }
    }
}