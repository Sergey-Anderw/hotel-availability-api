using HotelAvailability.Api.Domain;

namespace HotelAvailability.Api.Infrastructure;

public sealed record CatalogHotel(
    string HotelId,
    string Name,
    IReadOnlyList<CatalogRoom> Rooms);

public sealed record CatalogRoom(
    string RoomId,
    string Name,
    int MaxAdults,
    int MaxChildren,
    int MaxInfants,
    int MaxOccupancy,
    IReadOnlyList<CatalogRatePlan> RatePlans);

public sealed record CatalogRatePlan(
    string RatePlanId,
    string Name,
    Money NightlyPrice,
    CancellationPolicy CancellationPolicy,
    MealPlan? MealPlan);
