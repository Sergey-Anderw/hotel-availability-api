namespace HotelAvailability.Api.Features.Bookings;

public sealed record CreateBookingRequest(
    string HotelId,
    string RoomId,
    string RatePlanId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Rooms,
    int Adults,
    int[]? ChildAges,
    GuestContactRequest GuestContact);
