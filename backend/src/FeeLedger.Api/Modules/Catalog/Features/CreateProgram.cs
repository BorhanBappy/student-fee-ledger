using FeeLedger.Api.Modules.Catalog.Caching;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;

namespace FeeLedger.Api.Modules.Catalog.Features;

public static class CreateProgram
{
    public sealed record CourseRequest(string? Name, long? Fee);

    public sealed record Request(string? Name, List<CourseRequest?>? Courses);

    public static async Task<IResult> Handle(
        Request request,
        IRepository<TrainingProgram> programs,
        IUnitOfWork unitOfWork,
        ProgramListCache cache,
        CancellationToken ct)
    {
        var name = RequireName(request.Name, TrainingProgram.NameMaxLength, "program");

        if (request.Courses is not { Count: > 0 })
        {
            throw AppException.BadRequest("Add at least one course.");
        }

        if (request.Courses.Count > TrainingProgram.MaxCourses)
        {
            throw AppException.BadRequest($"A program cannot have more than {TrainingProgram.MaxCourses} courses.");
        }

        var courses = request.Courses
            .Select((c, index) => new Course(
                RequireName(c?.Name, Course.NameMaxLength, "course"), FeeRules.Require(c?.Fee), index))
            .ToList();

        if (courses.Select(c => c.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != courses.Count)
        {
            throw AppException.BadRequest("Two courses of one program cannot have the same name.");
        }

        var program = new TrainingProgram(name, courses);
        programs.Add(program);
        await unitOfWork.SaveChangesAsync(ct);

        // Not cancellable: the data is already saved, so the cache must be invalidated.
        await cache.Invalidate();

        var response = new ProgramResponse(
            program.Id,
            program.Name,
            program.Courses.Select(c => new CourseResponse(c.Id, c.Name, c.Fee)).ToList());

        return Results.Created($"/programs/{program.Id}", response);
    }

    private static string RequireName(string? value, int maxLength, string what)
    {
        var name = value?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw AppException.BadRequest($"Enter the {what} name.");
        }

        if (name.Length > maxLength)
        {
            throw AppException.BadRequest($"The {what} name cannot be longer than {maxLength} characters.");
        }

        return name;
    }
}
