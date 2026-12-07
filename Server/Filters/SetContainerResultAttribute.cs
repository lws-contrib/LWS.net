using static Server.Filters.SetContainerResultAttribute;

namespace Server.Filters;

internal class SetContainerResultAttribute : TypeFilterAttribute<Filter>
{
    internal const string HeadContentType = MediaType + "; charset=utf-8";

    internal const string MediaType = "application/ld+json; profile=\"https://www.w3.org/ns/lws/v1\"";

    internal class Filter(ILwsStorage storage, LinkGenerator links) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;

            var rootId = (await storage.GetRootAsync(http.RequestAborted)).Id;

            var representation = new ContainerRepresentation
            {
                Id = new(links.GetResourceUri(http, http.Metadata!, rootId)),
                Items = [.. http.Members!.Select(member => new ContainedResource
                {
                    Id = new(links.GetResourceUri(http, member, rootId)),
                    Type = member is ContainerMetadata ? "Container" : "DataResource",
                    Representations = member is DataResourceMetadata dataResource
                        ? [new() { Format = dataResource.ContentType, Size = dataResource.Size }]
                        : null,
                    Modified = member.LastModified
                })]
            };

            action.Result = new ObjectResult(representation) { ContentTypes = { MediaType } };
        }
    }
}
