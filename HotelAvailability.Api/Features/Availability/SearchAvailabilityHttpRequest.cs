namespace HotelAvailability.Api.Features.Availability;

public sealed record SearchAvailabilityHttpRequest
{
    public string HotelId { get; init; } = string.Empty;

    public DateOnly CheckIn { get; init; }

    public DateOnly CheckOut { get; init; }

    public int Rooms { get; init; }

    public int Adults { get; init; }

    public int[]? ChildrenAges { get; init; }
}
