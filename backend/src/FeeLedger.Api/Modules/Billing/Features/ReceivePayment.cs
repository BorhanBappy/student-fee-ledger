using System.Globalization;
using System.Text.RegularExpressions;
using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Modules.Organization.Features;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FeeLedger.Api.Modules.Billing.Features;

public static partial class ReceivePayment
{
    private const long MaxAmount = 1_000_000_000;
    private const string KeyReused = "This Idempotency-Key was already used for a different payment.";

    public sealed record Request(Guid? BranchId, decimal? Amount, string? ReceivedAt);

    public static async Task<IResult> Handle(
        Guid studentId,
        Request request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        IRepository<Student> students,
        IRepository<Branch> branches,
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
        IUnitOfWork unitOfWork,
        AppDbContext db,
        CancellationToken ct)
    {
        var branchId = request.BranchId ?? throw AppException.BadRequest("Select a branch.");
        var amount = RequireAmount(request.Amount);
        var receivedAt = ParseReceivedAt(request.ReceivedAt);
        var key = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();

        if (key?.Length > Payment.IdempotencyKeyMaxLength)
        {
            throw AppException.BadRequest(
                $"The Idempotency-Key cannot be longer than {Payment.IdempotencyKeyMaxLength} characters.");
        }

        var totalPayable = await students.Query()
            .Where(s => s.Id == studentId)
            .Select(s => (long?)s.TotalPayable)
            .SingleOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Student not found.");

        var branchName = await branches.Query()
            .Where(b => b.Id == branchId)
            .Select(b => b.Name)
            .SingleOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Branch not found.");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // Lock order is always student first, then branch, so two payments cannot deadlock.
        await StudentLock.Acquire(db, studentId, ct);

        // A retry of a payment that was already saved gets that payment back. This comes before the
        // due check, because the first attempt may have cleared the due.
        if (key is not null)
        {
            var existing = await payments.Query().SingleOrDefaultAsync(p => p.IdempotencyKey == key, ct);
            if (existing is not null)
            {
                if (existing.StudentId != studentId
                    || existing.BranchId != branchId
                    || existing.Amount != amount
                    || (receivedAt is not null && existing.ReceivedAt != receivedAt))
                {
                    throw AppException.Conflict(KeyReused);
                }

                return Created(existing, branchName);
            }
        }

        var paid = await payments.Query()
            .Where(p => p.StudentId == studentId)
            .NotReversed(reversals.Query())
            .SumAsync(p => p.Amount, ct);

        var due = totalPayable - paid;
        if (amount > due)
        {
            throw AppException.Unprocessable($"The amount is more than the due of {due} taka.");
        }

        var receiptNo = await ReceiptNumbers.Next(db, branchId, ct);
        var payment = new Payment(studentId, branchId, amount, receiptNo, receivedAt ?? Now(), key);
        payments.Add(payment);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_payments_idempotency_key"
        })
        {
            // The same key was just used for another student, whose lock does not block this request.
            throw AppException.Conflict(KeyReused);
        }

        await transaction.CommitAsync(ct);

        return Created(payment, branchName);
    }

    private static IResult Created(Payment p, string branchName) => Results.Created(
        $"/students/{p.StudentId}",
        new PaymentResponse(p.Id, p.StudentId, p.BranchId, branchName, p.Amount, p.ReceiptNo, p.ReceivedAt, null));

    private static long RequireAmount(decimal? value)
    {
        if (value is not { } amount || amount <= 0 || amount > MaxAmount || decimal.Truncate(amount) != amount)
        {
            throw AppException.BadRequest($"Enter an amount in whole taka, from 1 to {MaxAmount}.");
        }

        return (long)amount;
    }

    /// <summary>Returns null when no time was sent, which means now.</summary>
    private static DateTimeOffset? ParseReceivedAt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        // Without an offset the day would depend on the time zone of the server.
        if (!OffsetSuffix().IsMatch(value)
            || !DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            throw AppException.BadRequest("Enter the received time with its offset, for example 2026-12-08T15:30:00+06:00.");
        }

        var receivedAt = ToDatabasePrecision(parsed.ToUniversalTime());
        if (receivedAt > DateTimeOffset.UtcNow)
        {
            throw AppException.BadRequest("The received time cannot be in the future.");
        }

        return receivedAt;
    }

    private static DateTimeOffset Now() => ToDatabasePrecision(DateTimeOffset.UtcNow);

    // PostgreSQL keeps microseconds. Cut the rest, so a retry compares equal to the saved value.
    private static DateTimeOffset ToDatabasePrecision(DateTimeOffset value) =>
        value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMicrosecond));

    [GeneratedRegex(@"(Z|[+-]\d{2}:\d{2})$")]
    private static partial Regex OffsetSuffix();
}
