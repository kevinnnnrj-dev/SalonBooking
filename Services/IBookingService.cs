using SalonBooking.Models;

namespace SalonBooking.Services;

public enum BookingError { None, PastTime, InvalidSlot, SlotTaken, NotFound, InvalidTransition, Changed }

public record BookingResult(Booking? Booking, BookingError Error = BookingError.None);

public interface IBookingService
{
    Task<List<Booking>> ListAsync();
    Task<Booking?> GetAsync(int id);
    Task<BookingResult> CreateAsync(CreateBookingRequest request);
    Task<BookingResult> UpdateStatusAsync(int id, BookingStatus to);
}
