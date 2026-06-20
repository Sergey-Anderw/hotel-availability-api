namespace HotelAvailability.Api.Domain;

public abstract record CancellationPolicy(
    CancellationPolicyType Type,
    DateTimeOffset? FreeCancellationUntil);

public sealed record NonRefundableCancellationPolicy()
    : CancellationPolicy(CancellationPolicyType.NonRefundable, null);

public sealed record FreeCancellationPolicy : CancellationPolicy
{
    public FreeCancellationPolicy(DateTimeOffset deadline)
        : base(CancellationPolicyType.FreeCancellationUntil, deadline)
    {
        Deadline = deadline;
    }

    public DateTimeOffset Deadline { get; }
}

public enum CancellationPolicyType
{
    NonRefundable,
    FreeCancellationUntil
}
