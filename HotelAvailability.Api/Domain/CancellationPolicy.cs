namespace HotelAvailability.Api.Domain;

public abstract record CancellationPolicy(
    CancellationPolicyType Type,
    DateTimeOffset? FreeCancellationUntil);

public sealed record NonRefundableCancellationPolicy()
    : CancellationPolicy(CancellationPolicyType.NonRefundable, null);

public sealed record FreeCancellationPolicy : CancellationPolicy
{
    public FreeCancellationPolicy(DateTimeOffset freeCancellationUntil)
        : base(CancellationPolicyType.FreeCancellationUntil, freeCancellationUntil)
    {
    }
}

public enum CancellationPolicyType
{
    NonRefundable,
    FreeCancellationUntil
}
