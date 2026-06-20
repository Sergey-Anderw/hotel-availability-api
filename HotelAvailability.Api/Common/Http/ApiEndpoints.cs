using HotelAvailability.Api.Features.Availability;
using HotelAvailability.Api.Features.Bookings;

namespace HotelAvailability.Api.Common.Http;

public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAvailabilityEndpoints();
        app.MapBookingEndpoints();

        return app;
    }
}
