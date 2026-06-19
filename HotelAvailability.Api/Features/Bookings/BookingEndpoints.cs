using FluentValidation;

namespace HotelAvailability.Api.Features.Bookings;

public static class BookingEndpoints
{
    public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/bookings", CreateBookingAsync)
            .WithName("CreateBooking")
            .WithSummary("Create booking")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status501NotImplemented)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return app;
    }

    private static async Task<IResult> CreateBookingAsync(
        CreateBookingRequest request,
        IValidator<CreateBookingRequest> validator,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        return Results.Problem(
            title: "Booking creation is not implemented.",
            statusCode: StatusCodes.Status501NotImplemented);
    }
}
