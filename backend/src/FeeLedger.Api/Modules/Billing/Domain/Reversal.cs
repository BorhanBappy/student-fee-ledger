using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Billing.Domain;

/// <summary>Cancels one payment. The payment itself stays as it was.</summary>
public sealed class Reversal : Entity, IAppendOnly
{
    public const int ReasonMaxLength = 500;

    private Reversal()
    {
    }

    public Reversal(Guid paymentId, string reason)
    {
        PaymentId = paymentId;
        Reason = reason;
        ReversedAt = DateTimeOffset.UtcNow;
    }

    public Guid PaymentId { get; private set; }

    public string Reason { get; private set; } = "";

    public DateTimeOffset ReversedAt { get; private set; }
}
