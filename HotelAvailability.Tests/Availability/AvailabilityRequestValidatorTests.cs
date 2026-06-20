using HotelAvailability.Api.Common.Abstractions;
using HotelAvailability.Api.Features.Availability;

namespace HotelAvailability.Tests.Availability;

public sealed class AvailabilityRequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 19);

    private readonly AvailabilityRequestValidator validator = new(new FixedClock(Today));

    [Fact]
    public void InvalidAvailabilityRequest_FailsValidation()
    {
        var request = CreateValidAvailabilityRequest() with
        {
            CheckIn = Today.AddDays(-1),
            CheckOut = Today.AddDays(-2),
            Rooms = 0,
            Adults = 0,
            ChildAges = [18]
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "checkIn");
        Assert.Contains(result.Errors, error => error.PropertyName == "rooms");
        Assert.Contains(result.Errors, error => error.PropertyName == "adults");
        Assert.Contains(result.Errors, error => error.PropertyName == "childAges");
    }

    private static AvailabilityRequest CreateValidAvailabilityRequest()
    {
        return new AvailabilityRequest
        {
            HotelId = "hotel-001",
            CheckIn = Today.AddDays(1),
            CheckOut = Today.AddDays(3),
            Rooms = 1,
            Adults = 2,
            ChildAges = [7]
        };
    }

    private sealed class FixedClock(DateOnly today) : ISystemClock
    {
        public DateOnly Today { get; } = today;

        public DateTimeOffset UtcNow { get; } = new(2026, 6, 19, 12, 0, 0, TimeSpan.Zero);
    }
}
