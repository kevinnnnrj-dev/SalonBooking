# Salon Booking API

ASP.NET Core Web API with EF Core and SQL Server.

## Run
Requires the .NET 10 SDK and SQL Server (LocalDB or Express).
Set the server in `appsettings.json` if yours is not LocalDB.

    dotnet run --urls http://localhost:5000

The `SalonBooking` database is created on first run, and `schema.sql` creates the table and index.

## Endpoints
| Method | URL | Purpose |
|---|---|---|
| POST | /api/bookings | Create a booking |
| GET | /api/bookings | List bookings |
| GET | /api/bookings/{id} | Get one booking |
| PATCH | /api/bookings/{id}/status | Change status |

Create:

    POST /api/bookings
    Content-Type: application/json

    {"customerName":"Anu","phone":"+919876543210","serviceName":"Haircut",
     "stylistName":"Meera","bookingTime":"2027-01-15T10:00:00+05:30"}

List: `GET /api/bookings`

Get one: `GET /api/bookings/1`

Update status:

    PATCH /api/bookings/1/status
    Content-Type: application/json

    {"status":"Confirmed"}

## Rules
- Pending to Confirmed to Completed. Pending or Confirmed can be Cancelled.
- A stylist cannot have two active bookings in the same slot.
- Every appointment is a 30-minute slot starting at :00 or :30. Per-service durations are not modelled.
- Send a time zone offset with `bookingTime`. Responses are in UTC.

## AI usage
- **Tool:** Claude
- **What I asked:** To explain the layered architecture, migrate to SQL Server and structure meaningful commits.
- **What it got wrong:** It only blocked identical start times, so one stylist could be booked at 10:00 and 10:15.
- **What I fixed:** With Claude's help, I added 30-minute booking slots, then built and tested the change locally.
