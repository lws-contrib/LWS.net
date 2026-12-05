using static Server.Filters.SetStorageDescriptionResultAttribute;

namespace Server.Filters;

internal class SetStorageDescriptionResultAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(LinkGenerator links) : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;

            var storage = links.GetUriByName(http, RouteNames.Storage, null)
                ?? throw new InvalidOperationException($"No route named {RouteNames.Storage}");

            var root = links.GetUriByName(http, RouteNames.Root, null)
                ?? throw new InvalidOperationException($"No route named {RouteNames.Root}");

            var description = new StorageDescription
            {
                Id = new(storage),
                Service = [new() { Type = "StorageRoot", ServiceEndpoint = new(root) }]
            };

            context.Result = new ObjectResult(description) { ContentTypes = { "application/cid" } };
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
