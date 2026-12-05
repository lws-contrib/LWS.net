using System.Net.Http.Headers;

namespace Test;

[TestClass]
public sealed class RangeRequestTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task Range()
    {
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/root");
        createRequest.Content = new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain");

        var createResponse = await app.Client.SendAsync(createRequest, TestContext.CancellationToken);
        createResponse.Should().Be201Created();
        createResponse.Should().HaveHeader("Location");
        var createdLocation = createResponse.Headers.Location;

        var getResponse = await app.Client.GetAsync(createdLocation, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        getResponse.Should().HaveHeader("Accept-Ranges").And.BeValue("bytes");
        var getResponseText = await (getResponse.Content as StreamContent).ReadAsStringAsync();
        getResponseText.Should().Be("Hello World");

        var rangeRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        rangeRequest.Headers.Range = new RangeHeaderValue(0, 4);
        var rangeRequestResponse = await app.Client.SendAsync(rangeRequest, TestContext.CancellationToken);
        rangeRequestResponse.Should().Be206PartialContent();
        var rangeRequestResponseText = await rangeRequestResponse.Content.ReadAsStringAsync(TestContext.CancellationToken);
        rangeRequestResponseText.Should().Be("Hello");
    }

    private async Task<(Uri Location, EntityTagHeaderValue ETag, DateTimeOffset LastModified)> CreateAsync()
    {
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/root");
        createRequest.Content = new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain");

        var createResponse = await app.Client.SendAsync(createRequest, TestContext.CancellationToken);
        createResponse.Should().Be201Created();
        var location = createResponse.Headers.Location!;

        var getResponse = await app.Client.GetAsync(location, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();

        return (location, getResponse.Headers.ETag!, getResponse.Content.Headers.LastModified!.Value);
    }

    private Task<HttpResponseMessage> RangeAsync(Uri location, Action<HttpRequestHeaders> configure)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, location);
        request.Headers.Range = new RangeHeaderValue(0, 4);
        configure(request.Headers);
        return app.Client.SendAsync(request, TestContext.CancellationToken);
    }

    [TestMethod]
    public async Task IfRangeWithCurrentETagReturns206()
    {
        var (location, etag, _) = await CreateAsync();

        var response = await RangeAsync(location, headers => headers.IfRange = new RangeConditionHeaderValue(etag));

        response.Should().Be206PartialContent();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello");
    }

    [TestMethod]
    public async Task IfRangeWithStaleETagReturns200()
    {
        var (location, _, _) = await CreateAsync();

        var response = await RangeAsync(location, headers => headers.IfRange = new RangeConditionHeaderValue(new EntityTagHeaderValue("\"other\"")));

        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }

    [TestMethod]
    public async Task IfRangeWithCurrentDateReturns206()
    {
        var (location, _, lastModified) = await CreateAsync();

        var response = await RangeAsync(location, headers => headers.IfRange = new RangeConditionHeaderValue(lastModified));

        response.Should().Be206PartialContent();
    }

    [TestMethod]
    public async Task IfRangeWithOldDateReturns200()
    {
        var (location, _, lastModified) = await CreateAsync();

        var response = await RangeAsync(location, headers => headers.IfRange = new RangeConditionHeaderValue(lastModified - TimeSpan.FromMinutes(1)));

        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }
}
