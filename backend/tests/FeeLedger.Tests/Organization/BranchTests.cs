using System.Net;
using System.Net.Http.Json;
using System.Text;
using FeeLedger.Api.Modules.Organization.Features;
using FeeLedger.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace FeeLedger.Tests.Organization;

// All tests of this class share one database, so each test uses its own branch names.
public sealed class BranchTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private Task<HttpResponseMessage> Create(string? name) => _client.PostAsJsonAsync("/branches", new { name });

    [Fact]
    public async Task Create_returns_201_with_a_three_digit_code()
    {
        var response = await Create("Mirpur");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var branch = await response.Content.ReadFromJsonAsync<BranchResponse>();
        Assert.Equal("Mirpur", branch!.Name);
        Assert.Matches("^[0-9]{3}$", branch.Code);
    }

    private Task<HttpResponseMessage> CreateWithCode(string name, string code) =>
        _client.PostAsJsonAsync("/branches", new { name, code });

    [Fact]
    public async Task A_given_code_is_used()
    {
        var response = await CreateWithCode("Rajshahi", "701");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("701", (await response.Content.ReadFromJsonAsync<BranchResponse>())!.Code);
    }

    [Fact]
    public async Task A_code_in_use_returns_409()
    {
        await CreateWithCode("Barisal", "702");

        Assert.Equal(HttpStatusCode.Conflict, (await CreateWithCode("Rangpur", "702")).StatusCode);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("1234")]
    [InlineData("ABC")]
    [InlineData("000")]
    public async Task An_invalid_code_returns_400(string code)
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await CreateWithCode($"Invalid {code}", code)).StatusCode);
    }

    [Fact]
    public async Task An_assigned_code_skips_one_that_is_already_taken()
    {
        var first = await (await Create("Comilla")).Content.ReadFromJsonAsync<BranchResponse>();
        var taken = (int.Parse(first!.Code) + 1).ToString("000");
        await CreateWithCode("Bogura", taken);

        var second = await Create("Jessore");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.NotEqual(taken, (await second.Content.ReadFromJsonAsync<BranchResponse>())!.Code);
    }

    [Fact]
    public async Task Each_branch_gets_its_own_code()
    {
        var first = await (await Create("Uttara")).Content.ReadFromJsonAsync<BranchResponse>();
        var second = await (await Create("Banani")).Content.ReadFromJsonAsync<BranchResponse>();

        Assert.NotEqual(first!.Code, second!.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Blank_name_returns_400(string? name)
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await Create(name)).StatusCode);
    }

    [Fact]
    public async Task Too_long_name_returns_400()
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await Create(new string('a', 101))).StatusCode);
    }

    [Fact]
    public async Task Unreadable_json_returns_400_with_a_readable_message()
    {
        var response = await _client.PostAsync("/branches", new StringContent("not json", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("The request is not valid", (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
    }

    [Fact]
    public async Task Same_name_in_another_case_returns_409()
    {
        await Create("Dhanmondi");

        Assert.Equal(HttpStatusCode.Conflict, (await Create("  dhanmondi ")).StatusCode);
    }

    [Fact]
    public async Task Concurrent_requests_for_one_name_create_only_one_branch()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Create("Gulshan")));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task List_contains_created_branches_ordered_by_name()
    {
        await Create("Sylhet");
        await Create("Khulna");

        var branches = await _client.GetFromJsonAsync<List<BranchResponse>>("/branches");

        var names = branches!.Select(b => b.Name).Where(n => n is "Sylhet" or "Khulna");
        Assert.Equal(["Khulna", "Sylhet"], names);
    }
}
