using System.Net;

namespace Test;

[TestClass]
public sealed class RoutingTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task UnknownId()
    {
        var id = Guid.NewGuid().ToString("N");

        (await app.Client.GetAsync($"/container/{id}", TestContext.CancellationToken)).Should().Be404NotFound();
        (await app.Client.GetAsync($"/data/{id}", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task MalformedId()
    {
        (await app.Client.GetAsync("/container/not-a-guid", TestContext.CancellationToken)).Should().Be404NotFound();
        (await app.Client.GetAsync("/data/not-a-guid", TestContext.CancellationToken)).Should().Be404NotFound();
    }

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
    public async Task PostToDataResource()
    {
        var created = await app.Client.PostAsync(
            "/root",
            new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken);
        created.Should().Be201Created();

        var response = await app.Client.PostAsync(
            created.Headers.Location,
            new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [TestMethod]
    public async Task CreateContainerThenDataResource()
    {
        var containerRequest = new HttpRequestMessage(HttpMethod.Post, "/root");
        containerRequest.Headers.TryAddWithoutValidation("Link", "<https://www.w3.org/ns/lws#Container>; rel=\"type\"");
        var containerResponse = await app.Client.SendAsync(containerRequest, TestContext.CancellationToken);
        containerResponse.Should().Be201Created();
        var containerLocation = containerResponse.Headers.Location;
        containerLocation!.ToString().Should().StartWith("/container/");

        (await app.Client.GetAsync(containerLocation, TestContext.CancellationToken)).Should().Be200Ok();

        var dataResponse = await app.Client.PostAsync(
            containerLocation,
            new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken);
        dataResponse.Should().Be201Created();
        var dataLocation = dataResponse.Headers.Location;
        dataLocation!.ToString().Should().StartWith("/data/");

        var getResponse = await app.Client.GetAsync(dataLocation, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        (await getResponse.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }
}
