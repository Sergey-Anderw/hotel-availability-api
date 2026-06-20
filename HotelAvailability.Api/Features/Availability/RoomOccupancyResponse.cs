namespace HotelAvailability.Api.Features.Availability;

public sealed record RoomOccupancyResponse(
    int MaxAdults,
    int MaxChildren,
    int MaxInfants,
    int MaxOccupancy);
