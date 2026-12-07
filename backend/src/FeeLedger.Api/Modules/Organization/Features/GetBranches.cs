using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Organization.Features;

public static class GetBranches
{
    public static async Task<IResult> Handle(IRepository<Branch> repository, CancellationToken ct)
    {
        var branches = await repository.Query()
            .OrderBy(b => b.Name)
            .Select(b => new BranchResponse(b.Id, b.Name, b.Code))
            .ToListAsync(ct);

        return Results.Ok(branches);
    }
}
