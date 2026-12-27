
using ConcertBooking.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.Data.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Concert> Concerts => Set<Concert>();

    public DbSet<Performance> Performances => Set<Performance>();

    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Concert -> Performance (1:M)
        modelBuilder.Entity<Performance>()
            .HasOne(p => p.Concert)
            .WithMany(c => c.Performances)
            .HasForeignKey(p => p.ConcertId)
            .OnDelete(DeleteBehavior.Restrict);

        // Performance -> Booking (1:M)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Performance)
            .WithMany(p => p.Bookings)
            .HasForeignKey(b => b.PerformanceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
