using System.Net;
using System.Text;

namespace Test;

[TestClass]
public sealed class PutTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task PutReplacesContentAndContentType()
    {
        var location = await CreateDataResourceAsync();
        var oldETag = await ETagAsync(location);

        (await PutAsync(location, "{}", "application/json")).Should().Be204NoContent();

        var response = await app.Client.GetAsync(location, TestContext.CancellationToken);
        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("{}");
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
        response.Headers.ETag!.ToString().Should().NotBe(oldETag);
    }

    [TestMethod]
    public async Task PutIsIdempotent()
    {
        var location = await CreateDataResourceAsync();

        (await PutAsync(location, "same")).Should().Be204NoContent();
        var eTag = await ETagAsync(location);
        (await PutAsync(location, "same")).Should().Be204NoContent();

        (await ETagAsync(location)).Should().Be(eTag);
    }

    [TestMethod]
    public async Task PutToNonexistentDataResource()
    {
        (await PutAsync(new Uri($"/data/{Guid.NewGuid():N}", UriKind.Relative), "x")).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task PutToContainerAndRoot()
    {
        var container = await CreateContainerAsync();

        (await PutAsync(container, "x")).StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
        (await PutAsync(new Uri("/root", UriKind.Relative), "x")).StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [TestMethod]
    public async Task PutWithMatchingIfMatch()
    {
        var location = await CreateDataResourceAsync();

        (await PutAsync(location, "new", ifMatch: await ETagAsync(location))).Should().Be204NoContent();
        (await PutAsync(location, "newer", ifMatch: "*")).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task PutWithNonMatchingIfMatch()
    {
        var location = await CreateDataResourceAsync();

        (await PutAsync(location, "new", ifMatch: "\"bogus\"")).Should().Be412PreconditionFailed();

        var response = await app.Client.GetAsync(location, TestContext.CancellationToken);
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }

    [TestMethod]
    public async Task PutWithStaleIfMatch()
    {
        var location = await CreateDataResourceAsync();
        var stale = await ETagAsync(location);
        (await PutAsync(location, "changed")).Should().Be204NoContent();

        (await PutAsync(location, "again", ifMatch: stale)).Should().Be412PreconditionFailed();
    }

    private async Task<Uri> CreateDataResourceAsync(string parent = "/root", string content = "Hello World")
    {
        var response = await app.Client.PostAsync(parent, new StringContent(content, Encoding.UTF8, "text/plain"), TestContext.CancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!;
    }

    private async Task<Uri> CreateContainerAsync(string parent = "/root")
    {
        var request = new HttpRequestMessage(HttpMethod.Post, parent);
        request.Headers.TryAddWithoutValidation("Link", "<https://www.w3.org/ns/lws#Container>; rel=\"type\"");
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!;
    }

    private async Task<HttpResponseMessage> PutAsync(Uri uri, string content, string contentType = "text/plain", string? ifMatch = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, uri) { Content = new StringContent(content, Encoding.UTF8, contentType) };
        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return await app.Client.SendAsync(request, TestContext.CancellationToken);
    }

    private async Task<string> ETagAsync(Uri uri) =>
        (await app.Client.GetAsync(uri, TestContext.CancellationToken)).Headers.ETag!.ToString();
}
