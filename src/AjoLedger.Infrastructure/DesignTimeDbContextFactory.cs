using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AjoLedger.Infrastructure;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AjoLedgerDbContext>
{
    public AjoLedgerDbContext CreateDbContext(string[] args)
    {
        var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

        var options = new DbContextOptionsBuilder<AjoLedgerDbContext>()
            .UseNpgsql($"Host=127.0.0.1;Port=5434;Database=ajoledger;Username=ajoledger;Password={password}")
            .Options;

        return new AjoLedgerDbContext(options);
    }
}