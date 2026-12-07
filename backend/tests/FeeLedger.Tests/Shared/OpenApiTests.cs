using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FeeLedger.Tests.Infrastructure;

namespace FeeLedger.Tests.Shared;

public sealed class OpenApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/branches", "post", "name")]
    [InlineData("/programs", "post", "courses")]
    [InlineData("/courses/{courseId}", "patch", "fee")]
    [InlineData("/students", "post", "mobile")]
    public async Task Each_endpoint_documents_its_own_request_body(string path, string method, string property)
    {
        var document = await factory.CreateClient().GetFromJsonAsync<JsonNode>("/openapi/v1.json");

        var paths = document!["paths"]!.AsObject();
        var endpoint = paths.Single(p => p.Key.TrimEnd('/') == path).Value!;
        var reference = (string)endpoint[method]!["requestBody"]!["content"]!["application/json"]!["schema"]!["$ref"]!;
        var schema = document["components"]!["schemas"]![reference.Split('/')[^1]]!;

        Assert.True(schema["properties"]!.AsObject().ContainsKey(property));
    }
}
