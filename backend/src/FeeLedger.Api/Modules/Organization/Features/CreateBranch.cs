using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Modules.Organization.Persistence;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FeeLedger.Api.Modules.Organization.Features;

public static class CreateBranch
{
    private const string SequenceLimitExceeded = "2200H";
    private const string DuplicateName = "এই নামে branch আগে থেকেই আছে।";

    public sealed record Request(string? Name);

    public static async Task<IResult> Handle(Request request, AppDbContext db, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw AppException.BadRequest("Branch-এর নাম দিন।");
        }

        if (name.Length > Branch.NameMaxLength)
        {
            throw AppException.BadRequest($"Branch-এর নাম {Branch.NameMaxLength} অক্ষরের বেশি হতে পারবে না।");
        }

        if (await db.Set<Branch>().AnyAsync(b => b.Name.ToLower() == name.ToLower(), ct))
        {
            throw AppException.Conflict(DuplicateName);
        }

        var branch = new Branch(name, await NextCode(db, ct));
        db.Add(branch);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Another request saved the same name after the check above.
            throw AppException.Conflict(DuplicateName);
        }

        return Results.Created($"/branches/{branch.Id}", new BranchResponse(branch.Id, branch.Name, branch.Code));
    }

    private static async Task<string> NextCode(AppDbContext db, CancellationToken ct)
    {
        try
        {
            var values = await db.Database
                .SqlQueryRaw<long>($"SELECT nextval('{BranchConfiguration.CodeSequence}') AS \"Value\"")
                .ToListAsync(ct);

            return values.Single().ToString("000");
        }
        catch (PostgresException e) when (e.SqlState == SequenceLimitExceeded)
        {
            throw AppException.Conflict("সর্বোচ্চ ৯৯৯টা branch তৈরি করা যায়।");
        }
    }
}
