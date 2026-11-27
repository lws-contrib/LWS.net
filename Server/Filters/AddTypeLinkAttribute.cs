using Microsoft.Net.Http.Headers;

namespace Server.Filters;

internal class AddTypeLinkAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        var type = http.Metadata is DataResourceMetadata ? "DataResource" : "Container";

        http.Response.Headers.Append(HeaderNames.Link, $"<https://www.w3.org/ns/lws#{type}>; rel=\"type\"");
    }
}
