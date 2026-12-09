using System.Net;
using FeeLedger.Api.Modules.Reports.Features;
using FeeLedger.Tests.Infrastructure;

namespace FeeLedger.Tests.Reports;

public sealed class CollectionSummaryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly TestApi _api = new(factory.CreateClient());

    private Task<CollectionSummaryResponse> Summary(string query) =>
        _api.Get<CollectionSummaryResponse>($"/collections?{query}");

    [Fact]
    public async Task A_month_is_listed_by_day_and_the_month_edges_are_Dhaka_midnights()
    {
        var branch = await _api.CreateBranch();
        var student = await _api.Admit(branch, await _api.CreateProgram(10000));

        // 23:59:59 on 30 June and 00:00:00 on 1 July in Dhaka, written in UTC.
        await _api.PayOk(student.Id, branch.Id, 100, "2024-06-30T17:59:59Z");
        await _api.PayOk(student.Id, branch.Id, 200, "2024-06-30T18:00:00Z");
        await _api.PayOk(student.Id, branch.Id, 400, "2024-07-01T10:00:00+06:00");
        await _api.PayOk(student.Id, branch.Id, 800, "2024-07-31T23:59:59+06:00");
        await _api.PayOk(student.Id, branch.Id, 1600, "2024-08-01T00:00:00+06:00");

        var july = await Summary($"from=2024-07-01&to=2024-07-31&branchId={branch.Id}");

        Assert.Equal((200L + 400 + 800, 0L), (july.TotalCollected, july.TotalReversed));
        Assert.Equal("day", july.PeriodUnit);
        Assert.Equal(31, july.Periods.Count);
        Assert.Equal(("2024-07-01", 200L + 400), (july.Periods[0].Key, july.Periods[0].Collected));
        Assert.Equal(("2024-07-31", 800L), (july.Periods[30].Key, july.Periods[30].Collected));
        Assert.Equal(0L, july.Periods[1].Collected);
    }

    [Fact]
    public async Task A_year_is_listed_by_month()
    {
        var branch = await _api.CreateBranch();
        var student = await _api.Admit(branch, await _api.CreateProgram(10000));
        await _api.PayOk(student.Id, branch.Id, 100, "2023-01-15T10:00:00+06:00");
        await _api.PayOk(student.Id, branch.Id, 300, "2023-12-31T20:00:00+06:00");

        var year = await Summary($"from=2023-01-01&to=2023-12-31&branchId={branch.Id}");

        Assert.Equal("month", year.PeriodUnit);
        Assert.Equal(12, year.Periods.Count);
        Assert.Equal(("2023-01", 100L), (year.Periods[0].Key, year.Periods[0].Collected));
        Assert.Equal(("2023-12", 300L), (year.Periods[11].Key, year.Periods[11].Collected));
        Assert.Equal(400L, year.TotalCollected);
    }

    [Fact]
    public async Task A_reversal_counts_in_the_period_it_was_made_not_the_period_of_the_payment()
    {
        var branch = await _api.CreateBranch();
        var student = await _api.Admit(branch, await _api.CreateProgram(10000));
        var payment = await _api.PayOk(student.Id, branch.Id, 3000, "2022-03-01T10:00:00+06:00");
        var reversal = await _api.ReverseOk(payment.Id);
        var reversedOn = reversal.ReversedAt.ToOffset(TimeSpan.FromHours(6)).ToString("yyyy-MM-dd");

        var paymentMonth = await Summary($"from=2022-03-01&to=2022-03-31&branchId={branch.Id}");
        Assert.Equal((3000L, 0L, 3000L), (paymentMonth.TotalCollected, paymentMonth.TotalReversed, paymentMonth.Net));

        var reversalDay = await Summary($"from={reversedOn}&to={reversedOn}&branchId={branch.Id}");
        Assert.Equal((0L, 3000L, -3000L), (reversalDay.TotalCollected, reversalDay.TotalReversed, reversalDay.Net));
    }

    [Fact]
    public async Task All_branches_lists_each_branch_and_the_total_is_their_sum()
    {
        var one = await _api.CreateBranch();
        var two = await _api.CreateBranch();
        var program = await _api.CreateProgram(10000);
        var studentOne = await _api.Admit(one, program);
        var studentTwo = await _api.Admit(two, program);
        await _api.PayOk(studentOne.Id, one.Id, 500, "2021-05-10T10:00:00+06:00");
        await _api.PayOk(studentTwo.Id, two.Id, 700, "2021-05-11T10:00:00+06:00");

        var all = await Summary("from=2021-05-01&to=2021-05-31");

        Assert.Equal(500L, all.Branches.Single(b => b.BranchId == one.Id).Collected);
        Assert.Equal(700L, all.Branches.Single(b => b.BranchId == two.Id).Collected);
        Assert.Equal(all.Branches.Sum(b => b.Collected), all.TotalCollected);
        Assert.Equal(all.Branches.Sum(b => b.Net), all.Net);

        var onlyOne = await Summary($"from=2021-05-01&to=2021-05-31&branchId={one.Id}");
        Assert.Equal(one.Id, Assert.Single(onlyOne.Branches).BranchId);
        Assert.Equal(500L, onlyOne.TotalCollected);
    }

    [Fact]
    public async Task The_list_follows_the_requested_unit_even_for_a_single_month_or_year()
    {
        var branch = await _api.CreateBranch();
        var student = await _api.Admit(branch, await _api.CreateProgram(10000));
        await _api.PayOk(student.Id, branch.Id, 100, "2020-02-10T10:00:00+06:00");
        await _api.PayOk(student.Id, branch.Id, 300, "2021-07-10T10:00:00+06:00");

        var month = await Summary($"from=2020-02-01&to=2020-02-29&branchId={branch.Id}&by=month");
        Assert.Equal("month", month.PeriodUnit);
        Assert.Equal(("2020-02", 100L), (Assert.Single(month.Periods).Key, month.TotalCollected));

        var years = await Summary($"from=2020-01-01&to=2021-12-31&branchId={branch.Id}&by=year");
        Assert.Equal("year", years.PeriodUnit);
        Assert.Equal(["2020", "2021"], years.Periods.Select(p => p.Key));
        Assert.Equal([100L, 300L], years.Periods.Select(p => p.Collected));

        var days = await Summary($"from=2020-02-09&to=2020-02-11&branchId={branch.Id}&by=day");
        Assert.Equal(["2020-02-09", "2020-02-10", "2020-02-11"], days.Periods.Select(p => p.Key));
    }

    [Theory]
    [InlineData("")]
    [InlineData("from=2025-01-01")]
    [InlineData("from=2025-13-01&to=2025-12-31")]
    [InlineData("from=2025-02-01&to=2025-01-01")]
    [InlineData("from=2020-01-01&to=2025-12-31")]
    [InlineData("from=2025-01-01&to=2025-01-31&by=week")]
    public async Task Invalid_range_returns_400(string query)
    {
        var response = await _api.Client.GetAsync($"/collections?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_branch_returns_404()
    {
        var response = await _api.Client.GetAsync(
            $"/collections?from=2025-01-01&to=2025-01-31&branchId={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
