using FeeLedger.Api.Modules.Catalog.Caching;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;

namespace FeeLedger.Api.Modules.Catalog.Features;

public static class ChangeCourseFee
{
    public sealed record Request(long? Fee);

    public static async Task<IResult> Handle(
        Guid courseId,
        Request request,
        IRepository<Course> courses,
        IUnitOfWork unitOfWork,
        ProgramListCache cache,
        CancellationToken ct)
    {
        var fee = FeeRules.Require(request.Fee);

        var course = await courses.GetByIdAsync(courseId, ct)
            ?? throw AppException.NotFound("Course not found.");

        course.ChangeFee(fee);
        await unitOfWork.SaveChangesAsync(ct);
        await cache.Invalidate();

        return Results.Ok(new CourseResponse(course.Id, course.Name, course.Fee));
    }
}
