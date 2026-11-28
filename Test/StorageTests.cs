using System.Net;
using System.Text.Json;

namespace Test;

[TestClass]
public sealed class StorageTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task ReturnsStorageDescription()
    {
        var response = await app.Client.GetAsync("/storage", TestContext.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/cid");

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.CancellationToken));
        var body = json.RootElement;

        body.GetProperty("@context").EnumerateArray().Select(e => e.GetString())
            .Should().Equal("https://www.w3.org/ns/cid/v1", "https://www.w3.org/ns/lws/v1");
        body.GetProperty("id").GetString().Should().Be(response.RequestMessage!.RequestUri!.AbsoluteUri);
        body.GetProperty("type").GetString().Should().Be("Storage");

        var service = body.GetProperty("service").EnumerateArray().Single();
        service.GetProperty("type").GetString().Should().Be("StorageRoot");

        var root = await app.Client.GetAsync(service.GetProperty("serviceEndpoint").GetString(), TestContext.CancellationToken);
        root.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [TestMethod]
    public async Task LinksToStorageDescription()
    {
        var response = await app.Client.GetAsync("/storage", TestContext.CancellationToken);

        response.Headers.GetValues("Link").Should()
            .Contain($"<{response.RequestMessage!.RequestUri!.AbsoluteUri}>; rel=\"https://www.w3.org/ns/lws#storage\"");
    }

    [TestMethod]
    public async Task HeadSendsSameContentType()
    {
        var get = await app.Client.GetAsync("/storage", TestContext.CancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Head, "/storage");
        var head = await app.Client.SendAsync(request, TestContext.CancellationToken);

        head.Content.Headers.ContentType?.MediaType.Should().Be(get.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    public async Task HeadMatchesGet() => await app.Client.AssertHeadMatchesGetAsync("/storage", TestContext.CancellationToken);
}
