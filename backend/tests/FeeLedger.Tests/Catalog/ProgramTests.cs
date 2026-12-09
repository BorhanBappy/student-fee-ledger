using System.Net;
using System.Net.Http.Json;
using System.Text;
using FeeLedger.Api.Modules.Catalog.Features;
using FeeLedger.Tests.Infrastructure;
using Microsoft.AspNetCore.Hosting;

namespace FeeLedger.Tests.Catalog;

public sealed class ProgramTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<ProgramResponse> CreateProgram(string name)
    {
        var response = await _client.PostAsJsonAsync("/programs", new
        {
            name,
            courses = new[] { new { name = "Frontend", fee = 10000 }, new { name = "Backend", fee = 12000 } }
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProgramResponse>())!;
    }

    private async Task<ProgramResponse> Find(HttpClient client, Guid programId)
    {
        var programs = await client.GetFromJsonAsync<List<ProgramResponse>>("/programs");
        return programs!.Single(p => p.Id == programId);
    }

    private Task<HttpResponseMessage> ChangeFee(Guid courseId, long fee) =>
        _client.PatchAsJsonAsync($"/courses/{courseId}", new { fee });

    [Fact]
    public async Task Created_program_is_listed_with_its_courses()
    {
        var created = await CreateProgram("Web Development - Spring 2027");

        var listed = await Find(_client, created.Id);

        Assert.Equal(["Frontend", "Backend"], listed.Courses.Select(c => c.Name));
        Assert.Equal([10000L, 12000L], listed.Courses.Select(c => c.Fee));
    }

    [Fact]
    public async Task Program_can_be_created_without_courses_and_gets_them_later()
    {
        var response = await _client.PostAsJsonAsync("/programs", new { name = "Empty at first" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<ProgramResponse>())!;
        Assert.Empty(created.Courses);

        var first = await _client.PostAsJsonAsync($"/programs/{created.Id}/courses", new { name = "Frontend", fee = 10000 });
        var second = await _client.PostAsJsonAsync($"/programs/{created.Id}/courses", new { name = "Backend", fee = 12000 });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);

        var listed = await Find(_client, created.Id);
        Assert.Equal(["Frontend", "Backend"], listed.Courses.Select(c => c.Name));
        Assert.Equal([10000L, 12000L], listed.Courses.Select(c => c.Fee));
    }

    [Theory]
    [InlineData("""{"name":" ","fee":1}""")]
    [InlineData("""{"name":"A"}""")]
    [InlineData("""{"name":"A","fee":-1}""")]
    [InlineData("""{"name":"frontend","fee":1}""")]
    public async Task Invalid_course_returns_400(string body)
    {
        var program = await CreateProgram("Course validation");

        var response = await _client.PostAsync(
            $"/programs/{program.Id}/courses", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Adding_a_course_to_an_unknown_program_returns_404()
    {
        var response = await _client.PostAsJsonAsync($"/programs/{Guid.NewGuid()}/courses", new { name = "A", fee = 1 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("""{"name":"","courses":[{"name":"A","fee":1}]}""")]
    [InlineData("""{"name":"P","courses":[null]}""")]
    [InlineData("""{"name":"P","courses":[{"name":" ","fee":1}]}""")]
    [InlineData("""{"name":"P","courses":[{"name":"A"}]}""")]
    [InlineData("""{"name":"P","courses":[{"name":"A","fee":-1}]}""")]
    [InlineData("""{"name":"P","courses":[{"name":"A","fee":10.5}]}""")]
    [InlineData("""{"name":"P","courses":[{"name":"A","fee":1},{"name":"a","fee":2}]}""")]
    public async Task Invalid_program_returns_400(string body)
    {
        var response = await _client.PostAsync("/programs", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task New_fee_is_visible_right_after_the_list_was_cached()
    {
        var program = await CreateProgram("Database Batch");
        var course = (await Find(_client, program.Id)).Courses[0];

        Assert.Equal(HttpStatusCode.OK, (await ChangeFee(course.Id, 15000)).StatusCode);

        Assert.Equal(15000, (await Find(_client, program.Id)).Courses[0].Fee);
    }

    [Fact]
    public async Task Negative_fee_returns_400()
    {
        var program = await CreateProgram("Network Batch");

        Assert.Equal(HttpStatusCode.BadRequest, (await ChangeFee(program.Courses[0].Id, -5)).StatusCode);
    }

    [Fact]
    public async Task Unknown_course_returns_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await ChangeFee(Guid.NewGuid(), 100)).StatusCode);
    }

    [Fact]
    public async Task Program_list_works_when_Redis_is_down()
    {
        var program = await CreateProgram("Offline Cache Batch");

        // Same database, but nothing listens on this Redis port.
        using var withoutRedis = factory.WithWebHostBuilder(
            builder => builder.UseSetting("ConnectionStrings:Redis", "localhost:1"));

        var listed = await Find(withoutRedis.CreateClient(), program.Id);

        Assert.Equal(2, listed.Courses.Count);
    }
}
