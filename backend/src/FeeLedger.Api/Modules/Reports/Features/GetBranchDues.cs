using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Billing.Features;
using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Modules.Reports.Features;

public static class GetBranchDues
{
    public static async Task<IResult> Handle(
        Guid branchId,
        IRepository<Branch> branches,
        IRepository<Student> studentRepository,
        IRepository<TrainingProgram> programs,
        IRepository<Payment> payments,
        IRepository<Reversal> reversals,
        CancellationToken ct)
    {
        var branchName = await branches.Query()
            .Where(b => b.Id == branchId)
            .Select(b => b.Name)
            .SingleOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Branch not found.");

        var counted = payments.Query().NotReversed(reversals.Query());

        // A student belongs to the branch of admission, wherever the payments were made.
        var students = await (
                from student in studentRepository.Query()
                join program in programs.Query() on student.ProgramId equals program.Id
                where student.BranchId == branchId
                let paid = counted.Where(p => p.StudentId == student.Id).Sum(p => (long?)p.Amount) ?? 0
                select new { ProgramId = program.Id, ProgramName = program.Name, student.TotalPayable, Paid = paid })
            .ToListAsync(ct);

        var byProgram = students
            .GroupBy(s => (s.ProgramId, s.ProgramName))
            .Select(g => new ProgramDue(
                g.Key.ProgramId,
                g.Key.ProgramName,
                g.Count(),
                g.Sum(s => s.TotalPayable),
                g.Sum(s => s.Paid),
                g.Sum(s => s.TotalPayable - s.Paid)))
            .OrderByDescending(p => p.TotalDue)
            .ThenBy(p => p.ProgramName)
            .ToList();

        return Results.Ok(new DueReportResponse(
            branchId,
            branchName,
            students.Count,
            byProgram.Sum(p => p.TotalPayable),
            byProgram.Sum(p => p.TotalPaid),
            byProgram.Sum(p => p.TotalDue),
            byProgram));
    }
}
