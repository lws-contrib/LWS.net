using Microsoft.AspNetCore.Http.Headers;
using Microsoft.Net.Http.Headers;

namespace Server.Services;

internal static class RequestHeadersExtensions
{
    public static bool IfNoneMatchMatches(this RequestHeaders headers, EntityTagHeaderValue etag) =>
        headers.IfNoneMatch.Any(tag => tag.Equals(EntityTagHeaderValue.Any) || tag.Compare(etag, useStrongComparison: false));
}
