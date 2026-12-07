using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Billing.Features;

public static class ReversePayment
{
    public sealed record Request(string? Reason);

    public static async Task<IResult> Handle(
        Guid paymentId,
        Request request,
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
        IUnitOfWork unitOfWork,
        AppDbContext db,
        CancellationToken ct)
    {
        // TODO 1: Trim the reason. Empty or longer than Reversal.ReasonMaxLength: 400.

        // TODO 2: Load the payment. Not found: 404.

        // TODO 3: Begin a transaction and lock the student's row.

        // TODO 4: Already reversed: 409.

        // TODO 5: Add the reversal, save, commit.

        // TODO 6: Return 201 with a ReversalResponse.

        throw new NotImplementedException();
    }
}
