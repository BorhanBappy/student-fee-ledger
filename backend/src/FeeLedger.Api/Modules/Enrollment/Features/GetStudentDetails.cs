using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Enrollment.Features;

public static class GetStudentDetails
{
    public static async Task<IResult> Handle(
        Guid studentId,
        IRepository<Student> students,
        IRepository<StudentCourse> studentCourses,
        IRepository<Branch> branches,
        IRepository<TrainingProgram> programs,
        IRepository<Course> courses,
        CancellationToken ct) =>
        Results.Ok(await Load(studentId, students, studentCourses, branches, programs, courses, ct));

    internal static async Task<StudentDetailsResponse> Load(
        Guid studentId,
        IRepository<Student> students,
        IRepository<StudentCourse> studentCourses,
        IRepository<Branch> branches,
        IRepository<TrainingProgram> programs,
        IRepository<Course> courseRepository,
        CancellationToken ct)
    {
        var row = await (
                from student in students.Query()
                join branch in branches.Query() on student.BranchId equals branch.Id
                join program in programs.Query() on student.ProgramId equals program.Id
                where student.Id == studentId
                select new { Student = student, BranchName = branch.Name, ProgramName = program.Name })
            .SingleOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Student not found.");

        var courses = await (
                from taken in studentCourses.Query()
                join course in courseRepository.Query() on taken.CourseId equals course.Id
                where taken.StudentId == studentId
                orderby course.SortOrder
                select new StudentCourseResponse(course.Id, course.Name, taken.Fee, taken.Discount, taken.Payable))
            .ToListAsync(ct);

        var s = row.Student;

        // Payments arrive with the Billing module; until then nothing has been paid.
        return new StudentDetailsResponse(
            s.Id,
            s.Name,
            s.Mobile,
            s.BranchId,
            row.BranchName,
            s.ProgramId,
            row.ProgramName,
            s.DiscountPercent,
            s.TotalFee,
            s.TotalDiscount,
            s.TotalPayable,
            0,
            s.TotalPayable,
            s.CreatedAt,
            courses);
    }
}
