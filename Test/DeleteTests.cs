using System.Net;
using System.Text;

namespace Test;

[TestClass]
public sealed class DeleteTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task DeleteDataResource()
    {
        var location = await CreateDataResourceAsync();

        (await DeleteAsync(location)).Should().Be204NoContent();

        (await app.Client.GetAsync(location, TestContext.CancellationToken)).Should().Be404NotFound();
        (await DeleteAsync(location)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteDataResourceRemovesLinkset()
    {
        var location = await CreateDataResourceAsync();
        var linkset = new Uri(location.ToString().Replace("/data/", "/linkset/"), UriKind.Relative);
        (await app.Client.GetAsync(linkset, TestContext.CancellationToken)).Should().Be200Ok();

        (await DeleteAsync(location)).Should().Be204NoContent();

        (await app.Client.GetAsync(linkset, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteDataResourceWithIfMatch()
    {
        var location = await CreateDataResourceAsync();

        (await DeleteAsync(location, "\"bogus\"")).Should().Be412PreconditionFailed();
        (await app.Client.GetAsync(location, TestContext.CancellationToken)).Should().Be200Ok();

        (await DeleteAsync(location, await ETagAsync(location))).Should().Be204NoContent();
        (await app.Client.GetAsync(location, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteEmptyContainer()
    {
        var container = await CreateContainerAsync();

        (await DeleteAsync(container)).Should().Be204NoContent();

        (await app.Client.GetAsync(container, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteContainerWithIfMatch()
    {
        var container = await CreateContainerAsync();

        (await DeleteAsync(container, "\"bogus\"")).Should().Be412PreconditionFailed();
        (await DeleteAsync(container, "*")).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task DeleteNonEmptyContainer()
    {
        var container = await CreateContainerAsync();
        var data = await CreateDataResourceAsync(container.ToString());
        var child = await CreateContainerAsync(container.ToString());

        (await DeleteAsync(container)).Should().Be409Conflict();
        (await app.Client.GetAsync(container, TestContext.CancellationToken)).Should().Be200Ok();

        (await DeleteAsync(data)).Should().Be204NoContent();
        (await DeleteAsync(container)).Should().Be409Conflict();

        (await DeleteAsync(child)).Should().Be204NoContent();
        (await DeleteAsync(container)).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task DeleteNonexistentContainer()
    {
        (await DeleteAsync(new Uri($"/container/{Guid.NewGuid():N}", UriKind.Relative))).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteRoot()
    {
        (await DeleteAsync(new Uri("/root", UriKind.Relative))).StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
        (await app.Client.GetAsync("/root", TestContext.CancellationToken)).Should().Be200Ok();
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

    private async Task<HttpResponseMessage> DeleteAsync(Uri uri, string? ifMatch = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, uri);
        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return await app.Client.SendAsync(request, TestContext.CancellationToken);
    }

    private async Task<string> ETagAsync(Uri uri) =>
        (await app.Client.GetAsync(uri, TestContext.CancellationToken)).Headers.ETag!.ToString();
}
