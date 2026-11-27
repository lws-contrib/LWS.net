using static Server.Filters.SetLinksetResultAttribute;

namespace Server.Filters;

internal class SetLinksetResultAttribute : TypeFilterAttribute<Filter>
{
    private static readonly Uri ContainerType = new("https://www.w3.org/ns/lws#Container");
    private static readonly Uri DataResourceType = new("https://www.w3.org/ns/lws#DataResource");

    internal class Filter(ILwsStorage storage, LinkGenerator links) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;

            var metadata = http.Metadata!;

            var rootId = (await storage.GetRootAsync(http.RequestAborted)).Id;

            var context = new LinkContext
            {
                Anchor = new(links.GetResourceUri(http, metadata, rootId)),
                Type = [new() { Href = metadata is ContainerMetadata ? ContainerType : DataResourceType }],
                Up = metadata.ParentId is { } parentId ? [new() { Href = new(links.GetContainerUri(http, parentId, rootId)) }] : null
            };

            action.Result = new ObjectResult(new LinksetDocument { Linkset = [context] })
            {
                ContentTypes = { "application/linkset+json" }
            };
        }
    }
}
