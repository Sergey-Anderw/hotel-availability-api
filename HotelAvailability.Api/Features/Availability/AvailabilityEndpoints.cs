using FluentValidation;

namespace HotelAvailability.Api.Features.Availability;

public static class AvailabilityEndpoints
{
    public static IEndpointRouteBuilder MapAvailabilityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/hotels");

        group.MapGet("/{hotelId}/availability", SearchAvailabilityAsync)
            .WithName("SearchHotelAvailability")
            .WithSummary("Search available hotel rooms")
            .Produces<SearchAvailabilityResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return app;
    }

    private static async Task<IResult> SearchAvailabilityAsync(
        [AsParameters] SearchAvailabilityHttpRequest request,
        IAvailabilitySearchUseCase useCase,
        IValidator<SearchAvailabilityHttpRequest> validator,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var query = new SearchAvailabilityQuery(
            request.HotelId,
            request.CheckIn,
            request.CheckOut,
            request.Rooms,
            request.Adults,
            request.ChildrenAges ?? []);

        var response = await useCase.ExecuteAsync(query, cancellationToken);
        if (response is null)
        {
            return Results.Problem(
                title: "Hotel was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Results.Ok(response);
    }
}
