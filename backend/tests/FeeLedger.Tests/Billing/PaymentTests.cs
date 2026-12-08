using System.Net;
using System.Net.Http.Json;
using FeeLedger.Api.Modules.Billing.Features;
using FeeLedger.Api.Modules.Catalog.Features;
using FeeLedger.Api.Modules.Enrollment.Features;
using FeeLedger.Api.Modules.Organization.Features;
using FeeLedger.Tests.Infrastructure;

namespace FeeLedger.Tests.Billing;

public sealed class PaymentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<T> Post<T>(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    /// <summary>A new branch and a program with one course of 10000 taka.</summary>
    private async Task<(BranchResponse Branch, ProgramResponse Program)> Setup()
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var branch = await Post<BranchResponse>("/branches", new { name = $"Branch {unique}" });
        var program = await Post<ProgramResponse>("/programs", new
        {
            name = $"Program {unique}",
            courses = new[] { new { name = "Frontend", fee = 10000 } }
        });

        return (branch, program);
    }

    private Task<StudentDetailsResponse> Admit(BranchResponse branch, ProgramResponse program) =>
        Post<StudentDetailsResponse>("/students", new
        {
            name = "Rahim",
            mobile = "01700000000",
            branchId = branch.Id,
            programId = program.Id,
            courseIds = new[] { program.Courses[0].Id }
        });

    private async Task<HttpResponseMessage> Pay(
        Guid studentId, Guid branchId, decimal amount, string? key = null, string? receivedAt = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/students/{studentId}/payments")
        {
            Content = JsonContent.Create(new { branchId, amount, receivedAt })
        };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await _client.SendAsync(request);
    }

    private static async Task<PaymentResponse> Read(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PaymentResponse>())!;
    }

    private async Task<StudentDetailsResponse> Details(Guid studentId) =>
        (await _client.GetFromJsonAsync<StudentDetailsResponse>($"/students/{studentId}"))!;

    [Fact]
    public async Task Payments_get_serial_receipt_numbers_and_reduce_the_due()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);

        var first = await Read(await Pay(student.Id, branch.Id, 4000));
        var second = await Read(await Pay(student.Id, branch.Id, 1000));

        Assert.Equal($"{branch.Code}0000001", first.ReceiptNo);
        Assert.Equal($"{branch.Code}0000002", second.ReceiptNo);

        var after = await Details(student.Id);
        Assert.Equal((5000L, 5000L), (after.TotalPaid, after.Due));
        Assert.Equal([first.Id, second.Id], after.Payments.Select(p => p.Id));

        var listed = await _client.GetFromJsonAsync<List<StudentSummaryResponse>>("/students");
        var summary = listed!.Single(s => s.Id == student.Id);
        Assert.Equal((5000L, 5000L), (summary.TotalPaid, summary.Due));
    }

    [Fact]
    public async Task A_reversal_gives_the_due_back_and_keeps_the_history()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);
        var payment = await Read(await Pay(student.Id, branch.Id, 4000));

        await _client.PostAsJsonAsync($"/payments/{payment.Id}/reversal", new { reason = "Wrong student" });

        var after = await Details(student.Id);
        Assert.Equal((0L, 10000L), (after.TotalPaid, after.Due));
        Assert.Equal("Wrong student", Assert.Single(after.Payments).Reversal!.Reason);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10.5)]
    public async Task Invalid_amount_returns_400(double amount)
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);

        var response = await Pay(student.Id, branch.Id, (decimal)amount);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("2999-01-01T00:00:00Z")]
    [InlineData("2026-01-01T10:00:00")]
    [InlineData("yesterday")]
    public async Task Invalid_received_time_returns_400(string receivedAt)
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);

        var response = await Pay(student.Id, branch.Id, 100, receivedAt: receivedAt);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_student_or_branch_returns_404()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);

        Assert.Equal(HttpStatusCode.NotFound, (await Pay(Guid.NewGuid(), branch.Id, 100)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Pay(student.Id, Guid.NewGuid(), 100)).StatusCode);
    }

    [Fact]
    public async Task Overpayment_returns_422_and_does_not_use_up_a_receipt_number()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Pay(student.Id, branch.Id, 10001)).StatusCode);

        var payment = await Read(await Pay(student.Id, branch.Id, 10000));
        Assert.Equal($"{branch.Code}0000001", payment.ReceiptNo);
    }

    [Fact]
    public async Task A_retry_with_the_same_key_returns_the_first_payment()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);
        var key = Guid.NewGuid().ToString();

        // The full due, so the retry would fail the due check if it were treated as a new payment.
        var first = await Read(await Pay(student.Id, branch.Id, 10000, key));
        var retry = await Read(await Pay(student.Id, branch.Id, 10000, key));

        Assert.Equal((first.Id, first.ReceiptNo), (retry.Id, retry.ReceiptNo));
        Assert.Single((await Details(student.Id)).Payments);
        Assert.Equal(HttpStatusCode.Conflict, (await Pay(student.Id, branch.Id, 500, key)).StatusCode);
    }

    [Fact]
    public async Task Simultaneous_requests_with_one_key_save_one_payment()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);
        var key = Guid.NewGuid().ToString();

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Pay(student.Id, branch.Id, 1000, key)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        Assert.Single((await Details(student.Id)).Payments);
    }

    [Fact]
    public async Task Simultaneous_payments_never_exceed_the_payable()
    {
        var (branch, program) = await Setup();
        var student = await Admit(branch, program);

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Pay(student.Id, branch.Id, 3000)));

        Assert.Equal(3, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));
        Assert.Equal((9000L, 1000L), ((await Details(student.Id)).TotalPaid, (await Details(student.Id)).Due));
    }

    [Fact]
    public async Task Simultaneous_payments_of_one_branch_get_numbers_without_gap_or_duplicate()
    {
        var (branch, program) = await Setup();
        var students = new List<StudentDetailsResponse>();
        for (var i = 0; i < 20; i++)
        {
            students.Add(await Admit(branch, program));
        }

        var responses = await Task.WhenAll(students.Select(s => Pay(s.Id, branch.Id, 100)));

        var numbers = new List<string>();
        foreach (var response in responses)
        {
            numbers.Add((await Read(response)).ReceiptNo);
        }

        Assert.Equal(Enumerable.Range(1, 20).Select(i => $"{branch.Code}{i:0000000}"), numbers.Order());
    }

    [Fact]
    public async Task Failed_payments_among_simultaneous_ones_leave_no_gap_in_receipt_numbers()
    {
        var (branch, program) = await Setup();
        var students = new List<StudentDetailsResponse>();
        for (var i = 0; i < 20; i++)
        {
            students.Add(await Admit(branch, program));
        }

        // 10 good payments, 5 above the due, and 5 for different students with one shared key.
        // A shared key can fail after the receipt number was taken; the rollback must give it back.
        var sharedKey = Guid.NewGuid().ToString();
        var responses = await Task.WhenAll(students.Select((s, i) => i switch
        {
            < 10 => Pay(s.Id, branch.Id, 100),
            < 15 => Pay(s.Id, branch.Id, 20000),
            _ => Pay(s.Id, branch.Id, 100, sharedKey)
        }));

        Assert.Equal(5, responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));
        Assert.Equal(4, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));

        var numbers = new List<string>();
        foreach (var response in responses.Where(r => r.StatusCode == HttpStatusCode.Created))
        {
            numbers.Add((await Read(response)).ReceiptNo);
        }

        Assert.Equal(Enumerable.Range(1, 11).Select(i => $"{branch.Code}{i:0000000}"), numbers.Order());

        // The next payment continues right after the last number.
        var next = await Read(await Pay(students[0].Id, branch.Id, 100));
        Assert.Equal($"{branch.Code}0000012", next.ReceiptNo);
    }
}
