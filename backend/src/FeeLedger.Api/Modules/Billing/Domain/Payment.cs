using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Billing.Domain;

public sealed class Payment : Entity, IAppendOnly
{
    public const int IdempotencyKeyMaxLength = 100;

    private Payment()
    {
    }

    public Payment(Guid studentId, Guid branchId, long amount, string receiptNo, DateTimeOffset receivedAt, string? idempotencyKey)
    {
        StudentId = studentId;
        BranchId = branchId;
        Amount = amount;
        ReceiptNo = receiptNo;
        ReceivedAt = receivedAt;
        IdempotencyKey = idempotencyKey;
    }

    public Guid StudentId { get; private set; }

    /// <summary>The branch that received the money. It may differ from the admission branch.</summary>
    public Guid BranchId { get; private set; }

    public long Amount { get; private set; }

    /// <summary>Ten digits: the branch code followed by a serial number.</summary>
    public string ReceiptNo { get; private set; } = "";

    public DateTimeOffset ReceivedAt { get; private set; }

    public string? IdempotencyKey { get; private set; }
}
