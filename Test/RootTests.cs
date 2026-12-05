using System.Net;

namespace Test;

[TestClass]
public sealed class RootTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task HeadMatchesGet() => await app.Client.AssertHeadMatchesGetAsync("/root", TestContext.CancellationToken);

    [TestMethod]
    public async Task LinksToStorage() => await app.Client.AssertLinksToStorageAsync("/root", TestContext.CancellationToken);

    [TestMethod]
    public async Task LinksToLinkset()
    {
        var response = await app.Client.GetAsync("/root", TestContext.CancellationToken);

        response.LinksetPath().Should().StartWith("/linkset/");
    }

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
