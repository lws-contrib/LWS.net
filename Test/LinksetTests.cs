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
    public async Task ForDataResource()
    {
        var container = (await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken)).ToString();
        var data = (await app.Client.CreateDataResourceAsync(container, TestContext.CancellationToken)).ToString();

        var entry = await GetLinksetEntryAsync(LinksetPath(data));

        entry.GetProperty("anchor").GetString().Should().EndWith(data);
        Href(entry, "type").Should().Be(DataResourceType);
        Href(entry, "up").Should().EndWith(container);
    }

    [TestMethod]
    public async Task ForContainer()
    {
        var container = (await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken)).ToString();

        var entry = await GetLinksetEntryAsync(LinksetPath(container));

        entry.GetProperty("anchor").GetString().Should().EndWith(container);
        Href(entry, "type").Should().Be(ContainerType);
        Href(entry, "up").Should().EndWith("/root");
    }

    [TestMethod]
    public async Task ForRoot()
    {
        var root = await app.Client.GetAsync("/root", TestContext.CancellationToken);
        var entry = await GetLinksetEntryAsync(root.LinksetPath());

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
    public async Task LinksToStorage()
    {
        var data = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var response = await app.Client.GetAsync(data, TestContext.CancellationToken);

        await app.Client.AssertLinksToStorageAsync(response.LinksetPath(), TestContext.CancellationToken);
    }

    [TestMethod]
    public async Task HeadMatchesGet()
    {
        var get = await app.Client.GetAsync(await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken), TestContext.CancellationToken);

        await app.Client.AssertHeadMatchesGetAsync(get.LinksetPath(), TestContext.CancellationToken);
    }

    private static string LinksetPath(string resource) => $"/linkset/{resource[(resource.LastIndexOf('/') + 1)..]}";

    private static string? Href(JsonElement entry, string relation) =>
        entry.GetProperty(relation).EnumerateArray().Single().GetProperty("href").GetString();

    private async Task<JsonElement> GetLinksetEntryAsync(string path)
    {
        var response = await app.Client.GetAsync(path, TestContext.CancellationToken);
        response.Should().Be200Ok();
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/linkset+json");

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.CancellationToken));
        return document.RootElement.GetProperty("linkset").EnumerateArray().Single().Clone();
    }
}
