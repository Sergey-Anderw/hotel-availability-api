using HotelAvailability.Api.Common.Abstractions;
using HotelAvailability.Api.Features.Bookings;

namespace HotelAvailability.Tests.Bookings;

public sealed class CreateBookingRequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 19);

    private readonly CreateBookingRequestValidator validator = new(new FixedClock(Today));

    [Fact]
    public void ValidBookingRequest_PassesValidation()
    {
        var request = CreateValidBookingRequest();

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void InvalidBookingRequest_FailsValidation()
    {
        var request = CreateValidBookingRequest() with
        {
            HotelId = string.Empty,
            RoomId = string.Empty,
            RatePlanId = string.Empty,
            Rooms = 0,
            ChildAges = [18],
            GuestContact = new GuestContactRequest(
                "John",
                "Doe",
                "bad-email",
                "600111222")
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "hotelId");
        Assert.Contains(result.Errors, error => error.PropertyName == "roomId");
        Assert.Contains(result.Errors, error => error.PropertyName == "ratePlanId");
        Assert.Contains(result.Errors, error => error.PropertyName == "guestContact.email");
        Assert.Contains(result.Errors, error => error.PropertyName == "guestContact.phoneNumber");
        Assert.Contains(result.Errors, error => error.PropertyName == "childAges");
    }

    private static CreateBookingRequest CreateValidBookingRequest()
    {
        return new CreateBookingRequest(
            "hotel-001",
            "deluxe-double",
            "deluxe-flex-breakfast",
            Today.AddDays(1),
            Today.AddDays(3),
            1,
            2,
            [7],
            new GuestContactRequest(
                "John",
                "Doe",
                "john.doe@example.com",
                "+34600111222"));
    }

    private sealed class FixedClock(DateOnly today) : ISystemClock
    {
        public DateOnly Today { get; } = today;

        public DateTimeOffset UtcNow { get; } = new(2026, 6, 19, 12, 0, 0, TimeSpan.Zero);
    }
}
