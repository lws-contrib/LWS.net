using static Server.Filters.SetCreatedResultAttribute;

namespace Server.Filters;

internal class SetCreatedResultAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(LinkGenerator links) : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext action)
        {
            var http = action.HttpContext;

            var location = links.GetResourcePath(http, http.Metadata!);

            action.Result = new CreatedResult(location, null);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
