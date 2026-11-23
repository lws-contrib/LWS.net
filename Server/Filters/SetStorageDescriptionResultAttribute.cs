using System.Text.Json;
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

            var description = new Dictionary<string, object>
            {
                ["@context"] = new[] { "https://www.w3.org/ns/cid/v1", "https://www.w3.org/ns/lws/v1" },
                ["id"] = storage,
                ["type"] = "Storage",
                ["service"] = new[] { new { type = "StorageRoot", serviceEndpoint = root } }
            };

            context.Result = new ContentResult
            {
                Content = JsonSerializer.Serialize(description),
                ContentType = "application/cid"
            };
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
