using System.Net;
using System.Net.Http.Headers;

namespace Test;

[TestClass]
public sealed class HeadTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task Storage() => await AssertHeadMatchesGetAsync("/storage");

    [TestMethod]
    public async Task Root() => await AssertHeadMatchesGetAsync("/root");

    [TestMethod]
    public async Task Container() => await AssertHeadMatchesGetAsync(await CreateAsync(container: true));

    [TestMethod]
    public async Task DataResource() => await AssertHeadMatchesGetAsync(await CreateAsync(container: false));

    [TestMethod]
    public async Task Linkset()
    {
        var get = await app.Client.GetAsync(await CreateAsync(container: false), TestContext.CancellationToken);
        var linkset = get.Headers.GetValues("Link").Single(link => link.Contains("rel=\"linkset\""));

        await AssertHeadMatchesGetAsync(linkset[1..linkset.IndexOf('>')]);
    }

    [TestMethod]
    public async Task Nonexistent()
    {
        using var request = new HttpRequestMessage(HttpMethod.Head, $"/data/{Guid.NewGuid():N}");
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static IEnumerable<string> Links(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Link", out var links) ? links : [];

    private async Task AssertHeadMatchesGetAsync(string uri)
    {
        var get = await app.Client.GetAsync(uri, TestContext.CancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Head, uri);
        var head = await app.Client.SendAsync(request, TestContext.CancellationToken);

        head.StatusCode.Should().Be(get.StatusCode);
        head.Content.Headers.ContentType?.MediaType.Should().Be(get.Content.Headers.ContentType?.MediaType);
        Links(head).Should().BeEquivalentTo(Links(get));
        head.Headers.ETag.Should().Be(get.Headers.ETag);
    }

    private async Task<string> CreateAsync(bool container)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/root")
        {
            Content = new StringContent("hello")
        };

        if (container)
        {
            request.Headers.Add("Link", "<https://www.w3.org/ns/lws#Container>; rel=\"type\"");
        }
        else
        {
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        }

        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        return response.Headers.Location!.OriginalString;
    }
}
