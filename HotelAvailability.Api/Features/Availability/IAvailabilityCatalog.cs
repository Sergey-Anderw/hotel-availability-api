using HotelAvailability.Api.Infrastructure;

namespace HotelAvailability.Api.Features.Availability;

public interface IAvailabilityCatalog
{
    ValueTask<CatalogHotel?> GetHotelAsync(string hotelId, CancellationToken cancellationToken);
}
