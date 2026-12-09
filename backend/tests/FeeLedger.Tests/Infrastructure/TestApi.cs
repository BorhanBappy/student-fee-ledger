using System.Net;
using System.Net.Http.Json;
using FeeLedger.Api.Modules.Billing.Features;
using FeeLedger.Api.Modules.Catalog.Features;
using FeeLedger.Api.Modules.Enrollment.Features;
using FeeLedger.Api.Modules.Organization.Features;

namespace FeeLedger.Tests.Infrastructure;

/// <summary>Calls the API the way the UI does, to set up data for a test.</summary>
public sealed class TestApi(HttpClient client)
{
    public HttpClient Client { get; } = client;

    public async Task<T> Post<T>(string url, object body)
    {
        var response = await Client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    public async Task<T> Get<T>(string url) => (await Client.GetFromJsonAsync<T>(url))!;

    public Task<BranchResponse> CreateBranch() =>
        Post<BranchResponse>("/branches", new { name = $"Branch {Unique()}" });

    /// <summary>A program with one course of the given fee.</summary>
    public Task<ProgramResponse> CreateProgram(long fee = 10000) =>
        Post<ProgramResponse>("/programs", new
        {
            name = $"Program {Unique()}",
            courses = new[] { new { name = "Frontend", fee } }
        });

    public Task<StudentDetailsResponse> Admit(BranchResponse branch, ProgramResponse program, string name = "Rahim") =>
        Post<StudentDetailsResponse>("/students", new
        {
            name,
            mobile = "01700000000",
            branchId = branch.Id,
            programId = program.Id,
            courseIds = new[] { program.Courses[0].Id }
        });

    public async Task<HttpResponseMessage> Pay(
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

        return await Client.SendAsync(request);
    }

    public async Task<PaymentResponse> PayOk(Guid studentId, Guid branchId, decimal amount, string? receivedAt = null)
    {
        var response = await Pay(studentId, branchId, amount, receivedAt: receivedAt);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PaymentResponse>())!;
    }

    public Task<HttpResponseMessage> Reverse(Guid paymentId, string reason = "Wrong student") =>
        Client.PostAsJsonAsync($"/payments/{paymentId}/reversal", new { reason });

    public Task<ReversalResponse> ReverseOk(Guid paymentId) =>
        Post<ReversalResponse>($"/payments/{paymentId}/reversal", new { reason = "Wrong student" });

    private static string Unique() => Guid.NewGuid().ToString("N")[..8];
}
