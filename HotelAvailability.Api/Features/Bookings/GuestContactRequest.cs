namespace HotelAvailability.Api.Features.Bookings;

public sealed record GuestContactRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber);
