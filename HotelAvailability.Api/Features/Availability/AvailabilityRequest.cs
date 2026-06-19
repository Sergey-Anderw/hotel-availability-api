namespace HotelAvailability.Api.Features.Availability;

public sealed record AvailabilityRequest(
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Rooms,
    int Adults,
    int[]? ChildrenAges);
