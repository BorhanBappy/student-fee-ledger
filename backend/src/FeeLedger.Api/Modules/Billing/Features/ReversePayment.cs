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
        var reason = request.Reason?.Trim();
        if (string.IsNullOrEmpty(reason))
        {
            throw AppException.BadRequest("Enter the reason for the reversal.");
        }

        if (reason.Length > Reversal.ReasonMaxLength)
        {
            throw AppException.BadRequest($"The reason cannot be longer than {Reversal.ReasonMaxLength} characters.");
        }

        var payment = await payments.Query().SingleOrDefaultAsync(p => p.Id == paymentId, ct)
            ?? throw AppException.NotFound("Payment not found.");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await StudentLock.Acquire(db, payment.StudentId, ct);

        // Checked after the lock, so only one of two simultaneous requests gets past here.
        if (await reversals.ExistsAsync(r => r.PaymentId == paymentId, ct))
        {
            throw AppException.Conflict("This payment is already reversed.");
        }

        var reversal = new Reversal(paymentId, reason);
        reversals.Add(reversal);
        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Results.Created(
            $"/students/{payment.StudentId}",
            new ReversalResponse(reversal.Id, reversal.PaymentId, reversal.Reason, reversal.ReversedAt));
    }
}
