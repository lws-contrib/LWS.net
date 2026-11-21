using System.Text.Json;

namespace Test;

[TestClass]
public sealed class LinksetTests
{
    private const string ContainerType = "https://www.w3.org/ns/lws#Container";
    private const string DataResourceType = "https://www.w3.org/ns/lws#DataResource";

    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task DataResourceLinkset()
    {
        var container = await CreateContainerAsync("/root");
        var data = await CreateDataResourceAsync(container);

        var entry = await GetLinksetEntryAsync(LinksetPath(data));

        entry.GetProperty("anchor").GetString().Should().EndWith(data);
        Href(entry, "type").Should().Be(DataResourceType);
        Href(entry, "up").Should().EndWith(container);
    }

    [TestMethod]
    public async Task ContainerLinkset()
    {
        var container = await CreateContainerAsync("/root");

        var entry = await GetLinksetEntryAsync(LinksetPath(container));

        entry.GetProperty("anchor").GetString().Should().EndWith(container);
        Href(entry, "type").Should().Be(ContainerType);
        Href(entry, "up").Should().EndWith("/root");
    }

    [TestMethod]
    public async Task RootLinkset()
    {
        var root = await app.Client.GetAsync("/root", TestContext.CancellationToken);
        var entry = await GetLinksetEntryAsync(LinksetPath(root));

        entry.GetProperty("anchor").GetString().Should().EndWith("/root");
        Href(entry, "type").Should().Be(ContainerType);
        entry.TryGetProperty("up", out _).Should().BeFalse();
    }

    [TestMethod]
    public async Task UnknownId()
    {
        (await app.Client.GetAsync($"/linkset/{Guid.NewGuid():N}", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task LinksetHeaderOnGets()
    {
        var container = await CreateContainerAsync("/root");
        var data = await CreateDataResourceAsync(container);

        foreach (var (path, anchor) in new[] { ("/root", "/root"), (container, container), (data, data) })
        {
            var response = await app.Client.GetAsync(path, TestContext.CancellationToken);
            response.Should().Be200Ok();

            var entry = await GetLinksetEntryAsync(LinksetPath(response));
            entry.GetProperty("anchor").GetString().Should().EndWith(anchor);
        }
    }

    private static string LinksetPath(HttpResponseMessage response)
    {
        var link = response.Headers.GetValues("Link").Single(value => value.Contains("rel=\"linkset\""));
        link.Should().EndWith("; rel=\"linkset\"; type=\"application/linkset+json\"");
        return link[1..link.IndexOf('>')];
    }

    private static string LinksetPath(string resource) => $"/linkset/{resource[(resource.LastIndexOf('/') + 1)..]}";

    private async Task<string> CreateContainerAsync(string parent)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, parent);
        request.Headers.TryAddWithoutValidation("Link", "<https://www.w3.org/ns/lws#Container>; rel=\"type\"");
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!.ToString();
    }

    private async Task<string> CreateDataResourceAsync(string parent)
    {
        var response = await app.Client.PostAsync(
            parent,
            new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!.ToString();
    }

    private async Task<JsonElement> GetLinksetEntryAsync(string path)
    {
        var response = await app.Client.GetAsync(path, TestContext.CancellationToken);
        response.Should().Be200Ok();
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/linkset+json");

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.CancellationToken));
        return document.RootElement.GetProperty("linkset").EnumerateArray().Single().Clone();
    }

    private static string? Href(JsonElement entry, string relation) =>
        entry.GetProperty(relation).EnumerateArray().Single().GetProperty("href").GetString();
}
