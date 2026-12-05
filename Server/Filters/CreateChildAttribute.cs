using System.Text.RegularExpressions;
using static Server.Filters.CreateChildAttribute;

namespace Server.Filters;

internal partial class CreateChildAttribute : TypeFilterAttribute<Filter>
{
    [GeneratedRegex("""<https://www\.w3\.org/ns/lws#Container>\s*;\s*rel="?type"?""", RegexOptions.IgnoreCase)]
    private static partial Regex ContainerLink();

    internal class Filter(ILwsStorage storage, LinkGenerator links) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;
            var request = http.Request;

            var parentId = http.Metadata!.Id;

            var (route, createdId) = request.Headers.Link.Any(link => link is not null && ContainerLink().IsMatch(link))
                ? (RouteNames.Container, (await storage.CreateContainerAsync(parentId, http.RequestAborted)).Id)
                : (RouteNames.Data, (await storage.CreateDataResourceAsync(
                    parentId,
                    request.ContentType ?? "application/octet-stream",
                    request.Body,
                    http.RequestAborted)).Id);

            var location = links.GetPathByName(http, route, new { id = createdId.ToString("N") })
                ?? throw new InvalidOperationException($"No route named {route}");

            action.Result = new CreatedResult(location, null);
        }
    }
}
