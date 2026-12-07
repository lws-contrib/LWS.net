using static Server.Filters.SetCreatedResultAttribute;

namespace Server.Filters;

internal class SetCreatedResultAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(LinkGenerator links) : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext action)
        {
            var http = action.HttpContext;
            var created = http.Metadata!;

            var route = created is DataResourceMetadata ? RouteNames.Data : RouteNames.Container;
            var location = links.GetPathByName(http, route, new { id = created.Id.ToString("N") })
                ?? throw new InvalidOperationException($"No route named {route}");

            action.Result = new CreatedResult(location, null);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
