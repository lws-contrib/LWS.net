using Microsoft.Net.Http.Headers;
using static Server.Filters.AddStorageLinkAttribute;

namespace Server.Filters;

internal class AddStorageLinkAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(LinkGenerator links) : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;

            var storage = links.GetUriByName(http, RouteNames.Storage, null)
                ?? throw new InvalidOperationException($"No route named {RouteNames.Storage}");

            http.Response.Headers.Append(HeaderNames.Link, $"<{storage}>; rel=\"https://www.w3.org/ns/lws#storage\"");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
