using Microsoft.Net.Http.Headers;
using static Server.Filters.AddUpLinkAttribute;

namespace Server.Filters;

internal class AddUpLinkAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage, LinkGenerator links) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;

            var parentId = http.Metadata!.ParentId!.Value;
            var root = await storage.GetRootAsync(http.RequestAborted);

            var up = links.GetContainerUri(http, parentId, root.Id);
            http.Response.Headers.Append(HeaderNames.Link, $"<{up}>; rel=\"up\"");

            await next.Invoke();
        }
    }
}
