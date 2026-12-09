using System.Net;
using System.Net.Http.Json;
using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Billing.Features;
using FeeLedger.Api.Modules.Catalog.Features;
using FeeLedger.Api.Modules.Enrollment.Features;
using FeeLedger.Api.Modules.Organization.Features;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FeeLedger.Tests.Billing;

public sealed class ReversalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<T> Post<T>(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    /// <summary>The payment endpoint does not exist yet, so the payment is written to the database directly.</summary>
    private async Task<Guid> ExistingPayment()
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var branch = await Post<BranchResponse>("/branches", new { name = $"Branch {unique}" });
        var program = await Post<ProgramResponse>("/programs", new
        {
            name = $"Program {unique}",
            courses = new[] { new { name = "Frontend", fee = 10000 } }
        });
        var student = await Post<StudentDetailsResponse>("/students", new
        {
            name = "Rahim",
            mobile = "01700000000",
            branchId = branch.Id,
            programId = program.Id,
            courseIds = new[] { program.Courses[0].Id }
        });

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var payment = new Payment(student.Id, branch.Id, 4000, $"{branch.Code}0000001", DateTimeOffset.UtcNow, null);
        db.Add(payment);
        await db.SaveChangesAsync();

        return payment.Id;
    }

    private Task<HttpResponseMessage> Reverse(Guid paymentId, string? reason) =>
        _client.PostAsJsonAsync($"/payments/{paymentId}/reversal", new { reason });

    private async Task<List<Reversal>> ReversalsOf(Guid paymentId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Set<Reversal>().Where(r => r.PaymentId == paymentId).ToListAsync();
    }

    [Fact]
    public async Task Reversing_returns_201_and_stores_the_trimmed_reason()
    {
        var paymentId = await ExistingPayment();

        var response = await Reverse(paymentId, "  Wrong student ");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ReversalResponse>();
        Assert.Equal((paymentId, "Wrong student"), (body!.PaymentId, body.Reason));
        Assert.Equal("Wrong student", Assert.Single(await ReversalsOf(paymentId)).Reason);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Blank_reason_returns_400(string? reason)
    {
        var paymentId = await ExistingPayment();

        Assert.Equal(HttpStatusCode.BadRequest, (await Reverse(paymentId, reason)).StatusCode);
        Assert.Empty(await ReversalsOf(paymentId));
    }

    [Fact]
    public async Task Too_long_reason_returns_400()
    {
        var paymentId = await ExistingPayment();

        Assert.Equal(HttpStatusCode.BadRequest, (await Reverse(paymentId, new string('a', 501))).StatusCode);
    }

    [Fact]
    public async Task Unknown_payment_returns_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await Reverse(Guid.NewGuid(), "Wrong amount")).StatusCode);
    }

    [Fact]
    public async Task Second_reversal_returns_409()
    {
        var paymentId = await ExistingPayment();
        await Reverse(paymentId, "Wrong amount");

        Assert.Equal(HttpStatusCode.Conflict, (await Reverse(paymentId, "Again")).StatusCode);
        Assert.Single(await ReversalsOf(paymentId));
    }

    [Fact]
    public async Task Concurrent_reversals_of_one_payment_succeed_only_once()
    {
        var paymentId = await ExistingPayment();

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Reverse(paymentId, "Double click")));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Single(await ReversalsOf(paymentId));
    }
}
