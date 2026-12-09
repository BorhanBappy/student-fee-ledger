using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using FeeLedger.Api.Shared.Time;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Reports.Features;

public static class GetCollectionSummary
{
    /// <summary>Keeps one request from reading the whole history of the system.</summary>
    public const int MaxDays = 1096;

    /// <summary>Up to this many days the summary is listed by day, beyond it by month.</summary>
    public const int MaxDaysListedByDay = 31;

    private sealed record Movement(Guid BranchId, DateOnly Day, long Collected, long Reversed);

    public static async Task<IResult> Handle(
        string? from,
        string? to,
        Guid? branchId,
        string? by,
        IRepository<Branch> branchRepository,
        IRepository<Payment> paymentRepository,
        IRepository<Reversal> reversalRepository,
        CancellationToken ct)
    {
        var first = DhakaTime.ParseDate(from)
            ?? throw AppException.BadRequest("Enter the start date as YYYY-MM-DD, for example 2026-12-01.");
        var last = DhakaTime.ParseDate(to)
            ?? throw AppException.BadRequest("Enter the end date as YYYY-MM-DD, for example 2026-12-31.");

        if (last < first)
        {
            throw AppException.BadRequest("The end date cannot be before the start date.");
        }

        if (last.DayNumber - first.DayNumber + 1 > MaxDays)
        {
            throw AppException.BadRequest("Choose a period of at most 3 years.");
        }

        if (by is not (null or "day" or "month" or "year"))
        {
            throw AppException.BadRequest("Group by day, month or year.");
        }

        var branches = await branchRepository.Query()
            .Where(b => branchId == null || b.Id == branchId)
            .OrderBy(b => b.Name)
            .Select(b => new { b.Id, b.Name, b.Code })
            .ToListAsync(ct);

        if (branchId is not null && branches.Count == 0)
        {
            throw AppException.NotFound("Branch not found.");
        }

        var (start, end) = DhakaTime.RangeInUtc(first, last);

        var payments = await paymentRepository.Query()
            .Where(p => (branchId == null || p.BranchId == branchId) && p.ReceivedAt >= start && p.ReceivedAt < end)
            .Select(p => new { p.BranchId, p.ReceivedAt, p.Amount })
            .ToListAsync(ct);

        // A reversal belongs to the branch that received the payment, whoever reverses it.
        var reversals = await (
                from reversal in reversalRepository.Query()
                join payment in paymentRepository.Query() on reversal.PaymentId equals payment.Id
                where (branchId == null || payment.BranchId == branchId)
                    && reversal.ReversedAt >= start && reversal.ReversedAt < end
                select new { payment.BranchId, reversal.ReversedAt, payment.Amount })
            .ToListAsync(ct);

        var movements = payments
            .Select(p => new Movement(p.BranchId, DhakaTime.DayOf(p.ReceivedAt), p.Amount, 0))
            .Concat(reversals.Select(r => new Movement(r.BranchId, DhakaTime.DayOf(r.ReversedAt), 0, r.Amount)))
            .ToList();

        var byBranch = branches
            .Select(b =>
            {
                var rows = movements.Where(m => m.BranchId == b.Id).ToList();
                var collected = rows.Sum(m => m.Collected);
                var reversed = rows.Sum(m => m.Reversed);
                return new BranchCollection(b.Id, b.Name, b.Code, collected, reversed, collected - reversed);
            })
            .ToList();

        var totalCollected = movements.Sum(m => m.Collected);
        var totalReversed = movements.Sum(m => m.Reversed);
        // Without a choice, a short range is listed by day and a long one by month.
        var unit = by ?? (last.DayNumber - first.DayNumber + 1 <= MaxDaysListedByDay ? "day" : "month");

        return Results.Ok(new CollectionSummaryResponse(
            first,
            last,
            branchId,
            totalCollected,
            totalReversed,
            totalCollected - totalReversed,
            unit,
            byBranch,
            Periods(movements, first, last, unit)));
    }

    /// <summary>Every day, month or year of the range, in order, also those with no money, so the list has no gaps.</summary>
    private static List<PeriodCollection> Periods(List<Movement> movements, DateOnly first, DateOnly last, string unit)
    {
        var format = unit switch { "day" => "yyyy-MM-dd", "month" => "yyyy-MM", _ => "yyyy" };

        var money = movements
            .GroupBy(m => m.Day.ToString(format))
            .ToDictionary(g => g.Key, g => (Collected: g.Sum(m => m.Collected), Reversed: g.Sum(m => m.Reversed)));

        var periods = new List<PeriodCollection>();
        var cursor = unit switch
        {
            "day" => first,
            "month" => new DateOnly(first.Year, first.Month, 1),
            _ => new DateOnly(first.Year, 1, 1)
        };

        while (cursor <= last)
        {
            var key = cursor.ToString(format);
            var (collected, reversed) = money.GetValueOrDefault(key);
            periods.Add(new PeriodCollection(key, collected, reversed, collected - reversed));
            cursor = unit switch
            {
                "day" => cursor.AddDays(1),
                "month" => cursor.AddMonths(1),
                _ => cursor.AddYears(1)
            };
        }

        return periods;
    }
}
