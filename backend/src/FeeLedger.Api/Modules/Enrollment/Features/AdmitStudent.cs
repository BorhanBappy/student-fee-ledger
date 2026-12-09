using System.Text.RegularExpressions;
using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Enrollment.Features;

public static partial class AdmitStudent
{
    public sealed record Request(
        string? Name,
        string? Mobile,
        Guid? BranchId,
        Guid? ProgramId,
        List<Guid>? CourseIds,
        decimal? DiscountPercent);

    public static async Task<IResult> Handle(
        Request request,
        IRepository<Branch> branches,
        IRepository<TrainingProgram> programs,
        IRepository<Course> courseRepository,
        IRepository<Student> students,
        IRepository<StudentCourse> studentCourses,
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
        IUnitOfWork unitOfWork,
        CancellationToken ct)
    {
        var name = RequireName(request.Name);
        var mobile = RequireMobile(request.Mobile);
        var discountPercent = RequireDiscount(request.DiscountPercent);
        var branchId = request.BranchId ?? throw AppException.BadRequest("Select a branch.");
        var programId = request.ProgramId ?? throw AppException.BadRequest("Select a program.");

        if (request.CourseIds is not { Count: > 0 } courseIds)
        {
            throw AppException.BadRequest("Select at least one course.");
        }

        if (courseIds.Distinct().Count() != courseIds.Count)
        {
            throw AppException.BadRequest("A course is selected more than once.");
        }

        if (!await branches.ExistsAsync(b => b.Id == branchId, ct))
        {
            throw AppException.NotFound("Branch not found.");
        }

        if (!await programs.ExistsAsync(p => p.Id == programId, ct))
        {
            throw AppException.NotFound("Program not found.");
        }

        // Fees come from the database, never from the cache or the request.
        var courses = await courseRepository.Query()
            .Where(c => c.ProgramId == programId && courseIds.Contains(c.Id))
            .OrderBy(c => c.SortOrder)
            .Select(c => new { c.Id, c.Fee })
            .ToListAsync(ct);

        if (courses.Count != courseIds.Count)
        {
            throw AppException.BadRequest("A selected course does not belong to this program.");
        }

        var student = new Student(
            name,
            mobile,
            branchId,
            programId,
            discountPercent,
            courses.Select(c => (c.Id, c.Fee)).ToList());

        students.Add(student);
        await unitOfWork.SaveChangesAsync(ct);

        return Results.Created($"/students/{student.Id}", await GetStudentDetails.Load(
            student.Id, students, studentCourses, branches, programs, courseRepository, payments, reversals, ct));
    }

    private static string RequireName(string? value)
    {
        var name = value?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw AppException.BadRequest("Enter the student name.");
        }

        if (name.Length > Student.NameMaxLength)
        {
            throw AppException.BadRequest($"The name cannot be longer than {Student.NameMaxLength} characters.");
        }

        return name;
    }

    private static string RequireMobile(string? value)
    {
        // Spaces, dashes and brackets are only formatting, so they are dropped before the check.
        var mobile = value is null ? "" : Regex.Replace(value, @"[\s\-()]", "");
        if (!MobilePattern().IsMatch(mobile))
        {
            throw AppException.BadRequest("Enter a valid mobile number.");
        }

        return mobile;
    }

    private static decimal RequireDiscount(decimal? value)
    {
        var percent = value ?? 0;
        if (percent is < 0 or > 100)
        {
            throw AppException.BadRequest("The discount must be between 0 and 100 percent.");
        }

        if (decimal.Round(percent, 2) != percent)
        {
            throw AppException.BadRequest("The discount can have at most 2 decimal places.");
        }

        return percent;
    }

    [GeneratedRegex(@"^\+?[0-9]{6,15}$")]
    private static partial Regex MobilePattern();
}
