namespace Server.Services;

internal static class ResourceLinkExtensions
{
    extension(LinkGenerator links)
    {
        public string GetLinksetPath(HttpContext http, Guid id) =>
            links.GetPathByName(http, RouteNames.Linkset, new { id = id.ToString("N") })
                ?? throw new InvalidOperationException($"No route named {RouteNames.Linkset}");

        public string GetContainerUri(HttpContext http, Guid id, Guid rootId) =>
            id == rootId
                ? links.GetUriByName(http, RouteNames.Root, null)
                    ?? throw new InvalidOperationException($"No route named {RouteNames.Root}")
                : links.GetUriByName(http, RouteNames.Container, new { id = id.ToString("N") })
                    ?? throw new InvalidOperationException($"No route named {RouteNames.Container}");

        public string GetResourceUri(HttpContext http, ResourceMetadata resource, Guid rootId) =>
            resource is DataResourceMetadata
                ? links.GetUriByName(http, RouteNames.Data, new { id = resource.Id.ToString("N") })
                    ?? throw new InvalidOperationException($"No route named {RouteNames.Data}")
                : links.GetContainerUri(http, resource.Id, rootId);
    }
}
