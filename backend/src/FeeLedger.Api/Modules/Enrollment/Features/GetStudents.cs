using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Billing.Features;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Enrollment.Features;

public static class GetStudents
{
    public static async Task<IResult> Handle(
        string? search,
        IRepository<Student> studentRepository,
        IRepository<Branch> branches,
        IRepository<TrainingProgram> programs,
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
        CancellationToken ct)
    {
        var students = studentRepository.Query();

        if (!string.IsNullOrWhiteSpace(search))
        {
            // Escape the wildcard characters, so they are searched for literally.
            var text = search.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
            var pattern = $"%{text}%";
            students = students.Where(s =>
                EF.Functions.ILike(s.Name, pattern, @"\") || EF.Functions.ILike(s.Mobile, pattern, @"\"));
        }

        var counted = payments.Query().NotReversed(reversals.Query());

        var result = await (
                from student in students
                join branch in branches.Query() on student.BranchId equals branch.Id
                join program in programs.Query() on student.ProgramId equals program.Id
                let paid = counted.Where(p => p.StudentId == student.Id).Sum(p => (long?)p.Amount) ?? 0
                orderby student.CreatedAt descending
                select new StudentSummaryResponse(
                    student.Id,
                    student.Name,
                    student.Mobile,
                    branch.Name,
                    program.Name,
                    student.TotalPayable,
                    paid,
                    student.TotalPayable - paid))
            .ToListAsync(ct);

        return Results.Ok(result);
    }
}
