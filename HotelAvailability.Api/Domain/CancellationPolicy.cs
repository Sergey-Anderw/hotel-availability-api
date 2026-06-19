namespace HotelAvailability.Api.Domain;

public sealed record CancellationPolicy(
    CancellationPolicyType Type,
    DateTimeOffset? FreeCancellationUntil);

public enum CancellationPolicyType
{
    NonRefundable,
    FreeCancellationUntil
}
