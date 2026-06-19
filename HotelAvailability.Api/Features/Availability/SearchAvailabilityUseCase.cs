using HotelAvailability.Api.Common.Abstractions;
using HotelAvailability.Api.Common.Results;
using HotelAvailability.Api.Domain;
using HotelAvailability.Api.Infrastructure;

namespace HotelAvailability.Api.Features.Availability;

public sealed class SearchAvailabilityUseCase(
    IAvailabilityCatalog availabilityCatalog,
    ISystemClock systemClock) : IAvailabilitySearchUseCase
{
    public async ValueTask<Result<SearchAvailabilityResponse>> ExecuteAsync(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken)
    {
        var errors = Validate(query);
        if (errors.Count > 0)
        {
            return Result<SearchAvailabilityResponse>.Failure(errors);
        }

        var hotel = await availabilityCatalog.GetHotelAsync(query.HotelId, cancellationToken);
        if (hotel is null)
        {
            return Result<SearchAvailabilityResponse>.Failure(new Error(
                ErrorType.NotFound,
                "hotel.not_found",
                "Hotel was not found."));
        }

        var totalGuests = query.Adults + query.ChildrenAges.Count;
        var requiredOccupancyPerRoom = (int)Math.Ceiling((double)totalGuests / query.Rooms);
        var nights = query.CheckOut.DayNumber - query.CheckIn.DayNumber;

        var availableRooms = hotel.Rooms
            .Where(room => room.MaxOccupancy >= requiredOccupancyPerRoom)
            .Select(room => MapRoom(room, nights, query.Rooms))
            .ToArray();

        var response = new SearchAvailabilityResponse(
            hotel.HotelId,
            query.CheckIn,
            query.CheckOut,
            query.Rooms,
            new GuestCompositionResponse(
                query.Adults,
                query.ChildrenAges,
                totalGuests),
            availableRooms);

        return Result<SearchAvailabilityResponse>.Success(response);
    }

    private List<Error> Validate(SearchAvailabilityQuery query)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(query.HotelId))
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "hotel_id.required",
                "HotelId is required.",
                "hotelId"));
        }

        if (query.CheckIn < systemClock.Today)
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "check_in.before_today",
                "CheckIn must be today or later.",
                "checkIn"));
        }
        else if (query.CheckIn > systemClock.Today.AddYears(1))
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "check_in.too_far_ahead",
                "CheckIn cannot be more than one year ahead.",
                "checkIn"));
        }

        if (query.CheckOut <= query.CheckIn)
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "check_out.not_after_check_in",
                "CheckOut must be after CheckIn.",
                "checkOut"));
        }
        else if (query.CheckOut > query.CheckIn.AddMonths(1))
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "check_out.stay_too_long",
                "CheckOut must not be later than one month after CheckIn.",
                "checkOut"));
        }

        if (query.Rooms <= 0)
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "rooms.invalid",
                "Rooms must be greater than zero.",
                "rooms"));
        }

        if (query.Adults <= 0)
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "adults.invalid",
                "Adults must be greater than zero.",
                "adults"));
        }

        if (query.ChildrenAges.Any(age => age is < 0 or > 17))
        {
            errors.Add(new Error(
                ErrorType.Validation,
                "children_ages.invalid",
                "Each child age must be between 0 and 17.",
                "childrenAges"));
        }

        return errors;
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
