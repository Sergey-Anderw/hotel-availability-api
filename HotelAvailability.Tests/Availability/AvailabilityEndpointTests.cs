using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HotelAvailability.Tests.Availability;

public sealed class AvailabilityEndpointTests
{
    [Fact]
    public async Task AvailabilityEndpoint_ValidRequest_ReturnsOk()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/hotels/hotel-001/availability?checkIn=2026-07-01&checkOut=2026-07-05&rooms=1&adults=2&childAges=1&childAges=7");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;

        Assert.Equal("hotel-001", root.GetProperty("hotelId").GetString());
        Assert.NotEmpty(root.GetProperty("availableRooms").EnumerateArray());
    }

    private static WebApplicationFactory<Program> CreateFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    }
}
