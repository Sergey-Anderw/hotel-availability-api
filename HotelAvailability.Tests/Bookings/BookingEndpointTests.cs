using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HotelAvailability.Tests.Bookings;

public sealed class BookingEndpointTests
{
    [Fact]
    public async Task BookingEndpoint_ValidRequest_ReturnsNotImplemented()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/bookings", CreateValidBookingRequest());

        Assert.Equal(HttpStatusCode.NotImplemented, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;

        Assert.Equal("Booking creation is not implemented.", root.GetProperty("title").GetString());
        Assert.Equal(501, root.GetProperty("status").GetInt32());
    }

    private static WebApplicationFactory<Program> CreateFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    }

    private static object CreateValidBookingRequest()
    {
        return new
        {
            hotelId = "hotel-001",
            roomId = "deluxe-double",
            ratePlanId = "deluxe-flex-breakfast",
            checkIn = "2026-07-01",
            checkOut = "2026-07-05",
            rooms = 1,
            adults = 2,
            childAges = new[] { 1, 7 },
            guestContact = new
            {
                firstName = "John",
                lastName = "Doe",
                email = "john.doe@example.com",
                phoneNumber = "+34600111222"
            }
        };
    }
}
