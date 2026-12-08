namespace FeeLedger.Api.Modules.Billing.Features;

public sealed record PaymentResponse(
    Guid Id,
    Guid StudentId,
    Guid BranchId,
    string BranchName,
    long Amount,
    string ReceiptNo,
    DateTimeOffset ReceivedAt,
    ReversalResponse? Reversal);
