using System.Collections.ObjectModel;
using HotelAvailability.Api.Domain;
using HotelAvailability.Api.Features.Availability;

namespace HotelAvailability.Api.Infrastructure;

public sealed class InMemoryAvailabilityCatalog : IAvailabilityCatalog
{
    private const string Currency = "EUR";

    private static readonly IReadOnlyDictionary<string, CatalogHotel> Hotels =
        new ReadOnlyDictionary<string, CatalogHotel>(
            new Dictionary<string, CatalogHotel>(StringComparer.OrdinalIgnoreCase)
            {
                ["hotel-001"] = new CatalogHotel(
                    HotelId: "hotel-001",
                    Name: "Central City Hotel",
                    Rooms:
                    [
                        new CatalogRoom(
                            RoomId: "standard-double",
                            Name: "Standard Double Room",
                            MaxAdults: 2,
                            MaxChildren: 0,
                            MaxInfants: 1,
                            MaxOccupancy: 2,
                            RatePlans:
                            [
                                new CatalogRatePlan(
                                    RatePlanId: "standard-flex-breakfast",
                                    Name: "Flexible Rate with Breakfast",
                                    NightlyPrice: new Money(120.00m, Currency),
                                    CancellationPolicy: new FreeCancellationPolicy(
                                        new DateTimeOffset(2026, 12, 31, 18, 0, 0, TimeSpan.Zero)),
                                    MealPlan: new MealPlan(
                                        MealPlanType.BedAndBreakfast,
                                        "Breakfast included")),

                                new CatalogRatePlan(
                                    RatePlanId: "standard-non-refundable",
                                    Name: "Non-refundable Room Only",
                                    NightlyPrice: new Money(95.00m, Currency),
                                    CancellationPolicy: new NonRefundableCancellationPolicy(),
                                    MealPlan: null)
                            ]),

                        new CatalogRoom(
                            RoomId: "deluxe-double",
                            Name: "Deluxe Double Room",
                            MaxAdults: 2,
                            MaxChildren: 1,
                            MaxInfants: 1,
                            MaxOccupancy: 3,
                            RatePlans:
                            [
                                new CatalogRatePlan(
                                    RatePlanId: "deluxe-flex-breakfast",
                                    Name: "Flexible Rate with Breakfast",
                                    NightlyPrice: new Money(150.00m, Currency),
                                    CancellationPolicy: new FreeCancellationPolicy(
                                        new DateTimeOffset(2026, 12, 31, 18, 0, 0, TimeSpan.Zero)),
                                    MealPlan: new MealPlan(
                                        MealPlanType.BedAndBreakfast,
                                        "Breakfast included")),

                                new CatalogRatePlan(
                                    RatePlanId: "deluxe-non-refundable",
                                    Name: "Non-refundable Deluxe Rate",
                                    NightlyPrice: new Money(130.00m, Currency),
                                    CancellationPolicy: new NonRefundableCancellationPolicy(),
                                    MealPlan: null)
                            ]),

                        new CatalogRoom(
                            RoomId: "family-room",
                            Name: "Family Room",
                            MaxAdults: 2,
                            MaxChildren: 2,
                            MaxInfants: 1,
                            MaxOccupancy: 4,
                            RatePlans:
                            [
                                new CatalogRatePlan(
                                    RatePlanId: "family-flex-half-board",
                                    Name: "Flexible Half Board",
                                    NightlyPrice: new Money(180.00m, Currency),
                                    CancellationPolicy: new FreeCancellationPolicy(
                                        new DateTimeOffset(2026, 12, 31, 18, 0, 0, TimeSpan.Zero)),
                                    MealPlan: new MealPlan(
                                        MealPlanType.HalfBoard,
                                        "Breakfast and dinner included")),

                                new CatalogRatePlan(
                                    RatePlanId: "family-non-refundable",
                                    Name: "Non-refundable Family Rate",
                                    NightlyPrice: new Money(150.00m, Currency),
                                    CancellationPolicy: new NonRefundableCancellationPolicy(),
                                    MealPlan: null)
                            ])
                    ])
            });

    public ValueTask<CatalogHotel?> GetHotelAsync(
        string hotelId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hotelId);

        cancellationToken.ThrowIfCancellationRequested();

        Hotels.TryGetValue(hotelId, out var hotel);

        return ValueTask.FromResult(hotel);
    }
}
