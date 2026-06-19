using HotelAvailability.Api.Common.Abstractions;
using HotelAvailability.Api.Common.Results;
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

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value.AvailableRooms);

        var firstRatePlan = result.Value.AvailableRooms[0].RatePlans[0];
        Assert.Equal(480.00m, firstRatePlan.TotalPrice.Amount);
        Assert.Equal("EUR", firstRatePlan.TotalPrice.Currency);
        Assert.NotNull(firstRatePlan.CancellationPolicy);
    }

    [Fact]
    public async Task ExecuteAsync_WhenCheckInIsBeforeToday_ReturnsValidationFailure()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(checkIn: Today.AddDays(-1), checkOut: Today.AddDays(2));

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        AssertValidationFailure(result, "checkIn");
    }

    [Fact]
    public async Task ExecuteAsync_WhenCheckOutIsBeforeOrEqualCheckIn_ReturnsValidationFailure()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(checkIn: Today.AddDays(2), checkOut: Today.AddDays(2));

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        AssertValidationFailure(result, "checkOut");
    }

    [Fact]
    public async Task ExecuteAsync_WhenStayIsLongerThanOneMonth_ReturnsValidationFailure()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(checkIn: Today.AddDays(1), checkOut: Today.AddDays(1).AddMonths(1).AddDays(1));

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        AssertValidationFailure(result, "checkOut");
    }

    [Fact]
    public async Task ExecuteAsync_WhenChildAgeIsInvalid_ReturnsValidationFailure()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(childrenAges: [6, 18]);

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        AssertValidationFailure(result, "childrenAges");
    }

    [Fact]
    public async Task ExecuteAsync_WhenHotelIsUnknown_ReturnsNotFoundFailure()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(hotelId: "missing-hotel");

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.True(result.IsFailure);
        var error = Assert.Single(result.Errors);
        Assert.Equal(ErrorType.NotFound, error.Type);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoRoomsMatchOccupancy_ReturnsSuccessWithEmptyRooms()
    {
        var useCase = CreateUseCase(new InMemoryAvailabilityCatalog());
        var query = CreateQuery(rooms: 1, adults: 5);

        var result = await useCase.ExecuteAsync(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.AvailableRooms);
    }

    private static SearchAvailabilityUseCase CreateUseCase(IAvailabilityCatalog catalog)
    {
        return new SearchAvailabilityUseCase(catalog, new FixedClock(Today));
    }

    private static SearchAvailabilityQuery CreateQuery(
        string hotelId = "hotel-001",
        DateOnly? checkIn = null,
        DateOnly? checkOut = null,
        int rooms = 1,
        int adults = 2,
        IReadOnlyList<int>? childrenAges = null)
    {
        return new SearchAvailabilityQuery(
            hotelId,
            checkIn ?? Today.AddDays(1),
            checkOut ?? Today.AddDays(3),
            rooms,
            adults,
            childrenAges ?? []);
    }

    private static void AssertValidationFailure(Result<SearchAvailabilityResponse> result, string expectedField)
    {
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, error =>
            error.Type == ErrorType.Validation &&
            error.PropertyName == expectedField);
    }

    private sealed class FixedClock(DateOnly today) : ISystemClock
    {
        public DateOnly Today { get; } = today;

        public DateTimeOffset UtcNow { get; } = new(2026, 6, 19, 12, 0, 0, TimeSpan.Zero);
    }
}
