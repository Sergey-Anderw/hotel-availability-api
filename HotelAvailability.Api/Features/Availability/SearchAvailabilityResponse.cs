using HotelAvailability.Api.Domain;

namespace HotelAvailability.Api.Features.Availability;

public sealed record SearchAvailabilityResponse(
    string HotelId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Rooms,
    GuestCompositionResponse Guests,
    IReadOnlyList<AvailableRoomResponse> AvailableRooms);

public sealed record AvailableRoomResponse(
    string RoomId,
    string Name,
    int MaxOccupancy,
    IReadOnlyList<RatePlanResponse> RatePlans);

public sealed record GuestCompositionResponse(
    int Adults,
    IReadOnlyList<int> ChildrenAges,
    int TotalGuests);

public sealed record RatePlanResponse(
    string RatePlanId,
    string Name,
    Money TotalPrice,
    CancellationPolicyResponse CancellationPolicy,
    MealPlan? MealPlan);

public sealed record CancellationPolicyResponse(
    string Type,
    DateTimeOffset? FreeCancellationUntil);
