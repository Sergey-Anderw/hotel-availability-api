using HotelAvailability.Api.Common.Abstractions;
using HotelAvailability.Api.Features.Availability;

namespace HotelAvailability.Tests.Availability;

public sealed class SearchAvailabilityHttpRequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 19);

    private readonly SearchAvailabilityHttpRequestValidator validator = new(new FixedClock(Today));

    [Fact]
    public void Validate_WhenHotelIdIsEmpty_ReturnsValidationError()
    {
        var request = CreateRequest(hotelId: string.Empty);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "hotelId");
    }

    [Fact]
    public void Validate_WhenCheckInIsBeforeToday_ReturnsValidationError()
    {
        var request = CreateRequest(checkIn: Today.AddDays(-1), checkOut: Today.AddDays(1));

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "checkIn");
    }

    [Fact]
    public void Validate_WhenCheckInIsMoreThanOneYearAhead_ReturnsValidationError()
    {
        var request = CreateRequest(checkIn: Today.AddYears(1).AddDays(1), checkOut: Today.AddYears(1).AddDays(2));

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "checkIn");
    }

    [Fact]
    public void Validate_WhenCheckOutIsBeforeOrEqualCheckIn_ReturnsValidationError()
    {
        var request = CreateRequest(checkIn: Today.AddDays(2), checkOut: Today.AddDays(2));

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "checkOut");
    }

    [Fact]
    public void Validate_WhenStayIsLongerThanOneMonth_ReturnsValidationError()
    {
        var checkIn = Today.AddDays(1);
        var request = CreateRequest(checkIn: checkIn, checkOut: checkIn.AddMonths(1).AddDays(1));

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "checkOut");
    }

    [Fact]
    public void Validate_WhenRoomsIsZeroOrLess_ReturnsValidationError()
    {
        var request = CreateRequest(rooms: 0);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "rooms");
    }

    [Fact]
    public void Validate_WhenAdultsIsZeroOrLess_ReturnsValidationError()
    {
        var request = CreateRequest(adults: 0);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "adults");
    }

    [Fact]
    public void Validate_WhenChildAgeIsBelowZero_ReturnsValidationError()
    {
        var request = CreateRequest(childrenAges: [-1]);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "childrenAges");
    }

    [Fact]
    public void Validate_WhenChildAgeIsAboveSeventeen_ReturnsValidationError()
    {
        var request = CreateRequest(childrenAges: [18]);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "childrenAges");
    }

    [Fact]
    public void Validate_WhenRequestIsValid_Passes()
    {
        var request = CreateRequest();

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    private static SearchAvailabilityHttpRequest CreateRequest(
        string hotelId = "hotel-001",
        DateOnly? checkIn = null,
        DateOnly? checkOut = null,
        int rooms = 1,
        int adults = 2,
        int[]? childrenAges = null)
    {
        return new SearchAvailabilityHttpRequest
        {
            HotelId = hotelId,
            CheckIn = checkIn ?? Today.AddDays(1),
            CheckOut = checkOut ?? Today.AddDays(3),
            Rooms = rooms,
            Adults = adults,
            ChildrenAges = childrenAges
        };
    }

    private static void AssertInvalidProperty(
        FluentValidation.Results.ValidationResult result,
        string propertyName)
    {
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == propertyName);
    }

    private sealed class FixedClock(DateOnly today) : ISystemClock
    {
        public DateOnly Today { get; } = today;

        public DateTimeOffset UtcNow { get; } = new(2026, 6, 19, 12, 0, 0, TimeSpan.Zero);
    }
}
