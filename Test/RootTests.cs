using System.Net;

namespace Test;

[TestClass]
public sealed class RootTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task HeadMatchesGet()
    {
        using var isolated = new MyWebApplication();

        await isolated.Client.AssertHeadMatchesGetAsync("/root", TestContext.CancellationToken);
    }

    [TestMethod]
    public async Task ReturnsContainerRepresentation()
    {
        var member = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var data = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var json = await app.Client.ContainerRepresentationAsync("/root", TestContext.CancellationToken);

        json["@context"]!.GetValue<string>().Should().Be("https://www.w3.org/ns/lws/v1");
        json["id"]!.GetValue<string>().Should().Be(new Uri(app.Client.BaseAddress!, "/root").AbsoluteUri);
        json["type"]!.GetValue<string>().Should().Be("Container");
        json["totalItems"]!.GetValue<int>().Should().Be(json["items"]!.AsArray().Count);

        var items = json["items"]!.AsArray();
        var container = items.Single(item => item!["id"]!.GetValue<string>() == new Uri(app.Client.BaseAddress!, member).AbsoluteUri)!;
        container["type"]!.GetValue<string>().Should().Be("Container");
        container["modified"]!.GetValue<DateTimeOffset>().Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));

        var resource = items.Single(item => item!["id"]!.GetValue<string>() == new Uri(app.Client.BaseAddress!, data).AbsoluteUri)!;
        resource["type"]!.GetValue<string>().Should().Be("DataResource");
        resource["representations"]!.AsArray().Single()!["format"]!.GetValue<string>().Should().Be("text/plain; charset=utf-8");
        resource["representations"]!.AsArray().Single()!["size"]!.GetValue<long>().Should().Be(11);
    }

    [TestMethod]
    public async Task HeadSendsContainerContentType() =>
        await app.Client.AssertHeadContentTypeMatchesGetAsync("/root", TestContext.CancellationToken);

    [TestMethod]
    public async Task SendsValidators()
    {
        var response = await app.Client.GetAsync("/root", TestContext.CancellationToken);

        response.Headers.ETag.Should().NotBeNull();
        response.Content.Headers.LastModified.Should().NotBeNull();
    }

    [TestMethod]
    public async Task ETagChangesWhenMembersChange()
    {
        using var isolated = new MyWebApplication();
        var root = new Uri("/root", UriKind.Relative);
        var initial = await isolated.Client.ETagAsync(root, TestContext.CancellationToken);

        var member = await isolated.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var afterCreate = await isolated.Client.ETagAsync(root, TestContext.CancellationToken);
        afterCreate.Should().NotBe(initial);

        (await isolated.Client.DeleteAsync(member, TestContext.CancellationToken)).Should().Be204NoContent();
        (await isolated.Client.ETagAsync(root, TestContext.CancellationToken)).Should().NotBe(afterCreate);
    }

    [TestMethod]
    public async Task IfNoneMatchReturnsNotModified()
    {
        using var isolated = new MyWebApplication();
        var root = new Uri("/root", UriKind.Relative);
        var etag = await isolated.Client.ETagAsync(root, TestContext.CancellationToken);

        (await isolated.Client.ConditionalGetAsync(root, "If-None-Match", etag, TestContext.CancellationToken)).Should().Be304NotModified();
    }

    [TestMethod]
    public async Task LinksToStorage() => await app.Client.AssertLinksToStorageAsync("/root", TestContext.CancellationToken);

    [TestMethod]
    public async Task LinksToLinkset()
    {
        var response = await app.Client.GetAsync("/root", TestContext.CancellationToken);

        response.LinksetPath().Should().StartWith("/linkset/");
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksToContainerType(string method) =>
        (await app.Client.LinkTargetsAsync(new HttpMethod(method), "/root", "type", TestContext.CancellationToken)).Should().Equal("https://www.w3.org/ns/lws#Container");

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task DoesNotLinkUp(string method) =>
        (await app.Client.LinkTargetsAsync(new HttpMethod(method), "/root", "up", TestContext.CancellationToken)).Should().BeEmpty();

    [TestMethod]
    public async Task PostCreatesContainer()
    {
        var location = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        location.ToString().Should().StartWith("/container/");
    }

    [TestMethod]
    public async Task PostCreatesDataResource()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        location.ToString().Should().StartWith("/data/");
    }

    [TestMethod]
    public async Task PutIsNotAllowed()
    {
        (await app.Client.PutAsync(new Uri("/root", UriKind.Relative), "x", TestContext.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [TestMethod]
    public async Task DeleteIsNotAllowed()
    {
        (await app.Client.DeleteAsync(new Uri("/root", UriKind.Relative), TestContext.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
        (await app.Client.GetAsync("/root", TestContext.CancellationToken)).Should().Be200Ok();
    }
}
