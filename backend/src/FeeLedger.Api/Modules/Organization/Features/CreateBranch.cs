using System.Text.RegularExpressions;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Modules.Organization.Persistence;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FeeLedger.Api.Modules.Organization.Features;

public static partial class CreateBranch
{
    private const string SequenceLimitExceeded = "2200H";
    private const string DuplicateName = "A branch with this name already exists.";
    private const string DuplicateCode = "This branch code is already in use.";

    public sealed record Request(string? Name, string? Code);

    public static async Task<IResult> Handle(
        Request request,
        IRepository<Branch> branches,
        IUnitOfWork unitOfWork,
        AppDbContext db,
        CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw AppException.BadRequest("Enter the branch name.");
        }

        if (name.Length > Branch.NameMaxLength)
        {
            throw AppException.BadRequest($"The branch name cannot be longer than {Branch.NameMaxLength} characters.");
        }

        if (await branches.ExistsAsync(b => b.Name.ToLower() == name.ToLower(), ct))
        {
            throw AppException.Conflict(DuplicateName);
        }

        // The code is optional. Without one, the system assigns the next free code.
        var code = request.Code?.Trim();
        if (string.IsNullOrEmpty(code))
        {
            do
            {
                code = await NextCode(db, ct);
            }
            while (await branches.ExistsAsync(b => b.Code == code, ct));
        }
        else if (!CodePattern().IsMatch(code))
        {
            throw AppException.BadRequest("The branch code must be 3 digits, from 001 to 999.");
        }
        else if (await branches.ExistsAsync(b => b.Code == code, ct))
        {
            throw AppException.Conflict(DuplicateCode);
        }

        var branch = new Branch(name, code);
        branches.Add(branch);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } violation)
        {
            // Another request saved the same name or code after the checks above.
            throw AppException.Conflict(violation.ConstraintName == "IX_branches_code" ? DuplicateCode : DuplicateName);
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
            throw AppException.Conflict("No more than 999 branches can be created.");
        }
    }

    [GeneratedRegex("^(?!000)[0-9]{3}$")]
    private static partial Regex CodePattern();
}
