using Microsoft.EntityFrameworkCore;
using TravelProject.Models;

namespace TravelProject.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Place> Places { get; set; }
    public DbSet<UserAccount> UserAccounts { get; set; }
    public DbSet<TravelHistoryEntry> TravelHistoryEntries => Set<TravelHistoryEntry>();
    public DbSet<TourOffer> TourOffers => Set<TourOffer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserAccount>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<TravelHistoryEntry>()
            .HasIndex(entry => new { entry.UserAccountId, entry.VisitedAt });

        modelBuilder.Entity<TourOffer>()
            .HasIndex(offer => new { offer.FromCity, offer.ToCity, offer.TransportType, offer.Price });

        modelBuilder.Entity<TravelHistoryEntry>()
            .Property(entry => entry.Budget)
            .HasPrecision(12, 2);

        modelBuilder.Entity<TourOffer>()
            .Property(offer => offer.Price)
            .HasPrecision(12, 2);

        modelBuilder.Entity<TravelHistoryEntry>()
            .HasOne(entry => entry.UserAccount)
            .WithMany(account => account.TravelHistoryEntries)
            .HasForeignKey(entry => entry.UserAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TourOffer>()
            .HasOne(offer => offer.OwnerAccount)
            .WithMany(account => account.TourOffers)
            .HasForeignKey(offer => offer.OwnerAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
