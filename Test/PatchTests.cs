using System.Text;
using System.Text.Json;

namespace Test;

[TestClass]
public sealed class PatchTests
{
    private const string JsonPatch = "application/json-patch+json";

    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task AppliesJsonPatch()
    {
        var location = await CreateJsonAsync("""{"title":"first","drop":1,"tags":["a"]}""");

        var response = await PatchAsync(location, """[{"op":"test","path":"/title","value":"first"},{"op":"replace","path":"/title","value":"second"},{"op":"remove","path":"/drop"},{"op":"add","path":"/tags/-","value":"b"}]""");

        response.Should().Be204NoContent();
        var content = await app.Client.GetStringAsync(location, TestContext.CancellationToken);
        JsonNodeEquals(content, """{"title":"second","tags":["a","b"]}""").Should().BeTrue(content);
    }

    [TestMethod]
    public async Task FailedTestAppliesNothing()
    {
        var location = await CreateJsonAsync("""{"title":"first"}""");

        var response = await PatchAsync(location, """[{"op":"replace","path":"/title","value":"second"},{"op":"test","path":"/title","value":"first"}]""");

        response.Should().Be409Conflict();
        (await app.Client.GetStringAsync(location, TestContext.CancellationToken)).Should().Be("""{"title":"first"}""");
    }

    [TestMethod]
    public async Task InvalidPatch()
    {
        var location = await CreateJsonAsync("{}");

        (await PatchAsync(location, "not json")).Should().Be400BadRequest();
    }

    [TestMethod]
    public async Task StaleIfMatch()
    {
        var location = await CreateJsonAsync("{}");

        (await PatchAsync(location, "[]", "\"stale\"")).Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task NonJsonTarget()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await PatchAsync(location, "[]")).Should().Be415UnsupportedMediaType();
    }

    [TestMethod]
    public async Task InvalidJsonTarget()
    {
        var location = await CreateJsonAsync("not json");

        (await PatchAsync(location, "[]")).Should().Be409Conflict();
    }

    private static bool JsonNodeEquals(string actual, string expected) =>
        System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(actual), System.Text.Json.Nodes.JsonNode.Parse(expected));

    private async Task<Uri> CreateJsonAsync(string json)
    {
        var response = await app.Client.PostAsync("/root", new StringContent(json, Encoding.UTF8, "application/json"), TestContext.CancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!;
    }

    private async Task<HttpResponseMessage> PatchAsync(Uri location, string patch, string? ifMatch = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, location) { Content = new StringContent(patch, Encoding.UTF8, JsonPatch) };
        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return await app.Client.SendAsync(request, TestContext.CancellationToken);
    }
}
