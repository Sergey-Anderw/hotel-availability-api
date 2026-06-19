namespace HotelAvailability.Api.Features.Availability;

public sealed record AvailabilityQuery(
    string HotelId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Rooms,
    int Adults,
    IReadOnlyList<int> ChildrenAges);
