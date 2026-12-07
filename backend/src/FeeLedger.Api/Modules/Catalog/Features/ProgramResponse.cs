namespace FeeLedger.Api.Modules.Catalog.Features;

public sealed record CourseResponse(long Id, string Name, long Fee);

public sealed record ProgramResponse(long Id, string Name, IReadOnlyList<CourseResponse> Courses);
