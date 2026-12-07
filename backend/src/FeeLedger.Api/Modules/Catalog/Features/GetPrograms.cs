using FeeLedger.Api.Modules.Catalog.Caching;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Catalog.Features;

public static class GetPrograms
{
    public static async Task<IResult> Handle(AppDbContext db, ProgramListCache cache, CancellationToken ct)
    {
        var programs = await cache.GetOrLoad(async () => await db.Set<TrainingProgram>()
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new ProgramResponse(
                p.Id,
                p.Name,
                p.Courses.OrderBy(c => c.Id).Select(c => new CourseResponse(c.Id, c.Name, c.Fee)).ToList()))
            .ToListAsync(ct));

        return Results.Ok(programs);
    }
}
