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

        var childAges = query.ChildAges;
        var children = childAges.Count;
        var infants = childAges.Count(age => age <= 2);
        var occupancyChildren = childAges.Count(age => age >= 3);
        var totalGuests = query.Adults + children;
        var occupancyGuests = query.Adults + occupancyChildren;
        var requestedRooms = query.Rooms;
        var requiredAdultsPerRoom = (int)Math.Ceiling((double)query.Adults / requestedRooms);
        var requiredChildrenPerRoom = (int)Math.Ceiling((double)occupancyChildren / requestedRooms);
        var requiredInfantsPerRoom = (int)Math.Ceiling((double)infants / requestedRooms);
        var requiredOccupancyPerRoom = (int)Math.Ceiling((double)occupancyGuests / requestedRooms);
        var nights = query.CheckOut.DayNumber - query.CheckIn.DayNumber;

        var availableRooms = hotel.Rooms
            .Where(room =>
                room.MaxAdults >= requiredAdultsPerRoom &&
                room.MaxChildren >= requiredChildrenPerRoom &&
                room.MaxInfants >= requiredInfantsPerRoom &&
                room.MaxOccupancy >= requiredOccupancyPerRoom)
            .Select(room => MapRoom(room, nights, query.Rooms))
            .ToArray();

        return new SearchAvailabilityResponse(
            hotel.HotelId,
            query.CheckIn,
            query.CheckOut,
            query.Rooms,
            new GuestCompositionResponse(
                query.Adults,
                children,
                infants,
                childAges,
                totalGuests,
                occupancyGuests),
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
            new RoomOccupancyResponse(
                room.MaxAdults,
                room.MaxChildren,
                room.MaxInfants,
                room.MaxOccupancy),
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
