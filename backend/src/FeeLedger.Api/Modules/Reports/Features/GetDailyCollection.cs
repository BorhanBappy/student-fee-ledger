using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using FeeLedger.Api.Shared.Time;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Reports.Features;

public static class GetDailyCollection
{
    public static async Task<IResult> Handle(
        Guid branchId,
        string? date,
        IRepository<Branch> branches,
        IRepository<Payment> paymentRepository,
        IRepository<Reversal> reversalRepository,
        IRepository<Student> students,
        CancellationToken ct)
    {
        var day = DhakaTime.ParseDate(date)
            ?? throw AppException.BadRequest("Enter the date as YYYY-MM-DD, for example 2026-12-08.");

        var branchName = await branches.Query()
            .Where(b => b.Id == branchId)
            .Select(b => b.Name)
            .SingleOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Branch not found.");

        var (start, end) = DhakaTime.DayInUtc(day);

        // Every payment received that day counts, even one reversed later: its reversal counts on its own day.
        var payments = await (
                from payment in paymentRepository.Query()
                join student in students.Query() on payment.StudentId equals student.Id
                where payment.BranchId == branchId && payment.ReceivedAt >= start && payment.ReceivedAt < end
                orderby payment.ReceivedAt, payment.ReceiptNo
                select new CollectedPayment(
                    payment.Id, payment.ReceiptNo, student.Id, student.Name, payment.Amount, payment.ReceivedAt))
            .ToListAsync(ct);

        // A reversal belongs to the branch that received the payment, whoever reverses it.
        var reversals = await (
                from reversal in reversalRepository.Query()
                join payment in paymentRepository.Query() on reversal.PaymentId equals payment.Id
                join student in students.Query() on payment.StudentId equals student.Id
                where payment.BranchId == branchId && reversal.ReversedAt >= start && reversal.ReversedAt < end
                orderby reversal.ReversedAt
                select new CollectedReversal(
                    reversal.Id,
                    payment.Id,
                    payment.ReceiptNo,
                    student.Id,
                    student.Name,
                    payment.Amount,
                    reversal.Reason,
                    payment.ReceivedAt,
                    reversal.ReversedAt))
            .ToListAsync(ct);

        var collected = payments.Sum(p => p.Amount);
        var reversed = reversals.Sum(r => r.Amount);

        return Results.Ok(new CollectionResponse(
            branchId, branchName, day, collected, reversed, collected - reversed, payments, reversals));
    }
}
