using AjoLedger.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AjoLedger.Tests.Persistence;

public class MappingTests
{
    [Fact]
    public void Creates_a_groups_table()
    {
        var options = new DbContextOptionsBuilder<AjoLedgerDbContext>()
            .UseNpgsql("Host=localhost")
            .Options;
        using var db = new AjoLedgerDbContext(options);

        var sql = db.Database.GenerateCreateScript();

        Assert.Contains("CREATE TABLE", sql);
        Assert.Contains("contribution_amount_minor", sql);
        Assert.Contains("contribution_currency", sql);
    }
}