using FeeLedger.Api.Modules.Enrollment.Features;

namespace FeeLedger.Api.Modules.Enrollment;

public static class EnrollmentModule
{
    public static IEndpointRouteBuilder MapEnrollment(this IEndpointRouteBuilder app)
    {
        var students = app.MapGroup("/students").WithTags("Students");
        students.MapPost("/", AdmitStudent.Handle);
        students.MapGet("/", GetStudents.Handle);
        students.MapGet("/{studentId:guid}", GetStudentDetails.Handle);

        return app;
    }
}
