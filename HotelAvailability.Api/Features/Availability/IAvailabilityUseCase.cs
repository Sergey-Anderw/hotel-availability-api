namespace HotelAvailability.Api.Features.Availability;

public interface IAvailabilityUseCase
{
    ValueTask<AvailabilityResponse?> ExecuteAsync(
        AvailabilityQuery query,
        CancellationToken cancellationToken);
}
