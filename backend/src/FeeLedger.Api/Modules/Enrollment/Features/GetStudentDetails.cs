using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Billing.Features;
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
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
        CancellationToken ct) =>
        Results.Ok(await Load(
            studentId, students, studentCourses, branches, programs, courses, payments, reversals, ct));

    internal static async Task<StudentDetailsResponse> Load(
        Guid studentId,
        IRepository<Student> students,
        IRepository<StudentCourse> studentCourses,
        IRepository<Branch> branches,
        IRepository<TrainingProgram> programs,
        IRepository<Course> courseRepository,
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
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

        var received = await (
                from payment in payments.Query()
                join branch in branches.Query() on payment.BranchId equals branch.Id
                where payment.StudentId == studentId
                orderby payment.ReceivedAt, payment.CreatedAt
                select new { Payment = payment, BranchName = branch.Name })
            .ToListAsync(ct);

        var paymentIds = received.Select(r => r.Payment.Id).ToList();
        var reversed = await reversals.Query()
            .Where(r => paymentIds.Contains(r.PaymentId))
            .ToDictionaryAsync(r => r.PaymentId, ct);

        // Reversed payments stay in the history, but they do not count as paid.
        var totalPaid = received.Where(r => !reversed.ContainsKey(r.Payment.Id)).Sum(r => r.Payment.Amount);

        var history = received
            .Select(r => new PaymentResponse(
                r.Payment.Id,
                studentId,
                r.Payment.BranchId,
                r.BranchName,
                r.Payment.Amount,
                r.Payment.ReceiptNo,
                r.Payment.ReceivedAt,
                reversed.TryGetValue(r.Payment.Id, out var x)
                    ? new ReversalResponse(x.Id, x.PaymentId, x.Reason, x.ReversedAt)
                    : null))
            .ToList();

        var s = row.Student;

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
            totalPaid,
            s.TotalPayable - totalPaid,
            s.CreatedAt,
            courses,
            history);
    }
}
