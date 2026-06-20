using HotelAvailability.Api.Features.Availability;
using HotelAvailability.Api.Infrastructure;

namespace HotelAvailability.Tests.Availability;

public sealed class AvailabilityUseCaseTests
{
    private static readonly DateOnly CheckIn = new(2026, 7, 1);
    private static readonly DateOnly CheckOut = new(2026, 7, 5);

    [Fact]
    public async Task ValidSearch_ReturnsAvailableRoomsAndCalculatedPrices()
    {
        var useCase = CreateUseCase();
        var query = CreateValidAvailabilityQuery();

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        Assert.NotEmpty(response.AvailableRooms);
        AssertRatePlanTotal(response, "deluxe-flex-breakfast", 600m);
        AssertRatePlanTotal(response, "family-flex-half-board", 720m);
    }

    [Fact]
    public async Task ChildAgeAffectsRoomOccupancy()
    {
        var useCase = CreateUseCase();
        var query = CreateValidAvailabilityQuery(childAges: [7]);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal(1, response.Guests.Children);
        Assert.Equal(0, response.Guests.Infants);
        Assert.Equal(3, response.Guests.TotalGuests);
        Assert.Equal(3, response.Guests.OccupancyGuests);
        Assert.DoesNotContain(response.AvailableRooms, room => room.RoomId == "standard-double");
        Assert.Contains(response.AvailableRooms, room => room.RoomId is "deluxe-double" or "family-room");
    }

    [Fact]
    public async Task InfantDoesNotCountAgainstMainOccupancy()
    {
        var useCase = CreateUseCase();
        var query = CreateValidAvailabilityQuery(childAges: [1]);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal(1, response.Guests.Children);
        Assert.Equal(1, response.Guests.Infants);
        Assert.Equal(3, response.Guests.TotalGuests);
        Assert.Equal(2, response.Guests.OccupancyGuests);
        Assert.Contains(response.AvailableRooms, room => room.RoomId == "standard-double");
    }

    private static AvailabilityUseCase CreateUseCase()
    {
        return new AvailabilityUseCase(new InMemoryAvailabilityCatalog());
    }

    private static AvailabilityQuery CreateValidAvailabilityQuery(IReadOnlyList<int>? childAges = null)
    {
        return new AvailabilityQuery(
            "hotel-001",
            CheckIn,
            CheckOut,
            1,
            2,
            childAges ?? []);
    }

    private static void AssertRatePlanTotal(
        AvailabilityResponse response,
        string ratePlanId,
        decimal expectedAmount)
    {
        var ratePlan = response.AvailableRooms
            .SelectMany(room => room.RatePlans)
            .Single(plan => plan.RatePlanId == ratePlanId);

        Assert.Equal(expectedAmount, ratePlan.TotalPrice.Amount);
        Assert.Equal("EUR", ratePlan.TotalPrice.Currency);
    }
}
