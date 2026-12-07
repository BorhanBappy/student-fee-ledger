using FeeLedger.Api.Modules.Billing.Features;

namespace FeeLedger.Api.Modules.Billing;

public static class BillingModule
{
    public static IEndpointRouteBuilder MapBilling(this IEndpointRouteBuilder app)
    {
        app.MapPost("/payments/{paymentId:guid}/reversal", ReversePayment.Handle).WithTags("Payments");

        return app;
    }
}
