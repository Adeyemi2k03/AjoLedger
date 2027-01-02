using AjoLedger.Domain;
using Microsoft.EntityFrameworkCore;

namespace AjoLedger.Infrastructure;

public class AjoLedgerDbContext(DbContextOptions<AjoLedgerDbContext> options) : DbContext(options)
{
    public DbSet<Group> Groups => Set<Group>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(group =>
        {
            group.ToTable("groups");
            group.HasKey(g => g.Id);
            group.Property(g => g.Id).HasColumnName("id").ValueGeneratedNever();
            group.Property(g => g.Name).HasColumnName("name");
            group.Property(g => g.Frequency).HasColumnName("frequency").HasConversion<string>();
            group.Property(g => g.PayoutOrder).HasColumnName("payout_order").HasConversion<string>();
            group.Property(g => g.Size).HasColumnName("size");
            group.Property(g => g.InviteCode).HasColumnName("invite_code");
            group.HasIndex(g => g.InviteCode).IsUnique();

            group.ComplexProperty(g => g.Contribution, money =>
            {
                money.Property(m => m.AmountMinor).HasColumnName("contribution_amount_minor");
                money.Property(m => m.Currency).HasColumnName("contribution_currency");
            });

            group.OwnsMany(g => g.Members, member =>
            {
                member.ToTable("members");
                member.WithOwner().HasForeignKey("GroupId");
                member.Property<Guid>("GroupId").HasColumnName("group_id");
                member.Property(m => m.UserId).HasColumnName("user_id").ValueGeneratedNever();
                member.Property(m => m.Role).HasColumnName("role").HasConversion<string>();
                member.HasKey("GroupId", nameof(Member.UserId));
            });
        });
    }
}