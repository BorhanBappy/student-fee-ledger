using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FeeLedger.Api.Modules.Catalog.Features;
using FeeLedger.Api.Modules.Enrollment.Features;
using FeeLedger.Api.Modules.Organization.Features;
using FeeLedger.Tests.Infrastructure;

namespace FeeLedger.Tests.Enrollment;

public sealed class AdmissionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<T> Post<T>(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task<(BranchResponse Branch, ProgramResponse Program)> Setup()
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var branch = await Post<BranchResponse>("/branches", new { name = $"Branch {unique}" });
        var program = await Post<ProgramResponse>("/programs", new
        {
            name = $"Program {unique}",
            courses = new[] { new { name = "Frontend", fee = 10000 }, new { name = "Backend", fee = 12000 } }
        });

        return (branch, program);
    }

    private static JsonObject Admission(BranchResponse branch, ProgramResponse program) => new()
    {
        ["name"] = "Rahim",
        ["mobile"] = "01700000000",
        ["branchId"] = branch.Id,
        ["programId"] = program.Id,
        ["courseIds"] = new JsonArray(program.Courses.Select(c => (JsonNode)c.Id).ToArray()),
        ["discountPercent"] = 15
    };

    [Fact]
    public async Task Admission_returns_course_wise_fee_discount_and_payable()
    {
        var (branch, program) = await Setup();

        var student = await Post<StudentDetailsResponse>("/students", Admission(branch, program));

        Assert.Equal((22000L, 3300L, 18700L), (student.TotalFee, student.TotalDiscount, student.TotalPayable));
        Assert.Equal((0L, 18700L), (student.TotalPaid, student.Due));
        Assert.Equal([1500L, 1800L], student.Courses.Select(c => c.Discount));
        Assert.Equal([8500L, 10200L], student.Courses.Select(c => c.Payable));
        Assert.Equal(branch.Name, student.BranchName);
    }

    [Fact]
    public async Task A_later_fee_change_does_not_affect_an_admitted_student()
    {
        var (branch, program) = await Setup();
        var student = await Post<StudentDetailsResponse>("/students", Admission(branch, program));

        await _client.PatchAsJsonAsync($"/courses/{program.Courses[0].Id}", new { fee = 99999 });

        var after = await _client.GetFromJsonAsync<StudentDetailsResponse>($"/students/{student.Id}");
        Assert.Equal((22000L, 18700L, 18700L), (after!.TotalFee, after.TotalPayable, after.Due));
        Assert.Equal(10000, after.Courses[0].Fee);
    }

    [Theory]
    [InlineData("name", "\" \"")]
    [InlineData("mobile", "\"abc\"")]
    [InlineData("branchId", "null")]
    [InlineData("programId", "null")]
    [InlineData("courseIds", "[]")]
    [InlineData("courseIds", "[\"00000000-0000-0000-0000-000000000001\"]")]
    [InlineData("discountPercent", "-1")]
    [InlineData("discountPercent", "100.01")]
    [InlineData("discountPercent", "10.125")]
    public async Task Invalid_admission_returns_400(string field, string json)
    {
        var (branch, program) = await Setup();
        var body = Admission(branch, program);
        body[field] = JsonNode.Parse(json);

        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsJsonAsync("/students", body)).StatusCode);
    }

    [Theory]
    [InlineData("branchId")]
    [InlineData("programId")]
    public async Task Unknown_branch_or_program_returns_404(string field)
    {
        var (branch, program) = await Setup();
        var body = Admission(branch, program);
        body[field] = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await _client.PostAsJsonAsync("/students", body)).StatusCode);
    }

    [Fact]
    public async Task Unknown_student_returns_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/students/{Guid.NewGuid()}")).StatusCode);
    }

    [Fact]
    public async Task Students_can_be_searched_by_name_or_mobile()
    {
        var (branch, program) = await Setup();
        var body = Admission(branch, program);
        body["name"] = "Salma Khatun";
        body["mobile"] = "01811-223344";
        var student = await Post<StudentDetailsResponse>("/students", body);

        async Task<List<StudentSummaryResponse>> Search(string text) =>
            (await _client.GetFromJsonAsync<List<StudentSummaryResponse>>(
                $"/students?search={Uri.EscapeDataString(text)}"))!;

        Assert.Equal(student.Id, Assert.Single(await Search("salma")).Id);
        Assert.Equal(student.Id, Assert.Single(await Search("811223")).Id);
        Assert.Empty(await Search("%"));
    }
}
