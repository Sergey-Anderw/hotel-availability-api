# Hotel Availability API

Small .NET test assignment API for hotel room availability search and a booking creation stub.

## Tech Stack

- C# / .NET 10
- ASP.NET Core Minimal APIs
- FluentValidation
- ProblemDetails error responses
- OpenAPI and Scalar UI in Development
- Deterministic in-memory data
- xUnit tests

## Run

```bash
dotnet build
dotnet run --project HotelAvailability.Api
```

Development URLs:

- OpenAPI: `/openapi/v1.json`
- Scalar UI: `/scalar/v1`

## Test

```bash
dotnet test
```

## Endpoints

### Search hotel availability

```http
GET /api/hotels/{hotelId}/availability
```

Sample request:

```http
GET /api/hotels/hotel-001/availability?checkIn=2026-07-01&checkOut=2026-07-05&rooms=1&adults=2&childAges=1&childAges=7
```

Child ages are provided as repeated query parameters. Children aged `0–2` are treated as infants and do not count against the main room occupancy, but they are limited by room infant capacity. Children aged `3–17` count against child capacity and main occupancy.

### Create booking

```http
POST /api/bookings
```

Sample request body:

```json
{
  "hotelId": "hotel-001",
  "roomId": "deluxe-double",
  "ratePlanId": "deluxe-flex-breakfast",
  "checkIn": "2026-07-01",
  "checkOut": "2026-07-05",
  "rooms": 1,
  "adults": 2,
  "childAges": [1, 7],
  "guestContact": {
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "phoneNumber": "+34600111222"
  }
}
```

Booking creation is intentionally not implemented and returns a `501 ProblemDetails` response.
