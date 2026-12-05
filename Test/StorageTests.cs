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
    public async Task ResourcesLinkToStorage()
    {
        var storage = new Uri(app.Client.BaseAddress!, "/storage").AbsoluteUri;
        var expected = $"<{storage}>; rel=\"https://www.w3.org/ns/lws#storage\"";

        using var containerRequest = new HttpRequestMessage(HttpMethod.Post, "/root");
        containerRequest.Headers.Add("Link", "<https://www.w3.org/ns/lws#Container>; rel=\"type\"");
        var container = (await app.Client.SendAsync(containerRequest, TestContext.CancellationToken)).Headers.Location!.OriginalString;

        var data = (await app.Client.PostAsync(
            "/root",
            new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken)).Headers.Location!.OriginalString;

        var linkset = $"/linkset/{data[(data.LastIndexOf('/') + 1)..]}";

        foreach (var uri in new[] { "/root", container, data, linkset })
        {
            var response = await app.Client.GetAsync(uri, TestContext.CancellationToken);

            response.Headers.GetValues("Link").Should().Contain(expected, uri);
        }
    }
}
