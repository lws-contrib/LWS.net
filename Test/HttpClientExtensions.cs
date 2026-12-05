using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;

namespace Test;

internal static class HttpClientExtensions
{
    internal static async Task<Uri> CreateContainerAsync(this HttpClient client, string parent, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, parent);
        request.Headers.TryAddWithoutValidation("Link", "<https://www.w3.org/ns/lws#Container>; rel=\"type\"");
        var response = await client.SendAsync(request, cancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!;
    }

    internal static async Task<Uri> CreateDataResourceAsync(this HttpClient client, string parent, CancellationToken cancellationToken)
    {
        var response = await client.PostAsync(parent, new StringContent("Hello World", Encoding.UTF8, "text/plain"), cancellationToken);
        response.Should().Be201Created();
        return response.Headers.Location!;
    }

    internal static async Task<HttpResponseMessage> DeleteAsync(this HttpClient client, Uri uri, CancellationToken cancellationToken, string? ifMatch = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, uri);
        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return await client.SendAsync(request, cancellationToken);
    }

    internal static async Task<HttpResponseMessage> PutAsync(this HttpClient client, Uri uri, string content, CancellationToken cancellationToken, string contentType = "text/plain", string? ifMatch = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, uri) { Content = new StringContent(content, Encoding.UTF8, contentType) };
        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return await client.SendAsync(request, cancellationToken);
    }

    internal static async Task<string> ETagAsync(this HttpClient client, Uri uri, CancellationToken cancellationToken) =>
        (await client.GetAsync(uri, cancellationToken)).Headers.ETag!.ToString();

    internal static async Task<(EntityTagHeaderValue ETag, DateTimeOffset LastModified)> ValidatorsAsync(this HttpClient client, Uri location, CancellationToken cancellationToken)
    {
        var response = await client.GetAsync(location, cancellationToken);
        response.Should().Be200Ok();
        return (response.Headers.ETag!, response.Content.Headers.LastModified!.Value);
    }

    internal static async Task<HttpResponseMessage> SendAsync(this HttpClient client, HttpMethod method, Uri location, Action<HttpRequestHeaders> configure, CancellationToken cancellationToken, HttpContent? content = null)
    {
        using var request = new HttpRequestMessage(method, location) { Content = content };
        configure(request.Headers);
        return await client.SendAsync(request, cancellationToken);
    }

    internal static async Task AssertLinksToStorageAsync(this HttpClient client, string uri, CancellationToken cancellationToken)
    {
        var storage = new Uri(client.BaseAddress!, "/storage").AbsoluteUri;
        var response = await client.GetAsync(uri, cancellationToken);

        response.Headers.GetValues("Link").Should().Contain($"<{storage}>; rel=\"https://www.w3.org/ns/lws#storage\"");
    }

    internal static async Task<IReadOnlyList<string>> LinkTargetsAsync(this HttpClient client, HttpMethod method, string uri, string rel, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, uri);
        var response = await client.SendAsync(request, cancellationToken);
        response.Should().Be200Ok();

        return response.Headers.GetValues("Link")
            .Where(value => value.EndsWith($"; rel=\"{rel}\"") || value.Contains($"; rel=\"{rel}\";"))
            .Select(value => value[1..value.IndexOf('>')])
            .ToList();
    }

    internal static string LinksetPath(this HttpResponseMessage response)
    {
        var link = response.Headers.GetValues("Link").Single(value => value.Contains("rel=\"linkset\""));
        link.Should().EndWith("; rel=\"linkset\"; type=\"application/linkset+json\"");
        return link[1..link.IndexOf('>')];
    }

    internal static async Task AssertHeadMatchesGetAsync(this HttpClient client, string uri, CancellationToken cancellationToken)
    {
        var get = await client.GetAsync(uri, cancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Head, uri);
        var head = await client.SendAsync(request, cancellationToken);

        head.StatusCode.Should().Be(get.StatusCode);
        head.Content.Headers.ContentType?.MediaType.Should().Be(get.Content.Headers.ContentType?.MediaType);
        head.Content.Headers.LastModified.Should().Be(get.Content.Headers.LastModified);
        Links(head).Should().BeEquivalentTo(Links(get));
        head.Headers.ETag.Should().Be(get.Headers.ETag);
    }

    internal static async Task<JsonNode> ContainerRepresentationAsync(this HttpClient client, string uri, CancellationToken cancellationToken)
    {
        var response = await client.GetAsync(uri, cancellationToken);
        response.Should().Be200Ok();
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/ld+json");
        Profile(response).Should().Be("https://www.w3.org/ns/lws/v1");

        return JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken))!;
    }

    internal static async Task AssertHeadContentTypeMatchesGetAsync(this HttpClient client, string uri, CancellationToken cancellationToken)
    {
        var get = await client.GetAsync(uri, cancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Head, uri);
        var head = await client.SendAsync(request, cancellationToken);

        head.Content.Headers.ContentType?.MediaType.Should().Be(get.Content.Headers.ContentType?.MediaType);
        Profile(head).Should().Be(Profile(get));
        (await head.Content.ReadAsStringAsync(cancellationToken)).Should().BeEmpty();
    }

    internal static async Task<HttpResponseMessage> ConditionalGetAsync(this HttpClient client, Uri uri, string name, string value, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.TryAddWithoutValidation(name, value);
        return await client.SendAsync(request, cancellationToken);
    }

    private static string? Profile(HttpResponseMessage response) =>
        response.Content.Headers.ContentType!.Parameters.SingleOrDefault(parameter => parameter.Name == "profile")?.Value?.Trim('"');

    private static IEnumerable<string> Links(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Link", out var links) ? links : [];
}
