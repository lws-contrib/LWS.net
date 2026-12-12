namespace Server.Services;

internal static class ResourceLinkExtensions
{
    extension(LinkGenerator links)
    {
        public string GetStorageUri(HttpContext http) =>
            Required(links.GetUriByName(http, RouteNames.Storage, null), RouteNames.Storage);

        public string GetRootUri(HttpContext http) =>
            Required(links.GetUriByName(http, RouteNames.Root, null), RouteNames.Root);

        public string GetDataUri(HttpContext http, Guid id) =>
            Required(links.GetUriByName(http, RouteNames.Data, new { id = id.ToString("N") }), RouteNames.Data);

        public string GetLinksetPath(HttpContext http, Guid id) =>
            Required(links.GetPathByName(http, RouteNames.Linkset, new { id = id.ToString("N") }), RouteNames.Linkset);

        public string GetResourcePath(HttpContext http, ResourceMetadata resource)
        {
            var route = resource is DataResourceMetadata ? RouteNames.Data : RouteNames.Container;

            return Required(links.GetPathByName(http, route, new { id = resource.Id.ToString("N") }), route);
        }

        public string GetContainerUri(HttpContext http, Guid id, Guid rootId) =>
            id == rootId
                ? links.GetRootUri(http)
                : Required(links.GetUriByName(http, RouteNames.Container, new { id = id.ToString("N") }), RouteNames.Container);

        public string GetResourceUri(HttpContext http, ResourceMetadata resource, Guid rootId) =>
            resource is DataResourceMetadata
                ? links.GetDataUri(http, resource.Id)
                : links.GetContainerUri(http, resource.Id, rootId);
    }

    private static string Required(string? value, string route) =>
        value ?? throw new InvalidOperationException($"No route named {route}");
}
