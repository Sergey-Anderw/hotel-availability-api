using HotelAvailability.Api.Domain;
using HotelAvailability.Api.Infrastructure;

namespace HotelAvailability.Api.Features.Availability;

public sealed class SearchAvailabilityUseCase(
    IAvailabilityCatalog availabilityCatalog) : IAvailabilitySearchUseCase
{
    public async ValueTask<SearchAvailabilityResponse?> ExecuteAsync(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken)
    {
        var hotel = await availabilityCatalog.GetHotelAsync(query.HotelId, cancellationToken);
        if (hotel is null)
        {
            return null;
        }

        var totalGuests = query.Adults + query.ChildrenAges.Count;
        var requiredOccupancyPerRoom = (int)Math.Ceiling((double)totalGuests / query.Rooms);
        var nights = query.CheckOut.DayNumber - query.CheckIn.DayNumber;

        var availableRooms = hotel.Rooms
            .Where(room => room.MaxOccupancy >= requiredOccupancyPerRoom)
            .Select(room => MapRoom(room, nights, query.Rooms))
            .ToArray();

        return new SearchAvailabilityResponse(
            hotel.HotelId,
            query.CheckIn,
            query.CheckOut,
            query.Rooms,
            new GuestCompositionResponse(
                query.Adults,
                query.ChildrenAges,
                totalGuests),
            availableRooms);
    }

    private static AvailableRoomResponse MapRoom(CatalogRoom room, int nights, int rooms)
    {
        var ratePlans = room.RatePlans
            .Select(ratePlan => MapRatePlan(ratePlan, nights, rooms))
            .ToArray();

        return new AvailableRoomResponse(
            room.RoomId,
            room.Name,
            room.MaxOccupancy,
            ratePlans);
    }

    private static RatePlanResponse MapRatePlan(CatalogRatePlan ratePlan, int nights, int rooms)
    {
        var totalPrice = new Money(
            ratePlan.NightlyPrice.Amount * nights * rooms,
            ratePlan.NightlyPrice.Currency);

        return new RatePlanResponse(
            ratePlan.RatePlanId,
            ratePlan.Name,
            totalPrice,
            MapCancellationPolicy(ratePlan.CancellationPolicy),
            ratePlan.MealPlan);
    }

    private static CancellationPolicyResponse MapCancellationPolicy(CancellationPolicy cancellationPolicy)
    {
        return cancellationPolicy switch
        {
            NonRefundableCancellationPolicy => new CancellationPolicyResponse(
                "non_refundable",
                null),
            FreeCancellationPolicy freeCancellation => new CancellationPolicyResponse(
                "free_cancellation_until",
                freeCancellation.Deadline),
            _ => throw new InvalidOperationException("Unknown cancellation policy type.")
        };
    }
}
