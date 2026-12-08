using System.Net;
using FeeLedger.Api.Modules.Organization.Features;
using FeeLedger.Api.Modules.Reports.Features;
using FeeLedger.Tests.Infrastructure;

namespace FeeLedger.Tests.Reports;

public sealed class CollectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly TimeSpan Dhaka = TimeSpan.FromHours(6);
    private readonly TestApi _api = new(factory.CreateClient());

    private Task<CollectionResponse> Collection(BranchResponse branch, string date) =>
        _api.Get<CollectionResponse>($"/branches/{branch.Id}/collections?date={date}");

    private static string DhakaDate(DateTimeOffset time) => time.ToOffset(Dhaka).ToString("yyyy-MM-dd");

    [Fact]
    public async Task Payments_count_on_the_Dhaka_day_they_were_received()
    {
        var branch = await _api.CreateBranch();
        var student = await _api.Admit(branch, await _api.CreateProgram(10000));

        // 23:59:59 and 00:00:00 in Dhaka, written in UTC and in Dhaka time.
        var lastSecond = await _api.PayOk(student.Id, branch.Id, 500, "2025-03-01T17:59:59Z");
        var evening = await _api.PayOk(student.Id, branch.Id, 1000, "2025-03-01T20:00:00+06:00");
        var midnight = await _api.PayOk(student.Id, branch.Id, 2000, "2025-03-01T18:00:00Z");

        var first = await Collection(branch, "2025-03-01");
        Assert.Equal((1500L, 0L, 1500L), (first.TotalCollected, first.TotalReversed, first.Net));
        Assert.Equal([evening.Id, lastSecond.Id], first.Payments.Select(p => p.PaymentId));
        Assert.Equal(("Rahim", evening.ReceiptNo), (first.Payments[0].StudentName, first.Payments[0].ReceiptNo));

        var second = await Collection(branch, "2025-03-02");
        Assert.Equal(midnight.Id, Assert.Single(second.Payments).PaymentId);
        Assert.Equal(2000L, second.TotalCollected);

        Assert.Empty((await Collection(branch, "2025-02-28")).Payments);
    }

    [Fact]
    public async Task A_later_reversal_counts_on_its_own_day_and_leaves_the_earlier_day_unchanged()
    {
        var branch = await _api.CreateBranch();
        var student = await _api.Admit(branch, await _api.CreateProgram(10000));
        var payment = await _api.PayOk(student.Id, branch.Id, 3000, "2025-03-01T10:00:00+06:00");
        var before = await Collection(branch, "2025-03-01");

        var reversal = await _api.ReverseOk(payment.Id);

        var after = await Collection(branch, "2025-03-01");
        Assert.Equal(
            (before.TotalCollected, before.TotalReversed, before.Net, before.Payments.Count),
            (after.TotalCollected, after.TotalReversed, after.Net, after.Payments.Count));
        Assert.Empty(after.Reversals);

        var reversalDay = await Collection(branch, DhakaDate(reversal.ReversedAt));
        Assert.Empty(reversalDay.Payments);
        Assert.Equal((0L, 3000L, -3000L), (reversalDay.TotalCollected, reversalDay.TotalReversed, reversalDay.Net));
        var listed = Assert.Single(reversalDay.Reversals);
        Assert.Equal((payment.ReceiptNo, "Wrong student"), (listed.ReceiptNo, listed.Reason));
    }

    [Fact]
    public async Task Payments_and_reversals_count_at_the_branch_that_received_the_money()
    {
        var admittedAt = await _api.CreateBranch();
        var receivedAt = await _api.CreateBranch();
        var student = await _api.Admit(admittedAt, await _api.CreateProgram(10000));
        var payment = await _api.PayOk(student.Id, receivedAt.Id, 4000);
        await _api.ReverseOk(payment.Id);
        var today = DhakaDate(payment.ReceivedAt);

        var receiving = await Collection(receivedAt, today);
        Assert.Equal((4000L, 4000L, 0L), (receiving.TotalCollected, receiving.TotalReversed, receiving.Net));

        var admitting = await Collection(admittedAt, today);
        Assert.Equal((0L, 0L), (admitting.TotalCollected, admitting.TotalReversed));
    }

    [Theory]
    [InlineData("?date=2025-13-01")]
    [InlineData("?date=01-03-2025")]
    [InlineData("?date=today")]
    [InlineData("?date=")]
    [InlineData("")]
    public async Task Invalid_or_missing_date_returns_400(string query)
    {
        var branch = await _api.CreateBranch();

        var response = await _api.Client.GetAsync($"/branches/{branch.Id}/collections{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_branch_returns_404()
    {
        var response = await _api.Client.GetAsync($"/branches/{Guid.NewGuid()}/collections?date=2025-03-01");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
