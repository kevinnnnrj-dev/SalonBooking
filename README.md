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
- A stylist cannot have two active bookings starting in the same minute.
- Service duration is not modelled, so overlaps with different start times are allowed.
- Send a time zone offset with `bookingTime`. Responses are in UTC.

## AI usage
- Tool: Claude
- What I asked: to explain the layered design, switch the database to SQL Server and plan meaningful commits.
- What it got wrong: the first version used SQLite, so I had it switched to SQL Server, the preferred option in the task.
- What I fixed myself: no code changes. I ran the build and tested the success and error cases on my machine.

