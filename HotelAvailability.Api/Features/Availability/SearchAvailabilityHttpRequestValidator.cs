using FluentValidation;
using HotelAvailability.Api.Common.Abstractions;

namespace HotelAvailability.Api.Features.Availability;

public class SearchAvailabilityHttpRequestValidator : AbstractValidator<SearchAvailabilityHttpRequest>
{
    public SearchAvailabilityHttpRequestValidator(ISystemClock systemClock)
    {
        RuleFor(request => request.HotelId)
            .NotEmpty()
            .WithMessage("HotelId is required.")
            .OverridePropertyName("hotelId");

        RuleFor(request => request.CheckIn)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("CheckIn is required.")
            .GreaterThanOrEqualTo(systemClock.Today)
            .WithMessage("CheckIn must be today or later.")
            .LessThanOrEqualTo(systemClock.Today.AddYears(1))
            .WithMessage("CheckIn cannot be more than one year ahead.")
            .OverridePropertyName("checkIn");

        RuleFor(request => request.CheckOut)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("CheckOut is required.")
            .GreaterThan(request => request.CheckIn)
            .WithMessage("CheckOut must be after CheckIn.")
            .Must((request, checkOut) => checkOut <= request.CheckIn.AddMonths(1))
            .WithMessage("CheckOut must not be later than one month after CheckIn.")
            .OverridePropertyName("checkOut");

        RuleFor(request => request.Rooms)
            .GreaterThan(0)
            .WithMessage("Rooms must be greater than zero.")
            .OverridePropertyName("rooms");

        RuleFor(request => request.Adults)
            .GreaterThan(0)
            .WithMessage("Adults must be greater than zero.")
            .OverridePropertyName("adults");

        RuleFor(request => request.ChildrenAges)
            .Must(ages => ages is null || ages.All(age => age is >= 0 and <= 17))
            .WithMessage("Each child age must be between 0 and 17.")
            .OverridePropertyName("childrenAges");
    }
}
