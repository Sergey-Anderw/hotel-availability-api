namespace HotelAvailability.Api.Features.Availability;

public interface IAvailabilitySearchUseCase
{
    ValueTask<SearchAvailabilityResponse?> ExecuteAsync(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken);
}
