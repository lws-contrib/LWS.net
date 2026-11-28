using System.Net;

namespace Test;

[TestClass]
public sealed class ContainerTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task GetReturnsOk()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.GetAsync(container, TestContext.CancellationToken)).Should().Be200Ok();
    }

    [TestMethod]
    public async Task UnknownId()
    {
        (await app.Client.GetAsync($"/container/{Guid.NewGuid():N}", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task MalformedId()
    {
        (await app.Client.GetAsync("/container/not-a-guid", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task EmptyContainerRepresentation()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        var json = await app.Client.ContainerRepresentationAsync(container.ToString(), TestContext.CancellationToken);

        json["@context"]!.GetValue<string>().Should().Be("https://www.w3.org/ns/lws/v1");
        json["id"]!.GetValue<string>().Should().Be(new Uri(app.Client.BaseAddress!, container).AbsoluteUri);
        json["type"]!.GetValue<string>().Should().Be("Container");
        json["totalItems"]!.GetValue<int>().Should().Be(0);
        json["items"]!.AsArray().Should().BeEmpty();
    }

    [TestMethod]
    public async Task NonEmptyContainerRepresentation()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var member = await app.Client.CreateContainerAsync(container.ToString(), TestContext.CancellationToken);
        var data = await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);

        var json = await app.Client.ContainerRepresentationAsync(container.ToString(), TestContext.CancellationToken);

        json["totalItems"]!.GetValue<int>().Should().Be(2);

        var items = json["items"]!.AsArray();
        items.Should().HaveCount(2);

        var child = items.Single(item => item!["id"]!.GetValue<string>() == new Uri(app.Client.BaseAddress!, member).AbsoluteUri)!;
        child["type"]!.GetValue<string>().Should().Be("Container");
        child["representations"].Should().BeNull();
        child["modified"]!.GetValue<DateTimeOffset>().Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));

        var resource = items.Single(item => item!["id"]!.GetValue<string>() == new Uri(app.Client.BaseAddress!, data).AbsoluteUri)!;
        resource["type"]!.GetValue<string>().Should().Be("DataResource");
        resource["representations"]!.AsArray().Single()!["format"]!.GetValue<string>().Should().Be("text/plain; charset=utf-8");
        resource["representations"]!.AsArray().Single()!["size"]!.GetValue<long>().Should().Be(11);
        resource["modified"]!.GetValue<DateTimeOffset>().Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
    }

    [TestMethod]
    public async Task RepresentationOmitsNestedMembers()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var member = await app.Client.CreateContainerAsync(container.ToString(), TestContext.CancellationToken);
        await app.Client.CreateDataResourceAsync(member.ToString(), TestContext.CancellationToken);

        var json = await app.Client.ContainerRepresentationAsync(container.ToString(), TestContext.CancellationToken);

        json["totalItems"]!.GetValue<int>().Should().Be(1);
    }

    [TestMethod]
    public async Task HeadSendsContainerContentType() =>
        await app.Client.AssertHeadContentTypeMatchesGetAsync((await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken)).ToString(), TestContext.CancellationToken);

    [TestMethod]
    public async Task SendsValidators()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.GetAsync(container, TestContext.CancellationToken);

        response.Headers.ETag.Should().NotBeNull();
        response.Content.Headers.LastModified.Should().NotBeNull();
    }

    [TestMethod]
    public async Task ETagChangesWhenMembersChange()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var initial = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        (await app.Client.ETagAsync(container, TestContext.CancellationToken)).Should().Be(initial);

        var data = await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);
        var afterData = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        afterData.Should().NotBe(initial);

        var child = await app.Client.CreateContainerAsync(container.ToString(), TestContext.CancellationToken);
        var afterChild = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        afterChild.Should().NotBe(afterData);

        (await app.Client.PutAsync(data, "changed", TestContext.CancellationToken)).Should().Be204NoContent();
        var afterReplace = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        afterReplace.Should().NotBe(afterChild);

        (await app.Client.DeleteAsync(data, TestContext.CancellationToken)).Should().Be204NoContent();
        var afterDeleteData = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        afterDeleteData.Should().NotBe(afterReplace);

        (await app.Client.DeleteAsync(child, TestContext.CancellationToken)).Should().Be204NoContent();
        (await app.Client.ETagAsync(container, TestContext.CancellationToken)).Should().NotBe(afterDeleteData);
    }

    [TestMethod]
    public async Task NestedChangeDoesNotChangeETag()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var child = await app.Client.CreateContainerAsync(container.ToString(), TestContext.CancellationToken);
        var etag = await app.Client.ETagAsync(container, TestContext.CancellationToken);

        await app.Client.CreateDataResourceAsync(child.ToString(), TestContext.CancellationToken);

        (await app.Client.ETagAsync(container, TestContext.CancellationToken)).Should().Be(etag);
    }

    [TestMethod]
    public async Task IfNoneMatchReturnsNotModified()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var etag = await app.Client.ETagAsync(container, TestContext.CancellationToken);

        var response = await app.Client.ConditionalGetAsync(container, "If-None-Match", etag, TestContext.CancellationToken);

        response.Should().Be304NotModified();
        response.Headers.ETag!.ToString().Should().Be(etag);

        await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);

        (await app.Client.ConditionalGetAsync(container, "If-None-Match", etag, TestContext.CancellationToken)).Should().Be200Ok();
    }

    [TestMethod]
    public async Task DeleteWithStaleETag()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var stale = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        var data = await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);
        await app.Client.DeleteAsync(data, TestContext.CancellationToken);

        (await app.Client.DeleteAsync(container, TestContext.CancellationToken, stale)).Should().Be412PreconditionFailed();

        var current = await app.Client.ETagAsync(container, TestContext.CancellationToken);
        (await app.Client.DeleteAsync(container, TestContext.CancellationToken, current)).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task DoesNotVary()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.GetAsync(container, TestContext.CancellationToken)).Headers.Vary.Should().BeEmpty();
    }

    [TestMethod]
    public async Task LinksToStorage()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        await app.Client.AssertLinksToStorageAsync(container.ToString(), TestContext.CancellationToken);
    }

    [TestMethod]
    public async Task LinksToLinkset()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.GetAsync(container, TestContext.CancellationToken);

        response.LinksetPath().Should().Be($"/linkset/{container.ToString()[(container.ToString().LastIndexOf('/') + 1)..]}");
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksToContainerType(string method)
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.LinkTargetsAsync(new HttpMethod(method), container.ToString(), "type", TestContext.CancellationToken)).Should().Equal("https://www.w3.org/ns/lws#Container");
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksUpToRoot(string method)
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.LinkTargetsAsync(new HttpMethod(method), container.ToString(), "up", TestContext.CancellationToken)).Should().Equal(new Uri(app.Client.BaseAddress!, "/root").AbsoluteUri);
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksUpToParentContainer(string method)
    {
        var parent = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var child = await app.Client.CreateContainerAsync(parent.ToString(), TestContext.CancellationToken);

        (await app.Client.LinkTargetsAsync(new HttpMethod(method), child.ToString(), "up", TestContext.CancellationToken)).Should().Equal(new Uri(app.Client.BaseAddress!, parent).AbsoluteUri);
    }

    [TestMethod]
    public async Task PostCreatesDataResource()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        var location = await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);

        location.ToString().Should().StartWith("/data/");
    }

    [TestMethod]
    public async Task HeadMatchesGet() =>
        await app.Client.AssertHeadMatchesGetAsync((await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken)).ToString(), TestContext.CancellationToken);

    [TestMethod]
    public async Task PostToNonexistentContainer()
    {
        var response = await app.Client.PostAsync(
            $"/container/{Guid.NewGuid():N}",
            new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken);

        response.Should().Be404NotFound();
    }

    [TestMethod]
    public async Task PutIsNotAllowed()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.PutAsync(container, "x", TestContext.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [TestMethod]
    public async Task DeleteEmpty()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.DeleteAsync(container, TestContext.CancellationToken)).Should().Be204NoContent();

        (await app.Client.GetAsync(container, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteWithIfMatch()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);

        (await app.Client.DeleteAsync(container, TestContext.CancellationToken, "\"bogus\"")).Should().Be412PreconditionFailed();
        (await app.Client.DeleteAsync(container, TestContext.CancellationToken, "*")).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task DeleteNonEmpty()
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var data = await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);
        var child = await app.Client.CreateContainerAsync(container.ToString(), TestContext.CancellationToken);

        (await app.Client.DeleteAsync(container, TestContext.CancellationToken)).Should().Be409Conflict();
        (await app.Client.GetAsync(container, TestContext.CancellationToken)).Should().Be200Ok();

        (await app.Client.DeleteAsync(data, TestContext.CancellationToken)).Should().Be204NoContent();
        (await app.Client.DeleteAsync(container, TestContext.CancellationToken)).Should().Be409Conflict();

        (await app.Client.DeleteAsync(child, TestContext.CancellationToken)).Should().Be204NoContent();
        (await app.Client.DeleteAsync(container, TestContext.CancellationToken)).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task DeleteNonexistent()
    {
        (await app.Client.DeleteAsync(new Uri($"/container/{Guid.NewGuid():N}", UriKind.Relative), TestContext.CancellationToken)).Should().Be404NotFound();
    }
}
