namespace HotelAvailability.Api.Common.Abstractions;

public interface ISystemClock
{
    DateOnly Today { get; }

    DateTimeOffset UtcNow { get; }
}
