using Microsoft.EntityFrameworkCore;
using SalonBooking.Models;

namespace SalonBooking.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var booking = model.Entity<Booking>();
        booking.Property(b => b.CustomerName).HasMaxLength(100);
        booking.Property(b => b.Phone).HasMaxLength(16);
        booking.Property(b => b.ServiceName).HasMaxLength(100);
        booking.Property(b => b.StylistName).HasMaxLength(100);
        booking.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
        // SQL Server datetime2 does not store the time zone, so mark values as UTC when reading.
        booking.Property(b => b.BookingTimeUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
    }
}
