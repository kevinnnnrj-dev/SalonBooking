namespace SalonBooking.Models;

public enum BookingStatus { Pending, Confirmed, Completed, Cancelled }

public class Booking
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string StylistName { get; set; } = "";
    public DateTime BookingTimeUtc { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public static bool CanChange(BookingStatus from, BookingStatus to) => (from, to) switch
    {
        (BookingStatus.Pending, BookingStatus.Confirmed) => true,
        (BookingStatus.Confirmed, BookingStatus.Completed) => true,
        (BookingStatus.Pending or BookingStatus.Confirmed, BookingStatus.Cancelled) => true,
        _ => false
    };
}
