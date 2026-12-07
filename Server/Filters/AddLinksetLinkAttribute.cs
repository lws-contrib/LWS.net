using Microsoft.Net.Http.Headers;
using static Server.Filters.AddLinksetLinkAttribute;

namespace Server.Filters;

internal class AddLinksetLinkAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(LinkGenerator links) : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;

            if (http.Metadata is { } metadata)
            {
                var linkset = links.GetLinksetPath(http, metadata.Id);
                http.Response.Headers.Append(HeaderNames.Link, $"<{linkset}>; rel=\"linkset\"; type=\"{LwsConstants.LinksetMediaType}\"");
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
