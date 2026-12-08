using System.Net;
using System.Net.Http.Json;
using FeeLedger.Api.Modules.Billing.Features;
using FeeLedger.Api.Modules.Enrollment.Features;
using FeeLedger.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FeeLedger.Tests.Billing;

/// <summary>
/// Two instances of the application share one database, as in production. Each instance has its own
/// services and memory, so only locks in the database can keep the rules.
/// </summary>
public sealed class MultiInstanceTests : IClassFixture<ApiFactory>, IDisposable
{
    private readonly WebApplicationFactory<Program> _second;
    private readonly TestApi _first;
    private readonly TestApi[] _instances;

    public MultiInstanceTests(ApiFactory factory)
    {
        _second = factory.WithWebHostBuilder(_ => { });
        _first = new TestApi(factory.CreateClient());
        _instances = [_first, new TestApi(_second.CreateClient())];
    }

    public void Dispose() => _second.Dispose();

    /// <summary>Sends request number i to instance i % 2, all at the same time.</summary>
    private Task<HttpResponseMessage[]> Spread(int count, Func<TestApi, int, Task<HttpResponseMessage>> request) =>
        Task.WhenAll(Enumerable.Range(0, count).Select(i => request(_instances[i % 2], i)));

    [Fact]
    public async Task Simultaneous_payments_on_two_instances_never_exceed_the_payable()
    {
        var branch = await _first.CreateBranch();
        var student = await _first.Admit(branch, await _first.CreateProgram(10000));

        var responses = await Spread(10, (api, _) => api.Pay(student.Id, branch.Id, 3000));

        Assert.Equal(3, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));
        var after = await _first.Get<StudentDetailsResponse>($"/students/{student.Id}");
        Assert.Equal((9000L, 1000L), (after.TotalPaid, after.Due));
    }

    [Fact]
    public async Task Simultaneous_payments_on_two_instances_get_receipt_numbers_without_gap_or_duplicate()
    {
        var branch = await _first.CreateBranch();
        var program = await _first.CreateProgram();
        var students = new List<StudentDetailsResponse>();
        for (var i = 0; i < 20; i++)
        {
            students.Add(await _first.Admit(branch, program));
        }

        var responses = await Spread(20, (api, i) => api.Pay(students[i].Id, branch.Id, 100));

        var numbers = new List<string>();
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            numbers.Add((await response.Content.ReadFromJsonAsync<PaymentResponse>())!.ReceiptNo);
        }

        Assert.Equal(Enumerable.Range(1, 20).Select(i => $"{branch.Code}{i:0000000}"), numbers.Order());
    }

    [Fact]
    public async Task Simultaneous_reversals_on_two_instances_succeed_only_once()
    {
        var branch = await _first.CreateBranch();
        var student = await _first.Admit(branch, await _first.CreateProgram());
        var payment = await _first.PayOk(student.Id, branch.Id, 4000);

        var responses = await Spread(10, (api, _) => api.Reverse(payment.Id));

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }
}
