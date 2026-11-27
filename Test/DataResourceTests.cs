using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Test;

[TestClass]
public sealed class DataResourceTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    public async Task GetReturnsContent()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.GetAsync(location, TestContext.CancellationToken);

        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }

    [TestMethod]
    public async Task UnknownId()
    {
        (await app.Client.GetAsync($"/data/{Guid.NewGuid():N}", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task MalformedId()
    {
        (await app.Client.GetAsync("/data/not-a-guid", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task LinksToStorage()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        await app.Client.AssertLinksToStorageAsync(location.ToString(), TestContext.CancellationToken);
    }

    [TestMethod]
    public async Task LinksToLinkset()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.GetAsync(location, TestContext.CancellationToken);

        response.LinksetPath().Should().Be($"/linkset/{location.ToString()[(location.ToString().LastIndexOf('/') + 1)..]}");
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksToDataResourceType(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.LinkTargetsAsync(new HttpMethod(method), location.ToString(), "type", TestContext.CancellationToken)).Should().Equal("https://www.w3.org/ns/lws#DataResource");
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksUpToRoot(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.LinkTargetsAsync(new HttpMethod(method), location.ToString(), "up", TestContext.CancellationToken)).Should().Equal(new Uri(app.Client.BaseAddress!, "/root").AbsoluteUri);
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task LinksUpToParentContainer(string method)
    {
        var container = await app.Client.CreateContainerAsync("/root", TestContext.CancellationToken);
        var location = await app.Client.CreateDataResourceAsync(container.ToString(), TestContext.CancellationToken);

        (await app.Client.LinkTargetsAsync(new HttpMethod(method), location.ToString(), "up", TestContext.CancellationToken)).Should().Equal(new Uri(app.Client.BaseAddress!, container).AbsoluteUri);
    }

    [TestMethod]
    public async Task HeadMatchesGet() =>
        await app.Client.AssertHeadMatchesGetAsync((await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken)).ToString(), TestContext.CancellationToken);

    [TestMethod]
    public async Task HeadOnNonexistent()
    {
        using var request = new HttpRequestMessage(HttpMethod.Head, $"/data/{Guid.NewGuid():N}");
        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task PostToDataResource()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.PostAsync(
            location,
            new StringContent("Hello World", Encoding.UTF8, "text/plain"),
            TestContext.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [TestMethod]
    public async Task PutReplacesContentAndContentType()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var oldETag = await app.Client.ETagAsync(location, TestContext.CancellationToken);

        (await app.Client.PutAsync(location, "{}", TestContext.CancellationToken, "application/json")).Should().Be204NoContent();

        var response = await app.Client.GetAsync(location, TestContext.CancellationToken);
        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("{}");
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
        response.Headers.ETag!.ToString().Should().NotBe(oldETag);
    }

    [TestMethod]
    public async Task PutIsIdempotent()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.PutAsync(location, "same", TestContext.CancellationToken)).Should().Be204NoContent();
        var eTag = await app.Client.ETagAsync(location, TestContext.CancellationToken);
        (await app.Client.PutAsync(location, "same", TestContext.CancellationToken)).Should().Be204NoContent();

        (await app.Client.ETagAsync(location, TestContext.CancellationToken)).Should().Be(eTag);
    }

    [TestMethod]
    public async Task PutToNonexistent()
    {
        (await app.Client.PutAsync(new Uri($"/data/{Guid.NewGuid():N}", UriKind.Relative), "x", TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task PutWithMatchingIfMatch()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.PutAsync(location, "new", TestContext.CancellationToken, ifMatch: await app.Client.ETagAsync(location, TestContext.CancellationToken))).Should().Be204NoContent();
        (await app.Client.PutAsync(location, "newer", TestContext.CancellationToken, ifMatch: "*")).Should().Be204NoContent();
    }

    [TestMethod]
    public async Task PutWithNonMatchingIfMatch()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.PutAsync(location, "new", TestContext.CancellationToken, ifMatch: "\"bogus\"")).Should().Be412PreconditionFailed();

        var response = await app.Client.GetAsync(location, TestContext.CancellationToken);
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }

    [TestMethod]
    public async Task PutWithStaleIfMatch()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var stale = await app.Client.ETagAsync(location, TestContext.CancellationToken);
        (await app.Client.PutAsync(location, "changed", TestContext.CancellationToken)).Should().Be204NoContent();

        (await app.Client.PutAsync(location, "again", TestContext.CancellationToken, ifMatch: stale)).Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task Delete()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.DeleteAsync(location, TestContext.CancellationToken)).Should().Be204NoContent();

        (await app.Client.GetAsync(location, TestContext.CancellationToken)).Should().Be404NotFound();
        (await app.Client.DeleteAsync(location, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteRemovesLinkset()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var linkset = new Uri(location.ToString().Replace("/data/", "/linkset/"), UriKind.Relative);
        (await app.Client.GetAsync(linkset, TestContext.CancellationToken)).Should().Be200Ok();

        (await app.Client.DeleteAsync(location, TestContext.CancellationToken)).Should().Be204NoContent();

        (await app.Client.GetAsync(linkset, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task DeleteWithIfMatch()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        (await app.Client.DeleteAsync(location, TestContext.CancellationToken, "\"bogus\"")).Should().Be412PreconditionFailed();
        (await app.Client.GetAsync(location, TestContext.CancellationToken)).Should().Be200Ok();

        (await app.Client.DeleteAsync(location, TestContext.CancellationToken, await app.Client.ETagAsync(location, TestContext.CancellationToken))).Should().Be204NoContent();
        (await app.Client.GetAsync(location, TestContext.CancellationToken)).Should().Be404NotFound();
    }

    [TestMethod]
    public async Task IfModifiedSince()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var getResponse = await app.Client.GetAsync(location, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        getResponse.Should().HaveHeader("Last-Modified");
        var lastModified = getResponse.Content.Headers.LastModified;

        var modifiedAtResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.IfModifiedSince = lastModified, TestContext.CancellationToken);
        modifiedAtResponse.Should().Be304NotModified();

        var modifiedBeforeResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.IfModifiedSince = lastModified - TimeSpan.FromSeconds(1), TestContext.CancellationToken);
        modifiedBeforeResponse.Should().Be200Ok();

        // Otherwise we're too fast for one second date header resolution.
        await Task.Delay(2000, TestContext.CancellationToken);

        var modifiedAfterResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.IfModifiedSince = lastModified + TimeSpan.FromSeconds(1), TestContext.CancellationToken);
        modifiedAfterResponse.Should().Be304NotModified();
    }

    [TestMethod]
    public async Task IfUnmodifiedSince()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var getResponse = await app.Client.GetAsync(location, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        getResponse.Should().HaveHeader("Last-Modified");
        var lastModified = getResponse.Content.Headers.LastModified;

        var modifiedAtResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.IfUnmodifiedSince = lastModified, TestContext.CancellationToken);
        modifiedAtResponse.Should().Be200Ok();

        var modifiedBeforeResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1), TestContext.CancellationToken);
        modifiedBeforeResponse.Should().Be412PreconditionFailed();

        // Otherwise we're too fast for one second date header resolution.
        await Task.Delay(2000, TestContext.CancellationToken);

        var modifiedAfterResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.IfUnmodifiedSince = lastModified + TimeSpan.FromSeconds(1), TestContext.CancellationToken);
        modifiedAfterResponse.Should().Be200Ok();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchMatchingReturns304(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (etag, _) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(etag), TestContext.CancellationToken);

        response.Should().Be304NotModified();
        response.Headers.ETag.Should().Be(etag);
        response.Content.Headers.LastModified.Should().NotBeNull();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchAnyReturns304(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(EntityTagHeaderValue.Any), TestContext.CancellationToken);

        response.Should().Be304NotModified();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchMismatchReturns200(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(new("\"other\"")), TestContext.CancellationToken);

        response.Should().Be200Ok();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfModifiedSinceReturns304(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (_, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers => headers.IfModifiedSince = lastModified, TestContext.CancellationToken);

        response.Should().Be304NotModified();
        response.Headers.ETag.Should().NotBeNull();
        response.Content.Headers.LastModified.Should().Be(lastModified);
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfUnmodifiedSinceInThePastReturns412(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (_, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers => headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1), TestContext.CancellationToken);

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task IfUnmodifiedSinceInThePastOnPutReturns412()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (_, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(
            HttpMethod.Put,
            location,
            headers => headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1),
            TestContext.CancellationToken,
            new StringContent("Changed", Encoding.UTF8, "text/plain"));

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfMatchTakesPrecedenceOverIfUnmodifiedSince(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (etag, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers =>
        {
            headers.IfMatch.Add(etag);
            headers.IfUnmodifiedSince = lastModified - TimeSpan.FromSeconds(1);
        }, TestContext.CancellationToken);

        response.Should().Be200Ok();
    }

    [TestMethod]
    [DataRow("GET")]
    [DataRow("HEAD")]
    public async Task IfNoneMatchTakesPrecedenceOverIfModifiedSince(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (_, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers =>
        {
            headers.IfNoneMatch.Add(new("\"other\""));
            headers.IfModifiedSince = lastModified;
        }, TestContext.CancellationToken);

        response.Should().Be200Ok();
    }

    [TestMethod]
    public async Task RangeWithMatchingIfNoneMatchReturns304()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (etag, _) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(HttpMethod.Get, location, headers =>
        {
            headers.Range = new(0, 4);
            headers.IfNoneMatch.Add(etag);
        }, TestContext.CancellationToken);

        response.Should().Be304NotModified();
    }

    [TestMethod]
    [DataRow("PUT")]
    [DataRow("DELETE")]
    public async Task IfNoneMatchAnyOnWriteReturns412(string method)
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.SendAsync(new HttpMethod(method), location, headers => headers.IfNoneMatch.Add(EntityTagHeaderValue.Any), TestContext.CancellationToken);

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task IfNoneMatchMatchingOnPutReturns412()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (etag, _) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await app.Client.SendAsync(
            HttpMethod.Put,
            location,
            headers => headers.IfNoneMatch.Add(etag),
            TestContext.CancellationToken,
            new StringContent("Changed", Encoding.UTF8, "text/plain"));

        response.Should().Be412PreconditionFailed();
    }

    [TestMethod]
    public async Task IfNoneMatchMismatchOnPutReturns204()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await app.Client.SendAsync(
            HttpMethod.Put,
            location,
            headers => headers.IfNoneMatch.Add(new("\"other\"")),
            TestContext.CancellationToken,
            new StringContent("Changed", Encoding.UTF8, "text/plain"));

        response.Should().Be204NoContent();
    }

    [TestMethod]
    public async Task RangeRequest()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var getResponse = await app.Client.GetAsync(location, TestContext.CancellationToken);
        getResponse.Should().Be200Ok();
        getResponse.Should().HaveHeader("Accept-Ranges").And.BeValue("bytes");
        (await getResponse.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");

        var rangeResponse = await app.Client.SendAsync(HttpMethod.Get, location, headers => headers.Range = new RangeHeaderValue(0, 4), TestContext.CancellationToken);
        rangeResponse.Should().Be206PartialContent();
        (await rangeResponse.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello");
    }

    [TestMethod]
    public async Task IfRangeWithCurrentETagReturns206()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (etag, _) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await RangeAsync(location, new RangeConditionHeaderValue(etag));

        response.Should().Be206PartialContent();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello");
    }

    [TestMethod]
    public async Task IfRangeWithStaleETagReturns200()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);

        var response = await RangeAsync(location, new RangeConditionHeaderValue(new EntityTagHeaderValue("\"other\"")));

        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }

    [TestMethod]
    public async Task IfRangeWithCurrentDateReturns206()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (_, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await RangeAsync(location, new RangeConditionHeaderValue(lastModified));

        response.Should().Be206PartialContent();
    }

    [TestMethod]
    public async Task IfRangeWithOldDateReturns200()
    {
        var location = await app.Client.CreateDataResourceAsync("/root", TestContext.CancellationToken);
        var (_, lastModified) = await app.Client.ValidatorsAsync(location, TestContext.CancellationToken);

        var response = await RangeAsync(location, new RangeConditionHeaderValue(lastModified - TimeSpan.FromMinutes(1)));

        response.Should().Be200Ok();
        (await response.Content.ReadAsStringAsync(TestContext.CancellationToken)).Should().Be("Hello World");
    }

    private Task<HttpResponseMessage> RangeAsync(Uri location, RangeConditionHeaderValue ifRange) =>
        app.Client.SendAsync(
            HttpMethod.Get,
            location,
            headers =>
            {
                headers.Range = new RangeHeaderValue(0, 4);
                headers.IfRange = ifRange;
            },
            TestContext.CancellationToken);
}
