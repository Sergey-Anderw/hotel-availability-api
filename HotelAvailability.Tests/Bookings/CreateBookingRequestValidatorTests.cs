using HotelAvailability.Api.Common.Abstractions;
using HotelAvailability.Api.Features.Bookings;

namespace HotelAvailability.Tests.Bookings;

public sealed class CreateBookingRequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 19);

    private readonly CreateBookingRequestValidator validator = new(new FixedClock(Today));

    [Fact]
    public void Validate_WhenRequiredIdsAreEmpty_ReturnsValidationErrors()
    {
        var request = CreateRequest(hotelId: string.Empty, roomId: string.Empty, ratePlanId: string.Empty);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "hotelId");
        AssertInvalidProperty(result, "roomId");
        AssertInvalidProperty(result, "ratePlanId");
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
    public void Validate_WhenRoomsOrAdultsAreInvalid_ReturnsValidationErrors()
    {
        var request = CreateRequest(rooms: 0, adults: 0);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "rooms");
        AssertInvalidProperty(result, "adults");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(18)]
    public void Validate_WhenChildAgeIsInvalid_ReturnsValidationError(int childAge)
    {
        var request = CreateRequest(childAges: [childAge]);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "childAges");
    }

    [Fact]
    public void Validate_WhenGuestContactIsMissing_ReturnsValidationError()
    {
        var request = new CreateBookingRequest(
            "hotel-001",
            "standard-double",
            "standard-flex-breakfast",
            Today.AddDays(1),
            Today.AddDays(3),
            1,
            2,
            null,
            null!);

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "guestContact");
    }

    [Fact]
    public void Validate_WhenGuestContactFieldsAreInvalid_ReturnsValidationErrors()
    {
        var request = CreateRequest(guestContact: new GuestContactRequest(
            string.Empty,
            string.Empty,
            "not-an-email",
            string.Empty));

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "guestContact.firstName");
        AssertInvalidProperty(result, "guestContact.lastName");
        AssertInvalidProperty(result, "guestContact.email");
        AssertInvalidProperty(result, "guestContact.phoneNumber");
    }

    [Fact]
    public void Validate_WhenPhoneNumberIsValid_PassesPhoneValidation()
    {
        var request = CreateRequest(guestContact: CreateGuestContact(phoneNumber: "+34600111222"));

        var result = validator.Validate(request);

        Assert.DoesNotContain(result.Errors, error => error.PropertyName == "guestContact.phoneNumber");
    }

    [Theory]
    [InlineData("")]
    [InlineData("600111222")]
    [InlineData("+34abc")]
    [InlineData("+012345678")]
    [InlineData("+123")]
    [InlineData("+1234567890123456")]
    public void Validate_WhenPhoneNumberIsInvalid_ReturnsValidationError(string phoneNumber)
    {
        var request = CreateRequest(guestContact: CreateGuestContact(phoneNumber: phoneNumber));

        var result = validator.Validate(request);

        AssertInvalidProperty(result, "guestContact.phoneNumber");
    }

    [Fact]
    public void Validate_WhenRequestIsValid_Passes()
    {
        var request = CreateRequest();

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    private static CreateBookingRequest CreateRequest(
        string hotelId = "hotel-001",
        string roomId = "standard-double",
        string ratePlanId = "standard-flex-breakfast",
        DateOnly? checkIn = null,
        DateOnly? checkOut = null,
        int rooms = 1,
        int adults = 2,
        int[]? childAges = null,
        GuestContactRequest? guestContact = null)
    {
        return new CreateBookingRequest(
            hotelId,
            roomId,
            ratePlanId,
            checkIn ?? Today.AddDays(1),
            checkOut ?? Today.AddDays(3),
            rooms,
            adults,
            childAges,
            guestContact ?? CreateGuestContact());
    }

    private static GuestContactRequest CreateGuestContact(
        string firstName = "Ada",
        string lastName = "Lovelace",
        string email = "ada@example.com",
        string phoneNumber = "+123456789")
    {
        return new GuestContactRequest(
            firstName,
            lastName,
            email,
            phoneNumber);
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
