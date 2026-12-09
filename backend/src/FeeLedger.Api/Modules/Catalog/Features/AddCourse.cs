using FeeLedger.Api.Modules.Catalog.Caching;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Catalog.Features;

public static class AddCourse
{
    public sealed record Request(string? Name, long? Fee);

    public static async Task<IResult> Handle(
        Guid programId,
        Request request,
        IRepository<TrainingProgram> programs,
        IRepository<Course> courses,
        IUnitOfWork unitOfWork,
        ProgramListCache cache,
        CancellationToken ct)
    {
        var name = CreateProgram.RequireName(request.Name, Course.NameMaxLength, "course");
        var fee = FeeRules.Require(request.Fee);

        if (!await programs.ExistsAsync(p => p.Id == programId, ct))
        {
            throw AppException.NotFound("Program not found.");
        }

        var existing = await courses.Query()
            .Where(c => c.ProgramId == programId)
            .Select(c => new { c.Name, c.SortOrder })
            .ToListAsync(ct);

        if (existing.Count >= TrainingProgram.MaxCourses)
        {
            throw AppException.BadRequest($"A program cannot have more than {TrainingProgram.MaxCourses} courses.");
        }

        if (existing.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw AppException.BadRequest("This program already has a course with that name.");
        }

        var sortOrder = existing.Count == 0 ? 0 : existing.Max(c => c.SortOrder) + 1;
        var course = new Course(programId, name, fee, sortOrder);
        courses.Add(course);
        await unitOfWork.SaveChangesAsync(ct);

        // Not cancellable: the data is already saved, so the cache must be invalidated.
        await cache.Invalidate();

        return Results.Created($"/courses/{course.Id}", new CourseResponse(course.Id, course.Name, course.Fee));
    }
}
