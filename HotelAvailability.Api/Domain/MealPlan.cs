namespace HotelAvailability.Api.Domain;

public sealed record MealPlan(
    MealPlanType Type,
    string Description);

public enum MealPlanType
{
    BedAndBreakfast,
    HalfBoard,
    FullBoard,
    AllInclusive
}
