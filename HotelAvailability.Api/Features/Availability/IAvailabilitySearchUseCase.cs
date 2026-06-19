using HotelAvailability.Api.Common.Results;

namespace HotelAvailability.Api.Features.Availability;

public interface IAvailabilitySearchUseCase
{
    ValueTask<Result<SearchAvailabilityResponse>> ExecuteAsync(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken);
}
