using Microsoft.Net.Http.Headers;

namespace Server.Filters;

internal class Respond304IfNotModifiedAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var metadata = http.Metadata!;
        var headers = http.Request.GetTypedHeaders();

        var notModified = headers.IfNoneMatch.Count > 0
            ? headers.IfNoneMatchMatches(metadata.ETag)
            : headers.IfModifiedSince is { } since && metadata.LastModified.TruncateToSecond() <= since;

        if (notModified)
        {
            var responseHeaders = http.Response.GetTypedHeaders();
            responseHeaders.ETag = metadata.ETag;
            responseHeaders.LastModified = metadata.LastModified;

            context.Result = new StatusCodeResult(StatusCodes.Status304NotModified);
        }
    }
}
