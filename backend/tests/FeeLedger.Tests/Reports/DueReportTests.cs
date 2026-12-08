using System.Net;
using FeeLedger.Api.Modules.Reports.Features;
using FeeLedger.Tests.Infrastructure;

namespace FeeLedger.Tests.Reports;

public sealed class DueReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly TestApi _api = new(factory.CreateClient());

    [Fact]
    public async Task Dues_of_the_students_admitted_at_a_branch_are_grouped_by_program()
    {
        var branch = await _api.CreateBranch();
        var other = await _api.CreateBranch();
        var web = await _api.CreateProgram(10000);
        var design = await _api.CreateProgram(5000);

        var first = await _api.Admit(branch, web);
        var second = await _api.Admit(branch, web);
        await _api.Admit(branch, design);
        var elsewhere = await _api.Admit(other, web);

        await _api.PayOk(first.Id, branch.Id, 4000);
        // Paid at another branch: still counts for the branch of admission.
        await _api.PayOk(second.Id, other.Id, 1000);
        // Reversed: does not count as paid.
        await _api.ReverseOk((await _api.PayOk(second.Id, branch.Id, 2000)).Id);
        // Admitted at the other branch: not in this report.
        await _api.PayOk(elsewhere.Id, branch.Id, 500);

        var report = await _api.Get<DueReportResponse>($"/branches/{branch.Id}/dues");

        Assert.Equal((3, 25000L, 5000L, 20000L), (report.StudentCount, report.TotalPayable, report.TotalPaid, report.TotalDue));
        Assert.Equal(
            [
                new ProgramDue(web.Id, web.Name, 2, 20000, 5000, 15000),
                new ProgramDue(design.Id, design.Name, 1, 5000, 0, 5000)
            ],
            report.Programs);
    }

    [Fact]
    public async Task A_branch_without_students_has_an_empty_report()
    {
        var branch = await _api.CreateBranch();

        var report = await _api.Get<DueReportResponse>($"/branches/{branch.Id}/dues");

        Assert.Equal((0, 0L, 0L), (report.StudentCount, report.TotalPayable, report.TotalDue));
        Assert.Empty(report.Programs);
    }

    [Fact]
    public async Task Unknown_branch_returns_404()
    {
        var response = await _api.Client.GetAsync($"/branches/{Guid.NewGuid()}/dues");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
