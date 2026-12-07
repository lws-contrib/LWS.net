using System.Net.Mime;
using System.Text.RegularExpressions;
using static Server.Filters.CreateChildAttribute;

namespace Server.Filters;

internal partial class CreateChildAttribute : TypeFilterAttribute<Filter>
{
    [GeneratedRegex("""<https://www\.w3\.org/ns/lws#Container>\s*;\s*rel="?type"?""", RegexOptions.IgnoreCase)]
    private static partial Regex ContainerLink();

    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;
            var request = http.Request;

            var parentId = http.Metadata!.Id;

            http.Metadata = request.Headers.Link.Any(link => link is not null && ContainerLink().IsMatch(link))
                ? await storage.CreateContainerAsync(parentId, http.RequestAborted)
                : await storage.CreateDataResourceAsync(
                    parentId,
                    request.ContentType ?? MediaTypeNames.Application.Octet,
                    request.Body,
                    http.RequestAborted);

            await next.Invoke();
        }
    }
}
