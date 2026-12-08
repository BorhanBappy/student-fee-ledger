using FeeLedger.Api.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Billing.Features;

internal static class StudentLock
{
    /// <summary>
    /// Locks the student's row until the current transaction ends, so payments and reversals of one
    /// student run one after another, even across several instances of the application.
    /// </summary>
    public static Task Acquire(AppDbContext db, Guid studentId, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync($"SELECT 1 FROM students WHERE id = {studentId} FOR UPDATE", ct);
}
