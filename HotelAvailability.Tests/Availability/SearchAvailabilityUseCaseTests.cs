using HotelAvailability.Api.Features.Availability;
using HotelAvailability.Api.Infrastructure;

namespace HotelAvailability.Tests.Availability;

public sealed class SearchAvailabilityUseCaseTests
{
    private static readonly DateOnly Today = new(2026, 6, 19);

    [Fact]
    public async Task ExecuteAsync_WhenSearchIsValid_ReturnsAvailableRoomsWithTotalPrice()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(
            checkIn: Today.AddDays(1),
            checkOut: Today.AddDays(3),
            rooms: 2,
            adults: 2);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        Assert.NotEmpty(response.AvailableRooms);

        var firstRatePlan = response.AvailableRooms[0].RatePlans[0];
        Assert.Equal(480.00m, firstRatePlan.TotalPrice.Amount);
        Assert.Equal("EUR", firstRatePlan.TotalPrice.Currency);
        Assert.NotNull(firstRatePlan.CancellationPolicy);
    }

    [Fact]
    public async Task ExecuteAsync_WithTwoAdultsAndNoChildren_ReturnsAllMatchingRooms()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(adults: 2);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        AssertRoomIds(response, "standard-double", "deluxe-double", "family-room");
    }

    [Fact]
    public async Task ExecuteAsync_WithTwoAdultsAndChild_ReturnsRoomsAllowingChild()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(adults: 2, childAges: [6]);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        AssertRoomIds(response, "deluxe-double", "family-room");
    }

    [Fact]
    public async Task ExecuteAsync_WithTwoAdultsAndInfant_AllowsStandardDouble()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(adults: 2, childAges: [1]);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        AssertRoomIds(response, "standard-double", "deluxe-double", "family-room");
        Assert.Equal(1, response.Guests.Children);
        Assert.Equal(1, response.Guests.Infants);
        Assert.Equal(3, response.Guests.TotalGuests);
        Assert.Equal(2, response.Guests.OccupancyGuests);
    }

    [Fact]
    public async Task ExecuteAsync_WithTwoAdultsInfantAndChild_ExcludesStandardDouble()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(adults: 2, childAges: [1, 7]);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        AssertRoomIds(response, "deluxe-double", "family-room");
        Assert.Equal(2, response.Guests.Children);
        Assert.Equal(1, response.Guests.Infants);
        Assert.Equal(4, response.Guests.TotalGuests);
        Assert.Equal(3, response.Guests.OccupancyGuests);
    }

    [Fact]
    public async Task ExecuteAsync_WithTwoAdultsAndTwoInfants_ExcludesStandardDouble()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(adults: 2, childAges: [1, 2]);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        Assert.DoesNotContain(response.AvailableRooms, room => room.RoomId == "standard-double");
    }

    [Fact]
    public async Task ExecuteAsync_WhenHotelIsUnknown_ReturnsNull()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(hotelId: "missing-hotel");

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.Null(response);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoRoomsMatchOccupancy_ReturnsSuccessWithEmptyRooms()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(rooms: 1, adults: 5);

        var response = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Empty(response.AvailableRooms);
    }

    private static SearchAvailabilityUseCase CreateUseCase(IAvailabilityCatalog catalog)
    {
        return new SearchAvailabilityUseCase(catalog);
    }

    private static SearchAvailabilityQuery CreateQuery(
        string hotelId = "hotel-001",
        DateOnly? checkIn = null,
        DateOnly? checkOut = null,
        int rooms = 1,
        int adults = 2,
        IReadOnlyList<int>? childAges = null)
    {
        return new SearchAvailabilityQuery(
            hotelId,
            checkIn ?? Today.AddDays(1),
            checkOut ?? Today.AddDays(3),
            rooms,
            adults,
            childAges ?? []);
    }

    private static void AssertRoomIds(SearchAvailabilityResponse response, params string[] expectedRoomIds)
    {
        Assert.Equal(expectedRoomIds, response.AvailableRooms.Select(room => room.RoomId));
    }
}
