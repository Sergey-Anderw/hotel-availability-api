using HotelAvailability.Api.Common.Abstractions;

namespace HotelAvailability.Api.Infrastructure;

public sealed class SystemClock : ISystemClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
