using System.Text.Json;
using static Server.Filters.SetLinksetResultAttribute;

namespace Server.Filters;

internal class SetLinksetResultAttribute : TypeFilterAttribute<Filter>
{
    private const string ContainerType = "https://www.w3.org/ns/lws#Container";
    private const string DataResourceType = "https://www.w3.org/ns/lws#DataResource";

    internal class Filter(ILwsStorage storage, LinkGenerator links) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;

            if (http.Metadata is not { } metadata)
            {
                throw new InvalidOperationException("Resource is missing from context");
            }

            var rootId = (await storage.GetRootAsync()).Id;

            var entry = new Dictionary<string, object>
            {
                ["anchor"] = links.GetResourceUri(http, metadata, rootId),
                ["type"] = new[] { new { href = metadata is ContainerMetadata ? ContainerType : DataResourceType } }
            };

            if (metadata.ParentId is { } parentId)
            {
                entry["up"] = new[] { new { href = links.GetContainerUri(http, parentId, rootId) } };
            }

            action.Result = new ContentResult
            {
                Content = JsonSerializer.Serialize(new { linkset = new[] { entry } }),
                ContentType = "application/linkset+json"
            };
        }
    }
}
