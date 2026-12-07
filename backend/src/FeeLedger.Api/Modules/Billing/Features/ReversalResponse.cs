namespace FeeLedger.Api.Modules.Billing.Features;

public sealed record ReversalResponse(Guid Id, Guid PaymentId, string Reason, DateTimeOffset ReversedAt);
