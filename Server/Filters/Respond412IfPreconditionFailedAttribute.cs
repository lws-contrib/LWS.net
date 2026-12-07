using Microsoft.Net.Http.Headers;

namespace Server.Filters;

internal class Respond412IfPreconditionFailedAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var metadata = http.Metadata!;
        var headers = http.Request.GetTypedHeaders();

        var failed = headers.IfMatch.Count > 0
            ? !headers.IfMatch.Any(tag => tag.Equals(EntityTagHeaderValue.Any) || tag.Compare(metadata.ETag, useStrongComparison: true))
            : headers.IfUnmodifiedSince is { } since && metadata.LastModified.TruncateToSecond() > since;

        failed |= !HttpMethods.IsGet(http.Request.Method)
            && !HttpMethods.IsHead(http.Request.Method)
            && headers.IfNoneMatchMatches(metadata.ETag);

        if (failed)
        {
            context.Result = new StatusCodeResult(StatusCodes.Status412PreconditionFailed);
        }
    }
}
