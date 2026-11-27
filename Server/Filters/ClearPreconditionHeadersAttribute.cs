using Microsoft.Net.Http.Headers;

namespace Server.Filters;

internal class ClearPreconditionHeadersAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var headers = context.HttpContext.Request.Headers;

        headers.Remove(HeaderNames.IfMatch);
        headers.Remove(HeaderNames.IfUnmodifiedSince);
        headers.Remove(HeaderNames.IfNoneMatch);
        headers.Remove(HeaderNames.IfModifiedSince);
    }
}
