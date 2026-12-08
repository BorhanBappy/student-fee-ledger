using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Organization.Features;

public static class ReceiptNumbers
{
    private const long LastSerial = 9_999_999;

    private sealed record Counter(string Code, long Serial);

    /// <summary>
    /// Returns the next receipt number of the branch: 3 digits of branch code and 7 digits of serial.
    /// Call it inside a transaction. The branch row stays locked until the transaction ends, and a
    /// rollback also takes the serial back, so no number is skipped or used twice.
    /// </summary>
    public static async Task<string> Next(AppDbContext db, Guid branchId, CancellationToken ct)
    {
        var rows = await db.Database
            .SqlQuery<Counter>($"""
                UPDATE branches SET last_receipt_serial = last_receipt_serial + 1, updated_at = now()
                WHERE id = {branchId}
                RETURNING code AS "Code", last_receipt_serial AS "Serial"
                """)
            .ToListAsync(ct);

        var counter = rows.Single();
        if (counter.Serial > LastSerial)
        {
            throw AppException.Conflict("This branch has used all its receipt numbers.");
        }

        return $"{counter.Code}{counter.Serial:0000000}";
    }
}
