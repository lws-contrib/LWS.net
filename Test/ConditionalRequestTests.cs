namespace Test;

[TestClass]
public sealed class ConditionalRequestTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task IfModifiedSince()
    {
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/root");
        createRequest.Content = new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain");

        var createResponse = await app.Client.SendAsync(createRequest, TestContext.CancellationToken);
        createResponse.Should().Be201Created();
        createResponse.Should().HaveHeader("Location");
        var createdLocation = createResponse.Headers.Location;

        var getResponse = await app.Client.GetAsync(createdLocation, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        getResponse.Should().HaveHeader("Last-Modified");
        var lastModified = getResponse.Content.Headers.LastModified;

        var modifiedAtRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        modifiedAtRequest.Headers.IfModifiedSince = lastModified;
        var modifiedAtResponse = await app.Client.SendAsync(modifiedAtRequest, TestContext.CancellationToken);
        modifiedAtResponse.Should().Be304NotModified();

        var modifiedBeforeRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        modifiedBeforeRequest.Headers.IfModifiedSince = lastModified - TimeSpan.FromSeconds(1);
        var modifiedBeforeResponse = await app.Client.SendAsync(modifiedBeforeRequest, TestContext.CancellationToken);
        modifiedBeforeResponse.Should().Be200Ok();

        // Otherwise we're too fast for one second date header resolution.
        await Task.Delay(2000, TestContext.CancellationToken);

        var modifiedAfterRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        modifiedAfterRequest.Headers.IfModifiedSince = lastModified + TimeSpan.FromSeconds(1);
        var modifiedAfterResponse = await app.Client.SendAsync(modifiedAfterRequest, TestContext.CancellationToken);
        modifiedAfterResponse.Should().Be304NotModified();
    }

    [TestMethod]
    public async Task IfUnmodifiedSince()
    {
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/root");
        createRequest.Content = new StringContent("Hello World", System.Text.Encoding.UTF8, "text/plain");

        var createResponse = await app.Client.SendAsync(createRequest, TestContext.CancellationToken);
        createResponse.Should().Be201Created();
        createResponse.Should().HaveHeader("Location");
        var createdLocation = createResponse.Headers.Location;

        var getResponse = await app.Client.GetAsync(createdLocation, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        getResponse.Should().HaveHeader("Last-Modified");
        var lastModified = getResponse.Content.Headers.LastModified;

        var modifiedAtRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        modifiedAtRequest.Headers.IfUnmodifiedSince = lastModified;
        var modifiedAtResponse = await app.Client.SendAsync(modifiedAtRequest, TestContext.CancellationToken);
        modifiedAtResponse.Should().Be200Ok();

        var modifiedBeforeRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        modifiedBeforeRequest.Headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1);
        var modifiedBeforeResponse = await app.Client.SendAsync(modifiedBeforeRequest, TestContext.CancellationToken);
        modifiedBeforeResponse.Should().Be412PreconditionFailed();

        // Otherwise we're too fast for one second date header resolution.
        await Task.Delay(2000, TestContext.CancellationToken);

        var modifiedAfterRequest = new HttpRequestMessage(HttpMethod.Get, createdLocation);
        modifiedAfterRequest.Headers.IfUnmodifiedSince = lastModified + TimeSpan.FromSeconds(1);
        var modifiedAfterResponse = await app.Client.SendAsync(modifiedAfterRequest, TestContext.CancellationToken);
        modifiedAfterResponse.Should().Be200Ok();
    }

    private async Task<(Uri Location, System.Net.Http.Headers.EntityTagHeaderValue ETag, DateTimeOffset LastModified)> CreateAsync()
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

    private Task<HttpResponseMessage> SendAsync(HttpMethod method, Uri location, Action<System.Net.Http.Headers.HttpRequestHeaders> configure)
    {
        var request = new HttpRequestMessage(method, location);
        configure(request.Headers);
        return app.Client.SendAsync(request, TestContext.CancellationToken);
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchMatchingReturns304(string method)
    {
        var (location, etag, lastModified) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(etag));

        response.Should().Be304NotModified();
        response.Headers.ETag.Should().Be(etag);
        response.Content.Headers.LastModified.Should().NotBeNull();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchAnyReturns304(string method)
    {
        var (location, _, _) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(System.Net.Http.Headers.EntityTagHeaderValue.Any));

        response.Should().Be304NotModified();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchMismatchReturns200(string method)
    {
        var (location, _, _) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(new("\"other\"")));

        response.Should().Be200Ok();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfModifiedSinceReturns304(string method)
    {
        var (location, _, lastModified) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers => headers.IfModifiedSince = lastModified);

        response.Should().Be304NotModified();
        response.Headers.ETag.Should().NotBeNull();
        response.Content.Headers.LastModified.Should().Be(lastModified);
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfUnmodifiedSinceInThePastReturns412(string method)
    {
        var (location, _, lastModified) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers => headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1));

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task IfUnmodifiedSinceInThePastOnPutReturns412()
    {
        var (location, _, lastModified) = await CreateAsync();

        var request = new HttpRequestMessage(HttpMethod.Put, location);
        request.Content = new StringContent("Changed", System.Text.Encoding.UTF8, "text/plain");
        request.Headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1);
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfMatchTakesPrecedenceOverIfUnmodifiedSince(string method)
    {
        var (location, etag, lastModified) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers =>
        {
            headers.IfMatch.Add(etag);
            headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1);
        });

        response.Should().Be200Ok();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchTakesPrecedenceOverIfModifiedSince(string method)
    {
        var (location, _, lastModified) = await CreateAsync();

        var response = await SendAsync(new HttpMethod(method), location, headers =>
        {
            headers.IfNoneMatch.Add(new("\"other\""));
            headers.IfModifiedSince = lastModified;
        });

        response.Should().Be200Ok();
    }

    [TestMethod]
    public async Task RangeWithMatchingIfNoneMatchReturns304()
    {
        var (location, etag, _) = await CreateAsync();

        var response = await SendAsync(HttpMethod.Get, location, headers =>
        {
            headers.Range = new(0, 4);
            headers.IfNoneMatch.Add(etag);
        });

        response.Should().Be304NotModified();
    }

    [TestMethod]
    [DataRow("PUT")]
    [DataRow("DELETE")]
    public async Task IfNoneMatchAnyOnWriteReturns412(string method)
    {
        var (location, _, _) = await CreateAsync();

        var request = new HttpRequestMessage(new HttpMethod(method), location);
        request.Headers.IfNoneMatch.Add(System.Net.Http.Headers.EntityTagHeaderValue.Any);
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task IfNoneMatchMatchingOnPutReturns412()
    {
        var (location, etag, _) = await CreateAsync();

        var request = new HttpRequestMessage(HttpMethod.Put, location);
        request.Content = new StringContent("Changed", System.Text.Encoding.UTF8, "text/plain");
        request.Headers.IfNoneMatch.Add(etag);
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task IfNoneMatchMismatchOnPutReturns204()
    {
        var (location, _, _) = await CreateAsync();

        var request = new HttpRequestMessage(HttpMethod.Put, location);
        request.Content = new StringContent("Changed", System.Text.Encoding.UTF8, "text/plain");
        request.Headers.IfNoneMatch.Add(new("\"other\""));
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);

        response.Should().Be204NoContent();
    }
}
