using FeeLedger.Api.Modules.Billing.Domain;

namespace FeeLedger.Api.Modules.Billing.Features;

public static class PaymentQueries
{
    /// <summary>The payments that count as money received. The due is never stored; it is calculated from these.</summary>
    public static IQueryable<Payment> NotReversed(this IQueryable<Payment> payments, IQueryable<Reversal> reversals) =>
        payments.Where(p => !reversals.Any(r => r.PaymentId == p.Id));
}
