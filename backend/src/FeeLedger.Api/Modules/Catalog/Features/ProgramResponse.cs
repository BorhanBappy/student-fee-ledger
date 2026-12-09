namespace FeeLedger.Api.Modules.Catalog.Features;

public sealed record CourseResponse(Guid Id, string Name, long Fee);

public sealed record ProgramResponse(Guid Id, string Name, IReadOnlyList<CourseResponse> Courses);
