using CreditApp.Common.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace CreditApp.Common;


public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Card> Cards { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // User <-> Card (1:N)
        builder.Entity<Card>()
            .HasOne(c => c.User)
            .WithMany(u => u.Cards)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Card <-> Transaction (1:N)
        builder.Entity<Transaction>()
            .HasOne(t => t.Card)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CardId)
            .OnDelete(DeleteBehavior.Cascade);

        // Card <-> Payment (1:N)
        builder.Entity<Payment>()
            .HasOne(p => p.Card)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.CardId)
            .OnDelete(DeleteBehavior.Cascade);

        // Payment <-> Transaction (1:1)
        builder.Entity<Payment>()
            .HasOne(p => p.Transaction)
            .WithOne(t => t.Payment)
            .HasForeignKey<Payment>(p => p.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
