using FluentValidation;
using HotelAvailability.Api.Common.Abstractions;

namespace HotelAvailability.Api.Features.Bookings;

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator(ISystemClock systemClock)
    {
        RuleFor(request => request.HotelId)
            .NotEmpty()
            .WithMessage("HotelId is required.")
            .OverridePropertyName("hotelId");

        RuleFor(request => request.RoomId)
            .NotEmpty()
            .WithMessage("RoomId is required.")
            .OverridePropertyName("roomId");

        RuleFor(request => request.RatePlanId)
            .NotEmpty()
            .WithMessage("RatePlanId is required.")
            .OverridePropertyName("ratePlanId");

        RuleFor(request => request.CheckIn)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(systemClock.Today)
            .WithMessage("CheckIn must be today or later.")
            .LessThanOrEqualTo(systemClock.Today.AddYears(1))
            .WithMessage("CheckIn cannot be more than one year ahead.")
            .OverridePropertyName("checkIn");

        RuleFor(request => request.CheckOut)
            .Cascade(CascadeMode.Stop)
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

        RuleFor(request => request.ChildAges)
            .Must(ages => ages is null || ages.All(age => age is >= 0 and <= 17))
            .WithMessage("Each child age must be between 0 and 17.")
            .OverridePropertyName("childAges");

        RuleFor(request => request.GuestContact)
            .NotNull()
            .WithMessage("Guest contact is required.")
            .OverridePropertyName("guestContact");

        When(request => request.GuestContact is not null, () =>
        {
            RuleFor(request => request.GuestContact.FirstName)
                .NotEmpty()
                .WithMessage("Guest first name is required.")
                .OverridePropertyName("guestContact.firstName");

            RuleFor(request => request.GuestContact.LastName)
                .NotEmpty()
                .WithMessage("Guest last name is required.")
                .OverridePropertyName("guestContact.lastName");

            RuleFor(request => request.GuestContact.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Guest email is required.")
                .EmailAddress()
                .WithMessage("Guest email must be valid.")
                .OverridePropertyName("guestContact.email");

            RuleFor(request => request.GuestContact.PhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("PhoneNumber is required.")
                .Matches(@"^\+[1-9]\d{7,14}$")
                .WithMessage("PhoneNumber must be in international format, for example +34600111222.")
                .OverridePropertyName("guestContact.phoneNumber");
        });
    }
}
