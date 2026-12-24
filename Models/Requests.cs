using System.ComponentModel.DataAnnotations;

namespace SalonBooking.Models;

public class CreateBookingRequest
{
    [Required, StringLength(100)]
    public string? CustomerName { get; set; }

    [Required, RegularExpression(@"^\+?[0-9]{10,15}$",
        ErrorMessage = "Phone must be 10 to 15 digits, with an optional leading +.")]
    public string? Phone { get; set; }

    [Required, StringLength(100)]
    public string? ServiceName { get; set; }

    [Required, StringLength(100)]
    public string? StylistName { get; set; }

    [Required]
    public DateTimeOffset? BookingTime { get; set; }
}

public class UpdateStatusRequest
{
    [Required]
    public BookingStatus? Status { get; set; }
}
