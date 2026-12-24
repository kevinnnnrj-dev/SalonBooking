using Microsoft.AspNetCore.Mvc;
using SalonBooking.Models;
using SalonBooking.Services;

namespace SalonBooking.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController(IBookingService service) : ControllerBase
{
    [HttpGet]
    public Task<List<Booking>> List() => service.ListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Booking>> Get(int id)
    {
        var booking = await service.GetAsync(id);
        return booking is null ? NotFound() : booking;
    }

    [HttpPost]
    public async Task<ActionResult<Booking>> Create(CreateBookingRequest request)
    {
        var result = await service.CreateAsync(request);
        switch (result.Error)
        {
            case BookingError.PastTime:
                ModelState.AddModelError("BookingTime", "Booking time cannot be in the past.");
                return ValidationProblem(ModelState);
            case BookingError.InvalidSlot:
                ModelState.AddModelError("BookingTime", "Bookings must start on the hour or half hour.");
                return ValidationProblem(ModelState);
            case BookingError.SlotTaken:
                return Problem("This stylist is already booked at that time.", statusCode: 409);
            default:
                return CreatedAtAction(nameof(Get), new { id = result.Booking!.Id }, result.Booking);
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<Booking>> UpdateStatus(int id, UpdateStatusRequest request)
    {
        var to = request.Status!.Value;
        var result = await service.UpdateStatusAsync(id, to);
        return result.Error switch
        {
            BookingError.NotFound => NotFound(),
            BookingError.InvalidTransition =>
                Problem($"Cannot change status from {result.Booking!.Status} to {to}.", statusCode: 409),
            BookingError.Changed => Problem("The booking changed. Reload and try again.", statusCode: 409),
            _ => result.Booking!
        };
    }
}
