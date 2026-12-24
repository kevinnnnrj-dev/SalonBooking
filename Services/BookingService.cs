using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;

namespace SalonBooking.Services;

public class BookingService(AppDbContext db) : IBookingService
{
    public Task<List<Booking>> ListAsync() =>
        db.Bookings.AsNoTracking().OrderBy(b => b.BookingTimeUtc).ToListAsync();

    public Task<Booking?> GetAsync(int id) =>
        db.Bookings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == id);

    public async Task<BookingResult> CreateAsync(CreateBookingRequest request)
    {
        // Drop seconds so 10:00:00 and 10:00:30 count as the same slot.
        var utc = request.BookingTime!.Value.UtcDateTime;
        utc = utc.AddTicks(-(utc.Ticks % TimeSpan.TicksPerMinute));
        if (utc <= DateTime.UtcNow) return new(null, BookingError.PastTime);
        if (utc.Minute % 30 != 0) return new(null, BookingError.InvalidSlot);

        var booking = new Booking
        {
            CustomerName = request.CustomerName!.Trim(),
            Phone = request.Phone!,
            ServiceName = request.ServiceName!.Trim(),
            StylistName = request.StylistName!.Trim(),
            BookingTimeUtc = utc
        };
        db.Bookings.Add(booking);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // 2601 and 2627 = duplicate key. This also covers simultaneous requests.
            return new(null, BookingError.SlotTaken);
        }

        return new(booking);
    }

    public async Task<BookingResult> UpdateStatusAsync(int id, BookingStatus to)
    {
        var booking = await GetAsync(id);
        if (booking is null) return new(null, BookingError.NotFound);
        if (!Booking.CanChange(booking.Status, to)) return new(booking, BookingError.InvalidTransition);

        // Update only if nobody changed the status since we read it.
        var from = booking.Status;
        var rows = await db.Bookings
            .Where(b => b.Id == id && b.Status == from)
            .ExecuteUpdateAsync(set => set.SetProperty(b => b.Status, to));
        if (rows == 0) return new(null, BookingError.Changed);

        booking.Status = to;
        return new(booking);
    }
}
